using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

namespace Wolf.EditorTools
{
    // Decorative geometry only. A mesh per cluster with one submesh per finish, no extra physics.
    internal sealed class Carving
    {
        readonly List<V> points=new();
        readonly List<Vector2> uv=new();
        readonly Dictionary<Material,List<int>> faces=new();

        void Face(Material mat,V a,V b,V c,V? d=null)
        {
            if(!faces.TryGetValue(mat,out var tri)) faces.Add(mat,tri=new List<int>());
            int first=points.Count;
            points.Add(a); points.Add(b); points.Add(c);
            float w=(b-a).magnitude,h=((d??c)-a).magnitude;
            uv.Add(Vector2.zero); uv.Add(new Vector2(w,0)); uv.Add(new Vector2(w,h));
            tri.Add(first); tri.Add(first+1); tri.Add(first+2);
            if(!d.HasValue) return;
            points.Add(d.Value);
            uv.Add(new Vector2(0,h));
            tri.Add(first); tri.Add(first+2); tri.Add(first+3);
        }

        public void Patch(Material m,V a,V b,V c,V? d=null)
        {
            int first=points.Count;
            Face(m,a,b,c,d);
            for(int i=first;i<points.Count;i++) uv[i]=new Vector2(points[i].x,points[i].z)*.512f;
        }

        public void Box(Material m,V p,V size,Quaternion q)
        {
            V a=q*V.right*size.x*.5f,b=q*V.up*size.y*.5f,c=q*V.forward*size.z*.5f;
            Face(m,p-a-b+c,p+a-b+c,p+a+b+c,p-a+b+c);
            Face(m,p+a-b-c,p-a-b-c,p-a+b-c,p+a+b-c);
            Face(m,p+a-b+c,p+a-b-c,p+a+b-c,p+a+b+c);
            Face(m,p-a-b-c,p-a-b+c,p-a+b+c,p-a+b-c);
            Face(m,p-a+b+c,p+a+b+c,p+a+b-c,p-a+b-c);
            Face(m,p-a-b-c,p+a-b-c,p+a-b+c,p-a-b+c);
        }

        public void Box(Material m,V p,float x,float y,float z) => Box(m,p,new V(x,y,z),Quaternion.identity);
        public void Beam(Material m,V a,V b,float w,float h=0)
        {
            V axis=b-a;
            if(axis.sqrMagnitude<.000001f) return;
            Box(m,(a+b)*.5f,new V(w,h==0?w:h,axis.magnitude),
                Quaternion.LookRotation(axis,Abs(axis.normalized.y)>.999f ? V.forward:V.up));
        }

        public void Tube(Material m,V a,V b,float low,float high,int sides=9,float depth=1)
        {
            var rot=Quaternion.FromToRotation(V.up,b-a);
            V Rim(int i)
            {
                float t=i*2*PI/sides;
                return rot*new V(Cos(t),0,Sin(t)*depth);
            }
            V u=Rim(0);
            for(int i=1;i<=sides;i++)
            {
                V v=Rim(i);
                if(high>0)
                {
                    Face(m,a+low*u,b+high*u,b+high*v,a+low*v);
                    Face(m,b,b+high*v,b+high*u);
                }
                else Face(m,a+low*u,b,a+low*v);
                Face(m,a,a+low*u,a+low*v);
                u=v;
            }
        }

        // Shared vertices keep the shading continuous across the rings of a curved surface.
        public void Surface(Material m,int slices,int rows,System.Func<float,float,V> point)
        {
            if(!faces.TryGetValue(m,out var tri)) faces.Add(m,tri=new List<int>());
            int start=points.Count;
            for(int j=0;j<=rows;j++)
                for(int i=0;i<slices;i++)
                {
                    float t=(float)j/rows;
                    var v=point(2*PI*i/slices,t);
                    points.Add(v);
                    uv.Add(new Vector2(v.x+v.z*.24f,v.y));
                    if(j==0) continue;
                    int a=start+(j-1)*slices+i,b=start+(j-1)*slices+(i+1)%slices;
                    tri.Add(a);tri.Add(a+slices);tri.Add(b+slices);
                    tri.Add(a);tri.Add(b+slices);tri.Add(b);
                }
        }

