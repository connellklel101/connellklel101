using UnityEngine;
using UnityEditor;
using System.IO;

namespace Wolf.EditorTools
{
    public static class PortraitBake
    {
        const string Folder = "Assets/_Wolf/Resources/HandBodies/";
        public static void Run()
        {
            string dir = System.Environment.GetEnvironmentVariable("WOLF_PORTRAITS");
            bool apply = System.Environment.GetEnvironmentVariable("WOLF_FIT")=="1";
            var root = new GameObject("Rest pose");
            SandboxKit.AddUlfr(root.transform);
            var space = root.GetComponentInChildren<SkinnedMeshRenderer>().transform;
            foreach (string path in Directory.GetFiles(Folder,"*.asset"))
            {
                var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
                string file = Path.Combine(dir,mesh.name);
                var v = mesh.vertices;
                if (!apply)
                {
                    using var w = new BinaryWriter(File.Create(file+".rest"));
                    w.Write(v.Length);
                    foreach (var vertex in v)
                    {
                        var p = space.TransformPoint(vertex);
                        w.Write(p.x); w.Write(p.y); w.Write(p.z);
                    }
                    foreach (var uv in mesh.uv) { w.Write(uv.x); w.Write(uv.y); }
                    foreach (int index in mesh.triangles) w.Write(index);
                    continue;
                }
                if (mesh.GetBlendShapeIndex("LipRound")>=0) continue;
                using var reader = new BinaryReader(File.OpenRead(file+".keys"));
                if (reader.ReadInt32()!=v.Length) throw new InvalidDataException(mesh.name);
                Vector3 Delta() => space.InverseTransformVector(new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle()));
                var blink = new Vector3[v.Length];
                var round = new Vector3[v.Length];
                int count = reader.ReadInt32();
                for(int i=0;i<count;i++)
                {
                    int k = reader.ReadInt32();
                    v[k] += Delta();
                    blink[k] = Delta();
                    round[k] = Delta();
                }
                if(reader.BaseStream.Position!=reader.BaseStream.Length || count<100) throw new InvalidDataException(mesh.name);
                mesh.vertices=v;
                mesh.AddBlendShapeFrame("LidClose",100,blink,null,null);
                mesh.AddBlendShapeFrame("LipRound",100,round,null,null);
                EditorUtility.SetDirty(mesh);
            }
            Object.DestroyImmediate(root);
            AssetDatabase.SaveAssets();
            Debug.Log("[Portrait] Ready");
        }
    }
}