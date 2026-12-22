using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Wolf.EditorTools
{
    // Puts Tools/Art/remake/eydis.py's files on Eydis. WOLF_CAST = the folder holding Eydis.body. Keeps every GUID.
    public static class EydisRemake
    {
        const string Cast = "Assets/_Wolf/Art/Cast/", Body = "Assets/_Wolf/Resources/HandBodies/Eydis.asset";

        public static void Run()
        {
            string from = Environment.GetEnvironmentVariable("WOLF_CAST");
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(Body);
            using (var r = new BinaryReader(File.OpenRead(Path.Combine(from, "Eydis.body"))))
            {
                int old = r.ReadInt32(), count = r.ReadInt32(), corners = r.ReadInt32();
                if (mesh.vertexCount != old && mesh.vertexCount != count) throw new InvalidDataException("Eydis source changed: " + mesh.vertexCount);
                var root = new GameObject("Rest pose");
                SandboxKit.AddUlfr(root.transform);
                var space = root.GetComponentInChildren<SkinnedMeshRenderer>().transform;
                T[] Read<T>(int n, Func<T> one) { var a = new T[n]; for (int i = 0; i < n; i++) a[i] = one(); return a; }
                Vector3 V() => new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
                var points = Read(count, () => space.InverseTransformPoint(V()));
                var normals = Read(count, () => space.InverseTransformDirection(V()).normalized);
                var uv = Read(count, () => new Vector2(r.ReadSingle(), r.ReadSingle()));
                var bones = Read(count * 4, r.ReadInt32);
                var share = Read(count * 4, r.ReadSingle);
                var weights = new BoneWeight[count];
                for (int i = 0; i < count; i++)
                    weights[i] = new BoneWeight
                    {
                        boneIndex0 = bones[i * 4], boneIndex1 = bones[i * 4 + 1], boneIndex2 = bones[i * 4 + 2], boneIndex3 = bones[i * 4 + 3],
                        weight0 = share[i * 4], weight1 = share[i * 4 + 1], weight2 = share[i * 4 + 2], weight3 = share[i * 4 + 3]
                    };
                var faces = Read(corners, r.ReadInt32);
                var bind = mesh.bindposes;
                mesh.ClearBlendShapes();
                mesh.Clear(false);
                mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                mesh.vertices = points;
                mesh.normals = normals;
                mesh.uv = uv;
                mesh.triangles = faces;
                mesh.bindposes = bind;
                mesh.boneWeights = weights;
                mesh.RecalculateTangents();
                mesh.RecalculateBounds();
                for (int k = r.ReadInt32(); k > 0; k--)
                    mesh.AddBlendShapeFrame(r.ReadString(), 100, Read(count, () => space.InverseTransformVector(V())), null, null);
                EditorUtility.SetDirty(mesh);
                UnityEngine.Object.DestroyImmediate(root);
            }
            foreach (var name in new[] { "Eydis.png", "Eydis_normal.png", "Eydis_finish.png", "Eydis_AO.png", "Eydis_mask.png", "EydisHair.png", "EydisHair_normal.png", "EydisHair.obj", "EydisEyes.obj" })
                File.Copy(Path.Combine(from, name), Cast + name, true);
            File.Copy(Path.Combine(from, "Strands/EydisHair.obj"), "Assets/_Wolf/Resources/Strands/EydisHair.obj", true);
            AssetDatabase.Refresh();
            Texture2D Map(string name, bool colour, bool bumps)
            {
                var t = (TextureImporter)AssetImporter.GetAtPath(Cast + name);
                t.textureType = bumps ? TextureImporterType.NormalMap : TextureImporterType.Default;
                t.sRGBTexture = colour;
                t.maxTextureSize = 4096;
                t.anisoLevel = 4;
                t.SaveAndReimport();
                return AssetDatabase.LoadAssetAtPath<Texture2D>(Cast + name);
            }
            var skin = AssetDatabase.LoadAssetAtPath<Material>(Cast + "Eydis.mat");
            Map("Eydis.png", true, false);
            skin.SetTextureScale("_BaseMap", Vector2.one * .625f);   // the body's UVs fill .625 of the new atlas, the head lies beyond them
            skin.SetTexture("_BumpMap", Map("Eydis_normal.png", false, true));
            skin.SetTexture("_MetallicGlossMap", Map("Eydis_finish.png", false, false));
            skin.SetTexture("_OcclusionMap", Map("Eydis_AO.png", false, false));
            skin.SetTexture("_DetailMask", Map("Eydis_mask.png", false, false));
            skin.SetTextureScale("_DetailAlbedoMap", Vector2.one * 12.8f);
            skin.SetFloat("_BumpScale", 1);
            skin.SetFloat("_Smoothness", 1);
            skin.SetFloat("_OcclusionStrength", .6f);
            var hair = AssetDatabase.LoadAssetAtPath<Material>(Cast + "EydisHair.mat");
            Map("EydisHair.png", true, false);
            hair.SetTexture("_BumpMap", Map("EydisHair_normal.png", false, true));
            hair.EnableKeyword("_NORMALMAP");
            hair.SetTexture("_DetailAlbedoMap", null);
            hair.SetTexture("_DetailNormalMap", null);
            hair.DisableKeyword("_DETAIL_MULX2");
            hair.SetFloat("_Smoothness", .22f);
            EditorUtility.SetDirty(skin);
            EditorUtility.SetDirty(hair);
            AssetDatabase.SaveAssets();
            Debug.Log($"[Eydis] {mesh.vertexCount} vertices, {mesh.triangles.Length / 3} triangles, {mesh.blendShapeCount} shapes");
        }
    }
}
