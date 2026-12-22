"""Clothing maps, the final files, and the after pictures made only from those files.
blender -b --factory-startup -P eydis_pack.py -- pack|after"""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from eydis import *
import struct
FIN = OUT + 'final/'
def scale(a, n):
    """Catmull-Rom resize to n x n."""
    m = a.shape[0]; x = (np.arange(n) + .5) * m / n - .5; i = np.floor(x).astype(int); f = (x - i).astype('f4')
    for ax in (0, 1): a = sum((w[:, None, None] if ax == 0 else w[None, :, None]) * np.take(a, np.clip(i + k, 0, m - 1), ax) for k, w in ((-1, -.5 * f + f ** 2 - .5 * f ** 3), (0, 1 - 2.5 * f ** 2 + 1.5 * f ** 3), (1, .5 * f + 2 * f ** 2 - 1.5 * f ** 3), (2, -.5 * f ** 2 + .5 * f ** 3)))
    return np.clip(a, 0, 1)
def blur(a, r):
    k = np.exp(-(np.arange(-3 * r, 3 * r + 1) / r) ** 2 / 2).astype('f4'); k /= k.sum()
    for ax in (0, 1): a = sum(w * np.roll(a, s, ax) for s, w in zip(range(-3 * r, 3 * r + 1), k))
    return a
def load(p): return grab(bpy.data.images.load(p))
def half(a): h = a.shape[0] // 2; return a.reshape(h, 2, h, 2, -1).mean((1, 3))
def cloth():
    """The old 2K body maps at 2560, with relief drawn from the weave, rings, seams and fur that were only painted, and wear where a sailor gets it."""
    import studio; n = int(4096 * SPAN); src = load(OUT + 'old_Eydis.png')[..., :3]; assert src.shape[0] == 2048, 'the body needs the painting from before the remake: git show e93b406:...Art/Cast/Eydis.png | git lfs smudge'; c = scale(src, n); nm = scale(load(ART + 'Ulfr/Ulfr_normal.png')[..., :3], n) * 2 - 1; fi = scale(load(ART + 'Ulfr/Ulfr_Finish.png'), n); ao = scale(load(ART + 'Ulfr/Ulfr_AO.png')[..., :1], n)[..., 0]; mk = scale(load(ART + 'Ulfr/Ulfr_Cloth.png')[..., 3:], n)[..., 0]
    studio.setup(); bpy.context.scene.cycles.samples = 1; d = np.load(OUT + 'game.npz'); o = mesh('b', blend(d['v']), d['tri'], d['uv'], blend(d['n'])); attr(o, 'pos', d['v'] / 2 + .5); emit(o, 'pos'); q = bake(o, 'EMIT', n); ok = q[..., 3] > .5; P = fill(q[..., :3], ok) * 2 - 1; y = P[..., 1]; pp = P[::4, ::4].reshape(-1, 3) * 1000; q4 = n // 4
    N1 = lambda f, s, o=2: scale(noise(pp, f, s, o).reshape(q4, q4, 1) * .5 + .5, n)[..., 0] * 2 - 1; lum = c @ np.array((.3, .59, .11), 'f4'); fine, wide = lum - blur(lum, 3), blur(lum, 2) - blur(lum, 14); metal = fi[..., 0]
    h = 2.4 * fine + 1.6 * wide; sx, sy = (-(np.roll(h, -1, a) - np.roll(h, 1, a)) * 2.6 for a in (1, 0)); lim = lambda s: .55 * np.tanh(s / .55); nz = np.maximum(nm[..., 2], .3); sx, sy = lim(sx) + .34 * nm[..., 0] / nz, lim(sy) + .34 * nm[..., 1] / nz; N = np.stack((sx, sy, np.ones_like(sx)), -1); N /= np.linalg.norm(N, axis=2, keepdims=True)
    g = blur(np.random.default_rng(203).normal(0, 1, (n, n)).astype('f4'), 1); big, mid, sm = N1(1 / 160, 201), N1(1 / 28, 202), np.clip(g / g.std() * .45, -1, 1); c = np.clip(c + .55 * fine[..., None], 0, 1); c *= (1 + .06 * big + .05 * mid + .05 * sm)[..., None]; c *= (.80 + .20 * ao)[..., None]
    edge = np.clip(wide * 7, 0, 1) * step(mid, -.3, .5); c = c + (np.array((.46, .42, .36)) * (.6 + lum[..., None]) - c) * (edge * .22)[..., None]                    # rubbed high spots
    salt = step(y, .95, 1.5) * step(big + .5 * sm, .15, .8) * .10; c = c + (np.array((.62, .60, .55)) - c) * salt[..., None]; mud = (1 - step(y + .10 * mid, .10, .62)) * step(mid + .7 * sm + .35, -.3, .7) * .62; c = c + (np.array((.225, .175, .125)) * (1 + .2 * sm[..., None]) - c) * mud[..., None]
    gl = fi[..., 3] * .44 * (1 - .55 * mud - .2 * salt) + .10 * edge + .05 * sm * fi[..., 3]; return np.clip(c, 0, 1), N, np.stack((metal * (1 - .6 * mud), gl), -1), 1 - .45 * (1 - ao), mk
