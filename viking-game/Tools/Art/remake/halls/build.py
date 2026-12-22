"""blender -b --factory-startup --python-exit-code 1 --python build.py -- <piece...> [--look] ; writes Art/Halls/<piece>.fbx with _LOD0.._LOD2."""
import sys, os, time; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from halls import *
import town_lib as T
T.SIZE.update(Tar=(2, 2), Blue=(2, 2), Red=(2, 2), Gilt=(2, 2), Gilded=(2, 1), Reds=(2, 1), BlueCarved=(2, 1))
COL = dict(Tar=('OakGrey', (.42, .36, .33)), Blue=('Oak', (.10, .24, .50)), Red=('Oak', (.55, .10, .07)), Gilt=('Oak', (1.5, 1.0, .35)), Gilded=('Carved', (1.3, .9, .4)), Reds=('Carved', (.9, .32, .22)), BlueCarved=('Carved', (.25, .5, 1.)), Glow=(None, (1, .5, .15)), Weave=(None, (.06, .15, .30)))
plain = T.material
def material(name):
    if name in bpy.data.materials: return bpy.data.materials[name]
    if name not in COL: return plain(name)
    base, tint = COL[name]; m = plain(base).copy() if base else bpy.data.materials.new(name); m.name = name; t = m.node_tree; bs = next(n for n in t.nodes if n.type == 'BSDF_PRINCIPLED')
    if base: src = bs.inputs['Base Color'].links[0].from_socket; n = t.nodes.new('ShaderNodeMix'); n.data_type = 'RGBA'; n.blend_type = 'MULTIPLY'; n.inputs[0].default_value = 1; t.links.new(src, n.inputs[6]); n.inputs[7].default_value = (*tint, 1); t.links.new(n.outputs[2], bs.inputs['Base Color'])
    else: bs.inputs['Base Color'].default_value = (*tint, 1)
    return m
T.material = material
OUT = os.environ.get('TOWN_OUT', HERE+'/../../../../unity/Assets/_Wolf/Art/Halls/'); TMP = __import__('tempfile').gettempdir()+'/'; args = sys.argv[sys.argv.index('--')+1:]; look = '--look' in args
ROOFED = ('BurhHallIn', 'FeastTable', 'HighTable', 'FeastBench')
VIEW = dict(AbbeyRoofs=((-2, 9, -26), (3, 3, 0), 60), BurhHall=((-13, 2.5, -36), (0, 5, -15), 50), BurhHallIn=((1, 1.7, -18), (-.5, 3, 5), 70), DaneHall=((-12, 3, -36), (1, 5, -18), 50), DaneLonghall=((18, 3, -12), (3, 3.6, 0), 50), DaneCroft=((10, 2.2, -10), (0, 2.6, 0), 45), Bakehouse=((11, 3, -9), (0, 3, 0), 45), Stable=((13, 3, -12), (0, 2.6, 0), 45), Chapel=((9, 3, -16), (0, 4.6, -1), 50), BurhHouse=((5, 2, -10), (0, 2.4, -2), 45), BurhGate=((-5, 1.8, 11), (0, 4, 0), 50), Palisade=((-2, 1.8, -6), (0, 2.2, 0), 45), Kennel=((8, 2, -5), (0, 1.4, 0), 45), Oven=((-2, 1.6, -4), (0, .8, 0), 45), HighTable=((-4, 1.8, -6), (0, .6, 0), 50), FeastTable=((-3, 1.6, -4), (0, .4, 0), 50), FeastBench=((-2, 1.2, -4), (0, .2, 0), 50), FarmLonghouse=((13, 3, -14), (0, 2.6, 0), 45))
for name in [a for a in args if a[0] != '-']:
    clear(); t = time.time(); f, reach = KIT[name]; objs = [f(q).mesh(f'{name}_LOD{q}') for q in range(3)]; SHOW = int(os.environ.get('HALL_LOD', 0))
    for i, o in enumerate(objs):
        for x in objs: x.hide_render = x is not o; x.hide_set(x is not o)
        a = sky(o, reach, 64 if i == 0 else 32);
        if i and name not in ROOFED+('BurhHall', 'DaneHall'): c = o.data.color_attributes[0]; v = np.empty(len(c.data)*4, np.float32); c.data.foreach_get('color', v); v[::4] = .42+.58*v[::4]; c.data.foreach_set('color', v)   # one coarse face between posts would go black
        if name in ROOFED: c = o.data.color_attributes[0]; v = np.empty(len(c.data)*4, np.float32); c.data.foreach_get('color', v); v[::4] *= .4; c.data.foreach_set('color', v)   # the roof over them is another model
        print(f'[{name}] LOD{i}: {len(o.data.polygons)*2} triangles, sky {a.mean():.2f}, {[m.name for m in o.data.materials]}', flush=True)
    for x in objs: x.hide_set(False)
    if look:
        for x in objs: x.hide_render = x is not objs[SHOW]
        me = bpy.data.meshes.new('g'); me.from_pydata([(-60, -60, 0), (60, -60, 0), (60, 60, 0), (-60, 60, 0)], [], [(0, 1, 2, 3)]); g = bpy.data.objects.new('g', me); bpy.context.scene.collection.objects.link(g); m = bpy.data.materials.new('gr'); m.node_tree.nodes['Principled BSDF'].inputs[0].default_value = (.12, .13, .06, 1); me.materials.append(m)
        eye, at, fov = VIEW.get(name, ((8, 2.4, -11), (0, 2.6, 0), 48)); shot(TMP+f'h_{name}.jpg', eye, at, fov, lamps=[((x, 2.6, z), 160, (1, .6, .3), .3) for x in (0,) for z in (-14, -4, 6, 14)] if name == 'BurhHallIn' else ()); bpy.data.objects.remove(g)
        if name == 'DaneHall': shot(TMP+'h_DaneHallIn.jpg', (.5, 1.7, -20), (-.5, 3, 5), 70, lamps=[((0, 2.6, z), 160, (1, .6, .3), .3) for z in (-14, -4, 6, 14)])
    for x in objs: x.hide_render = False
    export(objs, OUT+name+'.fbx'); print(f'[{name}] done {time.time()-t:.0f} s', flush=True)