        /// <summary>A laid rope from a to b, sagging by `sag` in the middle; the texture's three strands wind once round it.</summary>
        public void Rope(Material m,V a,V b,float r,float sag,int steps=10)
        {
            if(!faces.TryGetValue(m,out var tri)) faces.Add(m,tri=new List<int>());
            const int sides=8;
            var turn=Quaternion.LookRotation(b-a,Abs((b-a).normalized.y)>.999f?V.forward:V.up);
            int start=points.Count;
            float tile=(b-a).magnitude/(r*7.5f);
            for(int j=0;j<=steps;j++)
                for(int i=0;i<=sides;i++)
                {
                    float t=(float)j/steps,q=i*2*PI/sides;
                    points.Add(V.Lerp(a,b,t)+V.down*sag*4*t*(1-t)+turn*new V(Cos(q)*r,Sin(q)*r,0));
                    uv.Add(new Vector2(t*tile,(float)i/sides));
                    if(j==0 || i==sides) continue;
                    int k=start+(j-1)*(sides+1)+i,n=k+sides+1;
                    tri.Add(k);tri.Add(k+1);tri.Add(n+1);
                    tri.Add(k);tri.Add(n+1);tri.Add(n);
                }
        }

        public void Oval(Material m,V p,float x,float y,float z,int slices=12)
        {
            Surface(m,slices,slices/2,(a,t)=>{
                float r=Sin(t*PI);
                return p+new V(x*Cos(a)*r,-y*Cos(t*PI),z*Sin(a)*r);
            });
        }

        public void GrassFan(Material m,V p,V width,V rise)
        {
            int start=points.Count;
            Face(m,p-width,p+width,p+width+rise,p-width+rise);
            uv[start+1]=Vector2.right;
            uv[start+2]=Vector2.one;
            uv[start+3]=Vector2.up;
        }

        public void Tuft(Material m,V p,float h,float r,float theta)
        {
            V side=new V(r*Cos(theta),0,r*Sin(theta));
            V tip=p+new V(-.31f*h*Sin(theta),h,.31f*h*Cos(theta));
            Face(m,p-side,p+side,tip);
            Face(m,p+side,p-side,tip);
        }

        public Mesh Save(string name,Transform parent=null)
        {
            SandboxBuilder.EnsureFolder(Surfaces.Dir);
            string path=Surfaces.Dir+"/"+name+".asset";
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(mesh==null)
            {
                mesh=new Mesh {name=name};
                AssetDatabase.CreateAsset(mesh,path);
            }
            mesh.Clear();
            mesh.indexFormat=points.Count>65535 ? UnityEngine.Rendering.IndexFormat.UInt32:UnityEngine.Rendering.IndexFormat.UInt16;
            mesh.SetVertices(points);
            mesh.SetUVs(0,uv);
            mesh.subMeshCount=faces.Count;
            var mats=new List<Material>();
            foreach(var pair in faces)
            {
                mesh.SetTriangles(pair.Value,mats.Count);
                mats.Add(pair.Key.name switch
                {
                    "M_Wood"=>FieldArt.Surface("medieval_wood",new Color(.78f,.68f,.54f),.29f),
                    "M_ShieldSeam"=>FieldArt.Surface("knotted_pine_bark",new Color(.47f,.38f,.31f),.25f),
                    "M_Shale" or "M_Granite"=>FieldArt.Surface("mossy_rock",new Color(.73f,.74f,.77f),.31f),
                    "M_ShieldRed" or "M_HaldwickBlue"=>FieldArt.Surface("poly_wool_herringbone",pair.Key.GetColor("_BaseColor"),.21f),
                    _=>pair.Key
                });
            }
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            EditorUtility.SetDirty(mesh);
            var root=SandboxKit.Group(name,parent).gameObject;
            root.AddComponent<MeshFilter>().sharedMesh=mesh;
            root.AddComponent<MeshRenderer>().sharedMaterials=mats.ToArray();
            return mesh;
        }
    }
}
