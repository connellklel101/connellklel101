import bpy,numpy as np,json,sys
from pathlib import Path
out=Path(__file__).parent
root=out.parents[1]/'unity/Assets/_Wolf/Art'
with (out/'source.jsonl').open('w') as log:
 for p in sorted(root.glob('*/*')):
    if p.suffix not in ('.obj','.fbx') or p.parent.name=='Placeholder':continue
    bpy.ops.wm.read_factory_settings(use_empty=True)
    if p.suffix=='.obj':bpy.ops.wm.obj_import(filepath=str(p))
    else:bpy.ops.import_scene.fbx(filepath=str(p),use_anim=False)
    meshes=[]
    for ob in list(bpy.context.scene.objects):
        if ob.type!='MESH':continue
        m=ob.data
        v=np.empty(len(m.vertices)*3,'f');m.vertices.foreach_get('co',v)
        assert np.isfinite(v).all()
        if m.uv_layers:
            uv=np.empty(len(m.loops)*2,'f');m.uv_layers.active.data.foreach_get('uv',uv)
            assert np.isfinite(uv).all()
        rig=ob.find_armature()
        bones={b.name for b in rig.data.bones} if rig else set()
        groups={g.index for g in ob.vertex_groups if g.name in bones}
        bad=sum(sum(g.weight for g in vert.groups if g.group in groups)<.0001 for vert in m.vertices) if rig else 0
        meshes.append([ob.name,len(m.vertices),len(m.polygons),len(m.uv_layers),len(bones),bad])
    print(json.dumps([str(p.relative_to(root)),meshes]),file=log,flush=True)

