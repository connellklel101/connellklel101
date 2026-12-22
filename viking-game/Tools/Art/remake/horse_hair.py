"""Stage 5: mane, forelock, tail and lashes as tapered locks that hug the body. Writes KolfaxiHair.obj and KolfaxiMane.png/_Normal.png."""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from horse_lib import *
from mathutils.bvhtree import BVHTree
import time; t0 = time.time(); rng = np.random.default_rng(9)
bpy.ops.wm.open_mainfile(filepath=OUT+'baked.blend'); ob = bpy.data.objects['Kolfaxi']; P, _ = get(ob)
tree = BVHTree.FromPolygons(P.tolist(), [tuple(f.vertices) for f in ob.data.polygons])
V, F, U, NN, M = [], [], [], [], []; nv = 0
def unit(v): return v/(np.linalg.norm(v, axis=-1, keepdims=True)+1e-9)
def card(path, out, width, slot, twist=0., column=None):
    """One lock: a strip with its edges' normals fanned out, so that it shades like a round strand bundle."""
    global nv
    n = len(path); t = unit(np.gradient(path, axis=0)); out = unit(out-t*(out*t).sum(1)[:, None]); w = np.cross(t, out); a = twist*np.linspace(0, 1, n)[:, None]; w, out = w*np.cos(a)+out*np.sin(a), out*np.cos(a)-w*np.sin(a)
    k = np.linspace(0, 1, n); c = rng.integers(8) if column is None else column; u0 = (c+.04)/8; u1 = (c+.96)/8
    if column is not None: u0, u1 = (c+.4)/8, (c+.6)/8
    V.append(np.stack([path-w*width[:, None]/2, path+w*width[:, None]/2], 1).reshape(-1, 3)); NN.append(unit(np.stack([out-.55*w, out+.55*w], 1)).reshape(-1, 3))
    U.append(np.stack([np.c_[np.full(n, u0), 1-k*.985-.005], np.c_[np.full(n, u1), 1-k*.985-.005]], 1).reshape(-1, 2))
    i = nv+2*np.arange(n-1); F.append(np.stack([i, i+1, i+3, i+2], 1)); M.append(np.full(n-1, slot)); nv += 2*n
def drop(p, d, length, lift, pull, steps, clump=None, wave=0., sub=4, hug=0.):
    """Let a lock fall: it starts along d, bends to gravity (pull) and stays lift metres off the skin."""
    out = [p.copy()]; ns = []; h0 = length/steps/sub; ph = rng.uniform(0, 6.28); f = rng.uniform(9, 15); q, n, _, _ = tree.find_nearest(p.tolist()); ns.append(np.array(n))
    for i in range(steps*sub):
        k = i/(steps*sub); h = h0*(.4+1.2*k); d = unit(d+(pull-d)*(.13+.10*k)); p = p+d*h
        q, n, _, dist_ = tree.find_nearest(p.tolist()); q, n = np.array(q), np.array(n); s = (p-q)@n; gap = lift*min(1, .25+3*k)
        if s < gap and abs((p-q)@n) > .3*dist_ or s < 0: p = p+n*(gap-s)*.8
        if hug and s > gap: p = p-n*(s-gap)*hug
        if (i+1) % sub == 0: out.append(p.copy()); ns.append(n)
    o = np.array(out); k = np.linspace(0, 1, len(o))[:, None]
    if clump is not None: o = o+clump*k**1.4
    w = np.cross(unit(np.gradient(o, axis=0)), np.array(ns)); return o+w*(np.sin(k*f+ph)-np.sin(ph))*wave*k, np.array(ns)
def shade(p=(.62, .27, .11)): return rng.choice(3, p=p)
def taper(n, w, tip=.22): k = np.linspace(0, 1, n); return w*(np.clip(.55+k*3, 0, 1)*(1-(1-tip)*k**2.2))

# crest: the ridge of the neck, felt from above
Zc = np.linspace(.385, 1.025, 60); crest = np.array([[0, tree.ray_cast(Vector((0, 3, z)), Vector((0, -1, 0)))[0][1], z] for z in Zc])
def at(z): return np.array([0, np.interp(z, Zc, crest[:, 1]), z])
for layer, count in ((0, 330), (1, 470), (2, 400)):                                                  # inner, middle, top layer
    clumps = [(rng.uniform(-.045, .045), rng.uniform(-.02, .02)) for _ in range(64)]
    for i in range(count):
        t = (i+rng.uniform())/count; z = .39+.63*t; sg = rng.choice([-1, 1]); c = int(t*32)*2+(sg > 0); g = clumps[min(c, 63)]; zc = .39+.61*((int(t*32)+.5)/32)
        L = np.interp(t, [0, .12, .45, .8, 1], [.22, .40, .56, .50, .29])*rng.uniform(.72, 1.1)*(1-.12*layer*(rng.uniform() < .5)); root = at(z)+[sg*rng.uniform(0, .016), -.013, 0]
        back = np.interp(t, [0, .3, 1], [.05, -.10, -.26]); pull = np.array([sg*.10, -1, back+g[0]*2])
        o, n = drop(root, unit(np.array([sg*rng.uniform(.5, 1.), rng.uniform(.05, .30), rng.uniform(-.25, .05)])), L, .005+.009*layer+rng.uniform(0, .006), pull, 7, np.array([0, 0, (zc-z)*.75+g[1]]), .010)
        o[:, 2] = np.maximum(o[:, 2], .372+.02*rng.uniform()); card(o, n+[sg*.35, .15, 0], taper(8, rng.uniform(.024, .040)), shade((.75, .2, .05) if layer == 0 else (.55, .32, .13)), rng.uniform(-.35, .35))
