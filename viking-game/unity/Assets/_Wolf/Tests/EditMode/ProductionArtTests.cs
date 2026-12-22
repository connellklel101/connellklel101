using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Wolf.Tests
{
    public sealed class ProductionArtTests
    {
        [Test]
        public void StandardsKeepDyesAndWeaveInEveryPass()
        {
            var shader=Shader.Find("Wolf/Standard Cloth");
            Assert.IsNotNull(shader);
            Assert.IsFalse(ShaderUtil.ShaderHasError(shader));
            Assert.AreEqual(4,shader.passCount);
            var flags=AssetDatabase.FindAssets("Flag_poly_wool_herringbone t:Material",new[]{"Assets/_Wolf/Art/Steading"});
            Assert.GreaterOrEqual(flags.Length,4);
            foreach(var guid in flags)
            {
                var material=AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guid));
                Assert.AreEqual(shader,material.shader);
                Assert.IsNotNull(material.GetTexture("_BaseMap"));
                Assert.IsNotNull(material.GetTexture("_BumpMap"));
            }
        }

        [TestCase("Fyrdman","Flax0")]
        [TestCase("FyrdmanSpear","Dark1")]
        [TestCase("Saxon guard","Iron2")]
        public void DefenderWeaponsKeepTheirCastVariant(string name,string expected)
        {
            var soldier=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Wolf/Content/Enemies/"+name+".prefab");
            var skin=soldier.GetComponentInChildren<SkinnedMeshRenderer>(true);
            Assert.AreEqual(expected,skin.sharedMaterial.GetTexture("_BaseMap").name);
            Assert.AreEqual(skin.sharedMesh.bindposeCount,skin.bones.Length);
        }

        [TestCase("Grim")]
        [TestCase("Bjarki")]
        public void DuelPrefabsUseTheNamedFighter(string name)
        {
            var fighter=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Wolf/Content/Enemies/"+name+".prefab");
            var body=fighter.GetComponentInChildren<SkinnedMeshRenderer>(true);
            Assert.AreEqual(name,body.sharedMesh.name);
            Assert.AreEqual(name,body.sharedMaterial.GetTexture("_BaseMap").name);
            var detail=System.Array.ConvertAll(fighter.GetComponentsInChildren<MeshFilter>(true),part=>part.name);
            CollectionAssert.Contains(detail,name+"Beard");
            CollectionAssert.Contains(detail,name+"Clasps");
        }

        [TestCase("*.fbx")]
        [TestCase("*.obj")]
        public void ImportedFieldMeshesKeepTextureCoordinates(string pattern)
        {
            var files=System.IO.Directory.GetFiles("Assets/_Wolf/Art/Field",pattern);
            Assert.IsNotEmpty(files);
            foreach(var path in files)
            {
                var model=AssetDatabase.LoadAssetAtPath<GameObject>(path.Replace('\\','/'));
                var meshes=model.GetComponentsInChildren<MeshFilter>(true).Select(p=>p.sharedMesh)
                    .Concat(model.GetComponentsInChildren<SkinnedMeshRenderer>(true).Select(p=>p.sharedMesh));
                Assert.IsNotEmpty(meshes,path);
                foreach(var mesh in meshes)
                {
                    Assert.IsNotNull(mesh,path);
                    Assert.IsTrue(mesh.HasVertexAttribute(VertexAttribute.TexCoord0),path);
                    Assert.IsTrue(mesh.HasVertexAttribute(VertexAttribute.Normal),path);
                    Assert.Greater(mesh.bounds.size.sqrMagnitude,0,path);
                }
            }
        }

        [TestCase("Bare")]
        [TestCase("Summer")]
        public void BroadleafBranchFacesHaveAreaInThePrimaryUVs(string id)
        {
            var tree=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Wolf/Art/Field/"+id+".fbx");
            var part=tree.GetComponentInChildren<MeshFilter>();
            var slot=System.Array.FindIndex(part.GetComponent<MeshRenderer>().sharedMaterials,m=>m.name=="tree_small_02_branches");
            Assert.GreaterOrEqual(slot,0);
            var mesh=part.sharedMesh;
            var uv=mesh.uv;
            var indices=mesh.GetTriangles(slot);
            Assert.IsNotEmpty(indices);
            int flat=0;
            for(int i=0;i<indices.Length;i+=3)
            {
                var u=uv[indices[i+1]]-uv[indices[i]];
                var v=uv[indices[i+2]]-uv[indices[i]];
                if(Mathf.Abs(u.x*v.y-u.y*v.x)<1e-12f) flat++;
            }
            Assert.AreEqual(0,flat,id+" collapsed branch triangles");
        }

        [Test]
        public void ScannedSurfacesUseLinearFinishMaps()
        {
            var paths=System.IO.Directory.GetFiles("Assets/_Wolf/Art/Field","*_Finish.png");
            Assert.AreEqual(8,paths.Length);
            foreach(var path in paths)
            {
                string asset=path.Replace('\\','/');
                var importer=(TextureImporter)AssetImporter.GetAtPath(asset);
                Assert.IsFalse(importer.sRGBTexture,asset);
                Assert.IsTrue(importer.DoesSourceTextureHaveAlpha(),asset);
                string prefix=asset.Substring(0,asset.Length-"_Finish.png".Length);
                var material=AssetDatabase.LoadAssetAtPath<Material>(prefix+"_FFFFFF_27.mat");
                if(!material) material=AssetDatabase.LoadAssetAtPath<Material>(prefix+"_FFFFFF_12.mat");
                if(prefix.Contains("Kolfaxi")) material=AssetDatabase.LoadAssetAtPath<Material>(System.IO.Directory.GetFiles("Assets/_Wolf/Art/Field",System.IO.Path.GetFileName(prefix)+"_*.mat").Single());
                Assert.IsTrue(material && material.IsKeywordEnabled("_METALLICSPECGLOSSMAP"),asset);
                Assert.AreSame(AssetDatabase.LoadAssetAtPath<Texture2D>(asset),material.GetTexture("_OcclusionMap"));
            }
        }

        [Test]
        public void SwordGuardMeetsBladeAtRest()
        {
            Bounds Part(string id)=>AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Wolf/Art/Models/"+id+".obj")
                .GetComponentInChildren<MeshFilter>().sharedMesh.bounds;
            var hilt=Part("FordHilt");
            var blade=Part("FordBlade");
            float joint=.02f+.22f*hilt.max.z;
            Assert.That(joint-(.62f+blade.min.z),Is.InRange(0f,.004f));
            Assert.That(blade.max.z+.62f,Is.EqualTo(1.12f).Within(.002f));
        }
    }
}
