using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using V = UnityEngine.Vector3;

namespace Wolf.EditorTools
{
    /// <summary>
    /// Stills and counts of the halls and farms outside the king's town: Logs/HallLook/[WOLF_HALL_LOOK]_*.png. WOLF_HALL_LEVELS
    /// picks levels (part of the name), WOLF_HALL_SHOTS single shots, and WOLF_HALL_DUMP=1 lists what stands there instead.
    /// </summary>
    static class HallLook
    {
        internal const string Levels = "Assets/_Wolf/Scenes/Levels/act1/L_";

        static readonly (string Level, string Name, V Eye, V At, string Hours)[] Shots =
        {
            ("haldwick_867", "hall", new(1.2f, 1.7f, -17), new(-.5f, 2.2f, 8), "set"),
            ("haldwick_867", "dais", new(-.6f, 1.7f, 7), new(-.3f, 2.1f, 19), "set"),
            ("haldwick_867", "side", new(2.2f, 1.6f, 9), new(-7, 2.2f, 0), "set"),
            ("haldwick_867", "roof", new(0, 1.6f, -8), new(1, 7, 4), "set"),
            ("haldwick_867", "back", new(1, 1.9f, 15), new(0, 2.2f, -20), "set"),
            ("haldwick_867", "front", new(2.5f, 1.9f, -38), new(-1, 3.2f, -20), "set day"),
            ("haldwick_867", "yard_e", new(3, 1.9f, -47), new(20, 2, -30), "set day"),
            ("haldwick_867", "yard_w", new(-6, 1.9f, -46), new(-26, 2, -30), "set day"),
            ("haldwick_867", "gate", new(3, 1.9f, -49), new(-3, 2.4f, -65), "set day"),
            ("haldwick_867", "weave", new(-3, 1.9f, -48), new(-14, 1.8f, -58), "set day"),
            ("haldwick_867", "high", new(26, 14, -72), new(-4, 1, -28), "day"),
            ("sigtrygg_steading", "lane", new(0, 2, -120), new(3, 2.5f, -90), "set"),
            ("sigtrygg_steading", "yard", new(3, 2, -7), new(-1, 4, 17), "set night"),
            ("sigtrygg_steading", "hallwide", new(-14, 3, -9), new(3, 4, 17), "set"),
            ("sigtrygg_steading", "house", new(1, 1.8f, -106), new(13, 2, -95), "set"),
            ("sigtrygg_steading", "inside", new(1.5f, 1.8f, 2), new(-1, 2.6f, 30), "set"),
            ("sigtrygg_steading", "back", new(-1.5f, 1.9f, 38), new(1, 2.6f, 5), "set"),
            ("spring_883", "hallwide", new(-14, 3, -9), new(3, 4, 17), "set day"),
            ("spring_883", "inside", new(1.5f, 1.8f, 2), new(-1, 2.6f, 30), "set"),
            ("first_raid_farmstead", "yard", new(1, 2, 2), new(-7, 2.6f, 16), "set day"),
            ("first_raid_farmstead", "byre", new(-2, 2, 6), new(9, 2.6f, 16), "set day"),
            ("first_raid_farmstead", "store", new(2, 2, 17), new(0, 2.4f, 29), "set day"),
            ("steading_871", "lane", new(0, 2, -130), new(12, 2.6f, -112), "set day"),
            ("steading_871", "hall", new(-6, 2, -5), new(2, 3.6f, 14), "set day"),
            ("steading_871", "croft", new(2, 1.8f, -99), new(9, 2.2f, -90), "set"),
            ("st_cuthred", "west", new(3, 2, 8), new(-1, 5, 30), "set day"),
            ("st_cuthred", "side", new(22, 5, 14), new(-1, 4.5f, 30), "day"),
            ("st_cuthred", "court", new(0, 2, 12), new(-9, 2.6f, 20), "set"),
            ("jorvik_883", "street", new(0, 2, -20), new(2, 2, 10), "set"),
            ("jorvik_883", "stall", new(11.5f, 1.9f, -19), new(18, 1.3f, -13.5f), "set"),
            ("sigtrygg_steading", "shed", new(-12, 2, -4), new(-21, 1.8f, 6), "set"),
        };

