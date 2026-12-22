using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Wolf.Tests
{
    public class ArtIntegrityTests
    {
        [Test]
        public void AuthoredEnemiesHaveModelsAndWeapons()
        {
            foreach(var id in AssetDatabase.FindAssets("t:EnemyArchetype",new[]{"Assets/_Wolf/Content/Enemies"}))
            {
                var enemy=AssetDatabase.LoadAssetAtPath<Wolf.AI.EnemyArchetype>(AssetDatabase.GUIDToAssetPath(id));
                Assert.IsTrue(enemy.Prefab,enemy.name);
                var swing=enemy.Prefab.GetComponent<Wolf.Combat.WeaponSwing>();
                Assert.IsTrue(swing && swing.Blade && swing.Pivot,enemy.name);
                Assert.IsTrue(enemy.Prefab.transform.Find("Visual").GetComponentInChildren<Renderer>(true),enemy.name);
            }
        }

        [Test]
        public void SpringHasReedsByTheWaterAndSoilUnderTheTurf()
        {
            string path=AssetDatabase.FindAssets("L_spring t:Scene").Select(AssetDatabase.GUIDToAssetPath).First();
            var scene=UnityEngine.SceneManagement.SceneManager.GetSceneByPath(path);
            bool opened=!scene.isLoaded;
            if(opened)scene=UnityEditor.SceneManagement.EditorSceneManager.OpenScene(path,UnityEditor.SceneManagement.OpenSceneMode.Additive);
            try
            {
                var roots=scene.GetRootGameObjects();
                var reeds=roots.SelectMany(r=>r.GetComponentsInChildren<Wolf.World.ReedBed>(true)).ToArray();
                Assert.IsNotEmpty(reeds);
                foreach(var bed in reeds)
                {
                    Assert.IsNotEmpty(bed.Roots,bed.name);
                    Assert.IsTrue(bed.Stuff && bed.Plants.Length>0 && bed.Plants.All(p=>p),bed.name);
                }
                Assert.AreEqual(1,roots.SelectMany(r=>r.GetComponentsInChildren<Wolf.World.Meadow>(true)).Count(m=>m.Earth),"one meadow carries the soil map");
            }
            finally{if(opened)UnityEditor.SceneManagement.EditorSceneManager.CloseScene(scene,true);}
        }

        [Test]
        public void EveryRemodelRetainsFacialControlsAndSurfaceData()
        {
            var paths=System.IO.Directory.GetFiles("Assets/_Wolf/Resources/HandBodies","*.asset");
            Assert.GreaterOrEqual(paths.Length,29);
            foreach(string path in paths)
            {
                var m=AssetDatabase.LoadAssetAtPath<Mesh>(path);
                Assert.Greater(m.vertexCount,10000,path);
                Assert.AreEqual(m.vertexCount,m.uv.Length,path);
                Assert.IsTrue(m.normals.All(n=>float.IsFinite(n.x) && n.sqrMagnitude>.95f),path);
                Assert.IsTrue(m.tangents.All(t=>float.IsFinite(t.sqrMagnitude)),path);
                foreach(var shape in new[]{"Speech","LipRound","LidClose"})
                {
                    int key=m.GetBlendShapeIndex(shape);
                    Assert.GreaterOrEqual(key,0,path+" "+shape);
                    var delta=new Vector3[m.vertexCount];
                    m.GetBlendShapeFrameVertices(key,0,delta,null,null);
                    Assert.IsTrue(delta.Any(d=>d.sqrMagnitude>0),path+" "+shape);
                }
            }
        }

        [Test]
        public void BackgroundWardrobe()
        {
            var slots=new HashSet<string>();
            foreach(var m in Resources.LoadAll<Mesh>("HandBodies"))
                for(int i=0;i<m.blendShapeCount;i++)
                {
                    string slot=m.GetBlendShapeName(i);
                    if(slot.StartsWith("L_")) Assert.IsTrue(slots.Add(slot),slot);
                }
            Assert.GreaterOrEqual(slots.Count,346);
            foreach(var path in System.IO.Directory.GetFiles("Assets/_Wolf/Scenes/Levels","*.unity",System.IO.SearchOption.AllDirectories))
            {
                var scene=UnityEngine.SceneManagement.SceneManager.GetSceneByPath(path.Replace('\\','/'));
                bool opened=!scene.isLoaded;
                if(opened)scene=UnityEditor.SceneManagement.EditorSceneManager.OpenScene(path,UnityEditor.SceneManagement.OpenSceneMode.Additive);
                try
                {
                    foreach(var pose in scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Wolf.Player.UlfrPose>(true)))
                    {
                        var slot=pose.SceneSlot();
                        if(!slots.Remove(slot))continue;
                        var body=pose.GetComponentInChildren<SkinnedMeshRenderer>(true);
                        var mesh=Resources.Load<Mesh>("HandBodies/"+body.sharedMesh.name);
                        Assert.GreaterOrEqual(mesh.GetBlendShapeIndex(slot),0,slot);
                    }
                }
                finally { if(opened)UnityEditor.SceneManagement.EditorSceneManager.CloseScene(scene,true); }
            }
            Assert.IsEmpty(slots,slots.Count+" missing "+string.Join(", ",slots.Take(3)));
            foreach(string coat in new[]{"Cloak","Dress","Habit","Noble","Tunic"})
            {
                var mesh=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/_Wolf/Art/Folk/"+coat+".asset");
                for(int i=0;i<8;i++) Assert.GreaterOrEqual(mesh.GetBlendShapeIndex("Cut"+i),0,coat);
            }
            var pelt=Resources.Load<Mesh>("WinterPelt");
            Assert.AreEqual(7800*8,pelt.vertexCount);
            Assert.AreEqual(Resources.Load<Mesh>("HandBodies/Ulfr").bindposeCount,pelt.bindposeCount);
            Assert.IsTrue(pelt.boneWeights.All(w=>Mathf.Abs(1-w.weight0-w.weight1-w.weight2-w.weight3)<.001f));
        }

        [Test]
        public void MeshesAndSkinWeights()
        {
            var errors=new List<string>();
            var paths=AssetDatabase.FindAssets("t:Mesh",new[]{"Assets/_Wolf/Art","Assets/_Wolf/Resources/HandBodies"})
                .Select(AssetDatabase.GUIDToAssetPath).Distinct();
            int total=0,rigs=0,hands=0;
            foreach(var path in paths)
            foreach(var mesh in AssetDatabase.LoadAllAssetsAtPath(path).OfType<Mesh>())
            {
                total++;
                var b=mesh.bounds;
                if(mesh.vertexCount==0 || !float.IsFinite(b.size.sqrMagnitude+b.center.sqrMagnitude))
                    errors.Add(path+" invalid bounds or empty mesh");
                if((!path.EndsWith(".asset") || path.Contains("/Placeholder/")) && !mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord0))
                    errors.Add(path+" missing UVs");
                bool fingers=path.Contains("/HandBodies/");
                if(fingers) hands++;
                if(mesh.bindposeCount==0 && !fingers)continue;
                rigs++;
                var counts=mesh.GetBonesPerVertex();
                var weights=mesh.GetAllBoneWeights();
                if(counts.Length!=mesh.vertexCount) { errors.Add(path+" missing skin data");continue; }
                int j=0;
                for(int i=0;i<counts.Length;i++)
                {
                    float sum=0;
                    for(int k=0;k<counts[i];k++)
                    {
                        var w=weights[j++];
                        if((uint)w.boneIndex>=mesh.bindposeCount || w.weight<0)sum=float.NaN;
                        sum+=w.weight;
                    }
                    if(!float.IsFinite(sum) || Mathf.Abs(sum-1)>.002f)
                    {
                        errors.Add(path+" bad influences at "+i+" sum "+sum);
                        break;
                    }
                }
            }
            Debug.Log($"[Art] {total} meshes, {rigs} skinned, {hands} hand bodies");
            Assert.GreaterOrEqual(hands,29);
            Assert.IsEmpty(errors,string.Join("\n",errors));
        }
    }
}
