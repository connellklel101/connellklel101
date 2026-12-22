using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Wolf.AI;
using Wolf.Combat;
using Wolf.Player;
using Wolf.Session;
using Wolf.Shell;
using Wolf.World;
using F = Wolf.EditorTools.PlaceholderFigures;
using static Wolf.EditorTools.SandboxKit;

namespace Wolf.EditorTools
{
    public static class FarmBuilder
    {
        [MenuItem("Wolf/Levels/Build the first raid (875)")]
        public static void BuildBatch()=>Build(false);

        public static void BuildWinterAndCoast()
        {
            YuleBuilder.BuildBatch();
            Build(true);
        }

        internal static void Build(bool coast)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var kit = new SandboxKit();
            var panel = StorySandboxBuilder.PanelSettingsAsset();
            var runner = StorySandboxBuilder.StoryRig(panel, StorySandboxBuilder.ImportCutscenes(), null);
            runner.GetComponent<DirectPlayStart>().Sequence = coast?"dlg_ch02_start":"dlg_pro_farmstead";
            var start = new Vector3(0,.04f,-19);
            var camera = MainCamera(start + new Vector3(0,2,-4), Quaternion.Euler(12,0,0));
            var player = kit.Player(start, Quaternion.identity, camera.transform);
            var rig = CameraRig(player);
            foreach (var view in new[] { rig.Explore, rig.LockOn })
                view.gameObject.AddComponent<Unity.Cinemachine.CinemachineDeoccluder>().IgnoreTag = "Player";
            var mission = new GameObject(coast?"St Cuthred":"First raid").AddComponent<MissionDirector>();
            mission.Runner = runner;
            mission.Player = player.transform;
            mission.Motor = player.GetComponent<LocomotionMotor>();
            mission.CameraTarget = rig.GetComponentInChildren<CameraTarget>();
            mission.LeaveOn = new[] { "dlg_pro_landing" };
            mission.LeaveTo = SessionFlow.ShipLevel;
            mission.EncounterKinds = new[] { "combat" };
            var raid = mission.gameObject.AddComponent<FarmRaid>();
            raid.Mission = mission;
            raid.Coast=coast;
            raid.Fight = mission.gameObject.AddComponent<CombatDirector>();
            raid.Fight.Player = player.GetComponent<Combatant>();
            raid.Fight.Player.Armour = ArmourKind.Mail;
            raid.Fight.SpawnRoot = Group("Defenders");
            raid.FieldStart = Group("Front rank");
            raid.FieldStart.position = start;
            raid.YardStart = Group("Yard entrance");
            raid.YardStart.position = new Vector3(0,.04f,6);
            var byre = Group("Behind the byre").gameObject.AddComponent<SpawnPoint>();
            byre.Sequence = "dlg_pro_woodpile";
            byre.transform.position = new Vector3(-1,.04f,20);
            byre.OnEnter = true;
            mission.Spawns = new[] { byre };
            if(coast)
            {
                byre.Sequence="dlg_ch02_wynstan";
                byre.transform.position=new Vector3(0,.05f,21);
            }

            var fyrd = Defender("Fyrdman", PropModels.Rawhide);
            var pikeman = Defender("Fyrdman", PropModels.Rawhide,true);
            var soldier = Defender("Saxon guard", PropModels.Blood,true);
            EnemyArchetype Man(string id, WeaponKind weapon, bool shield, int hp) =>
                SandboxBuilder.Archetype("arch_" + id, a => {
                    a.Id = id;
                    a.Weapon = weapon;
                    a.HasShield = shield;
                    a.Health = hp;
                    a.Aggression = shield ? .48f : .28f;
                    a.MoraleThreshold = shield ? .65f : .18f;
                    a.Prefab = shield ? soldier : weapon==WeaponKind.Spear ? pikeman : fyrd;
                });
            var axe = Man("fyrd_axe", WeaponKind.BeardedAxe, false, 48);
            var spear = Man("fyrd_spear", WeaponKind.Spear, false, 44);
            var guard = Man("saxon_spearman", WeaponKind.Spear, true, 72);
            EncounterDef Wave(string id, float z, params EnemyArchetype[] men)
            {
                var def = SandboxBuilder.LoadOrCreate<EncounterDef>("Assets/_Wolf/Content/Encounters/" + id + ".asset");
                def.Id = id;
                if (!coast) def.Morale=false;
                def.SpareEffects = def.KillSurrenderedEffects = "";
                var points = new string[men.Length + 1];
                for (int i = 0; i < points.Length; i++)
                {
                    points[i] = id + "_" + i;
                    Group(points[i], raid.Fight.SpawnRoot).position = new Vector3(-4 + i*3,.05f,z + i%2*2);
                }
                def.Waves = new[] { new EncounterWave { Enemies = men, SpawnPoints = points } };
                EditorUtility.SetDirty(def);
                return def;
            }
            raid.Field = coast?Wave("enc_ch02_shore",-10,axe,guard,spear):Wave("enc_pro_barley", -11, spear, axe, spear);
            raid.Yard = coast?Wave("enc_ch02_close",13,guard,axe,guard):Wave("enc_pro_longhouse", 12, axe, guard, spear);

