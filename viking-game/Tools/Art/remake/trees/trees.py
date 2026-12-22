"""The six trees of the wood, grown and written over the models the levels already hold: same names, foot, height and slots.
blender -b -P trees.py -- [Fira Firb Firc Summer Bare]
Every detail level sits in the one mesh: uv2.x is its level (the importer, TreeImport.cs, sorts them out), uv2.y is the kind
(0 always there, 1 oak, 2 birch: the shader shows one by where the tree stands) plus .9 * how papery the bark is.
Colour: R how far it sways, G when, B moss on bark or flutter on leaf, A open to the sky."""
import bpy, sys, os, math
import numpy as np
HERE = os.path.dirname(os.path.abspath(__file__)); ART = os.path.abspath(HERE+'/../../Assets/_Wolf/Art/Field')+'/'
UP = np.array([0, 0, 1.])
KEEP, GROW = (1, .60, .27, .10), (1, 1.24, 1.74, 2.7)
def unit(v): v = np.asarray(v, float); return v/np.maximum(np.linalg.norm(v, axis=-1, keepdims=True), 1e-9)
def step(a, b, x): t = np.clip((np.asarray(x, float)-a)/(b-a), 0, 1); return t*t*(3-2*t)
def dirn(yaw, lift): return np.array([math.cos(yaw)*math.cos(lift), math.sin(yaw)*math.cos(lift), math.sin(lift)])

