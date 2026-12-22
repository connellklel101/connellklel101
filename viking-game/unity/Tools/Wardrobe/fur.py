import bpy,numpy as np,struct,sys,math
from pathlib import Path
from mathutils import Vector
D=Path(sys.argv[sys.argv.index("--")+1]).resolve()
base=D.parent/"Cast92"
art=Path(__file__).resolve().parents[2]/"Assets/_Wolf/Art"
def read(path):
 n=int(np.fromfile(path,"<i4",1)[0])
 v=np.fromfile(path,"<f4",n*3,offset=4).reshape(-1,3)
 norm=np.fromfile(path,"<f4",n*3,offset=4+n*12).reshape(-1,3)
 uv=np.fromfile(path,"<f4",n*2,offset=4+n*24).reshape(-1,2)
 weights=np.fromfile(path,"<f4",n*8,offset=4+n*32).reshape(-1,8)
 faces=np.fromfile(path,"<i4",offset=4+n*64).reshape(-1,3)
 return v,norm,uv,weights,faces

def rest(name):
 v,n,uv,w,tri=read(base/(name+".source"))
 with (base/(name+".remodel")).open("rb") as f:
  count,size=struct.unpack("<ii",f.read(8))
  v=np.fromfile(f,"<f4",size*3).reshape(-1,3);n=np.fromfile(f,"<f4",size*3).reshape(-1,3)
  ab=np.fromfile(f,"<i4",size*2).reshape(-1,2)
  tri=np.fromfile(f,"<i4",struct.unpack("<i",f.read(4))[0]).reshape(-1,3)
 return v,n,uv[ab].mean(1),tri
def local(v):return np.column_stack((v[:,0],-v[:,2],v[:,1]))
def unit(a):return a/np.maximum(1e-8,np.linalg.norm(a,axis=1)[:,None])

bpy.ops.wm.read_factory_settings(use_empty=True)
rng=np.random.default_rng(991)
scene=bpy.context.scene
v,n,uv,t=rest("Ulfr")
# Use the wool islands of the common winter atlas. Exclude the metal clasps and the straps.
atlas=bpy.data.images.load(str(art/"Ulfr"/"Ulfr_Winter.png"))
atlas.colorspace_settings.name='Non-Color'
width,height=atlas.size[:]
pixels=np.empty(height*width*4,"f");atlas.pixels.foreach_get(pixels)
pixels=pixels.reshape(height,width,4)
def sample(coords):
 return pixels[(coords[:,1]*(height-1)).astype(int),(coords[:,0]*(width-1)).astype(int),:3]
a,b,c=v[t].transpose(1,0,2)
size=np.linalg.norm(np.cross(b-a,c-a),axis=1)
x,h,z=v[t].mean(1).T
wool=(h>1.235)&(h<1.593)&(abs(x)<.392)&((abs(x)>.108)|(z<-.065))&(t.max(1)<36343)
wool&=~((z>.14)&(abs(x)<.216)&(h<1.39))
i=rng.choice(len(t),60000,p=size*wool/(size*wool).sum())
ids=t[i]
w=rng.dirichlet([1,1,1],len(ids))
def interp(data):return np.einsum('ij,ijk->ik',w,data[ids])
p=interp(v);direction=unit(interp(n));tex=interp(uv);rgb=sample(tex)
r,g,b=rgb.T
ok=(r>.25)&(g>.21)&(b>.165)&(r-b<.195)&(r>=b-.028)&(g-b<.134)
ok&=(direction[:,1]>-.38)
use=np.flatnonzero(ok)
print("wool samples",len(use),flush=True)
assert len(use)>6000
chosen=rng.choice(use,2600,replace=False)
ix=np.repeat(chosen,3)
roots=p[ix]
normal=direction[ix]
count=len(ix)
def rnd(lo,hi):return rng.uniform(lo,hi,(count,1))
def spread(a):return np.repeat(a[::3],3,axis=0)
x,y,z=roots.T
gravity=np.column_stack((x*2.5,-np.ones(count),z*1.6))
flow=unit(gravity-normal*(normal*gravity).sum(1)[:,None])
side=unit(np.cross(normal,flow))
fan=spread(rnd(-.4,.4))+rnd(-.16,.16)
flow=unit(flow+fan*side)
length=spread(rnd(.018,.044))*rnd(.73,1.18)
rise=rnd(.005,.016)
curl=rnd(-.005,.005)
fluff=rnd(-.0028,.0028)
twist=rnd(-.72,.72)
span=rnd(.00074,.00215)
side=unit(np.cross(normal,flow))
roots=roots+side*fluff
paths=[];verts=[];norms=[];uvs=[];radii=[]
for j,s in enumerate([0,.29,.67,1]):
 center=roots+length*s*flow+normal*(rise*(np.sin(2.3*s)+.15*s)-.0019)+side*curl*np.sin(4*s)
 across=unit(side+normal*(twist+s*.36))
 radius=span*[.38,.55,.32,.014][j]
 paths.append(center);radii.append(radius)
 for sign in [-1,1]:
  verts.append(center+sign*radius*across)
  norms.append(unit(normal+side*sign*.22+flow*(s-.5)*.46))
  uvs.append(tex[ix]+np.array([sign*.00035,s*.0016]))
hair=bpy.data.hair_curves.new('Winter undercoat and guard hairs')
hair.add_curves([4]*count)
hair.position_data.foreach_set('vector',local(np.stack(paths,axis=1).reshape(-1,3)).astype('f').ravel())
hair.attributes.new('radius','FLOAT','POINT').data.foreach_set('value',np.stack(radii,1).astype('f').ravel())
obj=bpy.data.objects.new('Editable guard hairs',hair)
scene.collection.objects.link(obj)
obj.hide_set(True);obj.hide_render=True
V=np.stack(verts,1).reshape(-1,3).astype('f')
N=np.stack(norms,1).reshape(-1,3).astype('f')
U=np.stack(uvs,1).reshape(-1,2).astype('f')
F=(np.arange(count)[:,None,None]*8+np.array([[0,1,3],[0,3,2],[2,3,5],[2,5,4],[4,5,7],[4,7,6]])).reshape(-1,3).astype('<i4')
m=bpy.data.meshes.new("Winter fleece")
m.from_pydata(local(V).tolist(),[],F.tolist());m.update()
assert not m.validate()
layer=m.uv_layers.new()
loopids=np.empty(len(m.loops),'i');m.loops.foreach_get('vertex_index',loopids)
layer.data.foreach_set('uv',U[loopids].ravel())
obj=bpy.data.objects.new("Skinned coat fibres",m);scene.collection.objects.link(obj)
m.normals_split_custom_set_from_vertices(local(N).tolist())
with (D/'Pelt.bin').open('wb') as file:
 file.write(struct.pack('<ii',count,len(F)*3))
 for a in (V,N,U,ids[ix].astype('<i4'),w[ix].astype('f'),F):file.write(a.tobytes())
 # Verify the carrier patch is the same across the skinned combat outfits.
 for name in ['Hrolf','Sigtrygg','Asgeir','Bjarki','Eadwulf','Flax','Iron','Dark','Russet','Grim','Eydis','Beornoth']:
  pts,_,_,_=rest(name)
  gap=np.linalg.norm(pts[ids[ix]]-v[ids[ix]],axis=2)
  print(name,round(np.percentile(gap,95)*1000,1),round(gap.max()*1000,1),flush=True)
bpy.ops.wm.save_as_mainfile(filepath=str(D.parent.parent/'outputs/Wolf-Fleece93.blend'),compress=True)


