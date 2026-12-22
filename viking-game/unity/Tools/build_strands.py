"""Run in Blender background mode. Preserve each groom's rest coordinates and atlas."""
from pathlib import Path
from math import pi, sin, cos
from mathutils.bvhtree import BVHTree
from random import Random
import bpy, sys
studio = Path(sys.argv[sys.argv.index("--")+1])
from mathutils import Vector

root = Path(__file__).resolve().parents[1]/"Assets/_Wolf"
out = root/"Resources/Strands"
out.mkdir(exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)

def build(src):
    rng = Random(src.stem)
    u = rng.uniform
    points, tex, strips, patches = [], [], [], []
    end = -1
    for line in src.read_text().splitlines():
        if line.startswith("usemtl Brass"): break
        if line.startswith("v "): points.append(Vector(map(float,line.split()[1:])))
        if line.startswith("vt "): tex.append(tuple(map(float,line.split()[1:3])))
        if not line.startswith("f "): continue
        face = [s.split("/") for s in line.split()[1:]]
        ids = [int(s[0])-1 for s in face]
        uv = tex[int(face[0][1])-1]
        if len(ids)==4 and min(ids)>end:
            strips.append((min(ids),max(ids)-min(ids)-1,uv[0]))
        end=max(end,max(ids))
        if uv[0]<.87: patches.append((ids,uv))
    verts, faces, colors = [], [], []
    def strand(path, normals, width, lift, shade, drift):
        phase=u(0,2*pi)
        for j,p in enumerate(path):
            t=j/(len(path)-1)
            tangent=path[min(j+1,len(path)-1)]-path[max(0,j-1)]
            normal=normals[j]
            side=tangent.cross(normal).normalized()
            arc=sin(pi*t)
            p=p+normal*(lift*(.82*arc+.5*t)-.00032)+side*drift*(t*t+.28*arc*sin(phase+t*7))
            half=side*(width*(.41+.12*arc-.395*t**4-.33*(1-t)**7))
            q=len(verts)
            verts.extend((p-half,p+half))
            colors.extend([(shade,.06+.89*t)]*2)
            if j: faces.append((q-2,q-1,q+1,q))
    scalp = src.stem.startswith("hair") or src.stem in ("Groom","EydisHair")
    if src.stem=="Groom":
        # Ulfr's original short strips only cover the crown. Project his swept hair
        # onto the actual head, from the temples across the sides to the nape.
        with bpy.data.libraries.load(str(studio)) as (_, loaded):
            loaded.objects=["Ulfr"]
        body=loaded.objects[0]
        head=BVHTree.FromPolygons([(x,z,-y) for x,y,z in
            (body.matrix_world@v.co for v in body.data.vertices)],
            [f.vertices[:] for f in body.data.polygons])
        bpy.ops.object.select_all(action="DESELECT")
        center=Vector((0,1.708,.018))
        for i in range(2150):
            lat=u(-1.38,1.38)
            edge=abs(lat)/1.38
            front=1.005-.52*edge**2+.048*cos(7*lat)+u(-.024,.024)
            start=front if i%4==0 else u(-1.38,front)
            run=min(start+1.86,u(.49,1.21))
            phase=u(0,6.28)
            end=lat*u(.7,.94)
            path,normals=[],[]
            for j in range(12):
                t=j/11
                a=start-run*t
                b=lat+(end-lat)*t+.022*sin(5*t+phase)+.12*sin(pi*t)
                normal=Vector((sin(b),cos(b)*cos(a),cos(b)*sin(a)))
                p=head.ray_cast(center,normal,.18)[0]
                if p is None or p.y<1.659: break
                normals.append(normal)
                path.append(p)
            if len(path)<5: continue
            strand(path,normals,u(.0004,.00083),u(.0015,.0048)*(1-.39*edge),u(.43,.91),u(-.004,.004))
    elif scalp:
        # Blender exports each lock as consecutive rows of a strip or a tube.
        center=Vector((0,1.707,.018))
        guides=[]
        for i,(start,k,tone) in enumerate(strips):
            stop=strips[i+1][0] if i+1<len(strips) else end+1
            n=(stop-start)//k
            if n<7 or tone>.87 or k>10 or (stop-start)%k: continue
            guides.append((start,k,n))
        assert guides,src
        for i in range(1250):
            start,k,n=rng.choice(guides)
            col=rng.randrange(k-1)
            a=u(.02,.98)
            length=min(n-1,rng.randint(6,12))
            first=rng.randrange(n-length)
            path=[points[b].lerp(points[b+1],a) for b in
                  (start+col+j*k for j in range(first,first+length+1))]
            if any((b-a).length>.046 for a,b in zip(path,path[1:])): continue
            loose=rng.random()<.14
            strand(path,[(p-center).normalized() for p in path],u(.00038,.00094),
                   u(.004,.009) if loose else u(.0009,.0038),u(.08,.85),u(-.005,.005))
        # Follow short sections of the outer silhouette, crossing lock boundaries.
        tree=BVHTree.FromPolygons(points,[face for face,uv in patches])
        for i in range(750):
            azimuth=u(-pi,pi)
            start=u(.29,1.44) if i%3 else u(.67,1.18)
            angle=u(.14,.43)
            bend=u(-.23,.23)
            path,normals=[],[]
            for j in range(7):
                s=j/6
                a=azimuth+bend*s+.05*sin(pi*s)
                d=start+angle*s
                normal=Vector((sin(a)*sin(d),cos(d),cos(a)*sin(d)))
                p=tree.ray_cast(center+normal*.235,-normal,.158)[0]
                if p is None or (path and (p-path[-1]).length>.022):break
                path.append(p)
                normals.append(normal)
            if len(path)<4:continue
            t=(path[-1]-path[-2]).normalized()
            path.append(path[-1]+t*u(.001,.005))
            normals.append(normals[-1])
            strand(path,normals,u(.00031,.00074),u(.0012,.0046),u(.09,.83),u(-.004,.004))
    if not scalp or src.stem=="Groom":
        for _ in range(1050):
            ids,uv=rng.choice(patches)
            a,b,c=[points[i] for i in ids[:3]]
            p=a.lerp(b,u(.05,.95)).lerp(c,u(.02,.69))
            if p.y>1.66: continue
            normal=Vector((p.x*1.35,-.32*max(0,1.61-p.y),max(.025,p.z))).normalized()
            length=u(.002,.006) if src.stem in ("beardsStubble","Groom") else u(.004,.013)
            delta=Vector((u(-.22,.22)-p.x*2,-1,u(-.14,.12)))*length
            strand([p+delta*(j/3) for j in range(4)],[normal]*4,u(.00038,.00083),
                   u(.0006,.0026),uv[0],u(-.0015,.0015))
    # Keep editable Hair Curves alongside the narrow strips used by the player.
    lengths=[]
    for a,b,c,d in faces:
        if a==0 or a!=prev: lengths.append(1)
        lengths[-1]+=1
        prev=d
    assert sum(lengths)*2==len(verts)
    hair=bpy.data.hair_curves.new(src.stem+" guides")
    hair.add_curves(lengths)
    radius=hair.attributes.new("radius","FLOAT","POINT")
    for i,p in enumerate(hair.position_data):
        left,right=verts[2*i:2*i+2]
        p.vector=(left+right)*.5
        radius.data[i].value=(left-right).length*.5
    guides=bpy.data.objects.new(src.stem+" guides",hair)
    bpy.context.scene.collection.objects.link(guides)
    guides.hide_set(True)
    guides.hide_render=True
    for curve in hair.curves:
        pts=curve.points
        for j in range(1,len(pts)-1):
            p=pts[j]
            shift=(pts[j-1].position+pts[j+1].position-2*p.position)*.09
            p.position+=shift
            i=curve.first_point_index+j
            verts[2*i]+=shift
            verts[2*i+1]+=shift
    mesh=bpy.data.meshes.new(src.stem)
    mesh.from_pydata(verts,[],faces)
    mesh.update()
    assert not mesh.validate() and 0<len(verts)<60000,src
    layer=mesh.uv_layers.new()
    for loop in mesh.loops: layer.data[loop.index].uv=colors[loop.vertex_index]
    for f in mesh.polygons: f.use_smooth=True
    obj=bpy.data.objects.new(src.stem,mesh)
    bpy.context.scene.collection.objects.link(obj)
    obj.select_set(True)
    bpy.context.view_layer.objects.active=obj
    bpy.ops.wm.obj_export(filepath=str(out/(src.stem+".obj")),export_selected_objects=True,
                          forward_axis='Y',up_axis='Z',export_materials=False)
    print(src.stem,len(faces)*2,"triangles")
    obj.select_set(False)
    obj.hide_render=True
    obj.hide_set(True)

for folder in ("Ulfr","Cast","Folk","Ranks"):
    for src in sorted((root/"Art"/folder).glob("*.obj")):
        if any(x in src.stem.lower() for x in ("hair","beard","groom","fork")): build(src)

for obj in bpy.context.scene.objects:
    # OBJ rest space is Y-up. Present the editable collection upright in Blender.
    obj.rotation_euler.x=pi/2
    if obj.name=="Groom":
        obj.hide_set(False)
        obj.hide_render=False
bpy.data.orphans_purge(do_recursive=True)
bpy.ops.wm.save_as_mainfile(filepath=str(studio.with_name("Wolf-Grooms92.blend")),compress=True)

