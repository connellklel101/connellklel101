"""Stage 6: a bridle built on the new head. Straps are swept along paths felt out on the skin. Writes KolfaxiBridle.obj."""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from horse_lib import *
from mathutils.bvhtree import BVHTree
bpy.ops.wm.open_mainfile(filepath=OUT+'baked.blend'); ob = bpy.data.objects['Kolfaxi']; P, _ = get(ob); tree = BVHTree.FromPolygons(P.tolist(), [tuple(f.vertices) for f in ob.data.polygons])
MATS = ['Leather', 'Dark', 'Bronze', 'Shadow']; V, F, U, M = [], [], [], []
def unit(v): v = np.asarray(v, float); return v/(np.linalg.norm(v, axis=-1, keepdims=True)+1e-9)
def grid(p, uv, mat, closed_u=False):
    """p: (n, m, 3) rings of m points; each ring is closed."""
    n, k = p.shape[:2]; b = sum(map(len, V)); V.append(p.reshape(-1, 3)); i = np.arange(n if closed_u else n-1)
    for a in i:
        c = (a+1) % n
        for j in range(k): j2 = (j+1) % k; F.append((b+a*k+j, b+a*k+j2, b+c*k+j2, b+c*k+j)); U.append([(uv[0][a], uv[1][j]), (uv[0][a], uv[1][j+1]), (uv[0][a+1], uv[1][j+1]), (uv[0][a+1], uv[1][j])]); M.append(MATS.index(mat))
    if not closed_u:
        for a, r in ((0, range(k-1, -1, -1)), (n-1, range(k))): F.append(tuple(b+a*k+j for j in r)); U.append([(.01*np.cos(j), .01*np.sin(j)) for j in range(k)]); M.append(MATS.index(mat))
def even(p, step, closed=False):
    p = np.asarray(p, float); p = np.r_[p, p[:1]] if closed else p; d = np.r_[0, np.cumsum(np.linalg.norm(np.diff(p, axis=0), axis=1))]; n = max(int(d[-1]/step), 2); q = np.linspace(0, d[-1], n+1); o = np.stack([np.interp(q, d, p[:, i]) for i in range(3)], 1); return o[:-1] if closed else o
def lay(p, lift, closed=False, rounds=8):
    """Press a path onto the skin, smooth it, and give the way out at each point."""
    def near(q): r = [tree.find_nearest(v) for v in q.tolist()]; return np.array([v[0] for v in r]), np.array([v[1] for v in r])
    def soft(q): w = .25*(np.roll(q, 1, 0)+np.roll(q, -1, 0))+.5*q; w = w if closed else np.r_[q[:1], w[1:-1], q[-1:]]; return w
    for _ in range(rounds): h, n = near(p); p = soft(h+n*lift)
    h, n = near(p); s = ((p-h)*n).sum(1); p = p+n*np.maximum(lift-s, 0)[:, None]
    for _ in range(6): n = unit(soft(n))
    return p, n
def strap(p, n, w, t, mat, closed=False, off=0., rise=0.):
    d = unit(np.roll(p, -1, 0)-np.roll(p, 1, 0)) if closed else unit(np.gradient(p, axis=0)); n = unit(n-d*(n*d).sum(1)[:, None]); s = np.cross(d, n)
    c = np.array([(-.5, -.5), (-.5, .15), (-.43, .5), (.43, .5), (.5, .15), (.5, -.5)])*[w, t]; g = p[:, None]+s[:, None]*(c[None, :, :1]+off)+n[:, None]*(c[None, :, 1:]+rise+t/2)
    L = np.r_[0, np.cumsum(np.linalg.norm(np.diff(np.r_[p, p[:1]] if closed else p, axis=0), axis=1))]; q = np.r_[0, np.cumsum(np.linalg.norm(np.diff(np.r_[c, c[:1]], axis=0), axis=1))]; grid(g, (L, q), mat, closed)
def belt(p, n, w=.021, t=.0042, closed=False):
    """A strap with a darker stitched rim on both sides."""
    strap(p, n, w, t, 'Leather', closed)
    for k in (-1, 1): strap(p, n, .0026, .0056, 'Dark', closed, k*(w/2-.0011), -.0004)
def tube(p, r, mat, closed=False, k=8):
    d = unit(np.roll(p, -1, 0)-np.roll(p, 1, 0)) if closed else unit(np.gradient(p, axis=0)); a = unit(np.cross(d, [.3, .9, .2])); b = np.cross(d, a); q = np.linspace(0, 2*np.pi, k+1); L = np.r_[0, np.cumsum(np.linalg.norm(np.diff(np.r_[p, p[:1]] if closed else p, axis=0), axis=1))]
    grid(p[:, None]+(a[:, None]*np.cos(q[:-1])[None, :, None]+b[:, None]*np.sin(q[:-1])[None, :, None])*np.reshape(r, (-1, 1, 1)), (L, q*np.mean(r)), mat, closed)
