"""High-poly twigs, laid out on a sheet and photographed square-on into atlases: colour+cutout, normal, and light
(R light let through, G shelter, B gloss). blender -b -P twigs.py -- fir|leaf|bare
Every needle and leaf is modelled here; nothing is downloaded. Sheet is 0..1 in x and y, the camera looks down -z."""
import bpy, sys, os, math
import numpy as np
HERE = os.path.dirname(os.path.abspath(__file__)); OUT = HERE+'/out/'; os.makedirs(OUT, exist_ok=True)
SIZE = 2048
r = np.random.default_rng(11)
def lin(*c): c = np.array(c, float)/255; return np.where(c <= .04045, c/12.92, ((c+.055)/1.055)**2.4)
def unit(v): return v/np.maximum(np.linalg.norm(v, axis=-1, keepdims=True), 1e-9)

class Sheet:
    def __init__(s): s.v, s.f, s.c, s.d, s.n = [], [], [], [], 0
    def add(s, V, F, C, D):
        """V (k,3), F (m,4) (repeat the last index for a triangle), C colour per vertex, D (translucency, gloss) per vertex."""
        V = np.asarray(V, float).reshape(-1, 3); s.v.append(V); s.f.append(np.asarray(F)+s.n); s.n += len(V)
        s.c.append(np.broadcast_to(C, (len(V), 3))); s.d.append(np.broadcast_to(D, (len(V), 2)))
    def tube(s, P, R, C, k=7, D=(0, .25)):
        P = np.asarray(P, float); n = len(P); R = np.broadcast_to(R, (n,)); T = unit(np.gradient(P, axis=0)); A = unit(np.cross(T, (0.13, .21, 1.))); B = np.cross(T, A)
        th = np.arange(k)*2*np.pi/k; V = P[:, None]+R[:, None, None]*(np.cos(th)[None, :, None]*A[:, None]+np.sin(th)[None, :, None]*B[:, None])
        i = np.arange(n*k).reshape(n, k); j = np.roll(i, -1, 1); C = np.asarray(C, float); C = np.repeat(C[:, None], k, 1).reshape(-1, 3) if C.ndim == 2 else C
        s.add(V, np.stack([i[:-1], j[:-1], j[1:], i[1:]], -1).reshape(-1, 4), C, D)
    def needles(s, P, dirs, L, W, C, D=(.55, .5), bow=0.):
        """Many at once: a needle is a little roof of two faces, a touch bowed."""
        k = len(P); d = unit(dirs); side = unit(np.cross(d, unit(r.normal(size=(k, 3))*.5+[0, 0, 1]))); up = np.cross(side, d); L = np.broadcast_to(L, (k,))[:, None]; W = np.broadcast_to(W, (k,))[:, None]
        m = P+d*L*.45+up*L*bow; V = np.stack([P, m+side*W*.5-up*W*.3, P+d*L-up*L*bow*.6, m-side*W*.5-up*W*.3, m+up*W*.12], 1)
        b = np.arange(k)[:, None, None]*5; F = (np.array([[0, 1, 4, 4], [1, 2, 4, 4], [2, 3, 4, 4], [3, 0, 4, 4]])[None]+b).reshape(-1, 4)
        C = np.broadcast_to(C, (k, 3)); s.add(V.reshape(-1, 3), F, np.repeat(C, 5, 0)*np.tile([[.8], [1], [1.12], [1], [1.05]], (k, 1)), D)
    def fit(s, start, base, x0, x1, y1):
        """Shrink what was added since `start` about its foot until it keeps inside its own part of the sheet."""
        V = np.concatenate(s.v[start:])-[*base, 0]; k = min(1, (x1-base[0])/V[:, 0].max(), (base[0]-x0)/-V[:, 0].min(), (y1-base[1])/V[:, 1].max())
        s.v[start:] = [(v-[*base, 0])*k+[*base, 0] for v in s.v[start:]]; print('fit', round(k, 3))
    def mesh(s):
        V = np.concatenate(s.v); F = np.concatenate(s.f); me = bpy.data.meshes.new('twigs')
        me.from_pydata(V.tolist(), [], [tuple(f) if f[2] != f[3] else tuple(f[:3]) for f in F.tolist()])
        for name, a in (('Tint', np.concatenate(s.c)), ('Data', np.concatenate([np.concatenate(s.d), np.zeros((len(V), 1))], 1))):
            at = me.attributes.new(name, 'FLOAT_VECTOR', 'POINT'); at.data.foreach_set('vector', a.astype('f').ravel())
        me.shade_smooth(); print('faces', len(F)); return me

