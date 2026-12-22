using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Wolf.AI;
using Wolf.Stealth;
using V=UnityEngine.Vector3;
using Wolf.Combat;
using Wolf.Player;
using Wolf.Session;
using Wolf.Shell;
using Wolf.World;
using F = Wolf.EditorTools.PlaceholderFigures;
using static Wolf.EditorTools.SandboxKit;

namespace Wolf.EditorTools
{
    internal static class AshbyBuilder
    {
        internal static void Family(AshbyRidge ridge)
        {
            var family=ridge.Villagers.transform;
            SteadingBuilder.Person("AshbyElder",family,new V(-5.67f,0,-66.94f),145,1.59f,F.Scop);
            SteadingBuilder.Person("AshbyChild",family,new V(-5.24f,0,-67.23f),162,1.13f,F.Leofrun);
        }

        internal static void Horses(AshbyRidge ridge)
        {
            ridge.Escort=YuleBuilder.Tack("Escort",V.zero,out _,out ridge.EscortLegs);
            ridge.Escort.localScale=V.one*.92f;
            ridge.Draught=YuleBuilder.Tack("Draught",V.zero,out _,out ridge.DraughtLegs);
            ridge.HorseMesh=AssetDatabase.LoadAssetAtPath<Mesh>(Surfaces.Dir+"/KolfaxiRest.asset");
            var source=AssetDatabase.LoadAssetAtPath<GameObject>(Surfaces.Dir+"/Kolfaxi.fbx");
            ridge.HorseMaterials=YuleBuilder.Coat(source.GetComponentInChildren<MeshRenderer>().sharedMaterials);
            ridge.Escort.gameObject.SetActive(false);
            ridge.Draught.gameObject.SetActive(false);
        }

        internal static void Salute(AshbyRidge ridge)
        {
            var grip=Group("War axe",ridge.Villagers.transform.Find("Grim"));
            var ash=FieldArt.Surface("medieval_wood",new Color(.79f,.67f,.48f),.29f);
            var leather=FieldArt.Surface("brown_leather",new Color(.54f,.36f,.22f),.21f);
            var shaft=new Carving();
            shaft.Tube(ash,V.down*.2f,V.up*.77f,.021f,.017f,14);
            for(int i=0;i<16;i++)shaft.Tube(leather,V.up*(i*.014f-.115f),V.up*(i*.014f-.1f),.023f,.022f,12);
            shaft.Save("GrimHaft",grip);
            var head=Group("Axe head",grip);
            head.localPosition=V.up*.68f;
            head.localRotation=Quaternion.Euler(-90,0,0);
            YuleBuilder.Axe(head);
            grip.gameObject.SetActive(false);
        }

        internal static void Birds(AshbyRidge ridge)
        {
            var feather=Mat("M_Raven",new Color(.044f,.046f,.061f),.26f);
            var sheen=Mat("M_RavenBlue",new Color(.068f,.09f,.14f),.49f);
            var bill=Mat("M_RavenBill",new Color(.13f,.12f,.12f),.34f);
            var eye=Mat("M_RavenEye",Color.black,.86f);
            var flock=ridge.Flock=Group("Circling ravens",ridge.transform);
            var bird=Folk.Hair(flock,"RavenBody",feather,sheen,bill,eye);
            foreach(string id in new[]{"RavenLeft","RavenRight"})
            {
                var wing=Folk.Hair(bird,id,feather,sheen);
                float side=Mathf.Sign(wing.GetComponent<MeshFilter>().sharedMesh.bounds.center.x);
                wing.localPosition=new V(side*.049f,.012f,.064f);
            }
            for(int i=1;i<13;i++)Object.Instantiate(bird,flock,false);
            flock.gameObject.SetActive(false);
        }

        internal static void Dressing(GameObject scouts)
        {
            var groom=scouts.transform.Find("Scout").GetComponentInChildren<UlfrPose>(true).Groom;
            Material Wool(string id)=>AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+"poly_wool_herringbone_"+id+".mat");
            Folk.Hair(groom,"NoseWrap",Wool("F7E6B5_21"),Wool("BAA375_15"),Wool("702921_19")).gameObject.SetActive(false);
        }

