using System;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Wolf.Player;
using System.IO;
using System.Linq;

namespace Wolf.EditorTools
{
    public sealed class BackgroundBake : IProcessSceneWithReport
    {
        public int callbackOrder => 0;
        // Store the casting before a mission reparents its oarsmen, guards or passengers.
        public void OnProcessScene(Scene scene,BuildReport report)
        {
            foreach(var root in scene.GetRootGameObjects())
            foreach(var pose in root.GetComponentsInChildren<UlfrPose>(true))
                pose.CastSlot=pose.SceneSlot();
        }
        const string Assets="Assets/_Wolf/";
        const string Art=Assets+"Art/Folk/";
        const string Bodies=Assets+"Resources/HandBodies/";
        static string Folder=>Environment.GetEnvironmentVariable("WOLF_CAST");
        public static void Run()
        {
            if(Environment.GetEnvironmentVariable("WOLF_FIT")=="1")
            {
                var parent=new GameObject("Bind reference");
                SandboxKit.AddUlfr(parent.transform);
                var space=parent.GetComponentInChildren<SkinnedMeshRenderer>().transform;
                foreach(var path in Directory.GetFiles(Folder,"*.faces")) Fit(path,space);
                Weave();
                Fur(space);
                UnityEngine.Object.DestroyImmediate(parent);
                AssetDatabase.SaveAssets();
                Debug.Log("[Cast] Finished the wardrobe");
                return;
            }
            string folder=System.Environment.GetEnvironmentVariable("WOLF_CAST");
            using var list=new StreamWriter(Path.Combine(folder,"actors.tsv"));
            foreach(var file in Directory.GetFiles("Assets/_Wolf/Scenes/Levels","*.unity",SearchOption.AllDirectories))
            {
                var scene=EditorSceneManager.OpenScene(file);
                foreach(var pose in scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<UlfrPose>(true)))
                {
                    var skin=pose.GetComponentInChildren<SkinnedMeshRenderer>(true);
                    if(!skin || !skin.sharedMesh)continue;
                    var outfit=skin.GetComponentsInChildren<SkinnedMeshRenderer>(true).FirstOrDefault(r=>r!=skin);
                    var t=pose.transform.parent;
                    string path=pose.name;
                    for(var p=t;p;p=p.parent) path=p.name+"#"+p.GetSiblingIndex()+"/"+path;
                    list.WriteLine(string.Join("\t",scene.name,t?t.name:pose.name,skin.sharedMesh.name,skin.sharedMaterial.GetTexture("_BaseMap")?.name,outfit?outfit.sharedMesh.name:"-",pose.Groom?pose.Groom.name:"-",path));
                }
            }
        }
        static void Fit(string file,Transform space)
        {
            var name=Path.GetFileNameWithoutExtension(file);
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(Bodies+name+".asset") ?? AssetDatabase.LoadAssetAtPath<Mesh>(Art+name+".asset");
            using var reader=new BinaryReader(File.OpenRead(file));
            int count=reader.ReadInt32(),shapes=reader.ReadInt32();
            if(mesh.vertexCount!=count)throw new InvalidDataException(name);
            Vector3 Next()=>new Vector3(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle());
            var delta=new Vector3[count];var normal=new Vector3[count];
            for(int k=0;k<shapes;k++)
            {
                var label=System.Text.Encoding.UTF8.GetString(reader.ReadBytes(reader.ReadInt32()));
                int changed=reader.ReadInt32();
                Array.Clear(delta,0,count);Array.Clear(normal,0,count);
                for(int j=0;j<changed;j++)
                {
                    int idx=reader.ReadInt32();
                    delta[idx]=space.InverseTransformVector(Next());
                    normal[idx]=space.InverseTransformDirection(Next());
                }
                if(mesh.GetBlendShapeIndex(label)<0)mesh.AddBlendShapeFrame(label,100,delta,normal,null);
            }
            if(reader.BaseStream.Position!=reader.BaseStream.Length)throw new InvalidDataException(file);
            EditorUtility.SetDirty(mesh);
            Debug.Log($"[Cast] {name} {shapes} shapes");
        }