def curve(p, d, L, n, bend=(0, 0, 0), wig=0.):
    """A shoot from p along d, bending toward `bend`, a little crooked."""
    d = unit(np.asarray(d, float)); q = [np.asarray(p, float)]; w = np.zeros(3)
    for i in range(n-1): w = w*.6+r.normal(size=3)*wig; d = unit(d+np.asarray(bend)/(n-1)+w); q.append(q[-1]+d*L/(n-1))
    return np.array(q)
def along(P, t):
    k = np.linspace(0, 1, len(P)); return np.stack([np.interp(t, k, P[:, i]) for i in range(3)], -1)

# ------------------------------------------------------------------ needles
BARK = lin(92, 70, 50)
def clothe(s, P, r0, per, L, W, green, new=.0, spread=(.9, 1.25)):
    """Needles all round a shoot, parted to the sides and lifted, as on spruce."""
    n = max(4, int(np.linalg.norm(np.diff(P, axis=0), axis=1).sum()*per)); t = r.random(n)**.95; p = along(P, t); T = unit(along(P, np.minimum(t+.03, 1.02))-along(P, t-.03))
    A = unit(np.cross(T, (0, 0, 1))); B = np.cross(A, T); a = r.uniform(0, 2*np.pi, n); a = np.where(r.random(n) < .45, np.where(np.cos(a) > 0, .25, np.pi-.25)+r.normal(0, .45, n), a)
    lean = r.uniform(*spread, n)*(1-.5*t**6); d = T*np.cos(lean)[:, None]+(A*np.cos(a)[:, None]+B*np.sin(a)[:, None])*np.sin(lean)[:, None]
    k = r.normal(0, .16, n)+new*np.clip((t-.6)/.4, 0, 1); C = green*(1+k[:, None])*(1+np.clip(k, 0, 1)[:, None]*[.35, .28, -.2])
    s.needles(p+d*r0*.5, d, L*r.uniform(.75, 1.12, n)*(1-.35*t**8), W, C, bow=.02)
def spruce(s, x, y, H, wide, droop=.25):
    """A flat spray: a leading shoot, side shoots both ways, their own side shoots."""
    # The sheet's y runs along the bough.
    G = lin(74, 102, 52); L, W, per = .0135, .0027, 1700; M = curve((x, y, 0), (r.normal(0, .03), 1, .02), H*.955, 24, (r.normal(0, .12), 0, -.10), .012)
    s.tube(M, np.linspace(.0046, .0012, 24), BARK*.9); clothe(s, M[8:], .003, per*1.1, L, W, G, .5)
    side = 1; t = .055
    while t < .95:
        k = np.interp(t, [0, .12, .34, .7, 1], [.62, .90, 1, .62, .20]); ln = wide*k*r.uniform(.70, 1.18); a = np.interp(t, [0, 1], [1.05, .80])+r.normal(0, .08)
        p = along(M, np.array([t]))[0]; Q = curve(p, (side*math.sin(a), math.cos(a), .05), ln, 14, (0, .30, -droop), .02); s.tube(Q, np.linspace(.0030, .0011, 14), BARK); clothe(s, Q, .0025, per, L, W, G*r.uniform(.88, 1.1), .55)
        u = .22; z = side
        while u < .70 and ln > .115:
            l2 = ln*.40*(1-u*.7)*r.uniform(.75, 1.15); p2 = along(Q, np.array([u]))[0]; T = unit(along(Q, np.array([u+.05]))[0]-p2); c, w = math.cos(.78*z), math.sin(.78*z)
            R = curve(p2, (T[0]*c-T[1]*w, T[0]*w+T[1]*c, .0), l2, 8, (0, .25, -droop), .02); s.tube(R, np.linspace(.0018, .0008, 8), BARK, 5); clothe(s, R, .002, per, L*.95, W, G*r.uniform(.85, 1.12), .6); u += .27*r.uniform(.8, 1.2); z = -z
        t += (.030+.012*t)*r.uniform(.8, 1.2); side = -side
