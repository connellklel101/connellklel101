using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Wolf.Combat;
using Wolf.Player;
using Wolf.UI;
using Wolf.World;
using F = Wolf.EditorTools.PlaceholderFigures;

namespace Wolf.EditorTools
{
    /// <summary>
    /// Builds L_haldwick_867, the Prologue's burh in greybox (act1-missions 4.3-4.12, world-and-hubs 9): the hall (40 x 15 m,
    /// two rows of six pillars, the hearth, the dais and high table, the blue boar tapestry), the passage behind it, the
    /// kitchen passage and bakehouse, the yard (well, bower, chapel, stables, kennels, weaving shed, woodpile) inside
    /// the palisade, and the postern to the ravine path. People are placeholder figures. The story runs from the Saga;
    /// the mission director plays its beats here. Batch: -executeMethod Wolf.EditorTools.HaldwickBuilder.BuildBatch
    /// </summary>
    public static partial class HaldwickBuilder
    {
        public const string ScenePath = "Assets/_Wolf/Scenes/Levels/act1/L_haldwick_867.unity";
        const string ChildPath = "Assets/_Wolf/Content/Player/LocomotionDef_Child.asset";
        const float WallH = 4.5f, T = 0.5f;

        [MenuItem("Wolf/Levels/Build Haldwick 867")]
        public static void Build()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            // Load after NewScene: a new scene unloads unused assets, and a reference held across it saves as null.
            var kit = new SandboxKit();
            var panel = StorySandboxBuilder.PanelSettingsAsset();
            var cutscenes = StorySandboxBuilder.ImportCutscenes();
            var child = ChildLocomotion();
            var stone = SandboxKit.Mat("M_Stone", new Color(0.4f, 0.4f, 0.42f), 0.1f);
            var timber = SandboxKit.Mat("M_Timber", new Color(0.32f, 0.22f, 0.14f), 0.1f);
            var floor = SandboxKit.Mat("M_HallFloor", new Color(0.36f, 0.3f, 0.22f), 0.05f);
            var earth = SandboxKit.Mat("M_YardEarth", new Color(0.3f, 0.29f, 0.24f), 0.05f);
            var thatch = SandboxKit.Mat("M_Thatch", new Color(0.5f, 0.42f, 0.25f), 0.05f);

            Lighting();
            var world = SandboxKit.Group("Haldwick");
            SandboxKit.Block(PrimitiveType.Cube, "Ground", world, new Vector3(-10f, -0.5f, -20f), new Vector3(140f, 1f, 110f), earth);

            Hall(world, kit, stone, timber, floor);
            var people = SandboxKit.Group("People", world);
            var talks = HallPeople(people);
            Yard(world, kit, stone, timber, thatch);
            var watch = SandboxKit.Group("Watch", people);
            var watchmen = Watchmen(watch);

            // The player: child Aldric on the dais beside his father, as the feast opens.
            var start = new Vector3(1.2f, 0.25f, 16.4f);
            var facing = Quaternion.Euler(0f, 180f, 0f);
            var cam = SandboxKit.MainCamera(start + facing * new Vector3(0f, 1.6f, -3.6f), facing * Quaternion.Euler(12f, 0f, 0f));
            var player = kit.Player(start, facing, cam.transform, child);
            Childlike(player);
            UnityEngine.Object.DestroyImmediate(player.transform.Find("Visual").gameObject);
            var aldric=F.Person("Visual",player.transform,Vector3.zero,0,child.Height,F.Haldwick);
            UnityEngine.Object.DestroyImmediate(aldric.GetComponentInChildren<Collider>());
            player.GetComponent<Combatant>().HasShield=false;
            var camRig = SandboxKit.CameraRig(player);
            var target = camRig.GetComponentInChildren<CameraTarget>();
            if (target != null) target.ShoulderHeight = child.Height * 0.85f;
            var interaction = player.AddComponent<InteractionSystem>();
            interaction.Input = player.GetComponent<PlayerInputReader>();

