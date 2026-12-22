using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using V = UnityEngine.Vector3;

namespace Wolf.EditorTools
{
    /// <summary>
    /// Real things in place of the last plain shapes: campfires and tents at the ship's night camp, rocks to cross the
    /// Mercian stream by. The old shapes stay where they are, unseen, for whatever counts on them. Safe to run twice.
    /// </summary>
    static class CampRefit
    {
        [MenuItem("Wolf/Art/Refit the camp and the stream")]
        public static void Batch()
        {
            string Level(string part) => EditorBuildSettings.scenes.First(s => s.path.Contains(part)).path;
            var scene = EditorSceneManager.OpenScene(Level("L_longship_875"));
            var all = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include);
            Fires(all.Where(t => t.name == "Hearth" && t.Find("Stones")).OrderBy(t => t.position.z).ToArray());
            Tents(all.Where(t => t.name == "Shelter").OrderBy(t => t.position.z).ToArray());
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);

            scene = EditorSceneManager.OpenScene(Level("L_stream_875"));
            int n = 0;
            var rocks = Enumerable.Range(0, 3).Select(i => AssetDatabase.LoadAssetAtPath<GameObject>(FieldArt.Folder + "Stone" + i + ".fbx").GetComponentInChildren<MeshFilter>().sharedMesh).ToArray();
            var wet = FieldArt.Surface("mossy_rock", new Color(.62f, .60f, .55f), .52f);
            foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include).Where(r => r.name == "Stone" && r.GetComponent<MeshFilter>().sharedMesh.name == "Sphere"))
            {
                // Sit the rock in the ball's own box, its flattest side up.
                var mesh = rocks[n % 3];
                var size = mesh.bounds.size;
                var rock = Under(r.transform, "Rock");
                rock.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
                rock.gameObject.AddComponent<MeshRenderer>().sharedMaterial = wet;
                var turn = Quaternion.Euler(0, n * 137.5f, 0);
                rock.localScale = new V(1.25f / size.x, 1.15f / size.y, 1.25f / size.z);
                rock.localPosition = turn * -V.Scale(mesh.bounds.center, rock.localScale);
                rock.localRotation = turn;
                r.enabled = false;
                n++;
            }
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log($"[Camp] {n} rocks in the stream");
        }

        /// <summary>Poles for the watch-willow's steps, which hung in the air, and hessian over the white grain sacks.</summary>
        [MenuItem("Wolf/Art/Refit the willow and the sacks")]
        public static void Willow()
        {
            var scene = EditorSceneManager.OpenScene(EditorBuildSettings.scenes.First(s => s.path.Contains("L_cyneburh_883")).path);
            var tree = Object.FindObjectsByType<LODGroup>(FindObjectsInactive.Include).Select(l => l.transform)
                .OrderBy(t => (t.position - new V(612, t.position.y, 1109)).sqrMagnitude).First();
            Debug.Log($"[Camp] willow {tree.name} at {tree.position}");
            var poles = Under(tree, "Ladder poles");
            poles.SetPositionAndRotation(new V(612, 0, 1108), Quaternion.identity);
            poles.localScale = V.one / tree.lossyScale.x;
            var bark = FieldArt.Surface("knotted_pine_bark", new Color(.47f, .38f, .31f), .25f);
            foreach (int side in new[] { -1, 1 })
            {
                var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder).transform;
                Object.DestroyImmediate(pole.GetComponent<Collider>());
                pole.name = "Pole";
                pole.SetParent(poles, false);
                pole.localPosition = new V(side * .6f, 2.85f, 0);
                pole.localRotation = Quaternion.Euler(0, side * 40, side * 1.2f);
                pole.localScale = new V(.17f, 3.05f, .17f);
                pole.GetComponent<MeshRenderer>().sharedMaterial = bark;
            }
            if (GameObject.Find("Hessian sacks") is { } old) Object.DestroyImmediate(old);
            var cloth = FieldArt.Surface("poly_wool_herringbone", new Color(1, .84f, .60f), .12f);
            var cord = FieldArt.Surface("knotted_pine_bark", new Color(.47f, .38f, .31f), .25f);
            var sacks = new Carving();
            for (int j = 0; j < 8; j++)
            {
                var foot = new V(227 + j % 3 * .63f, 0, 1098 + j / 3 * .68f);
                int n = j;
                sacks.Surface(cloth, 28, 22, (a, t) =>
                {
                    // Full at the foot, slumped to one side, gathered at the cord, the mouth flared above it.
                    float y = t < .8f ? .93f * t / .8f : .93f + .14f * (t - .8f) / .2f;
                    float r = t < .8f ? Mathf.Lerp(.39f, .14f, Mathf.Pow(Mathf.Clamp01((t - .45f) / .35f), 1.9f)) : Mathf.Lerp(.14f, .25f, (t - .8f) / .2f);
                    r *= Mathf.Lerp(.86f, 1, Mathf.Min(1, t * 9));
                    float fold = Mathf.Clamp01((t - .5f) / .3f);
                    r *= 1 + (.012f + .07f * fold) * Mathf.Sin(a * 9 + n * 2) + .035f * Mathf.Sin(a * 3 + n + y * 5);
                    return foot + new V(Mathf.Cos(a) * r + .015f * Mathf.Sin(n * 2.4f) * t, y, Mathf.Sin(a) * r * .94f + .015f * Mathf.Cos(n * 1.7f) * t);
                });
                var neck = foot + new V(.012f * Mathf.Sin(n * 2.4f), .91f, .012f * Mathf.Cos(n * 1.7f));
                for (int k = 0; k < 3; k++) sacks.Tube(cord, neck + V.up * (k * .016f), neck + V.up * (k * .016f + .014f), .158f, .158f, 12);
            }
            sacks.Save("Hessian sacks");
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        static Transform Under(Transform parent, string name)
        {
            if (parent.Find(name) is { } old) Object.DestroyImmediate(old.gameObject);
            return SandboxKit.Group(name, parent);
        }

        static void Fires(Transform[] hearths)
        {
            var dice = new System.Random(875);
            float R(float a, float b) => Mathf.Lerp(a, b, (float)dice.NextDouble());
            var charred = FieldArt.Surface("knotted_pine_bark", new Color(.24f, .17f, .13f), .13f);
            var log = FieldArt.Surface("knotted_pine_bark", new Color(.62f, .50f, .40f), .2f);
            var ash = FieldArt.Surface("mossy_rock", new Color(.33f, .31f, .28f), .11f);
            var coal = AssetDatabase.LoadAssetAtPath<Material>(SandboxKit.MaterialDir + "/M_Coals.mat");
            foreach (var hearth in hearths)
            {
                foreach (var r in hearth.GetComponentsInChildren<MeshRenderer>(true).Where(r => r.name is "Stones" or "Flame")) r.enabled = false;
                var fire = Under(hearth, "Campfire");
                for (int i = 0; i < 12; i++)
                {
                    float a = i * Mathf.PI / 6 + R(-.1f, .1f), out_ = R(.60f, .67f);
                    FieldArt.Place("Stone" + i % 3, fire, new V(Mathf.Cos(a) * out_, -.03f, Mathf.Sin(a) * out_), R(0, 360), R(.17f, .25f));
                }
                var bed = new Carving();
                bed.Oval(ash, V.up * .012f, .56f, .05f, .56f, 14);
                for (int i = 0; i < 26; i++)
                {
                    float a = R(0, 6.28f), d = .40f * Mathf.Sqrt(R(0, 1));
                    var p = new V(Mathf.Cos(a) * d, .03f, Mathf.Sin(a) * d);
                    bed.Tube(i % 3 == 0 ? charred : coal, p, p + new V(R(-.03f, .03f), R(.04f, .09f), R(-.03f, .03f)), .06f, .035f, 6);
                }
                for (int i = 0; i < 6; i++)
                {
                    // Butts out, tips together over the coals.
                    float a = i * 1.047f + R(-.2f, .2f), reach = R(.40f, .52f);
                    var butt = new V(Mathf.Cos(a) * reach, .06f, Mathf.Sin(a) * reach);
                    var tip = new V(-Mathf.Cos(a) * .05f, R(.32f, .44f), -Mathf.Sin(a) * .05f);
                    var mid = V.Lerp(butt, tip, .45f);
                    bed.Tube(log, butt, mid, .055f, .05f, 9); bed.Tube(charred, mid, tip, .05f, .03f, 9);
                }
                bed.Save("Campfire " + System.Array.IndexOf(hearths, hearth), fire);
                LevelDetail.FireMotion(LevelDetail.Flame(V.up * .20f, .40f, .40f, .95f, fire));
            }
            Debug.Log($"[Camp] {hearths.Length} campfires");
        }

        static void Tents(Transform[] shelters)
        {
            const string oak = "medieval_wood_C79C75_24", dark = "knotted_pine_bark_3D2B21_13", iron = "shield_iron_52524F_37", linen = "poly_wool_herringbone_F7E6B5_21", rope = "brown_leather_C4A67A_42";
            string[] cloth = { "poly_wool_herringbone_702921_19", "poly_wool_herringbone_BAA375_15", "poly_wool_herringbone_1F2E52_21" };
            for (int i = 0; i < shelters.Length; i++)
            {
                foreach (var r in shelters[i].GetComponentsInChildren<MeshRenderer>(true).Where(r => r.name == "Canvas")) r.enabled = false;
                if (shelters[i].Find("Pavilion") is { } old) Object.DestroyImmediate(old.gameObject);
                var tent = HouseFinish.Place(shelters[i], "Pavilion", V.zero, oak, dark, iron, cloth[i % 3], linen, rope);
                tent.localRotation = Quaternion.Euler(0, 90 + (i % 2 == 0 ? 5 : -4), 0);
            }
            Debug.Log($"[Camp] {shelters.Length} tents");
        }
    }
}