def pine(s, x, y, H, wide, n=5):
    """Scots pine: bare shoots, a brush of long paired needles at each end."""
    G = lin(92, 114, 76); M = curve((x, y, 0), (0, 1, 0), H*.60, 12, (.1, 0, .1), .03); s.tube(M, np.linspace(.0068, .0036, 12), lin(150, 98, 62)*.8)
    ends = [(M, 1.)]
    for i in range(n):
        t = np.interp(i, [0, n-1], [.30, .92]); a = (1 if i % 2 else -1)*r.uniform(.55, 1.0); p = along(M, np.array([t]))[0]; Q = curve(p, (math.sin(a), math.cos(a), r.uniform(-.2, .3)), wide*r.uniform(.50, .74), 9, (0, .5, .1), .02); s.tube(Q, np.linspace(.0045, .0028, 9), lin(140, 96, 64)*.8); ends.append((Q, .95))
    for Q, k in ends:
        m = 430; t = 1-.62*r.random(m)**1.25; p = along(Q, t); T = unit(along(Q, np.minimum(t+.05, 1.03))-along(Q, t-.05)); A = unit(np.cross(T, (0, 0, 1))); B = np.cross(A, T); a = r.uniform(0, 2*np.pi, m); q = np.clip(r.normal(.72, .26, m), .1, 1.35)*(1-.45*np.clip((t-.8)/.2, 0, 1))
        d = T*np.cos(q)[:, None]+(A*np.cos(a)[:, None]+B*np.sin(a)[:, None])*np.sin(q)[:, None]; v = r.normal(0, .17, m)[:, None]
        s.needles(p, d, .056*k*r.uniform(.75, 1.12, m), .0029, G*r.uniform(.9, 1.1)*(1+v)*(1+np.clip(v, 0, 1)*[.3, .2, 0]), bow=.03)
        s.needles(Q[-1:]+[[0, .004, 0]], unit(Q[-1:]-Q[-2:-1]), .017, .008, lin(150, 104, 70), (0, .4))
def dead(s, P0, d, L, rad, deep, C, gap=.12):
    Q = curve(P0, d, L, 14, r.normal(0, .25, 3)*[1, 1, .3], .05); s.tube(Q, np.linspace(rad, rad*.35, 14), C*r.uniform(.8, 1.2, (14, 1)), 6)
    if deep:
        t = .15; z = 1
        while t < .97:
            p = along(Q, np.array([t]))[0]; T = unit(along(Q, np.array([t+.05]))[0]-p); a = z*r.uniform(.5, 1.0); c, w = math.cos(a), math.sin(a)
            dead(s, p, (T[0]*c-T[1]*w, T[0]*w+T[1]*c, r.normal(0, .3)), L*r.uniform(.28, .5)*(1.1-t*.7), rad*.55, deep-1, C, gap*1.5); t += gap*r.uniform(.7, 1.3); z = -z

