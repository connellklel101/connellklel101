using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;
using V = UnityEngine.Vector3;

namespace Wolf.EditorTools
{
    /// <summary>
    /// Modelled halls, farms and yards over the boxes of the levels outside the king's town (see TownRefit). Every collider,
    /// name and place stays: old walls only stop drawing, old roofs are left out of the merged craft mesh, and the new
    /// things stand in one last root. Run it again at any time; WOLF_HALL_LEVELS (part of a name, comma list) picks levels.
    /// </summary>
    static class HallRefit
    {
        const string Town = "Assets/_Wolf/Art/Town", Dir = "Assets/_Wolf/Art/Halls", Craft = "Assets/_Wolf/Art/Steading", RootName = "Halls";

        [MenuItem("Wolf/Art/Refit halls and farms")]
        public static void Batch()
        {
            Looks();
            Models();
            var only = (Environment.GetEnvironmentVariable("WOLF_HALL_LEVELS") ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries);
            foreach (var (level, craft, refit) in new (string, string, Action<Site>)[]
            {
                ("haldwick_867", "Haldwick", Haldwick), ("sigtrygg_steading", "Yule", DaneHall), ("spring_883", "Spring", DaneHall),
                ("first_raid_farmstead", "Farm", Farm), ("steading_871", "Steading", Steading), ("st_cuthred", "Monastery", Abbey)
            })
            {
                if (only.Length > 0 && !only.Any(level.Contains)) continue;
                string path = HallLook.Levels + level + ".unity";
                var scene = EditorSceneManager.OpenScene(path);
                foreach (var old in scene.GetRootGameObjects().Where(g => g.name == RootName)) Object.DestroyImmediate(old);
                var root = new GameObject(RootName).transform;
                root.SetAsLastSibling();
                var site = new Site { Root = root, Name = craft, Snow = level == "sigtrygg_steading" };
                refit(site);
                Strip(site);
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                Debug.Log($"[Halls] {level}: {site.Hidden} old parts hidden, {site.Dropped} old triangles left out, {root.childCount} new objects");
            }
            AssetDatabase.SaveAssets();
        }

        class Site
        {
            public Transform Root;
            public string Name;
            public bool Snow;
            public int Hidden, Dropped;
            public readonly List<(Bounds box, bool all)> Zones = new();   // where the old craft goes: its plain timber, or everything
            public void Zone(float x0, float x1, float y0, float y1, float z0, float z1, bool all = false)
            {
                var b = new Bounds();
                b.SetMinMax(new V(x0, y0, z0), new V(x1, y1, z1));
                Zones.Add((b, all));
            }
        }

        // ---- the looks: the town's maps in the colours of each people

        static readonly (string name, string from, Color tint, float metal, float shine)[] Paints =
        {
            ("Tar", "OakGrey", new(.36f, .30f, .27f), 0, 1.5f), ("Blue", "Oak", new(.13f, .27f, .55f), 0, 1.1f), ("Red", "Oak", new(.72f, .13f, .08f), 0, 1.1f),
            ("Gilt", "Oak", new(1.75f, 1.08f, .32f), .45f, 1.7f), ("Gilded", "Carved", new(1.7f, 1.12f, .46f), .15f, 1.3f),
            ("Reds", "Carved", new(1.35f, .40f, .26f), 0, 1.1f), ("BlueCarved", "Carved", new(.34f, .68f, 1.35f), 0, 1.1f)
        };
        static readonly string[] Own = Paints.Select(p => p.name).Concat(new[] { "Glow", "Weave" }).ToArray();
        static readonly string[] Shared = { "Oak", "OakGrey", "Boards", "Daub", "Thatch", "Shingle", "Stone", "Carved", "Flag", "Earth", "Iron" };

        static Material Mat(string name, Material from = null, string shader = null)
        {
            string path = $"{Dir}/Hall{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!m) AssetDatabase.CreateAsset(m = from ? new Material(from) : new Material(Shader.Find(shader)), path);
            else if (from) { m.shader = from.shader; m.CopyPropertiesFromMaterial(from); }
            m.enableInstancing = true;
            EditorUtility.SetDirty(m);
            return m;
        }

