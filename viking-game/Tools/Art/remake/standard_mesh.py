"""blender -b -P standard_mesh.py [-- folder]: the wolf standards' cloth all on the dyed wool; the emblem is embroidered by the shader.
The two thread slots keep one face each, so every scene's three materials stay where they are."""
import bpy, os, sys
here = os.path.dirname(os.path.abspath(__file__))
folder = sys.argv[sys.argv.index('--') + 1] if '--' in sys.argv else os.path.join(here, '../../../unity/Assets/_Wolf/Art/Field')
for k in range(3):
    path = os.path.join(folder, f'WolfStandard{k}.fbx')
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=path)
    o = next(o for o in bpy.data.objects if o.type == 'MESH')
    first = list(dict.fromkeys(p.material_index for p in o.data.polygons))       # Unity numbers the slots by first use
    assert len(first) == 3
    for i, p in enumerate(o.data.polygons):
        p.material_index = first[i] if i < 3 else 0
        p.use_smooth = True
    assert [m.name.split('.')[0] for m in o.data.materials] == ['Warp', 'Ochre', 'Linen']
    bpy.ops.export_scene.fbx(filepath=path, apply_scale_options='FBX_SCALE_UNITS', add_leaf_bones=False, bake_anim=False, axis_forward='-Z', axis_up='Y')
