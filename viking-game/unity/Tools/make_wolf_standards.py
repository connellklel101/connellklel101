"""Blender 5.2 --background --factory-startup --python-exit-code 1 --python make_wolf_standards.py"""
from pathlib import Path
from math import sin,pi
import bpy

out=Path(__file__).resolve().parents[1]/'Assets/_Wolf/Art/Field'
bpy.ops.wm.read_factory_settings(use_empty=True)
colors=['Warp','Ochre','Linen']
materials=[bpy.data.materials.new(name) for name in colors]
# Half of a symmetric woven wolf's head, from ear to muzzle. First column is the centreline.
face=[
'...........O',
'..........OO',
'.........OLO',
'........OLLO',
'.......OL.LO',
'..OOOOOLL.LO',
'.OLLLLLL.LLO',
'OLLLLOLLLLLO',
'LLLLO.LLLLO.',
'LLLO..OLLLO.',
'LLO...OLLLLO',
'LLL.OOLLLLO.',
'LLLOOLLLLO..',
'LLL.LLLOO...',
'LLL.LLO.....',
'OLL.LO......',
'..LLO.......',
'..LO........',
'OOO.........',
'LO..........',
]
def tile(i,j):
    d=min(i,39-i)
    if d==0 or j in (0,60): return 1
    if d==5 or j in (6,54): return 1
    if d<5: return 2 if d==1+abs(j%6-3) else 0
    if j<6 or j>54: return 2 if min(j,60-j)==2+(d%4==1) else 0
    x=19-d
    if 16<=j<36 and x<12: return '.OL'.index(face[j-16][x])
    z=abs(j-44)
    if x+z in (5,9) or (z==0 and x<13): return 1
    if (x==0 and z<5) or x+abs(j-10)==3: return 2
    return 0

for variant in range(3):
    points,faces,uv,slots=[],[],[],[]
    def panel(cols,rows,loc,pattern):
        for side in (-1,1):
            start=len(points)
            for j in range(rows+1):
                for i in range(cols+1):
                    u,v=loc(i,j)
                    a=u-.5
                    b=v+.012*a*v
                    w=variant*1.7+3*b
                    flutter=.038*sin(8*pi*u+w)+.012*sin(16*pi*u-1.6*b)
                    y=.106+.055*b+(.18+.82*b)*flutter+.055*b*sin(6*u+w)+side*.003
                    points.append((a*1.07+.116*b*b*sin(w),y,3.583-b*1.79+.04*b*sin(8*u+w)))
                    uv.append((1.45*u,2.45*(1-v)))
            for j in range(rows):
                for i in range(cols):
                    l=start+j*(cols+1)+i
                    indices=(l,l+1,l+cols+2,l+cols+1)
                    faces.append(indices if side>0 else indices[::-1])
                    slots.append(pattern(i,j))
    panel(40,61,lambda i,j:(i/40,j/61),tile)
    for col in range(11):
        drop=.052+.092*(.5+.5*sin(variant*2+col*1.722))
        panel(3,5,lambda i,j:((col+.5+(i/3-.5)*(.958-.022*j))/11,1+drop*j/5),
              lambda i,j:1 if j==3 else 0)
    mesh=bpy.data.meshes.new('Woven Wolf')
    mesh.from_pydata(points,[],faces)
    assert not mesh.validate() and len(slots)==len(mesh.polygons)
    tex=mesh.uv_layers.new(name='UVMap')
    for mat in materials: mesh.materials.append(mat)
    for p,slot in zip(mesh.polygons,slots):
        p.material_index=slot
        p.use_smooth=True
        for k in p.loop_indices: tex.data[k].uv=uv[mesh.loops[k].vertex_index]
    mesh.update()
    ob=bpy.data.objects.new('WolfStandard'+str(variant),mesh)
    bpy.context.collection.objects.link(ob)
    ob.select_set(True)
    path=out/(ob.name+'.fbx')
    result=bpy.ops.export_scene.fbx(filepath=str(path),use_selection=True,object_types={'MESH'},bake_anim=False,axis_forward='-Z',axis_up='Y',apply_scale_options='FBX_SCALE_UNITS')
    assert 'FINISHED' in result and path.stat().st_size>10000
    print(path,ob.dimensions[:],len(points),len(faces))
    ob.select_set(False)

