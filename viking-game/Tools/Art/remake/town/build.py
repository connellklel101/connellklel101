"""blender -b --factory-startup --python-exit-code 1 --python build.py -- <piece...> [--look] ; writes Art/Town/<piece>.fbx with _LOD0.._LOD2."""
import sys, os, time; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from town_lib import *
import house
OUT = os.environ.get('TOWN_OUT', HERE+'/../../../../unity/Assets/_Wolf/Art/Town')+'/'; args = sys.argv[sys.argv.index('--')+1:]; look = '--look' in args; TMP = __import__('tempfile').gettempdir()+'/'
def make(name):
    if name.startswith('House'): return [house.closed(q, 'ABCDS'.index(name[5])) for q in range(3)], 7
    if name == 'Shed': return [house.shed(q, floor=True) for q in range(3)], 9
    import hall; return hall.make(name)
for name in [a for a in args if a[0] != '-']:
    clear(); t = time.time(); shops, reach = make(name); objs = [s.mesh(f'{name}_LOD{i}' if len(shops) > 1 else name) for i, s in enumerate(shops)]
    for i, o in enumerate(objs):
        for x in objs: x.hide_render = x is not o; x.hide_set(x is not o)
        a = sky(o, reach, 96 if i == 0 else 48); print(f'[{name}] LOD{i}: {len(o.data.polygons)*2} triangles, sky {a.mean():.2f}, {[m.name for m in o.data.materials]}', flush=True)
    for x in objs: x.hide_set(False)
    if look:
        for x in objs: x.hide_render = x is not objs[0]
        me = bpy.data.meshes.new('g'); me.from_pydata([(-40, -40, 0), (40, -40, 0), (40, 40, 0), (-40, 40, 0)], [], [(0, 1, 2, 3)]); g = bpy.data.objects.new('g', me); bpy.context.scene.collection.objects.link(g); m = bpy.data.materials.new('gr'); m.node_tree.nodes['Principled BSDF'].inputs[0].default_value = (.12, .13, .06, 1); me.materials.append(m)
        if 'Hall' in name: import hall; hall.views(name, TMP, shot)
        else: k = 1.35 if name in ('Shed', 'Minster') else 1; k *= 1.4 if name == 'Minster' else 1; shot(TMP+f'k_{name}_a.jpg', (-7*k, 2*k, -9*k), (0, 2.1*k, -.6), 48); shot(TMP+f'k_{name}_b.jpg', (8*k, 2.6*k, 8*k), (0, 1.9*k, 0), 50); shot(TMP+f'k_{name}_c.jpg', (-2.6, 1.7, -6.6*k), (-.8, 1.9, -3.5), 55)
        bpy.data.objects.remove(g)
    for x in objs: x.hide_render = False
    export(objs, OUT+name+'.fbx'); print(f'[{name}] done {time.time()-t:.0f} s', flush=True)