            BeatObjective Goal(string id, string text, float z = 0)
            {
                var o = Group(id, mission.transform).gameObject.AddComponent<BeatObjective>();
                o.BeatId = id;
                o.Objective = text;
                if (z == 0) o.Play = raid;
                else
                {
                    o.transform.position = new Vector3(0,1,z);
                    o.Zone = o.gameObject.AddComponent<ReachZone>();
                    o.Zone.Size = new Vector3(7,4,4);
                }
                return o;
            }
            mission.Objectives = new[] {
                Goal(raid.Field.Id, coast?"Take the beach.":"Break the fyrd in the barley field."),
                Goal(coast?"ch02_gate":"pro_b10_gate", "Pass through the gate into the longhouse yard.", 4),
                Goal(raid.Yard.Id, coast?"Silence the monastery guard.":"Drive the defenders from the yard."),
                Goal(coast?"ch02_chapel":"pro_b10_byre", coast?"Approach the monk at the chapel.":"Search the woodpile beyond the byre.", 21)
            };
            if(coast)
            {
                mission.LeaveOn=new[]{"dlg_ch03_start"};
                mission.LeaveTo=SessionFlow.SpringLevel;
                mission.Objectives[1].Objective="Pass the abbey gate.";
                var archive=Goal("ch02_archive","Find the sealed deeds in the east cloister.",24);
                archive.transform.position=new Vector3(8,1,24);
                archive.Zone.Size=new Vector3(3.5f,4,3);
                mission.Objectives=new[]{mission.Objectives[0],mission.Objectives[1],mission.Objectives[2],mission.Objectives[3],
                    archive,Goal("ch02_embark","Return to the Sea-Wolf on the south beach.",-28),
                    Goal("ch02_sail_home","Board the Sea-Wolf to sail home for Chapter 3.",-29)};
                var coastStory=mission.gameObject.AddComponent<Wolf.Cinematics.Monastery>();
                coastStory.Mission=mission;
                coastStory.Lens=camera;
            }
            HaldwickBuilder.Hud(kit, panel, mission, null);
            Landscape(raid);
            string path = "Assets/_Wolf/Scenes/Levels/act1/" + (coast?SessionFlow.MonasteryLevel:SessionFlow.FarmLevel) + ".unity";
            LevelDetail.Finish(coast?"Monastery":"Farm");
            if (!EditorSceneManager.SaveScene(scene, path)) throw new System.Exception("Could not save " + path);
            HaldwickBuilder.AddToBuild(path);
            AssetDatabase.SaveAssets();
            Debug.Log("[Level] built " + path);
        }

