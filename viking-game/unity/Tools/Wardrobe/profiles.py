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

import re,random
rng=np.random.default_rng(930)
bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene
def bell(x,w):return np.exp(-(x/w)**2)
def clamp(x):return np.clip(x,0,1)
def margins(v,t):
 a,b,c=v[t].transpose(1,0,2)
 n=np.cross(b-a,c-a)
 total=np.zeros_like(v)
 for j in range(3):np.add.at(total,t[:,j],n)
 return unit(total)
group={}
slots=set()
main={'Ulfr','Sigtrygg','Hrolf','Grim','Eydis','Asgeir','Beornoth','Eadwulf','Bjarki'}
for row in (D/'actors.tsv').read_text(encoding="utf-8-sig").splitlines():
 sceneid,role,name,tex,coat,hair,path=row.split('\t')
 if role=="Gytha" and not sceneid.startswith("L_cyneburh"):continue
 if name in main or role in ('Visual','Player','Aldric','Brother Wynstan','Cenwulf','Bishop_Wigmund','Leofrun','Osric','Radbod','Radbod_Brazier','Saxon boy','Godric_Scop','Hallbjorn','Thorvald'):continue
 key=sceneid+'/'+re.sub(r'#\d+/', '/',path,count=1)
 assert key not in slots,key
 slots.add(key)
 group.setdefault(name,[]).append((key,role,coat))
print('Individuals',len(slots),flush=True)
def sculpt(name,role,v,n,key):
 # Morph a rest pose in metres. Avoid the eye inserts and the moving edges of the lips.
 r=random.Random(key)
 u=r.uniform
 x,h,z=(v*1000).T
 X=abs(x);sign=np.sign(x)
 bridge,jaw,cheek,chin,brow,tip,bend,ears=[u(-1,1) for j in range(8)]
 age=u(.08,1)
 if name in ('Saxon','Leofrun','Aldric'):age=.05
 if role in ('Ealhstan','AshbyElder','Reeve','Aethelhard'):age=1
 if role in ('Smith','Thegn','Saebald','Gunnar'):jaw,chin=.96,.68
 if role=='Eadric':bridge,brow,cheek=.91,.84,-.65
 if role=='Mildgyth':jaw,brow,chin=-.63,.46,.42
 side=clamp((z-38)/53)*clamp((1785-h)/38)*clamp((h-1566)/28)
 side*=1-bell(h-1702,9)*bell(X-31,21)
 nose=bell(X,10.4)*bell(h-1685,24)
 flare=bell(X-10,6)*bell(h-1664,7)
 malar=bell(X-46,22)*bell(h-1668,17)
 lower=bell(X-54,25)*bell(h-1616,26)
 point=bell(h-1593,15)*bell(X,28)
 browpad=bell(h-1718+.004*(X-30)**2,7)*bell(X-31,22)
 fold=bell(X-19+.46*(h-1654),3)*bell(h-1641,14)
 tipmask=bell(X,12)*bell(h-1668,9)
 crease=bell(h-1737-1.2*np.sin(x*.16),2.5)*bell(X,40)
 relief=np.zeros_like(v)
 relief[:,0]=side*(2.5*bend*nose+sign*(7*jaw*lower+4.6*cheek*malar+2*tip*flare))
 relief[:,1]=side*(3*tip*tipmask+1.4*bend*browpad*sign-3.6*chin*point)
 relief[:,2]=side*(4.3*bridge*nose+3.1*tip*tipmask+4.4*cheek*malar+3.8*chin*point+2.3*brow*browpad-1.1*age*fold-.74*age*crease+1.1*bend*sign*malar)
 relief[:,0]+=sign*ears*3*bell(X-92,9)*bell(h-1679,22)*bell(z-7,23)
 build=u(-1,1)
 relief[:,0]+=build*sign*6*bell(X-238,84)*bell(h-1380,97)
 relief[:,2]+=build*3*bell(h-1344,97)*bell(X,175)*np.sign(z)
 relief[h<1550]=0
 relief[abs(relief)<.13]=0
 return relief*.001
