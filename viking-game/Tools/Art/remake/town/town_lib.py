"""A small carpenter's shop: boards, posts, straw and straps, built in the game's own space (x right, y up, z ahead; metres).
Every corner carries its normal, a UV in metres and a paint: tone (a), moss (g), soot or mud (b). Sky seen (r) is baked last."""
import bpy, math, os, zlib, numpy as np
HERE = os.path.dirname(os.path.abspath(__file__)); V = lambda *a: np.array(a, float); UP = V(0, 1, 0)
def unit(a): a = np.asarray(a, float); return a/np.maximum(np.linalg.norm(a, axis=-1, keepdims=True), 1e-9)
def rng(*k): return np.random.default_rng(zlib.crc32(repr(k).encode()))
def step(a, b, x): t = np.clip((x-a)/(b-a), 0, 1); return t*t*(3-2*t)
def wave(p, f, seed=0):
    """Soft noise about -1..1 at points p (.., 3), f features a metre."""
    r = rng('wave', seed); k = unit(r.normal(size=(7, 3)))*f*r.uniform(.6, 1.7, (7, 1))*6.28; return np.sin(p@k.T+r.random(7)*6.28).mean(-1)*1.7

class Shop:
    def __init__(s, q=0): s.q = q; s.f = []; s.names = []; s.paint = dict(tone=.5, moss=0, soot=0); s.off = 0
    def m(s, name):
        if name not in s.names: s.names.append(name)
        return s.names.index(name)
    def quads(s, P, N, U, mat, tone=None, moss=None, soot=None):
        """P (n,4,3) wound outward, N (n,4,3), U (n,4,2)."""
        P = np.asarray(P, float).reshape(-1, 4, 3); n = len(P); full = lambda a, k: np.broadcast_to(np.asarray(s.paint[k] if a is None else a, float).reshape(-1, 1) if np.ndim(a) == 1 else np.asarray(s.paint[k] if a is None else a, float), (n, 4))
        s.f.append((P, np.broadcast_to(N, (n, 4, 3)), np.asarray(U, float).reshape(-1, 4, 2), np.stack([np.ones((n, 4)), full(moss, 'moss'), full(soot, 'soot'), full(tone, 'tone')], -1), np.full(n, s.m(mat))))
    def grid(s, P, U, mat, N=None, flip=False, **paint):
        """A sheet P (a,b,3); outward is d/da x d/db."""
        P = np.asarray(P, float); U = np.asarray(U, float)
        if N is None: N = unit(np.cross(np.gradient(P, axis=0), np.gradient(P, axis=1)))*(-1 if flip else 1)
        c = lambda A: np.stack([A[:-1, :-1], A[1:, :-1], A[1:, 1:], A[:-1, 1:]], 2).reshape(-1, 4, *A.shape[2:])
        q = {k: c(np.broadcast_to(v, P.shape[:2])) for k, v in paint.items()}; A, B, C = c(P), c(N), c(U)
        if flip: A, B, C = A[:, ::-1], B[:, ::-1], C[:, ::-1]; q = {k: v[:, ::-1] for k, v in q.items()}
        s.quads(A, B, C, mat, **q)
    def board(s, a, b, w, t, side, mat='OakGrey', ch=.012, seg=None, seed=None, warp=.006, taper=1., tone=None, ends=True, bow=None, **paint):
        """Hewn timber from a to b, w wide along 'side', t thick; grain runs its length. taper scales the b end; bow pushes the middle (vector)."""
        a, b = np.asarray(a, float), np.asarray(b, float); s.off += 1; r = rng(seed if seed is not None else s.off, np.round(a, 2).tolist(), np.round(b, 2).tolist()); L = np.linalg.norm(b-a); d = (b-a)/L; side = unit(side-d*np.dot(side, d)); up = np.cross(d, side)
        n = 1 if s.q else (seg or max(1, int(round(L/.75)))); n = max(n, 4 if bow is not None and s.q < 2 else 1); x, y = w/2, t/2; c = min(ch, x*.6, y*.6)
        if s.q or ch <= 0: sec = np.array([(-x, -y), (x, -y), (x, y), (-x, y)]); face = np.array([(0, -1), (1, 0), (0, 1), (-1, 0)], float); edge = [(0, 1, 0, 0), (1, 2, 1, 1), (2, 3, 2, 2), (3, 0, 3, 3)]
        else: sec = np.array([(-x+c, -y), (x-c, -y), (x, -y+c), (x, y-c), (x-c, y), (-x+c, y), (-x, y-c), (-x, -y+c)]); face = np.array([(0, -1), (1, 0), (0, 1), (-1, 0)], float); edge = [(0, 1, 0, 0), (1, 2, 0, 1), (2, 3, 1, 1), (3, 4, 1, 2), (4, 5, 2, 2), (5, 6, 2, 3), (6, 7, 3, 3), (7, 0, 3, 0)]
        k = np.linspace(0, 1, n+1); wob = r.normal(0, warp, (n+1, len(sec), 2))*(0 if s.q else 1); arc = np.sin(np.pi*k)[:, None]*(np.zeros(3) if bow is None else np.asarray(bow, float)); size = (1+(taper-1)*k)[:, None, None]
        S = sec[None]*size+wob*np.minimum(1, np.array([w, t])*4); R = a+d*(k[:, None]*L)[:, None]+arc[:, None]+S[..., :1]*side+S[..., 1:]*up; u0, v0 = r.random(2)*7; tn = float(np.clip(r.normal(.5, .19), .05, .95)) if tone is None else tone
        run = np.r_[0, np.cumsum(np.linalg.norm(np.diff(sec, axis=0, append=sec[:1]), axis=1))]; Nf = face[:, :1]*side+face[:, 1:]*up
        for i, (p, q, np_, nq) in enumerate(edge):
            P = np.stack([R[:-1, p], R[:-1, q], R[1:, q], R[1:, p]], 1); N = np.stack([Nf[np_], Nf[nq], Nf[nq], Nf[np_]]); U = np.stack([np.stack([np.full(n, u0+run[i]), v0+k[:-1]*L], 1), np.stack([np.full(n, u0+run[i+1]), v0+k[:-1]*L], 1), np.stack([np.full(n, u0+run[i+1]), v0+k[1:]*L], 1), np.stack([np.full(n, u0+run[i]), v0+k[1:]*L], 1)], 1)
            s.quads(P, N, U, mat, tone=tn, **paint)
        if ends and s.q < 2:
            for e, sgn in ((0, -1), (n, 1)):
                q = R[e]; o = q.mean(0); m_ = len(q)
                for i in range(0, m_, 2):
                    j, l = (i+1) % m_, (i+2) % m_; P = np.stack([o, q[i], q[j], q[l]]) if m_ > 4 or i % 2 == 0 else None
                    if P is None: continue
                    if sgn < 0: P = P[::-1]
                    U = np.stack([(P-o)@side*1.+u0, (P-o)@up*.4+v0], 1); s.quads(P[None], np.broadcast_to(d*sgn, (4, 3)), U[None], mat, tone=tn*.7, **paint)
    def pole(s, pts, r0, r1=None, mat='OakGrey', k=8, lump=.05, tone=.5, seed=0, closed=False, cap=True, vlen=None, **paint):
        """A round timber, rod or iron bar through pts."""
        p = np.asarray(pts, float); n = len(p); k = {0: k, 1: max(4, k//2), 2: 3}[s.q]; r1 = r0 if r1 is None else r1; rad = np.linspace(r0, r1, n) if np.ndim(r0) == 0 else np.asarray(r0, float); T = unit(np.gradient(p, axis=0)) if not closed else unit(np.roll(p, -1, 0)-np.roll(p, 1, 0)); ref = V(0, 0, 1) if abs(T[0][2]) < .8 else UP; A = unit(np.cross(T, ref)); B = np.cross(T, A)
        th = np.linspace(0, 2*np.pi, k+1); rr = rng('pole', seed, np.round(p[0], 2).tolist()); w = 1+lump*rr.normal(size=(n, k)); w = np.c_[w, w[:, :1]]; D = np.cos(th)[None, :, None]*A[:, None]+np.sin(th)[None, :, None]*B[:, None]; P = p[:, None]+D*(rad[:, None]*w)[..., None]
        L = np.r_[0, np.cumsum(np.linalg.norm(np.diff(p, axis=0), axis=1))]; U = np.stack(np.broadcast_arrays(th[None]*max(rad.max(), .02)+rr.random()*3, L[:, None]+rr.random()*3), -1)
        if closed: P = np.concatenate([P, P[:1]]); D = np.concatenate([D, D[:1]]); U = np.concatenate([U, U[-1:]+[0, L[-1]/n]])
        s.grid(P, U, mat, N=D, flip=True, tone=tone, **paint)
        if cap and not closed and s.q < 2:
            for e, g in ((0, -1), (-1, 1)):
                for i in range(0, k, 2): q = np.stack([p[e], P[e, i], P[e, (i+1)], P[e, min(i+2, k)]]); q = q if g > 0 else q[::-1]; s.quads(q[None], np.broadcast_to(T[e]*g, (4, 3)), (q-p[e])[None][..., :2], mat, tone=tone, **paint)
    def ball(s, c, r, mat, k=10, lump=0, seed=0, **paint):
        """An ellipsoid; r scalar or 3."""
        k = max(5, k >> s.q); a = np.linspace(0, np.pi, k//2+2); b = np.linspace(0, 2*np.pi, k+1); D = np.stack([np.sin(a)[:, None]*np.cos(b), np.cos(a)[:, None]*np.ones(k+1), np.sin(a)[:, None]*np.sin(b)], -1); f = 1+lump*wave(D*1.+np.asarray(c)*3, .8, seed)[..., None]; r = np.broadcast_to(np.asarray(r, float), 3); P = np.asarray(c)+D*r*f
        s.grid(P, np.stack(np.broadcast_arrays(b[None]*r.max(), a[:, None]*r.max()), -1), mat, N=unit(D/r), flip=True, **paint)
    def lathe(s, c, prof, mat, k=16, **paint):
        """prof: (radius, height) from the foot up, outside."""
        prof = np.array(prof, float); k = max(6, k >> s.q); b = np.linspace(0, 2*np.pi, k+1); t = np.gradient(prof, axis=0); n = unit(np.stack([t[:, 1], -t[:, 0]], 1)); L = np.r_[0, np.cumsum(np.hypot(*np.diff(prof, axis=0).T))]
        P = np.asarray(c)+np.stack([prof[:, :1]*np.cos(b), prof[:, 1:]*np.ones(k+1), prof[:, :1]*np.sin(b)], -1); N = np.stack([n[:, :1]*np.cos(b), n[:, 1:]*np.ones(k+1), n[:, :1]*np.sin(b)], -1); s.grid(P, np.stack(np.broadcast_arrays(b[None]*prof[:, 0].max(), L[:, None]), -1), mat, N=N, flip=False, **paint)
    def strip(s, a, b, w, side, row, at=0., out=.012, mat='Carved', tone=.5, **paint):
        """A carved panel a to b, w wide, facing side x (b-a) ... pattern row 0-3 of the carved sheet; 'at' metres along the pattern."""
        a, b = np.asarray(a, float), np.asarray(b, float); L = np.linalg.norm(b-a); d = (b-a)/L; side = unit(side); n = np.cross(d, side); n1 = max(1, int(L/.8)) if not s.q else 1; k = np.linspace(0, 1, n1+1); e = np.array([-.5, .5]); P = a+d*(k[:, None, None]*L)+side*(e[None, :, None]*w)+n*out
        sc = .25/w; U = np.stack(np.broadcast_arrays(at+k[:, None]*L*sc, (3-row)*.25+.125+e[None]*.246), -1); s.grid(P, U, mat, N=np.broadcast_to(n, P.shape), tone=tone, **paint)
        if not s.q:                                           # its edges, back to the timber
            for g in (-1, 1):
                q = np.stack([P[:, 0 if g < 0 else 1], P[:, 0 if g < 0 else 1]-n*out*1.5], 1); s.grid(q, np.stack([np.stack([k*L, 0*k], 1), np.stack([k*L, 0*k+.02], 1)], 1)[..., ::-1], 'Oak', N=np.broadcast_to(side*g, q.shape), flip=g < 0, tone=.3)
    # ---- out of the shop
    def mesh(s, name):
        P, N, U, C, M = (np.concatenate([f[i] for f in s.f]) for i in range(5)); n = len(P); area = np.linalg.norm(np.cross(P[:, 2]-P[:, 0], P[:, 3]-P[:, 1]), axis=1); ok = area > 1e-7; P, N, U, C, M = P[ok], N[ok], U[ok], C[ok], M[ok]; n = len(P)
        B = lambda A: np.stack([-A[..., 0], -A[..., 2], A[..., 1]], -1); rev = slice(None, None, -1); P, N, U, C = B(P)[:, rev], B(unit(N))[:, rev], U[:, rev], C[:, rev]
        me = bpy.data.meshes.new(name); me.vertices.add(n*4); me.vertices.foreach_set('co', P.astype('f').ravel()); me.loops.add(n*4); me.loops.foreach_set('vertex_index', np.arange(n*4, dtype='i')); me.polygons.add(n); me.polygons.foreach_set('loop_start', np.arange(0, n*4, 4, dtype='i')); me.polygons.foreach_set('material_index', M.astype('i'))
        me.update(); uv = me.uv_layers.new(name='UVMap'); uv.data.foreach_set('uv', U.astype('f').ravel()); c = me.color_attributes.new('Col', 'FLOAT_COLOR', 'CORNER'); c.data.foreach_set('color', C.astype('f').ravel()); me.shade_smooth(); me.normals_split_custom_set(N.reshape(-1, 3).astype('f'))
        for k in s.names: me.materials.append(material(k))
        o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o); return o

# ---- looks (for previews; the game has its own) and the bake
SIZE = dict(Oak=(2, 2), OakGrey=(2, 2), Daub=(3, 3), Shingle=(2.4, 2.4), Thatch=(2, 2), Carved=(2, 1), Cloth=(5.4, 5.4), Boards=(2, 2), Flag=(2, 2), Earth=(2, 2), Stone=(2.6, 2.6), Iron=(1, 1), Embers=(1, 1), Rush=(2, 2)); FIELD = HERE+'/../../../../unity/Assets/_Wolf/Art/Field/'
def material(name):
    if name in bpy.data.materials: return bpy.data.materials[name]
    m = bpy.data.materials.new(name); t = m.node_tree; L = t.links.new; bs = next(n for n in t.nodes if n.type == 'BSDF_PRINCIPLED'); path = {'Boards': HERE+'/tex/TownOak', 'Iron': FIELD+'shield_iron'}.get(name, HERE+'/tex/Town'+name); uv = t.nodes.new('ShaderNodeUVMap'); mp = t.nodes.new('ShaderNodeMapping'); sx, sy = SIZE.get(name, (1, 1)); mp.inputs['Scale'].default_value = (1/sx, 1/sy, 1); L(uv.outputs[0], mp.inputs[0]); at = t.nodes.new('ShaderNodeAttribute'); at.attribute_name = 'Col'; sp = t.nodes.new('ShaderNodeSeparateColor'); L(at.outputs[0], sp.inputs[0])
    def tex(p, data):
        i = t.nodes.new('ShaderNodeTexImage'); i.image = bpy.data.images.load(p, check_existing=True); i.image.colorspace_settings.is_data = data; L(mp.outputs[0], i.inputs[0]); return i.outputs[0]
    if os.path.exists(path+'.png'):
        def mix(a, b, f, kind='MIX'): n = t.nodes.new('ShaderNodeMix'); n.data_type = 'RGBA'; n.blend_type = kind; L(a, n.inputs[6]); (L(b, n.inputs[7]) if hasattr(b, 'links') else setattr(n.inputs[7], 'default_value', b)); (L(f, n.inputs[0]) if hasattr(f, 'links') else setattr(n.inputs[0], 'default_value', f)); return n.outputs[2]
        g = t.nodes.new('ShaderNodeMapRange'); L(at.outputs[3], g.inputs[0]); g.inputs[3].default_value = .62; g.inputs[4].default_value = 1.38; c = mix(tex(path+'.png', False), g.outputs[0], 1., 'MULTIPLY'); c = mix(c, (.10, .13, .03, 1), sp.outputs[1]); c = mix(c, (.028, .021, .016, 1), sp.outputs[2]); L(c, bs.inputs['Base Color'])
        nm = t.nodes.new('ShaderNodeNormalMap'); L(tex(next(p for p in (path+'_Normal.png', path+'_n.png', path+'_nor.png', path+'_nor_gl.png', path+'.png') if os.path.exists(p)), True), nm.inputs[1]); L(nm.outputs[0], bs.inputs['Normal'])
    bs.inputs['Roughness'].default_value = .8
    if name == 'Embers': bs.inputs['Emission Color'].default_value = (1, .3, .05, 1); bs.inputs['Emission Strength'].default_value = 2
    return m
def gpu(samples=64):
    s = bpy.context.scene; s.render.engine = 'CYCLES'; p = bpy.context.preferences.addons['cycles'].preferences; p.compute_device_type = 'OPTIX'; p.refresh_devices()
    for d in p.devices: d.use = d.type == 'OPTIX'
    s.cycles.device = 'GPU'; s.cycles.samples = samples; return s
def sky(o, reach, samples=96):
    """Sky seen, baked at points lifted off the faces and drawn in from their edges, so a joint doesn't darken a whole board."""
    s = gpu(samples); s.world = s.world or bpy.data.worlds.new('w'); s.world.light_settings.distance = reach; me = o.data; n = len(me.polygons); P = np.empty(n*12, 'f'); me.vertices.foreach_get('co', P); P = P.reshape(n, 4, 3); c = P.mean(1, keepdims=True); d = c-P; L = np.linalg.norm(d, axis=-1, keepdims=True); N = np.empty(n*3, 'f'); me.polygons.foreach_get('normal', N); Q = P+d/np.maximum(L, 1e-6)*np.minimum(L*.4, .10)+N.reshape(n, 1, 3)*.006
    m2 = me.copy(); m2.vertices.foreach_set('co', Q.astype('f').ravel()); m2.update(); p = bpy.data.objects.new('probe', m2); s.collection.objects.link(p); m2.materials.clear(); a = bpy.data.materials.new('plain'); m2.materials.append(a); at = m2.color_attributes.new('sky', 'FLOAT_COLOR', 'CORNER'); m2.color_attributes.active_color = at; m2.attributes.active_color_index = [x.name for x in m2.color_attributes].index('sky')
    bpy.ops.object.select_all(action='DESELECT'); p.select_set(True); bpy.context.view_layer.objects.active = p; bpy.ops.object.bake(type='AO', target='VERTEX_COLORS'); A = np.empty(n*16, 'f'); m2.color_attributes['sky'].data.foreach_get('color', A); bpy.data.objects.remove(p); bpy.data.meshes.remove(m2)
    C = np.empty(n*16, 'f'); me.color_attributes['Col'].data.foreach_get('color', C); C = C.reshape(-1, 4); C[:, 0] = np.sqrt(np.clip(A.reshape(-1, 4)[:, 0], 0, 1)); me.color_attributes['Col'].data.foreach_set('color', C.ravel()); return C[:, 0]**2
def export(objs, path):
    bpy.ops.object.select_all(action='DESELECT')
    for o in objs: o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, apply_scale_options='FBX_SCALE_UNITS', bake_space_transform=True, object_types={'MESH'}, use_mesh_modifiers=False, mesh_smooth_type='OFF', colors_type='LINEAR', use_tspace=False, bake_anim=False, path_mode='STRIP')
def clear():
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
def shot(path, eye, look, fov=45, size=(1280, 720), samples=48, sun=(-.5, -.75, .45), strength=4., world=.8, lamps=()):
    """A preview picture; eye and look in game space."""
    from mathutils import Vector
    s = gpu(samples); s.cycles.use_denoising = True; B = lambda a: Vector((-a[0], -a[2], a[1])); c = bpy.data.objects.new('cam', bpy.data.cameras.new('cam')); s.collection.objects.link(c); c.location = B(eye); c.rotation_euler = (B(look)-B(eye)).to_track_quat('-Z', 'Y').to_euler(); c.data.angle = math.radians(fov); c.data.clip_start = .05; s.camera = c; made = [c]
    if sun: l = bpy.data.objects.new('sun', bpy.data.lights.new('sun', 'SUN')); l.data.energy = strength; l.data.angle = .02; l.data.color = (1, .93, .82); l.rotation_euler = B(sun).to_track_quat('-Z', 'Y').to_euler(); s.collection.objects.link(l); made.append(l)
    for p, e, col, r in lamps: l = bpy.data.objects.new('lamp', bpy.data.lights.new('lamp', 'POINT')); l.data.energy = e; l.data.color = col; l.data.shadow_soft_size = r; l.location = B(p); s.collection.objects.link(l); made.append(l)
    s.world = s.world or bpy.data.worlds.new('w'); nt = s.world.node_tree; bg = next((n for n in nt.nodes if n.type == 'BACKGROUND'), None) or nt.nodes.new('ShaderNodeBackground'); out = next((n for n in nt.nodes if n.type == 'OUTPUT_WORLD'), None) or nt.nodes.new('ShaderNodeOutputWorld'); nt.links.new(bg.outputs[0], out.inputs[0]); bg.inputs[0].default_value = (.55, .68, .9, 1); bg.inputs[1].default_value = world
    s.render.resolution_x, s.render.resolution_y = size; s.view_settings.view_transform = 'AgX'; s.render.image_settings.file_format = 'JPEG'; s.render.filepath = path; bpy.ops.render.render(write_still=True)
    for o in made: bpy.data.objects.remove(o)