        internal static GameObject Defender(string name, Material coat,bool spear=false)
        {
            var go = new GameObject(spear && name=="Fyrdman" ? "FyrdmanSpear" : name);
            var visual = SteadingBuilder.Person("Visual", go.transform, Vector3.zero, 0, 1.8f, coat);
            Object.DestroyImmediate(visual.GetComponentInChildren<Collider>());
            var cc = go.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.center = Vector3.up * .9f;
            cc.radius = .35f;
            var owner=go.AddComponent<Combatant>();
            owner.Weapon=spear?WeaponKind.Spear:WeaponKind.BeardedAxe;
            var swing=go.AddComponent<WeaponSwing>();
            swing.Owner=owner;
            var pivot=swing.Pivot=Group("WeaponPivot",go.transform);
            pivot.localPosition=new Vector3(.32f,1.35f,.1f);
            pivot.localRotation=Quaternion.Euler(35,15,0);
            float tip=AttackDef.ReachOf(owner.Weapon)-.48f;
            var detector=go.GetComponent<HitDetector>();
            detector.Base=Group("Base",pivot);
            detector.Base.localPosition=Vector3.forward*.15f;
            detector.Tip=Group("Tip",pivot);
            detector.Tip.localPosition=Vector3.forward*tip;
            var pole=Group("Haft",pivot);
            pole.localRotation=Quaternion.Euler(90,0,0);
            swing.Blade=StreamBuilder.Pole(pole,spear,tip,-.19f);
            if(!spear)
            {
                var head=Group("Axe head",pivot);
                head.localPosition=Vector3.forward*(tip-.15f);
                YuleBuilder.Axe(head);
            }
            if(name!="Fyrdman") swing.Shield=PropModels.ArmShield(go.transform,coat);
            go.AddComponent<EnemyBrain>().Visual = visual.transform;
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/_Wolf/Content/Enemies/" + name + (spear && name=="Fyrdman"?"Spear":"") + ".prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        static void Barley(Transform root, Material straw)
        {
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/_Wolf/Art/Placeholder/Barley.asset");
            var crop = Group("Barley", root).gameObject;
            crop.AddComponent<MeshFilter>().sharedMesh = mesh;
            crop.AddComponent<MeshRenderer>().sharedMaterial = straw;
        }

        static void Landscape(FarmRaid raid)
        {
            var root = Group(raid.Coast?"St Cuthred’s headland":"Mercian farm");
            Sun().transform.rotation = Quaternion.Euler(28,-32,0);
            RenderSettings.fog = true;
            RenderSettings.fogDensity = .0104f;
            RenderSettings.fogColor = new Color(.7f,.6f,.49f);
            var grass = Mat("M_SpringGrass", new Color(.36f,.46f,.22f), .1f);
            var earth = Mat("M_YardEarth", new Color(.3f,.29f,.24f), .05f);
            var barley = Mat("M_Barley", Color.white, .16f);
            var water = Mat("M_Ford", new Color(.16f,.35f,.4f), .68f);
            var timber = F.Wood;
            GameObject Box(string name, float x, float y, float z, float w, float h, float d, Material m, bool solid = true) =>
                Block(PrimitiveType.Cube, name, root, new Vector3(x,y,z), new Vector3(w,h,d), m, solid);
            if(!raid.Coast) Barley(root, barley);
            Box("Land",0,-.5f,0,90,1,70,grass);
            if(raid.Coast) Box("River",0,-.15f,-170,480,.2f,274,water,false);
            else Box("River",0,-.15f,-48,180,.2f,30,water,false);
            Box("Hull",-4,.36f,-33,12,.8f,2.8f,timber);
            for (int i=-9; i<=1; i++)
                PropModels.Shield("Ship shield",root,new Vector3(i,.8f,-31.54f),Quaternion.identity,F.Haldwick,PropModels.Bone);
            Box("Track",0,.006f,-15,6,.02f,33,earth,false);
            Box("Yard",0,.006f,14,27,.02f,28,earth,false);
            foreach (int side in new[]{-1,1})
            {
                Box("Palisade",side*14,1.1f,0,.28f,2.2f,64,timber);
                Box("Fence",side*8.5f,1.1f,0,11,2.2f,.25f,timber);
                Box("Gatepost",side*3,1.6f,0,.4f,3.2f,.4f,timber);
                for (int i=0; i<12; i++)
                {
                    float x = side*(17+i%3*3), z = -24+i*5;
                    Block(PrimitiveType.Cylinder,"Apple",root,new Vector3(x,2,z),new Vector3(.55f,2,.55f),timber,false);
                    Block(PrimitiveType.Sphere,"Leaves",root,new Vector3(x,4,z),new Vector3(6,5,6),grass,false);
                }
            }
            Box("Fence",0,1.1f,31,28,2.2f,.25f,timber);
            Box("Boat rail",0,1,-31,28,2,.15f,timber);
            raid.Gate = Box("Yard gate",0,1.15f,0,6,2.3f,.28f,timber);
            HouseFinish.RaidGate(raid);
            void House(string name, float x, float z, float length)
            {
                Box(name,x,1.6f,z,8,3.2f,length,timber);
                Box("Loft",x,3.6f,z,4.3f,1.05f,length,timber,false);
                Box("Ridge",x,4.26f,z,2.3f,.56f,length,timber,false);
                Box("Door",x,1.1f,z-length/2-.06f,2,2.2f,.1f,PropModels.Seam,false);
                foreach (int side in new[]{-1,1})
                    Block(PrimitiveType.Cube,"Thatch",root,new Vector3(x+side*2.2f,4.1f,z),Quaternion.Euler(0,0,-side*27),
                        new Vector3(5.2f,.35f,length+1),AssetDatabase.LoadAssetAtPath<Material>("Assets/_Wolf/Art/Steading/M_Thatch_Straw.mat"),false);
            }
            if(raid.Coast)
            {
                var stone=Mat("M_Stone",new Color(.45f,.45f,.42f),.21f);
                RenderSettings.fogColor=new Color(.56f,.66f,.71f);
                Box("Nave",0,3,30,10,6,9,stone);
                Box("Bell tower",-4,5,29,4,10,7,stone);
                Box("West door",0,1.75f,25.44f,3,3.5f,.12f,timber);
                HouseFinish.WestFront(root);
                for(int side=-1;side<=1;side+=2)
                {
                    Box("Cloister",side*10,2,15,7,4,16,stone);
                    Box("Lead roof",side*10,4,15,7.7f,.24f,17,PropModels.Iron);
                    for(int j=0;j<5;j++)
                    {
                        float z=9+3*j;
                        Box("Pillar",side*5.8f,1.85f,z,.49f,3.7f,.49f,stone);
                        Box("Arch",side*5.8f,3.72f,z,1.8f,.56f,3.1f,stone);
                    }
                    for(int j=0;j<6;j++)
                    {
                        float x=side*(7+j%2*3),z=-22+j*2.8f;
                        Box("Grave",x,.72f,z,.22f,1.44f,.22f,stone);
                        Box("Grave arm",x,1,z,.88f,.19f,.2f,stone);
                    }
                }
                HouseFinish.Churchyard(root);
                raid.Mission.GetComponent<Wolf.Cinematics.Monastery>().Monk=
                    SteadingBuilder.Person("Brother Wynstan",root,new Vector3(0,0,23.7f),180,1.72f,F.Scop).transform;
            }
            else
            {
            House("Longhouse",-9,16,16);
            House("Byre",9,16,9);
            House("Storehouse",0,29,6);
            var blaze = Mat("M_HallBlaze", new Color(1,.28f,.03f), .2f);
            for (int i=0; i<11; i++)
                Block(PrimitiveType.Capsule,"Flame",root,new Vector3(-7+Mathf.Cos(i),4.6f,9+i*.84f),
                    new Vector3(.75f,1.2f+.5f*Mathf.Sin(i*2),.9f),blaze,false);
            HaldwickBuilder.Fire("Burning thatch",root,new Vector3(-5,5,10),30,15);
            for (int i=0; i<9; i++)
                Block(PrimitiveType.Cylinder,"Log",root,new Vector3(2+i%3*.48f,.24f+i/3*.45f,24),
                    Quaternion.Euler(90,0,0),new Vector3(.45f,1.5f,.45f),timber);
            }
            raid.Asgeir = SteadingBuilder.Person("Asgeir",root,new Vector3(-2,0,-19),0,1.8f,F.Watch);
            raid.Asgeir.SetActive(false);
            raid.Slinger = SteadingBuilder.Person("Slinger",root,new Vector3(6.5f,4.14f,14),220,1.76f,PropModels.Blood);
            raid.Slinger.SetActive(false);
            raid.Stone = Block(PrimitiveType.Sphere,"Sling stone",root,Vector3.zero,Vector3.one*.24f,PropModels.Bone,false);
            HarvestImport.Fit(raid.Stone,"RiverPebble","Field/mossy_rock_96A1B0_22");
            raid.Stone.SetActive(false);
            raid.Boy = SteadingBuilder.Person("Saxon boy",root,new Vector3(.65f,0,24),204,1.66f,F.Haldwick);
            F.Prop(raid.Boy,PrimitiveType.Cylinder,"Fork",new Vector3(.34f,.88f,.2f),new Vector3(.045f,.86f,.045f),timber,new Vector3(42,0,0));
            for (int i=-1; i<=1; i++)
                F.Prop(raid.Boy,PrimitiveType.Cube,"Tine",new Vector3(.34f+i*.08f,1.59f,.84f),new Vector3(.03f,.36f,.03f),F.Steel,new Vector3(42,0,0));
            raid.Boy.SetActive(false);
        }
    }
}
