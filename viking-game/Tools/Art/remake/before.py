import sys, os, bpy; sys.path.insert(0, os.path.dirname(__file__))
import studio; from studio import ART, surface
what, out = sys.argv[sys.argv.index('--')+1:][:2]
studio.setup()
def fbx(p): bpy.ops.import_scene.fbx(filepath=ART+p)
def obj(p): bpy.ops.wm.obj_import(filepath=ART+p)
if what == 'dog':
    fbx('Field/HwitaRest.fbx')
    m = surface('coat', ART+'Field/Hwita.png', ART+'Field/Hwita_Normal.png', .78, strength=.37)
elif what == 'horse':
    fbx('Steading/Kolfaxi.fbx'); obj('Houses/KolfaxiHair.obj')
objs = [o for o in bpy.context.scene.objects if o.type == 'MESH']
for o in objs:
    print('MODEL', o.name, len(o.data.polygons), [tuple(round(x, 3) for x in v) for v in studio.bounds([o])], [m.name for m in o.data.materials], flush=True)
    if what == 'dog': o.data.materials.clear(); o.data.materials.append(m)
    elif what == 'horse':
        for i, k in enumerate(o.data.materials):
            t = {'Hide': 'Coat', 'Hooves': 'Horn', 'Muzzle': 'Muzzle'}.get(k.name.split('.')[0])
            o.data.materials[i] = surface(k.name, ART+f'Field/Kolfaxi{t}.png', ART+f'Field/Kolfaxi{t}_Normal.png', .6) if t else surface(k.name, colour=(.03, .02, .016), rough=.6)
VIEWS = {'dog': {'full': ((.75, -1, .38), (.5, .5, .42), 1.25), 'face': ((.6, -1, .1), (.55, .17, .72), .46)},
         'horse': {'full': ((1, -.55, .12), (.5, .5, .5), 1.3), 'face': ((.9, -.7, .08), (.5, .14, .83), .46)}}
studio.shoot(objs, out, VIEWS[what])