def coatcut(name,v,n,key):
 r=random.Random(key);x,h,z=v.T
 a=np.arctan2(x,z)
 hem={'Cloak':.621,'Noble':.572,'Tunic':.599,'Habit':.201,'Dress':.201}[name]
 depth=r.uniform(.002,.008)
 frequency=r.randint(9,18)
 bias=r.uniform(-.012,.012)
 phase=r.random()*6.28
 waist=1.12 if name=='Dress' else 1.055
 skirt=clamp((waist-h-.04)/.16)
 tuck=bell(h-waist-.104,.099)
 drape=depth*skirt*(.82+.62*np.sin(a*frequency+4*h+phase))
 drape+=.003*tuck*(1+np.sin(74*h+np.sin(8*a+phase)))
 drape+=.003*bell(h-1.408,.074)*bell(abs(x)-.228,.146)*(.8+np.sin(13*a+phase))
 d=n*drape[:,None]
 d[:,1]+=bell(h-hem,.132)*(bias+.005*np.sin(a*5+phase))
 d[abs(d)<.00042]=0
 return d
coats=['Tunic','Dress','Habit','Cloak','Noble']
for coat in coats:group[coat]=[(f'Cut{j}',coat,coat) for j in range(8)]
for name,people in group.items():
 v,n,uv,t=rest(name)
 m=bpy.data.meshes.new(name)
 m.from_pydata(local(v).tolist(),[],t.tolist());m.update()
 layer=m.uv_layers.new()
 vids=np.empty(len(m.loops),'i');m.loops.foreach_get('vertex_index',vids)
 layer.data.foreach_set('uv',uv[vids].ravel())
 m.polygons.foreach_set("use_smooth",np.ones(len(m.polygons),bool))
 obj=bpy.data.objects.new(name,m);scene.collection.objects.link(obj)
 obj.hide_set(name!='Flax');obj.hide_render=name!='Flax'
 obj.shape_key_add(name='Basis')
 if name in ('Dark','Iron','Flax','Russet'):people+=[(f'Reserve{j}','Warrior','-') for j in range(8)]
 initial=margins(v,t)
 with (D/(name+'.faces')).open('wb') as w:
  w.write(struct.pack('<ii',len(v),len(people)))
  for ix,(key,role,coat) in enumerate(people):
   delta=coatcut(name,v,n,key) if name in coats else sculpt(name,role,v,n,key)
   target=v+delta
   block=obj.shape_key_add(name=f'{ix+1:03} {role} • {key.split("/")[0]}',from_mix=False)
   block.data.foreach_set("co",local(target).ravel())
   posed=np.empty_like(v);block.data.foreach_get("co",posed.ravel())
   dv=np.column_stack((posed[:,0],posed[:,2],-posed[:,1]))-v
   dn=margins(v+dv,t)-initial
   dn*=np.minimum(.22/np.maximum(np.linalg.norm(dn,axis=1),1e-7),1)[:,None]
   ids=np.flatnonzero(np.linalg.norm(dv,axis=1)>1e-6)
   assert len(ids)>100 and np.isfinite(dv).all() and np.max(abs(dv))<.025
   data=np.empty((len(ids),7),'<f4')
   data[:,0]=ids.astype('<i4').view('<f4')
   data[:,1:4]=dv[ids];data[:,4:]=dn[ids]
   k=key.encode()
   w.write(struct.pack('<i',len(k)));w.write(k)
   w.write(struct.pack('<i',len(ids)));w.write(data.tobytes())
 print(name,len(people),flush=True)
 if name=='Flax':obj.data.shape_keys.key_blocks[1].value=1
bpy.ops.wm.save_as_mainfile(filepath=str(D.parent.parent/'outputs/Wolf-Background93.blend'),compress=True)