# ------------------------------------------------------------------ leaves
def leaf(s, p, d, up, L, kind, tint):
    """A broad leaf as a grid: lobed for oak, toothed and pointed for birch; veins raised, blade cupped."""
    n, m = (26, 9) if kind == 'oak' else (21, 5); t = np.linspace(0, 1, n)[:, None]; q = np.linspace(-1, 1, m)[None]
    if kind == 'oak':
        w = .315*np.sin(np.pi*np.clip(t, 0, 1)**1.28)**.72*(.42+.72*t); lob = np.cos(2*np.pi*(4.35*t**.93-.10)); w = w*(1+.36*lob*np.sin(np.pi*t)**.35)+.004; sweep = .15
    else:
        w = .40*np.interp(t, [0, .05, .22, .38, .7, 1], [.02, .50, .95, .92, .40, .0])*(1+.055*np.where(np.arange(n) % 2, 1, -1)[:, None])+.003; sweep = .06
    x = q*w; yy = t+sweep*np.abs(q)*w*1.6
    vein = np.exp(-(q/.07)**2)+.6*np.exp(-(((t*(6 if kind == 'oak' else 7)-np.abs(q)*1.1) % 1-.5)/.13)**2)*(np.abs(q) < .9)
    z = -.16*np.abs(x)**1.0*r.uniform(-.4, 1.6)+.018*np.sin(t*9+r.uniform(0, 6))*q-.20*r.uniform(-.2, 1.2)*t**2+.010*vein
    d = unit(np.asarray(d, float)); up = unit(up-d*(d@up)); a = np.cross(d, up); V = np.asarray(p)+L*(x[..., None]*a+yy[..., None]*d+z[..., None]*up)
    i = np.arange(n*m).reshape(n, m); F = np.stack([i[:-1, :-1], i[:-1, 1:], i[1:, 1:], i[1:, :-1]], -1).reshape(-1, 4)
    blot = r.normal(0, .05)+.05*np.sin(7*t+5*q+r.uniform(0, 6)); C = tint*(1+blot+.28*vein-.10*np.abs(q))[..., None]; e = np.clip((np.abs(q)-.82)/.18, 0, 1)*r.uniform(0, .5)*np.ones_like(t); C = C*(1-e[..., None])+lin(118, 104, 46)*e[..., None]
    s.add(V, F, C.reshape(-1, 3), np.stack([(1-.45*np.clip(vein, 0, 1)).ravel(), np.full(n*m, .55)], 1))
def tilt(k): return unit(np.array([r.normal(0, k), r.normal(0, k), 1.]))
def oak(s, x, y, H, wide, n=7):
    TW = lin(112, 96, 76); M = curve((x, y, 0), (r.normal(0, .1), 1, 0), H*.88, 18, (r.normal(0, .5), 0, 0), .05); s.tube(M, np.linspace(.0056, .0020, 18), TW)
    shoots = [M]
    for i in range(n):
        t = np.interp(i, [0, n-1], [.12, .90]); a = (1 if i % 2 else -1)*r.uniform(.65, 1.15); p = along(M, np.array([t]))[0]
        Q = curve(p, (math.sin(a), math.cos(a), r.uniform(-.25, .3)), wide*np.interp(t, [0, .35, 1], [.80, .92, .40])*r.uniform(.8, 1.1), 12, (0, .35, 0), .06); s.tube(Q, np.linspace(.0032, .0013, 12), TW, 6); shoots.append(Q)
        for u in (.45, .72):
            T = unit(along(Q, np.array([u+.05]))[0]-along(Q, np.array([u]))[0]); z = (1 if r.random() < .5 else -1)*r.uniform(.6, 1.0); c, w = math.cos(z), math.sin(z); K = curve(along(Q, np.array([u]))[0], (T[0]*c-T[1]*w, T[0]*w+T[1]*c, r.uniform(-.3, .3)), wide*r.uniform(.20, .34), 6, (0, .2, 0), .05); s.tube(K, np.linspace(.0018, .0010, 6), TW, 5); shoots.append(K)
    for Q in shoots:
        # Oak leaves crowd at the end of each shoot, a few strung behind.
        T = unit(Q[-1]-Q[-3]); base = math.atan2(T[0], T[1])
        for j in range(5): a = base+np.interp(j, [0, 4], [-1.6, 1.6])+r.normal(0, .2); leaf(s, Q[-1]-T*.006*abs(j-2)+[0, 0, r.uniform(-.02, .03)], (math.sin(a), math.cos(a), r.uniform(-.35, .35)), tilt(.5), .050*r.uniform(.62, 1.2), 'oak', lin(84, 110, 42)*r.uniform(.72, 1.28)*[r.uniform(.85, 1.2), 1, 1])
        for j in range(2): t = np.interp(j, [0, 1], [.45, .78]); p = along(Q, np.array([t]))[0]; a = base+(1 if j % 2 else -1)*r.uniform(.8, 1.35); leaf(s, p+[0, 0, r.uniform(-.03, .02)], (math.sin(a), math.cos(a), r.uniform(-.3, .3)), tilt(.5), .046*r.uniform(.7, 1.15), 'oak', lin(76, 102, 40)*r.uniform(.72, 1.2))
