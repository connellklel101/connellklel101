using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Wolf.EditorTools
{
    /// <summary>Stills and counts of the trees, to judge a new wood without playing to it: Logs/TreeLook.</summary>
    static class TreeLook
    {
        static readonly string[] Kinds = { "Fira", "Firb", "Firc", "Summer", "Bare", "Stump0" };
        static readonly string[] Woods = { "spring", "cyneburh", "ashby", "sigtrygg" };
        const string Out = "Logs/TreeLook/";

        static long Triangles(Mesh m) => m ? Enumerable.Range(0, m.subMeshCount).Sum(i => m.GetIndexCount(i) / 3) : 0;
        static string Kind(Transform t)
        {
            for (; t; t = t.parent) if (Kinds.Contains(t.name)) return t.name;
            return null;
        }

        /// <summary>Each model's parts, and what every level draws from its own camera.</summary>
        public static void Census()
        {
            foreach (string id in Kinds.Concat(new[] { "Bough0", "Bough1", "Bough2" }))
            {
                var model = AssetDatabase.LoadAssetAtPath<GameObject>(FieldArt.Folder + id + ".fbx");
                foreach (var r in model.GetComponentsInChildren<MeshRenderer>())
                {
                    var m = r.GetComponent<MeshFilter>().sharedMesh;
                    AssetDatabase.TryGetGUIDAndLocalFileIdentifier(m, out string _, out long file);
                    Debug.Log($"[Tree] {id} part {r.name} at {r.transform.localPosition} {r.transform.localEulerAngles} x{r.transform.localScale} mesh {m.name} {file} {m.bounds} v{m.vertexCount} lods {m.lodCount} " +
                        string.Join(",", r.sharedMaterials.Select((x, i) => x.name + ":" + (i < m.subMeshCount ? m.GetIndexCount(i) / 3 : 0))));
                }
            }
            foreach (string path in EditorBuildSettings.scenes.Select(s => s.path).Where(p => p.Contains("/Levels/")))
            {
                var scene = EditorSceneManager.OpenScene(path);
                var all = Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include);
                var woods = all.Where(r => Kind(r.transform) != null).ToArray();
                long Sum(IEnumerable<MeshRenderer> rs) => rs.Sum(r => Triangles(r.GetComponent<MeshFilter>()?.sharedMesh));
                Debug.Log($"[Tree] {scene.name}: all {Sum(all)}, trees {Sum(woods)} in {woods.Length} parts, casting {Sum(woods.Where(r => r.shadowCastingMode != ShadowCastingMode.Off))}; " +
                    string.Join(", ", woods.GroupBy(r => Kind(r.transform)).Select(g => g.Key + " " + g.Count() + " x" + g.Min(r => r.transform.lossyScale.y).ToString("0.00") + "-" + g.Max(r => r.transform.lossyScale.y).ToString("0.00"))) +
                    "; " + string.Join(" ", woods.SelectMany(r => r.sharedMaterials).Where(m => m).Select(m => m.name).Distinct()));
                var eye = Camera.main ? Camera.main.transform : null;
                if (!eye) continue;
                // UnityStats reads nothing in batch: the engine's own rule for a mesh level, worked here.
                // shortcut: walls and hills hide nothing in this sum, so it is the most a view can draw.
                var lens = Lens(55);
                float half = Mathf.Tan(27.5f * Mathf.Deg2Rad);
                long Level(MeshRenderer r)
                {
                    var m = r.GetComponent<MeshFilter>().sharedMesh;
                    var c = m.lodSelectionCurve;
                    float part = Vector3.Distance(eye.position, r.bounds.center) * half / r.bounds.extents.magnitude;
                    int level = Mathf.Clamp((int)(Mathf.Max(0, Mathf.Log(Mathf.Max(part, 1e-4f), 2)) * c.lodSlope + c.lodBias), 0, m.lodCount - 1);
                    return Enumerable.Range(0, m.subMeshCount).Sum(i => m.GetLod(i, level).indexCount / 3);
                }
                Debug.Log($"[Tree] {scene.name} from its camera: every tree at its level {woods.Sum(Level)}, " + string.Join(", ", Enumerable.Range(0, 4).Select(turn =>
                {
                    lens.transform.SetPositionAndRotation(eye.position, Quaternion.Euler(4, eye.eulerAngles.y + turn * 90, 0));
                    var planes = GeometryUtility.CalculateFrustumPlanes(lens);
                    var seen = woods.Where(r => GeometryUtility.TestPlanesAABB(planes, r.bounds)).ToArray();
                    return $"turn {turn} {seen.Sum(Level)} (" + string.Join(" ", seen.GroupBy(r => Kind(r.transform)).Select(g => g.Key + ":" + g.Count())) + ")";
                })));
            }
        }

        /// <summary>Every kind side by side on a green, by day, at dawn and under snow.</summary>
        [MenuItem("Wolf/Art/Picture the trees")]
        public static void Row()
        {
            FieldArt.Reset();
            FieldArt.DressTrees();
            foreach (bool winter in new[] { false, true })
            {
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
                RenderSettings.ambientMode = AmbientMode.Trilight;
                RenderSettings.ambientSkyColor = new(.52f, .60f, .70f);
                RenderSettings.ambientEquatorColor = new(.42f, .45f, .46f);
                RenderSettings.ambientGroundColor = winter ? new(.40f, .43f, .47f) : new(.17f, .18f, .12f);
                RenderSettings.fog = false;
                var sun = new GameObject("Sun").AddComponent<Light>();
                sun.type = LightType.Directional; sun.shadows = LightShadows.Soft;
                RenderSettings.sun = sun;
                var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
                floor.transform.localScale = Vector3.one * 12;
                var turf = new Material(AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder + (winter ? "snow_02_FFFFFF_39.mat" : "grass_ground_FFFFFF_35.mat")));
                turf.SetTextureScale("_BaseMap", Vector2.one * 40);
                floor.GetComponent<MeshRenderer>().sharedMaterial = turf;
                var row = winter ? new[] { "Bare", "Fira", "Firb", "Firc", "Bare" } : new[] { "Summer", "Fira", "Firb", "Firc", "Summer", "Bare" };
                for (int i = 0; i < row.Length; i++) FieldArt.Place(row[i], null, new Vector3(i * 6.5f, 0, i % 2 * 2), i * 67, row[i][0] == 'F' ? 1 : 1.7f, winter);
                FieldArt.Place("Stump0", null, new Vector3(3, 0, -3), 0, .9f, winter);
                var lens = Lens(40);
                lens.clearFlags = CameraClearFlags.SolidColor;
                lens.backgroundColor = new(.66f, .74f, .82f);
                var hours = winter
                    ? new (string, Vector2, Color, float)[] { ("winter", new(27, -41), new(.86f, .89f, .95f), 1f) }
                    : new (string, Vector2, Color, float)[] { ("day", new(38, -43), new(1, .91f, .76f), 1.21f), ("dawn", new(11, 160), new(1, .65f, .4f), .9f) };
                foreach (var (hour, turn, colour, power) in hours)
                {
                    sun.transform.rotation = Quaternion.Euler(turn.x, turn.y, 0);
                    (sun.color, sun.intensity) = (colour, power);
                    void From(string shot, Vector3 at, Vector3 to, float fov)
                    {
                        lens.fieldOfView = fov;
                        lens.transform.position = at; lens.transform.LookAt(to);
                        lens.Render();
                        Take(lens, Out + $"row_{hour}_{shot}.png");
                    }
                    float mid = (row.Length - 1) * 3.25f;
                    From("wide", new(mid, 1.7f, -30), new(mid, 4.2f, 0), 40);
                    From("far", new(mid, 3, -95), new(mid, 4, 0), 24);
                    for (int i = 0; i < row.Length - 1; i++)
                    {
                        if (winter && i == 3) continue;
                        From(row[i] + "_full", new(i * 6.5f + 2, 1.7f, -9.5f), new(i * 6.5f, 3.9f, i % 2 * 2), 52);
                        if (hour == "dawn") continue;
                        From(row[i] + "_near", new(i * 6.5f + 1.2f, 1.7f, i % 2 * 2 - 3.4f), new(i * 6.5f, 2.2f, i % 2 * 2), 50);
                        From(row[i] + "_foot", new(i * 6.5f + .7f, 1.1f, i % 2 * 2 - 1.9f), new(i * 6.5f, .5f, i % 2 * 2), 50);
                    }
                    if (!winter && hour == "day") From("Bare_full", new(5 * 6.5f + 2, 1.7f, -7.5f), new(5 * 6.5f, 3.9f, 2), 52);
                }
            }
        }

        /// <summary>The woods where they stand: near, middling and across the level.</summary>
        public static void Levels()
        {
            foreach (string path in EditorBuildSettings.scenes.Select(s => s.path).Where(p => Woods.Any(p.Contains)))
            {
                var scene = EditorSceneManager.OpenScene(path);
                var eye = Camera.main.transform;
                var lens = Lens(55);
                lens.transform.SetPositionAndRotation(eye.position, eye.rotation);
                lens.Render();   // the first frame has no ambient light yet
                for (int turn = 0; turn < 4; turn++)
                {
                    lens.transform.SetPositionAndRotation(eye.position, Quaternion.Euler(2, eye.eulerAngles.y + turn * 90, 0));
                    Take(lens, Out + $"{scene.name}_from_{turn}.png");
                }
                var trees = Object.FindObjectsByType<LODGroup>().Where(t => Kinds.Take(5).Contains(t.name)).ToArray();
                foreach (var kind in trees.GroupBy(t => t.name))
                {
                    // Where most of its neighbours are: a wood and not a lone tree.
                    var tree = kind.OrderByDescending(t => trees.Count(o => (o.transform.position - t.transform.position).sqrMagnitude < 200))
                        .ThenBy(t => t.transform.position.x).ThenBy(t => t.transform.position.z).First();
                    var box = tree.GetComponentsInChildren<Renderer>().Select(r => r.bounds).Aggregate((a, b) => { a.Encapsulate(b); return a; });
                    var foot = tree.transform.position;
                    var back = eye.position - foot; back.y = 0; back = Quaternion.Euler(0, 25, 0) * back.normalized;
                    foreach (var (shot, far) in new[] { ("near", 5f), ("mid", 22f) })
                    {
                        lens.transform.position = foot + back * far + Vector3.up * 1.75f;
                        lens.transform.LookAt(foot + Vector3.up * (shot == "near" ? 2.6f : box.size.y * .45f));
                        Take(lens, Out + $"{scene.name}_{kind.Key}_{shot}.png");
                    }
                }
                if (!path.Contains("spring")) continue;
                var sun = Object.FindObjectsByType<Light>().First(l => l.type == LightType.Directional);
                sun.transform.rotation = Quaternion.Euler(11, eye.eulerAngles.y + 150, 0);
                (sun.color, sun.intensity, RenderSettings.fogColor) = (new(1, .65f, .4f), .64f, new(.74f, .58f, .44f));
                lens.transform.SetPositionAndRotation(eye.position, Quaternion.Euler(0, eye.eulerAngles.y, 0));
                Take(lens, Out + $"{scene.name}_dawn.png");
            }
        }

        static Camera Lens(float fov)
        {
            var lens = new GameObject("Look", typeof(Camera)).GetComponent<Camera>();
            lens.fieldOfView = fov; lens.nearClipPlane = .1f; lens.farClipPlane = 900;
            return lens;
        }

        static void Take(Camera lens, string file)
        {
            var rt = RenderTexture.GetTemporary(1600, 900, 24);
            lens.targetTexture = rt;
            lens.Render();
            RenderTexture.active = rt;
            var shot = new Texture2D(1600, 900, TextureFormat.RGB24, false);
            shot.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0);
            if (file != null)
            {
                Directory.CreateDirectory(Out);
                File.WriteAllBytes(file, shot.EncodeToPNG());
            }
            RenderTexture.active = null;
            lens.targetTexture = null;
            RenderTexture.ReleaseTemporary(rt);
            Object.DestroyImmediate(shot);
        }
    }
}