            // The story and the mission.
            var runner = StorySandboxBuilder.StoryRig(panel, cutscenes, null);
            var mission = new GameObject("Mission").AddComponent<MissionDirector>();
            mission.Runner = runner;
            mission.Player = player.transform;
            mission.Motor = player.GetComponent<LocomotionMotor>();
            mission.CameraTarget = target;
            mission.LeaveTo = Wolf.Session.SessionFlow.TrainingLevel;
            mission.LeaveOn = new[] { "dlg_pro_montage_871" };
            mission.Objectives = Objectives(mission.transform, talks).ToArray();
            mission.Spawns = Spawns(mission.transform).ToArray();
            YardStealth(mission, watchmen);
            Raid(world, mission, watch.gameObject);
            HouseFinish.Postern(world);
            Fall(world, people, cam, mission);

            Hud(kit, panel, mission, interaction);

            SandboxBuilder.EnsureFolder(ScenePath.Substring(0, ScenePath.LastIndexOf('/')));
            LevelDetail.Finish("Haldwick");
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuild(ScenePath);
            Debug.Log("[Level] built " + ScenePath + " with " + mission.Objectives.Length + " objective(s) and " + mission.Spawns.Length + " spawn(s)");
        }

        internal static void Hud(SandboxKit kit, PanelSettings panel, MissionDirector mission, InteractionSystem interaction)
        {
            var hudGo = new GameObject("Hud", typeof(UIDocument), typeof(HudScreen));
            var doc = hudGo.GetComponent<UIDocument>();
            doc.panelSettings = panel;
            doc.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/_Wolf/UI/Hud/Hud.uxml");
            doc.sortingOrder = -1; // under the dialogue screen
            if (doc.visualTreeAsset == null) throw new Exception("Assets/_Wolf/UI/Hud/Hud.uxml is missing");
            var hud = hudGo.GetComponent<HudScreen>();
            hud.Director = mission;
            hud.Interaction = interaction;
            hud.Actions = kit.Controls;
        }

        public static void BuildBatch()
        {
            try
            {
                Build();
                AssetDatabase.SaveAssets();
                EditorApplication.Exit(0);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                EditorApplication.Exit(1);
            }
        }

        // ---- the player ----

        static LocomotionDef ChildLocomotion()
        {
            var def = AssetDatabase.LoadAssetAtPath<LocomotionDef>(ChildPath);
            if (def != null) return def;
            def = LocomotionDef.Child(); // the design's numbers; tuning happens in the asset from here on
            SandboxBuilder.EnsureFolder(ChildPath.Substring(0, ChildPath.LastIndexOf('/')));
            AssetDatabase.CreateAsset(def, ChildPath);
            return def;
        }

        /// <summary>Aldric at ten cannot fight (act1 4.3): no blade, no shield, no combat or lock-on.</summary>
        static void Childlike(GameObject player)
        {
            foreach (var name in new[] { "WeaponPivot", "Shield" })
            {
                var t = player.transform.Find(name);
                if (t != null) t.gameObject.SetActive(false);
            }
            var combat = player.GetComponent<PlayerCombat>();
            if (combat != null) combat.enabled = false;
            var lockOn = player.GetComponent<LockOnService>();
            if (lockOn != null) lockOn.enabled = false;
        }

        // ---- light ----

        static void Lighting()
        {
            var moon = SandboxKit.Sun();
            moon.name = "Moon";
            moon.intensity = 0.35f;
            moon.color = new Color(0.62f, 0.7f, 0.9f);
            moon.transform.rotation = Quaternion.Euler(35f, 140f, 0f);
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.16f, 0.18f, 0.26f);
            RenderSettings.ambientEquatorColor = new Color(0.12f, 0.11f, 0.12f);
            RenderSettings.ambientGroundColor = new Color(0.06f, 0.05f, 0.05f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = 0.012f;
            RenderSettings.fogColor = new Color(0.07f, 0.08f, 0.11f);
        }

