using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Wolf.Combat;
using Wolf.Player;
using Wolf.Session;
using Wolf.Shell;
using Wolf.World;
using F = Wolf.EditorTools.PlaceholderFigures;
using static Wolf.EditorTools.SandboxKit;

namespace Wolf.EditorTools
{
    public static class SteadingBuilder
    {
        const string Path = "Assets/_Wolf/Scenes/Levels/act1/" + SessionFlow.TrainingLevel + ".unity";

        [MenuItem("Wolf/Levels/Build the steading (871)")]
        public static void Build()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var kit = new SandboxKit();
            var panel = StorySandboxBuilder.PanelSettingsAsset();
            var runner = StorySandboxBuilder.StoryRig(panel, StorySandboxBuilder.ImportCutscenes(), null);
            runner.GetComponent<DirectPlayStart>().Sequence = "dlg_pro_montage_871";
            Landscape();
            const string asset = "Assets/_Wolf/Content/Player/LocomotionDef_871.asset";
            var youth = AssetDatabase.LoadAssetAtPath<LocomotionDef>(asset);
            if (youth == null)
            {
                youth = ScriptableObject.CreateInstance<LocomotionDef>();
                youth.Height = 1.5f;
                youth.Radius = .3f;
                youth.CrouchHeight = 1;
                AssetDatabase.CreateAsset(youth, asset);
            }
            var start = new Vector3(0,.04f,-172);
            var cam = MainCamera(start + new Vector3(0,2,-4), Quaternion.Euler(12,0,0));
            var player = kit.Player(start, Quaternion.identity, cam.transform, youth);
            UnityEngine.Object.DestroyImmediate(player.transform.Find("Visual").gameObject);
            var boy = Person("Visual", player.transform, Vector3.zero, 0, youth.Height, F.Haldwick);
            UnityEngine.Object.DestroyImmediate(boy.GetComponentInChildren<Collider>());
            player.transform.Find("WeaponPivot").localPosition = new Vector3(.28f,1.14f,.1f);
            var rig = CameraRig(player);
            rig.LockOn.GetComponent<Unity.Cinemachine.CinemachineFollow>().FollowOffset = new Vector3(-3.8f,1.05f,-1.8f);
            rig.LockOn.Lens.FieldOfView = 44f;
            var mission = new GameObject("Lesson").AddComponent<MissionDirector>();
            mission.Runner = runner;
            mission.Player = player.transform;
            mission.Motor = player.GetComponent<LocomotionMotor>();
            mission.CameraTarget = rig.GetComponentInChildren<CameraTarget>();
            mission.CameraTarget.ShoulderHeight = 1.28f;
            mission.LeaveOn = new[] { "dlg_pro_montage_875" };
            mission.LeaveTo = SessionFlow.WallLevel;
            mission.EncounterKinds = new[] { "combat" };
            var lesson = mission.gameObject.AddComponent<SwordLesson>();
            lesson.Mission = mission;
            lesson.Ulfr = player.GetComponent<Combatant>();
            lesson.Ulfr.Practice = true;

            var jarl = Person("Sigtrygg", mission.transform, new Vector3(1.25f,.04f,-169), 0, 1.87f, F.Watch);
            UnityEngine.Object.DestroyImmediate(jarl.GetComponentInChildren<Collider>());
            var cc = jarl.AddComponent<CharacterController>();
            cc.height = 1.87f;
            cc.center = Vector3.up * .935f;
            cc.radius = .33f;
            jarl.AddComponent<LocomotionMotor>();
            lesson.Sigtrygg = jarl.AddComponent<Combatant>();
            lesson.Sigtrygg.Practice = true;
            jarl.AddComponent<WeaponSwing>().Owner = lesson.Sigtrygg;
            lesson.Gate = Block(PrimitiveType.Cube, "Gate", mission.transform, new Vector3(0,.6f,-10), new Vector3(5,1.2f,.18f), F.Wood);
            lesson.Gate.SetActive(false);

            var walk = Group("Walk", mission.transform).gameObject.AddComponent<BeatObjective>();
            walk.BeatId = "pro_b09_walk";
            walk.Objective = "Follow Sigtrygg to the practice yard.";
            walk.Zone = walk.gameObject.AddComponent<ReachZone>();
            walk.transform.position = new Vector3(0,1,-7);
            walk.Zone.Size = new Vector3(30,4,5);
            walk.Play = lesson;
            var spar = Group("Spar", mission.transform).gameObject.AddComponent<BeatObjective>();
            spar.BeatId = "enc_pro_training";
            spar.Play = lesson;
            mission.Objectives = new[] { walk, spar };
            HaldwickBuilder.Hud(kit, panel, mission, null);
            LevelDetail.Finish("Steading");
            if (!EditorSceneManager.SaveScene(scene, Path)) throw new Exception("Could not save " + Path);
            HaldwickBuilder.AddToBuild(Path);
            Debug.Log("[Level] built " + Path);
        }

