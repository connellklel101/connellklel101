"""Stage 7: feathers on the fetlocks, the FBX, then everything read back and held against the old files."""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from horse_lib import *
from mathutils.bvhtree import BVHTree
rng = np.random.default_rng(4); bpy.ops.wm.open_mainfile(filepath=OUT+'baked.blend'); ob = bpy.data.objects['Kolfaxi']; P, NO = get(ob); me = ob.data; tree = BVHTree.FromPolygons(P.tolist(), [tuple(f.vertices) for f in me.polygons])
mi = np.empty(len(me.polygons), 'i'); me.polygons.foreach_get('material_index', mi); fv = np.empty(len(mi)*3, 'i'); me.polygons.foreach_get('vertices', fv); fv = fv.reshape(-1, 3); fc = P[fv].mean(1); uv = np.empty(len(mi)*6, 'f'); me.uv_layers[0].data.foreach_get('uv', uv); uv = uv.reshape(-1, 3, 2)
dark = uv[np.where(mi == 0)[0][np.argmin(np.linalg.norm(fc[mi == 0]-[.25, .33, .53], axis=1))]].mean(0); print('feathers take their colour at', dark.round(3))
hv = np.unique(fv[mi == 1]); rim = np.intersect1d(hv, np.unique(fv[mi == 0])); V, F, U = [], [], []
def lock(p, d, L, w, lift, n=4, tuft=None):
    b = len(V); q, no = map(np.array, tree.find_nearest(p.tolist())[:2]); p = q-no*.002; j = rng.uniform(-.0035, .0035, 2)
    for i in range(n+1):
        k = i/n; t = np.cross(d, no); t /= np.linalg.norm(t)+1e-9; W = w*(1-k**1.6)*(.6+.8*k*(1-k)*2)+.0004
        for s in (-1, 1): V.append(p+t*W/2*s); U.append(dark+j+[s*.0012, k*.004])
        if i: a = b+2*i; F.append((a-2, a-1, a+1, a))
        d = d+np.array([0, -.9, 0])/n+(0 if tuft is None else np.array([(tuft-p[0])*9, 0, -.10])); d /= np.linalg.norm(d); p = p+d*L/n; h = tree.find_nearest(p.tolist()); q, no = np.array(h[0]), np.array(h[1]); s = (p-q)@no
        if s < lift*k: p = p+no*(lift*k-s)
for z0 in (.53, -.67):
    for sx in (1, -1):
        me_ = (P[:, 0]*sx > 0) & (abs(P[:, 2]-z0-.03) < .16); back = np.where(me_ & (P[:, 1] > .10) & (P[:, 1] < .225) & (NO[:, 2] < -.45))[0]
        for i in rng.choice(back, 62, replace=False): lock(P[i], NO[i]*.30+[0, -1, 0], rng.uniform(.045, .078)*(1.15 if P[i, 1] < .18 else .8), rng.uniform(.008, .013), rng.uniform(.002, .012), 4, P[back, 0].mean())
        r = rim[me_[rim]]; a = np.arctan2(P[r, 2]-P[r, 2].mean(), P[r, 0]-P[r, 0].mean())
        for g in np.linspace(-np.pi, np.pi, 104, endpoint=False): i = r[np.argmin(abs(np.angle(np.exp(1j*(a-g)))))]; lock(P[i]+[0, .007, 0], NO[i]*.2+[0, -1, 0], rng.uniform(.010, .024), rng.uniform(.0035, .0065), .0018, 1)
f = make('feathers', np.array(V), F); fm = f.data; g = np.array(V); quad = np.array(F); nn = np.cross(g[quad[:, 1]]-g[quad[:, 0]], g[quad[:, 3]]-g[quad[:, 0]]); c = g[quad].mean(1); out = np.array([(c_-np.array(h[0]))@n_*0+np.array(h[1])@n_ for c_, n_, h in zip(c, nn, [tree.find_nearest(x) for x in c.tolist()])])
if (out > 0).mean() < .5: fm.flip_normals()
print('feather strips facing out', max((out > 0).mean(), (out < 0).mean()).round(2)); layer = fm.uv_layers.new(name=me.uv_layers[0].name); li = np.array([l.vertex_index for l in fm.loops]); layer.data.foreach_set('uv', np.array(U, 'f')[li].ravel())
for k in ('Hide', 'Hooves', 'Muzzle'): fm.materials.append(bpy.data.materials[k])
only(ob, f); bpy.ops.object.join(); apply(ob, 'TRIANGULATE'); me = ob.data; me.name = 'Kolfaxi'
for m in me.materials: m.node_tree.nodes.remove(m.node_tree.nodes['BakeTarget'])
export_fbx(OUT+'Kolfaxi.fbx', [ob], skinned=False)

