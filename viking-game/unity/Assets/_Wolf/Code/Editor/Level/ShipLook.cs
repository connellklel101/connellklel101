using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Wolf.EditorTools
{
    /// <summary>Stills of every ship in every level, to judge a refit without playing to each one: Logs/ShipLook.</summary>
    static class ShipLook
    {
        [MenuItem("Wolf/Art/Picture every ship")]
        public static void Batch()
        {
            Directory.CreateDirectory("Logs/ShipLook");
            foreach (string path in EditorBuildSettings.scenes.Select(s => s.path).Where(p => !p.Contains("/Frontend/")))
            {
                if (!File.ReadAllText(path).Contains("m_Name: Clinker")) continue;
                var scene = EditorSceneManager.OpenScene(path);
                int n = 0;
                foreach (var hull in scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<MeshFilter>(true)).Where(f => f.name == "Clinker").Select(f => f.transform.parent).ToArray())
                {
                    for (var t = hull; t; t = t.parent) t.gameObject.SetActive(true);
                    var lens = new GameObject("Look", typeof(Camera)).GetComponent<Camera>();
                    lens.fieldOfView = 42;
                    lens.farClipPlane = 400;
                    for (int side = 0; side < 2; side++)
                    {
                        lens.transform.position = hull.TransformPoint(side == 0 ? new Vector3(8.5f, 3.4f, 11f) : new Vector3(-9f, 4f, -10f));
                        lens.transform.LookAt(hull.TransformPoint(0, 1.6f, side == 0 ? 1f : -1f));
                        Take(lens, $"Logs/ShipLook/{scene.name}_{n}_{side}.png");
                    }
                    Object.DestroyImmediate(lens.gameObject);
                    n++;
                }
            }
        }

        /// <summary>The sky at each hour the story uses, toward the light and away from it: Logs/SkyLook.</summary>
        [MenuItem("Wolf/Art/Picture the sky")]
        public static void Sky()
        {
            Directory.CreateDirectory("Logs/SkyLook");
            EditorSceneManager.OpenScene(EditorBuildSettings.scenes.Select(s => s.path).First(p => p.Contains("jorvik")));
            var sun = Object.FindObjectsByType<Light>().First(l => l.type == LightType.Directional);
            var hours = new (string Name, Vector2 Turn, Color Light, float Power, Color Mist)[] {
                ("day", new(38, -43), new(1, .91f, .76f), 1.21f, new(.65f, .73f, .79f)),
                ("dawn", new(11, 83), new(1, .65f, .4f), .64f, new(.74f, .58f, .44f)),
                ("winter", new(27, -41), new(.86f, .89f, .95f), 1f, new(.7f, .76f, .82f)),
                ("night", new(23, -43), new(.49f, .61f, 1), .21f, new(.05f, .09f, .16f)) };
            var lens = new GameObject("Look", typeof(Camera)).GetComponent<Camera>();
            lens.fieldOfView = 58;
            lens.Render();   // the first frame has no ambient light yet
            foreach (var hour in hours)
            {
                sun.transform.rotation = Quaternion.Euler(hour.Turn.x, hour.Turn.y, 0);
                (sun.color, sun.intensity, RenderSettings.fogColor) = (hour.Light, hour.Power, hour.Mist);
                for (int side = 0; side < 3; side++)
                {
                    lens.transform.position = new Vector3(side == 2 ? 48 : 26, side == 2 ? 2.2f : 1.7f, -30);
                    float to = hour.Turn.y + 180 + (side == 1 ? 165 : 0);
                    lens.transform.rotation = Quaternion.Euler(side == 2 ? 8 : -16, side == 2 ? -20 : to, 0);
                    Take(lens, $"Logs/SkyLook/{hour.Name}_{side}.png");
                }
            }
        }

        /// <summary>The open turf of every level at head height, four ways: Logs/MeadowLook.</summary>
        [MenuItem("Wolf/Art/Picture the meadows")]
        public static void Meadows()
        {
            Directory.CreateDirectory("Logs/MeadowLook");
            foreach (string path in EditorBuildSettings.scenes.Select(s => s.path).Where(p => !p.Contains("/Frontend/")))
            {
                if (!File.ReadAllText(path).Contains("Wolf.Gameplay::Wolf.World.Meadow")) continue;
                var scene = EditorSceneManager.OpenScene(path);
                var lens = new GameObject("Look", typeof(Camera)).GetComponent<Camera>();
                lens.fieldOfView = 55; lens.nearClipPlane = .1f;
                foreach (var field in Object.FindObjectsByType<World.Meadow>(FindObjectsInactive.Include).Select((m, n) => (m, n)))
                {
                    for (var t = field.m.transform; t; t = t.parent) t.gameObject.SetActive(true);
                    var map = field.m.Ground; var px = map.GetPixels32();
                    // Stand beside a path, where a player would, nearest the middle of the map.
                    var spots = Enumerable.Range(0, px.Length).Where(i => px[i].r > 90 && px[i].r < 150)
                        .OrderBy(i => Mathf.Abs(i % map.width - map.width * .5f) + Mathf.Abs(i / map.width - map.height * .5f)).Take(1);
                    foreach (int i in spots)
                    {
                        var at = new Vector3(field.m.Area.x + (i % map.width + .5f) / map.width * field.m.Area.z, field.m.Level.x + px[i].g / 255f * field.m.Level.y + 1.65f,
                            field.m.Area.y + (i / map.width + .5f) / map.height * field.m.Area.w);
                        lens.transform.position = at;
                        lens.Render();
                        for (int turn = 0; turn < 3; turn++)
                        {
                            lens.transform.rotation = Quaternion.Euler(12, turn * 120 + 20, 0);
                            Take(lens, $"Logs/MeadowLook/{scene.name}_{field.n}_{turn}.png");
                        }
                    }
                }
            }
        }

        /// <summary>Faces of a level's people, lit from the front, the side and behind: Logs/PeopleLook.</summary>
        public static void People()
        {
            Directory.CreateDirectory("Logs/PeopleLook");
            var scene = EditorSceneManager.OpenScene(EditorBuildSettings.scenes.First(s => s.path.Contains("spring")).path);
            var lens = new GameObject("Look", typeof(Camera)).GetComponent<Camera>();
            lens.fieldOfView = 24; lens.nearClipPlane = .05f;
            lens.Render();
            var sun = Object.FindObjectsByType<Light>().First(l => l.type == LightType.Directional);
            int n = 0;
            foreach (var person in Object.FindObjectsByType<Player.UlfrPose>().GroupBy(p => p.GetComponentInChildren<SkinnedMeshRenderer>()?.sharedMesh).Where(g => g.Key).Select(g => g.First()).Take(6))
            {
                var head = person.GetComponentsInChildren<Transform>().FirstOrDefault(t => t.name.EndsWith("Head"));
                if (!head) continue;
                person.transform.position = new Vector3(-30, 60, 100);
                var at = head.position + Vector3.up * .06f;
                var way = person.transform.forward;
                lens.transform.position = at + Quaternion.Euler(0, 24, 0) * way * 1.7f;
                lens.transform.LookAt(at - Vector3.up * .10f);
                for (int k = 0; k < 3; k++)
                {
                    sun.transform.rotation = Quaternion.LookRotation(-(Quaternion.Euler(0, k * 80 - 20, 0) * way) + Vector3.down * .6f);
                    Take(lens, $"Logs/PeopleLook/{n}_{k}.png");
                }
                n++;
                person.gameObject.SetActive(false);
            }
        }

        /// <summary>Each named level from its own camera, turned about: Logs/LevelLook.</summary>
        public static void Views(params string[] levels)
        {
            Directory.CreateDirectory("Logs/LevelLook");
            foreach (string path in EditorBuildSettings.scenes.Select(s => s.path).Where(p => levels.Length == 0 || levels.Any(p.Contains)))
            {
                var scene = EditorSceneManager.OpenScene(path);
                var eye = Camera.main ? Camera.main.transform : null;
                if (!eye) continue;
                var lens = new GameObject("Look", typeof(Camera)).GetComponent<Camera>();
                lens.fieldOfView = 55; lens.nearClipPlane = .1f;
                lens.transform.SetPositionAndRotation(eye.position, eye.rotation);
                lens.Render();
                for (int turn = 0; turn < 4; turn++)
                {
                    lens.transform.rotation = Quaternion.Euler(10, eye.eulerAngles.y + turn * 90, 0);
                    Take(lens, $"Logs/LevelLook/{scene.name}_{turn}.png");
                }
            }
        }

        public static void Openings() => Views("sigtrygg", "cyneburh", "jorvik");

        /// <summary>Where trodden earth meets turf, at eye height, in every level that has both: Logs/EdgeLook.</summary>
        public static void Edges()
        {
            Directory.CreateDirectory("Logs/EdgeLook");
            foreach (string path in EditorBuildSettings.scenes.Select(s => s.path))
            {
                var scene = EditorSceneManager.OpenScene(path);
                var field = Object.FindObjectsByType<World.Meadow>().FirstOrDefault(m => m.Earth);
                if (!field) continue;
                var lens = new GameObject("Look", typeof(Camera)).GetComponent<Camera>();
                lens.fieldOfView = 55; lens.nearClipPlane = .1f; lens.Render();
                var map = field.Earth.GetPixels32();
                int w = field.Earth.width, d = field.Earth.height;
                var rim = Enumerable.Range(0, map.Length).Where(i => map[i].r is > 25 and < 60 && i % w > 20 && i % w < w - 20).ToArray();
                for (int n = 0; n < 3 && rim.Length > 0; n++)
                {
                    int i = rim[rim.Length * (n * 2 + 1) / 6];
                    var at = new Vector3(field.Area.x + (i % w + .5f) / w * field.Area.z, field.Level.x, field.Area.y + (i / w + .5f) / d * field.Area.w);
                    lens.transform.position = at + new Vector3(2.4f, 1.8f, -3.4f);
                    lens.transform.LookAt(at + Vector3.up * .2f);
                    Take(lens, $"Logs/EdgeLook/{scene.name}_{n}.png");
                }
            }
        }

        // Primitives still standing in for something.
        public static void Prims()
        {
            Directory.CreateDirectory("Logs/PrimLook");
            foreach (var (level, name) in new[] { ("stream", "Rock"), ("ashby", "River"), ("spring", "Mooring"), ("jorvik", "Mooring") })
            {
                var path = EditorBuildSettings.scenes.First(s => s.path.Contains(level)).path;
                if (EditorSceneManager.GetActiveScene().path != path) EditorSceneManager.OpenScene(path);
                var it = Object.FindObjectsByType<MeshRenderer>().Where(r => r.name.StartsWith(name) && r.enabled).OrderBy(r => r.transform.GetSiblingIndex()).ToArray();
                Debug.Log($"[Prim] {level} {name} {it.Length} {(it.Length > 0 ? it[0].bounds.ToString() + it[0].transform.parent?.name + " " + it[0].sharedMaterial.name : "")}");
                if (it.Length == 0) continue;
                var lens = GameObject.Find("Look")?.GetComponent<Camera>() ?? new GameObject("Look", typeof(Camera)).GetComponent<Camera>();
                lens.fieldOfView = 55; lens.nearClipPlane = .1f; lens.Render();
                var b = it[it.Length / 2].bounds;
                lens.transform.position = b.center + new Vector3(-.7f, .45f, -1).normalized * Mathf.Max(2.5f, b.extents.magnitude * 2.6f);
                lens.transform.LookAt(b.center);
                Take(lens, $"Logs/PrimLook/{level}_{name}.png");
            }
        }

        internal static void Take(Camera lens, string file)
        {
            var rt = new RenderTexture(1280, 720, 24);
            lens.targetTexture = rt;
            lens.Render();
            RenderTexture.active = rt;
            var shot = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            shot.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            File.WriteAllBytes(file, shot.EncodeToPNG());
            RenderTexture.active = null;
        }
    }
}
