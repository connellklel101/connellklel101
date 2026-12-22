"""Hwita the wolfhound and the grey wolf, from numbers to FBX. blender -b --factory-startup --python-exit-code 1 -P hound.py -- STAGE dog|wolf [options]
Stages, each saved so that later ones rerun alone: form (clay), low, coat, bake, build. Look: any stage writes a sheet."""
import sys, os, time; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np, bpy, bk
from hound_sdf import *; import hound_body, hound_look as look
OUT = os.environ.get('HOUND_OUT', 'C:/Users/conne/AppData/Local/Temp/claude/s/938216955856/scratchpad/remake/dog/')
ARG = sys.argv[sys.argv.index('--')+1:]; stage, who = ARG[:2]; opt = set(ARG[2:]); W = OUT+'work/'+who+'_'
T0 = time.time()
def say(*a): print(f'[{time.time()-T0:5.1f}]', *a, flush=True)

def uvarea(t): a, b = t[:, 1]-t[:, 0], t[:, 2]-t[:, 0]; return np.abs(a[:, 0]*b[:, 1]-a[:, 1]*b[:, 0]).sum()/2

def views(B, kind='all'):
    H = B['H']; c = (np.array(B['lo'])+np.array(B['hi']))/2; c = np.array([(B['lo'][0]+B['hi'][0])/2, c[1], c[2]]); h = H.p(1.5, 0, -.5); L = abs(B['hi'][1]-B['lo'][1])
    body = [((1, -.05, .12), c, L*1.12), ((0, -1, .12), c, L*.75), ((.75, -1, .38), c, L*1.05), ((-1, .5, .35), c, L*1.05), ((.05, .1, 1), c, L*1.12), ((.3, 1, .3), c, L*.8)]
    face = [((1, 0, .02), h, .40), ((0, -1, .05), h, .32), ((.6, -1, .12), h, .36), ((.2, -.6, 1), h, .40), (B['eyes'][1].g, B['eyes'][1].c, .10), ((.5, -1, 0), H.p(14, 0, -2), .13)]
    f0 = B.get('paw', H.p(0, 0, 0)*0+at(.12, .66, .05)); r0 = B.get('hindpaw', at(.18, -.35, .08))
    face += [((.6, -1, .1), H.p(14, 1.5, -5), .12), ((.6, -1, .1), B['neck'].w(B['collar']+.03, 0, 0), .2)] if B['collar'] else []
    feet = [((.6, -1, .6), f0, .22), ((1, -.2, .25), f0+(0, .10, 0), .42), ((1, -.5, .45), r0, .45)]
    o = np.array(B['cut']); neck = [((x, y, .45), o+(0, -.02, -.10), .62) for x in (1, -1) for y in (-1, -.1)]
    return {'body': body, 'face': face, 'feet': feet, 'neck': neck, 'all': body+face+feet}[kind]

def split(P, B, side):
    """Head and body are meshed apart, finer at the head. >0 where this side's mesh lies: past a plane across the neck."""
    H = B['H']; n = B['cutn']; o = B['cut']; c = H.p(-2, 0, -1)
    return .006+side*np.minimum(sum((P[k]-o[k])*n[k] for k in range(3)), .27-np.sqrt(sum((P[k]-c[k])**2 for k in range(3))))

def surfaces(B, fine):
    m = B['m']; H = B['H']; vh, vb = (.0009, .0021) if fine else (.0016, .004)
    c = [H.p(u, v, w) for u in (-20, 19.5) for v in (-10, 10) for w in (-14, 12 if who == 'dog' else 16)]; out = []
    for vox, lo, hi, side in ((vh, np.min(c, 0), np.max(c, 0), 1), (vb, B['lo'], B['hi'], -1)):
        lo, hi = np.minimum(lo, hi), np.maximum(lo, hi); D, lo = m.grid(vox, lo, hi)
        ax = [(lo[k]+vox*np.arange(D.shape[k])).astype(F) for k in range(3)]
        np.maximum(D, -(split((ax[0][:, None, None], ax[1][None, :, None], ax[2][None, None, :]), B, side)+.0025).astype(F), out=D)
        D[0] = D[-1] = D[:, 0] = D[:, -1] = D[:, :, 0] = D[:, :, -1] = .01
        p, q = mesh_of(D, lo, vox); out.append((p, q)); say('surface', vox, D.shape, len(q))
    return out

if stage == 'form':
    bk.start(); B = hound_body.BEASTS[who](); (hp, hq), (bp, bq) = surfaces(B, 'fine' in opt)
    np.savez(W+'form.npz', hp=hp, hq=hq, bp=bp, bq=bq); mat = look.clay(); dark = look.clay((.02, .012, .008), .1)
    look.mesh('head', hp, hq, mat); look.mesh('body', bp, bq, mat)
    for E in B['eyes']: bpy.ops.mesh.primitive_uv_sphere_add(segments=48, ring_count=24, radius=E.R, location=E.c); bpy.context.object.data.materials.append(dark); bpy.ops.object.shade_smooth()
    print('bounds', np.minimum(hp.min(0), bp.min(0)).round(3), np.maximum(hp.max(0), bp.max(0)).round(3))
    for k in ('body', 'face', 'feet') if not opt & {'body', 'face', 'feet'} else opt & {'body', 'face', 'feet'}: look.sheet(W+'form_'+k, views(B, k), floor=B['ground'])
    say('done')

# ---- low: the game's skin -------------------------------------------------------------------------------------------
def weld(o, B):
    """The head and body tubes, cut on one plane across the neck and sewn into one skin: no caps, no rims standing proud."""
    import bmesh
    bm = bmesh.new(); bm.from_mesh(o.data); lay = bm.verts.layers.int.new('head'); c = np.array(B['cut']); n = np.array(B['cutn']); side = np.array((1., 0, 0)); up = np.cross(n, side); rims = []
    f0 = max(bm.verts, key=lambda v: (np.array(v.co)-c) @ n); head = {f0}; todo = [f0]
    while todo:
        for e in todo.pop().link_edges:
            for v in e.verts:
                if v not in head: head.add(v); todo.append(v)
    for v in bm.verts: v[lay] = v in head
    for h in (1, 0):
        g = [v for v in bm.verts if v[lay] == h]; g += list({e for v in g for e in v.link_edges})+list({f for v in g for f in v.link_faces})
        cut = bmesh.ops.bisect_plane(bm, geom=g, plane_co=c, plane_no=n, clear_outer=not h, clear_inner=bool(h))['geom_cut']
        for v in cut:
            if isinstance(v, bmesh.types.BMVert): v[lay] = h
        rims.append([v for v in cut if isinstance(v, bmesh.types.BMVert)])
    ang = lambda v: float(np.arctan2((np.array(v.co)-c) @ up, (np.array(v.co)-c) @ side)); turnof = lambda a, b: (a-b+np.pi) % (2*np.pi)-np.pi
    A, Z = rims; near = lambda v, r: min(r, key=lambda q: abs(turnof(ang(q), ang(v)))); pairs = [(a, z) for a in A for z in [near(a, Z)] if near(z, A) == a and abs(turnof(ang(z), ang(a))) < .025]     # each other's nearest, so the order round the ring holds
    free = set(Z)-{z for _, z in pairs}
    def split(a, h):                                         # a new corner in the other tube's rim, level with a
        t = ang(a)
        for e in bm.edges:
            if e.is_boundary and e.verts[0][lay] == h and e.verts[1][lay] == h:
                p, q = turnof(ang(e.verts[0]), t), turnof(ang(e.verts[1]), t)
                if p*q <= 0 and abs(p-q) < np.pi: p, q = (float((np.array(v.co)-c) @ (up*np.cos(t)-side*np.sin(t))) for v in e.verts); v = bmesh.utils.edge_split(e, e.verts[0], p/(p-q))[1]; v[lay] = h; return v
        raise SystemExit('weld: no rim edge at %.3f' % t)
    done = {a for a, _ in pairs}
    pairs += [(a, split(a, 0)) for a in A if a not in done]+[(split(z, 1), z) for z in list(free)]
    pairs.sort(key=lambda q: ang(q[0])); gap = max((a.co-z.co).length for a, z in pairs)
    for a, z in pairs: a.co = z.co = (a.co+z.co)/2
    bmesh.ops.weld_verts(bm, targetmap={z: a for a, z in pairs}); bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 3])
    loose = sum(e.is_boundary or not e.is_manifold for e in bm.edges); bm.verts.layers.int.remove(bm.verts.layers.int['head']); bm.to_mesh(o.data); bm.free()
    say('weld', len(pairs), 'corners, moved up to', round(gap*500, 2), 'mm, open edges', loose); assert loose == 0 and gap < .004