        static Material TownMat(string name) => AssetDatabase.LoadAssetAtPath<Material>($"{Town}/Town{name}.mat");

        static void Looks()
        {
            foreach (var p in Paints)
                foreach (string kind in new[] { "", "Snow", "Indoors" })
                {
                    var m = Mat(p.name + kind, TownMat(p.from));
                    m.SetColor("_BaseColor", p.tint);
                    m.SetFloat("_Metallic", p.metal);
                    m.SetFloat("_Shine", p.shine);
                    m.SetFloat("_Frost", kind == "Snow" ? .4f : 0);   // rime shows hard on tar and paint
                    m.SetFloat("_Roofed", kind == "Indoors" ? .93f : 0);
                }
            foreach (string name in new[] { "Oak", "Boards", "Stone", "Carved" })
            {
                var m = Mat(name + "Indoors", TownMat(name));
                m.SetFloat("_Roofed", .93f);
                m.SetFloat("_Shine", .8f);
            }
            // A long hall with one hearth: its walls pass the firelight on.
            foreach (string name in Paints.Select(p => p.name).Concat(new[] { "Oak", "Boards", "Stone", "Carved" })) Mat(name + "Indoors").SetColor("_Bounce", new Color(.115f, .072f, .044f));
            var weave = Mat("Weave", null, "Wolf/Town");
            weave.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Craft + "/BoarWeave.png"));
            weave.SetVector("_Size", new Vector4(1, 1));
            weave.SetFloat("_Shine", .06f);
            weave.SetFloat("_Roofed", .93f);
            weave.SetColor("_BaseColor", new Color(1.1f, 1.1f, 1.1f));
            weave.SetColor("_Bounce", new Color(.052f, .033f, .021f));
            var glow = Mat("Glow", null, "Universal Render Pipeline/Unlit");
            glow.color = new Color(1.5f, .62f, .17f);
        }

        static void Models()
        {
            foreach (string path in Directory.GetFiles(Dir, "*.fbx").Select(p => p.Replace('\\', '/')))
            {
                var im = (ModelImporter)AssetImporter.GetAtPath(path);
                im.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
                im.importNormals = ModelImporterNormals.Import;
                im.importTangents = ModelImporterTangents.CalculateMikk;
                im.animationType = ModelImporterAnimationType.None;
                im.importAnimation = im.importCameras = im.importLights = im.importBlendShapes = false;
                im.isReadable = false;
                im.meshCompression = ModelImporterMeshCompression.Off;
                foreach (string name in Shared) im.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), name), TownMat(name));
                foreach (string name in Own) im.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), name), AssetDatabase.LoadAssetAtPath<Material>($"{Dir}/Hall{name}.mat"));
                if (EditorUtility.IsDirty(im)) im.SaveAndReimport();
            }
        }

        static Material Dressed(Material m, string look) =>
            AssetDatabase.LoadAssetAtPath<Material>($"{Dir}/{m.name}{look}.mat") ?? AssetDatabase.LoadAssetAtPath<Material>($"{Dir}/{m.name.Replace("Town", "Hall")}{look}.mat") ??
            AssetDatabase.LoadAssetAtPath<Material>($"{Town}/{m.name}{look}.mat") ?? m;

        static Transform Put(Site s, string model, V at, float yaw = 0, V? size = null, string look = "", Transform under = null)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>($"{Dir}/{model}.fbx"), under ? under : s.Root);
            var t = go.transform;
            t.SetPositionAndRotation(at, Quaternion.Euler(0, yaw, 0));
            t.localScale = size ?? V.one;
            if (look == "" && s.Snow) look = "Snow";
            var drawn = go.GetComponentsInChildren<MeshRenderer>();
            if (look != "") foreach (var r in drawn) r.sharedMaterials = r.sharedMaterials.Select(m => Dressed(m, look)).ToArray();
            if (look == "Indoors") foreach (var r in drawn) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;   // the closed hall round it already keeps the sun out
            var group = go.GetComponent<LODGroup>();
            // Near: every peg and straw. Then the same building without them, then its shape.
            float[] shares = model is "AbbeyRoofs" or "BurhHall" or "BurhHallIn" or "DaneHall" ? new[] { .55f, .2f, .01f } : model is "FeastTable" or "HighTable" or "FeastBench" or "Oven" ? new[] { .22f, .08f, .012f }
                : model is "Palisade" ? new[] { .34f, .10f, .01f } : new[] { .42f, .14f, .012f };
            group.SetLODs(shares.Select((share, i) => new LOD(share, drawn.Where(r => r.name.EndsWith("LOD" + i)).ToArray<Renderer>())).ToArray());
            group.RecalculateBounds();
            return t;
        }

        static void Hide(Site s, Transform t)
        {
            if (!t.TryGetComponent(out MeshRenderer r)) return;
            r.enabled = false;
            s.Hidden++;
        }
        static void Hide(Site s, Transform under, params string[] names) { foreach (Transform t in under) if (names.Contains(t.name)) Hide(s, t); }

        // ---- Haldwick, 867

        static void Haldwick(Site s)
        {
            var place = GameObject.Find("Haldwick").transform;
            Transform hall = place.Find("Hall"), back = place.Find("BackPassages"), bake = place.Find("Bakehouse"), yard = place.Find("Yard");
            foreach (Transform t in hall)
            {
                if (t.name is "Trestle") Put(s, "FeastTable", new V(t.position.x, 0, t.position.z), 0, null, "Indoors");
                if (t.name is "Bench") Put(s, "FeastBench", new V(t.position.x, 0, t.position.z), 0, null, "Indoors");
                if (t.name is "HighTable") Put(s, "HighTable", new V(t.position.x, .25f, t.position.z), 90, null, "Indoors");
                if (t.name is "Bench" or "Dais" or "Floor" or "GreatDoor_Lintel" or "HighTable" or "HighTable_Leg" or "Pillar" or "TapestryGap_Lintel" or "Trestle" or "Trestle_Leg" || t.name.StartsWith("Wall_")) Hide(s, t);
            }
            foreach (Transform t in back) if (t.name != "SolarStair_Door") Hide(s, t);
            foreach (Transform t in bake) if (t.name.StartsWith("Bake_") || t.name == "Oven") Hide(s, t);
            Put(s, "BurhHall", new V(0, 0, .9f));
            Put(s, "BurhHallIn", new V(0, 0, .9f), 0, null, "Indoors");
            Put(s, "Bakehouse", new V(-15.65f, 0, -16), 90);
            Put(s, "Oven", new V(-18.5f, 0, -14));
            s.Zone(-11.8f, 9, -.1f, 13, -21.6f, 23.4f);
            s.Zone(-21.6f, -10.4f, -.1f, 9, -21.2f, -11);
            foreach (var (name, model, yaw, h) in new[] { ("Stables", "Stable", 90f, 3.4f), ("Kennels", "Kennel", 90, 2), ("Chapel", "Chapel", 90, 4.5f), ("WeavingShed", "BurhHouse", -90, 3.2f), ("Bower", "BurhHouse", 90, 3.2f) })
            {
                var house = yard.Find(name);
                var walls = house.Find("Walls");
                V size = walls.localScale, at = walls.position - V.up * size.y / 2;
                Hide(s, walls);
                Hide(s, walls.Find("Hewn timbers and reedwork"));
                Hide(s, house, "Roof");
                foreach (var old in walls.Cast<Transform>().Where(t => t.name == model).ToArray()) Object.DestroyImmediate(old.gameObject);
                // HaldwickFall takes the bower's walls away and builds its own room there: the new house goes with them.
                if (name == "Bower") Put(s, model, at, yaw, new V(1 / size.z, 1 / size.y, 1 / size.x), "", walls);
                else Put(s, model, at, yaw, new V(1, size.y / h, 1));
                s.Zone(at.x - size.x / 2 - 1.2f, at.x + size.x / 2 + 1.2f, -.1f, 11, at.z - size.z / 2 - 1.2f, at.z + size.z / 2 + 1.2f);
            }
            Hide(s, yard, "Chapel_Porch", "MainGate");
            foreach (Transform t in yard)
                if (t.name.StartsWith("Palisade_"))
                {
                    V size = t.localScale;
                    size = new V(Mathf.Abs(t.GetComponent<MeshRenderer>().bounds.size.x), 4, t.GetComponent<MeshRenderer>().bounds.size.z);
                    bool along = size.x > size.z;
                    float length = along ? size.x : size.z, yaw = along ? t.position.z < -40 ? 180 : 0 : t.position.x > 0 ? 90 : -90;
                    int n = Mathf.RoundToInt(length / 3);
                    for (int i = 0; i < n; i++)
                    {
                        float o = -length / 2 + (i + .5f) * length / n;
                        Put(s, "Palisade", new V(t.position.x + (along ? o : 0), 0, t.position.z + (along ? 0 : o)), yaw, new V((i % 2 == 0 ? 1 : -1) * length / n / 3, 1 + .02f * (i * 7 % 3 - 1), 1));
                    }
                    Hide(s, t);
                    s.Zone(t.position.x - size.x / 2 - .5f, t.position.x + size.x / 2 + .5f, -.1f, 6, t.position.z - size.z / 2 - .5f, t.position.z + size.z / 2 + .5f, true);
                }
            Put(s, "BurhGate", new V(0, 0, -65));
            s.Zone(-3, 3, -.1f, 9, -66, -63.8f);
        }

        // ---- Sigtrygg's hall, at Yule and in spring

        static void DaneHall(Site s)
        {
            var hall = GameObject.Find("Longhouse").transform;
            Hide(s, hall, "Wall", "Doorpost", "Lintel", "Gable", "Rafter", "Roof", "Ridge", "Beam", "Hewn timbers and reedwork");
            Put(s, "DaneHall", new V(0, 0, 22.5f));
            s.Zone(-7.6f, 7.6f, 3.8f, 13, -2.6f, 46.6f);
            s.Zone(-7.2f, 7.2f, -.1f, 13, -.9f, .4f);
            foreach (int side in new[] { -1, 1 }) s.Zone(side * 5.95f - .75f, side * 5.95f + .75f, -.1f, 7, .4f, 45);   // posts, their stones and bands
        }

        // ---- the farm of the first raid

        static void Farm(Site s)
        {
            var farm = GameObject.Find("Mercian farm").transform;
            foreach (Transform t in farm)
            {
                string model = t.name switch { "Longhouse" => "FarmLonghouse", "Byre" => "FarmBarn", "Storehouse" => "FarmStore", _ => null };
                if (model != null)
                {
                    V size = t.localScale;
                    Hide(s, t);
                    Hide(s, t.Find("Hewn timbers and reedwork"));
                    Put(s, model, t.position - V.up * size.y / 2);
                    s.Zone(t.position.x - size.x / 2 - 1.2f, t.position.x + size.x / 2 + 1.2f, -.1f, 9, t.position.z - size.z / 2 - 1.2f, t.position.z + size.z / 2 + 1.2f);
                }
            }
            Hide(s, farm, "Loft", "Ridge", "Thatch", "Door");
        }

        // ---- Sigtrygg's steading, 871

        static void Steading(Site s)
        {
            var place = GameObject.Find("SigtryggSteading").transform;
            foreach (Transform t in place)
            {
                if (t.name is not ("Croft" or "Longhall")) continue;
                V size = t.localScale;
                bool long_ = t.name == "Longhall";
                Hide(s, t);
                Hide(s, t.Find("Hewn timbers and reedwork"));
                Put(s, long_ ? "DaneLonghall" : "DaneCroft", t.position - V.up * size.y / 2, long_ ? 90 : t.position.x > 0 ? 180 : 0);
                s.Zone(t.position.x - size.x / 2 - 1.4f, t.position.x + size.x / 2 + 1.4f, -.1f, 11, t.position.z - size.z / 2 - 1.4f, t.position.z + size.z / 2 + 1.4f);
            }
            Hide(s, place, "Door", "HallDoor", "Thatch", "Roof");
        }

        // ---- St Cuthred's

        static void Abbey(Site s)
        {
            Hide(s, GameObject.Find("St Cuthred’s headland").transform, "Lead roof");
            Put(s, "AbbeyRoofs", new V(0, 0, 22));
            s.Zone(-5.6f, 5.6f, 5.7f, 8.6f, 24.4f, 35.6f);
        }

        // ---- the merged craft mesh, less the old buildings

        static bool Old(Site s, TownPieces.Piece p, string mat)
        {
            V c = p.Box.center, size = p.Box.size;
            foreach (var (box, all) in s.Zones)
            {
                if (!box.Contains(c)) continue;
                if (s.Name == "Haldwick" && mat.StartsWith("mossy_rock")) return false;                                    // stones under the corner posts
                if (s.Name == "Steading" && mat == "M_Gold") return false;                                                 // on the red hangings by the hall's door
                if (s.Name == "Monastery") { if (mat is "M_Iron" or "M_OldLead") return true; continue; }                 // the nave's lead sheets and their seams, not its stonework
                if (all) return true;
                bool timber = mat.StartsWith("knotted_pine_bark") || mat.StartsWith("medieval_wood") || mat.StartsWith("mossy_rock") || mat is "M_ScopTunic" or "M_Coals" or "M_ShieldBone" or "M_Sage" or "M_Gold";
                if (timber && p.Tris <= 36 && size.magnitude > .2f) return true;
                if (s.Name == "Haldwick" && mat == "M_Iron" && Mathf.Abs(Mathf.Abs(c.x) - 3.8f) < .1f) return true;      // the round pillars' rings
            }
            return false;
        }

        static void Strip(Site s)
        {
            var craft = GameObject.Find(s.Name + "Craft");
            // Always from the whole old mesh, so a second run leaves out the same parts.
            var whole = AssetDatabase.LoadAllAssetsAtPath($"{Craft}/{s.Name}Craft.asset").OfType<Mesh>().OrderByDescending(m => m.vertexCount).First();
            var mats = craft.GetComponent<MeshRenderer>().sharedMaterials;
            var pieces = TownPieces.Of(whole, out var owner);
            var gone = pieces.Select(p => Old(s, p, mats[p.Sub].name)).ToArray();
            if (Environment.GetEnvironmentVariable("WOLF_HALL_DUMP") == "1")
                File.WriteAllLines($"Logs/HallLook/pieces_{s.Name}.txt", pieces.Select((p, i) => $"{(gone[i] ? "-" : "+")} {mats[p.Sub].name} {p.Tris} c {p.Box.center:F2} s {p.Box.size:F2}"));
            var at = whole.vertices; var normals = whole.normals; var tangents = whole.tangents; var uvs = whole.uv;
            var map = new Dictionary<int, int>();
            var from = new List<int>();
            var lists = new List<int>[owner.Length];
            for (int sub = 0; sub < owner.Length; sub++)
            {
                var tri = whole.GetTriangles(sub);
                lists[sub] = new List<int>();
                for (int i = 0; i < tri.Length; i++)
                {
                    if (gone[owner[sub][i / 3]]) { if (i % 3 == 0) s.Dropped++; continue; }
                    if (!map.TryGetValue(tri[i], out int v)) { map[tri[i]] = v = from.Count; from.Add(tri[i]); }
                    lists[sub].Add(v);
                }
            }
            var part = new Mesh { name = whole.name, indexFormat = from.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            part.SetVertices(from.Select(i => at[i]).ToList());
            part.SetNormals(from.Select(i => normals[i]).ToList());
            if (tangents.Length > 0) part.SetTangents(from.Select(i => tangents[i]).ToList());
            if (uvs.Length > 0) part.SetUVs(0, from.Select(i => uvs[i]).ToList());
            part.subMeshCount = lists.Length;
            for (int k = 0; k < lists.Length; k++) part.SetTriangles(lists[k], k);
            part.RecalculateBounds();
            MeshUtility.SetMeshCompression(part, ModelImporterMeshCompression.Medium);
            string path = $"{Dir}/{s.Name}Craft.asset";
            var asset = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (asset) { EditorUtility.CopySerialized(part, asset); part = asset; } else AssetDatabase.CreateAsset(part, path);
            craft.GetComponent<MeshFilter>().sharedMesh = part;
        }
    }
}
