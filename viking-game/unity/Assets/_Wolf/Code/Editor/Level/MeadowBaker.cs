using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Wolf.World;

namespace Wolf.EditorTools
{
    /// <summary>
    /// Finds the open turf of a built level and maps where grass can grow: not under paths, floors, walls or water, and
    /// shorter beside them. The Meadow goes on the turf itself, so nobody's place in the scene tree changes.
    /// </summary>
    static class MeadowBaker
    {
        const string Dir = "Assets/_Wolf/Art/Steading/Meadows";
        const float Step = .25f;

        [MenuItem("Wolf/Art/Sow every meadow")]
        public static void Batch()
        {
            Soil();
            foreach (string path in EditorBuildSettings.scenes.Select(s => s.path).Where(p => !p.Contains("/Frontend/")))
            {
                var scene = EditorSceneManager.OpenScene(path);
                if (Sow(scene.name) == 0) continue;
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }
            AssetDatabase.SaveAssets();
        }

        // Every trodden-earth material lets the turf beside it break in at its rim.
        public static void Soil()
        {
            foreach (string path in AssetDatabase.FindAssets("t:Material", new[] { "Assets/_Wolf/Art/Field" }).Select(AssetDatabase.GUIDToAssetPath))
            {
                var m = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (!Earth(m) || m.shader.name is not ("Universal Render Pipeline/Lit" or "Wolf/Earth")) continue;
                m.shader = Shader.Find("Wolf/Earth");
                var lawn = AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder + "grass_ground_FFFFFF_35.mat");
                m.SetTexture("_Turf", lawn.GetTexture("_BaseMap")); m.SetTexture("_TurfBump", lawn.GetTexture("_BumpMap"));
                // As photographed, one mud is grey and glassy, the other red: bring both to one brown. The name holds the tint asked for.
                var asked = m.name.Split('_');
                if (ColorUtility.TryParseHtmlString("#" + asked[^2], out var tint) && float.TryParse(asked[^1], out float wet))
                {
                    bool grey = m.name.StartsWith("brown_mud");
                    m.SetColor("_BaseColor", tint * (grey ? new Color(.92f, .80f, .66f) : new Color(.90f, 1.05f, 1.08f)));
                    m.SetFloat("_Smoothness", wet * (grey ? .0058f : .0075f));
                }
                EditorUtility.SetDirty(m);
            }
        }

        // Spring turf is fresh; the farm raid is at harvest, Ashby in high summer, Cyneburh from autumn on, its siege in midwinter.
        static float Dryness(string level, string turf) => turf.StartsWith("Frozen") ? 1.05f :
            level.Contains("farmstead") ? .52f : level.Contains("cyneburh") ? .44f : level.Contains("ashby") ? .36f : .18f;

        // Grass creeps a little way over trodden earth, so a road's edge is ragged and never a cut line.
        static bool Earth(Material m) => m.name.StartsWith("mud_forest") || m.name.StartsWith("brown_mud");
        static bool Verge(Material m) => m.shader.name == "Wolf/Thaw";   // turf at its rim, mud at its middle

        static bool Turf(Renderer r) => r.sharedMaterial && r.sharedMaterial.name.StartsWith("grass_ground");

