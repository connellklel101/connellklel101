using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Unity.Cinemachine;
using Wolf.Combat;
using Wolf.AI;
using Wolf.Player;
using Wolf.Session;
using Wolf.Shell;
using Wolf.World;
using Wolf.Story.Unity;
using V = UnityEngine.Vector3;
using F = Wolf.EditorTools.PlaceholderFigures;
using static Wolf.EditorTools.SandboxKit;

namespace Wolf.EditorTools
{
    public static class CourtBuilder
    {
        const string Levels="Assets/_Wolf/Scenes/Levels/act1/";

        public static void BuildBatch()
        {
            var ashby=EditorSceneManager.OpenScene(Levels+SessionFlow.AshbyLevel+".unity");
            var exit=Object.FindAnyObjectByType<MissionDirector>();
            exit.LeaveOn=new[]{"dlg_ch06_start"};
            exit.LeaveTo=SessionFlow.CourtLevel;
            var scripts=new List<SagaScriptAsset>(exit.Runner.Scripts);
            var chapter=AssetDatabase.LoadAssetAtPath<SagaScriptAsset>("Assets/_Wolf/Content/Saga/act1/ch06.saga");
            if(!chapter) throw new System.Exception("Chapter 6 script missing");
            if(!scripts.Contains(chapter)) scripts.Add(chapter);
            exit.Runner.Scripts=scripts.ToArray();
            EditorSceneManager.MarkSceneDirty(ashby);
            if(!EditorSceneManager.SaveScene(ashby)) throw new System.Exception("Ashby transition");
            Build();
            AssetDatabase.SaveAssets();
        }