if stage == 'weld':                                          # sews an already saved low mesh; low does it itself
    bpy.ops.wm.open_mainfile(filepath=W+'low.blend'); weld(bpy.data.objects['skin'], hound_body.BEASTS[who]()); bpy.ops.wm.save_as_mainfile(filepath=W+'low.blend')

if stage == 'low':
    bk.start(); B = hound_body.BEASTS[who](); d = np.load(W+'form.npz'); tris = dict(dog=(13500, 11500), wolf=(8000, 5600))[who]
    for k, n in zip('hb', tris):
        hi = look.mesh('high_'+k, d[k+'p'], d[k+'q']); lo = hi.copy(); lo.data = hi.data.copy(); lo.name = 'low_'+k; bpy.context.collection.objects.link(lo)
        # keep corners where the eye goes: lids, nose, lips, paws
        p = d[k+'p']; keep = np.zeros(len(p)); H = B['H']
        for E in B['eyes']: keep = np.maximum(keep, ease(1-(np.linalg.norm(p-E.c, axis=1)-E.R)/.012))
        keep = np.maximum(keep, .85*ease(1.35*(1-np.linalg.norm(p-H.p(B['p']['nose'][0]-.8, 0, -2.6), axis=1)/.062)))
        if B['p'].get('mouth'): u, _, w = H.f.to([p[:, i] for i in range(3)]); lu, lw = B['p']['lip']; keep = np.maximum(keep, .55*ease(1-(np.abs(w/.01-np.interp(u/.01, lu, lw))-.15)/.5)*(u/.01 > lu[0]-1.5))     # the lips
        for c in B['claws']: keep = np.maximum(keep, .6*ease(1-np.linalg.norm(p-c[0], axis=1)/.06))
        g = lo.vertex_groups.new(name='keep'); lv = np.round(keep*8).astype(int)
        for v in range(1, 9): g.add(np.flatnonzero(lv == v).tolist(), v/8*.84, 'REPLACE')
        bk.apply(lo, 'DECIMATE', ratio=n/(2*len(d[k+'q'])), use_collapse_triangulate=True, vertex_group='keep', invert_vertex_group=True, vertex_group_factor=1)
        lo.vertex_groups.clear(); bk.only(lo); bpy.ops.object.shade_smooth(); bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.smart_project(angle_limit=np.radians(72), island_margin=.002, area_weight=.6)
        bpy.ops.uv.average_islands_scale(); bpy.ops.object.mode_set(mode='OBJECT'); say(lo.name, len(lo.data.polygons))
    a, b = bpy.data.objects['low_h'], bpy.data.objects['low_b']; dens = []
    for o in (a, b):
        o.data.calc_loop_triangles(); uv = np.empty(len(o.data.loops)*2, 'f'); o.data.uv_layers[0].data.foreach_get('uv', uv); uv = uv.reshape(-1, 3, 2)
        ua = uvarea(uv); dens.append((ua/sum(p.area for p in o.data.polygons))**.5)
    k = dens[1]/dens[0]*2.1                                  # the head gets 2.1 times the body's texels
    for l in a.data.uv_layers[0].data: l.uv *= k
    bk.only(a, b); bpy.context.view_layer.objects.active = a; bpy.ops.object.join(); a.name = 'skin'; weld(a, B); bk.only(a)
    bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.select_all(action='SELECT')
    bpy.ops.uv.pack_islands(rotate=True, margin_method='FRACTION', margin=.0025, shape_method='CONVEX'); bpy.ops.object.mode_set(mode='OBJECT')
    uv = np.empty(len(a.data.loops)*2, 'f'); a.data.uv_layers[0].data.foreach_get('uv', uv); uv = uv.reshape(-1, 3, 2)
    say('uv fill', uvarea(uv), uv.min(), uv.max())
    for o in ('high_h', 'high_b'): bpy.data.objects.remove(bpy.data.objects[o])
    bpy.ops.wm.save_as_mainfile(filepath=W+'low.blend'); a.data.materials.clear(); a.data.materials.append(look.clay())
    look.sheet(W+'low', views(B, 'face')+views(B, 'feet')+views(B, 'body')[2:3], cols=5, floor=B['ground']); say('done')