# --- read back
def bring(path):
    old = set(bpy.data.objects); (bpy.ops.import_scene.fbx if path.endswith('fbx') else bpy.ops.wm.obj_import)(filepath=path); return [o for o in bpy.data.objects if o not in old]
def facts(o):
    r = np.empty(len(o.data.vertices)*3, 'f'); o.data.vertices.foreach_get('co', r); r = r.reshape(-1, 3); return dict(name=o.name, loc=tuple(round(x, 4) for x in o.location), rot=tuple(round(x, 4) for x in o.rotation_euler), scale=tuple(round(x, 4) for x in o.scale), raw=(r.min(0).round(3).tolist(), r.max(0).round(3).tolist()), tris=sum(len(p.vertices)-2 for p in o.data.polygons), mats=[m.name.split('.')[0] for m in o.data.materials], used=np.bincount([p.material_index for p in o.data.polygons]).tolist(), uv=[u.name for u in o.data.uv_layers])
def corners(o):
    m = o.data; vi = np.array([l.vertex_index for l in m.loops]); u = np.array([l.uv[:] for l in m.uv_layers[0].data]).round(5); n = np.array([l.vector[:] for l in m.corner_normals]).round(2); mat = np.repeat([p.material_index for p in m.polygons], [len(p.vertices) for p in m.polygons]); return len(np.unique(np.c_[vi, u, n, mat], axis=0))
bpy.data.objects.remove(ob); res = {}
for name, d in (('Kolfaxi.fbx', 'Steading/'), ('KolfaxiHair.obj', 'Houses/'), ('KolfaxiBridle.obj', 'Houses/')):
    a = bring(ART+d+name); b = bring(OUT+name); assert len(a) == len(b) == 1, (a, b); A, B = facts(a[0]), facts(b[0]); print('OLD', A); print('NEW', B, 'Unity vertices about', corners(b[0]))
    assert A['loc'] == B['loc'] and A['rot'] == B['rot'] and A['scale'] == B['scale'] and A['mats'] == B['mats'], name; res[name] = b[0]; bpy.data.objects.remove(a[0])
k = res['Kolfaxi.fbx']; h = k.matrix_world; P = np.array([h@v.co for v in k.data.vertices]); P = np.c_[P[:, 0], P[:, 2], -P[:, 1]]; hgt = np.ptp(P[:, 1]); print('height', hgt.round(4)); assert 2 <= hgt <= 2.6
tree = BVHTree.FromPolygons(P.tolist(), [tuple(f.vertices) for f in k.data.polygons]); sd = bring(ART+'Houses/KolfaxiSaddle.obj')[0]; S = np.array([sd.matrix_world@v.co for v in sd.data.vertices]); S = np.c_[S[:, 0], S[:, 2], -S[:, 1]]
inn = S[(np.hypot(S[:, 0], S[:, 1]-1.15) < .47) & (S[:, 1] > 1.08)]; g = np.array([(v-np.array(r[0]))@np.array(r[1]) for v in inn for r in [tree.find_nearest(v.tolist())]]); print('saddle to skin, mm: 1/10/50 %', (np.percentile(g, [1, 10, 50])*1000).round(1), 'sunk over 2 mm', (g < -.002).mean().round(3))

for o in [o for o in bpy.data.objects if o.type == 'MESH' and o not in res.values()]: bpy.data.objects.remove(o)
for n, o in res.items(): o.name = n.split('.')[0]; [setattr(m, 'name', m.name.split('.')[0]) for m in o.data.materials if m.name.split('.')[0] not in bpy.data.materials]
bpy.ops.wm.save_as_mainfile(filepath=OUT+'readback.blend')