        internal static GameObject Person(string name, Transform parent, Vector3 at, float yaw, float height, Material coat)
        {
            var actor=F.Person(name,parent,at,yaw,height,coat);
            var capsule=actor.GetComponentInChildren<CapsuleCollider>();
            float s=height/1.8f;
            capsule.center=Vector3.up*(1.02f*s);
            capsule.radius=.27f*s;
            capsule.height=.92f*s;
            return actor;
        }

        static void Landscape()
        {
            var root = Group("SigtryggSteading");
            var sun = Sun();
            sun.transform.rotation = Quaternion.Euler(34, -52, 0);
            RenderSettings.fog = true;
            RenderSettings.fogDensity = .009f;
            RenderSettings.fogColor = new Color(.7f,.78f,.85f);
            RenderSettings.ambientLight = new Color(.57f,.57f,.59f);
            var grass = Mat("M_SpringGrass", new Color(.36f,.46f,.22f), .1f);
            var mud = Mat("M_YardEarth", new Color(.3f,.29f,.24f), .05f);
            var straw = Mat("M_Thatch", new Color(.5f,.42f,.25f), .05f);
            var timber = Mat("M_Timber", new Color(.32f,.22f,.14f), .1f);
            var wood = F.Wood;
            void Box(string name, float x, float y, float z, float w, float h, float d, Material m, bool solid = true) =>
                Block(PrimitiveType.Cube, name, root, new Vector3(x,y,z), new Vector3(w,h,d), m, solid);
            Box("Fields",0,-.5f,-78,320,1,410,grass);
            Box("Track",0,.005f,-94,5,.02f,169,mud,false);
            Box("TrainingYard",0,.005f,0,30,.02f,20,mud,false);
            Box("SouthFence",0,.7f,-178,16,1.4f,.2f,wood);
            Box("NorthFence",0,.7f,10,30,1.4f,.2f,wood);
            foreach (int side in new[] {-1,1})
            {
                Box("YardFence",15 * side,.7f,0,.18f,1.4f,20,wood);
                Box("Entry",8.75f * side,.7f,-10,12.5f,1.4f,.18f,wood);
                Box("LaneFence",5 * side,.56f,-94,.18f,1.12f,168,wood);
                for (int z = -176; z < -10; z += 6)
                    Box("Stake",5 * side,.68f,z,.28f,1.36f,.28f,timber,false);
                for (int i = 0; i < 7; i++)
                {
                    float z = -164 + 23 * i + side * 4;
                    float x = side * (10 + 3 * (i % 3));
                    if ((i + side + 1) % 3 == 0)
                    {
                        Block(PrimitiveType.Cylinder,"Ash",root,new Vector3(x,2,z),new Vector3(.65f,2,.65f),timber,false);
                        Block(PrimitiveType.Sphere,"Crown",root,new Vector3(x,5,z),new Vector3(6,5,6),grass,false);
                        continue;
                    }
                    Box("Croft",x,1.5f,z,7,3,10,timber,false);
                    Box("Door",x-side*3.52f,1,z,.09f,2,1.5f,wood,false);
                    foreach (int pitch in new[]{-1,1})
                        Block(PrimitiveType.Cube,"Thatch",root,new Vector3(x+pitch*2,4,z),Quaternion.Euler(0,0,-pitch*32),
                            new Vector3(5,.38f,11),straw,false);
                    PropModels.Shield("HouseShield",root,new Vector3(x-side*3.57f,1.7f,z-2),
                        Quaternion.Euler(0,-90*side,0),F.Haldwick,PropModels.Bone);
                }
                for (int z = -8; z < 10; z += 4)
                    PropModels.Shield("PracticeShield",root,new Vector3(14.8f*side,1,z),
                        Quaternion.Euler(0,-90*side,0),PropModels.Blood,PropModels.Bone);
            }
            Box("Longhall",0,2.4f,17,26,4.8f,10,timber);
            Box("HallDoor",0,1.6f,11.9f,4,3.2f,.2f,wood);
            foreach (int side in new[]{-1,1})
            {
                Block(PrimitiveType.Cube,"Roof",root,new Vector3(0,6.4f,17+side*3),Quaternion.Euler(32*side,0,0),
                    new Vector3(28,.45f,7.4f),straw,false);
                Box("Banner",side*3,2.7f,11.8f,1.35f,3.5f,.12f,PropModels.Blood,false);
                PropModels.Shield("HallShield",root,new Vector3(side*3,3.1f,11.66f),Quaternion.Euler(0,180,0),PropModels.Bone,PropModels.Blood);
            }
            Box("HorseTrough",0,.38f,7,4,.76f,.95f,wood);
            Box("Water",0,.77f,7,3.76f,.025f,.74f,F.Watch,false);
            Person("Eydis",root,new Vector3(3,.03f,8.85f),200,1.35f,F.Leofrun);
        }

        public static void BuildBatch()
        {
            Build();
            AssetDatabase.SaveAssets();
        }
    }
}
