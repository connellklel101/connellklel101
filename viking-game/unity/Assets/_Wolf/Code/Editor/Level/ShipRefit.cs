using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Wolf.EditorTools
{
    /// <summary>
    /// Puts the Sea-Wolf's current parts on every ship already standing in a built scene, so no level has to be
    /// rebuilt when the model changes: materials by part, painted shields for the old boards, rope for the stays.
    /// </summary>
    static class ShipRefit
    {
        [MenuItem("Wolf/Art/Refit every ship")]
        public static void Batch()
        {
            LevelDetail.RigShip(null);
            foreach (string path in EditorBuildSettings.scenes.Select(s => s.path).Where(p => !p.Contains("/Frontend/")))
            {
                if (!System.IO.File.ReadAllText(path).Contains("m_Name: Clinker")) continue;
                var scene = EditorSceneManager.OpenScene(path);
                int parts = 0, ships = 0;
                var all = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<MeshFilter>(true)).ToArray();
                foreach (var f in all)
                {
                    if (!f || !f.TryGetComponent(out MeshRenderer r)) continue;
                    var fit = HouseFinish.ShipMaterials(f.name, r.sharedMaterials);
                    if (fit == null || f.sharedMesh.subMeshCount != fit.Length) continue;
                    r.sharedMaterials = fit;
                    parts++;
                }
                foreach (var hull in all.Where(f => f && f.name == "Clinker").Select(f => f.transform.parent).Distinct())
                {
                    // A person's face is chosen by their place in the scene tree, so each new shield takes an old one's place.
                    var old = hull.Cast<Transform>().Where(t => t.name == "Round shield").ToArray();
                    var places = old.Select(t => t.GetSiblingIndex()).ToArray();
                    foreach (var t in old) Object.DestroyImmediate(t.gameObject);
                    if (!hull.Find("SeaShield"))
                    {
                        HouseFinish.ShipShields(hull);
                        var made = hull.Cast<Transform>().Where(t => t.name == "SeaShield").ToArray();
                        for (int i = 0; i < places.Length && i < made.Length; i++) made[i].SetSiblingIndex(places[i]);
                    }
                    // Moored in line, a ship's length and a little apart.
                    if (hull.name.StartsWith("Ouse ship "))
                        hull.position = new Vector3(hull.position.x, hull.position.y, -20.4f + 16.4f * (hull.name[^1] - '0'));
                    var sail = hull.Find("Passage");
                    if (sail) TitleSea.Billow(sail.GetComponent<MeshFilter>());
                    ships++;
                }
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                Debug.Log($"[Ship] {scene.name}: {ships} ship(s), {parts} part(s) refitted");
            }
            AssetDatabase.SaveAssets();
        }
    }
}
