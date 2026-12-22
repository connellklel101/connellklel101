"""Run in Blender background mode. WOLF_HARVEST points at the Unity import staging folder."""
from pathlib import Path
from math import sin,cos,tau
import random,os,bpy,numpy as np
from mathutils import Vector as V
out=Path(os.environ['WOLF_HARVEST'])
rng=random.Random(875)
rand=rng.uniform
verts=[];uv=[];faces=[]
def pt(v,u,t):
 verts.append(tuple(v));uv.append((u,t))
def strip(rows,us=(.01,.99)):
 for j,(mid,side,t) in enumerate(rows):
  i=len(verts);pt(mid-side,us[0],t);pt(mid+side,us[1],t)
  if j:faces.extend([(i-2,i,i-1),(i-1,i,i+1)])
def save(name):
 m=bpy.data.meshes.new(name)
 m.from_pydata(verts,[],faces);m.update()
 assert not m.validate() and len(uv)==len(m.vertices)
 tex=m.uv_layers.new()
 corners=np.empty(len(m.loops),'i');m.loops.foreach_get('vertex_index',corners)
 tex.data.foreach_set('uv',np.asarray(uv,'f')[corners].ravel())
 m.calc_loop_triangles()
 tri=np.empty(len(m.loop_triangles)*3,'i');m.loop_triangles.foreach_get('vertices',tri)
 points=np.column_stack((verts,uv)).astype('<f4')
 assert np.isfinite(points).all() and tri.max()<len(verts)
 with (out/(name+'.mesh')).open('wb') as f:
  np.array([len(verts),len(tri)],'<i4').tofile(f);points.tofile(f);tri.astype('<i4').tofile(f)
 print(name,len(verts),len(tri)//3,flush=True)
 verts.clear();uv.clear();faces.clear()
up=V((0,1,0))
def radial(a):return V((cos(a),0,sin(a)))
# Drooping, staggered rows of alternating, slightly flattened riveted links.
for row in range(10):
 for col in range(16):
  x=(col-7.5)*.028+(row%2)*.014;z=(row-4.5)*.019
  p=V((x,.032*cos(x*24)-z*z*6,z))

  X=V((1,-.48*sin(24*x),0)).normalized()
  Y=V((0,(-1)**row*.62-7*z,1)).normalized()
  N=Y.cross(X).normalized()
  join=rand(0,tau)
  for i in range(21):
   a=i*tau/20+join;D=X*cos(a)+Y*sin(a)
   thick=.00305*(1+.3*max(0,cos(a-join))**32)
   for j in range(8):
    b=j*tau/7;k=len(verts)
    pt(p+D*(.016+thick*cos(b))+N*(thick*.84*sin(b)),i/20,j/7)
    if i and j:faces.extend([(k-9,k-8,k-1),(k-1,k-8,k)])
  q=p+X*.016*cos(join)+Y*.016*sin(join)+N*.003
  off=len(verts)
  for i in range(3):
   for j in range(8):
    t=j*tau/8
    pt(q+(X*cos(t)+Y*sin(t))*(.0023,.0021,.00075)[i]+N*.0007*i,j/8,i*.5)
    a=off+i*8+j;b=off+i*8+(j+1)%8
    if i:faces.extend([(a-8,a,b),(a-8,b,b-8)])
  faces.append(tuple(range(off+23,off+15,-1)))
save('ShipMail')
# Layered sprays around a tapering crown, with a separate central leader.
for tier in range(13):
 for b in range(9):
  a=b*tau/9+tier*2.4+rand(-.1,.1);axis=radial(a);side=radial(a+tau/4)
  p=up*(.15+tier*.064);length=(1-tier/13)*rand(.82,1)
  def stem(t):return p+axis*length*t+up*(length*(-.42*t+.29*t**3))
  strip([(stem(t),side*.014*(1.1-t),t) for t in (0,.33,.65,1)])
  for j in range(12):
   t=.06+.073*j
   for sign in [-1,1]:
    start=stem(t)
    end=start+length*(side*(sign*(1-t)*.22)+axis*.14+up*rand(-.02,.065))
    strip([(start,axis*.042,0),((start+end)*.5,axis*.037,.5),(end,axis*.002,1)])
for i in range(5):strip([(up*.03,radial(i*1.257)*.038,0),(up,radial(i*1.257)*.001,1)])
save('FirCrown')
# The lane stays open. Heads and awns use the right half of the barley atlas.
for i in range(5600):
 p=V(((-1 if i%2 else 1)*rand(3.05,12.96),0,rand(-24,-3)))
 a=rand(0,tau);d=radial(a);s=radial(a+tau/4)
 h=rand(.47,.78)+.065*sin(1.5*p.x+p.z)
 lean=V((.075,0,.045))+d*rand(.02,.135)
 def at(t):return p+up*h*t+lean*t*t
 u=rand(.03,.39)
 for r in [d,s]:
  strip([(at(0),r*.011,.01),(at(.56),r*.008,.48),(at(1),r*.006,.96)],(u,u+.08))
 for j in range(2):
  t=rand(.2,.42)+.2*j
  start=at(t);r=d*(1 if j else -1)
  strip([(start,s*.007,.13),(start+up*.142+r*.073,s*.023,.44),(start+up*.18+r*.165,s*.014,.73),(start+up*.11+r*.25,s*.001,.98)],(.01,.48))
 ear=up*rand(.135,.20)+lean*.46
 for r in [d,s]:
  strip([(at(1)+ear*t,r*w,t*.98+.01) for t,w in [(0,.012),(.19,.022),(.72,.019),(1,.003)]],(.505,.995))
 for j in (-1,0,1):
  start=at(1)+ear*(.67+.08*abs(j))+s*.013*j
  strip([(start,d*.003,.64),(start+ear*.58+s*.027*j,d*.00035,1)],(u,u+.06))
save('Barley')
# The blade midrib, green base, overlapping grains and shadows between kernels.
y,x=np.mgrid[0:1024,0:512]/np.array([1023,511])[:,None,None]
rng2=np.random.default_rng(875);n=rng2.normal(0,.024,x.shape)
f=.66+.31*y+.08*np.sin(129*x+.9*np.sin(y*10))+.12*np.exp(-((x-.24)/.02)**2)+n
rgb=np.stack((f*(.52+.46*y),f*(.62+.19*y),f*(.18+.22*y)),2)
u=(x-.75)*4
k=y*11+abs(u)*.55+(u>0)*.5
kern=.65+.27*np.sin(np.pi*(k%1))+.09*np.cos(10*u)+n
rgb[x>.5]=(kern[:,:,None]*np.array([1,.806,.408]))[x>.5]
im=bpy.data.images.new('Harvest',width=512,height=1024,alpha=False)
im.colorspace_settings.name='Non-Color'
im.pixels.foreach_set(np.dstack((np.clip(rgb,0,1),np.ones(x.shape))).astype('f').ravel())
im.filepath_raw=str(out/'Harvest.png');im.file_format='PNG';im.save()


# Turned cleaning rod, water-worn sling stones and cinched linen sacks.
def turned(rows,mid,scale,segments,shape):
 off=len(verts)
 for i,(h,r) in enumerate(rows):
  for j in range(segments+1):
   a=tau*j/segments
   dx,dz,f=shape(a,h)
   pt(mid+V((scale.x*(dx+cos(a)*r*f),scale.y*h,scale.z*(dz+sin(a)*r*f))),j/segments,i/(len(rows)-1))
   if i and j:
    k=len(verts)-1
    faces.extend([(k-segments-2,k-1,k),(k-segments-2,k,k-segments-1)])
 faces.append(tuple(range(off,off+segments)))
 faces.append(tuple(range(len(verts)-2,len(verts)-2-segments,-1)))
rows=[(-1,.08),(-.988,.17),(-.84,.31),(-.78,.35),(-.76,.31),(-.75,.36),(-.37,.43)]
for j in range(16):rows.extend([(-.345+j*.043,.445),(-.329+j*.043,.504),(-.313+j*.043,.498)])
rows.extend([(.36,.44),(.68,.43),(.78,.49),(.795,.36),(.81,.47),(.827,.41),(.845,.48),(.93,.5),(.975,.42),(.998,.21)])
turned(rows,V((0,0,0)),V((1,1,1)),28,lambda a,h:(.019*h*h,0,1+.024*cos(8*a)+.012*sin(3*a+.5*h)))
save('CleaningRod')
rows=[(-.49,.108),(-.42,.26),(-.34,.37),(-.19,.461),(-.053,.488),(.082,.466),(.235,.429),(.35,.331),(.41,.26),(.468,.16)]
turned(rows,V((0,0,0)),V((1,.83,.95)),24,lambda a,h:(h*.13,h*h*.1,1+.059*cos(5*a+3*h)+.021*sin(7*a+h)+.064*sin(2*a-2*h)))
save('RiverPebble')
rows=[(0,.65),(.033,.83),(.088,.92),(.19,.97),(.27,.93),(.32,.995),(.36,.96),(.56,.9),(.67,.78),(.75,.57),(.812,.26),(.822,.31),(.847,.316),(.86,.26),(.895,.38),(.997,.51),(.998,.39),(.93,.21)]
for col in range(2):
 for row in range(2):
  phase=rand(0,tau)
  def sack(a,h):
   return (.14*h*sin(phase),-.18*h*cos(phase),1+(.03+.16*h**5)*cos(9*a+phase+h*3)+.048*sin(4*a+h*6)+.027*sin(15*a-.6*h))
  turned(rows,V((col*.47-.235,-.50,row*.47-.235)),V((.237,rand(.73,1.005),.24)),44,sack)
save('FlourBundles')
