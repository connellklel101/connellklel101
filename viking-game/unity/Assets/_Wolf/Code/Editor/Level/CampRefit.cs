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
        /// The wolf on every standard sewn, not painted face by face (no scene changes).
        public static void Standards()
        {
            foreach (var guid in AssetDatabase.FindAssets("Flag_ t:Material", new[] { Surfaces.Dir }))
                LevelDetail.Embroider(AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guid)));
            AssetDatabase.SaveAssets();
        }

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

        static readonly V[] FenFires = { new(614, 0, 290), new(620, 0, 302), new(609, 0, 707), new(612, 0, 1137) };
        const float HallX = 370, HallZ = 110;   // the king's hall in the siege; a post stands 3.5 m either side

        /// The first block-outs in the fen and at the besieged hall: TownRefit leaves them out, Fen() below stands in for them.
        internal static bool Replaces(TownPieces.Piece p, string mat)
        {
            V c = p.Box.center;
            if (mat.StartsWith("knotted_pine_bark") || mat.StartsWith("medieval_wood") || mat.StartsWith("mossy_rock_BABDC4") || mat == "M_ScopTunic")
                foreach (var f in FenFires)
                    if (c.y > -.05f && c.y < 1.15f && Mathf.Abs(c.z - f.z) < 1 && c.x > f.x - 1 && c.x < f.x + 3.15f && p.Box.size.y < .6f) return true;
            return (mat.StartsWith("poly_wool") || mat == "M_Gold") && Mathf.Abs(Mathf.Abs(c.x - HallX) - 3.5f) < .8f && Mathf.Abs(c.z - HallZ) < .5f && c.y > 1.5f && c.y < 4.8f;
        }

        /// <summary>The fen's fires, wood stacks and warning bells, the log seats on Swanholm, and the wolf at the besieged hall's door. After TownRefit.</summary>
        [MenuItem("Wolf/Art/Refit the fen")]
        public static void Fen()
        {
            var scene = EditorSceneManager.OpenScene(EditorBuildSettings.scenes.First(s => s.path.Contains("L_cyneburh_883")).path);
            var all = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include);
            if (GameObject.Find("Fen dressing") is { } old) Object.DestroyImmediate(old);
            var root = SandboxKit.Group("Fen dressing", null);
            var pits = FenFires.Select((p, i) => { var t = SandboxKit.Group("Fen hearth " + i, root); t.position = p; return t; }).ToArray();
            Fires(pits, "Fen fire ", 1.25f, false);

            var bark = FieldArt.Surface("knotted_pine_bark", new Color(.62f, .52f, .44f), .2f);
            var cut = FieldArt.Surface("medieval_wood", new Color(.86f, .70f, .52f), .24f);
            var ring = FieldArt.Surface("medieval_wood", new Color(.50f, .36f, .24f), .24f);
            var stacks = new Carving();
            int n = 0;
            foreach (var f in FenFires)
                for (int row = 0; row < 3; row++)
                    for (int k = 0; k < 5 - row; k++, n++)
                    {
                        float half = .62f + .05f * Mathf.Sin(n * 2.1f), r = .125f + .018f * Mathf.Sin(n * 3.7f);
                        var mid = f + new V(2.5f + .05f * Mathf.Sin(n * 1.3f), .13f + row * .222f, -.75f + (k + row * .5f - 2) * .262f);
                        Log(stacks, bark, cut, ring, mid, half, r, n);
                    }
            stacks.Save("Fen wood stacks", root);

            var isle = all.First(t => t.name == "SwanholmIsle").GetComponent<MeshFilter>();
            var slots = isle.GetComponent<MeshRenderer>().sharedMaterials;
            var mesh = isle.sharedMesh;
            var pieces = TownPieces.Of(mesh, out var owner);
            var seats = new[] { (At: new V(800.3f, 0, 402.62f), Half: 1.25f), (At: new V(800, 0, 397.1f), Half: .62f) };
            for (int s = 0; s < owner.Length; s++)
            {
                if (!slots[s].name.StartsWith("knotted_pine_bark") && !slots[s].name.StartsWith("dark_wooden_planks")) continue;
                var tri = mesh.GetTriangles(s);
                mesh.SetTriangles(Enumerable.Range(0, owner[s].Length).Where(i =>
                {
                    V c = pieces[owner[s][i]].Box.center;
                    return !seats.Any(q => Mathf.Abs(c.x - q.At.x) < q.Half + .1f && Mathf.Abs(c.z - q.At.z) < .1f && c.y > .1f && c.y < .4f);
                }).SelectMany(i => new[] { tri[i * 3], tri[i * 3 + 1], tri[i * 3 + 2] }).ToArray(), s);
            }
            EditorUtility.SetDirty(mesh);
            var trunks = new Carving();
            for (int i = 0; i < 2; i++) Log(trunks, bark, cut, ring, seats[i].At + V.up * .235f, seats[i].Half, .245f, 40 + i);
            trunks.Save("Swanholm seats", root);

            var bronze = FieldArt.Surface("shield_iron", new Color(.62f, .43f, .22f), .47f);
            var iron = FieldArt.Surface("shield_iron", new Color(.30f, .29f, .28f), .38f);
            var rope = FieldArt.Surface("knotted_pine_bark", new Color(.78f, .66f, .48f), .16f);
            foreach (var mark in all.Where(t => t.name is "Fen marker 6" or "Fen marker 7" or "Fen marker 8"))
            {
                mark.GetComponent<MeshRenderer>().enabled = false;
                var bell = new Carving();
                V top = V.up * 2.42f;
                for (int i = 0; i < 3; i++)
                {
                    float a = i * 2.094f + .5f;
                    V foot = new V(Mathf.Cos(a) * 1.02f, 0, Mathf.Sin(a) * 1.02f), over = V.LerpUnclamped(foot, top, 1.09f);
                    bell.Tube(bark, foot, over, .072f, .05f, 10);
                }
                for (int i = 0; i < 6; i++) bell.Tube(rope, top + V.up * (i * .026f - .07f), top + V.up * (i * .026f - .046f), .12f - .006f * Mathf.Abs(i - 2.5f), .12f - .006f * Mathf.Abs(i - 2.5f), 14);
                bell.Tube(rope, V.up * 1.50f, top, .016f, .016f, 8);
                // Cast in one: crown loops, a round shoulder, a long waist, the lip flared and thick. Then the inside, going back up.
                Vector2[] side = { new(0, 1.42f), new(.10f, 1.415f), new(.185f, 1.385f), new(.232f, 1.32f), new(.25f, 1.22f), new(.262f, 1.21f), new(.262f, 1.19f), new(.255f, 1.18f), new(.272f, 1.0f), new(.30f, .84f),
                    new(.345f, .72f), new(.36f, .705f), new(.362f, .685f), new(.395f, .62f), new(.43f, .585f), new(.425f, .56f), new(.385f, .565f), new(.33f, .66f), new(.27f, .86f), new(.235f, 1.18f), new(.15f, 1.33f), new(0, 1.36f) };
                bell.Surface(bronze, 40, 84, (a, t) =>
                {
                    float at = t * (side.Length - 1); int i = Mathf.Min((int)at, side.Length - 2);
                    var q = Vector2.Lerp(side[i], side[i + 1], at - i);
                    return new V(Mathf.Cos(a) * q.x, q.y, Mathf.Sin(a) * q.x * -1);
                });
                foreach (float a in new[] { 0f, 1.571f })
                    for (int i = 0; i < 8; i++)
                    {
                        V Arc(float k) => new(Mathf.Cos(a) * .07f * Mathf.Cos(k * Mathf.PI / 8), 1.41f + .10f * Mathf.Sin(k * Mathf.PI / 8), Mathf.Sin(a) * .07f * Mathf.Cos(k * Mathf.PI / 8));
                        bell.Tube(bronze, Arc(i), Arc(i + 1), .017f, .017f, 8);
                    }
                bell.Tube(iron, V.up * 1.32f, V.up * .60f, .013f, .02f, 8);
                bell.Oval(iron, V.up * .56f, .055f, .07f, .055f, 12);
                bell.Rope(rope, V.up * .52f, new V(.10f, .16f, .05f), .012f, .02f);
                bell.Save("Fen bell", Under(mark, "Bell"));
            }

            foreach (int s in new[] { -1, 1 })
            {
                var stand = SandboxKit.Group("Hall standard", root);
                stand.position = new V(HallX + s * 3.5f, .62f, HallZ - .15f);
                stand.localScale = V.one * 1.15f;
                var gear = new Carving();
                V bar = new V(0, 3.61f, -.106f);
                gear.Tube(cut, bar - V.right * .68f, bar + V.right * .68f, .047f, .047f, 12);
                foreach (int e in new[] { -1, 1 })
                {
                    gear.Tube(bronze, bar + V.right * (e * .61f), bar + V.right * (e * .70f), .052f, .062f, 14);
                    gear.Tube(iron, new V(0, 3.86f, 0), bar + V.right * (e * .49f), .013f, .013f, 6);
                }
                for (int k = 0; k < 11; k++) gear.Tube(rope, bar + V.right * ((k - 5) * .099f - .019f), bar + V.right * ((k - 5) * .099f + .019f), .056f, .056f, 12);
                gear.Save("Hall standard gear", stand);
                var flag = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(FieldArt.Folder + "WolfStandard" + (s + 1) / 2 + ".fbx"), stand);
                flag.transform.localPosition = V.zero;
                var cloth = flag.GetComponentInChildren<MeshRenderer>();
                if (cloth.bounds.center.z > stand.position.z) flag.transform.Rotate(V.up, 180, Space.World);
                Material Dye(string id) => AssetDatabase.LoadAssetAtPath<Material>(Surfaces.Dir + "/Flag_poly_wool_herringbone_" + id + "_21.mat");
                cloth.sharedMaterials = cloth.sharedMaterials.Select(m => Dye(m.name switch { "Ochre" => "FAA636", "Linen" => "F7E6B5", _ => "8C1712" })).ToArray();
            }
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        /// A felled log along x: ridged bark, a few stubs of branches, pale ends with their year rings.
        static void Log(Carving c, Material bark, Material cut, Material ring, V mid, float half, float r, int seed)
        {
            float R(float a, float x) => r * (1 + .035f * Mathf.Sin(a * 3 + seed) + .022f * Mathf.Sin(a * 11 + seed * 2 + x * 3) + .03f * Mathf.Sin(x * 4.3f + seed + a));
            c.Surface(bark, 40, Mathf.CeilToInt(half * 14), (a, t) =>
            {
                float x = Mathf.Lerp(-half, half, t), q = R(a, x);
                return mid + new V(x, Mathf.Sin(a) * q, Mathf.Cos(a) * q);
            });
            foreach (int s in new[] { -1, 1 })
            {
                c.Surface(cut, 40, 3, (a, t) =>
                {
                    float q = R(a, half * s) * .94f * (s > 0 ? 1 - t : t);
                    return mid + new V(s * (half - .004f + .006f * (s > 0 ? t : 1 - t)), Mathf.Sin(a) * q, Mathf.Cos(a) * q);
                });
                for (int k = 1; k <= 4; k++)
                {
                    float at = .19f * k;
                    c.Surface(ring, 36, 1, (a, t) =>
                    {
                        float q = R(a, half * s) * (at + .022f * (s > 0 ? 1 - t : t));
                        return mid + new V(s * (half + .004f), Mathf.Sin(a) * q + r * .06f, Mathf.Cos(a) * q);
                    });
                }
            }
            for (int k = 0; k < (r > .2f ? 3 : 1); k++)
            {
                float a = seed * 1.7f + k * 2.3f, x = half * Mathf.Sin(seed * 2.9f + k * 1.9f) * .7f;
                if (Mathf.Sin(a) < -.3f || r > .2f && Mathf.Sin(a) > .75f) a += 1.6f;
                V out_ = new V(.25f, Mathf.Sin(a), Mathf.Cos(a)).normalized;
                c.Tube(bark, mid + V.right * x + out_ * r * .8f, mid + V.right * x + out_ * r * 1.28f, r * .23f, r * .17f, 10);
                c.Tube(cut, mid + V.right * x + out_ * r * 1.275f, mid + V.right * x + out_ * r * 1.29f, r * .15f, r * .14f, 10);
            }
        }

        static void Fires(Transform[] hearths, string label = "Campfire ", float size = 1, bool lit = true)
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
                bed.Save(label + System.Array.IndexOf(hearths, hearth), fire);
                fire.localScale = V.one * size;
                if (lit) LevelDetail.FireMotion(LevelDetail.Flame(V.up * .20f, .40f, .40f, .95f, fire));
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
