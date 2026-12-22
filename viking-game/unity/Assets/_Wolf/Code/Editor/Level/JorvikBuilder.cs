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
    internal static class JorvikBuilder
    {
        public static void Build()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var kit = new SandboxKit();
            var panel = StorySandboxBuilder.PanelSettingsAsset();
            var runner = StorySandboxBuilder.StoryRig(panel, StorySandboxBuilder.ImportCutscenes(), null);
            runner.GetComponent<DirectPlayStart>().Sequence = "dlg_ch04_start";
            var start = new Vector3(0,.04f,-33);
            var camera = MainCamera(start + new Vector3(0,2,-4), Quaternion.Euler(12,0,0));
            var player = kit.Player(start, Quaternion.identity, camera.transform);
            var rig = CameraRig(player);
            foreach (var view in new[] { rig.Explore, rig.LockOn })
                view.gameObject.AddComponent<Unity.Cinemachine.CinemachineDeoccluder>().IgnoreTag = "Player";
            var mission = new GameObject("Jorvik").AddComponent<MissionDirector>();
            mission.Runner = runner;
            mission.Player = player.transform;
            mission.Motor = player.GetComponent<LocomotionMotor>();
            mission.CameraTarget = rig.GetComponentInChildren<CameraTarget>();
            mission.LeaveOn=new[]{"dlg_ch05_start"};
            mission.LeaveTo=SessionFlow.AshbyLevel;
            mission.EncounterKinds=new[]{"stealth","combat"};
            var city=mission.gameObject.AddComponent<Jorvik>();
            city.Mission=mission;
            city.Sun=Sun();
            city.Sun.transform.rotation=Quaternion.Euler(38,-43,0);
            RenderSettings.fog=true;
            RenderSettings.fogDensity=.0078f;
            RenderSettings.fogColor=new Color(.65f,.73f,.79f);
            var root=Group("Ouse meadow");
            var stone=Mat("M_Stone",new Color(.53f,.5f,.43f),.25f);
            void Box(string name,float x,float y,float z,float w,float h,float d,Material m,bool solid=true)=>
                Block(PrimitiveType.Cube,name,root,new V(x,y,z),new V(w,h,d),m,solid);
            var turf=Mat("M_SpringGrass",new Color(.36f,.46f,.22f),.1f);
            Box("Land",-21,-.5f,10,106,1,144,turf);
            Box("River",47,-.17f,10,30.05f,.18f,144,F.Watch,false);
            Box("Land",80,-.5f,10,36,1,144,turf);
            city.River=root.Find("River").GetComponent<Renderer>();
            city.Moorings=new Transform[3];
            for(int i=0;i<3;i++)
            {
                var hull=city.Moorings[i]=Group("Ouse ship "+i,root);
                hull.position=new V(34.7f+i*.43f,.17f,-20.4f+i*16.4f);
                ShipBuilder.Hull(hull);
            }
            foreach(int sign in new[]{-1,1})
            {
                Box("City wall",sign*17.5f,2.55f,15,29,5.1f,2,stone);
                Box("Gate tower",sign*5,3.8f,15,4,7.6f,5,stone);
                Box("Caldarium",sign*6,1.5f,45,10,3,1.2f,stone);
                Box("Bath wing",sign*12,2,36,2,4,20,stone);
                Box("Fallen portico",sign*8,1.35f,22,6,2.7f,1.7f,stone);
                Box("Basin lip",sign*6,.62f,32,5,1.24f,1.6f,stone);
            }
            Box("Lintel",0,5,15,6,1.5f,2,stone);
            HouseFinish.RomanGate(root);
            Box("Tepidarium",0,2.8f,51,26,5.6f,2,stone);
            Box("Broken sill",0,.54f,45,2,1.08f,1.2f,stone);
            var watch=city.Watch=mission.gameObject.AddComponent<StealthDirector>();
            city.Guide=Group("Bathhouse gap",root);
            Watchman Patrol(string name,float z,float reach)
            {
                var w=HaldwickBuilder.Watchman(name,root,new V(-reach,0,z),90,true,
                    HaldwickBuilder.Point(root,name+" west",new V(-reach,0,z),90),
                    HaldwickBuilder.Point(root,name+" east",new V(reach,0,z),270));
                w.Wait=1.25f;
                w.Speed=1.46f;
                w.gameObject.SetActive(false);
                return w;
            }
            watch.Watchmen=new[]{Patrol("Hrolf's scout",25,9),Patrol("Grim",39,9),Patrol("Rear guard",18,8)};
            var cover=new HideSpot[4];
            int n=0;
            foreach(var p in new[]{new V(-3,0,21),new V(3,0,28),new V(-2,0,34),new V(4,0,41)})
            {
                Box("Rubble",p.x,.82f,p.z,2.62f,1.64f,.83f,stone);
                var hide=Group("Blind corner",root).gameObject.AddComponent<HideSpot>();
                hide.transform.position=p;
                hide.GetComponent<ReachZone>().Size=new V(3.4f,3,3.5f);
                cover[n++]=hide;
            }
            watch.HideSpots=cover;
            HouseFinish.Baths(root);
            Transform Person(string name,float x,float z,float yaw,Material m)=>
                SteadingBuilder.Person(name,root,new V(x,0,z),yaw,1.8f,m).transform;
            city.Cenwulf=Person("Cenwulf",-2,12,150,F.Scop);
            city.Wynstan=Person("Brother Wynstan",21,-4,235,F.Scop);
            city.Jarl=Person("Sigtrygg",-17,-12,105,F.Watch);
            city.Eydis=Person("Eydis",28,-18,270,F.Haldwick);
            city.Hrolf=Person("Hrolf",29,11,250,PropModels.Blood);
            city.Stranger=Person("Hooded stranger",-1,47,90,F.Merchant);
            city.Assembly=Group("Spear ring",root).gameObject;
            for(int i=0;i<24;i++)
            {
                float a=i*15*Mathf.Deg2Rad;
                if(Mathf.Abs(Mathf.Sin(a))<.34f || Mathf.Abs(Mathf.Cos(a))<.22f) continue;
                SteadingBuilder.Person("Warrior",city.Assembly.transform,new V(6*Mathf.Sin(a),0,6+5*Mathf.Cos(a)),180+i*15,1.72f+.039f*(i%5),i%2==0?F.Watch:F.Merchant);
            }
            for(int i=0;i<5;i++) Person("Trader",17,-22+i*6,90,i%2==0?F.Merchant:F.Scop);
            var fight=city.Fight=mission.gameObject.AddComponent<CombatDirector>();
            fight.Player=player.GetComponent<Combatant>();
            var prefab=FarmBuilder.Defender("Grim",PropModels.Blood);
            var grim=SandboxBuilder.Archetype("arch_grim",a=>{
                a.Id="grim"; a.Weapon=WeaponKind.BeardedAxe;
                a.HasShield=a.Leader=true; a.Armour=ArmourKind.Mail; a.Prefab=prefab;
            });
            var def=SandboxBuilder.LoadOrCreate<EncounterDef>("Assets/_Wolf/Content/Encounters/enc_ch04_caught.asset");
            def.Id="enc_ch04_caught";
            def.Kind=EncounterKind.Holmgang;
            def.Morale=false;
            def.Waves=new[]{new EncounterWave{Enemies=new[]{grim},SpawnPoints=new[]{"GrimSpawn"}}};
            EditorUtility.SetDirty(def);
            fight.Encounter=def;
            Group("GrimSpawn",root).position=new V(0,.06f,40);
            BeatObjective Goal(string id,string text,float x=0,float z=0)
            {
                var o=Group(id,mission.transform).gameObject.AddComponent<BeatObjective>();
                o.BeatId=id;
                o.Objective=text;
                if(id.StartsWith("enc_")) o.Play=city;
                else
                {
                    o.transform.position=new V(x,1,z);
                    o.Zone=o.gameObject.AddComponent<ReachZone>();
                    o.Zone.Size=new V(4,4,4);
                }
                return o;
            }
            mission.Objectives=new[]{
                Goal("ch04_camp","Join Sigtrygg’s household by the cooking fires.",0,-18),
                Goal("ch04_gate","Find the pilgrim below the old Roman gate.",-1,12),
                Goal("ch04_market","Meet Wynstan under the striped awning.",20,-4),
                Goal("ch04_tent","Find Sigtrygg beside the western tents.",-15,-12),
                Goal("ch04_river","Meet Eydis on the Ouse.",27,-18),
                Goal("ch04_ships","Walk to the northern longship.",27,10),
                Goal("ch04_thing","Enter the circle of spears.",0,6),
                Goal("ch04_feast","Return south to the campfires.",0,-18),
                Goal("ch04_fire","Speak to Wynstan by the fire.",-4,-18),
                Goal("enc_ch04_bathhouse","Follow Hrolf through the Roman gate."),
                Goal("enc_ch04_caught","Draw first blood against Grim."),
                Goal("ch04_roam","Explore Jorvik or join the south road for Chapter 5.",0,-33)
            };
            HaldwickBuilder.Hud(kit,panel,mission,null);
            LevelDetail.Finish("Jorvik");
            string path="Assets/_Wolf/Scenes/Levels/act1/"+SessionFlow.JorvikLevel+".unity";
            if(!EditorSceneManager.SaveScene(scene,path)) throw new System.Exception("Could not save "+path);
            HaldwickBuilder.AddToBuild(path);
            Debug.Log("[Level] built "+path);
        }
    }
}
