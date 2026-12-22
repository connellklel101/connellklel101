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

        /// The wolf on every standard sewn, not painted face by face (no scene changes).
        public static void Standards()
        {
            foreach (var guid in AssetDatabase.FindAssets("Flag_ t:Material", new[] { Surfaces.Dir }))
                LevelDetail.Embroider(AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guid)));
            AssetDatabase.SaveAssets();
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

        static readonly V[] FenFires = { new(614, 0, 290), new(620, 0, 302), new(609, 0, 707), new(612, 0, 1137) };
        const float HallX = 370, HallZ = 110;   // the king's hall in the siege; a post stands 3.5 m either side

        static readonly V Altar = new(-20, .89f, -7.42f);   // the table where Ulfr is asked to be baptised
        static readonly V[] Feasts = { new(-20.6f, .89f, -21), new(-13, .89f, 22.4f), new(211, .89f, 350), new(-8, .89f, -33), new(-8, .89f, -42), new(-8, .89f, -51), new(-8, .89f, -60) };
        static readonly V[] Candles = new V[] { new(1.23f, .89f, 24), new(-1.23f, .89f, 24), new(-20, .89f, -7.6f), new(-21.8f, .89f, -21), new(-14.4f, .89f, 22.4f), new(-18, 1.64f, -86.8f) }
            .Concat(Enumerable.Range(0, 10).Select(i => new V(430 + (i % 2 * 2 - 1) * 3.6f, .67f, 104 + i / 2 * 1.33f))).ToArray();

        /// The first block-outs in the fen and at the besieged hall: TownRefit leaves them out, Fen() below stands in for them.
        internal static bool Replaces(TownPieces.Piece p, string mat)
        {
            V c = p.Box.center, box = p.Box.size;
            if (Candles.Any(t => Mathf.Abs(c.x - t.x) < .03f && Mathf.Abs(c.z - t.z) < .03f && c.y > t.y && c.y < t.y + .45f && box.x < .13f && box.z < .13f)) return true;
            if (Feasts.Any(t => Mathf.Abs(c.x - t.x) < 1.6f && Mathf.Abs(c.z - t.z) < .5f && c.y > t.y - .005f && c.y < t.y + .47f && box.x < .45f && box.y < .4f && box.z < .45f)) return true;
            if (Mathf.Abs(c.x - Altar.x) < 1.2f && Mathf.Abs(c.z - Altar.z) < .3f && c.y > Altar.y + .02f && c.y < Altar.y + 1.1f && box.x < .8f && box.y < 1) return true;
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
            if (GameObject.Find("Fen dressing") is { } old) Object.DestroyImmediate(old);
            foreach (var stale in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).Where(t => t.name is "Bell" or "Rood" or "Turned" or "Tafl set" or "Ring standards" or "Drifts").ToArray()) if (stale) Object.DestroyImmediate(stale.gameObject);
            var all = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include);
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
            var seats = new[] { (At: new V(800.3f, 0, 402.62f), Half: 1.25f), (At: new V(800, 0, 397.1f), Half: .62f) };
            Drop(isle, (mat, b) => (mat.StartsWith("knotted_pine_bark") || mat.StartsWith("dark_wooden_planks")) && seats.Any(q => Mathf.Abs(b.center.x - q.At.x) < q.Half + .1f && Mathf.Abs(b.center.z - q.At.z) < .1f && b.center.y > .1f && b.center.y < .4f));
            // Osric's board stands in a gap in the fence: a post used to come up through it.
            Drop(all.First(t => t.name == "Hazel rods").GetComponent<MeshFilter>(), (mat, b) => Mathf.Abs(b.center.x - 8) < .1f && b.center.y > .3f && Mathf.Abs(b.center.z - 5) < .6f);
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

            void Hang(Transform parent, V foot, float size, int s)
            {
                var stand = SandboxKit.Group("Hall standard", parent);
                stand.position = foot;
                stand.localScale = V.one * size;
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
            var fence = all.First(t => t.name == "Hazel rods");
            Drop(fence.GetComponent<MeshFilter>(), (mat, b) => (mat.StartsWith("poly_wool") || mat == "M_Gold") && Mathf.Abs(Mathf.Abs(b.center.x) - 7.9f) < .2f && Mathf.Abs(b.center.z - 7.8f) < .2f && b.center.y > 2);
            Melt(fence);
            var flown = Under(fence, "Ring standards");
            foreach (int s in new[] { -1, 1 })
            {
                Hang(root, new V(HallX + s * 3.5f, .62f, HallZ - .15f), 1.15f, s);
                Hang(flown, new V(s * 7.9f, .12f, 7.67f), 1, s);
            }
            var wax = new[] { FieldArt.Surface("Feast", Color.white, .27f, false, false), AssetDatabase.LoadAssetAtPath<Material>(Surfaces.Dir + "/Tallow.mat") };
            Mesh high = Supper("HighSupper"), low = Supper("TrestleWest");
            V stands = TownPieces.Of(high, out _).First(p => p.Sub == 1).Box.center;
            stands.y = 0;
            var candle = Served("Candle", high, stands, .12f);
            var supper = Served("Supper for three", low, new V(low.bounds.max.x > 2.7f ? -.35f : .35f, 0, .09f), 1.4f);   // the gaps between place settings
            foreach (var at in Feasts)
            {
                var t = SandboxKit.Group("Supper", root);
                t.position = at;
                t.gameObject.AddComponent<MeshFilter>().sharedMesh = supper;
                t.gameObject.AddComponent<MeshRenderer>().sharedMaterials = wax;
            }
            var horn = all.First(t => t.name == "CourtHorn");
            horn.GetComponent<MeshRenderer>().enabled = false;
            Horn(Under(horn, "Turned"));
            foreach (var t in all.Where(t => t.name is "FeastCup" or "FeastJug"))
            {
                t.GetComponent<MeshRenderer>().enabled = false;
                Vessel(Under(t, "Turned"), t.name == "FeastJug");
            }
            for (int i = 0; i < Candles.Length; i++)
            {
                var t = SandboxKit.Group("Candle", root);
                t.position = Candles[i];
                t.rotation = Quaternion.Euler(0, i * 73, 0);
                t.gameObject.AddComponent<MeshFilter>().sharedMesh = candle;
                t.gameObject.AddComponent<MeshRenderer>().sharedMaterials = wax;
            }
            var altar = new Carving();
            Rood(altar, cut, iron, Altar + new V(-.5f, 0, .04f), .95f);
            Books(altar, Altar + new V(.86f, 0, .02f));
            altar.Save("Altar gear", root);
            var carried = all.First(t => t.name == "Processional cross");
            foreach (var r in carried.GetComponents<MeshRenderer>()) r.enabled = false;
            var rood = new Carving();
            Rood(rood, cut, iron, V.zero, 2.8f);
            rood.Save("Processional rood", Under(carried, "Rood"));
            Tafl(all, candle, wax);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        /// The king's cup, turned maple with a gilt lip, or the buttery's jug: glazed clay with ribs, a spout and a handle.
        static void Vessel(Transform home, bool jug)
        {
            var c = new Carving();
            var wood = FieldArt.Surface("medieval_wood", new Color(.78f, .50f, .31f), .46f);
            var clay = FieldArt.Surface("brown_leather", new Color(.95f, .62f, .42f), .58f);
            var slip = FieldArt.Surface("brown_leather", new Color(.42f, .30f, .24f), .62f);
            var gilt = FieldArt.Surface("shield_iron", new Color(.95f, .72f, .36f), .56f);
            var ale = FieldArt.Surface("brown_leather", new Color(.30f, .17f, .07f), .85f);
            void Lathe(Material m, Vector2[] side, float spout = 0) => c.Surface(m, 48, (side.Length - 1) * 5, (a, t) =>
            {
                float at = t * (side.Length - 1); int i = Mathf.Min((int)at, side.Length - 2); float f = at - i;
                Vector2 P(int k) => side[Mathf.Clamp(k, 0, side.Length - 1)];
                var q = .5f * (2 * P(i) + (P(i + 1) - P(i - 1)) * f + (2 * P(i - 1) - 5 * P(i) + 4 * P(i + 1) - P(i + 2)) * f * f + (3 * P(i) - P(i - 1) - 3 * P(i + 1) + P(i + 2)) * f * f * f);
                float lip = spout * Mathf.Clamp01((q.y - .16f) / .08f) * Mathf.Pow(Mathf.Max(0, Mathf.Sin(a)), 8);
                return new V(Mathf.Cos(a) * q.x, q.y + lip * .3f, Mathf.Sin(a) * (q.x + lip));
            });
            if (!jug)
            {
                Lathe(wood, new Vector2[] { new(0, -.090f), new(.056f, -.090f), new(.060f, -.082f), new(.050f, -.070f), new(.056f, -.052f), new(.070f, -.015f), new(.077f, .030f), new(.079f, .072f), new(.081f, .100f) });
                Lathe(gilt, new Vector2[] { new(.0800f, .066f), new(.0825f, .070f), new(.0825f, .092f), new(.0850f, .103f), new(.0815f, .108f), new(.0765f, .104f), new(.0755f, .085f) });
                Lathe(gilt, new Vector2[] { new(.0575f, -.089f), new(.0625f, -.086f), new(.0615f, -.078f), new(.053f, -.072f) });
                c.Oval(ale, V.up * .086f, .0765f, .0015f, .0765f, 32);
                for (int i = 0; i < 20; i++) c.Oval(gilt, new V(Mathf.Cos(i * .314f) * .083f, .081f, Mathf.Sin(i * .314f) * .083f), .0042f, .0042f, .0042f, 8);
                c.Save("Turned cup", home);
                return;
            }
            Lathe(clay, new Vector2[] { new(0, -.170f), new(.078f, -.170f), new(.082f, -.160f), new(.100f, -.120f), new(.128f, -.055f), new(.136f, .005f), new(.124f, .065f), new(.094f, .118f), new(.069f, .155f), new(.063f, .185f), new(.069f, .220f), new(.077f, .240f), new(.071f, .243f), new(.060f, .215f), new(.055f, .180f) }, .034f);
            foreach (float y in new[] { .018f, .034f, .050f }) c.Tube(slip, V.up * y, V.up * (y + .006f), y < .03f ? .1370f : y < .045f ? .1335f : .1290f, y < .03f ? .1362f : y < .045f ? .1315f : .1265f, 48);
            c.Tube(slip, V.up * .150f, V.up * .158f, .0735f, .0690f, 48);
            c.Oval(ale, V.up * .195f, .058f, .0015f, .058f, 32);
            V Bow(float t) => new V(0, Mathf.Lerp(.205f, .035f, t), -.064f - .092f * Mathf.Sin(Mathf.PI * Mathf.Pow(t, .8f)) - .062f * t);
            for (int i = 0; i < 16; i++) c.Tube(clay, Bow(i / 16f), Bow((i + 1.05f) / 16f), .0135f - .003f * Mathf.Sin(i / 16f * Mathf.PI), .0135f - .003f * Mathf.Sin((i + 1) / 16f * Mathf.PI), 14);
            c.Save("Turned jug", home);
        }

        /// A drinking horn along the old one's curve: ribbed near the tip, a chased silver-gilt mouth, a bird's head at the end.
        static void Horn(Transform home)
        {
            var horn = new Carving();
            var hide = FieldArt.Surface("medieval_wood", new Color(.98f, .84f, .62f), .55f);
            var tip = FieldArt.Surface("brown_leather", new Color(.34f, .27f, .24f), .60f);
            var gilt = FieldArt.Surface("shield_iron", new Color(.95f, .72f, .36f), .56f);
            V At(float n) => new V(0, n * .042f - .24f, .0019f * (n - 8) * (n - 8));
            float R(float n) => .012f + .0072f * n;
            void Length(Material m, float from, float to, float grow, System.Func<float, float, float> more = null)
            {
                horn.Surface(m, 40, 48, (a, t) =>
                {
                    float n = Mathf.Lerp(from, to, t);
                    V along = (At(n + .05f) - At(n - .05f)).normalized, side = V.right, fore = V.Cross(along, side) * -1;
                    return At(n) + (side * Mathf.Cos(a) + fore * Mathf.Sin(a)) * (R(n) * grow + (more?.Invoke(a, t) ?? 0));
                });
            }
            Length(tip, .2f, 3.4f, 1.001f, (a, t) => .0006f * Mathf.Sin(t * 70));
            Length(hide, 3.3f, 10, 1, (a, t) => .0007f * Mathf.Sin(a * 3 + t * 8) + .0004f * Mathf.Sin(t * 60));
            Length(gilt, 8.5f, 10.1f, 1.05f, (a, t) => t is < .08f or > .90f ? .0026f : .0010f * Mathf.Sin(a * 12 + t * 16) * Mathf.Sin(a * 12 - t * 16));
            Length(gilt, 3.1f, 3.6f, 1.10f, (a, t) => .0025f * Mathf.Sin(t * Mathf.PI));
            Length(tip, 10.1f, 8.8f, .93f);   // the dark inside
            Length(gilt, -.1f, .5f, 1.15f);
            horn.Oval(gilt, At(-.2f), .017f, .019f, .017f, 16);
            horn.Tube(gilt, At(-.2f), At(-.75f) + V.forward * .012f, .010f, .002f, 12);   // the beak
            foreach (int s in new[] { -1, 1 }) horn.Oval(tip, At(-.2f) + new V(s * .0145f, .003f, .006f), .0035f, .0035f, .0035f, 8);
            horn.Save("Drinking horn", home);
        }

        /// The board Osric plays on: inlaid squares in a pegged frame, turned legs, turned men, the king in the middle.
        static void Tafl(Transform[] all, Mesh candle, Material[] wax)
        {
            var home = all.First(t => t.name == "Black man").parent;
            var oak = FieldArt.Surface("medieval_wood", new Color(.52f, .37f, .26f), .36f);
            var pale = FieldArt.Surface("medieval_wood", new Color(1, .83f, .60f), .40f);
            var dark = FieldArt.Surface("medieval_wood", new Color(.33f, .20f, .13f), .42f);
            var brass = FieldArt.Surface("shield_iron", new Color(.83f, .60f, .28f), .52f);
            var ivory = FieldArt.Surface("medieval_wood", new Color(1, .96f, .84f), .52f);
            var horn = FieldArt.Surface("brown_leather", new Color(.30f, .24f, .22f), .62f);
            foreach (var name in new[] { "Tafl", "Black man", "White man" })
                home.Find(name).GetComponent<MeshRenderer>().enabled = false;

            void Man(Carving c, Material m, V foot, float h, float r)
            {
                Vector2[] side = { new(0, 0), new(.92f, 0), new(1, .05f), new(1, .13f), new(.80f, .20f), new(.62f, .30f), new(.55f, .42f), new(.60f, .50f), new(.72f, .54f), new(.60f, .58f), new(.66f, .68f), new(.62f, .82f), new(.42f, .94f), new(0, 1) };
                c.Surface(m, 24, 40, (a, t) =>
                {
                    float at = t * (side.Length - 1); int i = Mathf.Min((int)at, side.Length - 2);
                    var q = Vector2.Lerp(side[i], side[i + 1], at - i);
                    return foot + new V(Mathf.Cos(a) * q.x * r, q.y * h, Mathf.Sin(a) * q.x * r);
                });
            }
            foreach (var (name, m) in new[] { ("Black man", horn), ("White man", ivory) })
            {
                var man = new Carving();
                Man(man, m, V.down * .046f, .125f, .046f);
                man.Save("Tafl " + name, Under(home.Find(name), "Turned"));
            }

            const float Cell = .14f, Top = .91f;
            var board = new Carving();
            board.Box(dark, new V(0, Top - .035f, 0), 1.27f, .058f, 1.27f);
            for (int j = -4; j <= 4; j++)
                for (int k = -4; k <= 4; k++)
                {
                    var at = new V(j * Cell, Top - .004f, k * Cell);
                    board.Box((j + k) % 2 == 0 ? pale : oak, at, Cell - .007f, .008f, Cell - .007f);
                    if (Mathf.Abs(j) != 4 || Mathf.Abs(k) != 4) { if (j != 0 || k != 0) continue; }
                    board.Oval(brass, at + V.up * .004f, .052f, .0016f, .052f, 24);   // the king's seat, and the corners he runs for
                    board.Oval(dark, at + V.up * .0045f, .040f, .0016f, .040f, 24);
                    for (int i = 0; i < 4; i++) board.Oval(brass, at + new V(Mathf.Cos(i * 1.571f) * .020f, .0052f, Mathf.Sin(i * 1.571f) * .020f), .014f, .0016f, .014f, 12);
                }
            foreach (int s in new[] { -1, 1 })
            {
                board.Box(oak, new V(s * .665f, Top - .03f, 0), .07f, .088f, 1.40f);
                board.Box(oak, new V(0, Top - .03f, s * .665f), 1.26f, .088f, .07f);
                foreach (int e in new[] { -1, 1 })
                {
                    board.Oval(brass, new V(s * .665f, Top + .015f, e * .665f), .022f, .008f, .022f, 16);
                    float Leg(float t) => .038f + .016f * Mathf.Sin(t * 9.4f) * Mathf.Sin(t * Mathf.PI) + .012f * Mathf.Exp(-60 * t * t);
                    var foot = new V(s * .60f, 0, e * .60f);
                    board.Surface(oak, 20, 30, (a, t) => foot + new V(Mathf.Cos(a) * Leg(t), t * .86f, Mathf.Sin(a) * Leg(t)));
                }
                board.Tube(oak, new V(s * .60f, .20f, -.60f), new V(s * .60f, .20f, .60f), .021f, .021f, 12);
            }
            board.Tube(oak, new V(-.60f, .20f, 0), new V(.60f, .20f, 0), .021f, .021f, 12);
            for (int j = -3; j <= 3; j++)
            {
                var at = new V(j * Cell, Top, j % 2 * Cell);
                if (j != 0) { Man(board, j % 2 == 0 ? ivory : horn, at, .125f, .046f); continue; }
                Man(board, ivory, at, .175f, .054f);
                for (int i = 0; i < 8; i++) board.Oval(brass, at + new V(Mathf.Cos(i * .785f) * .036f, .150f, Mathf.Sin(i * .785f) * .036f), .0085f, .012f, .0085f, 8);
            }
            foreach (var (x, z) in new[] { (-4, -2), (-4, 1), (4, -1), (4, 2), (-2, -4), (1, -4), (3, 3), (-3, 3) }) Man(board, horn, new V(x * Cell, Top, z * Cell), .125f, .046f);
            var set = Under(home, "Tafl set");
            board.Save("Tafl set", set);
            var light = SandboxKit.Group("Candle", set);
            light.localPosition = new V(0, Top, .51f);
            light.gameObject.AddComponent<MeshFilter>().sharedMesh = candle;
            light.gameObject.AddComponent<MeshRenderer>().sharedMaterials = wax;
        }

        /// The flat round blobs of snow lying about a yard, run together into drifts that thin out to a ragged edge.
        static void Melt(Transform yard)
        {
            var filter = yard.GetComponent<MeshFilter>();
            var slots = yard.GetComponent<MeshRenderer>().sharedMaterials;
            bool Lies(string mat, Bounds b) => mat.StartsWith("snow_02") && b.size.y < .09f && b.center.y < .1f;
            var blobs = TownPieces.Of(filter.sharedMesh, out _).Where(p => Lies(slots[p.Sub].name, p.Box)).Select(p => p.Box).ToArray();
            string path = Surfaces.Dir + "/" + yard.name + " drifts.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            var home = Under(yard, "Drifts");
            var snow = slots.First(m => m.name.StartsWith("snow_02"));
            home.gameObject.AddComponent<MeshFilter>();
            home.gameObject.AddComponent<MeshRenderer>().sharedMaterial = snow;
            if (blobs.Length > 0)   // the first time; after that the drifts are the only record of them
            {
                const float Cell = .06f;
                var all = blobs[0];
                foreach (var b in blobs) all.Encapsulate(b);
                all.Expand(1.2f);
                int w = Mathf.CeilToInt(all.size.x / Cell), d = Mathf.CeilToInt(all.size.z / Cell);
                var deep = new float[(w + 1) * (d + 1)];
                foreach (var b in blobs)
                {
                    float rx = b.extents.x * 1.35f, rz = b.extents.z * 1.35f;
                    for (int j = Mathf.Max(0, Mathf.FloorToInt((b.center.z - rz - all.min.z) / Cell)); j <= d && all.min.z + j * Cell < b.center.z + rz; j++)
                        for (int i = Mathf.Max(0, Mathf.FloorToInt((b.center.x - rx - all.min.x) / Cell)); i <= w && all.min.x + i * Cell < b.center.x + rx; i++)
                        {
                            float x = (all.min.x + i * Cell - b.center.x) / rx, z = (all.min.z + j * Cell - b.center.z) / rz, near = Mathf.Max(0, 1 - x * x - z * z);
                            deep[j * (w + 1) + i] += near * near;
                        }
                }
                var points = new System.Collections.Generic.List<V>(); var maps = new System.Collections.Generic.List<Vector2>(); var tris = new System.Collections.Generic.List<int>();
                for (int k = 0; k < deep.Length; k++)
                {
                    float x = all.min.x + k % (w + 1) * Cell, z = all.min.z + k / (w + 1) * Cell;
                    float rag = Mathf.PerlinNoise(x * .9f + 40, z * .9f + 40) * .34f + Mathf.PerlinNoise(x * 3.1f + 9, z * 3.1f + 9) * .22f;
                    deep[k] -= .10f + rag;
                    float h = Mathf.Clamp01(deep[k] / .9f);
                    float lump = .7f + .5f * Mathf.PerlinNoise(x * 1.7f + 70, z * 1.7f + 70);
                    points.Add(new V(x, deep[k] > 0 ? .10f * Mathf.Pow(h, .7f) * lump : Mathf.Max(-.03f, deep[k] * .4f), z));
                    maps.Add(new Vector2(x, z) * .6f);
                }
                for (int j = 0; j < d; j++)
                    for (int i = 0; i < w; i++)
                    {
                        int a = j * (w + 1) + i, b = a + w + 1;
                        if (deep[a] <= 0 && deep[a + 1] <= 0 && deep[b] <= 0 && deep[b + 1] <= 0) continue;
                        tris.AddRange(new[] { a, b, a + 1, a + 1, b, b + 1 });
                    }
                if (!mesh) AssetDatabase.CreateAsset(mesh = new Mesh { name = yard.name + " drifts" }, path);
                mesh.Clear();
                mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                mesh.SetVertices(points); mesh.SetUVs(0, maps); mesh.SetTriangles(tris, 0);
                mesh.RecalculateNormals(); mesh.RecalculateTangents();
                mesh.Optimize();   // also lets go of the points no snow lies on
                mesh.RecalculateBounds();
                EditorUtility.SetDirty(mesh);
                Drop(filter, (mat, b) => Lies(mat, b));
            }
            home.GetComponent<MeshFilter>().sharedMesh = mesh;
        }

        /// Takes pieces out of a built mesh, by material and middle.
        static void Drop(MeshFilter from, System.Func<string, Bounds, bool> which)
        {
            var mesh = from.sharedMesh;
            var slots = from.GetComponent<MeshRenderer>().sharedMaterials;
            var pieces = TownPieces.Of(mesh, out var owner);
            for (int s = 0; s < owner.Length; s++)
            {
                var tri = mesh.GetTriangles(s);
                mesh.SetTriangles(Enumerable.Range(0, owner[s].Length).Where(i => !which(slots[s].name, pieces[owner[s][i]].Box)).SelectMany(i => new[] { tri[i * 3], tri[i * 3 + 1], tri[i * 3 + 2] }).ToArray(), s);
            }
            EditorUtility.SetDirty(mesh);
        }

        static Mesh Supper(string name) => AssetDatabase.LoadAssetAtPath<GameObject>(FieldArt.Folder + name + ".obj").GetComponentInChildren<MeshFilter>().sharedMesh;

        /// What stands within `half` of a spot on one of the great suppers' tables, as a mesh of its own: dishes, then flames.
        static Mesh Served(string name, Mesh from, V spot, float half)
        {
            var pieces = TownPieces.Of(from, out var owner);
            V[] at = from.vertices, up = from.normals;
            var uv = from.uv;
            var points = new System.Collections.Generic.List<V>(); var normals = new System.Collections.Generic.List<V>(); var maps = new System.Collections.Generic.List<Vector2>();
            var tris = new System.Collections.Generic.List<int>[2];
            for (int s = 0; s < 2; s++)
            {
                tris[s] = new();
                var tri = from.GetTriangles(s);
                for (int i = 0; i < tri.Length; i++)
                {
                    V c = pieces[owner[s][i / 3]].Box.center;
                    if (Mathf.Abs(c.x - spot.x) > half || Mathf.Abs(c.z - spot.z) > Mathf.Min(half, .5f)) continue;
                    tris[s].Add(points.Count);
                    points.Add(at[tri[i]] - spot); normals.Add(up[tri[i]]); maps.Add(uv[tri[i]]);
                }
            }
            string path = Surfaces.Dir + "/" + name + ".asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (!mesh) AssetDatabase.CreateAsset(mesh = new Mesh { name = name }, path);
            mesh.Clear();
            mesh.SetVertices(points); mesh.SetNormals(normals); mesh.SetUVs(0, maps);
            mesh.subMeshCount = 2;
            for (int s = 0; s < 2; s++) mesh.SetTriangles(tris[s], s);
            if (tris[1].Count == 0 || tris[0].Count == 0) throw new System.InvalidOperationException(name);
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            EditorUtility.SetDirty(mesh);
            return mesh;
        }

        /// A gold cross on a staff, h high: flared arms with beaded rims, garnets set in cells on both faces.
        static void Rood(Carving c, Material wood, Material iron, V foot, float h)
        {
            var gold = FieldArt.Surface("shield_iron", new Color(.95f, .70f, .32f), .58f);
            var garnet = FieldArt.Surface("shield_iron", new Color(.40f, .022f, .035f), .80f);
            V centre = foot + V.up * (h - .38f);
            c.Tube(wood, foot, centre - V.up * .37f, .030f, .024f, 14);
            foreach (float y in new[] { .02f, h - .80f }) c.Tube(iron, foot + V.up * y, foot + V.up * (y + .05f), .036f, .034f, 14);
            c.Oval(gold, centre - V.up * .385f, .042f, .034f, .042f, 16);
            foreach (var d in new[] { V.up, V.right, V.down, V.left })
            {
                V u = new V(d.y, -d.x, 0);
                float reach = d == V.down ? .36f : .33f;
                float Half(float t) => Mathf.Lerp(.036f, .096f, Mathf.Pow(t, 1.7f));
                c.Surface(gold, 36, 18, (a, t) =>
                {
                    float shut = Mathf.Clamp01(Mathf.Min(t, 1 - t) * 18), q = Mathf.Clamp01((t * 18 - 1) / 16);
                    float X = Mathf.Sign(Mathf.Cos(a)) * Mathf.Pow(Mathf.Abs(Mathf.Cos(a)), .3f), Z = Mathf.Sign(Mathf.Sin(a)) * Mathf.Pow(Mathf.Abs(Mathf.Sin(a)), .3f);
                    float bow = .012f * (1 - X * X) * q;   // the ends swell a little
                    return centre + d * (reach * q + bow) + u * (Half(q) * X * shut) + V.forward * (.017f * Z * shut);
                });
                foreach (int face in new[] { -1, 1 })
                {
                    V z = V.forward * (face * .017f);
                    for (int k = 0; k < 3; k++)
                    {
                        float at = .40f + .235f * k, r = Half(at) * .56f;
                        V cell = centre + d * (reach * at) + z;
                        c.Oval(gold, cell, r * 1.28f, r * 1.28f, .006f, 18);
                        c.Oval(garnet, cell + z * .22f, r, r, .0065f, 18);
                    }
                    for (int k = 0; k < 15; k++)
                        foreach (int e in new[] { -1, 1 })
                        {
                            float at = .26f + .73f * k / 14;
                            c.Oval(gold, centre + d * (reach * at) + u * (e * (Half(at) - .007f)) + z, .0062f, .0062f, .0062f, 6);
                        }
                    for (int k = -4; k <= 4; k++) c.Oval(gold, centre + d * (reach - .006f) + u * (k * .0195f) + z, .0062f, .0062f, .0062f, 6);
                }
            }
            foreach (int face in new[] { -1, 1 })
            {
                V z = V.forward * (face * .018f);
                c.Oval(gold, centre + z, .072f, .072f, .012f, 28);
                c.Oval(garnet, centre + z * 1.5f, .040f, .040f, .017f, 24);
                for (int k = 0; k < 18; k++) c.Oval(gold, centre + z * 1.45f + new V(Mathf.Cos(k * .349f), Mathf.Sin(k * .349f), 0) * .055f, .0072f, .0072f, .0072f, 6);
            }
        }

        /// Three bound books: boards that overlap the leaves, a ribbed spine, two straps and their clasps.
        static void Books(Carving c, V at)
        {
            var leaves = FieldArt.Surface("medieval_wood", new Color(1, .90f, .70f), .12f);
            var strap = FieldArt.Surface("knotted_pine_bark", new Color(.32f, .20f, .13f), .30f);
            var brass = FieldArt.Surface("shield_iron", new Color(.83f, .60f, .28f), .52f);
            var hides = new[] { new Color(1, .74f, .56f), new Color(1, .34f, .26f), new Color(.62f, .66f, .50f) };
            float y = .004f;
            for (int i = 0; i < 3; i++)
            {
                var hide = FieldArt.Surface("brown_leather", hides[i], .34f);
                float w = .40f - .045f * i, d = .30f - .035f * i, h = .085f - .012f * i;
                var turn = Quaternion.Euler(0, new[] { 4f, -9f, 15f }[i], 0);
                V P(float x, float up, float z) => at + V.up * (y + up) + turn * new V(x, 0, z);
                c.Box(hide, P(0, .006f, 0), new V(w, .012f, d), turn);
                c.Box(hide, P(0, h - .006f, 0), new V(w, .012f, d), turn);
                c.Box(leaves, P(.004f, h * .5f, 0), new V(w - .035f, h - .024f, d - .028f), turn);
                c.Tube(hide, P(-w * .5f + .002f, h * .5f, -d * .5f), P(-w * .5f + .002f, h * .5f, d * .5f), h * .5f, h * .5f, 18);
                for (int k = 0; k < 4; k++) { float z = (k - 1.5f) * d * .24f; c.Tube(strap, P(-w * .5f - .001f, h * .5f, z - .006f), P(-w * .5f - .001f, h * .5f, z + .006f), h * .54f, h * .54f, 18); }
                foreach (int s in new[] { -1, 1 })
                {
                    c.Box(strap, P(w * .36f, h + .001f, s * d * .27f), new V(w * .28f, .004f, .022f), turn);
                    c.Box(strap, P(w * .5f + .001f, h * .5f, s * d * .27f), new V(.004f, h, .022f), turn);
                    c.Box(brass, P(w * .5f + .004f, h * .62f, s * d * .27f), new V(.007f, .026f, .028f), turn);
                }
                y += h;
                if (i < 2) continue;
                foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) c.Oval(brass, P(s * w * .36f, h * 0 + .001f, e * d * .38f), .014f, .007f, .014f, 12);
                c.Oval(brass, P(0, .001f, 0), .030f, .010f, .030f, 20);
            }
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