        [MenuItem("Wolf/Art/Picture the halls")]
        public static void Batch()
        {
            string Env(string key) => System.Environment.GetEnvironmentVariable(key) ?? "";
            string tag = Env("WOLF_HALL_LOOK"), only = Env("WOLF_HALL_SHOTS"), levels = Env("WOLF_HALL_LEVELS");
            Directory.CreateDirectory("Logs/HallLook");
            bool dump = Env("WOLF_HALL_DUMP") != "";
            var names = dump ? levels.Split(',') : Shots.Select(s => s.Level).Distinct().Where(l => levels == "" || levels.Split(',').Any(l.Contains)).ToArray();
            foreach (string level in names)
            {
                EditorSceneManager.OpenScene(Levels + level + ".unity");
                if (dump) { Dump(level); continue; }
                var sun = Object.FindObjectsByType<Light>().First(l => l.type == LightType.Directional);
                var lens = new GameObject("Look", typeof(Camera)).GetComponent<Camera>();
                lens.nearClipPlane = .1f; lens.farClipPlane = 600; lens.fieldOfView = 60;
                lens.Render();   // the first frame has no ambient light yet
                var (turn, colour, strength, fog, sky) = (sun.transform.rotation, sun.color, sun.intensity, RenderSettings.fogColor, RenderSettings.ambientIntensity);
                foreach (var s in Shots.Where(s => s.Level == level && (only == "" || only.Split(',').Any(s.Name.StartsWith))))
                {
                    foreach (string hour in s.Hours.Split(' '))
                    {
                        (sun.transform.rotation, sun.color, sun.intensity, RenderSettings.fogColor) = (turn, colour, strength, fog);
                        if (hour == "day") (sun.transform.rotation, sun.color, sun.intensity, RenderSettings.fogColor) = (Quaternion.Euler(39, -37, 0), new Color(1, .92f, .82f), 1.6f, new Color(.6f, .7f, .78f));
                        if (hour == "night") (sun.color, sun.intensity, RenderSettings.fogColor) = (new Color(.32f, .46f, .79f), .5f, new Color(.045f, .075f, .14f));
                        foreach (var p in Object.FindObjectsByType<ParticleSystem>()) p.Simulate(4, true, true);
                        lens.transform.position = s.Eye; lens.transform.LookAt(s.At);
                        lens.Render();
                        ShipLook.Take(lens, $"Logs/HallLook/{tag}_{level.Split('_')[0]}_{s.Name}_{hour}.png");
                    }
                    TownLook.Count(lens, $"{tag} {level} {s.Name}");
                }
            }
        }

        static void Dump(string level)
        {
            using var to = new StreamWriter($"Logs/HallLook/dump_{level}.txt");
            string Way(Transform t) => (t.parent ? Way(t.parent) + "/" : "") + t.name + "#" + t.GetSiblingIndex();
            string Box(Bounds b) => $"c {b.center.x:0.00} {b.center.y:0.00} {b.center.z:0.00} s {b.size.x:0.00} {b.size.y:0.00} {b.size.z:0.00}";
            foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include).OrderBy(r => Way(r.transform)))
            {
                var mesh = r.TryGetComponent(out MeshFilter f) ? f.sharedMesh : null;
                if (!mesh) continue;
                to.WriteLine($"{Way(r.transform)} | {Box(r.bounds)} | {mesh.name} {Enumerable.Range(0, mesh.subMeshCount).Sum(i => (long)mesh.GetIndexCount(i)) / 3} | {string.Join(",", r.sharedMaterials.Select(m => m ? m.name : "-"))} | {(r.enabled ? "" : "off ")}{(r.gameObject.activeInHierarchy ? "" : "asleep ")}{(r.GetComponent<Collider>() ? "solid" : "")}");
                if (mesh.name.EndsWith("Craft") && mesh.isReadable)
                    foreach (var g in TownPieces.Of(mesh, out _)) if (Mathf.Max(g.Box.size.x, g.Box.size.y, g.Box.size.z) > .8f) to.WriteLine($"    piece {r.sharedMaterials[g.Sub].name} | {Box(g.Box)} | {g.Tris}");
            }
            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include)) to.WriteLine($"light {Way(l.transform)} | {l.type} at {l.transform.position} i {l.intensity} r {l.range} {l.shadows}");
            foreach (var p in Object.FindObjectsByType<ParticleSystem>(FindObjectsInactive.Include)) to.WriteLine($"fire {Way(p.transform)} | {p.transform.position}");
        }
    }
}