def birch(s, x, y, H, wide, leaves=True, C=lin(88, 62, 52)):
    """A hanging spray; y runs down the string."""
    for k in range(6):
        Q = curve((x+r.normal(0, .004), y, 0), (np.interp(k, [0, 5], [-.36, .36])+r.normal(0, .04), 1, r.normal(0, .1)), H*(.93 if k in (2, 3) else .75)*r.uniform(.78, 1), 26, (np.interp(k, [0, 5], [.42, -.42]), 0, 0), .025); s.tube(Q, np.linspace(.0028 if k == 2 else .0019, .0008, 26), C, 5)
        for t in np.arange(.10, .99, .07 if leaves else .085):
            p = along(Q, np.array([t]))[0]; T = unit(along(Q, np.array([t+.04]))[0]-along(Q, np.array([t-.04]))[0]); z = 1 if int(t*100) % 2 else -1; a = math.atan2(T[0], T[1])+z*(r.uniform(.5, 1.0) if leaves else r.uniform(.22, .62))
            l2 = wide*r.uniform(.12, .34)*(1-.5*t); R = curve(p, (math.sin(a), math.cos(a), r.normal(0, .2)), l2, 6, (r.normal(0, .3), .3, 0), .04 if leaves else .09); s.tube(R, np.linspace(.0016, .0007, 6), C, 4)
            if leaves:
                for u in (.5, 1.): b = a+r.normal(0, .6); leaf(s, along(R, np.array([u]))[0]+[0, 0, r.uniform(-.02, .02)], (math.sin(b), math.cos(b)*.8+.3, r.uniform(-.3, .3)), tilt(.5), .033*r.uniform(.75, 1.2), 'birch', lin(112, 134, 54)*r.uniform(.72, 1.25))

