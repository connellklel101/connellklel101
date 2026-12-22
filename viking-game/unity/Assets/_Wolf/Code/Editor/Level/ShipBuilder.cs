using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Wolf.Cinematics;
using Wolf.Combat;
using Wolf.Player;
using Wolf.Session;
using Wolf.Shell;
using Wolf.World;
using F = Wolf.EditorTools.PlaceholderFigures;
using static Wolf.EditorTools.SandboxKit;

namespace Wolf.EditorTools
{
    public static class ShipBuilder
    {
        [MenuItem("Wolf/Levels/Build Sigtrygg's longship (875)")]
        public static void BuildBatch()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var kit = new SandboxKit();
            var panel = StorySandboxBuilder.PanelSettingsAsset();
            var runner = StorySandboxBuilder.StoryRig(panel, StorySandboxBuilder.ImportCutscenes(), null);
            runner.GetComponent<DirectPlayStart>().Sequence = "dlg_pro_landing";
            var start = new Vector3(0,.04f,-52);
            var camera = MainCamera(start + new Vector3(0,2,-4), Quaternion.Euler(12,0,0));
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = RenderSettings.fogColor = new Color(.04f,.08f,.16f);
            RenderSettings.fog = true;
            RenderSettings.fogDensity = .039f;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.3f,.35f,.49f);
            var player = kit.Player(start, Quaternion.identity, camera.transform);
            player.GetComponent<PlayerCombat>().enabled = false;
            player.GetComponent<LockOnService>().enabled = false;
            var rig = CameraRig(player);
            var mission = new GameObject("Mercian bank").AddComponent<MissionDirector>();
            mission.Runner = runner;
            mission.Player = player.transform;
            mission.Motor = player.GetComponent<LocomotionMotor>();
            mission.CameraTarget = rig.GetComponentInChildren<CameraTarget>();
            mission.LeaveOn = new[] { "dlg_ch01_start" };
            mission.LeaveTo = SessionFlow.YuleLevel;
            var walk = Group("Board", mission.transform).gameObject.AddComponent<BeatObjective>();
            walk.BeatId = "pro_b10_ship";
            walk.Objective = "Return to Sigtrygg's ship. Follow the fires to the landing.";
            walk.transform.position = new Vector3(0,1,-6);
            walk.Zone = walk.gameObject.AddComponent<ReachZone>();
            walk.Zone.Size = new Vector3(4,4,3);
            mission.Objectives = new[] { walk };
            HaldwickBuilder.Hud(kit, panel, mission, null);
            var night = mission.gameObject.AddComponent<ShipNight>();
            night.Runner = runner;
            night.Lens = camera;
            night.Ulfr = player.GetComponentInChildren<UlfrPose>();
            night.Moon = Sun();
            night.Moon.color = new Color(.56f,.72f,1);
            night.Moon.intensity = .38f;
            Camp(night);
            Longship(night);
            string path = "Assets/_Wolf/Scenes/Levels/act1/" + SessionFlow.ShipLevel + ".unity";
            LevelDetail.Finish("Ship");
            if (!EditorSceneManager.SaveScene(scene,path)) throw new System.Exception("Could not save " + path);
            HaldwickBuilder.AddToBuild(path);
            AssetDatabase.SaveAssets();
            Debug.Log("[Level] built " + path);
        }

        static void Camp(ShipNight night)
        {
            var root = Group("Camp");
            var sea = Mat("M_NightSea",new Color(.06f,.13f,.21f),.32f);
            var mud = Mat("M_YardEarth",new Color(.3f,.29f,.24f),.05f);
            var fire = Mat("M_HallBlaze",new Color(1,.38f,.05f),.1f);
            Block(PrimitiveType.Cube,"River",root,new Vector3(0,-.3f,0),new Vector3(260,.4f,260),sea,false);
            Block(PrimitiveType.Cube,"Mud bank",root,new Vector3(-13,-.4f,-34),new Vector3(35,.8f,48),mud);
            Block(PrimitiveType.Cube,"Landing",root,new Vector3(0,-.15f,-7),new Vector3(3,.3f,7),F.Wood);
            Block(PrimitiveType.Cube,"Fence",root,new Vector3(0,.6f,-56),new Vector3(12,1.2f,.2f),F.Wood);
            for (int side=-1; side<=1; side+=2)
            {
                Block(PrimitiveType.Cube,"Rail",root,new Vector3(4*side,.5f,-33),new Vector3(.16f,1,46),F.Wood);
                Block(PrimitiveType.Cube,"Mooring",root,new Vector3(2.7f*side,.55f,-10),new Vector3(2.6f,1.1f,.25f),F.Wood);
                Block(PrimitiveType.Cube,"Rope",root,new Vector3(1.46f*side,.42f,-7),new Vector3(.08f,.84f,6),F.Wood);
            }
            night.Flames = new Transform[24];
            for (int i=0; i<6; i++)
            {
                int side = i%2 == 0 ? 1 : -1;
                var camp = Group("Hearth",root);
                camp.position = new Vector3(2.8f*side,0,-47+i*7);
                Block(PrimitiveType.Cylinder,"Stones",camp,Vector3.up*.1f,new Vector3(1.35f,.1f,1.35f),F.Raider);
                HaldwickBuilder.Fire("Coals",camp,Vector3.up*.8f,7,9);
                for (int j=0;j<4;j++)
                    night.Flames[i*4+j] = Block(PrimitiveType.Capsule,"Flame",camp,new Vector3(Mathf.Sin(j*2)*.2f,.44f,Mathf.Cos(j*2)*.2f),
                        Quaternion.Euler(0,0,j*15-20),Vector3.one*.23f,fire,false).transform;
                SteadingBuilder.Person("Warrior",camp,new Vector3(.17f,0,-1.2f),0,1.8f,F.Watch);
                SteadingBuilder.Person("Oarsman",camp,new Vector3(-.25f,0,1.24f),180,1.74f,F.Scop);
                var shelter = Group("Shelter",root);
                shelter.position = new Vector3(-8,0,camp.position.z);
                foreach (int pitch in new[] {-1,1})
                    Block(PrimitiveType.Cube,"Canvas",shelter,new Vector3(pitch,1.3f,0),Quaternion.Euler(0,0,-pitch*54),
                        new Vector3(3.4f,.08f,5),i%2 == 0 ? PropModels.Blood : PropModels.Bone,false);
            }
            for (int i=-12;i<=12;i++)
                Block(PrimitiveType.Sphere,"Far shore",root,new Vector3(i*5,0,43),new Vector3(16,8+4*Mathf.Sin(2*i),13),F.Raider,false);
        }

        static void Longship(ShipNight night)
        {
            var ship = night.Ship = Group("Longship");
            ship.position = new Vector3(0,.48f,1);
            Hull(ship);
            night.Lantern = HaldwickBuilder.Fire("Lamplight",ship,new Vector3(-.63f,1.71f,1.18f),4,5).GetComponent<Light>();
            HaldwickBuilder.Fire("Rim",ship,new Vector3(.9f,1.9f,-1.2f),3,4);
            night.Mail = MailRings(ship);
            night.Stick = Block(PrimitiveType.Cylinder,"Cleaning stick",ship,Vector3.zero,Quaternion.Euler(0,0,-29),
                new Vector3(.019f,.18f,.019f),F.Wood,false).transform;
            HarvestImport.Fit(night.Stick.gameObject,"CleaningRod","Steading/M_Wood_Oak");
            night.Mail.gameObject.SetActive(false);
            night.Stick.gameObject.SetActive(false);
            Sigtrygg(night);
        }

        internal static void Hull(Transform ship,bool underSail=false)
        {
            foreach (int side in new[]{-1,1})
            {
                for (int i=-4;i<=4;i++)
                    PropModels.Shield("Round shield",ship,new Vector3(side*1.69f,.47f,i*1.12f),
                        Quaternion.Euler(0,90*side,0),i%2==0 ? PropModels.Blood : F.Haldwick,PropModels.Bone);
            }
            HouseFinish.ShipFittings(ship,underSail);
        }

        static Transform MailRings(Transform ship)
        {
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/_Wolf/Art/Placeholder/ShipMail.asset");
            var mail = Group("Mail",ship);
            mail.localPosition = new Vector3(-.48f,.694f,.36f);
            mail.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            mail.gameObject.AddComponent<MeshRenderer>().sharedMaterial = PropModels.Iron;
            return mail;
        }

        static void Sigtrygg(ShipNight night)
        {
            var jarl = night.Jarl = Group("Sigtrygg",night.Ship);
            jarl.localPosition = new Vector3(.54f,-.045f,0);
            jarl.localRotation = Quaternion.Euler(0,-23,0);
            jarl.localScale = Vector3.one * 1.07f;
            AddUlfr(jarl);
            night.Sigtrygg = jarl.GetComponentInChildren<UlfrPose>();
            night.Sigtrygg.enabled = false;
            CastModels.Fit(night.Sigtrygg,"Sigtrygg");
            night.Helm=CastModels.ShipHelm(jarl);
            jarl.gameObject.SetActive(false);
        }
    }
}
