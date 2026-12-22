using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Wolf.World;
using V = UnityEngine.Vector3;

namespace Wolf.EditorTools
{
    /// <summary>Stills and counts of Cyneburh's hall and streets by day, dusk, night and winter: Logs/TownLook/[WOLF_TOWN_LOOK]_*.png.</summary>
    static class TownLook
    {
        const string Level = "Assets/_Wolf/Scenes/Levels/act1/L_cyneburh_883.unity";

        [MenuItem("Wolf/Art/Picture Cyneburh")]
        public static void Batch()
        {
            string tag = System.Environment.GetEnvironmentVariable("WOLF_TOWN_LOOK") ?? "town";
            string only = System.Environment.GetEnvironmentVariable("WOLF_TOWN_SHOTS") ?? "";
            Directory.CreateDirectory("Logs/TownLook");
            EditorSceneManager.OpenScene(Level);
            var town = Object.FindAnyObjectByType<Cyneburh>();
            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include)) l.enabled = true;
            var lens = new GameObject("Look", typeof(Camera)).GetComponent<Camera>();
            lens.nearClipPlane = .1f; lens.farClipPlane = 600;
            lens.Render();   // the first frame has no ambient light yet
            var shots = new (string Name, V Eye, V At, string Hours, float View)[] {
                ("hall_door", new(.8f, 2, 13.8f), new(0, 1.7f, 25), "day dusk night", 60),
                ("hall_side", new(-3.6f, 2.6f, 16), new(1.5f, 1.3f, 24), "day night", 60),
                ("hall_back", new(1, 1.9f, 26.2f), new(-.6f, 1.7f, 13), "day dusk", 60),
                ("hall_roof", new(2.4f, 1.6f, 16), new(-2, 7, 25), "day", 65),
                ("hall_wall", new(.5f, 1.7f, 18), new(-8, 1.9f, 21), "day night", 60),
                ("king", new(.45f, 1.72f, 23.55f), new(0, 1.5f, 25), "day night", 45),
                ("kingwide", new(-1.2f, 1.7f, 21.6f), new(.3f, 1.5f, 26), "night", 50),
                ("hall_out", new(3, 2.2f, -7), new(0, 4, 14), "day dusk night winter", 60),
                ("street", new(0, 1.8f, -128), new(4.5f, 2, -100), "day dusk night winter", 60),
                ("street2", new(1, 1.8f, -86), new(-9.5f, 1.9f, -101), "day winter", 60),
                ("house", new(5.4f, 1.7f, -119), new(10.8f, 1.7f, -112), "day dusk", 60),
                ("market", new(-3, 1.8f, -24), new(-16, 1.9f, -44), "day", 60),
                ("lane", new(16, 2, -26), new(4, 1.8f, -12), "day", 60),
                ("siege", new(370, 1.8f, -2), new(374, 2.1f, 30), "winter siege", 60),
                ("siege2", new(400, 1.8f, 30), new(389, 1.9f, 42), "winter", 60),
                ("siegehall", new(370, 2, 97), new(370, 3, 114), "winter", 60),
                ("west", new(209, 1.8f, 352), new(204, 1.8f, 366), "day", 60),
            };
            var sun = town.Sun;
            foreach (var s in shots)
            {
                if (only != "" && !only.Split(',').Any(s.Name.StartsWith)) continue;
                foreach (string hour in s.Hours.Split(' '))
                {
                    (float x, float y, Color light, Color mist) = hour switch
                    {
                        "dusk" => (23, -58, new Color(1, .59f, .29f), new Color(.53f, .31f, .21f)),
                        "night" => (23, -58, new Color(.32f, .46f, .79f), new Color(.045f, .075f, .14f)),
                        "siege" => (22, -47, new Color(.42f, .3f, .3f), new Color(.17f, .085f, .06f)),
                        "winter" => (27, -41, new Color(.86f, .89f, .95f), new Color(.7f, .76f, .82f)),
                        _ => (39f, -37f, new Color(1, .92f, .82f), new Color(.6f, .7f, .78f)),
                    };
                    sun.transform.rotation = Quaternion.Euler(x, y, 0); sun.color = light; RenderSettings.fogColor = mist;
                    town.Winter.gameObject.SetActive(hour == "winter" && s.Eye.x < 100);
                    town.Siege.gameObject.SetActive(s.Eye.x > 340 && s.Eye.x < 460);
                    town.West.gameObject.SetActive(s.Eye.x > 150 && s.Eye.x < 300);
                    town.Household.gameObject.SetActive(hour == "night");
                    foreach (var p in Object.FindObjectsByType<ParticleSystem>()) p.Simulate(4, true, true);
                    lens.fieldOfView = s.View;
                    lens.transform.position = s.Eye; lens.transform.LookAt(s.At);
                    lens.Render();
                    ShipLook.Take(lens, $"Logs/TownLook/{tag}_{s.Name}_{hour}.png");
                }
                Count(lens, tag + " " + s.Name);
            }
        }

        /// <summary>Draws and triangles the camera's own pass submits: enabled renderers in the frustum, at the level of detail their distance picks.</summary>
        internal static void Count(Camera lens, string name)
        {
            var planes = GeometryUtility.CalculateFrustumPlanes(lens);
            var skip = Object.FindObjectsByType<LODGroup>().SelectMany(g => {
                var lods = g.GetLODs();
                float high = g.size * g.transform.lossyScale.x / (2 * V.Distance(lens.transform.position, g.transform.TransformPoint(g.localReferencePoint)) * Mathf.Tan(lens.fieldOfView * .5f * Mathf.Deg2Rad)) * QualitySettings.lodBias;
                int pick = System.Array.FindIndex(lods, l => high >= l.screenRelativeTransitionHeight);
                return lods.Where((l, i) => i != pick).SelectMany(l => l.renderers);
            }).Where(r => r).ToHashSet();
            long tris = 0; int draws = 0, lights = 0;
            foreach (var r in Object.FindObjectsByType<MeshRenderer>())
            {
                if (!r.enabled || skip.Contains(r) || !GeometryUtility.TestPlanesAABB(planes, r.bounds) || !r.TryGetComponent(out MeshFilter f) || !f.sharedMesh) continue;
                for (int i = 0; i < f.sharedMesh.subMeshCount; i++) { tris += f.sharedMesh.GetIndexCount(i) / 3; draws++; }
            }
            foreach (var l in Object.FindObjectsByType<Light>()) if (l.shadows != LightShadows.None && l.type != LightType.Directional && l.isActiveAndEnabled) lights++;
            Debug.Log($"[Town] {name}: {draws} draws, {tris / 1000f:0.0}k triangles, {lights} shadowed lamps");
        }
    }
}