# ------------------------------------------------------------------ the photograph
def shoot(s, name):
    me = s.mesh(); keep = [bpy.data.objects.new('twigs', me)]; S = bpy.context.scene; S.collection.objects.link(keep[0]); S.render.engine = 'CYCLES'
    p = bpy.context.preferences.addons['cycles'].preferences; p.compute_device_type = 'OPTIX'; p.refresh_devices()
    for d in p.devices: d.use = d.type == 'OPTIX'
    S.cycles.device = 'GPU'; S.cycles.samples = 96; S.cycles.use_denoising = False; S.cycles.pixel_filter_type = 'BOX'; S.cycles.filter_width = 1.0; S.cycles.max_bounces = 0
    S.render.film_transparent = True; S.render.resolution_x = S.render.resolution_y = SIZE; S.render.resolution_percentage = 100; S.view_settings.view_transform = 'Raw'
    S.render.image_settings.file_format = 'OPEN_EXR'; S.render.image_settings.color_mode = 'RGBA'; S.render.image_settings.color_depth = '32'
    c = bpy.data.cameras.new('cam'); c.type = 'ORTHO'; c.ortho_scale = 1; c.clip_end = 10; cam = bpy.data.objects.new('cam', c); cam.location = (.5, .5, 3); S.collection.objects.link(cam); S.camera = cam
    m = bpy.data.materials.new('pass'); me.materials.append(m); t = m.node_tree; t.nodes.clear(); E = t.nodes.new('ShaderNodeEmission'); O = t.nodes.new('ShaderNodeOutputMaterial'); t.links.new(E.outputs[0], O.inputs[0])
    def attr(n): a = t.nodes.new('ShaderNodeAttribute'); a.attribute_name = n; return a.outputs['Vector']
    out = {}
    for ps in ('tint', 'normal', 'data', 'shade'):
        for l in list(E.inputs[0].links): t.links.remove(l)
        if ps == 'tint': t.links.new(attr('Tint'), E.inputs[0])
        if ps == 'data': t.links.new(attr('Data'), E.inputs[0])
        if ps == 'normal':
            g = t.nodes.new('ShaderNodeNewGeometry'); mu = t.nodes.new('ShaderNodeVectorMath'); mu.operation = 'MULTIPLY_ADD'; mu.inputs[1].default_value = (.5,)*3; mu.inputs[2].default_value = (.5,)*3; t.links.new(g.outputs['Normal'], mu.inputs[0]); t.links.new(mu.outputs[0], E.inputs[0])
        if ps == 'shade':
            a = t.nodes.new('ShaderNodeAmbientOcclusion'); a.samples = 16; a.inputs['Distance'].default_value = .035; t.links.new(a.outputs['AO'], E.inputs[0])
        f = OUT+f'{name}_{ps}.exr'; S.render.filepath = f; bpy.ops.render.render(write_still=True); im = bpy.data.images.load(f, check_existing=False); im.colorspace_settings.name = 'Non-Color'
        a = np.empty(SIZE*SIZE*4, 'f'); im.pixels.foreach_get(a); out[ps] = a.reshape(SIZE, SIZE, 4); bpy.data.images.remove(im); os.remove(f)
    a = out['tint'][..., 3:4]; k = np.maximum(a, 1e-4); np.savez(OUT+name+'.npz', tint=(out['tint'][..., :3]/k).astype('f2'), alpha=a[..., 0].astype('f2'), normal=(out['normal'][..., :3]/k*2-1).astype('f2'), data=(out['data'][..., :2]/k).astype('f2'), shade=(out['shade'][..., 0]/k[..., 0]).astype('f2'))
    print('shot', name, 'cover', float((a > .5).mean()))

which = sys.argv[sys.argv.index('--')+1:]
for w in which:
    bpy.ops.wm.read_factory_settings(use_empty=True); s = Sheet()
    def put(draw, x, y, x0, x1, y1): k = len(s.v); draw(x, y); s.fit(k, (x, y), x0+.004, x1-.004, y1-.004)
    if w == 'fir':
        for i in range(3): put(lambda x, y: spruce(s, x, y, .645, (.160, .150, .125)[i], (.25, .3, .5)[i]), (i+.5)/3, .345, i/3, (i+1)/3, 1)
        for i in range(2): put(lambda x, y: pine(s, x, y, .33, .23, 7+i), .17+.34*i, .003, .34*i, .34*(i+1), .34)
        put(lambda x, y: [dead(s, (x, y, 0), ((-.35, 0, .35)[k], 1, 0), (.24, .31, .25)[k], .0036, 2, lin(108, 96, 80)) for k in range(3)], .84, .003, .68, 1, .34)
    if w == 'leaf':
        for i, (x, y) in enumerate(((.25, .503), (.75, .503), (.25, .003))): put(lambda x, y: oak(s, x, y, .485, .27, 9+i), x, y, x-.25, x+.25, y+.497)
        for x in (.625, .875): put(lambda x, y: birch(s, x, y, .485, .30), x, .003, x-.125, x+.125, .5)
    if w == 'bare':     # right half only: the left half is bark, painted by bark.py
        C = lin(88, 80, 72)
        put(lambda x, y: [dead(s, (x, y, 0), ((-.55, .05, .6)[k], 1, 0), (.40, .47, .39)[k], .0046, 3, C, .085) for k in range(3)], .75, .003, .5, 1, .5)
        put(lambda x, y: [dead(s, (x, y, 0), ((-.22, .02, .24)[k], 1, 0), (.40, .47, .37)[k], .0040, 3, C, .09) for k in range(3)], .625, .503, .5, .75, 1)
        put(lambda x, y: birch(s, x, y, .485, .32, False), .875, .503, .75, 1, 1)
    shoot(s, w)