nm = nv
# forelock: from between the ears down the middle of the forehead
dn = head_to(1, 0)-head_to(0, 0); dn = dn/np.linalg.norm(dn); upn = head_to(0, 1)-head_to(0, 0); upn = upn/np.linalg.norm(upn)
for i in range(170):
    x = np.clip(rng.normal(0, .013), -.024, .024); s = rng.uniform(-.012, .040); q, n, _, _ = tree.ray_cast(head_to(s, .4, x).tolist(), (-upn).tolist()); q = np.array(q); lay = rng.uniform(); sg = np.sign(x+rng.normal(0, .015))
    pull = unit(dn+np.array([0, -.35, 0])+np.array([sg*rng.uniform(0, .34), 0, 0])); L = rng.uniform(.19, .40)*(1-abs(x)*5)
    o, ns = drop(q-np.array(n)*.003, unit(dn*.7+upn*rng.uniform(.0, .35)), L, .004+.016*lay, pull, 7, np.array([round(x/.012)*.012-x, 0, 0])*.8, .008, hug=.35); card(o, ns+upn*.25, taper(8, rng.uniform(.018, .032)), shade(), rng.uniform(-.3, .3))
nf = nv
# tail: rooted all along the dock, a full hanging bell with thinner ends
yc = [1.44, 1.43, 1.36, 1.20, .95, .65, .40, .19]; zc_ = [-.80, -.875, -.945, -.995, -1.030, -1.050, -1.050, -1.030]; rr = [.022, .044, .068, .098, .120, .126, .106, .060]
S = np.linspace(0, 7, 8); line = lambda q: pchip(S, np.c_[yc, zc_, rr], np.clip(q, 0, 7))
for layer, count in ((0, 260), (1, 420), (2, 380)):
    for i in range(count):
        a = 2*np.pi*(i*.61803+rng.uniform(0, .02)); r0 = rng.uniform(0, 1.9); end = rng.choice([rng.uniform(5.7, 7.), rng.uniform(3.2, 6.)], p=(.72, .28)); k = np.linspace(0, 1, 11); q = r0+(end-r0)*k; c = line(q); kr = (.55+.22*layer+rng.uniform(-.06, .06))*(1+.07*np.sin(5*q+7*a))
        clump = round(a/(2*np.pi)*13)*2*np.pi/13; an = a+(clump-a)*.75*k**1.2+.35*np.sin(q*.8+layer)*k; grow = smooth(0, .22, k)*.75+.25; x, z = np.cos(an)*c[:, 2]*kr*grow*1.12, np.sin(an)*c[:, 2]*kr*grow
        o = np.c_[x, c[:, 0]+.02*np.sin(a*3)*k, c[:, 1]+z]
        for j in range(len(o)):                                                                    # never inside the quarters
            h, n, _, _ = tree.find_nearest(o[j].tolist()); s = (o[j]-np.array(h))@np.array(n); lim = .004+.012*k[j] if j else -.004
            if s < lim: o[j] += np.array(n)*(lim-s)
        rad = np.c_[np.cos(an), .15+0*an, np.sin(an)]; card(o, rad, taper(11, rng.uniform(.030, .050), .16), shade((.8, .17, .03) if layer == 0 else (.55, .32, .13)), rng.uniform(-.5, .5))
nt_ = nv
# lashes
Fz = np.load(OUT+'frames.npz'); FE, c, fwd = Fz['FE'], Fz['eye'], Fz['fwd']
for sg in (1, -1):
    for uu in np.linspace(-.020, .022, 17):
        top = .0170*(1-abs(np.clip(uu/.0278*.9+.1, -1, 1))**2.3)**.75; b = np.array([uu*fwd, top+.0008, np.sqrt(EYE['r']**2-uu**2-top**2)+.0025]); L = .013*rng.uniform(.8, 1.15)*(1-.35*abs(uu)/.022)
        k = np.linspace(0, 1, 4)[:, None]; o = b+k*L*np.array([uu*fwd*12, -.25, 1.])+k*k*L*np.array([0, .75, -.15]); card((c+o@FE)*[sg, 1, 1], np.tile(FE[1]*[sg, 1, 1], (4, 1)), np.array([.0016, .0015, .0011, .0003]), 0, 0., 0)