def stage_pack():
    os.makedirs(FIN + 'Strands', exist_ok=True); S = 4096; n = int(S * SPAN); Z = np.load(OUT + 'skin.npz'); c, N, fg, ao, mk = cloth(); say('cloth')
    base, nor, sm, a2, wool = Z['base'].astype('f4'), Z['normal'].astype('f4'), Z['smooth'].astype('f4'), Z['ao'].astype('f4'), Z['wool'].astype('f4'); met = np.zeros((S, S), 'f4')
    base[:n, :n] = c; nor[:n, :n] = N; sm[:n, :n] = fg[..., 1]; met[:n, :n] = fg[..., 0]; a2 = np.clip(a2 * 1.12, 0, 1); a2[:n, :n] = ao; wool[:n, :n] = mk
    png(FIN + 'Eydis.png', base); png(FIN + 'Eydis_normal.png', nor * .5 + .5, False); png(FIN + 'Eydis_finish.png', half(np.stack((met, met * 0, met * 0, sm), -1)), False); png(FIN + 'Eydis_AO.png', half(np.repeat(a2[..., None], 3, 2)), False); png(FIN + 'Eydis_mask.png', half(np.stack((wool,) * 4, -1)), False); say('maps')
    import shutil; [shutil.copyfile(OUT + f, FIN + f) for f in ('EydisHair.png', 'EydisHair_normal.png', 'EydisHair.obj', 'Strands/EydisHair.obj')]
    e = np.array(((-.031, 1.702, .06), (-.030, 1.702, .06), (-.031, 1.703, .06), (.030, 1.702, .06), (.031, 1.702, .06), (.030, 1.703, .06))); write_obj(FIN + 'EydisEyes.obj', 'Eyes', e, np.array(((0, 2, 1), (3, 5, 4))), np.full((6, 2), .5) + rng_uv(6), np.tile((0, 0, 1.), (6, 1)))
    d = np.load(OUT + 'game.npz'); L = np.load(OUT + 'low.npz'); old = len(d['v']); keep = ~cut(d); v = np.concatenate((d['v'], world(L['v']))).astype('<f4'); nn = np.concatenate((d['n'], L['n'])); nn = (nn / np.linalg.norm(nn, axis=1, keepdims=True)).astype('<f4'); uv = np.concatenate((d['uv'], L['uv'] / SPAN)).astype('<f4')
    bi = np.concatenate((d['bi'], L['bi'])).astype('<i4'); bw = np.concatenate((d['bw'], L['bw'])).astype('<f4'); t = np.concatenate((d['tri'][keep], L['t'] + old)).astype('<i4')
    keys = {}
    for k in ('Speech', 'LidClose', 'LipRound'): q = np.zeros((len(v), 3), '<f4'); q[old:] = world(L['v'] + L['key_' + k]) - world(L['v']); q[np.abs(q) < 1e-6] = 0; keys[k] = q
    with open(FIN + 'Eydis.body', 'wb') as f:
        f.write(struct.pack('<iii', old, len(v), t.size)); [f.write(x.tobytes()) for x in (v, nn, uv, bi, bw, t)]; f.write(struct.pack('<i', len(keys)))
        for k, q in keys.items(): f.write(struct.pack('<B', len(k)) + k.encode() + q.tobytes())
    say('body', len(v), 'triangles', len(t), 'cut', int((~keep).sum())); check()