def frame(c, n, u): n = unit(n); u = unit(np.asarray(u)-n*np.dot(u, n)); return lambda a, b, h=0.: np.asarray(c)+u*a+np.cross(n, u)*b+n*h
def dome(c, n, r, h, mat, k=14):
    f = frame(c, n, [.2, 1, .1]); a = np.linspace(0, 2*np.pi, k+1); g = np.array([[f(r*e*np.cos(x), r*e*np.sin(x), h*z) for x in a[:-1]] for e, z in ((1, -.4), (1, .25), (.86, .55), (.72, .55), (.60, .8), (.32, 1.), (.02, 1.05))]); grid(g[:, ::-1], (np.linspace(0, r*1.5, 7), a*r), mat)
def buckle(p, n, d, w):
    """Frame, bar and tongue, over a dark gap, with a keeper below."""
    f = frame(p, n, d); a, b = .0125, w/2+.0042; tube(np.array([f(x*a, y*b, .0062) for x, y in ((-1, -.8), (-1, .8), (-.8, 1), (.8, 1), (1, .8), (1, -.8), (.8, -1), (-.8, -1))]), .0021, 'Bronze', True, 8); tube(np.array([f(-a, 0, .0072), f(0, 0, .0085), f(a*1.05, 0, .0075)]), .0014, 'Bronze', False, 6)
    q = np.array([f(x, 0, 0.) for x in (-.009, 0, .009)]); strap(q, np.tile(unit(n), (3, 1)), w*.86, .0052, 'Shadow')
    for e in (.026, .045): q = np.array([f(e+x, 0, 0) for x in (-.0035, .0035)]); strap(q, np.tile(unit(n), (2, 1)), w+.0032, .0074, 'Dark')
    for e in (-.026, -.040, -.054): q = np.array([f(e+x, 0, 0) for x in (-.0014, .0014)]); strap(q, np.tile(unit(n), (2, 1)), .0028, .0046, 'Shadow')
def side(s, h):
    o = head_to(s, h, .4); r = tree.ray_cast(o.tolist(), (-1, 0, 0)); return np.array(r[0])
def arc(s, h, up, a0, a1, k=40):
    """From inside the head outwards, turning from +x over 'up' (in s, h)."""
    o = head_to(s, h); u = unit(head_to(s+up[0], h+up[1])-o); r = []
    for a in np.radians(np.linspace(a0, a1, k)): d = np.array([np.cos(a), 0, 0])+u*np.sin(a); q = o.copy(); g = tree.ray_cast(q.tolist(), d.tolist()); r.append(np.array(g[0]) if g[0] and g[3] < .22 else q+d*.09)
    return np.array(r)
X = np.array([-1, 1, 1]); LIFT = .0012
# noseband
p, n = lay(even(arc(.392, -.095, (-.10, 1), 0, 360, 97)[:-1], .010, True), LIFT, True); belt(p, n, .023, closed=True)
for sg in (1, -1):
    for x in (.35, .6): i = np.argmin(np.linalg.norm(p-np.array([0, 0, 0])-p[np.argmax(p[:, 1])]*0-p[int(len(p)*(x*.25 if sg > 0 else .5-x*.25))], axis=1)); dome(p[i]+n[i]*.0045, n[i], .0042, .0032, 'Bronze', 10)
# headstall: one strap from ring to ring over the poll
mouth = side(.506, -.128); cheek = [side(s, h) for s, h in ((.485, -.122), (.44, -.112), (.38, -.110), (.31, -.118), (.24, -.128), (.17, -.126), (.105, -.112))]; top = arc(.045, -.10, (-.115, .12), 4, 90, 24)
half = np.r_[cheek, top]; p, n = lay(even(np.r_[half, (half*X)[::-1][1:]], .0105), LIFT, rounds=14); belt(p, n)
near = lambda q: np.argmin(np.linalg.norm(p-q, axis=1)); T = unit(np.gradient(p, axis=0))
hs_, hn = p.copy(), n.copy()
for sg in (1, -1):
    m = np.array([sg, 1, 1]); i = near(side(.30, -.118)*m); buckle(p[i]+n[i]*.001, n[i], T[i]*sg, .021)
    i = near(side(.392, -.110)*m); dome(p[i]+n[i]*.0055, n[i], .0125, .0055, 'Bronze')