class Emit:
    def __init__(s, slots): s.slots = slots; s.v, s.n, s.uv, s.k, s.c, s.f, s.m, s.count = [], [], [], [], [], [], [], 0
    def put(s, V, N, UV, K, C, F, slot):
        s.v.append(V.reshape(-1, 3)); s.n.append(unit(N).reshape(-1, 3)); s.uv.append(UV.reshape(-1, 2)); s.k.append(np.broadcast_to(K, (V.size//3, 2))); s.c.append(np.clip(C.reshape(-1, 4), 0, 1)); s.f.append(F.reshape(-1, 4)+s.count); s.m.append(np.full(F.size//4, s.slots.index(slot))); s.count += V.size//3
    def tube(s, P, R, sides, slot, u, lod, kind=0, sway=0., phase=0., moss=0., paper=0., sky=1., tile=2.2, lobes=None):
        """P (n,3), R (n,); u = (u0, u1) of the bark sheet. lobes(angle, height) -> share of the radius."""
        P = np.asarray(P, float); n = len(P); R = np.broadcast_to(np.asarray(R, float), (n,)); T = unit(np.gradient(P, axis=0)); A = np.zeros((n, 3)); a = unit(np.cross(T[0], (.31, .95, .12)))
        for i in range(n): a = unit(a-T[i]*(a@T[i])); A[i] = a
        B = np.cross(T, A); th = np.linspace(0, 2*np.pi, sides+1); O = np.cos(th)[None, :, None]*A[:, None]+np.sin(th)[None, :, None]*B[:, None]; q = R[:, None]*(lobes(th[None], P[:, 2:3]) if lobes else np.ones((1, sides+1)))
        V = P[:, None]+O*q[..., None]; N = O
        if lobes: du = np.roll(V[:, :-1], -1, 1)-np.roll(V[:, :-1], 1, 1); du = np.concatenate([du, du[:, :1]], 1); N = np.cross(du, np.gradient(V, axis=0))
        length = np.r_[0, np.cumsum(np.linalg.norm(np.diff(P, axis=0), axis=1))]; around = 2*np.pi*max(R[0], .02); UV = np.stack(np.broadcast_arrays(u[0]+.004+(u[1]-u[0]-.008)*th[None]/(2*np.pi), (length/(around*tile)+phase*7)[:, None]), -1)
        f = lambda x: np.broadcast_to(np.asarray(x, float), (n,))[:, None]; C = np.stack(np.broadcast_arrays(f(sway), f(phase), f(moss), f(sky), th[None])[:4], -1); K = np.stack(np.broadcast_arrays(np.float64(lod), kind+.9*f(paper), th[None])[:2], -1).reshape(-1, 2)
        i = np.arange(n*(sides+1)).reshape(n, -1); s.put(V, N, UV, K, C, np.stack([i[:-1, :-1], i[:-1, 1:], i[1:, 1:], i[1:, :-1]], -1), slot)
    def cards(s, c, slot, lod, rows=2, cols=2, kind=0):
        """c: dict of arrays p, d, n (which way its face looks), out (soft normal), L, W, rect (k,4), sag, fold, sway, phase, sky, pick."""
        t = c['pick'] < KEEP[lod]; c = {k: v[t] for k, v in c.items()}; k = len(c['p'])
        if not k: return
        d = unit(c['d']); n = unit(c['n']-d*(c['n']*d).sum(1, keepdims=True)); a = np.cross(d, n); g = GROW[lod]; L, W = (c['L']*g)[:, None, None, None], (c['W']*g)[:, None, None, None]; p = c['p']-d*(c['L']*(g-1)*.45)[:, None]
        y = np.linspace(0, 1, rows+1)[None, :, None, None]; x = np.linspace(-.5, .5, cols+1)[None, None, :, None]; e = lambda v: v[:, None, None, :]; q = lambda v: v[:, None, None]
        V = e(p)+e(d)*L*y*(1-.18*q(c['sag'])[..., None]*y)-UP*L*q(c['sag'])[..., None]*y*y+e(a)*W*x-e(n)*W*q(c['fold'])[..., None]*np.abs(x)*2
        N = e(unit(c['out']))+e(a)*x*.9+e(d)*(y-.4)*.35; r = c['rect']; UV = np.stack(np.broadcast_arrays(q(r[:, 0])+q(r[:, 2]-r[:, 0])*(x[..., 0]+.5), q(r[:, 1])+q(r[:, 3]-r[:, 1])*y[..., 0]), -1)
        C = np.stack(np.broadcast_arrays(q(c['sway'])*(.7+.3*y[..., 0]), q(c['phase']), y[..., 0]*(.4+1.2*np.abs(x[..., 0]))*('branches' not in slot), q(c['sky'])*(.78+.22*y[..., 0]), x[..., 0])[:4], -1)
        i = np.arange((rows+1)*(cols+1)).reshape(rows+1, cols+1); F = np.stack([i[:-1, :-1], i[:-1, 1:], i[1:, 1:], i[1:, :-1]], -1).reshape(-1, 4); s.put(V, N, UV, (lod, kind), C, F[None]+(np.arange(k)*i.size)[:, None, None], slot)
    def save(s, name):
        for o in list(bpy.data.objects): bpy.data.objects.remove(o)
        V, N, UV, K, C, F, M = (np.concatenate(x) for x in (s.v, s.n, s.uv, s.k, s.c, s.f, s.m)); o = np.argsort(M, kind='stable'); F, M = F[o], M[o]; me = bpy.data.meshes.new(name); lo = F.ravel()
        me.vertices.add(len(V)); me.vertices.foreach_set('co', V.astype('f').ravel()); me.loops.add(len(lo)); me.loops.foreach_set('vertex_index', lo.astype('i')); me.polygons.add(len(F)); me.polygons.foreach_set('loop_start', np.arange(len(F), dtype='i')*4)
        for m in s.slots: me.materials.append(bpy.data.materials.get(m) or bpy.data.materials.new(m))
        me.polygons.foreach_set('material_index', M.astype('i')); me.update(calc_edges=True)
        for n, a in (('UVMap', UV), ('Kinds', K)): me.uv_layers.new(name=n).data.foreach_set('uv', a[lo].astype('f').ravel())
        me.color_attributes.new('Sway', 'BYTE_COLOR', 'CORNER').data.foreach_set('color', C[lo].astype('f').ravel()); me.polygons.foreach_set('use_smooth', np.ones(len(F), bool)); me.normals_split_custom_set_from_vertices(N.tolist())
        ob = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(ob); ob.select_set(True); bpy.context.view_layer.objects.active = ob
        bpy.ops.export_scene.fbx(filepath=ART+name+'.fbx', use_selection=True, object_types={'MESH'}, mesh_smooth_type='OFF', colors_type='LINEAR', add_leaf_bones=False, bake_anim=False, path_mode='STRIP')
        lv = K[F[:, 0], 0].astype(int); kd = np.floor(K[F[:, 0], 1]).astype(int); print('TREE', name, 'verts', len(V), 'top', V[:, 2].max().round(2), 'wide', np.ptp(V[:, :2], axis=0).round(2), 'tris by level', [int((lv == i).sum()*2) for i in range(4)], 'slots L0', [int(((lv == 0) & (M == i)).sum()*2) for i in range(len(s.slots))], 'kinds L0', [int(((lv == 0) & (kd == i)).sum()*2) for i in range(3)])

class Bag:
    """Cards gathered one by one."""
    def __init__(s, r): s.r = r; s.d = {k: [] for k in 'p d n out L W rect sag fold sway phase sky'.split()}
    def add(s, **k):
        for a, b in k.items(): s.d[a].append(b)
    def done(s): o = {k: np.array(v, float) for k, v in s.d.items()}; o['pick'] = s.r.permutation(len(o['p']))/len(o['p']); return o
def path(p, d, L, n, bend, r, wig):
    d = unit(d); q = [np.asarray(p, float)]; w = np.zeros(3)
    for i in range(n-1): w = w*.5+r.normal(size=3)*wig; d = unit(d+np.asarray(bend(i/(n-1)))/(n-1)+w); q.append(q[-1]+d*L/(n-1))
    return np.array(q)
def at(P, t): k = np.linspace(0, 1, len(P)); return np.array([np.interp(t, k, P[:, i]) for i in range(3)])
def heading(P, t): return unit(at(P, min(t+.06, 1))-at(P, max(t-.06, 0)))
def flare(R, k, h, n, deep, seed):
    r = np.random.default_rng(seed); a, b = r.uniform(0, 6.28, 2); f = lambda z: np.exp(-np.maximum(z, -.12)/h)
    return lambda th, z: 1+f(z)*(k+deep*np.cos(n*th+a+.4*np.sin(2*th+b))+deep*.55*np.cos((n-2)*th+b))+.035*np.sin(3*th+z*2.1+a)+.03*np.sin(5*th-z*3.3+b)

# ------------------------------------------------------------------ firs
SPRAY = [(i/3+.006, .345, (i+1)/3-.006, .998) for i in range(3)]; TUFT = [(.004, .004, .336, .336), (.344, .004, .676, .336)]; STICK = (.684, .004, .998, .336)
FIR = ('fir_sapling_medium_branches', 'fir_sapling_medium_twigs', 'fir_sapling_medium_branches_dead')
def bole(E, P, R, u, lod, sky, moss, lobes, paper=0., slot=FIR[0], sides=(12, 8, 5, 3), take=(1, 2, 3, 5), kind=0, tile=1.6, sway=None):
    q = np.unique(np.r_[np.arange(0, len(P), take[lod]), len(P)-1]); f = lambda x: np.broadcast_to(np.asarray(x, float), (len(P),))[q]
    E.tube(P[q], R[q], sides[lod], slot, u, lod, kind, sway=f((P[:, 2]/P[-1, 2]).clip(0)**2*.5 if sway is None else sway), moss=f(moss), paper=f(paper), sky=f(sky), lobes=lobes, tile=tile)
def fir(name, seed, H, reach, bare, droop, hang, gap):
    """A spruce: whorls of boughs that sag and turn up at the tip, each hung with sprays like tiles on a roof."""
    r = np.random.default_rng(seed); E = Emit(FIR); z = np.r_[-.3, -.1, .05, .2, .42, .7, np.linspace(1.1, H, 15)]; lean = r.normal(0, .010, 2); P = np.stack([lean[0]*z**1.5*(z > 0)+.02*np.sin(z*1.1+seed), lean[1]*np.maximum(z, 0)**1.5+.02*np.sin(z*.9), z], 1) if False else np.stack([lean[0]*np.maximum(z, 0)**1.5+.02*np.sin(z*1.1+seed), lean[1]*np.maximum(z, 0)**1.5+.02*np.sin(z*.9), z], 1)
    base = .0165*H; R = base*np.clip(1-z/H, 0, 1)**.86+.006; B = Bag(r); S = Bag(r); limbs, dead = [], []; stem = lambda h: np.array([np.interp(h, z, P[:, 0]), np.interp(h, z, P[:, 1]), h])
    def crown(p, lift=.42): o = np.array([p[0], p[1], 0]); return unit(unit(o+1e-6)+UP*lift)
    h = bare; turn = 0
    while h < H*.985:
        t = h/H; full = reach*(1-t)**.80*step(-.10, .16, t-.02)*1.04+.10; count = int(round(np.interp(t, [0, .5, 1], [6, 6, 4]))); turn += 2.4+r.normal(0, .3)
        for j in range(count+(2 if t < .8 else 0)):
            minor = j >= count; yaw = turn+j*2*math.pi/count+r.normal(0, .16); L = full*r.uniform(.80, 1.12)*(.55 if minor else 1); lift = np.interp(t, [0, .25, .6, 1], [-.10, .08, .42, 1.12])-droop*(1-t)+r.normal(0, .07); p0 = stem(min(h+r.uniform(-.4, .4)*gap*(1 if not minor else 1.6), H-.03))
            Q = path(p0, dirn(yaw, lift), L, 9, lambda k: UP*((-.95*droop-.42)*(1-t*.7)*(1-k*1.35) if k < .74 else .95), r, .03); rb = (.010+.0135*L)*(.7 if minor else 1); phase = (yaw/6.283+h*.37) % 1; limbs.append((Q, np.linspace(rb, .004, 9), phase, .3+.7*np.linspace(0, 1, 9)*L/reach*.6))
            # Side sprays both ways, closer and shorter toward the tip, then the leader.
            k = min(.30, .24/L+.06) if t < .8 else .12; side = 1
            while k < .97:
                T = heading(Q, k); flat = unit(np.cross(UP, T)); s = min(.98, (L*(1-k)*.75+.30))*r.uniform(.82, 1.12)*np.interp(L, [.2, 1, 2.6], [.50, .74, .86]); a = np.interp(k, [0, 1], [1.05, .55])+r.normal(0, .1); dn = hang*r.uniform(.7, 1.3)*(1-.55*t)
                d = unit(T*math.cos(a)+flat*side*math.sin(a)-UP*dn*.62); p = at(Q, k); face = unit(UP*1.0+flat*side*(.35+dn*.6)+crown(p, .1)*.55+r.normal(0, .16, 3)); q = SPRAY[r.integers(3)]; rad = min(1, math.hypot(*p[:2])/max(full, .3))
                B.add(p=p-d*.03, d=d, n=face, out=unit(crown(p+d*s*.5)*.85+face*.45), L=s, W=s*.52, rect=q if r.random() < .5 else (q[2], q[1], q[0], q[3]), sag=dn*.34+r.uniform(0, .08), fold=.36, sway=.35+.65*k*L/reach, phase=(phase+r.uniform(-.1, .1)) % 1, sky=(.36+.64*step(.12, .95, rad*.55+k*.5))*np.interp(t, [0, .3, 1], [.80, .92, 1])); side = -side; k += np.interp(L, [.2, 1, 2.8], [.14, .068, .042])*r.uniform(.8, 1.2)
            T = heading(Q, 1); s = np.interp(L, [.1, 1, 2.6], [.30, .62, .80]); face = unit(UP+crown(Q[-1], 0)*.5); B.add(p=at(Q, .9), d=T, n=face, out=unit(crown(Q[-1])+face*.4), L=s, W=s*.5, rect=SPRAY[r.integers(3)], sag=.04, fold=.34, sway=1., phase=phase, sky=1.)
        h += gap*np.interp(t, [0, .5, 1], [1, .86, .48])*r.uniform(.88, 1.12)
    for i in range(5): a = i*1.257; B.add(p=stem(H-.34), d=unit(dirn(a, 1.18) if i < 4 else UP), n=dirn(a, .2), out=unit(dirn(a, .5)), L=.40 if i < 4 else .52, W=.17, rect=SPRAY[2], sag=0., fold=.1, sway=1., phase=.3, sky=1.)
    for i in range(int(bare*13)):    # snags below the green
        yaw = i*2.4+r.normal(0, .3); p0 = stem(r.uniform(.35, bare+.5)); L = r.uniform(.22, .75); d = dirn(yaw, r.uniform(-.35, .1)); dead.append((path(p0, d, L, 5, lambda k: -UP*.4, r, .06), np.linspace(.013, .004, 5)))
        S.add(p=p0+d*L*.35, d=d, n=unit(np.cross(d, UP)+r.normal(0, .5, 3)), out=unit(crown(p0)), L=L*1.1, W=L*1.0, rect=STICK, sag=.1, fold=0., sway=.2, phase=.5, sky=.55)
    b, sn = B.done(), S.done()
    for lod in range(4):
        bole(E, P, R, (0, .5), lod, np.interp(z/H, [0, .12, .3, 1], [.92, .75, .42, .8]), np.exp(-np.maximum(z, 0)/.45)*.75, flare(base, .60, .20, 5, .20, seed))
        for i, (Q, q, ph, sw) in enumerate(limbs):
            if (lod == 1 and q[0] < .016) or lod == 2 and (q[0] < .03) or lod == 3: continue
            k = [0, 2, 4, 6, 8] if lod == 0 else [0, 4, 8]; E.tube(Q[k], q[k], 4 if lod == 0 and q[0] > .024 else 3, FIR[0], (0, .5), lod, sway=sw[k], phase=ph, sky=np.linspace(.38, .8, len(k)))
        for Q, q in dead[::(1, 2, 4, 9)[lod]]: E.tube(Q, q, 3, FIR[2], (0, .5), lod, sky=.6)
        E.cards(b, FIR[1], lod, 2 if lod < 2 else 1, 2 if lod == 0 else 1); E.cards(sn, FIR[1], lod, 1, 1)
    E.save(name)
def scots(name, seed, H, reach):
    """A Scots pine in its middle years: bare below, whorls that climb, needles only in brushes at the ends, bark turning to orange paper."""
    r = np.random.default_rng(seed); E = Emit(FIR); z = np.r_[-.3, -.1, .05, .2, .42, .7, np.linspace(1.0, H*.97, 14)]; P = np.stack([.10*np.sin(z*.75)+.012*np.maximum(z, 0)**1.6, .08*np.sin(z*.6+1), z], 1); base = .115; R = base*(1-np.clip(z/H, 0, 1))**.72+.010; B = Bag(r); S = Bag(r); limbs, dead = [], []; stem = lambda h: np.array([np.interp(h, z, P[:, 0]), np.interp(h, z, P[:, 1]), h]); mid = lambda p: stem(np.clip(p[2]-.35, .5, H*.80)); h = H*.24; turn = 0
    def brush(p, d, big, phase, sky, sway):
        for k in range(3): a = unit(np.cross(d, r.normal(size=3))); s = big*r.uniform(.85, 1.15); o = unit(p-mid(p)+UP*.25); B.add(p=p-d*s*.34, d=unit(d+r.normal(0, .12, 3)), n=a if k else unit(o+a*.5), out=unit(o+d*.35), L=s, W=s, rect=TUFT[r.integers(2)], sag=0., fold=.12, sway=sway, phase=phase, sky=sky)
    while h < H*.965:
        t = (h-H*.24)/(H*.73); full = reach*(np.interp(t, [0, .25, .6, .85, 1], [.78, 1, .82, .48, .18])); turn += 2.4; count = 5 if t < .8 else 4
        for j in range(count):
            yaw = turn+j*2*math.pi/count+r.normal(0, .25); L = full*r.uniform(.72, 1.15); Q = path(stem(h+r.uniform(-.12, .12)), dirn(yaw, np.interp(t, [0, 1], [.10, .85])+r.normal(0, .12)), L, 9, lambda k: UP*(.15+.75*k), r, .07); rb = .012+.017*L; phase = (yaw/6.283+h*.31) % 1; limbs.append((Q, np.linspace(rb, .007, 9), phase, np.linspace(.2, .8, 9), np.interp(t, [0, 1], [.5, 1]))); brush(Q[-1], heading(Q, 1), .60, phase, 1., .9)
            k = .34; side = 1
            while k < .95:
                T = heading(Q, k); f = unit(np.cross(UP, T)); a = r.uniform(.6, 1.05); l2 = min(L*(1-k)*.62+.18, .85)*r.uniform(.75, 1.1); C = path(at(Q, k), T*math.cos(a)+f*side*math.sin(a)+UP*.18, l2, 5, lambda k: UP*.7+T*.3, r, .06); limbs.append((C, np.linspace(rb*.42, .005, 5), phase, np.linspace(.5, .9, 5), 1.)); brush(C[-1], heading(C, 1), r.uniform(.46, .62), phase, .62+.38*k, .9)
                if l2 > .34: brush(at(C, .55), unit(heading(C, .55)-f*side*.8+UP*.5), .46, phase, .55+.3*k, .8)
                side = -side; k += r.uniform(.09, .15)*np.interp(L, [.4, 1.8], [1.5, 1])
        h += np.interp(t, [0, 1], [.40, .24])*r.uniform(.85, 1.15)
    brush(P[-1], UP, .55, .2, 1., 1.)
    for i in range(15): yaw = i*2.4; p0 = stem(r.uniform(.7, H*.34)); L = r.uniform(.15, .6); d = dirn(yaw, r.uniform(-.1, .3)); dead.append((path(p0, d, L, 5, lambda k: -UP*.2, r, .08), np.linspace(.014, .005, 5))); S.add(p=p0+d*L*.4, d=d, n=unit(np.cross(d, UP)+r.normal(0, .5, 3)), out=unit(d+UP*.3), L=L, W=L*.95, rect=STICK, sag=0., fold=0., sway=.2, phase=.5, sky=.7)
    b, sn = B.done(), S.done(); paper = step(.30, .62, z/H)
    for lod in range(4):
        bole(E, P, R, (.5, 1), lod, np.interp(z/H, [0, .3, .5, 1], [.95, .85, .6, .8]), np.exp(-np.maximum(z, 0)/.35)*.6, flare(base, .50, .18, 5, .15, seed), paper)
        for Q, q, ph, sw, pa in limbs:
            if (lod == 1 and q[0] < .013) or lod == 2 and q[0] < .026 or lod == 3: continue
            k = np.arange(0, len(Q), 2 if lod == 0 else 4); E.tube(Q[k], q[k], 4 if lod == 0 and q[0] > .022 else 3, FIR[0], (.5, 1), lod, sway=sw[k], phase=ph, paper=pa, sky=.62)
        for Q, q in dead[::(1, 2, 4, 9)[lod]]: E.tube(Q, q, 3, FIR[2], (.5, 1), lod, sky=.8)
        E.cards(b, FIR[1], lod, 1, 1); E.cards(sn, FIR[1], lod, 1, 1)
    E.save(name)

# ------------------------------------------------------------------ oak and birch
OAKS = [(.004, .504, .496, .996), (.504, .504, .996, .996), (.004, .004, .496, .496)]; BIRCH = [(.504, .004, .746, .496), (.754, .004, .996, .496)]
BARE_OAK = [(.503, .004, .997, .497), (.503, .504, .747, .997)]; BARE_BIRCH = (.753, .504, .997, .997)
def grow_oak(seed):
    """Space colonisation: limbs reach for rounded masses of leaf until every mass is filled, so the bare tree and the leafy one are the same tree."""
    r = np.random.default_rng(seed); mid = np.array([0, 0, 2.55]); size = np.array([1.55, 1.68, 1.30]); C, S = [], []; n = 25
    for i in range(n): u = 1-1.52*(i+.5)/n; a = i*2.39996+r.normal(0, .25); q = math.sqrt(max(0, 1-u*u)); C.append(mid+size*np.array([q*math.cos(a), q*math.sin(a), u])*r.uniform(.72, 1.10)); S.append(r.uniform(.34, .58))
    C, S = np.array(C), np.array(S); X = unit(r.normal(size=(n, 125, 3)))*(r.random((n, 125, 1))**.40)*S[:, None, None]+C[:, None]; X = np.concatenate([X.reshape(-1, 3), mid+size*.5*unit(r.normal(size=(150, 3)))*r.random((150, 1))**.5]); X = X[X[:, 2] > 1.05]
    N = [np.array([0, 0, -.3])]; par = [-1]; D = .085
    while N[-1][2] < 1.02: z = N[-1][2]; N.append(N[-1]+unit(np.array([.24*math.sin(z*4.1+seed), .20*math.cos(z*3.3), 1]))*D); par.append(len(N)-2)
    near = np.full(len(X), 9.); who = np.zeros(len(X), int)
    def look(i0):
        M = np.array(N[i0:]); d = np.linalg.norm(X[:, None]-M[None], axis=2); j = d.argmin(1); m = d[np.arange(len(X)), j]; t = m < near; near[t] = m[t]; who[t] = j[t]+i0
    look(0); live = np.ones(len(X), bool)
    for it in range(220):
        t = live & (near < (2.2 if it < 14 else .95))
        if not t.any(): break
        G = {}
        for i, v in zip(who[t], unit(X[t]-np.array(N)[who[t]])): G.setdefault(i, []).append(v)
        i0 = len(N)
        for i, v in G.items():
            back = unit(N[i]-N[par[i]]) if par[i] >= 0 else UP; N.append(N[i]+unit(unit(np.sum(v, 0))+back*.42+r.normal(0, .30, 3)+UP*.05)*D); par.append(i)
        look(i0); live &= near > .125
        if len(N) > 7500: break
    N, par = np.array(N), np.array(par); kids = [[] for _ in N]
    for i, p in enumerate(par[1:], 1): kids[p].append(i)
    R = np.zeros(len(N))
    for i in range(len(N)-1, -1, -1): R[i] = .0046 if not kids[i] else sum(R[k]**2.26 for k in kids[i])**(1/2.26)
    for _ in range(2): M = N.copy(); one = np.array([len(k) > 0 for k in kids]) & (par >= 0); first = np.array([max(k, key=lambda j: R[j]) if k else 0 for k in kids]); M[one] = N[one]*.5+(N[par[one]]+N[first[one]])*.25; N = M
    runs = []; todo = [0]
    while todo:
        i = todo.pop(); q = [par[i], i] if par[i] >= 0 else [i]
        while kids[q[-1]]: k = sorted(kids[q[-1]], key=lambda j: -R[j]); todo += k[1:]; q.append(k[0])
        runs.append(np.array(q))
    print('oak nodes', len(N), 'runs', len(runs), 'bole', R[4].round(3), 'tips', sum(not k for k in kids)); return N, par, R, kids, runs, C, S, mid, size
def oak(E, leafy, seed=9):
    N, par, R, kids, runs, C, S, mid, size = grow_oak(seed); r = np.random.default_rng(seed+1); B = Bag(r); tall = N[:, 2].max(); T = unit(N-N[np.maximum(par, 0)]+1e-9)
    def crown(p): j = np.argmin(np.linalg.norm(C-p, axis=1)/S); o = (p-mid)/size; return unit(unit((p-C[j])/S[j])*.85+unit(o)*.45+UP*.12), np.linalg.norm(p-C[j])/S[j], np.linalg.norm(o)
    for i in range(len(N)):
        tip = not kids[i]
        if N[i, 2] < 1.1 or (tip and not leafy and r.random() < .22) or not (tip or (R[i] < (.0105 if leafy else .0085) and r.random() < (.92 if leafy else .10))): continue
        o, a, b = crown(N[i]); d = unit(T[i]*(.6 if leafy else 1.)+o*(.35 if leafy else .5)+r.normal(0, .42 if leafy else .25, 3)); n = unit(o*.55+UP*.45+r.normal(0, .62, 3)) if leafy else unit(np.cross(d, r.normal(size=3))); s = r.uniform(.28, .46) if leafy else r.uniform(.26, .46); q = (OAKS[r.integers(3)] if leafy else BARE_OAK[int(r.random() < .4)])
        w = s if leafy else s*(q[2]-q[0])/(q[3]-q[1]); q = q if r.random() < .5 else (q[2], q[1], q[0], q[3]); low = .5+.5*o[2]
        B.add(p=N[i]-d*s*.12, d=d, n=n, out=o if leafy else unit(o+UP*.8), L=s, W=w, rect=q, sag=.06 if leafy else 0., fold=.30 if leafy else 0., sway=.5+.5*min(1, b), phase=(i*.618) % 1, sky=(.30+.70*step(.35, 1.0, a*.55+b*.5))*(.62+.38*low) if leafy else .38+.12*min(1, b))
    b = B.done(); print('oak cards', len(b['p'])); lobes = flare(.15, 1.05, .30, 6, .36, 3)
    for lod in range(4):
        for q in runs:
            rr = R[q]; big = rr[min(1, len(q)-1)]; thin = (.0062 if leafy else .0047, .012, .026, .05)[lod]
            if big < thin: continue
            q = q[rr >= min(thin*.75, big*.6)] if lod else q
            if len(q) < 2: continue
            keep = [0]; run = 0.          # rings where the limb is thick enough to show a bend
            for k in range(1, len(q)): run += np.linalg.norm(N[q[k]]-N[q[k-1]]); keep += [k] if run >= max((.13, .24, .42, .7)[lod], R[q[k]]*(1.3, 2.2, 3, 4)[lod]) or k == len(q)-1 else []; run = 0. if keep[-1] == k else run
            j = q[keep]; bole_ = q[0] == 0; rad = R[j].copy()
            if not bole_: rad[0] = min(rad[0], R[j[1]]*1.12)
            c = max(R[j[0]], rad[0]) if bole_ else big; sides = (16, 10, 6, 4)[lod] if bole_ else max(3, (9, 6, 4, 3)[lod] if c > .06 else (6, 4, 3, 3)[lod] if c > .03 else (4, 3, 3, 3)[lod] if c > .013 else 3); slot = 'tree_small_02_trunk' if c > .042 else 'tree_small_02_branches'; z = N[j, 2]
            E.tube(N[j], rad, sides, slot, (0, .5) if slot.endswith('trunk') else (0, .25), lod, 1, sway=np.clip((z-1)/3.4, 0, 1)*.8, phase=0 if bole_ else (q[0]*.618) % 1, moss=np.exp(-np.maximum(z, 0)/.5)*.9+.28*np.clip(T[j, 0]**2+T[j, 1]**2, 0, 1), sky=np.interp(z, [0, 1.2, 2.2, 4], [.95, .8, .5, .8]) if leafy else np.interp(z, [0, 2, 4], [.9, .85, 1]), lobes=lobes if bole_ else None, tile=1.6 if slot.endswith('trunk') else 2.6)
        E.cards(b, 'tree_small_02_leaves' if leafy else 'tree_small_02_branches', lod, 1, 2 if leafy and lod == 0 else 1, 1)
def birch(E, leafy, seed=4):
    """Silver birch: a slight white stem, limbs that climb and then let their ends fall like hair."""
    r = np.random.default_rng(seed); H = 4.62; z = np.r_[-.3, -.1, .04, .16, .34, .6, np.linspace(.95, H, 14)]; P = np.stack([.09*np.sin(z*.9+.4)-.035+.012*np.maximum(z, 0)**1.8, .07*np.sin(z*.75), z], 1); R = .076*np.clip(1-z/H, 0, 1)**.80+.005; stem = lambda h: np.array([np.interp(h, z, P[:, 0]), np.interp(h, z, P[:, 1]), h]); B = Bag(r); limbs = []; n = 46
    def string(p, d, s, phase, sky):
        o = unit(np.array([p[0], p[1], 0])+UP*.35*(p[2]-1.4)+1e-6); q = BIRCH[r.integers(2)] if leafy else BARE_BIRCH; q = q if r.random() < .5 else (q[2], q[1], q[0], q[3]); sky *= 1 if leafy else .6; B.add(p=p-d*.04, d=d, n=unit(o+r.normal(0, .55, 3)), out=unit(o+UP*.2), L=s, W=s*.5, rect=q, sag=.22, fold=.06, sway=1., phase=phase, sky=sky)
    for i in range(n):
        t = (i+.5)/n; h = np.interp(t, [0, 1], [.95, H-.12]); L = np.interp(t, [0, .2, .55, .85, 1], [.95, 1.35, 1.12, .60, .22])*r.uniform(.8, 1.15); yaw = i*2.39996+r.normal(0, .2); Q = path(stem(h), dirn(yaw, np.interp(t, [0, 1], [.72, 1.15])+r.normal(0, .08)), L, 10, lambda k: -UP*(.2+2.0*k*k)+dirn(yaw, 0)*.35, r, .05); rb = .006+.0125*L; ph = (i*.618) % 1; limbs.append((Q, np.linspace(rb, .003, 10), ph)); k = .30
        while k < 1.0:
            T = heading(Q, k); f = unit(np.cross(UP, T))*(1 if r.random() < .5 else -1); d = unit(T*.5+f*r.uniform(.2, .9)-UP*(.35+.8*k)); sky = .48+.52*step(.2, 1., math.hypot(*at(Q, k)[:2])/.85)
            if L > .5 and r.random() < .55: l2 = r.uniform(.18, .42)*L; Y = path(at(Q, k), unit(T*.7+f*.7), l2, 5, lambda k: -UP*1.4*k, r, .06); limbs.append((Y, np.linspace(rb*.38, .003, 5), ph)); string(Y[-1], unit(heading(Y, 1)*.5-UP*.7+r.normal(0, .15, 3)), r.uniform(.42, .74), ph, sky); string(at(Y, .55), unit(-UP*.7+f*.4+T*.3), r.uniform(.36, .56), ph, sky*.9)
            else: string(at(Q, k), d, r.uniform(.40, .68), ph, sky)
            k += r.uniform(.055, .095)*np.interp(L, [.3, 1.3], [2., 1])
        string(Q[-1], unit(heading(Q, 1)-UP*.4), r.uniform(.5, .78), ph, 1.)
    b = B.done(); print('birch cards', len(b['p']))
    for lod in range(4):
        bole(E, P, R, (.5, 1), lod, 1 if not leafy else np.interp(z/H, [0, .3, .6, 1], [1, .85, .7, .9]), np.exp(-np.maximum(z, 0)/.16)*.6, flare(.076, .55, .13, 5, .16, 8), 0, 'tree_small_02_trunk', kind=2, sway=np.clip(z/H, 0, 1)**2)
        for Q, q, ph in limbs:
            if (lod == 1 and q[0] < .009) or lod == 2 and q[0] < .015 or lod == 3: continue
            k = np.unique(np.r_[np.arange(0, len(Q), 2 if lod == 0 else 4), len(Q)-1]); E.tube(Q[k], q[k], 4 if lod == 0 and q[0] > .014 else 3, 'tree_small_02_branches', (.25, .5), lod, 2, sway=np.linspace(.4, 1, len(k)), phase=ph, sky=.8, tile=3)
        E.cards(b, 'tree_small_02_leaves' if leafy else 'tree_small_02_branches', lod, 2 if lod == 0 else 1, 1, 2)

bpy.ops.wm.read_factory_settings(use_empty=True)
for w in sys.argv[sys.argv.index('--')+1:] or ['Fira', 'Firb', 'Firc', 'Summer', 'Bare']:
    if w == 'Fira': fir(w, 3, 8.35, 2.30, .62, .10, .75, .40)
    if w == 'Firb': fir(w, 8, 8.35, 1.80, 1.25, .34, 1.25, .46)
    if w == 'Firc': scots(w, 6, 6.4, 1.6)
    if w in ('Summer', 'Bare'): E = Emit(('tree_small_02_branches', 'tree_small_02_trunk')+(('tree_small_02_leaves',) if w == 'Summer' else ())); oak(E, w == 'Summer'); birch(E, w == 'Summer'); E.save(w)
