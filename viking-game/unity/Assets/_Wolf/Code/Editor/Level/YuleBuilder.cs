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
    public static partial class YuleBuilder
    {
        [MenuItem("Wolf/Levels/Build Chapter 1")]
        public static void BuildBatch()=>Build(false);

        [MenuItem("Wolf/Levels/Build Chapter 3")]
        public static void BuildSpring()=>Build(true);

        static void Build(bool spring)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var kit = new SandboxKit();
            var panel = StorySandboxBuilder.PanelSettingsAsset();
            var runner = StorySandboxBuilder.StoryRig(panel, StorySandboxBuilder.ImportCutscenes(), null);
            runner.GetComponent<DirectPlayStart>().Sequence = spring?"dlg_ch03_start":"dlg_ch01_start";
            var start = spring?new Vector3(47,.04f,-34):new Vector3(0,.04f,-128);
            var camera = MainCamera(start + new Vector3(0,2,-4), Quaternion.Euler(12,0,0));
            var player = kit.Player(start, Quaternion.identity, camera.transform);
            var rig = CameraRig(player);
            rig.LockOn.GetComponent<Unity.Cinemachine.CinemachineFollow>().FollowOffset = new Vector3(3.1f,1.25f,-2.45f);
            foreach (var view in new[] { rig.Explore, rig.LockOn })
                view.gameObject.AddComponent<Unity.Cinemachine.CinemachineDeoccluder>().IgnoreTag = "Player";
            var mission = new GameObject(spring?"Spring":"Yule").AddComponent<MissionDirector>();
            mission.Runner = runner;
            mission.Player = player.transform;
            mission.Motor = player.GetComponent<LocomotionMotor>();
            mission.CameraTarget = rig.GetComponentInChildren<CameraTarget>();
            mission.EncounterKinds = new[] { "minigame", "holmgang" };
            player.GetComponent<PlayerCombat>().enabled = false;
            player.GetComponent<LockOnService>().enabled = false;
            var interaction = player.AddComponent<InteractionSystem>();
            var y = mission.gameObject.AddComponent<Yule>();
            y.Mission = mission;
            y.Input = interaction.Input = player.GetComponent<PlayerInputReader>();
            y.Rig = rig;
            y.Ulfr = player.GetComponentInChildren<UlfrPose>();
            y.Sun = Sun();
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(.55f,.64f,.74f);
            RenderSettings.fogDensity = .016f;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.43f,.48f,.58f);
            Landscape(y,spring);
            Mount(y,start);
            var duel = spring?null:Duel(y);
            SpawnPoint Spawn(string seq, float x, float z, bool always = true)
            {
                var sp = Group(seq,mission.transform).gameObject.AddComponent<SpawnPoint>();
                sp.Sequence = "dlg_ch01_"+seq;
                sp.OnEnter = always;
                sp.transform.position = new Vector3(x,.08f,z);
                return sp;
            }
            mission.Spawns = new[] {
                Spawn("hall_entry",0,6), Spawn("hall",0,6,false), Spawn("toast",2,39),
                Spawn("night",-18,-10), Spawn("vigil",-18,8,false),
                Spawn("holmgang",40,-25.55f), Spawn("cloak",40,-25.55f,false),
                Spawn("fireside",0,10), Spawn("winter",0,10)
            };
            BeatObjective Goal(string id,string text,MonoBehaviour play=null,float x=0,float z=0)
            {
                var o = Group(id,mission.transform).gameObject.AddComponent<BeatObjective>();
                o.BeatId = id;
                o.Objective = text;
                o.Play = play;
                if (z != 0)
                {
                    o.transform.position = new Vector3(x,1,z);
                    o.Zone = o.gameObject.AddComponent<ReachZone>();
                    o.Zone.Size = new Vector3(6,4,4);
                }
                return o;
            }
            var feast = Goal("ch01_feast","Make the rounds.",y);
            feast.Goal = BeatGoal.Talk;
            feast.Targets = Hall(y);
            var roads=mission.gameObject.AddComponent<WinterRoads>();
            roads.Yule=y;
            mission.LeaveOn=new[]{"dlg_ch02_start"};
            mission.LeaveTo=SessionFlow.MonasteryLevel;
            roads.Scout=SteadingBuilder.Person("Watchman",mission.transform,new Vector3(-3,0,-11),15,1.78f,F.Watch).transform;
            roads.Lantern=Group("Beacon");
            roads.Lantern.position=new Vector3(2.6f,0,-112);
            roads.LostHammer=Group("Lost hammer");
            roads.LostHammer.position=new Vector3(36,0,-21);
            roads.Pouch=Group("Winter offering");
            roads.Pouch.position=new Vector3(-4,0,22);
            HouseFinish.Roads(roads);
            foreach(var prop in new[]{roads.Scout,roads.Lantern,roads.LostHammer,roads.Pouch}) prop.gameObject.SetActive(false);
            mission.Objectives = new[] {
                Goal("ch01_roam","Explore the steading.",roads),
                Goal("ch01_ride","Ride forward to Sigtrygg’s gate.",y,0,-8),
                Goal("ch01_door","Enter the great hall.",null,0,2), feast,
                Goal("enc_ch01_knives","Throw five knives at the knot.",y),
                Goal("ch01_forge","Find Eydis at the forge.",null,-18,6),
                Goal("ch01_grove","Follow the fires north to the sacred grove.",null,-18,147),
                Goal("ch01_staves","Read the staves.",y),
                Goal("enc_ch01_holmgang","Draw first blood on the cloak.",duel)
            };
            if(spring) Spring(y,roads);
            HaldwickBuilder.Hud(kit,panel,mission,interaction);
            string path = "Assets/_Wolf/Scenes/Levels/act1/" + (spring?SessionFlow.SpringLevel:SessionFlow.YuleLevel) + ".unity";
            LevelDetail.Finish(spring?"Spring":"Yule");
            if (!EditorSceneManager.SaveScene(scene,path)) throw new System.Exception("Could not save " + path);
            HaldwickBuilder.AddToBuild(path);
            AssetDatabase.SaveAssets();
            Debug.Log("[Level] built " + path);
        }

        static Transform Box(string name,Transform parent,float x,float y,float z,float width,float height,float depth,Material mat,bool solid=false) =>
            Block(PrimitiveType.Cube,name,parent,new Vector3(x,y,z),new Vector3(width,height,depth),mat,solid).transform;

        internal static Transform Tack(string name,Vector3 start,out Transform saddle,out Transform[] legs)
        {
            var h = Group(name);
            h.position = start;
            var mane=Mat("M_HorseHair",new Color(.08f,.054f,.042f),.23f);
            foreach(int side in new[]{-1,1})
                Block(PrimitiveType.Sphere,"Eye",h,new Vector3(.164f*side,2.029f,1.209f),Vector3.one*.042f,mane,false);
            HouseFinish.Saddle(h);
            saddle = Group("Saddle",h);
            saddle.localPosition = Vector3.up*.98f;
            legs = new Transform[4];
            for(int i=0;i<4;i++)
            {
                var l = legs[i] = Group("Leg",h);
                l.localPosition = new Vector3(i%2==0 ? -.2f:.2f,1.14f,i<2 ? -.55f:.55f);
            }
            return h;
        }

        static void Mount(Yule y, Vector3 start)
        {
            var h=y.Horse=Tack("Kolfaxi",start,out y.Saddle,out y.Legs);
            var source=AssetDatabase.LoadAssetAtPath<GameObject>(Surfaces.Dir+"/Kolfaxi.fbx");
            var model=Object.Instantiate(source);
            var filter=model.GetComponentInChildren<MeshFilter>();

            const string asset=Surfaces.Dir+"/KolfaxiRest.asset";
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(asset);
            if(!mesh)
            {
                mesh=new Mesh { name="Kolfaxi" };
                AssetDatabase.CreateAsset(mesh,asset);
            }
            mesh.Clear(false);
            var src=filter.sharedMesh;
            var vertices=src.vertices;
            var normals=src.normals;
            for(int i=0;i<vertices.Length;i++)
            {
                vertices[i]=filter.transform.TransformPoint(vertices[i]);
                normals[i]=filter.transform.TransformDirection(normals[i]);
            }
            mesh.vertices=vertices;
            mesh.normals=normals;
            mesh.uv=src.uv;
            mesh.subMeshCount=src.subMeshCount;
            for(int j=0;j<src.subMeshCount;j++) mesh.SetTriangles(src.GetTriangles(j),j);
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            if(mesh.bounds.size.y<2 || mesh.bounds.size.y>2.6f) throw new System.Exception("Horse dimensions "+mesh.bounds);
            EditorUtility.SetDirty(mesh);
            y.HorseMesh=mesh;
            y.HorseMaterials=Coat(filter.GetComponent<MeshRenderer>().sharedMaterials);
            Object.DestroyImmediate(model);
            h.gameObject.SetActive(false);
        }

        internal static Material[] Coat(Material[] slots) => System.Array.ConvertAll(slots,m=>m.name switch
        {
            "Hide" => FieldArt.Surface("KolfaxiCoat",Color.white,.38f,false,false),
            "Hooves" => FieldArt.Surface("KolfaxiHorn",Color.white,.42f,false,false),
            "Muzzle" => FieldArt.Surface("KolfaxiMuzzle",Color.white,.53f,false,false),
            _ => throw new System.InvalidOperationException("Unexpected Kolfaxi slot "+m.name)
        });

        static Interactable[] Hall(Yule y)
        {
            var h = Group("Longhouse");
            var guests = Group("Feast",h);
            y.Guests = guests.gameObject;
            Box("Floor",h,0,-.05f,22.25f,.1f+12,.14f,45.5f,F.Wood,true);
            Box("Gable",h,0,3,45,12,6,.3f,F.Wood,true);
            foreach(int end in new[]{0,45})
                for(int i=0;i<10;i++)
                    Box("Rafter",h,0,6+i*.25f,end,11-i, .3f,.32f,F.Wood);
            Box("Ridge",h,0,8.45f,22,.42f,.4f,48,F.Wood);
            Box("Lintel",h,0,5,0,6,2,.4f,F.Wood,true);
            Box("High table",h,0,.72f,40,6,.14f,1,F.Wood,true);
            Box("Dais",h,0,.035f,42,5,.04f,2,F.Wood);
            Box("Seat back",h,0,1.5f,42.7f,1.6f,3,.25f,PropModels.Blood);
            for(int i=-5;i<=5;i++)
                PropModels.Shield("House shield",h,new Vector3(Mathf.Abs(i)<4?i*.94f:i+Mathf.Sign(i)*.18f,3.4f+.18f*(5-Mathf.Abs(i)),44.7f),Quaternion.Euler(0,180,0),i%2==0 ? PropModels.Blood:F.Watch,PropModels.Bone);
            foreach(int side in new[]{-1,1})
            {
                Box("Doorpost",h,side*4.25f,3,0,3.5f,6,.3f,F.Wood,true);
                Box("Wall",h,side*6,3,22.5f,.26f,6,45,F.Wood,true);
                Box("Roof",h,side*3.2f,7,22,7.6f,.4f,47,F.Wood).localRotation=Quaternion.Euler(0,0,-side*25);
                for(int i=3;i<45;i+=6)
                {
                    Box("Beam",h,side*5.6f,3,i,.46f,6,.46f,F.Wood,true);
                    Box("Banner",h,side*5.79f,3,i+2,.08f,4,1.7f,PropModels.Blood);
                    HaldwickBuilder.Fire("Sconce",h,new Vector3(side*5,2.2f,i),3,8);
                }
                for(int i=14;i<36;i+=7)
                {
                    Box("Board",h,side*4.55f,.78f,i,.8f,.12f,4,F.Wood,true);
                    foreach(int end in new[]{-1,1})
                    {
                        SteadingBuilder.Person("Guest",guests,new Vector3(side*5.2f,0,i+end),-side*90,1.65f,end==1 ? F.Merchant:F.Watch);
                    }
                }
            }
            for(int i=16;i<33;i+=4)
            {
                Box("Hearth",h,0,.14f,i,1.4f,.28f,3.9f,PropModels.Iron,true);
                HaldwickBuilder.Fire("Coals",h,new Vector3(0,.4f,i),5,9);
                for(int n=0;n<8;n++)
                {
                    float z=i-1.6f+.43f*n;
                    Box("Log",h,0,.35f,z,1.05f,.18f,.22f,F.Wood).localRotation=Quaternion.Euler(0,n%2==0 ? 15:-15,0);
                    Block(PrimitiveType.Sphere,"Flame",h,new Vector3(.24f*(n%3-1),.53f,z),new Vector3(.22f,.36f+.18f*(n%3),.23f),F.Flame,false);
                }
            }
            y.Hammer = HouseFinish.OathHammer(h);
            y.Hammer.SetActive(false);
            Box("Target",h,-3,1.25f,17,1.95f,2.5f,.25f,F.Wood,true);
            y.Knot = Block(PrimitiveType.Cylinder,"Knot",h,new Vector3(-3,2.02f,16.85f),Quaternion.Euler(90,0,0),new Vector3(.46f,.025f,.46f),PropModels.Blood,false).transform;
            y.Aim = Block(PrimitiveType.Sphere,"Aim",h,y.Knot.position,Vector3.one*.1f,F.Gold,false).transform;
            y.Knife = Box("Knife",h,0,0,0,.05f,.08f,.43f,F.Steel);
            y.Aim.gameObject.SetActive(false);
            y.Knife.gameObject.SetActive(false);
            HouseFinish.KnifeGame(y.Knife,y.Knot,y.Aim);
            Interactable Talk(string name,string seq,string flag,float x,float z,Material coat)
            {
                var p = SteadingBuilder.Person(name,seq=="eydis"||seq=="sigtrygg" ? h:guests,new Vector3(x,0,z),x==0 ? 180:-90*Mathf.Sign(x),1.8f,coat);
                var t = p.AddComponent<Interactable>();
                t.Prompt = name;
                t.PromptAt = F.PromptPoint(p,1.85f);
                t.Reach = 2.65f;
                t.Sequence = "dlg_ch01_hall_"+seq;
                t.HideIfFlag = "ch1_"+flag;
                return t;
            }
            var e = Talk("Eydis","eydis","talked_eydis",-3,10,F.Leofrun);
            var j = Talk("Sigtrygg","sigtrygg","talked_sigtrygg",0,42,F.Watch);
            y.Eydis=e.transform;
            y.Jarl=j.transform;
            var seat = Box("High seat",h,2,.42f,39,1,.84f,1,F.Wood,true).gameObject.AddComponent<Interactable>();
            seat.Prompt="Join the toast";
            seat.PromptAt=F.PromptPoint(seat.gameObject,1.4f);
            seat.Sequence="dlg_ch01_toast";
            seat.Reach=2.65f;
            HouseFinish.HallSupper(h);
            return new[] { e,j,Talk("Hallbjorn","skald","heard_skald",3.5f,12,F.Scop),
                Talk("Gytha","thrall","met_gytha",-3.55f,24,F.Leofrun),
                Talk("Thorvald","godi","met_godi",3.55f,29,F.Collar),
                Talk("Hrolf","hrolf","greeted_hrolf",-3.5f,35,F.Raider),seat };
        }

        static void Landscape(Yule y,bool spring)
        {
            var land = Group("Sigtrygg's steading");
            var snow = Mat("M_YuleSnow",new Color(.84f,.9f,.98f),.23f);
            var frost = Mat("M_YuleTrack",new Color(.48f,.46f,.45f),.14f);
            if(spring)
            {
                var turf=Mat("M_SpringGrass",new Color(.36f,.46f,.22f),.1f);
                Box("Meadow",land,-27.25f,-.5f,20,155.5f,1,360,turf,true);
                Box("Far bank",land,90.25f,-.5f,20,29.5f,1,360,turf,true);
                Box("River",land,63,-.165f,20,25.1f,.16f,360,F.Watch);
                var bank=Box("Waterline",land,50.46f,1,20,.08f,3,360,F.Wood,true);
                bank.GetComponent<MeshRenderer>().enabled=false;
                for(int sign=-1;sign<=1;sign+=2)
                {
                    Box("Edge",land,-27,1,20+sign*179,156,4,.5f,F.Wood,true).GetComponent<MeshRenderer>().enabled=false;
                }
                Box("Edge",land,-104,1,20,.5f,4,360,F.Wood,true).GetComponent<MeshRenderer>().enabled=false;
            }
            else Box("Snow",land,0,-.5f,20,210,1,360,snow,true);
            Box("Track",land,0,.002f,-69,6,.004f,138,frost);
            Box("Grove path",land,-18,.003f,68,4,.005f,156,frost);
            if(!spring) Box("River",land,63,.005f,0,25,.01f,350,F.Watch);
            var random = new System.Random(882);
            foreach(int s in new[]{-1,1})
            {
                for(int i=0;i<60;i++)
                {
                    float x = s*random.Next(7,38), z = random.Next(-147,-20);
                    if (i>=30) { x-=18; z=random.Next(50,172); }
                    float r = random.Next(3,8);
                    if(x>33 && z>-33 || spring && z>=-53 && z<0) continue;
                    Box("Fir",land,x,r/2,z,.34f,r,.34f,F.Wood,true).GetComponent<MeshRenderer>().enabled=false;
                    FieldArt.Place("Fir"+(char)('a'+i%3),land,new Vector3(x,-.13f,z),i*137,r*.17f,!spring);
                }
                Box("Palisade",land,16*s,1.45f,-14,24,2.9f,.38f,F.Wood,true);
                Box("Gate",land,4*s,2.25f,-14,.6f,4.5f,.6f,F.Wood,true);
                HaldwickBuilder.Fire("Gate fire",land,new Vector3(3*s,1,-15),6,9);
            }
            Box("Awning",land,-21,3.8f,6,7,.3f,7,F.Wood);
            Box("Forge",land,-21,.55f,8,2,1.1f,2,F.Steel,true);
            HaldwickBuilder.Fire("Forge fire",land,new Vector3(-21,1.3f,8),7,10);
            for(int z=14;z<151;z+=12)
            {
                HouseFinish.Torch(land,z);
                HaldwickBuilder.Fire("Torchlight",land,new Vector3(-20,1.7f,z),4,10);
            }
            y.Staves = new Transform[3];
            for(int i=0;i<3;i++)
            {
                var t=y.Staves[i]=Group(new[]{"Thorn","Road","Home"}[i],land);
                t.position=new Vector3(new[]{-13,-23,-18}[i],0,i==2 ? 157:152);
                Box("Stave",t,0,1.3f,0,.85f,2.6f,.55f,F.Wood,true);
                HaldwickBuilder.Fire("Offering",t,new Vector3(.82f,.2f,-.7f),3,6);
            }
            HouseFinish.Grove(y.Staves);
        }

        static BjarkiDuel Duel(Yule y)
        {
            var d = y.gameObject.AddComponent<BjarkiDuel>();
            d.Mission = y.Mission;
            var fight = d.Fight = y.gameObject.AddComponent<CombatDirector>();
            fight.Player = y.Input.GetComponent<Combatant>();
            fight.Player.Armour = ArmourKind.Mail;
            var prefab = FarmBuilder.Defender("Bjarki",PropModels.Blood);
            var bjarki = SandboxBuilder.Archetype("arch_bjarki",a=>{
                a.Id="bjarki";
                a.Weapon=WeaponKind.BeardedAxe;
                a.HasShield=a.Leader=true;
                a.Armour=ArmourKind.Mail;
                a.Prefab=prefab;
            });
            var def = SandboxBuilder.LoadOrCreate<EncounterDef>("Assets/_Wolf/Content/Encounters/enc_ch01_holmgang.asset");
            def.Id="enc_ch01_holmgang";
            def.Kind=EncounterKind.Holmgang;
            def.Morale=false;
            def.Waves=new[]{new EncounterWave{Enemies=new[]{bjarki},SpawnPoints=new[]{"BjarkiSpawn"}}};
            EditorUtility.SetDirty(def);
            fight.Encounter=def;
            Group("BjarkiSpawn").position=new Vector3(40,.07f,-24.45f);
            d.AxeHead=Group("Axe head",y.Input.transform.Find("WeaponPivot"));
            Axe(d.AxeHead);
            d.AxeHead.gameObject.SetActive(false);
            var c=d.Cloak=Group("Holmgang");
            c.position=new Vector3(40,.03f,-25);
            Box("Cloak",c,0,0,0,3,.045f,3,PropModels.Blood);
            var crowd=Group("Seconds",c);
            y.DuelCrowd=crowd.gameObject;
            d.Shields=new GameObject[4];
            for(int i=0;i<4;i++)
            {
                var edge=Group("Boundary",c);
                edge.localRotation=Quaternion.Euler(0,i*90,0);
                Box("Fringe",edge,0,.027f,1.43f,3,.01f,.14f,F.Gold);
                Box("Hazel",edge,4.5f,.5f,4.5f,.1f,1,.1f,F.Wood);
                Box("Cord",edge,0,.69f,4.5f,9,.025f,.025f,F.Wood);
                int side=i<2 ? -1:1;
                d.Shields[i]=PropModels.Shield("Spare",crowd,new Vector3(side*3,.42f,i%2*1.1f),Quaternion.Euler(0,-side*38,0),side<0 ? F.Watch:PropModels.Blood,PropModels.Bone);
                for(int j=0;j<3;j++) SteadingBuilder.Person("Witness",crowd,new Vector3(side*5,0,i%2*4+j-3),-side*90,1.78f,j==0 ? F.Scop:F.Watch);
            }
            crowd.gameObject.SetActive(false);
            return d;
        }
        internal static void Axe(Transform parent)
        {
            var axe=new Carving();
            axe.Tube(PropModels.Iron,Vector3.down*.054f,Vector3.up*.094f,.043f,.036f,12,1.6f);
            for(int i=0;i<12;i++)
            {
                Vector3 Edge(int step,float t)
                {
                    float u=step/12f;
                    return new Vector3(0,-.028f-t*(.226f+.021f*Mathf.Sin(u*Mathf.PI)),
                        Mathf.Lerp((u-.5f)*.104f,u*.29f-.186f,t*t));
                }
                foreach(int side in new[]{1,-1})
                {
                    int a=side>0?i:i+1,b=side>0?i+1:i;
                    Vector3 Wall(int k,float t)=>Edge(k,t)+Vector3.right*(side*.03f*(1-t*.84f));
                    axe.Patch(PropModels.Iron,Wall(a,0),Wall(b,0),Wall(b,.87f),Wall(a,.87f));
                    axe.Patch(F.Steel,Wall(a,.87f),Wall(b,.87f),Edge(b,1),Edge(a,1));
                    if(i==0 || i==11)
                    {
                        int k=i==0?0:12;
                        Vector3 Rim(float t)=>Wall(k,t);
                        Vector3 Mid(float t)=>Edge(k,t);
                        if((k==0)==(side>0))
                        {
                            axe.Patch(PropModels.Iron,Mid(0),Rim(0),Rim(.87f),Mid(.87f));
                            axe.Patch(F.Steel,Mid(.87f),Rim(.87f),Mid(1));
                        }
                        else
                        {
                            axe.Patch(PropModels.Iron,Rim(0),Mid(0),Mid(.87f),Rim(.87f));
                            axe.Patch(F.Steel,Rim(.87f),Mid(.87f),Mid(1));
                        }
                    }
                }
            }
            axe.Save("BeardedAxe",parent);
        }
    }
}
