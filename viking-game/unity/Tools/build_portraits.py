import bpy,numpy as np,struct
from pathlib import Path
# Run Blender with -- followed by the WOLF_PORTRAITS staging directory.
# Use the original .rest meshes from PortraitBake and the untouched BaseNormal.png.
import sys
D=Path(sys.argv[sys.argv.index("--")+1])
art=Path(__file__).resolve().parents[1]/"Assets/_Wolf/Art/Ulfr"
def mesh(f):
 n=int(np.fromfile(f,'<i4',1)[0])
 v=np.fromfile(f,'<f4',n*3,offset=4).reshape(-1,3)
 uv=np.fromfile(f,'<f4',n*2,offset=4+12*n).reshape(-1,2)
 tri=np.fromfile(f,'<i4',offset=4+20*n).reshape(-1,3)
 assert tri.max()<n
 return v,uv,tri
bpy.ops.wm.read_factory_settings(use_empty=True)
def sculpt(f):
 v,uv,tri=mesh(f)
 x,y,z=v.T*1000
 X=abs(x)
 def bell(d,w):return np.exp(-(d/w)**2)
 gate=np.clip((z-76)/32,0,1)
 lip=1626-.0024*x*x
 mouth=bell(X,25)*gate
 socket=bell(X-31,15)*gate
 ridge=mouth*(.91*bell(y-lip-3,3)+1.15*bell(y-lip+4,3)-.66*bell(y-lip,1.9))
 lid=socket*(.84*bell(y-1708,4)+.5*bell(y-1696,3)-.48*bell(y-1712,2.8))
 rest=v.copy()
 rest[:,2]+=(ridge+lid)*.001
 blink=rest.copy()
 blink[:,1]+=.001*socket*(-2.6*bell(y-1707,5)+.92*bell(y-1696,4))
 blink[:,2]+=.00068*socket*bell(y-1703,7)
 lips=rest.copy()
 lips[:,0]-=.00024*x*mouth*bell(y-lip,10)
 lips[:,2]+=.0038*mouth*bell(y-lip,10)
 m=bpy.data.meshes.new(f.stem)
 # Rotate into Blender's Z-up coordinate frame.
 def local(a):return np.column_stack((a[:,0],-a[:,2],a[:,1]))
 m.from_pydata(local(rest).tolist(),[],tri[:,::-1].tolist())
 m.update()
 ob=bpy.data.objects.new(f.stem,m)
 bpy.context.scene.collection.objects.link(ob)
 ob.shape_key_add(name="Basis")
 deltas=[rest-v]
 for name,shape in (("LidClose",blink),("LipRound",lips)):
  key=ob.shape_key_add(name=name,from_mix=False)
  key.data.foreach_set("co",local(shape).ravel())
  result=np.empty_like(v)
  key.data.foreach_get("co",result.ravel())
  deltas.append(np.column_stack((result[:,0],result[:,2],-result[:,1]))-rest)
 data=np.column_stack(deltas)
 ids=np.flatnonzero(abs(data).max(1)>1e-7)
 assert len(ids)>100 and np.isfinite(data).all() and abs(data).max()<.004
 with f.with_suffix(".keys").open("wb") as w:
  w.write(struct.pack("<ii",len(v),len(ids)))
  for i in ids:w.write(struct.pack("<i9f",i,*data[i]))
 if f.stem!="Ulfr":
  bpy.data.objects.remove(ob,do_unlink=True)
  return
 layer=m.uv_layers.new()
 for loop in m.loops:layer.data[loop.index].uv=uv[loop.vertex_index]
 for p in m.polygons:p.use_smooth=True
 smooth=ob.modifiers.new("Portrait subdivision","SUBSURF")
 smooth.levels=2
 smooth.render_levels=2
 ob.select_set(True)
 bpy.context.view_layer.objects.active=ob
for f in sorted(D.glob("*.rest")):sculpt(f)
print("Keys",len(list(D.glob("*.keys"))))
ob=bpy.context.view_layer.objects.active
mat=bpy.data.materials.new("Skin and wool relief")
mat.use_nodes=True
ob.data.materials.append(mat)
nodes=mat.node_tree.nodes
link=mat.node_tree.links.new
def mathnode(op,a,b):
 n=nodes.new("ShaderNodeMath");n.operation=op
 for i,x in enumerate((a,b)):
  if isinstance(x,(int,float)):n.inputs[i].default_value=x
  else:link(x,n.inputs[i])
 return n.outputs[0]
co=nodes.new("ShaderNodeTexCoord").outputs["Object"]
axis=nodes.new("ShaderNodeSeparateXYZ")
link(co,axis.inputs[0])
height=axis.outputs[2]
face=mathnode('GREATER_THAN',height,1.568)
noise=nodes.new("ShaderNodeTexNoise");noise.inputs["Scale"].default_value=390
link(co,noise.inputs[0])
warp=nodes.new("ShaderNodeTexWave")
warp.inputs["Scale"].default_value=110
warp.inputs["Distortion"].default_value=.44
link(co,warp.inputs["Vector"])
weft=nodes.new("ShaderNodeTexWave");weft.bands_direction='Z'
weft.inputs["Scale"].default_value=128
weft.inputs["Distortion"].default_value=.34
link(co,weft.inputs["Vector"])
weave=mathnode('MULTIPLY',warp.outputs['Fac'],weft.outputs['Fac'])
mix=nodes.new("ShaderNodeMixRGB")
link(face,mix.inputs[0]);link(weave,mix.inputs[1]);link(noise.outputs['Fac'],mix.inputs[2])
emit=nodes.new("ShaderNodeEmission");link(mix.outputs[0],emit.inputs[0])
link(emit.outputs[0],nodes.get("Material Output").inputs[0])
img=bpy.data.images.new("Microrelief",2048,2048,alpha=False,float_buffer=True)
img.colorspace_settings.name='Non-Color'
target=nodes.new("ShaderNodeTexImage");target.image=img
nodes.active=target
sc=bpy.context.scene
sc.render.engine='CYCLES';sc.cycles.samples=2
bpy.ops.object.bake(type='EMIT',margin=6)
def pixels(image):
 p=np.empty(2048*2048*4,dtype='f')
 image.pixels.foreach_get(p)
 return p.reshape(2048,2048,4)
h=pixels(img)[:,:,0]
assert np.std(h)>.06
base=bpy.data.images.load(str(D/"BaseNormal.png"))
base.colorspace_settings.name='Non-Color'
p=pixels(base)
dy,dx=np.gradient(h)
n=p[:,:,:3]*2-1
n[:,:,0]-=dx*.26;n[:,:,1]-=dy*.26
n/=np.maximum(.001,np.linalg.norm(n,axis=2,keepdims=True))
p[:,:,:3]=n*.5+.5
base.pixels.foreach_set(p.ravel())
base.filepath_raw=str(art/"Ulfr_normal.png")
base.file_format="PNG"
base.save()
bpy.data.orphans_purge(do_recursive=True)
img.pack()
bpy.ops.wm.save_as_mainfile(filepath=str(D/"Wolf-Portrait91.blend"),compress=True)
