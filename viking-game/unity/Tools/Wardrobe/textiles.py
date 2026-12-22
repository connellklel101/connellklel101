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

from numpy import sin,cos,pi,exp,abs,clip
bpy.ops.wm.read_factory_settings(use_empty=True)
rng=np.random.default_rng(932)
N=1536
y,x=np.mgrid[:N,:N].astype('f')
u=x/N;v=y/N
def write(name,p):
 a=np.ones((N,N,4),'f')
 a[:,:,:3]=clip(p,0,1)
 im=bpy.data.images.new(name,N,N,alpha=False)
 im.colorspace_settings.name="Non-Color"
 im.pixels.foreach_set(a.ravel());im.file_format='PNG'
 im.filepath_raw=str(art/'Folk'/(name+'.png'))
 im.save()
 bpy.data.images.remove(im)
def band(z,w):return exp(-(z/w)**2)
def normal(h):
 gy,gx=np.gradient(h)
 return (unit(np.stack((-gx,-gy,np.ones_like(h)),axis=-1).reshape(-1,3)).reshape(N,N,3)+1)*.5
# Preserve each dye's two islands, the belt, fittings and woven tablet border.
for role,period,depth,trim in [('Tunic',15,.72,[.76,.58,.32]),('Noble',12,.86,[.94,.74,.39]),('Dress',18,.66,[.84,.65,.46]),('Habit',20,.51,[.58,.45,.29]),('Cloak',10,.92,[.88,.63,.29])]:
 src=bpy.data.images.load(str(art/'Folk'/(role+'.png')))
 src.colorspace_settings.name="Non-Color"
 buf=np.empty(N*N*4,'f');src.pixels.foreach_get(buf)
 tex=buf.reshape(N,N,4)[:,:,:3].copy()
 grain=rng.normal(size=x.shape).astype('f')
 warp=sin((x+1.4*sin(.012*y)+.75*cos(.025*x))*1.54)
 weft=sin(y*1.38+.58*sin(.011*x))
 twill=cos((x+.82*abs(y%43-21.5))*.98+.38*cos(y*.17))
 nap=.046*grain+.065*warp+.048*weft+.077*twill
 seam=band(abs(u-.5)-.009,.0012)+band(u-.014,.0013)+band(u-.986,.0013)
 thread=seam*clip(2.8*sin(y*.53),0,1)
 crease=cos(u*69+2*sin(v*14))+.6*sin(u*34+v*3)+.42*sin(84*v+sin(u*42))
 soil=(1-clip((v-.009)/.108,0,1))**2*clip(.67+.18*crease+.15*grain,0,1)
 cloth=v<.59
 tex[cloth]*=(.98+nap+.046*crease-.21*seam-.29*soil)[cloth,None]
 tex[cloth]+=((.16*thread+.015*grain)[cloth,None]*np.array(trim))
 tex[cloth]+=soil[cloth,None]*np.array([.084,.051,.026])
 h=depth*(nap+.46*thread-.32*seam+.09*crease)
 leather=(v>.59)&(v<.79)
 cords=band(abs(v-.689)-.066,.0016)
 holes=cords*clip(2*cos(x*.39),0,1)
 tex[leather]*=(.93+.065*grain+.05*sin(x*.045+sin(y*.05))-.24*cords)[leather,None]
 tex[leather]+=holes[leather,None]*np.array([.42,.33,.22])
 h[leather]=(.095*grain+.9*holes-.49*cords+.12*cos(y*.19))[leather]
 h[(v>.79)&(v<.88)]=(.022*grain+.11*sin(y*.28))[(v>.79)&(v<.88)]
 q=(v-.888)/.104
 theta=2*pi*period*u
 wave=.276*sin(theta)
 if role=='Tunic':wave=.27*(2*abs((theta/pi)%2-1)-1)
 if role=='Habit':wave*=.57
 if role=='Cloak':wave+=.042*sin(3*theta)
 ribbon=band(abs(q-.5-wave),.034)+band(q-.5+wave,.034)
 rim=band(abs(q-.5)-.439,.019)+.45*band(abs(q-.5)-.39,.012)
 knot=band((q-.5)*1.6,.075)*band(cos(theta),.23)
 stitch=clip(rim+ribbon+.93*knot,0,1)
 if role=='Dress':stitch=clip(stitch+.64*band(abs(q-.5)-.22,.02),0,1)
 border=v>.88
 ground=np.percentile(tex[border],31,axis=0)
 woven=ground*(1-stitch[:,:,None])+np.array(trim)*stitch[:,:,None]
 tex[border]=(woven*(.99+.085*grain+.12*cos(x*1.65+y*.36)+.045*sin(2*y))[:,:,None])[border]
 h[border]=(1.6*stitch+.15*grain+.23*cos(x*1.65+y*.36))[border]
 write(role+'Sewn',tex)
 write(role+'Relief',normal(h))
 print(role,flush=True)


