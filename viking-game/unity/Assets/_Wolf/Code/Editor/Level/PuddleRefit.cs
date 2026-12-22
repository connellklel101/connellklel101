using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using V = UnityEngine.Vector3;

namespace Wolf.EditorTools
{
    /// Lays a soft-edged sheet (Wolf/Puddle) over every flat pool in the roads: the old water plates and their cut mud rings
    /// stay underneath, where the grass baker reads them. Run it again after any level build; it replaces its own work.
    static class PuddleRefit
    {
        const string Folder = "Assets/_Wolf/Art/Steading/Puddles";
        const float Reach = 1.8f;     // the old mud ring ends at 1.44 of the water's rim
        const int Round = 24;         // corners in an old pool

        public static void Batch()
        {
            if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/_Wolf/Art/Steading", "Puddles");
            var skin = AssetDatabase.LoadAssetAtPath<Material>(Folder + "/Puddle.mat");
            if (!skin) AssetDatabase.CreateAsset(skin = new Material(Shader.Find("Wolf/Puddle")), Folder + "/Puddle.mat");
            var mud = FieldArt.Surface("brown_mud_03", new Color(.51f, .473f, .426f), .88f);
            skin.SetTexture("_BaseMap", mud.GetTexture("_BaseMap"));
            skin.SetTexture("_BumpMap", mud.GetTexture("_BumpMap"));
            skin.SetTexture("_Ripple", AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.FindAssets("t:Material", new[] { "Assets/_Wolf/Art" })
                .Select(AssetDatabase.GUIDToAssetPath).First(p => AssetDatabase.LoadAssetAtPath<Material>(p).shader.name == "Wolf/Current")).GetTexture("_BumpMap"));
            skin.SetColor("_BaseColor", new Color(.86f, .80f, .72f));
            EditorUtility.SetDirty(skin);
            foreach (var entry in EditorBuildSettings.scenes.Where(s => s.enabled))
            {
                var scene = EditorSceneManager.OpenScene(entry.path);
                int laid = 0;
                foreach (var soil in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include))
                {
                    int water = System.Array.FindIndex(soil.sharedMaterials, m => m && m.name == "M_ShallowWater");
                    if (water < 0 || !soil.TryGetComponent(out MeshFilter f) || !f.sharedMesh || water >= f.sharedMesh.subMeshCount) continue;
                    var tris = f.sharedMesh.GetTriangles(water);
                    if (tris.Length == 0 || tris.Length % (Round * 3) != 0) continue;
                    var sheet = Over(f.sharedMesh.vertices, tris);
                    string path = $"{Folder}/{scene.name}_{laid++}.asset";
                    AssetDatabase.DeleteAsset(path);
                    AssetDatabase.CreateAsset(sheet, path);
                    var t = soil.transform.Find("Puddles");
                    if (!t) (t = new GameObject("Puddles", typeof(MeshFilter), typeof(MeshRenderer)).transform).SetParent(soil.transform, false);
                    t.GetComponent<MeshFilter>().sharedMesh = sheet;
                    var r = t.GetComponent<MeshRenderer>();
                    r.sharedMaterial = skin; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    Debug.Log($"[Puddle] {scene.name}: {tris.Length / (Round * 3)} pools over {soil.name}");
                }
                if (laid > 0) EditorSceneManager.SaveScene(scene);
            }
            AssetDatabase.SaveAssets();
        }

        static Mesh Over(V[] at, int[] tris)
        {
            var points = new List<V>(); var uv = new List<Vector2>(); var faces = new List<int>();
            float[] rings = { .28f, .5f, .72f, 1 };
            for (int p = 0; p < tris.Length; p += Round * 3)
            {
                V middle = at[tris[p]] + V.up * .021f;
                float phase = Mathf.Repeat(p / (Round * 3) * .618034f, 1);
                int first = points.Count;
                points.Add(middle); uv.Add(new Vector2(0, phase));
                foreach (float ring in rings)
                    for (int k = 0; k < Round; k++)
                    {
                        V rim = at[tris[p + k * 3 + 2]] - at[tris[p]];
                        points.Add(middle + rim * (ring * Reach) + V.down * (ring == 1 ? .012f : 0)); uv.Add(new Vector2(ring, phase));
                    }
                bool up = V.Cross(points[first + 1] - middle, points[first + 2] - middle).y > 0;
                void Face(int a, int b, int c) { faces.Add(a); faces.Add(up ? b : c); faces.Add(up ? c : b); }
                for (int k = 0; k < Round; k++)
                {
                    int next = (k + 1) % Round;
                    Face(first, first + 1 + k, first + 1 + next);
                    for (int j = 0; j < rings.Length - 1; j++)
                    {
                        int a = first + 1 + j * Round;
                        Face(a + k, a + Round + k, a + Round + next);
                        Face(a + k, a + Round + next, a + next);
                    }
                }
            }
            var mesh = new Mesh { name = "Puddles", indexFormat = points.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
            mesh.SetVertices(points); mesh.SetUVs(0, uv); mesh.SetTriangles(faces, 0);
            mesh.RecalculateNormals(); mesh.RecalculateBounds();
            return mesh;
        }
    }
}
