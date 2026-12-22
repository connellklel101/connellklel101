"""After pictures from the exported files only, with before.py's views."""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from horse_lib import *
import studio
VIEWS = {'full': ((1, -.55, .12), (.5, .5, .5), 1.3), 'face': ((.9, -.7, .08), (.5, .14, .83), .46)}
s = studio.setup()
def bring(p): old = set(bpy.data.objects); (bpy.ops.import_scene.fbx if p.endswith('fbx') else bpy.ops.wm.obj_import)(filepath=p); o = [o for o in bpy.data.objects if o not in old][0]; return o
k = bring(OUT+'Kolfaxi.fbx'); coated(k); h = bring(OUT+'KolfaxiHair.obj'); haired(h); studio.shoot([k, h], OUT+'after_horse', VIEWS)
b = bring(OUT+'KolfaxiBridle.obj'); sd = bring(ART+'Houses/KolfaxiSaddle.obj')
C = {'Leather': (.13, .055, .028), 'Dark': (.05, .024, .014), 'Bronze': (.55, .33, .12), 'Shadow': (.007, .005, .004)}
for o in (b, sd):
    for i, m in enumerate(o.data.materials): n = m.name.split('.')[0]; print(o.name, n); o.data.materials[i] = studio.surface(n, colour=C.get(n, (.16, .07, .035) if i % 2 == 0 else (.10, .09, .075)), rough=.38 if n == 'Bronze' else .6, metal=float(n == 'Bronze'))
studio.shoot([k, h, b, sd], OUT+'after_horse', {'tack': VIEWS['full'], 'tackface': VIEWS['face']})
m = np.array(k.matrix_world.to_3x3()); P = np.array([k.matrix_world@v.co for v in k.data.vertices]); g = np.c_[P[:, 0], P[:, 2], -P[:, 1]]; g = stride_pose(g, .12, 1., True); w = np.c_[g[:, 0], -g[:, 2], g[:, 1]]; k.data.vertices.foreach_set('co', (w@m).astype('f').ravel()); k.data.update()
studio.shoot([k, h, b, sd], OUT+'after_horse', {'stride': ((1, -.25, .06), (.5, .5, .5), 1.3)})