        public static void Build()
        {
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var kit=new SandboxKit();
            var panel=StorySandboxBuilder.PanelSettingsAsset();
            var runner=StorySandboxBuilder.StoryRig(panel,StorySandboxBuilder.ImportCutscenes(),null);
            runner.GetComponent<DirectPlayStart>().Sequence="dlg_ch06_start";
            var start=new V(0,.04f,-144);
            var cam=MainCamera(start+new V(0,2,-4),Quaternion.Euler(12,0,0));
            var player=kit.Player(start,Quaternion.identity,cam.transform);
            var rig=CameraRig(player);
            foreach(var v in new[]{rig.Explore,rig.LockOn})
            {
                v.gameObject.AddComponent<CinemachineDeoccluder>().IgnoreTag="Player";
                // A single sweeping blow can stack a separate impulse from each raider.
                v.GetComponent<CinemachineImpulseListener>().Gain=.12f;
            }
            var m=new GameObject("Cyneburh").AddComponent<MissionDirector>();
            m.Player=player.transform;
            m.Motor=player.GetComponent<LocomotionMotor>();
            m.CameraTarget=rig.GetComponentInChildren<Wolf.Player.CameraTarget>();
            m.Runner=runner;
            m.EncounterKinds=new[]{"combat","shieldwall","minigame","stealth"};
            var court=m.gameObject.AddComponent<Cyneburh>();
            court.Brain=cam.GetComponent<CinemachineBrain>();
            court.Sun=Sun();
            RenderSettings.fog=true;
            RenderSettings.fogDensity=.009f;
            RenderSettings.fogColor=new Color(.59f,.63f,.65f);
            var root=Group("Court and market");
            Transform Person(string name,float x,float z,float yaw=180,float height=1.76f)
                =>SteadingBuilder.Person(name,root,new V(x,0,z),yaw,height,F.Watch).transform;
            court.Cast=new[]{
                Person("Eadric",0,25),Person("Aethelhard",2.6f,24,211),Person("Brother Wynstan",-2.9f,22,117),
                Person("Saebald",-1.5f,-84,148),Person("Cuthwine",1.6f,-84,222),Person("Child",1.4f,-117,225,1.2f),
                Person("Cenwulf",-2,-47,130),Person("Tosti",-2,-47,125,1.39f),Person("Bersi",-1,-46.7f,150,1.48f),
                Person("Hereswith",-18,-24,18),Person("Ceolberht",2,-151,243)};
            court.Cart=Group("Wounded cart",root);
            court.Cross=Group("Processional cross",root);
            court.Gates=new[]{Group("West gate",root),Group("East gate",root)};
            court.Horse=YuleBuilder.Tack("Kolfaxi",new V(4,0,-21),out _,out _);
            court.Horse.rotation=Quaternion.Euler(0,-110,0);
            court.Horse.gameObject.AddComponent<MeshFilter>().sharedMesh=AssetDatabase.LoadAssetAtPath<Mesh>(Surfaces.Dir+"/KolfaxiRest.asset");
            var horse=AssetDatabase.LoadAssetAtPath<GameObject>(Surfaces.Dir+"/Kolfaxi.fbx");
            court.Horse.gameObject.AddComponent<MeshRenderer>().sharedMaterials=YuleBuilder.Coat(horse.GetComponentInChildren<MeshRenderer>().sharedMaterials);
            for(int i=0;i<4;i++)
            {
                Person("Fyrdman",-4.9f,16+2*i,90);
                Person("Witness",4.9f,16+2*i,-90);
                Person("Villager",19,1-10*i,85);
                Person("Brother",27,1-10*i,-85);
            }
            Person("Sacristan",21,9,148);
            Person("Ketil",-14,-46,135);
            Person("Asa",-13,-46,165,1.21f);
            Person("Heahmund",16,-67,320);
            court.Choir=new[]{Person("Brother",22,0,180),Person("Brother",24,0,180)};
            court.Memory=Person("Sigtrygg",-13,23,180,1.89f).gameObject;
            court.Memory.SetActive(false);
            court.Draught=YuleBuilder.Tack("Cart horse",new V(0,0,3.3f),out _,out court.Legs);
            court.Draught.SetParent(court.Cart,false);
            HaldwickBuilder.FitHwita(F.Hound("Merchant hound",root,new V(-7,0,-32.8f),113,true));
            var lesson=m.gameObject.AddComponent<SwordLesson>();
            lesson.Mission=m;
            lesson.Court=true;
            lesson.Ulfr=player.GetComponent<Combatant>();
            lesson.Ulfr.Practice=true;
            var teacher=Person("Beornoth",-1,-141,180,1.87f).gameObject;
            Object.DestroyImmediate(teacher.GetComponentInChildren<Collider>());
            var cc=teacher.AddComponent<CharacterController>();
            cc.height=1.87f;cc.center=V.up*.935f;cc.radius=.33f;
            teacher.AddComponent<LocomotionMotor>();
            lesson.Sigtrygg=teacher.AddComponent<Combatant>();
            lesson.Sigtrygg.Practice=true;
            teacher.AddComponent<WeaponSwing>().Owner=lesson.Sigtrygg;
            lesson.Gate=Group("Yard boundary",root).gameObject;
            foreach(int side in new[]{-1,1})
            {
                var fence=lesson.Gate.AddComponent<BoxCollider>();
                fence.center=new V(side*8,1,0); fence.size=new V(.3f,2,16);
                fence=lesson.Gate.AddComponent<BoxCollider>();
                fence.center=new V(0,1,side*8); fence.size=new V(16,2,.3f);
            }
            lesson.Gate.SetActive(false);
            var wall=m.gameObject.AddComponent<ShieldWall>();
            wall.Mission=m;wall.View=cam.transform;wall.Drill=true;
            wall.Input=player.GetComponent<PlayerInputReader>();
            wall.Danes=Group("Beornoth's rank"); wall.Fyrd=Group("Saebald's rank");
            for(int i=-5;i<5;i++){StreamBuilder.Rank(wall,i,true);StreamBuilder.Rank(wall,i,false);}
            wall.Danes.gameObject.SetActive(false);wall.Fyrd.gameObject.SetActive(false);
            var goals=new List<BeatObjective>();
            BeatObjective Goal(string id,string label,float x=0,float z=0,MonoBehaviour play=null)
            {
                var o=Group(id,m.transform).gameObject.AddComponent<BeatObjective>();
                goals.Add(o);o.BeatId=id;o.Objective=label;o.Play=play;
                if(!play)
                {
                    o.transform.position=new V(x,1,z);
                    o.Zone=o.gameObject.AddComponent<ReachZone>();
                    o.Zone.Size=new V(4,4,3);
                }
                return o;
            }
            Goal("ch06_child","Follow Beornoth up Market Street.",0,-118);
            Goal("ch06_scout","Pass the gate guard.",0,-85);
            Goal("ch06_well","Walk to the well.",0,-48);
            Goal("ch06_stable","Look in on the royal stables.",1,-22);
            Goal("ch06_hall","Enter King Eadric’s hall.",0,15);
            Goal("ch06_yard","Meet Beornoth in the practice yard.",0,-2);
            Goal("enc_ch06_yard","Guard, then counter. First to three.",play:lesson);
            Goal("enc_ch06_drill","Join the front rank.",play:wall);
            Goal("ch06_minster","Join the procession at the minster.",23,3);
            Goal("ch06_lane","Follow the cross down to the river.",23,-19);
            Goal("ch06_river","Wade into the river.",23,-43);
            Goal("ch06_scriptorium","Collect Wynstan’s tablet at the writing desk.",-17,-10);
            Goal("ch06_infirmary","Have Hereswith bind your ribs.",-18,-22);
            Goal("enc_ch06_listen","Listen at three stalls.",play:court);
            Goal("ch06_roam","Chapter 6 complete  •  Explore Cyneburh",play:court);
            Goal("ch06_bed_minster","Rest in the minster.",23,10);
            Goal("ch06_bed_hostages","Rest in the hostages’ house.",15,-61);
            Goal("ch06_bed_beornoth","Rest under Beornoth’s roof.",-14,8);
            Goal("ch06_relic","Ask the sacristan about the empty reliquary.",21,8);
            Goal("ch06_amber","Look for blue wool by the market cross.",-9,-37);
            Goal("ch06_asa","Follow Ketil to Asa beside the amber stall.",-13,-47);
            Goal("ch06_boys","Find Tosti and Bersi at the hostages’ house.",15,-63);
            Goal("ch06_tally","Read the steward’s tally near the door.",15,-67);
            Goal("ch06_audience","Meet Eadric at the high table.",0,22);
            Goal("ch06_read","Practise your letters with Wynstan.",-17,-10);
            Goal("ch06_watch","Ask the watch about the ford.",0,-140);
            Goal("ch06_garden","Visit the infirmary garden.",-23,-23);
            Goal("ch06_memory_7","A white dog under a stall",-6,-32);
            Goal("ch06_memory_8","The bell at the minster",21,5);
            Goal("ch06_memory_9","The herb garden drain",-24,-23);
            Goal("ch06_memory_10","The king's tafl board",3,26);
            Goal("ch06_memory_11","Beornoth's doorpost",-12,4);
            Goal("ch06_memory_12","A boar penny in the mud",-6,-61);
            court.Household=Group("Haldwick household",root);
            Transform Guest(string name,float x,float z,float turn,float height=1.75f)
            {
                var t=Person(name,x,z,turn,height);
                t.SetParent(court.Household,true);
                return t;
            }
            court.Osric=Guest("Osric",0,21,180,1.83f);
            court.Leofrun=Guest("Leofrun",1.65f,21,200,1.65f);
            court.Prince=Guest("Wilfrith",-2.8f,21,120);
            court.Steward=Guest("Cynewald",2.9f,15,-60);
            court.Bassa=Guest("Bassa",2.4f,22.6f,220,1.69f);
            court.Waldric=Guest("Waldric",24,-37,0,1.98f);
            court.Hound=F.Hound("Hwita remembered",court.Household,new V(-1,0,22),120,true).transform;
            HaldwickBuilder.FitHwita(court.Hound.gameObject);
            court.Hound.gameObject.SetActive(false);
            var tannery=m.gameObject.AddComponent<Tannery>();
            tannery.Bearer=court.Bassa.gameObject.AddComponent<Combatant>();
            tannery.Bearer.Team=Team.Ally;
            tannery.Bearer.HasShield=false;
            tannery.Bearer.enabled=false;
            Guest("Saethryth",-7,-21,180,1.66f);
            Guest("Ecgi",-12,-23,90,1.41f);
            Guest("Alfdis",-12,-29,90,1.69f);
            Guest("Oswig",20,5,180);
            Guest("Hunig",-10,-43,130,1.6f);
            Guest("Breguswith",18,3,195,1.7f);
            Guest("Tette",-17,-64,105,1.64f);
            court.Ships=Group("Haldwick fleet",court.Household);
            for(int i=0;i<2;i++)
            {
                var ship=Group("Boar "+i,court.Ships);
                ship.position=new V(42+i*16,.86f,-46-i*6);
                ship.rotation=Quaternion.Euler(0,-90,0);
                ShipBuilder.Hull(ship,true);
            }
            for(int i=0;i<8;i++)Guest("Fyrdman",22+4*(i%2),-37-1.25f*(i/2),0);
            court.Guide=Group("Tablet marker",court.Household);
            court.Household.gameObject.SetActive(false);
            var fight=tannery.Knives=m.gameObject.AddComponent<CombatDirector>();
            fight.Player=lesson.Ulfr;
            var cutthroat=FarmBuilder.Defender("Cutthroat",PropModels.Rawhide);
            var hired=SandboxBuilder.Archetype("arch_hired_knife",a=>{
                a.Id="hired_knife";a.Weapon=WeaponKind.BeardedAxe;a.Health=48;
                a.Armour=ArmourKind.Wool;a.HasShield=true;a.Aggression=.43f;a.Prefab=cutthroat;
            });
            var def=SandboxBuilder.LoadOrCreate<EncounterDef>("Assets/_Wolf/Content/Encounters/enc_ch07_tannery.asset");
            def.Id="enc_ch07_tannery";def.Kind=EncounterKind.Skirmish;def.Morale=false;
            var spawns=new string[5];
            for(int j=0;j<5;j++) Group(spawns[j]="Knife"+j,root).position=new V(-29+j*3,.09f,-130+Mathf.Abs(j-2));
            def.Waves=new[]{new EncounterWave{Enemies=new[]{hired,hired,hired,hired},SpawnPoints=spawns}};
            EditorUtility.SetDirty(def);
            fight.Encounter=def;
            Goal("enc_ch07_feast","Mingle with the guests.",play:court);
            Goal("ch07_stagger","Reach the door.",play:court);
            Goal("enc_ch07_witness","Question four witnesses.",play:court);
            Goal("enc_ch07_search","Inspect the buttery.",play:court);
            Goal("tail_ch07_bassa","Follow Bassa.",play:court);
            Goal("enc_ch07_tannery","Defend Bassa.",play:tannery);
            Goal("ch07_hunig","Check Mother Hunig’s herbs.",-9,-44);
            Goal("ch07_breguswith","Find Breguswith by the minster.",18,2);
            Goal("ch07_tette","Visit Tette near the dye vats.",-16,-65);
            Goal("ch07_steward","Confront Cynewald in the guest yard.",-21,-70);
            Goal("ch07_roam","Chapter 7 complete",play:court);
            Goal("ch07_letter","Read Leofrun’s letter in the garden.",-22,-23);
            Goal("ch07_friend","Check on Beornoth at the yard.",-10,5);
            Goal("ch07_record","Review the record with Wynstan.",-17,-10);
            court.West=Group("Selwood and Somerset",root);
            Transform West(string name,float x,float z,float yaw=180,float height=1.76f)
            {
                var t=Person(name,x,z,yaw,height);
                t.SetParent(court.West,true);
                return t;
            }
            court.Fens=Group("The Fen Kingdom",root);
            Transform FenActor(string role,float x,float z,float yaw,float height=1.76f)
            {
                var actor=Person(role,x,z,yaw,height);
                actor.SetParent(court.Fens,true);
                return actor;
            }
            court.Fowler=FenActor("Mildgyth",618,304,180,1.68f);
            court.GuideBoy=FenActor("Cudda",611,292,153,1.51f);
            court.SaltEye=FenActor("Hogni",610,715,210,1.84f);
            court.Ferryman=FenActor("Beonna",609,286,128);
            FenActor("Wilburh",612,313,172,1.65f);
            FenActor("Ceolwine",608,285,170);
            for(int j=0;j<14;j++)
                FenActor(j%3==0?"Brother":j%3==1?"Villager":"Fyrdman",j%2==0?632:610,280+j*3.7f,j%2==0?-90:90);
            court.Punt=Group("Alder punt",court.Fens);
            court.Pole=Group("Punt pole",court.Fens);
            court.Sparks=Group("Gull Reach fires",court.Fens);
            court.RaidFlames=Group("The burning landing",court.Fens);
            court.FenGear=new[]{Group("Ice axe cache",court.Fens),Group("Stake wall",court.Fens),Group("Fen fishery",court.Fens)};
            court.FenTools=new Transform[12];
            court.Fens.gameObject.SetActive(false);
            // Joins the court last: the others' looks and baked bodies go by their place in the list.
            court.Swan=Group("Swanholm");
            Transform Truce(string role,float x,float z,float height,float yaw=180)
            {
                var actor=Person(role,x,z,yaw,height);
                actor.SetParent(court.Swan,true);
                return actor;
            }
            court.Jarl=Truce("Sigtrygg",800,402.5f,1.89f);
            // He comes to the truce without his helmet.
            var bare=court.Jarl.GetComponentInChildren<Wolf.Player.UlfrPose>(true);
            bare.Headgear.gameObject.SetActive(false);
            Folk.Hair(bare.Groom,"hairSilver");
            court.Rower=Truce("Kolbeinn",806,416,1.72f);
            court.Ravens=new[]{Truce("Grim",796,404,1.86f),Truce("Raider_Raven",806,406,1.79f)};
            Transform Prop(string id)=>Group(id,court.Swan);
            court.Skiff=Prop("Ice punt");court.Toy=Prop("Carved horse");court.Whittle=Prop("Whittling knife");
            court.GreyWolf=Prop("Grey Wolf");court.Token=Prop("Osric's ring");court.Tether=Prop("Wrist cord");
            court.MereIce=Prop("Wide Mere ice");court.MereWater=Prop("Wide Mere thaw");
            // The memory of 867 plays in the king's hall, with Swanholm switched on.
            court.Pouch=Prop("Thirty pieces");court.Lantern=Prop("Postern lantern");
            foreach(var t in new[]{court.Pouch,court.Lantern,court.MereWater,court.Tether})t.gameObject.SetActive(false);
            // The searched and the dead must not block a camera or a boot.
            foreach(var t in court.Ravens)foreach(var col in t.GetComponentsInChildren<Collider>())col.enabled=false;
            court.Swan.gameObject.SetActive(false);
            court.Siege=Group("Cyneburh under siege",root);
            court.RoofFire=Group("Burning hall",root);
            court.Hrolf=Person("Hrolf",0,-142,0,1.94f);
            court.Stormers=new Transform[6];
            for(int j=0;j<6;j++)
                court.Stormers[j]=Person("Raider_Breach"+j,j%3-1,-151-j/3*2,0);
            court.Vessel=Group("Osric’s escape",court.Siege);
            ShipBuilder.Hull(court.Vessel);
            court.Vessel.rotation=Quaternion.Euler(0,90,0);
            court.Brothers=new Transform[5];
            for(int j=0;j<5;j++)
            {
                var brother=Person("Brother",425+j,110);
                brother.SetParent(court.Siege,true);
                court.Brothers[j]=brother;
            }
            court.Blockades=new Transform[3];
            court.Actions=new Transform[24];
            for(int road=0;road<3;road++)
            {
                int x=370+30*road;
                court.Blockades[road]=Group("Barricade "+road,court.Siege);
                court.Blockades[road].position=new V(x,0,64);
                for(int j=0;j<8;j++)
                {
                    var station=Group("Rescue "+road+"."+j,court.Siege);
                    station.position=new V(x+new[]{-4,4,-4,4,0,-5,5,0}[j],0,new[]{47,50,54,57,61,42,60,52}[j]);
                    court.Actions[road*8+j]=station;
                }
            }
            court.Siege.gameObject.SetActive(false);
            court.RoofFire.gameObject.SetActive(false);
            court.Hrolf.gameObject.SetActive(false);
            foreach(var t in court.Stormers)t.gameObject.SetActive(false);
            court.Winter=Group("Witan lists",root);
            court.Chest=Group("Charter chest",root);
            court.Tafl=Group("Osric’s board",root);
            court.WatchFire=Group("Eorlsdun",root);
            court.WatchFire.position=new V(0,0,-180);
            court.Watchmen=new[]{Person("Vigil guard",1,-76),Person("Cynewald’s knife",-1,-76)};
            West("Ceolmund",218,352,127);
            West("Gunnar",222,352,233);
            West("Shepherd",207,405,98);
            West("Clerk",235,390,254);
            West("Wulfhild",217,1024,106,1.64f);
            West("Miller",216,1093,70);
            West("Raider",224,1094,260,1.64f);
            court.Priest=West("Ealhstan",262,82,175);
            court.Burner=West("Burner",257,47,120);
            West("Reeve",222,505,205);
            West("Harvester",216,506,126,1.65f);
            court.Sister=West("Eydis",220,1103,180,1.74f);
            court.Crow=West("Skuli",228,1104,238,1.87f);
            court.Hild=West("Hild",211,1032,122,1.74f);
            court.Prisoners=new Transform[8];
            for(int j=0;j<8;j++)court.Prisoners[j]=West(j%2==0?"Villager":"Gytha",209+j%4,1097+j/4*1.6f,124,1.67f);
            court.Fleet=new Transform[3];
            for(int j=0;j<3;j++)
            {
                var keel=court.Fleet[j]=Group("Parrett keel "+j,court.West);
                keel.position=new V(j==2?250:206+j*14,.89f,1109+j%2*2);
                keel.rotation=Quaternion.Euler(0,90,0);
                ShipBuilder.Hull(keel);
                for(int k=0;k<4;k++)West("Fyrdman",keel.position.x-2+k*1.36f,keel.position.z,180).SetParent(keel,true);
            }
            court.Wolves=new Transform[4];
            for(int j=0;j<4;j++)
            {
                var wolf=F.Hound("Selwood wolf",court.West,new V(255+j*3,0,69),180,false);
                HaldwickBuilder.FitHwita(wolf);
                foreach(var col in wolf.GetComponentsInChildren<Collider>())col.enabled=false;
                var fur=FieldArt.Surface("Hwita",new Color(.37f,.31f,.28f),.24f,false,false);
                wolf.GetComponentInChildren<SkinnedMeshRenderer>().sharedMaterial=fur;
                court.Wolves[j]=wolf.transform;
            }
            court.Mount=YuleBuilder.Tack("Road mount",V.zero,out court.Seat,out court.Hooves);
            court.Escort=YuleBuilder.Tack("Companion mount",V.zero,out court.Pillion,out court.EscortLegs);
            court.Mount.SetParent(court.West,false);court.Escort.SetParent(court.West,false);
            court.West.gameObject.SetActive(false);
            court.Rain=Group("Autumn rain",root);
            court.Sentry=Person("House guard",-16,-76,180);
            court.Sentry.gameObject.SetActive(false);
            court.Beacon=Group("Thegn's beacon",court.West);
            var raid=m.gameObject.AddComponent<SomersetRaid>();
            raid.Fight=fight;raid.Court=court;
            var axe=FarmBuilder.Defender("Raven",PropModels.Blood);
            var spear=FarmBuilder.Defender("Picket",PropModels.Rawhide,true);
            var sister=FarmBuilder.Defender("Eydis",F.Haldwick);
            EnemyArchetype Raider(string id,GameObject prefab,int hp,bool pole=false)=>SandboxBuilder.Archetype("arch_west_"+id,a=>{
                a.Id=id;a.Weapon=pole?WeaponKind.Spear:WeaponKind.BeardedAxe;a.Health=hp;
                a.Armour=ArmourKind.Wool;a.HasShield=true;a.Aggression=.44f;a.Prefab=prefab;
            });
            var raven=Raider("raven",axe,46);
            var guard=Raider("picket",spear,42,true);
            var eydis=Raider("eydis",sister,92);
            EncounterDef Band(string id,int z,params EnemyArchetype[] men)
            {
                var d=SandboxBuilder.LoadOrCreate<EncounterDef>("Assets/_Wolf/Content/Encounters/"+id+".asset");
                d.Id=id;d.Kind=men.Length==1 && !id.StartsWith("enc_ch09")?EncounterKind.Holmgang:EncounterKind.Skirmish;
                d.Morale=false;
                string[] pins=new string[men.Length+1];
                for(int i=0;i<pins.Length;i++)
                {
                    bool trial=id is "enc_ch09_waldric" or "enc_ch09_frank";
                    bool siege=id.StartsWith("enc_ch10_");
                    bool marsh=id.StartsWith("enc_ch11_"),mere=id.StartsWith("enc_ch12_");
                    var spawn=Group(pins[i]=id+"Spawn"+i,mere?court.Swan:marsh?court.Fens:siege?court.Siege:trial?root:court.West);
                    spawn.position=new V((mere?808:marsh?(id=="enc_ch11_hurdles"?586:id=="enc_ch11_raid"?614:600):siege?Cyneburh.RescueX(id):trial?0:220)+((i+1)/2)*(i%2==0?2:-2),.05f,z+i%2);
                    spawn.rotation=Quaternion.Euler(0,180,0);
                }
                d.Waves=new[]{new EncounterWave{Enemies=men,SpawnPoints=pins}};
                EditorUtility.SetDirty(d);
                return d;
            }
            var huskarl=Raider("fireguard",FarmBuilder.Defender("Raider_Fireguard",PropModels.Blood),61);
            huskarl.Armour=ArmourKind.Gambeson;huskarl.Aggression=.61f;
            EditorUtility.SetDirty(huskarl);
            var frank=Raider("waldric",FarmBuilder.Defender("Waldric",F.Watch),100);
            var fury=Raider("frank",frank.Prefab,86);
            frank.Armour=ArmourKind.Mail;frank.BlockChance=new[]{.28f,.48f,.64f,.76f};
            fury.ApproachSpeed=4.8f;fury.BreatherMin=.55f;fury.BreatherMax=1.55f;fury.HasShield=false;fury.Aggression=.83f;
            EditorUtility.SetDirty(frank);EditorUtility.SetDirty(fury);
            var grim=AssetDatabase.LoadAssetAtPath<EnemyArchetype>("Assets/_Wolf/Content/Enemies/arch_grim.asset");
            var truce=Band("enc_ch12_truce_ambush",415,guard,raven,raven,raven);
            var second=Band("enc_ch12_truce_second",419,grim,huskarl,raven);
            truce.Waves=new[]{truce.Waves[0],second.Waves[0]};
            truce.WaveDelay=1.6f;
            EditorUtility.SetDirty(truce);
            raid.Bands=new[]{truce,
                Band("enc_ch11_ice",716,raven,guard,raven,guard),
                Band("enc_ch11_stores",724,guard,raven,huskarl,guard,raven),
                Band("enc_ch11_hurdles",344,raven,huskarl,guard,raven),
                Band("enc_ch11_raid",302,huskarl,guard,raven,raven,guard),
                Band("enc_ch10_k_first",13,raven,guard,huskarl,guard),
                Band("enc_ch10_k_second",34,guard,raven,guard),
                Band("enc_ch10_k_third",84,raven,guard,huskarl,guard),
                Band("enc_ch10_k_final",105,huskarl,guard,raven,huskarl,guard,raven),
                Band("enc_ch10_l_first",13,raven,guard,huskarl,guard),
                Band("enc_ch10_l_second",34,guard,raven,guard),
                Band("enc_ch10_l_third",84,raven,guard,huskarl,guard),
                Band("enc_ch10_l_final",105,huskarl,guard,raven,huskarl,guard,raven),
                Band("enc_ch10_w_first",13,raven,guard,huskarl,guard),
                Band("enc_ch10_w_second",34,guard,raven,guard),
                Band("enc_ch10_w_third",84,raven,guard,huskarl,guard),
                Band("enc_ch10_w_final",105,huskarl,guard,raven,huskarl,guard,raven),
                Band("enc_ch09_byre",1034,raven,guard,raven,raven,guard,raven),
                Band("enc_ch09_mill",1100,guard,raven,raven,guard),
                Band("enc_ch09_waldric",4,frank),
                Band("enc_ch09_frank",4,fury),
                Band("enc_ch08_ditch",1005,raven,guard,raven,guard),
                Band("enc_ch08_farm",1035,raven,guard,raven,guard,raven),
                Band("enc_ch08_bluff",1035,raven,guard,raven),
                Band("enc_ch08_eydis_duel",1103,eydis),
                Band("enc_ch08_jetty",1100,raven,raven,guard,raven,guard),
                Band("enc_ch08_pen",1100,raven,guard,raven,guard)};
            foreach(var d in raid.Bands)if(!d.Id.EndsWith("bluff"))Goal(d.Id,"Break the raiders’ line.",play:raid);
            foreach(var id in new[]{"sq_race","sq_horn","sq_wrestle","sq_board_one","sq_board_two","sq_window","sq_wolves","ch08_road","ch08_canter","ch08_home"})
                Goal(id,"Follow the road.",play:court);
            Goal("enc_ch08_lane","Drive them to the landing.",play:wall);
            Goal("sq_wager_hall","Accept Beornoth’s challenge.",-12,5);
            Goal("sq_mount","Meet Saebald at the royal stables.",3,-22);
            Goal("sq_yard","Enter the wrestling ring.",0,1);
            Goal("sq_basket","Collect the herb basket at the market.",-9,-44);
            Goal("sq_garth","Meet Leofrun in the herb garden.",-22,-23);
            Goal("sq_herbs","Ask Hunig about the knotted herbs.",-9,-44);
            Goal("sq_meadow","Meet Leofrun at the river bend.",20,-39);
            Goal("sq_hearth","Find Leofrun beside the hearth.",2,21);
            Goal("sq_scribe","Speak to Wynstan in the scriptorium.",-17,-10);
            Goal("sq_cross","Find the double cross on the oak.",260,17);
            Goal("sq_cart","Inspect the wine cart’s broken hoop.",262,32);
            Goal("sq_burner","Find the charcoal burner.",258,46);
            Goal("sq_hut","Speak to the priest at the hermitage.",261,80);
            Goal("sq_water","Fetch water at the spring.",255,70);
            Goal("sq_wine","Follow the spilled wine to the forest edge.",260,21);
            Goal("sq_escort","Bring Ealhstan to the horses.",260,3);
            Goal("sq_board","Join Eadric at the tafl board.",2,24);
            Goal("ch11_blanket","Check on the wounded beside the last punt.",395,102);
            Goal("ch11_linen","Recover the dry sailcloth beside the casks.",404,109);
            Goal("ch11_return","Bring the linen to Beornoth.",396,103);
            Goal("ch11_roll","Take Wynstan’s list of survivors.",403,106);
            Goal("ch11_find","Look for the missing oarsman on the jetty.",399,112);
            Goal("ch11_report","Tell Wynstan whose name to cross off.",403,106);
            Goal("ch11_council","Meet the council by the fowler’s hut.",618,303);
            Goal("ch11_face","Visit the survivors by the peat fire.",612,291);
            Goal("ch11_store","Find the eel house at Sedgeholt.",612,706);
            Goal("ch11_willow","Follow the cut steps to the watch-willow.",610,1106);
            Goal("ch11_bell","Examine the bronze bell on the sledge.",615,1138);
            Goal("ch11_lode","Inspect the icebound fleet.",603,1151);
            Goal("ch11_road","Meet the scouts on the hurdle road.",586,333);
            Goal("ch11_tracks","Follow the muddy tracks to the landing.",613,312);
            Goal("ch11_purse","Search the silver scale at the fish rack.",628,296);
            Goal("ch11_watch","Question the watchers at the south fire.",609.8f,284);
            Goal("ch11_truce","Speak to Eadric about a truce.",618,303);
            Goal("ch11_fire","Return to the peat fire.",612,291);
            Goal("ch11_flag","Inspect the war council’s preparations.",628,306);
            foreach(var id in new[]{"punt","landing","lode_punt","skates","traps","eels","mere","wain","channel","torches"})
                Goal("ch11_"+id,"Follow Mildgyth.",play:court);
            foreach(var id in new[]{"ch12_mere","ch12_swans"})Goal(id,"Cross Wide Mere.",play:court);
            Goal("ch12_arrow","Meet Beornoth at the north landing.",613,314);
            Goal("ch12_grim","Search Grim’s body.",796.6f,403);
            Goal("ch12_purse","Search the raven’s purse.",806,405);
            Goal("ch12_monk","Find Wynstan by the peat fire.",612,291);
            Goal("ch12_king","Speak to Eadric at the council fire.",618,303);
            Goal("ch12_water","Look out from the north landing.",613,312);
            Goal("ch12_roam","Explore Hartsey • Interact to open the tablet.",play:court);
            Goal("ch11_roam","Explore Hartsey • Interact to open the tablet.",play:court);
            Goal("ch10_note","Read the folded note by the scriptorium lamp.",-17,-10);
            Goal("ch10_note_reply","Bring your answer to the herb garden.",-21,-23);
            Goal("ch10_cake","Find Wilfrith and the bean cake.",-3,20);
            Goal("ch10_office","Talk to Wynstan before the midnight office.",3,17);
            Goal("ch10_friend","Speak to Beornoth at the hall door.",-3,15);
            Goal("ch10_hearth","Meet Leofrun beside the hearth.",2,21);
            Goal("ch10_verdict","Take your place at the high table.",0,22);
            Goal("ch10_k_second","Reach the cellar.",370,24);
            Goal("ch10_k_third","Reach the inner yard.",370,74);
            Goal("ch10_k_last","Reach the bower stair.",370,96);
            Goal("ch10_l_second","Reach the guest hall.",400,24);
            Goal("ch10_l_third","Reach the dye vats.",400,74);
            Goal("ch10_l_last","Reach the jetty.",400,96);
            Goal("ch10_w_second","Reach the minster gate.",430,24);
            Goal("ch10_w_third","Reach the cloister.",430,74);
            Goal("ch10_w_last","Reach the chapel doors.",430,96);
            Goal("enc_ch10_door","Hold the hall door.",play:wall);
            Goal("ch10_bank","Explore the bank • Interact to read the tablet.",play:court);
            Goal("ch10_casks","Clear the obstruction.",play:court);
            Goal("ch10_rope","Clear the obstruction.",play:court);
            Goal("ch10_lift","Clear the obstruction.",play:court);
            Goal("ch10_sluice","Clear the obstruction.",play:court);
            Goal("ch10_hide","Clear the obstruction.",play:court);
            Goal("ch10_bellrope","Clear the obstruction.",play:court);
            Goal("ch10_drain","Clear the obstruction.",play:court);
            Goal("ch10_signal","Clear the obstruction.",play:court);
            Goal("ch09_border_oak","Hear both claims at the moot oak.",220,350);
            Goal("ch09_border_stone","Inspect the clay at the foot of the stone.",231,373);
            Goal("ch09_border_shepherd","Question the shepherd beside the fence.",208,405);
            Goal("ch09_border_clerk","Find the clerk outside the reeve’s shelter.",234,390);
            Goal("ch09_border_tally","Read the tally on the cask.",236,392);
            Goal("ch09_border_thorn","Match the roots to the old grant.",210,338);
            Goal("ch09_border_judge","Return to the moot to give judgement.",220,350);
            Goal("ch09_byre","Find the family by the thatched byre.",220,1024);
            Goal("ch09_mill","Reach the sacks on the landing.",220,1094);
            Goal("ch09_prayer","Find Eadric in the minster close.",24,8);
            Goal("ch09_garth","Find Leofrun in the herb beds.",-21,-23);
            Goal("ch09_cell","Visit the hostages’ house.",-12,-29);
            Goal("ch09_seal","Compare the wax seals with Wynstan.",-17,-10);
            Goal("ch09_cenwulf","Bring Cenwulf from the market.",-2,-47);
            Goal("ch09_hermit","Fetch Ealhstan by the river gate.",20,-39);
            Goal("ch09_sister","Meet Eydis at the hostages’ house.",-12,-29);
            Goal("ch09_mass","Meet the bishop at Mass.",24,8);
            Goal("ch09_bribe","Find the household servant in the market.",-9,-44);
            Goal("ch09_cast","Read the impression in the scriptorium.",-17,-10);
            Goal("ch09_door","Walk to the Witan. Finish court errands before entering.",0,11);
            Goal("ch09_wall","Count the last riders with Ceolberht.",0,-57);
            Goal("ch09_guard","Secure the charter.",play:court);
            Goal("ch09_theft","Steal back the charter.",play:court);
            Goal("ch08_stable","Mount up at the stables.",3,-22);
            Goal("ch08_farm","Investigate the looted farm.",220,1024);
            Goal("ch08_muster","Join the shield wall in the lane.",220,1050);
            m.Objectives=goals.ToArray();
            court.Spots=new Transform[5];
            string[] pairs={"Woolwife Weaver","Groom Girl","Smith Thegn","Pilgrim Carter","Watchman Porter"};
            V[] points={new(-6,0,-37),new(5,0,-48),new(-7,0,-59),new(15,0,2),new(3,0,-140)};
            for(int i=0;i<points.Length;i++)
            {
                var p=points[i];
                var spot=court.Spots[i]=Group("Listen "+i,root);
                spot.position=p+V.up;
                var names=pairs[i].Split(' ');
                Person(names[0],p.x-1,p.z+1.75f,125);
                Person(names[1],p.x+1,p.z+1.75f,235);
            }
            court.Swan.SetParent(root,false);
            HaldwickBuilder.Hud(kit,panel,m,null);
            LevelDetail.Finish("Court");
            // Surfaces only tiles primitives. The sculpted channels use the same current.
            court.West.Find("Thornford").GetComponent<MeshRenderer>().sharedMaterial=court.River.sharedMaterial;
            court.Siege.Find("ColdAvon").GetComponent<MeshRenderer>().sharedMaterial=court.River.sharedMaterial;
            court.Fens.Find("HartseyLode").GetComponent<MeshRenderer>().sharedMaterial=court.River.sharedMaterial;
            court.Parrett.sharedMaterial=court.River.sharedMaterial;
            court.West.Find("SelwoodSpring").GetComponent<MeshRenderer>().sharedMaterial=court.River.sharedMaterial;
            string path=Levels+SessionFlow.CourtLevel+".unity";
            if(!EditorSceneManager.SaveScene(scene,path)) throw new System.Exception(path);
            HaldwickBuilder.AddToBuild(path);
            Debug.Log("[Court] Cyneburh saved");
        }
    }
}
