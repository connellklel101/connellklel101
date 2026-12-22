import bpy as b,numpy as np
from pathlib import Path
out=Path(__file__).parent
b.ops.wm.read_factory_settings(use_empty=True)
s=b.context.scene;s.render.engine='CYCLES';s.cycles.device='GPU';s.cycles.samples=6
prefs=b.context.preferences.addons['cycles'].preferences
prefs.compute_device_type='OPTIX';prefs.refresh_devices()
for d in prefs.devices:
 d.use=d.type=='OPTIX'
 if d.use:print('GPU',d.name,flush=True)
assert any(d.use for d in prefs.devices)
b.ops.mesh.primitive_plane_add(size=1)
lo=b.context.object;lo.name='Game tile'
mat=b.data.materials.new('Transfer');mat.use_nodes=True;lo.data.materials.append(mat)
node=mat.node_tree.nodes.new('ShaderNodeTexImage');mat.node_tree.nodes.active=node
n=512
b.ops.mesh.primitive_grid_add(x_subdivisions=n+16,y_subdivisions=n+16,size=(n+16)/n)
hi=b.context.object;hi.name='Relief'
b.ops.object.shade_smooth()
v=np.zeros(len(hi.data.vertices)*3,'f');hi.data.vertices.foreach_get('co',v);v=v.reshape(-1,3)
x,y=((v[:,:2].T+.5)%1)*np.pi*2
sin,cos=np.sin,np.cos
rng=np.random.default_rng(908)
def noise(a,c):
 return sum(sin(x*rng.integers(-a,a+1)+y*rng.integers(1,c+1)+rng.uniform(0,6.28)) for i in range(18))/3
r=noise(4,5);fine=noise(133,125);grain=noise(37,40)
u=32*x+.36*noise(7,6);w=32*y+.31*noise(6,8)
warp=sin(u*2)*(.64+.28*cos(u+w))+sin(w*2)*(.64-.28*cos(u+w))
wood=x*45+1.9*noise(7,2)+.4*noise(22,5)
hair=x*77+2*sin(y*2+x*3)+.28*noise(14,3)
fields={
 'Twill':warp*.48+.05*fine+.07*grain+.07*sin(u*4+w*.5),
 'Oak':.33*sin(wood)+.24*noise(86,5)-.50*np.maximum(0,sin(wood*1.7))**8+.06*fine,
 'Iron':.20*noise(20,15)+.09*grain+.035*fine-.24*np.maximum(0,noise(6,43)-1.4),
 'Leather':.21*grain-.31*abs(noise(28,30))+.09*fine+.11*r,
 'Grit':.36*grain+.45*noise(13,17)+.14*fine+.19*abs(noise(62,67)),
 'Strand':.25*sin(hair)+.14*noise(114,6)+.18*sin(.4*hair+.21*sin(y*6))+.04*fine,
 'Reed':.58*noise(37,4)+.16*noise(76,9)+.13*grain,
 'Parchment':.07*fine+.17*grain+.12*noise(80,14),
 'Leaf':.16*sin(32*x+3*sin(4*y))+.11*noise(41,9)+.04*fine,
 'Fleece':.28*grain+.18*noise(16,85)+.08*fine+.22*sin(12*x+3*sin(3*y)+r)}
for name,h in fields.items():
 v[:,2]=h/n;hi.data.vertices.foreach_set('co',v.ravel());hi.data.update()
 lo.select_set(True);hi.select_set(True);b.context.view_layer.objects.active=lo
 for kind in ['NORMAL','AO']:
    img=b.data.images.new(name+kind,n,n,alpha=False,float_buffer=True);img.colorspace_settings.name='Non-Color';node.image=img
    b.ops.object.bake(type=kind,use_selected_to_active=True,cage_extrusion=.018,max_ray_distance=.04,margin=0)
    a=np.empty(n*n*4,'f');img.pixels.foreach_get(a);a=a.reshape(-1,4)
    print(name,kind,a[:,:3].mean(0),a[:,:3].std(0),flush=True)
    if kind=='NORMAL':assert a[:,2].min()>.49 and a[:,0].std()>.006
    else:
        assert a[:,0].mean()>.5
        dark=a[:,0].reshape(n,n)
        dark=sum(np.roll(np.roll(dark,i,0),j,1) for i in [-1,0,1] for j in [-1,0,1])/9
        dark=np.clip(.5+(dark-dark.mean())*.48,.31,.58)
        a[:,:3]=dark.reshape(-1,1);img.pixels.foreach_set(a.ravel())
    img.file_format='PNG';img.filepath_raw=str(out/(name+kind+'.png'));img.save()
    b.data.images.remove(img)