# ---- atlas: tufts of real hair curves, combed and clumped by Blender's own hair nodes, seen from straight above --------
TILES, TW, TH = 24, .025, .05                                # tufts in the sheet; each 2.5 x 5 cm, roots at the bottom
if stage == 'atlas':                                         # who is ignored: both beasts share the tufts
    bk.start(); s = bpy.context.scene; rng = np.random.default_rng(5); mat = bpy.data.materials.new('strand'); nt = mat.node_tree; nt.nodes.clear()
    N = nt.nodes.new; em = N('ShaderNodeEmission'); out = N('ShaderNodeOutputMaterial'); nt.links.new(em.outputs[0], out.inputs[0])
    info = N('ShaderNodeHairInfo'); geo = N('ShaderNodeNewGeometry'); rgb = N('ShaderNodeCombineColor')
    nt.links.new(info.outputs['Intercept'], rgb.inputs[0]); nt.links.new(info.outputs['Random'], rgb.inputs[1])
    z = N('ShaderNodeSeparateXYZ'); mr = N('ShaderNodeMapRange'); mr.inputs[1].default_value = -.004; mr.inputs[2].default_value = .008
    nt.links.new(geo.outputs['Position'], z.inputs[0]); nt.links.new(z.outputs[2], mr.inputs[0]); nt.links.new(mr.outputs[0], rgb.inputs[2])
    nrm = N('ShaderNodeVectorMath'); nrm.operation = 'MULTIPLY_ADD'; nrm.inputs[1].default_value = nrm.inputs[2].default_value = (.5, .5, .5); nt.links.new(geo.outputs['Normal'], nrm.inputs[0])
    f = 'procedural_hair_node_assets.blend'
    for i in range(TILES):
        kind = 'dense' if i < 12 else 'mid' if i < 19 else 'wisp'
        wide = TW*(.7 if kind != 'wisp' else .4); x = (i*2+1)*TW                                 # twice the room, so that no tuft leans into the next
        me = bpy.data.meshes.new('root'); d = .0035 if kind == 'dense' else .002
        # a strip standing on the sheet's lower edge, facing up the sheet; hair grows out of its face
        n = 8; v = []; 
        for a in range(n+1):
            q = a/n*2-1; y = .002
            v += [(x+q*wide/2, y, -d/2), (x+q*wide/2, y, d/2)]
        me.from_pydata(v, [], [(2*a+1, 2*a+3, 2*a+2, 2*a) for a in range(n)]); uv = me.uv_layers.new(name='UVMap')
        for p in me.polygons:
            for l in p.loop_indices: c = me.vertices[me.loops[l].vertex_index].co; uv.data[l].uv = ((c.x-x)/wide+.5, c.z/d+.5)
        me.update(); o = bpy.data.objects.new('root', me); s.collection.objects.link(o)
        if me.polygons[0].normal.y < 0: me.flip_normals()
        bk.only(o); bpy.ops.object.curves_empty_hair_add(); h = bpy.context.object; h.modifiers.clear()
        cnt = dict(dense=210, mid=110, wisp=26)[kind]*rng.uniform(.85, 1.15); L = TH*rng.uniform(.74, .9)
        g = lambda name, **k: bk.gn(h, bk.essentials(f, name), {a.replace('_', ' '): b for a, b in k.items()})
        g('Generate Hair Curves', Surface=o, Hair_Length=L, Control_Points=12, Density=cnt/(wide*d), Seed=i, Hair_Material=mat)
        g('Clump Hair Curves', Factor=dict(dense=.55, mid=.7, wisp=.35)[kind]*rng.uniform(.8, 1.15), Guide_Distance=TW*rng.uniform(.16, .34), Seed=i, Tip_Spread=.0012)
        g('Clump Hair Curves', Factor=.45, Guide_Distance=TW*.11, Seed=i+50, Tip_Spread=.0005)
        g('Hair Curves Noise', Distance=.0035, Scale=7., Seed=i); g('Frizz Hair Curves', Factor=.25, Distance=.0011, Seed=i)
        g('Trim Hair Curves', Replace_Length=False, Length_Factor=1., Random_Offset=TH*(.5 if kind != 'wisp' else .3), Seed=i)
        g('Set Hair Curve Profile', Radius=.000125 if kind != 'wisp' else .00015); h.data.materials.append(mat)
        o.hide_render = True
    s.render.engine = 'CYCLES'; s.cycles.samples = 48; s.cycles.use_denoising = False; s.render.film_transparent = True; s.cycles_curves.shape = 'THICK'; s.cycles.pixel_filter_type = 'BLACKMAN_HARRIS'; s.cycles.filter_width = 1.1
    s.render.resolution_x = 8192; s.render.resolution_y = 340; s.view_settings.view_transform = 'Raw'
    cam = bpy.data.objects.new('cam', bpy.data.cameras.new('cam')); s.collection.objects.link(cam); s.camera = cam; cam.data.type = 'ORTHO'; cam.data.ortho_scale = TILES*TW*2; cam.location = (TILES*TW, TH/2, .2)
    s.render.image_settings.file_format = 'OPEN_EXR'; s.render.image_settings.color_depth = '16'; maps = []
    for name, src in (('tuft', rgb.outputs[0]), ('tuft_n', nrm.outputs[0])):
        nt.links.new(src, em.inputs[0]); s.render.filepath = OUT+'work/'+name+'.exr'; bpy.ops.render.render(write_still=True)
        im = bpy.data.images.load(OUT+'work/'+name+'.exr'); a = bk.pixels(im).reshape(im.size[1], im.size[0], 4); a[..., :3] /= np.maximum(a[..., 3:], 1e-4); maps.append(a)
    out = [np.zeros((324, 4096, 4), 'f') for _ in maps]; w = 4096//TILES                       # straighten half of each lean, crop to the tile
    for i in range(TILES):
        t = [m[:, i*8192//TILES:(i+1)*8192//TILES] for m in maps]; k = t[0].shape[1]; al = t[0][..., 3]; xs = np.arange(k); off = np.array([(xs*al[y]).sum()/max(al[y].sum(), 1e-3) if al[y].sum() > 1 else np.nan for y in range(340)])
        ok = np.isfinite(off); off = np.polyval(np.polyfit(np.flatnonzero(ok), off[ok]-k/2, 2), np.arange(340)); off = np.clip(off, -90, 90)
        for y in range(324):
            sh = int(round(off[min(y+6, 339)]*.72)); src = np.arange(w)+(k-w)//2+sh; src = np.clip(src, 0, k-1)
            for o, m in zip(out, t): o[y, i*w+1:i*w+w-1] = m[min(y+6, 339), src[1:-1]]
    maps = out; say('cover', (maps[0][..., 3] > .4).mean())
    np.savez(OUT+'work/tuft.npz', data=maps[0].astype(np.float16), normal=maps[1].astype(np.float16))
    v = maps[0].copy(); v[..., :3] = (v[..., 0:1]*.6+.4)*(v[..., 1:2]*.4+.6)*v[..., 3:]; v[..., 3] = 1; nn = maps[1].copy(); nn[..., :3] = nn[..., :3]*nn[..., 3:]; nn[..., 3] = 1; v = np.concatenate([nn, v], 0)
    im = bpy.data.images.new('v', v.shape[1], v.shape[0]); im.pixels.foreach_set(v.ravel()); im.file_format = 'PNG'; im.filepath_raw = OUT+'work/tuft.png'; im.save(); say('done')

# ---- coat: cards for the shape of the fur, strands for the bake ---------------------------------------------------------
import hound_coat as coat, hound_paint as paint
def beast(): B = hound_body.BEASTS[who](); B['who'] = who; return B
def arrays(me):
    n = len(me.vertices); p = np.empty(n*3, 'f'); me.vertices.foreach_get('co', p); no = np.empty(n*3, 'f'); me.vertex_normals.foreach_get('vector', no)
    t = np.empty(len(me.loops), 'i'); me.loops.foreach_get('vertex_index', t); uv = np.empty(len(me.loops)*2, 'f'); me.uv_layers[0].data.foreach_get('uv', uv)
    return p.reshape(-1, 3), no.reshape(-1, 3), t.reshape(-1, 3), uv.reshape(-1, 3, 2)
def volume(B, vox=.003):
    lo, hi = np.minimum(B['lo'], B['hi'])-.03, np.maximum(B['lo'], B['hi'])+.03; D, lo = B['m'].grid(vox, lo, hi); return Volume(D, lo, vox)
SKINV = .70; ROW = 162/4096; ROW0 = 1-6*ROW                  # the sheet: skin below, a strip of small tiles, six rows of tufts, two shades to a row
COVER = dict(dog=(3.6, 14000), wolf=(4.0, 10400))

if stage == 'coat':
    B = beast(); bpy.ops.wm.open_mainfile(filepath=W+'low.blend'); p, no, t, uv = arrays(bpy.data.objects['skin'].data); vol = volume(B); G = coat.GUIDES[who](B); say('guides', len(G.a))
    g = G(p); col, bald, peb = paint.bare(B, p.astype(float)); L = g[:, 3]*(1-ease((bald-.15)/.5)); H = B['H']; N = B['neck']; ground = B['ground']
    nl = np.stack(N.to([p[:, k] for k in range(3)]), 1); under = 0
    if B['collar']: under = ease(1-(np.abs(nl[:, 0]-B['collar'])-.012)/.012)*(np.hypot(nl[:, 1], nl[:, 2]) < .16)   # hair lies flat beneath the collar
    if B['collar']: L = L*(1-under)
    layers, most = COVER[who]; share, top = dict(dog=(.17, .0085), wolf=(.15, .0085))[who]; wide = np.clip(L*share, .0042, top); bare = (L < .0105) | (p[:, 2] < ground+.006)
    dens = np.where(bare, 0, layers/(np.maximum(L, .006)*wide)); face = np.linalg.norm(p-H.p(2, 0, -1), axis=1) < .19; dens = dens*np.where(face, 1.25, 1)
    r = coat.scatter(p, t, dens*2.2, 11); gr = G(r); Lr = gr[:, 3]*(1-ease((paint.bare(B, r)[1]-.15)/.5))
    short = np.zeros(len(r), bool)
    if B['collar']: q = np.stack(N.to([r[:, k] for k in range(3)]), 1); Lr *= 1-ease(1-(np.abs(q[:, 0]-B['collar'])-.012)/.012)*(np.hypot(q[:, 1], q[:, 2]) < .16); up = q[:, 0]-B['collar']; Lr = np.where((up > 0) & (np.hypot(q[:, 1], q[:, 2]) < .16), np.minimum(Lr, np.maximum(up-.011, 0)/1.15), Lr); short = (up > 0) & (up < .07) & (np.hypot(q[:, 1], q[:, 2]) < .16)      # neck hair ends above the collar
    shin = r[:, 2] < (.36-.10*ease((r[:, 1]-.1)/.1) if who == 'wolf' else -1); shin |= (who == 'dog') & (Lr < .024)                   # painted only: lower legs and feet
    ok = ~shin | (np.linalg.norm(r-H.p(2, 0, -1), axis=1) < .19) | (B['m'].at(r, {'tail'}) < .006); ok &= Lr > np.where(np.linalg.norm(r-H.p(2, 0, -1), axis=1) < .19, .006, np.where(short, .006, .0115)); r, gr, Lr = r[ok], gr[ok], Lr[ok]; pool = (r, gr, Lr); k = coat.thin(r, .50*np.sqrt(np.maximum(Lr, .008)*np.clip(Lr*share, .0042, top)/layers)*1.15*np.where(B['m'].at(r, {'tail'}) < .004, .72 if who == 'wolf' else 1, 1), 3); r, gr, Lr = r[k], gr[k], Lr[k]
    if len(r) > most: r, gr, Lr = r[:most], gr[:most], Lr[:most]                                          # thin() keeps a random order
    from mathutils.kdtree import KDTree                                                                   # where the flow parts, as on the point of the shoulder, no hair passes: root more there
    lie = coat.walk(vol, G, r, vol.n(r), Lr, gr[:, 4], gr[:, 5], 4, np.zeros(len(r)), 5)[0][:, 1:].reshape(-1, 3); kd = KDTree(len(lie)); [kd.insert(x, i) for i, x in enumerate(lie)]; kd.balance()
    gap = np.array([kd.find(x)[2] for x in pool[0]]); j = np.flatnonzero(gap > np.maximum(.0045, .12*pool[2]));
    if B['collar']: j = j[np.abs(N.to([pool[0][j, k] for k in range(3)])[0]-B['collar']) > .055]                 # never over the collar
    j = j[coat.thin(pool[0][j], np.full(len(j), .0036), 5)][:dict(dog=350, wolf=300)[who]]; say('parted', len(j)); r, gr, Lr = (np.concatenate([a, x[j]]) for a, x in zip((r, gr, Lr), pool))
    rng = np.random.default_rng(7); n = len(r); nr = vol.n(r); L1 = Lr*1.18*np.exp(rng.normal(0, .14, n)); lift = gr[:, 4]*rng.uniform(.7, 1.2, n); roll = rng.normal(0, .12, n)
    pts, nrm = coat.walk(vol, G, r, nr, L1, lift, gr[:, 5], 4, rng.normal(0, .13, n), 5); w = np.clip(Lr*share, .0042, top)*rng.uniform(.85, 1.3, n)
    pts[..., 2] = np.maximum(pts[..., 2], ground+.0008); way = np.diff(pts, axis=1); way /= np.maximum(np.linalg.norm(way, axis=2, keepdims=True), 1e-9); see = (way[:, 1:]*way[:, :-1]).sum(2).min(1) > .30            # no hair that has tumbled over an edge
    for E in B['eyes']:
        az, el, rr = E.sph([pts[..., k] for k in range(3)]); see &= ~((np.abs(az) < E.az+.12) & (el > -E.dn-.12) & (el < E.up+.08) & (rr < E.R*5)).any(1)
    r, gr, pts, nrm, w, roll, L1 = (x[see] for x in (r, gr, pts, nrm, w, roll, L1)); n = len(r)
    tone = np.round(paint.tone(who, r, gr[:, 6])*(paint.SHADES-1)+rng.normal(0, .55, n)).clip(0, paint.SHADES-1).astype(int); tile = rng.choice(TILES, n, p=np.r_[np.full(12, .5/12), np.full(7, .38/7), np.full(5, .12/5)])
    np.savez(W+'cards.npz', pts=pts, nrm=nrm, w=w, tone=tone, tile=tile, roll=roll, root=r, L=L1, cling=gr[:, 5]); say('cards', n, 'mean length', L1.mean())
    # strands: short hair everywhere the skin shows, baked into its maps
    fine = np.linalg.norm(p-H.p(2, 0, -1), axis=1) < .19; Ls = np.clip(g[:, 3]*.7, .006, .024); ws = np.where(fine, .00042, .0008); r = coat.scatter(p, t, np.where(bald > .85, 0, 4.2/(Ls*ws)), 12); gr = G(r); bd = paint.bare(B, r)[1]; keep = rng.random(len(r)) > ease(bd*1.5-.1); r, gr, bd = r[keep], gr[keep], bd[keep]
    r = vol.drop(r, 2); n = len(r); fine = np.linalg.norm(r-H.p(2, 0, -1), axis=1) < .19; Ls = np.clip(gr[:, 3]*.7, .006, .024)*rng.uniform(.6, 1.25, n)*(1-.55*bd); say('strands', n)
    a, b = coat.walk(vol, G, r, vol.n(r), Ls, np.clip(gr[:, 4], .12, .3)*rng.uniform(.5, 1.3, n), np.ones(n), 3, rng.normal(0, .15, n), 5, base=-.0003); rim = paint.bare(B, a[:, -1].astype(float))[1] < .4; r, gr, a, b, fine = (x[rim] for x in (r, gr, a, b, fine)); n = len(r); say('walked', n)          # none that ends on a lid or the nose
    c = paint.tone(who, r, gr[:, 6]); c = np.clip(c+rng.normal(0, .03+.05*c), 0, 1)
    np.savez(W+'strands.npz', pts=a.astype('f'), nrm=b.astype('f'), c=c.astype('f'), w=np.where(fine, .00042, .0008).astype('f'), r=rng.random(n).astype('f')); say('done')

def ribbon(pts, nrm, w, roll, taper):
    """Strips along each line of points. taper: width share at each point. Returns points, quads, unit widths."""
    n, k = pts.shape[:2]; t = np.gradient(pts, axis=1); t /= np.maximum(np.linalg.norm(t, axis=2, keepdims=True), 1e-9); s = np.cross(t, nrm); s = s*.25+s.mean(1, keepdims=True)*.75; s -= t*(s*t).sum(2, keepdims=True); s /= np.maximum(np.linalg.norm(s, axis=2, keepdims=True), 1e-9)
    up = np.cross(s, t); c, si = np.cos(roll)[:, None, None], np.sin(roll)[:, None, None]; s, up = s*c+up*si, up*c-s*si; h = (w[:, None]*np.array(taper)[None])[..., None]/2
    v = np.stack([pts-s*h, pts+s*h], 2).reshape(-1, 3); i = (np.arange(n)[:, None]*k*2+np.arange(k-1)[None]*2).ravel(); return v, np.stack([i, i+1, i+3, i+2], 1), up

# ---- bake: the high skin with its strands onto the game's skin ------------------------------------------------------------
if stage == 'bake':
    bk.start(); B = beast(); bpy.ops.wm.open_mainfile(filepath=W+'low.blend'); bpy.ops.ed.undo_push(message='init'); bk_gpu = bpy.context.scene; bk_gpu.render.engine = 'CYCLES'; bk_gpu.cycles.device = 'GPU'
    P = bpy.context.preferences.addons['cycles'].preferences; P.compute_device_type = 'OPTIX'; P.get_devices()
    for d in P.devices: d.use = d.type == 'OPTIX'
    lo = bpy.data.objects['skin']; lo.data.materials.clear()
    for l in lo.data.uv_layers[0].data: l.uv.y *= SKINV
    f = np.load(W+'form.npz'); G = coat.GUIDES[who](B); his = []
    mat = bpy.data.materials.new('high'); nt = mat.node_tree; bs = nt.nodes['Principled BSDF']; at_ = nt.nodes.new('ShaderNodeAttribute'); at_.attribute_name = 'Col'; nt.links.new(at_.outputs['Color'], bs.inputs['Base Color'])
    pe = nt.nodes.new('ShaderNodeAttribute'); pe.attribute_name = 'pebble'; vo = nt.nodes.new('ShaderNodeTexVoronoi'); vo.inputs['Scale'].default_value = 620; mu = nt.nodes.new('ShaderNodeMath'); mu.operation = 'MULTIPLY'; co = nt.nodes.new('ShaderNodeNewGeometry')
    nt.links.new(co.outputs['Position'], vo.inputs['Vector']); nt.links.new(vo.outputs['Distance'], mu.inputs[0]); nt.links.new(pe.outputs['Fac'], mu.inputs[1]); bu = nt.nodes.new('ShaderNodeBump'); bu.invert = True; bu.inputs['Distance'].default_value = .0009; bu.inputs['Strength'].default_value = .5
    nt.links.new(mu.outputs[0], bu.inputs['Height']); nt.links.new(bu.outputs[0], bs.inputs['Normal'])
    def colour(o, c, peb=None, gloss=None):
        o.data.attributes.new('gloss', 'FLOAT', 'POINT').data.foreach_set('value', (np.zeros(len(c)) if gloss is None else gloss).astype('f'))
        a = o.data.attributes.new('Col', 'FLOAT_COLOR', 'POINT'); a.data.foreach_set('color', np.c_[c, np.ones(len(c))].astype('f').ravel())
        if peb is not None: o.data.attributes.new('pebble', 'FLOAT', 'POINT').data.foreach_set('value', peb.astype('f'))
    for k in 'hb':
        p = f[k+'p']; o = look.mesh('hi'+k, p, f[k+'q'], mat); C, bald, peb = paint.bare(B, p); g = G(p); fur = paint.ramp(who, paint.tone(who, p, g[:, 6]))
        colour(o, paint.mix(paint.mix(C, fur*.8, .8), C, bald[:, None]), peb, np.maximum(peb*.60, bald*.30)); his.append(o)
    s = np.load(W+'strands.npz'); n = len(s['w']); rng = np.random.default_rng(1); v, q, _ = ribbon(s['pts'], s['nrm'], s['w'], rng.normal(0, .5, n), (1, .9, .7, .15)); o = look.mesh('strands', v, q, mat)
    c = paint.ramp(who, s['c'])*(.88+.24*s['r'])[:, None]; ramp = np.array([.76, .92, 1., 1.04])
    c = c[:, None, None, :]*ramp[None, :, None, None]; colour(o, np.broadcast_to(c, (n, 4, 2, 3)).reshape(-1, 3), np.zeros(n*8)); his.append(o); say('high', sum(len(o.data.polygons) for o in his))
    sc = bpy.context.scene; bpy.ops.object.select_all(action='DESELECT'); w = bpy.data.worlds.new('w'); sc.world = w; w.light_settings.distance = .035; size = 2048 if 'quick' in opt else 4096
    q, qn, _, _ = arrays(lo.data); H = B['H']; h = np.stack(H.f.to([q[:, k] for k in range(3)]), 1)/H.s; lu, lw = B['p']['lip']           # the cage thins at the lips, or the lower lip's rays start inside the upper
    off = np.where((h[:, 0] > lu[0]-1) & (np.abs(h[:, 1]) < 6) & (h[:, 0] < lu[-1]+3), np.abs(h[:, 2]-np.interp(h[:, 0], lu, lw))*H.s, 1); up = (qn*H.dir(0, 0, 1)).sum(1)*np.sign(np.interp(h[:, 0], lu, lw)-h[:, 2]); off += .01*np.clip((.45-up)/.3, 0, 1); off = .0015+((.0055 if who == 'dog' else .0032)-.0015)*np.clip((off-.0015)/.005, 0, 1)
    cage = lo.copy(); cage.data = lo.data.copy(); bpy.context.scene.collection.objects.link(cage); cage.data.vertices.foreach_set('co', (q+qn*off[:, None]).astype('f').ravel()); cage.hide_render = True
    def go(kind, name, samples, **kw):
        im = bk.new_image(name, size, deep=True); sc.cycles.samples = samples; bk.target(lo, im); bk.only(lo, *his)
        bpy.ops.object.bake(type=kind, use_selected_to_active=True, use_cage=True, cage_object=cage.name, max_ray_distance=0, margin=14, margin_type='EXTEND', use_clear=True, normal_space='TANGENT', **kw)
        a = bk.pixels(im).reshape(size, size, 4)[..., :3].astype(np.float16);  np.save(W+'bake_'+name+'.npy', a); say(name, float(a.mean())); return a
    go('NORMAL', 'normal', 4); go('AO', 'ao', 24)
    em = nt.nodes.new('ShaderNodeEmission'); nt.links.new(at_.outputs['Color'], em.inputs[0]); nt.links.new(em.outputs[0], nt.nodes['Material Output'].inputs[0]); go('EMIT', 'colour', 8); gl = nt.nodes.new('ShaderNodeAttribute'); gl.attribute_name = 'gloss'; nt.links.new(gl.outputs['Fac'], em.inputs[0]); go('EMIT', 'gloss', 2); say('done')

# ---- build: one mesh, one sheet, its keys, the FBX ------------------------------------------------------------------------
import hound_keys as keys
STRIP = (SKINV+.0035, ROW0-.0035)                            # the small tiles' band
def tube(ring, prof_uv):
    """Quads between rings of points: ring (m, k, 3), both ways closed. Returns points, quads, uv per quad corner."""
    m, k = ring.shape[:2]; q = []; uv = []
    for i in range(m):
        for j in range(k):
            q.append((i*k+j, ((i+1) % m)*k+j, ((i+1) % m)*k+(j+1) % k, i*k+(j+1) % k)); a, b = i/m, (i+1)/m; c, d = prof_uv[j], prof_uv[j+1]; uv.append(((a, c), (b, c), (b, d), (a, d)))
    return ring.reshape(-1, 3), np.array(q), np.array(uv)

def dome(c, n, r, high, seg=8, rings=3):
    a = unit(np.cross(n, (.3, .2, .9))); b = np.cross(n, a); v = [c+n*high]; uv = [(.5, .5)]
    for i in range(1, rings+1):
        t = i/rings*np.pi/2
        for j in range(seg): s = 2*np.pi*j/seg; e = np.cos(s)*a+np.sin(s)*b; v.append(c+e*r*np.sin(t)+n*high*np.cos(t)); uv.append((.5+.48*np.sin(t)*np.cos(s), .5+.48*np.sin(t)*np.sin(s)))
    q = [(0, 1+j, 1+(j+1) % seg) for j in range(seg)]
    for i in range(rings-1):
        for j in range(seg): x, y, z, w = 1+i*seg+j, 1+(i+1)*seg+j, 1+(i+1)*seg+(j+1) % seg, 1+i*seg+(j+1) % seg; q += [(x, y, z), (x, z, w)]
    return np.array(v), np.array(q), np.array(uv)

class Parts:
    """Triangles of every part with uv per corner, a normal per vertex (or none), and the skin point each vertex follows."""
    def __init__(s): s.p, s.t, s.uv, s.no, s.an, s.part, s.k = [], [], [], [], [], [], 0
    def add(s, p, t, uv, part, no=None, an=None):
        p = np.asarray(p, float); t = np.asarray(t); uv = np.asarray(uv, float)
        if t.shape[1] == 4: t = np.concatenate([t[:, [0, 1, 2]], t[:, [0, 2, 3]]]); uv = np.concatenate([uv[:, [0, 1, 2]], uv[:, [0, 2, 3]]])
        elif uv.ndim == 2: uv = uv[t]
        if no is None:
            fn = np.cross(p[t[:, 1]]-p[t[:, 0]], p[t[:, 2]]-p[t[:, 0]]); no = np.zeros_like(p)
            for k in range(3): np.add.at(no, t[:, k], fn)
            no /= np.maximum(np.linalg.norm(no, axis=1, keepdims=True), 1e-12)
        s.p.append(p); s.t.append(t+s.k); s.uv.append(uv); s.no.append(no); s.an.append(p if an is None else an); s.part.append(np.full(len(p), part)); s.k += len(p); return len(t)
    def all(s): return [np.concatenate(x) for x in (s.p, s.t, s.uv, s.no, s.an, s.part)]

def strip(x0, x1, uv): uv = np.asarray(uv, float); return np.stack([x0+(x1-x0)*uv[..., 0], STRIP[0]+(STRIP[1]-STRIP[0])*uv[..., 1]], -1)
EYE, BRONZE, CLAW, HAIR, GUM, TOOTH = (0, .0625), (.066, .0975), (.10, .13), (.133, .148), (.15, .20), (.206, .236); LEATHER = (.25, .75)

def eyes(P, B):
    for E in B['eyes']:
        v = []; uv = []; seg, rings = 20, 8; big = np.radians(84); sd = -1 if E.side > 0 else 1      # u runs to the picture's right as seen from in front
        for i in range(rings+1):
            th = big*i/rings; bulge = 1+.055*ease(1-th/.72)
            for j in range(seg):
                a = 2*np.pi*j/seg; x, y = np.sin(th)*np.cos(a), np.sin(th)*np.sin(a); v.append(E.c+E.R*bulge*(x*E.a+y*E.b+np.cos(th)*E.g)); uv.append((.5+.49*x*E.side*1., .5+.49*y))
        q = [(i*seg+j, (i+1)*seg+j, (i+1)*seg+(j+1) % seg, i*seg+(j+1) % seg) for i in range(rings) for j in range(seg)]; v, q, uv = np.array(v), np.array(q), np.array(uv)
        if np.cross(v[q[25][1]]-v[q[25][0]], v[q[25][3]]-v[q[25][0]]) @ (v[q[25][0]]-E.c) < 0: q = q[:, ::-1]
        P.add(v, q, strip(*EYE, uv)[q], 1)

def claws(P, B):
    for a, b, c, r in B['claws']:
        side = unit(np.cross(b-a, (0, 0, 1))); ring = []; seg = 7; T = np.linspace(0, 1, 6)
        for t in T:
            m = (1-t)**2*a+2*t*(1-t)*b+t*t*c; d = unit(2*(1-t)*(b-a)+2*t*(c-b)); up = np.cross(side, d); rr = r*(1-t**1.8*.88)*(1 if t > 0 else 1.1); w = np.linspace(0, 2*np.pi, seg, endpoint=False); ring.append(m+rr*(.8*np.cos(w)[:, None]*side+np.sin(w)[:, None]*up*1.1))
        v = np.concatenate(ring); q = np.array([(i*seg+j, i*seg+(j+1) % seg, (i+1)*seg+(j+1) % seg, (i+1)*seg+j) for i in range(5) for j in range(seg)])
        uv = np.array([[(j/seg, T[i]), ((j+1)/seg, T[i]), ((j+1)/seg, T[i+1]), (j/seg, T[i+1])] for i in range(5) for j in range(seg)])
        x = q[8]; q = q[:, ::-1] if np.cross(v[x[1]]-v[x[0]], v[x[3]]-v[x[0]]) @ (v[x[0]]-v[7:14].mean(0)) < 0 else q
        P.add(v, q, strip(*CLAW, uv), 2, an=np.repeat(a[None], len(v), 0))

def collar(P, B, vol):
    """A strap that follows the neck's real section, with room for the hair pressed beneath it."""
    N = B['neck']; m = 72; th = np.linspace(0, 2*np.pi, m, endpoint=False); u0 = B['collar']; dirs = np.cos(th)[:, None]*N.A[1]+np.sin(th)[:, None]*N.A[2]; tilt = u0+.010*np.sin(th); c = N.o+tilt[:, None]*N.A[0]
    def reach(off):
        r = np.full(m, .02)
        for _ in range(60): r += np.clip(-vol.d(c+N.A[0]*off+dirs*r[:, None]), -.004, .006)*.8
        k = np.fft.rfft(r); k[9:] = 0; return np.fft.irfft(k, m)
    lo, hi = reach(-.016), reach(.016); wd, tk, gap = .0168, .0042, .0052; rows = []
    for off, d in ((-wd+.0012, tk), (-wd*.5, tk+.0006), (0, tk+.0008), (wd*.5, tk+.0006), (wd-.0012, tk), (wd, tk*.6), (wd-.001, 0), (-wd+.001, 0), (-wd, tk*.6)):
        r = lo+(hi-lo)*(off/.032+.5)+gap+d; rows.append(c+N.A[0]*off+dirs*r[:, None])
    ring = np.stack(rows, 1); v, q, uv = tube(ring, [.0, .16, .31, .46, .62, .70, .78, .92, .96, 1.0]); x = q[0]
    if np.cross(v[x[1]]-v[x[0]], v[x[3]]-v[x[0]]) @ dirs[0] < 0: q = q[:, ::-1]; uv = uv[:, ::-1]
    P.add(v, q, strip(*LEATHER, uv), 3); mid = ring[:, 2]; nn = np.cross(np.roll(mid, -1, 0)-np.roll(mid, 1, 0), N.A[0]); nn /= np.linalg.norm(nn, axis=1)[:, None]; nn *= np.sign((nn*dirs).sum(1))[:, None]; rng = np.random.default_rng(2)
    for i in range(18):
        t = (i+.5+rng.normal(0, .05))/18*m; a = int(t) % m; b = (a+1) % m; f = t-int(t); pt = mid[a]*(1-f)+mid[b]*f; P.add(*(lambda v, t, uv: (v, t, strip(*BRONZE, uv)))(*dome(pt-nn[a]*.0006, unit(nn[a]*(1-f)+nn[b]*f), .0066*rng.uniform(.93, 1.06), .0044)), 3)
    k = int(np.argmin((dirs @ N.A[2]))); base = mid[k]-N.A[0]*.004+nn[k]*.002; o = base+nn[k]*.004-np.array([0, 0, .0165]); w = np.linspace(0, 2*np.pi, 20, endpoint=False); pr = np.linspace(0, 2*np.pi, 6, endpoint=False); s = unit(np.cross(nn[k], (0, 0, 1))); up = np.array([0, 0, 1.])
    ring = np.stack([o+(np.cos(w)[:, None]*s+np.sin(w)[:, None]*up)*(.0145+.0021*np.cos(a))+nn[k]*.0021*np.sin(a) for a in pr], 1); v, q, uv = tube(ring, np.linspace(0, 1, 7)); P.add(v, q, strip(*BRONZE, .3+uv*.35), 3)
    P.add(*(lambda v, t, uv: (v, t, strip(*BRONZE, uv)))(*dome(base, nn[k], .009, .006, 10)), 3)

def whiskers(P, B, vol, n=9, L=.055):
    H = B['H']; rng = np.random.default_rng(4); u = B['p']['nose'][0]
    for s in (1, -1):
        for i in range(n):
            r = vol.drop(np.array([H.p(u-1.6-2.6*(i % 3)/2-rng.uniform(0, .5), s*3.2, -1.6-.75*(i//3)-rng.uniform(0, .3))]), 8)[0]; d = H.dir(rng.uniform(-.75, -.1), s*1., rng.uniform(-.45, .15)); l = L*rng.uniform(.6, 1.15); a = np.linspace(0, 1, 5)[:, None]; c = r+d*l*a+np.array([0, 0, -1.])*l*.28*a**2+H.dir(-1, 0, 0)*l*.22*a**2
            v, q, up = ribbon(c[None], np.repeat(H.dir(0, 0, 1)[None], 5, 0)[None], np.array([.00055]), np.zeros(1), (1, .85, .65, .45, .1)); P.add(v, q, strip(*HAIR, np.tile([(.3, .3), (.6, .3), (.6, .6), (.3, .6)], (len(q), 1, 1))), 5, no=np.repeat(up.reshape(-1, 3), 2, 0), an=np.repeat(r[None], len(v), 0))

def cards(P, vol):
    d = np.load(W+'cards.npz'); L = d['L']; n0 = 0
    for k, sel in ((3, L > .062), (2, (L > .036) & (L <= .062)), (1, L <= .036)) if who == 'dog' else ((2, L > .050), (1, L <= .050)):
        i = np.flatnonzero(sel); idx = np.round(np.linspace(0, 4, k+1)).astype(int) if k != 3 else np.array([0, 1, 2, 4]); pts = d['pts'][i][:, idx]; nr = d['nrm'][i][:, idx]; n = len(i)
        v, q, up = ribbon(pts, nr, d['w'][i], d['roll'][i], {3: (.9, 1, 1, .8), 2: (.95, 1, .8), 1: (1, .85)}[k])
        t0 = (d['tile'][i]*(4096//TILES)+1.5)/4096; t1 = t0+(4096//TILES-3)/4096; flip = np.random.default_rng(3).random(n) < .5; t0, t1 = np.where(flip, t1, t0), np.where(flip, t0, t1); v0 = ROW0+(d['tone'][i]//2)*ROW+.0006; t0, t1 = (x/2+d['tone'][i] % 2*.5 for x in (t0, t1)); tv = idx/4*(ROW-.0014)
        uv = np.stack([np.stack([np.stack([t0, v0+tv[j]], 1), np.stack([t1, v0+tv[j]], 1), np.stack([t1, v0+tv[j+1]], 1), np.stack([t0, v0+tv[j+1]], 1)], 1) for j in range(k)], 1).reshape(-1, 4, 2)
        no = np.nan_to_num(.96*nr+.04*up)+(0, 0, 1e-6); no /= np.linalg.norm(no, axis=2, keepdims=True); no = np.repeat(no.reshape(-1, 3), 2, 0); q0 = q[0::1]
        fn = np.cross(v[q[:, 1]]-v[q[:, 0]], v[q[:, 3]]-v[q[:, 0]]); bad = np.einsum('ij,ij->i', fn, no[q[:, 0]]) < 0; bad = np.repeat(bad.reshape(n, k).mean(1) > .5, k); q[bad] = q[bad][:, ::-1]; uv[bad] = uv[bad][:, ::-1]
        n0 += P.add(v, q, uv, 4, no=no, an=np.repeat(d['root'][i], (k+1)*2, 0))
    return n0

def sheet_maps(B, size=4096):
    """Colour (with the tufts' alpha) and normal maps, composed from the bakes and the painted tiles."""
    def mend(a, name):                                                        # rays that met nothing are pure black: take the neighbours' value
        n = len(a); miss = np.argwhere(a.max(2) < .004); miss = miss[(miss > 0).all(1) & (miss < n-1).all(1)]
        for _ in range(8 if name in ('ao', 'colour') else 0):
            v = np.stack([a[miss[:, 0]+y, miss[:, 1]+x] for y, x in ((0, 1), (0, -1), (1, 0), (-1, 0))]); ok = v.max(2) >= .004; c = ok.sum(0); f = c > 0; a[miss[f, 0], miss[f, 1]] = (v*ok[..., None]).sum(0)[f]/c[f, None]; miss = miss[~f]
        return a
    def up(name): a = mend(np.load(W+'bake_'+name+'.npy').astype('f'), name); k = size//len(a); return a.repeat(k, 0).repeat(k, 1) if k > 1 else a
    col = up('colour'); ao = up('ao')[..., :1]; nor = up('normal'); C = np.ones((size, size, 4), 'f'); Nm = np.empty((size, size, 3), 'f'); Nm[:] = (.5, .5, 1); y = int(SKINV*size)
    dead = ao[:y].sum(2) <= 0; hit = ~dead; C[:y, :, :3] = col[:y]*(1-.5*(1-np.clip(ao[:y]*1.3, 0, 1))); C[:y][dead, :3] = C[:y][hit, :3][::97].mean(0); n = nor[:y]*2-1; n[dead] = (0, 0, 1); Nm[:y] = n*.5+.5
    d = np.load(OUT+'work/tuft.npz'); T = d['data'].astype('f'); Tn = d['normal'].astype('f'); w = size//TILES
    al = np.clip(T[..., 3]*1.45, 0, 1); yy = np.linspace(0, 1, 324)[:, None]; al *= np.clip((yy-.13*np.where(T[..., 3] > .02, T[..., 1], .5))/.035, 0, 1); al[:, ::w] = 0; al[:, w-1::w] = 0
    root, rnd = T[..., 0], T[..., 1]; m = T[..., 3] > .02
    tn = Tn[..., :3]*2-1
    for i in range(TILES): s = (slice(None), slice(i*w, i*w+w)); k = T[s][..., 3:]; mean = (tn[s]*k).sum((0, 1))/max(k.sum(), 1); tn[s] = tn[s]-(mean-np.array([0, 0, mean[2]]))
    tn[..., :2] *= .45; tn[..., 2] = np.maximum(tn[..., 2], .35); tn /= np.linalg.norm(tn, axis=2, keepdims=True); tn[~m] = (0, 0, 1); yy = np.linspace(0, 1, 324)[:, None]; root = np.where(m, root, yy); rnd = np.where(m, rnd, .5)
    half = lambda x: (x[0::2, 0::2]+x[1::2, 0::2]+x[0::2, 1::2]+x[1::2, 1::2])/4          # two shades share a row, at half size
    k = (.90+.14*ease(root/.8))*(.86+.28*rnd); k /= (k*al).sum()/al.sum(); k, al, tn = half(k), half(al), half(tn); h2, w2 = k.shape
    q, _, tri, uv = arrays(bpy.data.objects['skin'].data) if 'skin' in bpy.data.objects else SKIN; fur = np.unique(tri); at_uv = np.zeros((len(q), 2)); at_uv[tri.ravel()] = uv.reshape(-1, 2)      # how bright the baked skin came out beside its ramp
    g = coat.GUIDES[who](B)(q); ok = paint.bare(B, q.astype(float))[1] < .05; px = (at_uv*(1, SKINV)*size).astype(int).clip(8, size-9); sm = np.mean([C[px[:, 1]+a, px[:, 0]+b, :3] for a in range(-6, 7, 3) for b in range(-6, 7, 3)], 0)
    gain = np.median((sm/paint.ramp(who, paint.tone(who, q, g[:, 6])))[ok], 0); say('skin over ramp', gain.round(3))
    for r in range(paint.SHADES):
        y0 = int(round((ROW0+r//2*ROW)*size)); x0 = r % 2*(size//2); s = (slice(y0, y0+h2), slice(x0, x0+w2)); C[y0:y0+h2, x0:x0+size//2, :3] = c = paint.ramp(who, r/(paint.SHADES-1))*gain; C[y0:y0+h2, x0:x0+size//2, 3] = 0; C[s][..., :3] = c*k[..., None]; C[s][..., 3] = al; Nm[s] = tn*.5+.5
    a, b = int(STRIP[0]*size), int(STRIP[1]*size); h = b-a; C[int(SKINV*size):int(ROW0*size), :, :3] = paint.lin(60, 48, 40)
    def put(span, c, nrm=None):
        x0, x1 = int(span[0]*size), int(span[1]*size); iy = np.linspace(0, len(c)-1, h).astype(int); ix = np.linspace(0, c.shape[1]-1, x1-x0).astype(int); C[a:b, x0:x1, :3] = c[iy][:, ix]
        for e in range(1, 9): C[a:b, max(x0-e, 0), :3] = C[a:b, x0, :3]; C[a:b, x1-1+e, :3] = C[a:b, x1-1, :3]
        if nrm is not None: Nm[a:b, x0:x1] = nrm[iy][:, ix]*.5+.5
    put(EYE, paint.eye_tile(who)); c, H = paint.bronze_tile(); put(BRONZE, c, paint.normal_from(H, .6)); c, H = paint.leather_tile(); put(LEATHER, c, paint.normal_from(H, 1.1))
    g = np.linspace(0, 1, 64)[:, None, None]*np.ones((1, 32, 1)); put(CLAW, paint.mix(paint.lin(52, 44, 40), paint.lin(128, 110, 92), ease(g*1.2-.1))*(1+.12*vnoise(np.stack(np.mgrid[0:64, 0:32, 0:1], -1).reshape(-1, 3)*np.array([.1, .6, 1]), 3).reshape(64, 32, 1)))
    put(HAIR, np.ones((4, 4, 3))*(paint.lin(214, 206, 190) if who == 'dog' else paint.lin(60, 56, 52))); put(GUM, np.ones((4, 4, 3))*paint.lin(*((128, 62, 56) if who == 'dog' else (112, 74, 68)))); put(TOOTH, paint.mix(paint.lin(168, 138, 92), paint.lin(222, 211, 184), ease(g*2))); a0, b0 = int(SKINV*size), int(ROW0*size)
    C[a0:a, :, :3] = C[a, :, :3]; C[b:b0, :, :3] = C[b-1, :, :3]; C[..., :3] = paint.srgb(C[..., :3])
    M = np.zeros((size, size, 4), 'f'); M[..., 3] = .16; M[..., 1] = 1; M[:y, :, 3] = np.maximum(.16, up('gloss')[:y, :, 0])         # URP's metallic (red) and smoothness (alpha)
    for span, me_, sm in ((EYE, 0, .93), (CLAW, 0, .45), (LEATHER, 0, .38), (BRONZE, .85, .55), (GUM, 0, .7), (TOOTH, 0, .6)): M[a:b, int(span[0]*size):int(span[1]*size), 0] = me_; M[a:b, int(span[0]*size):int(span[1]*size), 3] = sm
    name = dict(dog='Hwita', wolf='WolfStand')[who]; files = []
    for suffix, arr in (('_Mask', M[::4, ::4]), ('', C), ('_Normal', np.dstack([Nm, np.ones((size, size), 'f')]))):
        im = bpy.data.images.new(name+suffix, len(arr), len(arr), alpha=True, is_data=True); im.alpha_mode = 'STRAIGHT'; im.pixels.foreach_set(np.clip(arr, 0, 1).astype('f').ravel()); im.file_format = 'PNG'; im.filepath_raw = OUT+name+suffix+'.png'; im.save(); files.append(im.filepath_raw)
    return files

if stage == 'build':
    B = beast(); bpy.ops.wm.open_mainfile(filepath=W+'low.blend'); p, no, t, uv = arrays(bpy.data.objects['skin'].data); uv = uv*(1, SKINV); vol = volume(B); P = Parts(); count = dict(skin=P.add(p, t, uv, 0, no=no)); eyes(P, B); claws(P, B)
    if B['collar']: collar(P, B, vol)
    if 'extra' in B: B['extra'](P, B, strip, GUM, CLAW, TOOTH)
    whiskers(P, B, vol, *((9, .055) if who == 'dog' else (6, .06))); count['cards'] = cards(P, vol); p, t, uv, no, an, part = P.all(); say('triangles', len(t), count)
    SKIN = arrays(bpy.data.objects['skin'].data)
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    name = dict(dog='Hwita', wolf='WolfStand')[who]; mat = bpy.data.materials.new('Wolfhound' if who == 'dog' else 'GreyWolf'); o = look.mesh(name, p, t, mat); me = o.data; me.uv_layers.new(name='UVMap').data.foreach_set('uv', uv.reshape(-1).astype('f'))
    me.normals_split_custom_set_from_vertices(no.astype('f').tolist()); o.shape_key_add(name='Basis'); K = keys.KEYS[who](B, p, an, part)
    for k, q in K.items():
        assert np.isfinite(q).all(), k; o.shape_key_add(name=k).data.foreach_set('co', q.astype('f').ravel()); mv = np.linalg.norm(q-p, axis=1); say(k, 'moves', int((mv > 1e-4).sum()), 'most', round(float(mv.max()), 4))
    for k in me.shape_keys.key_blocks: k.value = 0
    o.active_shape_key_index = 0
    if 'maps' in opt or not os.path.exists(OUT+name+'.png'): say(sheet_maps(B))
    bpy.context.view_layer.update(); bk.only(o); fbx = OUT+dict(dog='HwitaRest', wolf='WolfStand')[who]+'.fbx'
    bpy.ops.export_scene.fbx(filepath=fbx, use_selection=True, object_types={'MESH'}, bake_anim=False, apply_scale_options='FBX_SCALE_UNITS', axis_forward='-Z', axis_up='Y', use_mesh_modifiers=False, add_leaf_bones=False, path_mode='STRIP')   # the old file's own call
    say(fbx, os.path.getsize(fbx)//1024, 'KB', 'bounds', p.min(0).round(3), p.max(0).round(3))

# ---- shots: what the game gets, from the exported files --------------------------------------------------------------------
if stage == 'shots':
    import studio; studio.setup(); name, f = dict(dog=('Hwita', 'HwitaRest'), wolf=('WolfStand', 'WolfStand'))[who]; bpy.ops.import_scene.fbx(filepath=OUT+f+'.fbx'); o = next(o for o in bpy.context.scene.objects if o.type == 'MESH'); m = studio.surface('coat', OUT+name+'.png', OUT+name+'_Normal.png', .78, strength=1., alpha=True); nt = m.node_tree; b = nt.nodes['Principled BSDF']; a = b.inputs['Alpha'].links[0].from_socket
    clip = nt.nodes.new('ShaderNodeMath'); clip.operation = 'GREATER_THAN'; clip.inputs[1].default_value = .4; nt.links.new(a, clip.inputs[0]); nt.links.new(clip.outputs[0], b.inputs['Alpha']); o.data.materials.clear(); o.data.materials.append(m); assert not any(k.value for k in o.data.shape_keys.key_blocks[1:]), 'a key is on at rest'
    for x in ARG[2:]:
        if '=' in x: k, v = x.split('='); o.data.shape_keys.key_blocks[k].value = float(v)
    s = bpy.context.scene; s.cycles.transparent_max_bounces = 48
    if 'mask' in opt:
        im = nt.nodes.new('ShaderNodeTexImage'); im.image = bpy.data.images.load(OUT+name+'_Mask.png'); im.image.colorspace_settings.name = 'Non-Color'; im.image.alpha_mode = 'CHANNEL_PACKED'; iv = nt.nodes.new('ShaderNodeMath'); iv.operation = 'SUBTRACT'; iv.inputs[0].default_value = 1; nt.links.new(im.outputs['Alpha'], iv.inputs[1]); nt.links.new(iv.outputs[0], b.inputs['Roughness'])
        sp = nt.nodes.new('ShaderNodeSeparateColor'); nt.links.new(im.outputs['Color'], sp.inputs[0]); nt.links.new(sp.outputs[0], b.inputs['Metallic'])
    if 'final' in opt: print('MODEL', o.name, len(o.data.polygons), studio.bounds([o])); studio.shoot([o], OUT+('after_dog' if who == 'dog' else 'wolf'), {'dog': {'full': ((.75, -1, .38), (.5, .5, .42), 1.25), 'face': ((.6, -1, .1), (.55, .17, .72), .46)}, 'wolf': {'full': ((.9, -1, .22), (.5, .5, .46), 1.12), 'face': ((.55, -1, .06), (.5, .10, .74), .42)}}[who])
    else:
        B = beast(); tag = ''.join(x.split('=')[0] for x in ARG[2:] if '=' in x)
        for k in opt & {'body', 'face', 'feet', 'neck'} or {'body', 'face', 'feet'}: look.sheet(W+'shot_'+k+tag, views(B, k), floor=B['ground'], samples=48, **(dict(cols=2, size=(960, 760), sun=6) if k == 'neck' else {}))
    say('done')

# ---- check: the exported file against the game's contract, beside the old dog --------------------------------------------------
if stage == 'check':
    old = os.path.join(os.path.dirname(os.path.abspath(__file__)), *'../../../unity/Assets/_Wolf/Art/Field/HwitaRest.fbx'.split('/')); new = OUT+dict(dog='HwitaRest', wolf='WolfStand')[who]+'.fbx'; got = []
    want, most = dict(dog=(['Inhale', 'Listen', 'Twitch', 'Blink'], 90000), wolf=(['Inhale', 'Blink', 'Gather', 'Reach', 'Snap', 'Lower'], 45000))[who]
    for f in (old, new):
        bk.start(); [bpy.data.objects.remove(o) for o in list(bpy.data.objects)]; bpy.ops.import_scene.fbx(filepath=f); obs = list(bpy.context.scene.objects); o = obs[0]; me = o.data; me.calc_loop_triangles(); kb = me.shape_keys.key_blocks
        P = {k.name: (lambda a: (k.data.foreach_get('co', a), a.reshape(-1, 3))[1])(np.empty(len(me.vertices)*3, 'f')) for k in kb}; p = P['Basis']
        got.append(dict(objects=len(obs), name=o.name, loc=tuple(round(x, 4) for x in o.location), rot=tuple(round(x, 4) for x in o.rotation_euler), scale=tuple(round(x, 4) for x in o.scale), slots=len(me.materials), uv=[u.name for u in me.uv_layers], tris=len(me.loop_triangles), verts=len(me.vertices), keys=[k.name for k in kb][1:], rest=[round(k.value, 2) for k in kb][1:], lo=p.min(0).round(3).tolist(), hi=p.max(0).round(3).tolist())); print(got[-1])
    a, b = got; assert b['objects'] == 1 and b['slots'] == 1 and b['keys'] == want and b['tris'] <= most and not any(b['rest']); assert all(a[k] == b[k] for k in ('loc', 'rot', 'scale', 'uv'))
    if who == 'dog': sa, sb = (np.array(x['hi'])-x['lo'] for x in got); print('size old', sa, 'new', sb, 'ratio', (sb/sa).round(3)); assert (abs(sb/sa-1) < .11).all()
    # limbs keep their length: skin points on each bone stay as far from each other as they were; the lids leave no ball showing
    B = beast()
    if who == 'wolf':
        s = (np.abs(p[:, 0]) < .06) & (-p[:, 1] > .14) & (-p[:, 1] < .30); print('withers, fur and all', round(float(np.percentile(p[s, 2], 99)), 3), 'lowest', round(float(p[:, 2].min()), 4))
        for q in 'LR':
            for n, (i, j) in dict(forearm=('arm', 'past'), shin=('tib', 'met')).items():
                sd = 1 if q == 'L' else -1; A, C = (np.array(at(.085*sd, *B['joints'][q][k])) for k in (i, j)); ends = [np.argsort(np.linalg.norm(p-(A*(1-t)+C*t), axis=1))[:12] for t in (.3, .8)]; d = {k: float(np.linalg.norm(v[ends[0]].mean(0)-v[ends[1]].mean(0))) for k, v in P.items()}
                worst = max(abs(d[k]/d['Basis']-1) for k in ('Gather', 'Reach', 'Snap', 'Lower')); print(n, q, {k: round(v, 3) for k, v in d.items()}); assert worst < .12, (n, q, worst)
    im = {s: bpy.data.images.load(OUT+dict(dog='Hwita', wolf='WolfStand')[who]+s+'.png') for s in ('', '_Normal', '_Mask')}; print({k or 'colour': tuple(v.size) for k, v in im.items()}); px = np.empty(np.prod(im[''].size)*4, 'f'); im[''].pixels.foreach_get(px); px = px.reshape(-1, 4); clear = px[:, 3] < .05
    print('clear texels', round(float(clear.mean()), 3), 'their mean colour', px[clear, :3].mean(0).round(2), 'opaque mean', px[~clear, :3].mean(0).round(2)); assert px[clear, :3].mean() > .15; say('contract ok')