        static void Weave()
        {
            foreach(string name in new[]{"Tunic","Noble","Dress","Habit","Cloak"})
            {
                string path=Art+name+"Relief.png";
                var importer=(TextureImporter)AssetImporter.GetAtPath(path);
                if(importer.textureType!=TextureImporterType.NormalMap)
                {
                    importer.textureType=TextureImporterType.NormalMap;
                    importer.sRGBTexture=false;
                    importer.SaveAndReimport();
                }
                var textile=AssetDatabase.LoadAssetAtPath<Texture2D>(Art+name+"Sewn.png");
                var bump=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                if(!textile || !bump)throw new InvalidDataException(path);
                for(int i=0;i<3;i++)
                {
                    var mat=AssetDatabase.LoadAssetAtPath<Material>(Art+name+i+".mat");
                    mat.SetTexture("_BaseMap",textile);
                    mat.SetTexture("_BumpMap",bump);
                    mat.EnableKeyword("_NORMALMAP");
                    mat.SetFloat("_BumpScale",.82f);
                    mat.SetFloat("_DetailNormalMapScale",.36f);
                    EditorUtility.SetDirty(mat);
                }
            }
        }

        static void Fur(Transform space)
        {
            const string dst=Assets+"Resources/WinterPelt";
            using var r=new BinaryReader(File.OpenRead(Path.Combine(Folder,"Pelt.bin")));
            int hairs=r.ReadInt32(),elements=r.ReadInt32(),count=hairs*8;
            if(count>65535 || elements!=hairs*18)throw new InvalidDataException("Invalid fur strips");
            var source=AssetDatabase.LoadAssetAtPath<Mesh>(Bodies+"Ulfr.asset");
            var mesh=new Mesh{name="WinterPelt"};
            Vector3 Next()=>new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
            var v=new Vector3[count];var n=new Vector3[count];var uv=new Vector2[count];
            var weights=new BoneWeight[count];var bones=source.boneWeights;
            for(int i=0;i<count;i++)v[i]=space.InverseTransformPoint(Next());
            for(int i=0;i<count;i++)n[i]=space.InverseTransformDirection(Next()).normalized;
            for(int i=0;i<count;i++)uv[i]=new Vector2(r.ReadSingle(),r.ReadSingle());
            var ids=new int[hairs*3];for(int i=0;i<ids.Length;i++)ids[i]=r.ReadInt32();
            var mix=new Vector3[hairs];
            var influence=new float[source.bindposeCount];
            for(int h=0;h<hairs;h++)
            {
                mix[h]=Next();
                Array.Clear(influence,0,influence.Length);
                for(int a=0;a<3;a++)
                {
                    var b=bones[ids[3*h+a]];float f=mix[h][a];
                    influence[b.boneIndex0]+=f*b.weight0;influence[b.boneIndex1]+=f*b.weight1;
                    influence[b.boneIndex2]+=f*b.weight2;influence[b.boneIndex3]+=f*b.weight3;
                }
                var top=Enumerable.Range(0,influence.Length).OrderByDescending(j=>influence[j]).Take(4).ToArray();
                float total=top.Sum(j=>influence[j]);
                var skin=new BoneWeight{boneIndex0=top[0],boneIndex1=top[1],boneIndex2=top[2],boneIndex3=top[3],
                    weight0=influence[top[0]]/total,weight1=influence[top[1]]/total,weight2=influence[top[2]]/total,weight3=influence[top[3]]/total};
                for(int i=0;i<8;i++)weights[h*8+i]=skin;
            }
            var tri=new int[elements];for(int i=0;i<elements;i++)tri[i]=r.ReadInt32();
            mesh.vertices=v;mesh.normals=n;mesh.uv=uv;mesh.triangles=tri;mesh.bindposes=source.bindposes;mesh.boneWeights=weights;
            var original=source.vertices;
            var delta=new Vector3[count];
            foreach(var name in new[]{"Asgeir","Beornoth","Bjarki","Dark","Eadwulf","Eydis","Flax","Grim","Hrolf","Iron","Russet","Sigtrygg"})
            {
                var body=AssetDatabase.LoadAssetAtPath<Mesh>(Bodies+name+".asset").vertices;
                for(int h=0;h<hairs;h++)
                {
                    Vector3 shift=Vector3.zero;
                    for(int k=0;k<3;k++){int j=ids[h*3+k];shift+=(body[j]-original[j])*mix[h][k];}
                    for(int j=0;j<8;j++)delta[h*8+j]=shift;
                }
                mesh.AddBlendShapeFrame(name,100,delta,null,null);
            }
            mesh.RecalculateBounds();
            var existing=AssetDatabase.LoadAssetAtPath<Mesh>(dst+".asset");
            if(existing)EditorUtility.CopySerialized(mesh,existing);
            else AssetDatabase.CreateAsset(mesh,dst+".asset");
            var mat=AssetDatabase.LoadAssetAtPath<Material>(dst+".mat");
            if(!mat){mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(mat,dst+".mat");}
            mat.SetFloat("_Cull",0);mat.SetFloat("_Smoothness",.19f);
            EditorUtility.SetDirty(mat);
        }
    }
}
