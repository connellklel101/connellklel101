using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Wolf.World;
using V = UnityEngine.Vector3;

namespace Wolf.EditorTools
{
    /// <summary>
    /// Puts Cyneburh's modelled buildings over the built level's boxes. Every collider, door and mark stays: the old walls
    /// only stop drawing, the old roofs and beams are left out of the merged town mesh, and the new things stand in one
    /// last root, so nobody's place in the scene tree (and so nobody's face) moves. Run it again at any time.
    /// </summary>
    static class TownRefit
    {
        const string Level = "Assets/_Wolf/Scenes/Levels/act1/L_cyneburh_883.unity", Dir = "Assets/_Wolf/Art/Town", RootName = "Town houses";
        const float Cell = 64;
        static readonly V Hall = new(0, 0, 21);

        internal struct Shelter { public V At; public float W, D, H; public bool Open, Stone; }

        [MenuItem("Wolf/Art/Refit Cyneburh's buildings")]
        public static void Batch()
        {
            Looks();
            Models();
            var scene = EditorSceneManager.OpenScene(Level);
            var roots = scene.GetRootGameObjects();
            foreach (var old in roots.Where(g => g.name == RootName)) Object.DestroyImmediate(old);
            var craft = roots.First(g => g && g.name == "CourtCraft");
            var plants = roots.First(g => g && g.name == "Woodland").transform;
            var root = new GameObject(RootName).transform;
            root.SetAsLastSibling();

            var homes = Shelters(plants);
            var kinds = new List<(V at, int kind)>();
            var siege = roots.Where(g => g).SelectMany(g => g.GetComponentsInChildren<Cyneburh>(true)).First().Siege;
            foreach (var s in homes) Raise(s, root, kinds, Siege(s.At) && !Fires(siege).Any(t => t.name == "Burning eaves" && On(s, t.position)));   // a burning roof has lost its snow
            int tables = 0;
            foreach (Transform t in plants)
                if (t.name == "Trestle")
                {
                    Hide(t);
                    Put("Table", root, t.position - t.up * .82f, t.rotation, V.one, homes.Any(s => Under(s, t.position)) ? "Indoors" : "");
                    tables++;
                }
            var hatch = plants.Find("Cellar hatch");
            Hide(hatch);
            Put("Cellar", root, new V(hatch.position.x, 0, hatch.position.z), Quaternion.identity, V.one);
            Strip(craft, homes, plants, root);
            Bare(homes, plants, roots);
            Hearths(root, plants, roots);
            Eaves(homes, siege);
            Gable(roots.Where(g => g).SelectMany(g => g.GetComponentsInChildren<Cyneburh>(true)).First().RoofFire);
            Robes(roots);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log($"[Town] {homes.Count} buildings, {tables} tables, {root.childCount} new objects");
        }

        // ---- the looks

        static readonly (string name, string map, Vector2 size, float bump, float shine, Color tint)[] Surfaces =
        {
            ("Oak", "TownOak", new(2, 2), 1.1f, 1, new(.86f, .80f, .76f)), ("OakGrey", "TownOakGrey", new(2, 2), 1.2f, 1, new(.84f, .80f, .74f)),
            ("Boards", "TownOak", new(2, 2), 1.1f, 1.15f, new(.70f, .66f, .64f)), ("Daub", "TownDaub", new(3, 3), 1, 1, new(.80f, .77f, .70f)),
            ("Thatch", "TownThatch", new(2, 2), 1.15f, 1, new(1, .97f, .92f)), ("Shingle", "TownShingle", new(2.4f, 2.4f), 1.1f, 1, new(.86f, .82f, .76f)),
            ("Stone", "TownStone", new(2.6f, 2.6f), 1.1f, 1, new(.80f, .78f, .74f)), ("Carved", "TownCarved", new(2, 1), 1.1f, 1, new(1, .96f, .92f)),
            ("Flag", "TownFlag", new(2, 2), 1, 1, new(.86f, .84f, .80f)), ("Earth", "TownEarth", new(2, 2), 1.1f, 1, new(.90f, .88f, .84f)),
            ("Cloth", "TownCloth", new(5.4f, 5.4f), 1, 1, new(.80f, .76f, .72f)), ("Embers", "TownEmbers", new(1, 1), 1.2f, 1, Color.white)
        };

