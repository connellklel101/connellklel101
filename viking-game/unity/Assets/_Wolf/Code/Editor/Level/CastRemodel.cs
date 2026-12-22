using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Wolf.EditorTools
{
    // Round-trip through Blender without changing the scene references or the skeleton.
    public static class CastRemodel
    {
        static readonly string[] Clothes = { "Tunic", "Noble", "Habit", "Cloak", "Dress" };

        public static void Run()
        {
            string folder = Environment.GetEnvironmentVariable("WOLF_CAST");
            bool apply = Environment.GetEnvironmentVariable("WOLF_FIT") == "1";
            var root = new GameObject("Rest pose");
            SandboxKit.AddUlfr(root.transform);
            var body = root.GetComponentInChildren<SkinnedMeshRenderer>();
            var space = body.transform;
            var paths = Directory.GetFiles("Assets/_Wolf/Resources/HandBodies","*.asset")
                .Concat(Clothes.Select(name=>"Assets/_Wolf/Art/Folk/"+name+".asset")).ToArray();
            if (!apply)
            {
                using var rig = new BinaryWriter(File.Create(Path.Combine(folder,"skeleton.bin")));
                rig.Write(body.bones.Length);
                foreach(var bone in body.bones)
                {
                    rig.Write(bone.name);
                    rig.Write(Array.IndexOf(body.bones,bone.parent));
                    Put(rig,bone.position);
                }
            }
            foreach(string path in paths)
            {
                var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
                var file=Path.Combine(folder,mesh.name);
                var v=mesh.vertices;
                if(mesh.subMeshCount!=1 || v.Length!=mesh.uv.Length || mesh.boneWeights.Length!=v.Length)
                    throw new InvalidDataException(path+" submeshes "+mesh.subMeshCount);
                if(!apply)
                {
                    using var w=new BinaryWriter(File.Create(file+".source"));
                    w.Write(v.Length);
                    foreach(var p in v) Put(w,space.TransformPoint(p));
                    foreach(var n in mesh.normals) Put(w,space.TransformDirection(n));
                    foreach(var tex in mesh.uv){w.Write(tex.x);w.Write(tex.y);}
                    foreach(var weight in mesh.boneWeights)
                    {
                        w.Write(weight.boneIndex0);w.Write(weight.boneIndex1);w.Write(weight.boneIndex2);w.Write(weight.boneIndex3);
                        w.Write(weight.weight0);w.Write(weight.weight1);w.Write(weight.weight2);w.Write(weight.weight3);
                    }
                    foreach(int t in mesh.triangles) w.Write(t);
                    Debug.Log($"[Cast] {mesh.name} {v.Length} vertices, {mesh.blendShapeCount} shapes");
                    continue;
                }
                using var r = new BinaryReader(File.OpenRead(file+".remodel"));
                if (r.ReadInt32()!=v.Length) throw new InvalidDataException(path+" source changed");
                int count=r.ReadInt32();
                if(count<=v.Length || count>100000) throw new InvalidDataException(path+" vertex count");
                Vector3 Read()=>new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
                var points=new Vector3[count];
                for(int i=0;i<count;i++) points[i]=space.InverseTransformPoint(Read());
                var normals=new Vector3[count];
                for(int i=0;i<count;i++) normals[i]=space.InverseTransformDirection(Read()).normalized;
                var uv0=mesh.uv;var uv=new Vector2[count];
                var skin=mesh.boneWeights;var weights=new BoneWeight[count];
                var keys=new Vector3[mesh.blendShapeCount][];
                var names=new string[keys.Length];
                for(int k=0;k<keys.Length;k++)
                {
                    names[k]=mesh.GetBlendShapeName(k);
                    var deltas=new Vector3[v.Length];
                    mesh.GetBlendShapeFrameVertices(k,0,deltas,null,null);
                    Array.Resize(ref deltas,count);
                    keys[k]=deltas;
                }
                for(int i=0;i<count;i++)
                {
                    int a=r.ReadInt32(),b=r.ReadInt32();
                    uv[i]=(uv0[a]+uv0[b])*.5f;
                    weights[i]=a==b ? skin[a] : Blend(skin[a],skin[b]);
                    if(a!=b) foreach(var key in keys)key[i]=(key[a]+key[b])*.5f;
                }
                var faces=new int[r.ReadInt32()];
                for(int i=0;i<faces.Length;i++)faces[i]=r.ReadInt32();
                if(r.BaseStream.Position!=r.BaseStream.Length || faces.Any(x=>x<0||x>=count))throw new InvalidDataException(path);
                var bind=mesh.bindposes;
                mesh.ClearBlendShapes();
                mesh.Clear(false);
                if(count>65535)mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
                mesh.vertices=points;
                mesh.normals=normals;
                mesh.uv=uv;
                mesh.triangles=faces;
                mesh.bindposes=bind;
                mesh.boneWeights=weights;
                mesh.RecalculateTangents();
                mesh.RecalculateBounds();
                for(int k=0;k<keys.Length;k++)mesh.AddBlendShapeFrame(names[k],100,keys[k],null,null);
                EditorUtility.SetDirty(mesh);
                Debug.Log($"[Cast] {mesh.name} {v.Length} to {count}, {keys.Length} shapes");
            }
            UnityEngine.Object.DestroyImmediate(root);
            AssetDatabase.SaveAssets();
            Debug.Log("[Cast] Complete "+paths.Length);
        }
        static void Put(BinaryWriter w,Vector3 p){w.Write(p.x);w.Write(p.y);w.Write(p.z);}
        static BoneWeight Blend(BoneWeight a,BoneWeight b)
        {
            var weights=new float[64];
            void Add(BoneWeight w)
            {
                weights[w.boneIndex0]+=w.weight0; weights[w.boneIndex1]+=w.weight1;
                weights[w.boneIndex2]+=w.weight2; weights[w.boneIndex3]+=w.weight3;
            }
            Add(a);Add(b);
            int Next(out float value)
            {
                int best=0;
                for(int i=1;i<weights.Length;i++) if(weights[i]>weights[best])best=i;
                value=weights[best];weights[best]=0;
                return best;
            }
            int i0=Next(out float w0),i1=Next(out float w1),i2=Next(out float w2),i3=Next(out float w3);
            float total=w0+w1+w2+w3;
            return new BoneWeight{boneIndex0=i0,boneIndex1=i1,boneIndex2=i2,boneIndex3=i3,
                weight0=w0/total,weight1=w1/total,weight2=w2/total,weight3=w3/total};
        }
    }
}