        public static void Build()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var kit = new SandboxKit();
            var panel = StorySandboxBuilder.PanelSettingsAsset();
            var runner = StorySandboxBuilder.StoryRig(panel, StorySandboxBuilder.ImportCutscenes(), null);
            runner.GetComponent<DirectPlayStart>().Sequence = "dlg_ch05_start";
            var start = new Vector3(0,.04f,-103);
            var camera = MainCamera(start + new Vector3(0,2,-4), Quaternion.Euler(12,0,0));
            var player = kit.Player(start, Quaternion.identity, camera.transform);
            var rig = CameraRig(player);
            foreach (var view in new[] { rig.Explore, rig.LockOn })
                view.gameObject.AddComponent<Unity.Cinemachine.CinemachineDeoccluder>().IgnoreTag = "Player";
            var mission = new GameObject("Ashby").AddComponent<MissionDirector>();
            mission.Runner = runner;
            mission.LeaveOn=new[]{"dlg_ch06_start"};
            mission.LeaveTo=SessionFlow.CourtLevel;
            mission.Player = player.transform;
            mission.Motor = player.GetComponent<LocomotionMotor>();
            mission.CameraTarget = rig.GetComponentInChildren<CameraTarget>();
            mission.EncounterKinds=new[]{"shieldwall"};
            var ridge=mission.gameObject.AddComponent<AshbyRidge>();
            ridge.Sun=Sun();
            ridge.Sun.transform.rotation=Quaternion.Euler(41,-38,0);
            RenderSettings.fog=true;
            RenderSettings.fogDensity=.0104f;
            ridge.Brain=camera.GetComponent<Unity.Cinemachine.CinemachineBrain>();
            var wall=ridge.Wall=mission.gameObject.AddComponent<ShieldWall>();
            wall.Mission=mission;
            wall.Ridge=ridge;
            wall.View=camera.transform;
            wall.Input=player.GetComponent<PlayerInputReader>();
            wall.Danes=Group("The hinge");
            wall.Fyrd=Group("Beornoth's shield wall");
            ridge.Ravens=Group("Hrolf's ravens",wall.Danes);
            for(int i=-7;i<=7;i++)
            {
                StreamBuilder.Rank(wall,i,true);
                StreamBuilder.Rank(wall,i,false);
            }
            wall.Danes.gameObject.SetActive(false);
            wall.Fyrd.gameObject.SetActive(false);
            var root=Group("Ashby Ridge");
            var turf=Mat("M_SpringGrass",new Color(.36f,.46f,.22f),.1f);
            Block(PrimitiveType.Cube,"Land",root,new V(0,-.5f,-32),new V(144,1,180),turf,true);
            wall.Water=Block(PrimitiveType.Cube,"River",root,new V(0,.037f,0),new V(144,.13f,13.6f),F.Watch,false).GetComponent<MeshRenderer>();
            Transform Person(string name,float x,float z,Material coat,float yaw=180)=>
                SteadingBuilder.Person(name,root,new V(x,0,z),yaw,1.77f,coat).transform;
            ridge.Villagers=Group("The family",root).gameObject;
            Family(ridge);
            Person("Grim",-3,-67,F.Watch,238).SetParent(ridge.Villagers.transform);
            ridge.Scout=Group("Captured scout",root).gameObject;
            Person("Scout",3,-46,F.Scop).SetParent(ridge.Scout.transform);
            Person("Hrolf",5,-46,PropModels.Blood,246).SetParent(ridge.Scout.transform);
            Dressing(ridge.Scout);
            ridge.Eydis=Person("Eydis",-9,-18,F.Haldwick);
            ridge.Sigtrygg=Person("Sigtrygg",-9,-30,F.Watch);
            ridge.Monk=Person("Brother Wynstan",7,-26,F.Scop).gameObject;
            ridge.Beornoth=Person("Beornoth",0,10,PropModels.Blood);
            Salute(ridge);
            Birds(ridge);
            Horses(ridge);
            ridge.Cart=Group("Prison cart",root);
            ridge.Cart.position=new V(9.35f,0,-28);
            for(int i=0;i<4;i++)
            {
                float x=i%2==0?-13:12,z=-77+i*5;
                var byre=Block(PrimitiveType.Cube,i==2?"Burning byre":"Byre",root,new V(x,1.45f,z),new V(7,2.9f,6),F.Wood,true);
                if(i==2)HouseFinish.Burn(byre.transform);
            }
            BeatObjective Goal(string id,string label,float x,float z)
            {
                var goal=Group(id,mission.transform).gameObject.AddComponent<BeatObjective>();
                goal.BeatId=id;
                goal.Objective=label;
                if(id.StartsWith("enc_")) goal.Play=wall;
                else
                {
                    goal.transform.position=new V(x,1,z);
                    goal.Zone=goal.gameObject.AddComponent<ReachZone>();
                    goal.Zone.Size=new V(3.9f,4,3.2f);
                }
                return goal;
            }
            mission.Objectives=new[]{
                Goal("ch05_road","Join the column on the road to Wessex.",0,-87),
                Goal("ch05_village","Go to the family by the burnt byre.",-5,-69),
                Goal("ch05_scout","Find the captured scout beside Hrolf.",3,-48),
                Goal("ch05_camp","Walk down to the fires above the ford.",0,-25),
                Goal("ch05_eydis","Find Eydis at the edge of the wood.",-9,-20),
                Goal("ch05_wynstan","Speak to Wynstan by the baggage cart.",7,-28),
                Goal("ch05_sigtrygg","Find Sigtrygg by the southern fire.",-9,-32),
                Goal("ch05_river","Listen at the water’s edge.",3,-7),
                Goal("ch05_rest","Return to the bedrolls and rest until dawn.",5,-20),
                Goal("ch05_hinge","Take your place at the hinge of the shield wall.",0,-5),
                Goal("enc_ch05_ashby_ridge","Hold the ford.",0,0)
            };
            HaldwickBuilder.Hud(kit,panel,mission,null);
            LevelDetail.Finish("Ashby");
            string path="Assets/_Wolf/Scenes/Levels/act1/"+SessionFlow.AshbyLevel+".unity";
            if(!EditorSceneManager.SaveScene(scene,path)) throw new System.Exception("Could not save "+path);
            HaldwickBuilder.AddToBuild(path);
            Debug.Log("[Level] built "+path);
        }
    }
}