# browband, with a boss at each end
q, k = lay(even(arc(.088, -.085, (.03, 1), -2, 182, 60), .0105), LIFT+.0035, rounds=10); belt(q, k, .019)
for i in (0, -1): dome(q[i]+k[i]*.0055, k[i], .0155, .0065, 'Bronze', 18)
# throat strap hangs a finger clear of the throat
a = p[near(side(.075, -.112))]+[.003, 0, -.004]; g = np.array([a, a+[-.004, -.055, -.012], [.060, 1.795, a[2]-.035], [0, 1.768, a[2]-.040]]); g = pchip(np.arange(4), g, np.linspace(0, 3, 30)); q = even(np.r_[g, (g*X)[::-1][1:]], .012); h = [tree.find_nearest(v) for v in q.tolist()]; c = np.array([v[0] for v in h]); k = np.array([v[1] for v in h]); s = ((q-c)*k).sum(1)
q = q+k*np.maximum(.005-s, 0)[:, None]
for _ in range(4): q[1:-1] = .25*(q[:-2]+q[2:])+.5*q[1:-1]
belt(q, unit(np.c_[q[:, 0]*3, -(1-abs(q[:, 0])/.1).clip(0, 1), 0*q[:, 0]+.02]), .015, .0036)
# bit: loose rings, the bar going in at the corner of the mouth, and the reins
for sg in (1, -1):
    m = np.array([sg, 1, 1]); c = mouth*m+[sg*.0085, -.012, -.002]; f = frame(c, [sg, 0, .12], [0, 1, 0]); a = np.linspace(0, 2*np.pi, 33)[:-1]; tube(np.array([f(.034*np.cos(x), .034*np.sin(x)) for x in a]), .0036, 'Bronze', True, 9)
    tube(np.array([c+[sg*.006, .012, 0], c+[-sg*.004, .012, .001], c+[-sg*.03, .011, .006]]), np.array([.0062, .0058, .005]), 'Bronze', False, 9); tube(np.array([c+[sg*.0045, .034, .0], cheek[0]*m+[sg*.004, .0, 0]]), .004, 'Dark', False, 8)
    e = hs_[0 if sg > 0 else -1]; b = f(.034, 0); q = np.array([b+[sg*.004, -.006, 0], b+[sg*.005, .006, -.001], (b+e)/2+[sg*.006, 0, 0], e+[sg*.004, 0, 0]]); strap(even(q, .008), np.tile([sg, 0, .1], (len(even(q, .008)), 1)), .019, .0042, 'Leather')
    r = f(-.006, -.034*(1 if f(0, .01)[2] > c[2] else -1)); g = np.array([r+[0, 0, .004], r+[sg*.012, -.004, -.05], [sg*.150, 1.655, 1.16], [sg*.212, 1.690, .84], [sg*.232, 1.765, .58], [sg*.222, 1.850, .36]]); q = even(pchip(np.arange(6), g, np.linspace(0, 5, 80)), .022)
    h = [tree.find_nearest(v) for v in q.tolist()]; cc = np.array([v[0] for v in h]); k = np.array([v[1] for v in h]); s = ((q-cc)*k).sum(1); q = q+k*np.maximum(.010-s, 0)[:, None]*np.r_[0, 0, np.ones(len(q)-2)][:, None]
    for _ in range(3): q[1:-1] = .25*(q[:-2]+q[2:])+.5*q[1:-1]
    k = np.tile([sg, .12, 0], (len(q), 1)); strap(q, k, .017, .0038, 'Leather')
    for z in (-1, 1): strap(q, k, .0024, .005, 'Dark', False, z*.0075, -.0003)
    i = 5; strap(q[i:i+2]*.7+q[i:i+1]*.3, k[i:i+2], .021, .0074, 'Dark'); dome(q[2]+unit(k[2])*.0045, k[2], .0055, .003, 'Bronze', 10)
V = np.concatenate(V); b = make('KolfaxiBridle', V, F); me = b.data
for x, c in zip(MATS, ((.13, .055, .028), (.05, .024, .014), (.55, .33, .12), (.007, .005, .004))): y = bpy.data.materials.new(x); me.materials.append(y); y.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value = (*c, 1); y.node_tree.nodes['Principled BSDF'].inputs['Metallic'].default_value = x == 'Bronze'; y.node_tree.nodes['Principled BSDF'].inputs['Roughness'].default_value = .38 if x == 'Bronze' else .55
me.polygons.foreach_set('material_index', np.array(M, 'i')); uv = me.uv_layers.new(name='UVMap'); assert len(me.polygons) == len(U); uv.data.foreach_set('uv', np.concatenate([np.array(u, 'f') for u in U]).ravel())
only(b); bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.mesh.normals_make_consistent(inside=False); bpy.ops.object.mode_set(mode='OBJECT'); bpy.ops.object.shade_smooth_by_angle(angle=np.radians(42)); apply(b, 'TRIANGULATE')
deep = np.array([(np.array(v)-np.array(r[0]))@np.array(r[1]) for v in V.tolist() for r in [tree.find_nearest(v)]]); print('triangles', len(me.polygons), 'per slot', np.bincount([p.material_index for p in me.polygons]), 'low', V.min(0).round(3), 'high', V.max(0).round(3), 'deepest', deep.min().round(4), 'share under the skin', (deep < -.002).mean().round(3))
only(b); bpy.ops.wm.obj_export(filepath=OUT+'KolfaxiBridle.obj', export_selected_objects=True, forward_axis='NEGATIVE_Z', up_axis='Y', export_normals=True, export_uv=True, export_materials=True)
bpy.data.objects.remove(ob); bpy.ops.wm.save_as_mainfile(filepath=OUT+'bridle.blend')