        internal static GameObject Fire(string name, Transform parent, Vector3 at, float intensity, float range)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = at;
            var l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = new Color(1f, 0.62f, 0.32f);
            l.intensity = intensity;
            l.range = range;
            l.shadows = LightShadows.None;
            return go;
        }

        // ---- the hall ----

        /// <summary>A straight wall from (x0, z0) to (x1, z1), on the ground.</summary>
        static void Wall(string name, Transform parent, float x0, float z0, float x1, float z1, Material m, float height = WallH, float thick = T)
        {
            var a = new Vector3(x0, 0f, z0);
            var b = new Vector3(x1, 0f, z1);
            float len = Vector3.Distance(a, b);
            var mid = (a + b) * 0.5f + Vector3.up * height * 0.5f;
            var rot = Quaternion.LookRotation(b - a);
            SandboxKit.Block(PrimitiveType.Cube, name, parent, mid, rot, new Vector3(thick, height, len + thick), m);
        }

        static void Hall(Transform world, SandboxKit kit, Material stone, Material timber, Material floor)
        {
            var hall = SandboxKit.Group("Hall", world);
            SandboxKit.Block(PrimitiveType.Cube, "Floor", hall, new Vector3(0f, 0f, 0f), new Vector3(15f, 0.04f, 40f), floor, false);
            // Walls: the great door in the south, the gap behind the dais's east end into the tapestry passage.
            Wall("Wall_W", hall, -7.5f, -20f, -7.5f, 20f, timber);
            Wall("Wall_E", hall, 7.5f, -20f, 7.5f, 21.75f, timber);
            Wall("Wall_S_W", hall, -7.5f, -20f, -1.4f, -20f, timber);
            Wall("Wall_S_E", hall, 1.4f, -20f, 7.5f, -20f, timber);
            Wall("Wall_N", hall, -7.5f, 20f, 5.6f, 20f, timber);
            SandboxKit.Block(PrimitiveType.Cube, "GreatDoor_Lintel", hall, new Vector3(0f, 3.4f, -20f), new Vector3(2.8f, 2.2f, T), timber);
            SandboxKit.Block(PrimitiveType.Cube, "TapestryGap_Lintel", hall, new Vector3(6.55f, 3.4f, 20f), new Vector3(2.1f, 2.2f, T), timber);

            // Pillars, the hearth and its fire.
            foreach (float x in new[] { -3.8f, 3.8f })
                foreach (float z in new[] { -15f, -9f, -3f, 3f, 9f, 15f })
                    SandboxKit.Block(PrimitiveType.Cylinder, "Pillar", hall, new Vector3(x, WallH * 0.5f, z), new Vector3(0.6f, WallH * 0.5f, 0.6f), timber);
            SandboxKit.Block(PrimitiveType.Cube, "Hearth", hall, new Vector3(0f, 0.12f, 0f), new Vector3(1.4f, 0.25f, 8f), stone);
            SandboxKit.Block(PrimitiveType.Cube, "Embers", hall, new Vector3(0f, 0.27f, 0f), new Vector3(0.9f, 0.06f, 7.2f), F.Flame, false);
            Fire("HearthFire_N", hall, new Vector3(0f, 1.2f, 2.5f), 4f, 16f);
            Fire("HearthFire_S", hall, new Vector3(0f, 1.2f, -2.5f), 4f, 16f);
            Fire("Torch_Dais", hall, new Vector3(-6.8f, 2.6f, 15f), 1.6f, 9f);
            Fire("Torch_Door", hall, new Vector3(-6.8f, 2.6f, -16f), 1.6f, 9f);

            // The dais and high table at the north end; the tapestry on the wall behind it.
            SandboxKit.Block(PrimitiveType.Cube, "Dais", hall, new Vector3(0f, 0.12f, 18f), new Vector3(15f, 0.25f, 4f), timber);
            Table("HighTable", hall, new Vector3(0f, 0.25f, 17.4f), 10f, timber);
            var tapestry = SandboxKit.Block(PrimitiveType.Cube, "Tapestry", hall, new Vector3(-0.5f, 2.5f, 19.72f), new Vector3(10f, 3f, 0.04f), F.Haldwick, false);
            SandboxKit.Block(PrimitiveType.Cube, "Boar", tapestry.transform.parent, new Vector3(-0.5f, 2.6f, 19.68f), new Vector3(2.4f, 1.2f, 0.03f), F.Gold, false);

            // Trestles and benches down both long walls.
            foreach (float side in new[] { -1f, 1f })
                foreach (float z in new[] { -12f, -4f, 4f, 11f })
                {
                    Table("Trestle", hall, new Vector3(5.5f * side, 0f, z), 6f, timber, along: true);
                    SandboxKit.Block(PrimitiveType.Cube, "Bench", hall, new Vector3(4.55f * side, 0.22f, z), new Vector3(0.45f, 0.44f, 6f), timber);
                    SandboxKit.Block(PrimitiveType.Cube, "Bench", hall, new Vector3(6.6f * side, 0.22f, z), new Vector3(0.45f, 0.44f, 6f), timber);
                }

            // Shields hung on the long walls over the benches, in Haldwick's blue and bone (props: viking-game/art/sculta).
            foreach (float side in new[] { -1f, 1f })
                foreach (float z in new[] { -12f, -4f, 4f, 11f })
                    PropModels.Shield("WallShield", hall, new Vector3(7.21f * side, 2.9f, z), Quaternion.Euler(0f, -90f * side, 0f),
                        z > 0f == side > 0f ? F.Haldwick : PropModels.Bone, z > 0f == side > 0f ? PropModels.Bone : F.Haldwick);

            // Behind the tapestry: the passage (the solar stair, barred, at its east end), then the kitchen passage
            // down the west side to the bakehouse and the yard.
            var back = SandboxKit.Group("BackPassages", world);
            SandboxKit.Block(PrimitiveType.Cube, "Passage_Floor", back, new Vector3(-1.6f, 0f, 20.9f), new Vector3(18.4f, 0.04f, 1.7f), floor, false);
            Wall("Passage_N", back, -10.75f, 21.75f, 7.5f, 21.75f, timber);
            SandboxKit.Block(PrimitiveType.Cube, "SolarStair_Door", back, new Vector3(7.05f, 1.1f, 20.95f), new Vector3(0.3f, 2.2f, 1.3f), F.Wood);
            Wall("Kitchen_W", back, -10.75f, -20f, -10.75f, -17.2f, timber);
            Wall("Kitchen_W2", back, -10.75f, -15f, -10.75f, 21.75f, timber);
            SandboxKit.Block(PrimitiveType.Cube, "Kitchen_Floor", back, new Vector3(-9.2f, 0f, 0.9f), new Vector3(2.8f, 0.04f, 41.8f), floor, false);
            var bake = SandboxKit.Group("Bakehouse", world);
            Wall("Bake_N", bake, -20.5f, -12f, -10.75f, -12f, stone);
            Wall("Bake_W", bake, -20.5f, -20f, -20.5f, -12f, stone);
            Wall("Bake_S_W", bake, -20.5f, -20f, -16.2f, -20f, stone);
            Wall("Bake_S_E", bake, -14.6f, -20f, -10.75f, -20f, stone);
            SandboxKit.Block(PrimitiveType.Cube, "Oven", bake, new Vector3(-18.5f, 0.8f, -14f), new Vector3(2.4f, 1.6f, 2.4f), stone);
            Fire("Oven_Glow", bake, new Vector3(-18.5f, 1.2f, -15.6f), 1.2f, 6f);
            var sacks=SandboxKit.Block(PrimitiveType.Cube, "Flour_Sacks", bake, new Vector3(-12.2f, 0.4f, -13.5f), new Vector3(1.2f, 0.8f, 1.2f), F.Collar);
            HarvestImport.Fit(sacks,"FlourBundles","Field/poly_wool_herringbone_BAA375_15");
        }

        /// <summary>A table: a top at child-chest height on two trestle legs. <paramref name="along"/>: long on z.</summary>
        static void Table(string name, Transform parent, Vector3 at, float length, Material m, bool along = false)
        {
            var size = along ? new Vector3(1.1f, 0.08f, length) : new Vector3(length, 0.08f, 1.1f);
            var t = SandboxKit.Block(PrimitiveType.Cube, name, parent, at + new Vector3(0f, 0.76f, 0f), size, m);
            var legOff = along ? new Vector3(0f, 0f, length * 0.4f) : new Vector3(length * 0.4f, 0f, 0f);
            var legSize = along ? new Vector3(0.9f, 0.72f, 0.12f) : new Vector3(0.12f, 0.72f, 0.9f);
            SandboxKit.Block(PrimitiveType.Cube, name + "_Leg", parent, at + new Vector3(0f, 0.36f, 0f) + legOff, legSize, m);
            SandboxKit.Block(PrimitiveType.Cube, name + "_Leg", parent, at + new Vector3(0f, 0.36f, 0f) - legOff, legSize, m);
        }

        static SkinnedMeshRenderer Coat(GameObject dog,string model,string fur,int poses)
        {
            // The original body capsule still handles contact in front of the dais.
            foreach(var previous in dog.GetComponentsInChildren<MeshRenderer>())
                if(previous.gameObject!=dog) previous.enabled=false;
            var source=AssetDatabase.LoadAssetAtPath<GameObject>(FieldArt.Folder+model+".fbx");
            var mesh=source.GetComponentInChildren<SkinnedMeshRenderer>().sharedMesh;
            if(mesh.subMeshCount!=1 || mesh.blendShapeCount!=poses)
                throw new InvalidOperationException(model+" mesh or pose mismatch");
            var coat=FieldArt.Surface(fur,Color.white,.22f,true,false);
            coat.SetFloat("_BumpScale",1);
            EditorUtility.SetDirty(coat);
            var rest=SandboxKit.Group("Rest",dog.transform);
            rest.localRotation=Quaternion.Euler(90,180,0);
            var skin=rest.gameObject.AddComponent<SkinnedMeshRenderer>();
            skin.sharedMesh=mesh;
            skin.sharedMaterial=coat;
            var bounds=mesh.bounds;
            bounds.Expand(.17f);
            skin.localBounds=bounds;
            return skin;
        }

        internal static void FitWolf(GameObject wolf)=>Coat(wolf,"WolfStand","WolfStand",6);

        internal static void FitHwita(GameObject dog)
        {
            var skin=Coat(dog,"HwitaRest","Hwita",4);
            var mesh=skin.sharedMesh;
            const string path=FieldArt.Folder+"HwitaRest.anim";
            var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if(!clip)
            {
                clip=new AnimationClip { legacy=true,wrapMode=WrapMode.Loop };
                AssetDatabase.CreateAsset(clip,path);
            }
            void Pose(string name,params Keyframe[] keys)
            {
                if(mesh.GetBlendShapeIndex(name)<0) throw new InvalidOperationException(name);
                clip.SetCurve("",typeof(SkinnedMeshRenderer),"blendShape."+name,new AnimationCurve(keys));
            }
            Pose("Inhale",new(0,0),new(1.1f,88),new(3,0),new(4.2f,100),new(6.4f,0),
                new(7.6f,75),new(9.3f,0),new(10.6f,90),new(12.7f,0),new(14,97),new(16,0));
            Pose("Listen",new(0,0),new(3.6f,0),new(4.24f,100),new(6.4f,86),new(7.7f,0),new(16,0));
            Pose("Twitch",new(0,0),new(3.45f,0),new(3.57f,100),new(3.85f,0),new(11,0),new(11.12f,74),new(11.36f,0),new(16,0));
            Pose("Blink",new(0,0),new(2,0),new(2.08f,100),new(2.24f,0),new(7.2f,0),new(7.3f,100),new(7.46f,0),
                new(13.1f,0),new(13.18f,100),new(13.4f,0),new(16,0));
            EditorUtility.SetDirty(clip);
            var idle=skin.gameObject.AddComponent<Animation>();
            idle.AddClip(clip,clip.name);
            idle.clip=clip;
            idle.playAutomatically=true;
        }

        /// <summary>The people of the feast. Returns the four the player can walk up to, by name.</summary>
        static Dictionary<string, Interactable> HallPeople(Transform people)
        {
            var talks = new Dictionary<string, Interactable>();
            F.Person("Eadwulf", people, new Vector3(0f, 0.25f, 18.3f), 180f, 1.85f, F.Haldwick);

            F.Person("Godric_Scop", people, new Vector3(2.4f, 0f, -6.5f), 20f, 1.75f, F.Scop);


            var cenwulf = F.Person("Cenwulf", people, new Vector3(-5.6f, 0f, -17.6f), 60f, 1.85f, F.Haldwick);
            talks["cenwulf"] = Talk(cenwulf, 1.85f, "Talk to Cenwulf", "dlg_pro_scar", "");

            var leofrun = F.Person("Leofrun", people, new Vector3(-2.6f, 0.25f, 16.1f), 160f, 1.0f, F.Leofrun);
            FitHwita(F.Hound("Hwita", people, new Vector3(-1.9f, 0f, 15.3f), 230f, true)); // on the floor before the dais
            talks["leofrun"] = Talk(leofrun, 1.0f, "Crawl under the table to Leofrun", "dlg_pro_hall_leofrun", "pro_saw_leofrun");

            var osric = F.Person("Osric", people, new Vector3(2.6f, 0f, -0.4f), 250f, 1.8f, F.OsricGreen);
            F.Person("Radbod", people, new Vector3(2.9f, 0f, 0.9f), 230f, 1.7f, F.Merchant);
            talks["osric"] = Talk(osric, 1.8f, "Watch Uncle Osric", "dlg_pro_hall_osric", "pro_saw_osric");

            var bishop = F.Person("Bishop_Wigmund", people, new Vector3(5.6f, 0.25f, 18.2f), 180f, 1.7f, F.Church);
            talks["bishop"] = Talk(bishop, 1.7f, "Steal a honey cake from the bishop's end", "dlg_pro_hall_bishop", "pro_saw_bishop");
            HouseFinish.HallFeast(people);
            return talks;
        }

        static Interactable Talk(GameObject who, float height, string prompt, string sequence, string hideIf)
        {
            var it = who.AddComponent<Interactable>();
            it.Kind = InteractKind.Talk;
            it.Prompt = prompt;
            it.Sequence = sequence;
            it.HideIfFlag = hideIf;
            it.PromptAt = F.PromptPoint(who, height);
            return it;
        }

        static Interactable Clue(string name, Transform parent, Vector3 at, string prompt, string note)
        {
            var go = SandboxKit.Group(name, parent).gameObject;
            go.transform.localPosition = at;
            var it = go.AddComponent<Interactable>();
            it.Kind = InteractKind.Examine;
            it.Prompt = prompt;
            it.FoundNote = note;
            it.Reach = 1.8f;
            var p = SandboxKit.Group("PromptAt", go.transform);
            p.localPosition = new Vector3(0f, 0.8f, 0f);
            it.PromptAt = p;
            return it;
        }

        // ---- the yard ----

        static void Yard(Transform world, SandboxKit kit, Material stone, Material timber, Material thatch)
        {
            var yard = SandboxKit.Group("Yard", world);
            // The palisade: the hall and bakehouse close the north; the postern is a 2 m gap in the west wall.
            Wall("Palisade_N_W", yard, -35f, -20f, -20.5f, -20f, timber, 4f, 0.6f);
            Wall("Palisade_N_E", yard, 7.5f, -20f, 35f, -20f, timber, 4f, 0.6f);
            Wall("Palisade_E", yard, 35f, -20f, 35f, -65f, timber, 4f, 0.6f);
            Wall("Palisade_S_W", yard, -35f, -65f, -2f, -65f, timber, 4f, 0.6f);
            Wall("Palisade_S_E", yard, 2f, -65f, 35f, -65f, timber, 4f, 0.6f);
            SandboxKit.Block(PrimitiveType.Cube, "MainGate", yard, new Vector3(0f, 2f, -65f), new Vector3(4f, 4f, 0.4f), F.Wood);
            Wall("Palisade_W_N", yard, -35f, -20f, -35f, -49f, timber, 4f, 0.6f);
            Wall("Palisade_W_S", yard, -35f, -51f, -35f, -65f, timber, 4f, 0.6f);
            SandboxKit.Block(PrimitiveType.Cube, "Postern_Bar", yard, new Vector3(-35.2f, 1.1f, -51.3f), new Vector3(0.2f, 0.25f, 0.6f), F.Wood);
            Lit(Fire("Postern_Torch", yard, new Vector3(-34.4f, 2.8f, -48.6f), 1.4f, 8f), 0.8f, 6f);
            // The ravine path beyond the postern, walled by rock, ending at the drop to the beck.
            Wall("Ravine_N", yard, -35.3f, -48.2f, -60f, -47f, stone, 6f, 1f);
            Wall("Ravine_S", yard, -35.3f, -51.8f, -60f, -53f, stone, 6f, 1f);
            SandboxKit.Block(PrimitiveType.Cube, "Ravine_End", yard, new Vector3(-60.5f, 3f, -50f), new Vector3(1f, 6f, 7f), stone);

            // Buildings, landmarks first: the well at the centre, always in view.
            var well = SandboxKit.Block(PrimitiveType.Cylinder, "Well", yard, new Vector3(0f, 0.45f, -42f), new Vector3(2.4f, 0.45f, 2.4f), stone);
            SandboxKit.Block(PrimitiveType.Cube, "Well_Post_W", yard, new Vector3(-1.1f, 1.3f, -42f), new Vector3(0.15f, 1.7f, 0.15f), timber);
            SandboxKit.Block(PrimitiveType.Cube, "Well_Post_E", yard, new Vector3(1.1f, 1.3f, -42f), new Vector3(0.15f, 1.7f, 0.15f), timber);
            SandboxKit.Block(PrimitiveType.Cube, "Well_Beam", yard, new Vector3(0f, 2.15f, -42f), new Vector3(2.4f, 0.15f, 0.15f), timber, false);
            House("Bower", yard, new Vector3(16f, 0f, -25f), new Vector3(8f, 3.2f, 6f), timber, thatch);
            House("Chapel", yard, new Vector3(24f, 0f, -38f), new Vector3(12f, 4.5f, 6f), stone, thatch);
            SandboxKit.Block(PrimitiveType.Cube, "Chapel_Porch", yard, new Vector3(17.2f, 1.2f, -38f), new Vector3(1.6f, 2.4f, 2.6f), timber);
            House("Stables", yard, new Vector3(-25f, 0f, -29f), new Vector3(14f, 3.4f, 6f), timber, thatch);
            House("Kennels", yard, new Vector3(-27f, 0f, -48f), new Vector3(6f, 2f, 4f), timber, thatch);
            House("WeavingShed", yard, new Vector3(-12f, 0f, -57f), new Vector3(8f, 3f, 6f), timber, thatch);
            SandboxKit.Block(PrimitiveType.Cube, "Woodpile", yard, new Vector3(8f, 0.6f, -30f), new Vector3(3f, 1.2f, 1.4f), F.Wood);
            foreach (var at in new[] { new Vector3(-30f, 0.5f, -56f), new Vector3(-29f, 0.5f, -57.4f), new Vector3(-31.2f, 0.5f, -57.8f) })
                SandboxKit.Block(PrimitiveType.Cylinder, "Barrel", yard, at, new Vector3(0.8f, 0.5f, 0.8f), F.Wood);
            SandboxKit.Block(PrimitiveType.Cylinder, "Brazier", yard, new Vector3(0f, 0.5f, -61.5f), new Vector3(0.8f, 0.5f, 0.8f), F.Steel);
            Lit(Fire("Brazier_Fire", yard, new Vector3(0f, 1.4f, -61.5f), 2.4f, 12f), 0.9f, 7f);
            Lit(Fire("Wall_Torch_E", yard, new Vector3(34.2f, 2.8f, -40f), 1.2f, 8f), 0.8f, 6f);
            Lit(Fire("Wall_Torch_N", yard, new Vector3(-14f, 2.8f, -20.8f), 1.2f, 8f), 0.8f, 6f);
            _ = well;
        }

        /// <summary>A closed building: walls as one block, a darker roof on top. Its door is a mark on the wall.</summary>
        static void House(string name, Transform parent, Vector3 at, Vector3 size, Material walls, Material roof)
        {
            var g = SandboxKit.Group(name, parent);
            g.localPosition = at;
            SandboxKit.Block(PrimitiveType.Cube, "Walls", g, new Vector3(0f, size.y * 0.5f, 0f), size, walls);
            SandboxKit.Block(PrimitiveType.Cube, "Roof", g, new Vector3(0f, size.y + 0.4f, 0f), new Vector3(size.x + 0.6f, 0.8f, size.z + 0.6f), roof, false);
        }

        // ---- the mission: beats, encounters and spawns ----

        static List<BeatObjective> Objectives(Transform root, Dictionary<string, Interactable> talks)
        {
            var list = new List<BeatObjective>();
            var clues = SandboxKit.Group("Clues", root);

            var hall = Objective(root, "pro_b02_hall", BeatGoal.Talk, "Find Cenwulf. He promised you a lesson.");
            hall.Targets = new[] { talks["cenwulf"], talks["leofrun"], talks["osric"], talks["bishop"] };
            hall.Marker = talks["cenwulf"].PromptAt;
            list.Add(hall);

            var tapestry = Objective(root, "pro_b04_tapestry", BeatGoal.Reach, "Slip behind the tapestry after Hwita.");
            tapestry.Zone = Zone(tapestry.transform, new Vector3(2f, 1.5f, 20.95f), new Vector3(9.8f, 3f, 1.4f)); // through the gap counts
            tapestry.Marker = SandboxKit.Group("Marker", tapestry.transform);
            tapestry.Marker.localPosition = new Vector3(6.55f, 1.2f, 20f);
            list.Add(tapestry);

            var tracks = Objective(root, "pro_b05_tracks", BeatGoal.FindAll, "Follow Hwita's trail.");
            var flour = Clue("Clue_Flour", clues, new Vector3(-15.4f, 0f, -21.3f), "Look at the spilled flour", "Paw-prints in the flour, going west.");
            var bone = Clue("Clue_Bone", clues, new Vector3(-27f, 0f, -45.4f), "Look at the bone", "A gnawed bone, still wet.");
            HouseFinish.Trail(flour.transform,bone.transform);
            var bark = Clue("Clue_Well", clues, new Vector3(0f, 0f, -39.8f), "Listen at the well", "Barking, far off, by the postern.");
            tracks.Targets = new[] { flour, bone, bark };
            list.Add(tracks);

            var yard = Objective(root, "enc_pro_yard", BeatGoal.Reach, "Cross the yard to the postern. Keep to the shadows.");
            yard.Zone = Zone(yard.transform, new Vector3(-33.6f, 1.5f, -50f), new Vector3(2.8f, 3f, 4f));
            list.Add(yard);

            var escape = Objective(root, "pro_b07_escape", BeatGoal.Reach, "Run for the hall!");
            escape.Zone = Zone(escape.transform, new Vector3(0f, 1.5f, -21.8f), new Vector3(4f, 3f, 3f));
            list.Add(escape);
            return list;
        }

        static BeatObjective Objective(Transform root, string id, BeatGoal goal, string text)
        {
            var o = new GameObject("Objective_" + id).AddComponent<BeatObjective>();
            o.transform.SetParent(root, false);
            o.BeatId = id;
            o.Goal = goal;
            o.Objective = text;
            return o;
        }

        static ReachZone Zone(Transform parent, Vector3 at, Vector3 size)
        {
            var z = new GameObject("Zone").AddComponent<ReachZone>();
            z.transform.SetParent(parent, false);
            z.transform.position = at;
            z.Size = size;
            return z;
        }

        static List<SpawnPoint> Spawns(Transform root)
        {
            var g = SandboxKit.Group("Spawns", root);
            return new List<SpawnPoint>
            {
                Spawn(g, "dlg_pro_hall", new Vector3(1.5f, 0f, 13.5f), 180f, false),
                Spawn(g, "dlg_pro_tapestry", new Vector3(6.6f, 0.25f, 19.3f), 0f, false),
                Spawn(g, "dlg_pro_night", new Vector3(15.5f, 0f, -25f), 270f, true),   // inside the bower
                Spawn(g, "dlg_pro_postern", new Vector3(-33f, 0f, -50f), 270f, false),
                Spawn(g, "dlg_pro_attack", new Vector3(-33f, 0f, -50f), 90f, true),    // the raid comes through the postern
                Spawn(g, "dlg_pro_table", new Vector3(0.5f, 0.25f, 16.2f), 180f, true), // under the high table
            };
        }

        static SpawnPoint Spawn(Transform parent, string sequence, Vector3 at, float yaw, bool onEnter)
        {
            var s = new GameObject("Spawn_" + sequence).AddComponent<SpawnPoint>();
            s.transform.SetParent(parent, false);
            s.transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
            s.Sequence = sequence;
            s.OnEnter = onEnter;
            return s;
        }

        internal static void AddToBuild(string path)
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (scenes.Exists(s => s.path == path)) return;
            scenes.Add(new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