V, F, U, NN, M = map(np.concatenate, (V, F, U, NN, M))
h = make('KolfaxiHair', V, F.tolist()); me = h.data
# wind each strip so that it faces out, as its normals do
g = np.cross(V[F[:, 1]]-V[F[:, 0]], V[F[:, 2]]-V[F[:, 0]]); print('strips facing out', ((g*NN[F].mean(1)).sum(1) > 0).mean())
for k in ('Coal', 'Umber', 'Amber'): x = bpy.data.materials.new(k); me.materials.append(x); x.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value = {'Coal': (.0072, .0046, .0036, 1), 'Umber': (.0222, .0113, .0073, 1), 'Amber': (.0571, .0273, .0113, 1)}[k]
me.polygons.foreach_set('material_index', M.astype('i')); li = np.array([l.vertex_index for l in me.loops]); uv = me.uv_layers.new(name='UVMap'); uv.data.foreach_set('uv', U[li].astype('f').ravel())
nb = np.c_[NN[:, 0], -NN[:, 2], NN[:, 1]]; me.normals_split_custom_set_from_vertices(nb.tolist())
print('triangles', len(F)*2, 'mane', nm//2, 'verts', nv, 'low', V.min(0).round(3), 'high', V.max(0).round(3)); assert len(F)*2 <= 45000 and nv < 65535
only(h); bpy.ops.object.modifier_add(type='TRIANGULATE'); bpy.ops.object.modifier_apply(modifier=h.modifiers[-1].name)

# --- strand map: eight locks side by side, root at the top; grey, so that the three tints still colour it
W, H = 1024, 1024; al = np.zeros((H, W)); br = np.zeros((H, W)); hg = np.zeros((H, W)); cw = W//8; ys = np.arange(H); k = 1-ys/(H-1)                            # row 0 is the tip side
for lock in range(8):
    for j in range(36):
        x0 = rng.uniform(.08, .92); x1 = .5+(x0-.5)*rng.uniform(.25, .95); fr, ph, am = rng.uniform(2, 6), rng.uniform(0, 6.28), rng.uniform(.005, .03); end = rng.uniform(.62, 1.) if abs(x1-.5) > .12 else rng.uniform(.85, 1.02)
        cx = lock*cw+cw*np.clip(x0+(x1-x0)*k**1.3+am*np.sin(fr*k*3+ph), .03, .97); wd = rng.uniform(1.5, 3.6)*np.clip((end-k)/.25, 0, 1)**.6; tone = rng.uniform(.34, 1.); z = rng.uniform()
        for dx in range(-6, 7):
            xi = np.clip(np.rint(cx).astype(int)+dx, lock*cw, lock*cw+cw-1); d = abs(xi-cx)/np.maximum(wd, .01); on = (d < 1) & (wd > .3); hh = (z*.6+.4*np.sqrt(np.clip(1-d*d, 0, 1))); up = on & (hh > hg[ys, xi]); hg[ys[up], xi[up]] = hh[up]; br[ys[up], xi[up]] = (tone*(.6+.4*np.sqrt(np.clip(1-d*d, 0, 1))))[up]; al[ys[on], xi[on]] = 1
br = np.where(al > 0, br*(.72+.40*k[:, None]), 0)
fill = br.copy(); m = al.copy()                                                                    # colour under the holes, or mips go dark
for _ in range(36):
    a = m > 0; q = sum(np.roll(fill*a, s, x) for s, x in ((1, 0), (-1, 0), (1, 1), (-1, 1))); c_ = sum(np.roll(a*1., s, x) for s, x in ((1, 0), (-1, 0), (1, 1), (-1, 1))); new = ~a & (c_ > 0); fill[new] = (q/np.maximum(c_, 1))[new]; m[new] = 1
fill[m == 0] = .5; i = new_image('KolfaxiMane', W, False); i.pixels.foreach_set(np.dstack([np.clip(fill, 0, 1)]*3+[al]).astype('f').ravel()); i.update(); save_png(i, OUT+'KolfaxiMane.png')
gx = (np.roll(hg, -1, 1)-np.roll(hg, 1, 1))*1.6; gy = (np.roll(hg, -1, 0)-np.roll(hg, 1, 0))*.3; nn = unit(np.dstack([-gx, -gy, np.ones_like(gx)])); i = new_image('KolfaxiMane_Normal', W); i.pixels.foreach_set(np.dstack([nn*.5+.5, np.ones((H, W))]).astype('f').ravel()); i.update(); save_png(i, OUT+'KolfaxiMane_Normal.png'); print('strands cover', al.mean().round(2))
only(h); bpy.ops.wm.obj_export(filepath=OUT+'KolfaxiHair.obj', export_selected_objects=True, forward_axis='Z' if False else 'NEGATIVE_Z', up_axis='Y', export_normals=True, export_uv=True, export_materials=True)
bpy.ops.wm.save_as_mainfile(filepath=OUT+'hair.blend'); print('done', time.time()-t0)
