using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Wolf.World;
using V = UnityEngine.Vector3;

namespace Wolf.EditorTools
{
    /// <summary>
    /// Makes tables, casks, looms and hearths solid, and keeps snow and rain out from under the roofs. Run it after TownRefit
    /// and HallRefit, which make the tables anew. Safe to run again.
    /// </summary>
    static class SolidRefit
    {
        const string Levels = "Assets/_Wolf/Scenes/Levels/act1/", Mark = "Solid";
        static readonly string[] Things = { "FeastTable_LOD0", "Table_LOD0", "HallBoard", "JarlTable", "OakCask0", "Loom", "SmithStump", "Weighing trestle", "SpringChest" };
        /// Fires the story leads people through or sets by itself: the burning yard, the last stand, the siege, the fen's landings.
        static readonly string[] Open = { "Hazards", "LastStand", "Cyneburh under siege", "The burning landing", "Gull Reach fires" };
        static readonly string[] Weather = { "Flurries", "Winter flurries", "River snow", "Fen snow", "Mere snow", "Rain at the east gate" };

        [MenuItem("Wolf/Art/Make furniture solid and roofs tight")]
        public static void Batch()
        {
            foreach (string path in Directory.GetFiles(Levels, "*.unity").Select(p => p.Replace('\\', '/')))
            {
                var scene = EditorSceneManager.OpenScene(path);
                foreach (var old in Object.FindObjectsByType<BoxCollider>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(c => c.name == Mark).ToArray()) Object.DestroyImmediate(old.gameObject);
                Physics.SyncTransforms();
                int solid = 0;
                foreach (var f in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                {
                    if (!Things.Contains(f.name) || !f.sharedMesh || !f.GetComponent<MeshRenderer>().enabled) continue;
                    var b = f.sharedMesh.bounds;
                    solid += Box(f.transform, b.center, b.size * .94f);
                }
                foreach (var fire in Object.FindObjectsByType<ParticleSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                {
                    if (fire.name is not ("Fire" or "Flame") || fire.transform.position.y > .9f) continue;
                    string where = AnimationUtility.CalculateTransformPath(fire.transform, null);
                    if (Open.Any(where.Contains)) continue;
                    // The bed the flames stand in and its kerb of stones: too high to step on, too low to stand before a camera.
                    V size = V.Scale(fire.shape.scale, fire.transform.lossyScale);
                    if (Mathf.Max(size.x, size.y) > 4) continue;
                    float ground = fire.transform.position.y - .3f;
                    solid += Box(fire.transform, fire.transform.InverseTransformPoint(new V(fire.transform.position.x, ground + .3f, fire.transform.position.z)),
                        new V(size.x + .45f, size.y + .45f, .6f));
                }
                // The long hearths' kerbs are lower than a step, so people walked over them and through the fire.
                foreach (var kerb in Object.FindObjectsByType<BoxCollider>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(c => c.name == "Hearth" && c.bounds.size.y < .4f).ToArray())
                {
                    V tall = kerb.size;
                    float times = .95f / kerb.bounds.size.y;
                    tall.y *= times;
                    solid += Box(kerb.transform, kerb.center + V.up * (tall.y - kerb.size.y) / 2, tall);
                }
                int roofed = Tighten(scene);
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                Debug.Log($"[Solid] {scene.name}: {solid} things made solid, {roofed} roofs over weather");
            }
        }

        static int Box(Transform on, V middle, V size)
        {
            var at = on.TransformPoint(middle);
            var half = V.Scale(size, on.lossyScale) / 2;
            half = new V(Mathf.Abs(half.x), Mathf.Abs(half.y), Mathf.Abs(half.z));
            string where = AnimationUtility.CalculateTransformPath(on, null) + " " + at.ToString("F1") + " " + (half * 2).ToString("F1");
            var near = Physics.OverlapBox(at, half * .9f, on.rotation, ~0, QueryTriggerInteraction.Collide);
            var someone = near.FirstOrDefault(c => c is CharacterController || c.GetComponentInParent<ReachZone>());
            if (someone) { Debug.Log("[Solid] left open, " + someone.name + " is there: " + where); return 0; }
            var solid = new GameObject(Mark).transform;
            solid.SetParent(on, false);
            solid.localPosition = middle;
            var box = solid.gameObject.AddComponent<BoxCollider>();
            box.size = size;
            Debug.Log("[Solid] + " + where);
            return 1;
        }

        static int Tighten(UnityEngine.SceneManagement.Scene scene)
        {
            var roofs = new List<(Vector4 ground, Vector2 eaves)>();
            var plants = scene.GetRootGameObjects().FirstOrDefault(g => g.name == "Woodland");
            if (scene.name == "L_cyneburh_883")
                foreach (var s in TownRefit.Shelters(plants.transform))
                    if (s.Open || s.W > 15) roofs.Add((new Vector4(s.At.x, s.At.z, s.W / 2 + .35f, s.D / 2 + .35f), new Vector2(s.H, s.W > 15 ? .8f : .7f)));
            var hall = GameObject.Find("Halls/DaneHall");
            if (hall)
            {
                var b = hall.GetComponentInChildren<MeshRenderer>().bounds;
                roofs.Add((new Vector4(b.center.x, b.center.z, 6.6f, b.extents.z - .6f), new Vector2(3.8f, (b.max.y - 4.6f) / 6.6f)));
            }
            foreach (var ps in Object.FindObjectsByType<ParticleSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (!Weather.Contains(ps.name)) continue;
                V at = ps.transform.position, size = ps.shape.scale;
                // The wind carries a flake a few metres past the cloud.
                var under = roofs.Where(r => Mathf.Abs(r.ground.x - at.x) < size.x / 2 + r.ground.z + 6 && Mathf.Abs(r.ground.y - at.z) < size.y / 2 + r.ground.w + 6).ToArray();
                if (under.Length > Roofs.Most) throw new System.Exception(ps.name + " has more roofs than Drift.shader takes: " + under.Length);
                Debug.Log($"[Solid] {ps.name} {at:F0} {size:F0}: {under.Length} roofs");
                if (under.Length == 0) continue;
                if (!ps.TryGetComponent(out Roofs list)) list = ps.gameObject.AddComponent<Roofs>();
                list.Ground = under.Select(r => r.ground).ToArray();
                list.Eaves = under.Select(r => r.eaves).ToArray();
            }
            return roofs.Count;
        }
    }
}