def rng_uv(n): return np.array([(i % 3 % 2, i % 3 // 2) for i in range(n)]) * .01
def read():
    f = open(FIN + 'Eydis.body', 'rb'); old, n, m = struct.unpack('<iii', f.read(12)); g = lambda k, t='<f4': np.frombuffer(f.read(4 * n * k), t).reshape(n, k); r = dict(old=old, v=g(3), n=g(3), uv=g(2), bi=g(4, '<i4'), bw=g(4)); r['tri'] = np.frombuffer(f.read(4 * m), '<i4').reshape(-1, 3); r['keys'] = {}
    for _ in range(struct.unpack('<i', f.read(4))[0]): k = f.read(f.read(1)[0]).decode(); r['keys'][k] = g(3)
    assert not f.read(1); return r
def check():
    """What the importer, ArtIntegrityTests and WinterPelt rely on."""
    r = read(); d = np.load(OUT + 'game.npz'); o = r['old']; assert o == 38822 and all(np.array_equal(r[k][:o], d[k].astype(r[k].dtype)) for k in ('v', 'uv', 'bi', 'bw'))
    assert len(r['v']) <= 100000 and r['tri'].min() >= 0 and r['tri'].max() < len(r['v']) and r['bi'].min() >= 0 and r['bi'].max() < 21
    assert np.abs(r['bw'].sum(1) - 1).max() < 1e-3 and (r['bw'] >= 0).all() and all(np.isfinite(r[k]).all() for k in ('v', 'n', 'uv', 'bw')) and ((r['n'] ** 2).sum(1) > .95).all()
    a, b, c = (r['v'][r['tri'][:, k]] for k in range(3)); f = np.cross(b - a, c - a); agree = np.einsum('ij,ij->i', f, r['n'][r['tri']].mean(1)) > 0; print('winding agrees', agree.mean().round(4), 'flat triangles', int((np.linalg.norm(f, axis=1) < 1e-12).sum()), 'uv', r['uv'].min(0), r['uv'].max(0))
    for k, q in r['keys'].items(): print(k, 'moves', int((np.abs(q).max(1) > 1e-5).sum()), 'most mm', (np.abs(q).max(0) * 1000).round(1)); assert q.any()
def dress(clay=False):
    r = read(); b = mesh('Eydis', blend(r['v']), r['tri'], r['uv'], blend(r['n'])); k = b.shape_key_add(name='Basis')
    for name, q in r['keys'].items(): s = b.shape_key_add(name=name); s.value = 0; s.data.foreach_set('co', blend(r['v'] + q).ravel())
    wear(b, lit('Eydis', FIN + 'Eydis.png', FIN + 'Eydis_normal.png', 1, 1, FIN + 'Eydis_finish.png', st=(SPAN, SPAN, 0, 0))); h = lit('hair', FIN + 'EydisHair.png', FIN + 'EydisHair_normal.png', 1, .22)
    for f in ('EydisHair.obj', 'Strands/EydisHair.obj'): wear(obj(FIN + f), h)
    wear(obj(ART + 'Cast/EydisClasps.obj'), lit('clasps', ART + 'Cast/EydisClasps.png', gloss=.5)); wear(obj(FIN + 'EydisEyes.obj'), lit('eyes', ART + 'Ulfr/Iris.png', gloss=.68)); return b
def far():
    """From 3 m along the full view, through a 40 degree lens: how a player mostly meets her."""
    import eydis_io; f = lambda sc, *_: setattr(sc.camera.data, 'lens', 36 / 2 / np.tan(np.radians(20))); bpy.app.handlers.render_pre.append(f); full = 3 / (1.83 * 85 / 36 * .75); studio_ = __import__('studio'); keep = studio_.shoot
    studio_.shoot = lambda b, o, v, *a, **k: keep(b, o, {'3m': (v['full'][0], v['full'][1], full)}, *a, **k); shoot(OUT + 'after_eydis', ('full',)); studio_.shoot = keep; bpy.app.handlers.render_pre.remove(f)
def hall():
    """Her hall: dim, blue all round, firelight from one side, the AO map on top; once smooth, once one sample point a pixel, as the game draws hair."""
    s = bpy.context.scene; w = s.world.node_tree.nodes['Background'].inputs[0]; old = tuple(w.default_value); w.default_value = (.20, .207, .235, 1)
    t = bpy.data.materials['Eydis'].node_tree; b = t.nodes['Principled BSDF'].inputs['Base Color']; src = b.links[0].from_socket; i = t.nodes.new('ShaderNodeTexImage'); i.image = bpy.data.images.load(FIN + 'Eydis_AO.png'); i.image.colorspace_settings.name = 'Non-Color'
    for l in list(src.node.inputs[0].links): t.links.new(l.from_socket, i.inputs[0])
    m = t.nodes.new('ShaderNodeMix'); m.data_type = 'RGBA'; m.blend_type = 'MULTIPLY'; m.inputs[0].default_value = .6; t.links.new(src, m.inputs[6]); t.links.new(i.outputs[0], m.inputs[7]); t.links.new(m.outputs[2], b)
    def fire(sc, *_):
        for o in sc.objects:
            if o.type == 'LIGHT': o.data.energy *= {'key': 0, 'fill': .62, 'rim': .22}[o.name.split('.')[0]]; o.data.color = (1, .62, .36)
    bpy.app.handlers.render_pre.append(fire); shoot(OUT + 'hall', ('face', 'side', 'front')); s.cycles.pixel_filter_type = 'BOX'; s.cycles.filter_width = .01; s.cycles.use_denoising = False; shoot(OUT + 'game', ('face', 'side'), 200, (640, 480))
    s.cycles.pixel_filter_type = 'BLACKMAN_HARRIS'; s.cycles.filter_width = 1.5; s.cycles.use_denoising = True; bpy.app.handlers.render_pre.remove(fire); w.default_value = old; t.links.new(src, b)
def stage_after():
    import studio; studio.setup(); b = dress(); bpy.ops.wm.save_as_mainfile(filepath=OUT + 'after.blend'); shoot(OUT + 'after_eydis'); far(); hall(); shoot(OUT + 'a', ('front', 'three', 'side', 'back', 'eyes'), 48, (900, 900)); k = b.data.shape_keys.key_blocks
    k['LidClose'].value = 1; shoot(OUT + 'a_blink', ('front', 'eyes'), 32, (700, 700)); k['LidClose'].value = 0; k['Speech'].value = 1; shoot(OUT + 'a_talk', ('three', 'mouth'), 32, (700, 700)); k['Speech'].value = .5; k['LipRound'].value = 1; shoot(OUT + 'a_round', ('three', 'mouth'), 32, (700, 700)); say('after')
if __name__ == '__main__': globals()['stage_' + sys.argv[sys.argv.index('--') + 1]]()