        static Texture2D Tex(string name)
        {
            string path = $"{Dir}/{name}.png";
            var im = (TextureImporter)AssetImporter.GetAtPath(path);
            var type = name.EndsWith("_Normal") ? TextureImporterType.NormalMap : TextureImporterType.Default;
            bool colour = type == TextureImporterType.Default && !name.EndsWith("_Finish");
            if (im.textureType != type || im.sRGBTexture != colour || im.anisoLevel != 8)
            {
                im.textureType = type;
                im.sRGBTexture = colour;
                im.anisoLevel = 8;
                im.maxTextureSize = 2048;
                im.textureCompression = TextureImporterCompression.CompressedHQ;
                im.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        static Material Mat(string name, string shader = "Wolf/Town")
        {
            string path = $"{Dir}/Town{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m) return m;
            m = new Material(Shader.Find(shader));
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        static void Looks()
        {
            foreach (var s in Surfaces)
                foreach (string kind in s.name == "Oak" ? new[] { "", "Indoors" } : s.name is "Boards" or "Cloth" or "Embers" ? new[] { "" } : new[] { "", "Snow" })
                {
                    var m = Mat(s.name + kind);
                    m.SetTexture("_BaseMap", Tex(s.map));
                    m.SetTexture("_BumpMap", Tex(s.map + "_Normal"));
                    m.SetTexture("_Finish", Tex(s.map + "_Finish"));
                    m.SetVector("_Size", s.size);
                    m.SetFloat("_BumpScale", s.bump);
                    m.SetFloat("_Shine", s.shine);
                    m.SetColor("_BaseColor", s.tint);
                    m.SetFloat("_Frost", kind == "Snow" ? .85f : 0);
                    m.SetFloat("_Roofed", kind == "Indoors" ? .93f : 0);
                    m.SetColor("_Bounce", new Color(.052f, .033f, .021f));
                    bool rushes = s.name == "Boards";
                    m.SetTexture("_Over", Tex(rushes ? "TownRush" : "TownMoss"));
                    m.SetTexture("_OverBump", Tex(rushes ? "TownRush_Normal" : "TownMoss_Normal"));
                    m.SetFloat("_OverSize", rushes ? 2 : 1);
                    m.SetFloat("_Weave", s.name == "Cloth" ? 95 : 0);
                    if (s.name == "Embers") { m.SetTexture("_GlowMap", Tex("TownEmbers_Glow")); m.SetFloat("_Glow", 5); }
                    m.enableInstancing = true;
                    EditorUtility.SetDirty(m);
                }
            foreach (string kind in new[] { "", "Snow" })
            {
                var iron = Mat("Iron" + kind);
                var forged = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Wolf/Art/Field/shield_iron_52524F_37.mat");
                iron.SetTexture("_BaseMap", forged.GetTexture("_BaseMap"));
                iron.SetTexture("_BumpMap", forged.GetTexture("_BumpMap"));
                iron.SetVector("_Size", new Vector4(1, 1));
                iron.SetColor("_BaseColor", new Color(.24f, .225f, .21f));
                iron.SetFloat("_Metallic", .55f);
                iron.SetFloat("_Shine", .42f);
                iron.SetColor("_Bounce", new Color(.052f, .033f, .021f));
                EditorUtility.SetDirty(iron);
            }
            var wax = Mat("Wax", "Universal Render Pipeline/Lit");
            wax.color = new Color(.78f, .68f, .48f);
            wax.SetFloat("_Smoothness", .45f);
            wax.EnableKeyword("_EMISSION");
            wax.SetColor("_EmissionColor", new Color(.16f, .085f, .025f));
            var flame = Mat("Flame", "Universal Render Pipeline/Unlit");
            flame.color = new Color(4.6f, 2.5f, .85f);
            Mat("Shaft", "Wolf/Shaft").SetFloat("_Strength", .058f);
        }

        // ---- the models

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
                foreach (string name in Surfaces.Select(s => s.name).Concat(new[] { "Iron", "Wax", "Flame", "Shaft" }))
                    im.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), name), AssetDatabase.LoadAssetAtPath<Material>($"{Dir}/Town{name}.mat"));
                if (EditorUtility.IsDirty(im)) im.SaveAndReimport();
            }
        }

        static Transform Put(string model, Transform parent, V at, Quaternion turn, V size, string look = "")
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>($"{Dir}/{model}.fbx"), parent);
            var t = go.transform;
            t.SetPositionAndRotation(at, turn);
            t.localScale = size;
            var drawn = go.GetComponentsInChildren<MeshRenderer>();
            if (look != "")
                foreach (var r in drawn)
                    r.sharedMaterials = r.sharedMaterials.Select(m => AssetDatabase.LoadAssetAtPath<Material>($"{Dir}/{m.name}{look}.mat") ?? m).ToArray();
            if (!go.TryGetComponent(out LODGroup group)) return t;
            // Near: every peg and straw. Then the same house without them, then its shape.
            float[] shares = model == "Table" ? new[] { .16f, .02f } : model == "KingHall" ? new[] { .5f, .18f, .01f } : new[] { .40f, .13f, .012f };
            group.SetLODs(shares.Select((share, i) => new LOD(share, drawn.Where(r => r.name.EndsWith("LOD" + i)).ToArray<Renderer>())).ToArray());
            group.RecalculateBounds();
            return t;
        }

        // ---- what stands where, read from the level's own walls

        static bool Under(Shelter s, V p) => Mathf.Abs(p.x - s.At.x) < s.W / 2 && p.z > s.At.z - s.D / 2 - .2f && p.z < s.At.z + s.D / 2;
        static bool Near(float a, float b, float by = .06f) => Mathf.Abs(a - b) < by;

        internal static List<Shelter> Shelters(Transform plants)
        {
            var walls = plants.Cast<Transform>().ToArray();
            var sides = walls.Where(t => t.name == "Side wall").ToArray();
            var fronts = walls.Where(t => t.name == "Front").ToArray();
            var list = new List<Shelter>();
            foreach (var back in walls.Where(t => t.name == "Back wall"))
            {
                V size = back.localScale, p = back.position;
                var side = sides.First(t => Near(Mathf.Abs(t.position.x - p.x), size.x / 2) && Near(t.position.z + t.localScale.z / 2, p.z));
                float d = side.localScale.z;
                var s = new Shelter { At = new V(p.x, p.y - size.y / 2, p.z - d / 2), W = size.x, D = d, H = size.y };
                s.Open = !fronts.Any(t => Near(t.position.z, s.At.z - d / 2) && Near(Mathf.Abs(t.position.x - p.x), size.x / 4));
                s.Stone = !back.GetComponent<MeshRenderer>().sharedMaterial.name.StartsWith("medieval_wood");
                list.Add(s);
            }
            foreach (var t in walls)
                if (t.name is "Back wall" or "Side wall" or "Front" or "Hall front" or "Carved oak" or "Oak floor" ||
                    t.name == "Door" && list.Any(s => !s.Open && Near(t.position.x, s.At.x) && Near(t.position.z, s.At.z - s.D / 2 - .23f))) Hide(t);
            return list;
        }

        static void Hide(Transform t) { if (t.TryGetComponent(out MeshRenderer r)) r.enabled = false; }

        static bool Siege(V p) => p.x > 350 && p.x < 450;

        static void Raise(Shelter s, Transform root, List<(V at, int kind)> kinds, bool snow)
        {
            if (s.W > 15) { Put("KingHall", root, s.At, Quaternion.identity, V.one); return; }
            if (s.Open)
            {
                var (name, w, d, h) = s.W > 10.5f ? s.Stone ? ("SiegeHallStone", 12f, 7f, 5f) : ("SiegeHall", 11f, 7f, 5f) : s.Stone ? ("Minster", 10f, 14f, 6f) : ("Shed", 8f, 9f, 3.4f);
                Put(name, root, s.At, Quaternion.identity, new V(s.W / w, s.H / h, s.D / d), snow ? "Snow" : "");
                return;
            }
            int kind = 4;
            if (!s.Stone)
            {
                // The kind its near neighbours use least; the nearer, the more it counts.
                var cost = new float[4];
                foreach (var (at, k) in kinds) if (k < 4) cost[k] += 1 / (1 + (at - s.At).sqrMagnitude * .01f);
                kind = System.Array.IndexOf(cost, cost.Min());
            }
            kinds.Add((s.At, kind));
            // The models' street side is -x: turn it to the road.
            float road = Siege(s.At) ? Mathf.Round((s.At.x - 370) / 30) * 30 + 370 : 0;
            Put("House" + "ABCDS"[kind], root, s.At, Quaternion.identity, new V(s.W / 6 * (s.At.x < road ? -1 : 1), s.H / 2.95f, s.D / 7), snow ? "Snow" : "");
        }

        // ---- the merged town mesh, less the old buildings, in parts the camera can leave out

        static bool Old(TownPieces.Piece p, string mat, List<Shelter> homes, List<V> tables)
        {
            V c = p.Box.center, size = p.Box.size;
            bool timber = mat.StartsWith("knotted_pine_bark") || mat.StartsWith("medieval_wood"), plain = p.Tris == 12;
            if (timber && plain && size.y is > .6f and < .9f && tables.Any(t => Near(Mathf.Abs(c.x - t.x), 1.22f, .1f) && Near(Mathf.Abs(c.z - t.z), .325f, .1f))) return true;
            if ((timber || mat.StartsWith("dark_wooden_planks")) && plain && size.y > .15f && Mathf.Abs(c.x + 18) < 2.5f && Near(c.z, -26)) return true;   // the cellar's front
            if (CampRefit.Replaces(p, mat)) return true;
            foreach (var s in homes)
            {
                V o = c - s.At;
                float x = Mathf.Abs(o.x), z = Mathf.Abs(o.z);
                if (x > s.W / 2 + .8f || z > s.D / 2 + 1.1f || o.y < 0 || o.y > s.H + s.W * .28f + .5f) continue;
                if (s.W > 15)
                {
                    if (mat == "M_Gold" && plain) return true;                                  // the lozenges
                    if (!timber && !mat.StartsWith("thatch") || !plain && !(p.Tris == 36 && size.y > 4.5f)) continue;
                    if (size.x < .3f && size.z < .3f && size.y < .1f && c.y > .8f) continue;           // the squares of the tafl board
                    return true;
                }
                if (p.Tris != 12 && p.Tris != 36) continue;
                if (o.y > s.H - .4f && (timber || mat.StartsWith("thatch") || mat.StartsWith("mossy") || !mat.StartsWith("M_") && size.z > s.D)) return true;  // roof and gables
                if (!timber) continue;
                if (x > s.W / 2 - .1f && Near(size.y, s.H, .1f)) return true;                         // posts
                if (!s.Open && z > s.D / 2 && z < s.D / 2 + .35f && Near(x, s.W * .31f, .8f) && o.y < 2.3f) return true;  // windows
            }
            return false;
        }

        static void Strip(GameObject craft, List<Shelter> homes, Transform plants, Transform root)
        {
            var whole = AssetDatabase.LoadAssetAtPath<Mesh>(Whole);
            var mats = craft.GetComponent<MeshRenderer>().sharedMaterials;
            if (!AssetDatabase.IsValidFolder($"{Dir}/Craft")) AssetDatabase.CreateFolder(Dir, "Craft");
            var pieces = TownPieces.Of(whole, out var owner);
            var tables = plants.Cast<Transform>().Where(t => t.name == "Trestle").Select(t => t.position).ToList();
            var gone = pieces.Select(p => Old(p, mats[p.Sub].name, homes, tables)).ToArray();
            var at = whole.vertices; var normals = whole.normals; var tangents = whole.tangents; var uvs = whole.uv;
            var cells = new SortedDictionary<(int x, int z), List<int>[]>();
            int dropped = 0;
            for (int sub = 0; sub < owner.Length; sub++)
            {
                var tri = whole.GetTriangles(sub);
                for (int i = 0; i < owner[sub].Length; i++)
                {
                    int id = owner[sub][i];
                    if (gone[id]) { dropped++; continue; }
                    V c = pieces[id].Box.center;
                    var key = (Mathf.RoundToInt(c.x / Cell), Mathf.RoundToInt(c.z / Cell));
                    if (!cells.TryGetValue(key, out var lists)) cells[key] = lists = new List<int>[owner.Length];
                    (lists[sub] ??= new List<int>()).AddRange(new[] { tri[i * 3], tri[i * 3 + 1], tri[i * 3 + 2] });
                }
            }
            var kept = new HashSet<string>();
            foreach (var (key, lists) in cells)
            {
                var map = new Dictionary<int, int>();
                var from = new List<int>();
                // The old object keeps the middle part and its whole list of materials (empty where unused), so a second run reads the same names.
                bool middle = key == (0, 0);
                var used = Enumerable.Range(0, lists.Length).Where(k => middle || lists[k] != null).ToArray();
                foreach (int k in used)
                    for (int i = 0; i < (lists[k] ??= new List<int>()).Count; i++)
                    {
                        if (!map.TryGetValue(lists[k][i], out int v)) { map[lists[k][i]] = v = from.Count; from.Add(lists[k][i]); }
                        lists[k][i] = v;
                    }
                var part = new Mesh { name = $"Craft_{key.x}_{key.z}", indexFormat = from.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
                part.SetVertices(from.Select(i => at[i]).ToList());
                part.SetNormals(from.Select(i => normals[i]).ToList());
                part.SetTangents(from.Select(i => tangents[i]).ToList());
                part.SetUVs(0, from.Select(i => uvs[i]).ToList());
                part.subMeshCount = used.Length;
                for (int k = 0; k < used.Length; k++) part.SetTriangles(lists[used[k]], k);
                part.RecalculateBounds();
                string path = $"{Dir}/Craft/{part.name}.asset";
                kept.Add(path);
                var asset = AssetDatabase.LoadAssetAtPath<Mesh>(path);
                if (asset) { EditorUtility.CopySerialized(part, asset); part = asset; } else AssetDatabase.CreateAsset(part, path);
                var go = middle ? craft : new GameObject(part.name, typeof(MeshFilter), typeof(MeshRenderer));
                if (!middle) go.transform.SetParent(root, false);
                go.GetComponent<MeshFilter>().sharedMesh = part;
                go.GetComponent<MeshRenderer>().sharedMaterials = used.Select(k => mats[k]).ToArray();
            }
            foreach (string old in Directory.GetFiles($"{Dir}/Craft", "*.asset").Select(p => p.Replace('\\', '/'))) if (!kept.Contains(old)) AssetDatabase.DeleteAsset(old);
            Debug.Log($"[Town] {dropped} triangles of the old buildings left out, {gone.Count(g => g)} pieces of {pieces.Count}; the rest in {cells.Count} parts");
        }
        const string Whole = "Assets/_Wolf/Art/Steading/CourtCraft.asset";

        static Transform[] Fires(Transform siege) => siege.Cast<Transform>().Where(t => t.GetComponent<Light>() || t.GetComponent<ParticleSystem>()).ToArray();
        static bool On(Shelter s, V fire) => !s.Open && Near(fire.z, s.At.z) && Mathf.Abs(fire.x - s.At.x) < 3;

        /// <summary>Lifts the fires on the siege's roofs out of the new, thicker thatch.</summary>
        static void Eaves(List<Shelter> homes, Transform siege)
        {
            const float old = 4.23f, lift = .62f;     // where the level lit its burning eaves
            var fires = Fires(siege);
            foreach (var light in fires.Where(t => t.name == "Burning eaves" && Near(t.position.y, old) && homes.Any(s => On(s, t.position))).ToArray())
            {
                V at = light.position;
                foreach (var t in fires.Where(t => Mathf.Abs(t.position.x - at.x) < .3f && Mathf.Abs(t.position.z - at.z) < .3f)) t.position += V.up * lift;
            }
        }

        /// <summary>The hall burned in a row across its gable; now its fires climb the edge of the new roof.</summary>
        static void Gable(Transform hall)
        {
            float[] xs = { -6.6f, -4.3f, 2.6f, 4.6f, 6.8f };
            foreach (var t in Fires(hall).Where(t => Near(t.position.z, 12.66f, .1f)))
            {
                int i = Mathf.Clamp(Mathf.RoundToInt((t.position.x + 6) / 3), 0, 4);
                V from = new(-6 + 3 * i, 7.23f - Mathf.Abs(2 - i) * .81f, 12.66f), to = new(xs[i], 5.05f + (8 - Mathf.Abs(xs[i])) * .8f, 11.95f);
                t.position += to - from;
            }
        }

        /// <summary>The two red robes were painted brighter than cloth can be and seemed to shine by tallow light. Other towns wear them too, so this one gets its own.</summary>
        static void Robes(GameObject[] roots)
        {
            foreach (var (bright, own, tint) in new[] { ("Noble2", "TownRobe", new Color(.52f, .33f, .28f)), ("Noble0", "TownRobeRed", new Color(.62f, .50f, .47f)) })
            {
                string from = $"Assets/_Wolf/Art/Folk/{bright}.mat", path = $"{Dir}/{own}.mat";
                var old = AssetDatabase.LoadAssetAtPath<Material>(from);
                var robe = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (!robe) AssetDatabase.CreateAsset(robe = new Material(old), path);
                robe.shader = old.shader;
                robe.CopyPropertiesFromMaterial(old);   // cloth as everybody else wears it, only duller
                robe.SetColor("_BaseColor", tint);
                EditorUtility.SetDirty(robe);
                foreach (var r in roots.Where(g => g).SelectMany(g => g.GetComponentsInChildren<Renderer>(true)))
                    if (r.sharedMaterials.Contains(old)) r.sharedMaterials = r.sharedMaterials.Select(m => m == old ? robe : m).ToArray();
            }
        }

        /// <summary>No grass under a roof: neither in the meadow's map nor as single tufts. Sow the meadows first, then run this.</summary>
        static void Bare(List<Shelter> homes, Transform plants, GameObject[] roots)
        {
            foreach (var meadow in roots.Where(g => g).SelectMany(g => g.GetComponentsInChildren<Meadow>(true)))
            {
                var map = meadow.Ground;
                var pixels = map.GetPixels32();
                bool cut = false;
                for (int i = 0; i < pixels.Length; i++)
                    if (pixels[i].r > 0 && homes.Any(s => Under(s, new V(meadow.Area.x + (i % map.width + .5f) / map.width * meadow.Area.z, 0, meadow.Area.y + (i / map.width + .5f) / map.height * meadow.Area.w)))) { pixels[i].r = 0; cut = true; }
                if (!cut) continue;
                map.SetPixels32(pixels);
                map.Apply(false, false);
                EditorUtility.SetDirty(map);
            }
            foreach (Transform t in plants)
                if ((t.name.StartsWith("Grass") || t.name.StartsWith("Fern")) && homes.Any(s => Under(s, t.position)))
                    foreach (var r in t.GetComponentsInChildren<Renderer>()) r.enabled = false;
        }

        // ---- fire and smoke in the king's hall

        static void Hearths(Transform root, Transform plants, GameObject[] roots)
        {
            var fires = new List<Light>();
            Light Lamp(string name, V at, float intensity, float range, Color colour, bool shadows)
            {
                var light = HaldwickBuilder.Fire(name, root, at, intensity, range).GetComponent<Light>();
                light.color = colour;
                light.shadows = shadows ? LightShadows.Soft : LightShadows.None;
                light.shadowStrength = .82f;
                light.shadowNearPlane = .35f;
                fires.Add(light);
                return light;
            }
            var ember = new Color(1, .60f, .31f);
            var tallow = new Color(1, .74f, .47f);
            foreach (int s in new[] { -1, 1 })
            {
                V hearth = Hall + new V(s * 4, .16f, 1.1f);
                var fire = LevelDetail.Flame(hearth, .38f, 1.9f, .32f, root);
                LevelDetail.FireMotion(fire);
                LevelDetail.Drift("Hearth smoke", hearth + V.up * .5f, new V(.4f, 1.8f, .1f), new Color(.34f, .31f, .28f, .035f), new Color(.24f, .23f, .22f, .02f), 3, 6.5f, .9f, 2.6f, .75f, .10f, root);
                Lamp("Hearth light", hearth + V.up * .75f, 5.2f, 12, ember, true);
                Lamp("Crown light", Hall + new V(s * 3.4f, 3.75f, -.6f), 5, 11.5f, tallow, false);
                Lamp("High seat light", Hall + new V(s * 2.08f, 2.05f, 7.0f), 1.5f, 5.5f, tallow, false);
            }
            foreach (Transform t in root) if (t.name == "Minster")
            {
                Lamp("Altar light", t.position + new V(0, 2.9f, 3.4f), 4.2f, 11, tallow, false);
                Lamp("Nave light", t.position + new V(0, 2.8f, -2.6f), 4.6f, 9, tallow, false);
            }
            Lamp("Door light", Hall + new V(0, 3.2f, -7.75f), 2.6f, 8, tallow, false);
            foreach (Transform t in plants)
                if (t.name == "Tallow light" && Mathf.Abs(t.position.x) < 2 && Near(t.position.z, 24))
                {
                    var light = t.GetComponent<Light>();
                    light.intensity = 1.1f;
                    light.color = tallow;
                    light.range = 4.5f;
                }
            var flicker = roots.Where(g => g).SelectMany(g => g.GetComponentsInChildren<Firelight>(true)).First();
            flicker.Fires = flicker.Fires.Where(l => l).Concat(fires).ToArray();
            Put("HallShaft", root, Hall, Quaternion.identity, V.one);
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>())
                if (r.sharedMaterial.name == "TownShaft") { r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; }
        }
    }
}