        public static int Sow(string level)
        {
            SandboxBuilder.EnsureFolder(Dir);
            foreach (var old in Object.FindObjectsByType<Meadow>(FindObjectsInactive.Include)) Object.DestroyImmediate(old);
            var all = Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include);
            // Stretches that touch share one map.
            var fields = new List<List<MeshRenderer>>();
            foreach (var r in all.Where(r => r.enabled && Turf(r) && r.bounds.size.x * r.bounds.size.z > 4).OrderByDescending(r => r.bounds.size.x * r.bounds.size.z))
            {
                var near = r.bounds; near.Expand(new Vector3(6, 4, 6));
                var home = fields.FirstOrDefault(f => f[0].transform.root == r.transform.root && f.Any(o => o.bounds.Intersects(near)));
                if (home != null) home.Add(r); else fields.Add(new List<MeshRenderer> { r });
            }
            var blades = AssetDatabase.LoadAssetAtPath<Material>(Dir + "/Meadow.mat");
            if (!blades) AssetDatabase.CreateAsset(blades = new Material(Shader.Find("Wolf/Meadow")), Dir + "/Meadow.mat");
            blades.SetTexture("_Drifts", AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Wolf/Art/Title/SeaClouds.png"));
            // The soil between the blades: the picture alone is bare khaki.
            var soil = AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder + "grass_ground_FFFFFF_35.mat");
            soil.SetColor("_BaseColor", new Color(.72f, .88f, .52f));
            int made = 0;
            foreach (var field in fields.Where(f => f.Sum(r => r.bounds.size.x * r.bounds.size.z) > 60))
            {
                var b = field[0].bounds;
                foreach (var r in field) b.Encapsulate(r.bounds);
                int w = Mathf.Clamp(Mathf.CeilToInt(b.size.x / Step), 4, 2048), d = Mathf.Clamp(Mathf.CeilToInt(b.size.z / Step), 4, 2048);
                var top = new float[w * d];
                System.Array.Fill(top, float.MinValue);
                foreach (var r in field) Raster(r, b, w, d, (i, y, _) => top[i] = Mathf.Max(top[i], y));
                // Whatever lies on the turf, or stands on it, keeps it bare. Things high above it do not.
                var bare = new bool[w * d]; var earth = new bool[w * d]; var soft = new bool[w * d];
                var mine = new HashSet<MeshRenderer>(field);
                foreach (var r in all)
                {
                    if (mine.Contains(r) || !Shown(r, field[0]) || !r.bounds.Intersects(b) && !Over(r.bounds, b)) continue;
                    var m = r.sharedMaterial;
                    if (!m || m.IsKeywordEnabled("_ALPHATEST_ON") || m.shader.name is "Wolf/Bent Grass" or "Wolf/Frost") continue;
                    var on = r.sharedMaterials;
                    Raster(r, b, w, d, (i, y, part) =>
                    {
                        if (y <= top[i] - .015f || y >= top[i] + .30f) return;
                        (on[Mathf.Min(part, on.Length - 1)] is { } s ? Earth(s) ? earth : Verge(s) ? soft : bare : bare)[i] = true;
                    });
                }
                float low = top.Where(y => y > float.MinValue).DefaultIfEmpty(0).Min(), high = Mathf.Max(top.Max(), low + .01f);
                var gap = Distance(bare.Select((x, i) => x || top[i] == float.MinValue).ToArray(), w, d);
                var verge = Distance(earth, w, d);
                var inside = Distance(earth.Select(x => !x).ToArray(), w, d);
                var into = Distance(soft.Select(x => !x).ToArray(), w, d);
                var pixels = new Color32[w * d];
                for (int i = 0; i < pixels.Length; i++)
                {
                    float open = Mathf.Min(gap[i], verge[i] + 1) * Step;
                    float grow = gap[i] * Step < .2f ? 0 : Mathf.Lerp(.30f, 1, Mathf.SmoothStep(0, 1, (open - .2f) / 3.2f));
                    if (soft[i]) grow *= Mathf.SmoothStep(1, 0, into[i] * Step / 1.5f);
                    if (earth[i]) grow = Mathf.Min(grow, Mathf.Max(0, .72f - .72f * inside[i] * Step / .95f));
                    if (field[0].name.StartsWith("Frozen")) grow *= .55f;
                    float y = top[i] == float.MinValue ? low : top[i];
                    pixels[i] = new Color32((byte)(grow * 255), (byte)((y - low) / (high - low) * 255), 0, 255);
                }
                string file = $"{Dir}/{level}_{made}.asset";
                var map = new Texture2D(w, d, TextureFormat.RG16, false, true) { wrapMode = TextureWrapMode.Clamp };
                map.SetPixels32(pixels); map.Apply(false, false);
                AssetDatabase.DeleteAsset(file); AssetDatabase.CreateAsset(map, file);
                if (field[0].name.StartsWith("Frozen"))
                    foreach (var r in field) r.sharedMaterial = FieldArt.Surface("grass_ground", new Color(.90f, .88f, .84f), .3f);
                var meadow = field[0].gameObject.AddComponent<Meadow>();
                meadow.Ground = map; meadow.Blades = blades;
                meadow.Area = new Vector4(b.min.x, b.min.z, b.size.x, b.size.z);
                meadow.Level = new Vector4(low, high - low, Dryness(level, field[0].name), field[0].name.StartsWith("Frozen") ? 0 : level.Contains("ashby") || level.Contains("cyneburh") ? .02f : .10f);
                if (earth.Any(x => x))
                {
                    var grass = new bool[w * d];
                    for (int i = 0; i < grass.Length; i++) grass[i] = top[i] > float.MinValue && !bare[i] && !earth[i] && !soft[i];
                    var from = Distance(grass, w, d);
                    var rim = new Texture2D(w, d, TextureFormat.R8, false, true) { wrapMode = TextureWrapMode.Clamp };
                    rim.SetPixels32(from.Select((x, i) => new Color32((byte)(earth[i] || grass[i] ? Mathf.Min(255, x * Step / 1.6f * 255) : 255), 0, 0, 255)).ToArray());
                    rim.Apply(false, false);
                    string edge = $"{Dir}/{level}_earth{(made == 0 ? "" : made)}.asset";
                    AssetDatabase.DeleteAsset(edge); AssetDatabase.CreateAsset(rim, edge);
                    meadow.Earth = rim; meadow.Turf = field[0].sharedMaterial.GetColor("_BaseColor");
                }
                Debug.Log($"[Meadow] {level}: {field.Count} stretch(es), {b.size.x:0} x {b.size.z:0} m, {100f * pixels.Count(p => p.r > 0) / pixels.Length:0}% grown, ground {low:0.00} to {high:0.00}");
                made++;
            }
            return made;
        }

        static bool Over(Bounds a, Bounds b) => a.min.x < b.max.x && a.max.x > b.min.x && a.min.z < b.max.z && a.max.z > b.min.z && a.min.y < b.max.y + .3f && a.max.y > b.min.y;

        // Hidden sets count only for turf that is hidden with them.
        static bool Shown(MeshRenderer r, MeshRenderer turf)
        {
            if (!r.enabled) return false;
            for (var t = r.transform; t; t = t.parent)
                if (!t.gameObject.activeSelf && !turf.transform.IsChildOf(t)) return false;
            return true;
        }

        static void Raster(MeshRenderer r, Bounds area, int w, int d, System.Action<int, float, int> mark)
        {
            var mesh = r.TryGetComponent(out MeshFilter f) ? f.sharedMesh : null;
            if (!mesh) return;
            var to = r.transform.localToWorldMatrix;
            var at = mesh.vertices;
            float sx = w / area.size.x, sz = d / area.size.z;
            for (int i = 0; i < at.Length; i++)
            {
                var p = to.MultiplyPoint3x4(at[i]);
                at[i] = new Vector3((p.x - area.min.x) * sx, p.y, (p.z - area.min.z) * sz);
            }
            for (int s = 0; s < mesh.subMeshCount; s++)
            {
                if (mesh.GetTopology(s) != MeshTopology.Triangles) continue;
                var tri = mesh.GetTriangles(s);
                for (int n = 0; n < tri.Length; n += 3)
                {
                    Vector3 a = at[tri[n]], b = at[tri[n + 1]], c = at[tri[n + 2]];
                    int x0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x)))), x1 = Mathf.Min(w - 1, Mathf.FloorToInt(Mathf.Max(a.x, Mathf.Max(b.x, c.x))));
                    int z0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.z, Mathf.Min(b.z, c.z)))), z1 = Mathf.Min(d - 1, Mathf.FloorToInt(Mathf.Max(a.z, Mathf.Max(b.z, c.z))));
                    float area2 = (b.x - a.x) * (c.z - a.z) - (b.z - a.z) * (c.x - a.x);
                    if (Mathf.Abs(area2) < 1e-3f)
                    {
                        // Edge-on or tiny: its corners are enough.
                        foreach (var p in new[] { a, b, c })
                            if (p.x >= 0 && p.x < w && p.z >= 0 && p.z < d) mark((int)p.x + (int)p.z * w, p.y, s);
                        continue;
                    }
                    for (int z = z0; z <= z1; z++)
                        for (int x = x0; x <= x1; x++)
                        {
                            float px = x + .5f, pz = z + .5f;
                            float u = ((px - a.x) * (c.z - a.z) - (pz - a.z) * (c.x - a.x)) / area2, v = ((b.x - a.x) * (pz - a.z) - (b.z - a.z) * (px - a.x)) / area2;
                            if (u < 0 || v < 0 || u + v > 1) continue;
                            mark(x + z * w, a.y + u * (b.y - a.y) + v * (c.y - a.y), s);
                        }
                }
            }
        }

        // Two sweeps: distance in cells to the nearest bare one, or to the map's edge.
        static float[] Distance(bool[] bare, int w, int d)
        {
            var g = new float[bare.Length];
            for (int i = 0; i < g.Length; i++) g[i] = bare[i] ? 0 : 1e6f;
            float At(int x, int z) => x < 0 || z < 0 || x >= w || z >= d ? 1e6f : g[x + z * w];
            for (int pass = 0; pass < 2; pass++)
                for (int k = 0; k < g.Length; k++)
                {
                    int i = pass == 0 ? k : g.Length - 1 - k, x = i % w, z = i / w, s = pass == 0 ? -1 : 1;
                    g[i] = Mathf.Min(g[i], Mathf.Min(Mathf.Min(At(x + s, z), At(x, z + s)) + 1, Mathf.Min(At(x + s, z + s), At(x - s, z + s)) + 1.414f));
                }
            return g;
        }
    }
}
