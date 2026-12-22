using UnityEngine;
using Unity.Cinemachine;
using Wolf.Core;
using Wolf.Combat;
using Wolf.Player;
using V=UnityEngine.Vector3;

namespace Wolf.World
{
    [DefaultExecutionOrder(500)]
    public sealed partial class Cyneburh : MonoBehaviour,IObjectivePlay
    {
        public Transform[] Cast,Spots,Gates;
        public Transform Horse,Cart,Cross,Draught,Chains,Horn,PracticeBlade;
        public Transform[] Legs,Wheels;
        public GameObject Memory;
        public Transform[] Choir;
        public MeshRenderer River;
        MaterialPropertyBlock ripples;
        Mesh horseSkin;
        bool roaming;
        Transform speaking;
        string last;
        static readonly float[] Angles={.45f,-.45f,.89f,-.89f,0};
        public CinemachineBrain Brain;
        public Light Sun;
        public V Focus {get; private set;}
        MissionDirector m;
        SwordLesson lesson;
        TraversalController travel;
        UlfrPose body;
        System.IDisposable sub;
        BeatObjective market;
        bool first=true;
        string scene;
        readonly System.Collections.Generic.List<Transform> Landing=new();
        Transform King=>Cast[0];
        Transform Bishop=>Cast[1];
        Transform Monk=>Cast[2];
        Transform Captain=>lesson.Sigtrygg.transform;
        static readonly string[] Places={"cross","well","smith","pilgrim","gate"};
        static readonly string[] Labels={"wool merchants","well","smithy","minster gate","gatehouse"};
        bool Has(string id)=>Services.Get<StoryService>().State.Flag(id).Truthy;

        Pose hornRest;
        void Awake()
        {
            hornRest=new Pose(Horn.position,Horn.rotation);
            ripples=new MaterialPropertyBlock();
            m=GetComponent<MissionDirector>();
            lesson=GetComponent<SwordLesson>();
            travel=m.Player.GetComponent<TraversalController>();
            body=m.Player.GetComponentInChildren<UlfrPose>();
            horseSkin=Yule.BindHorse(Draught,Legs,Horse.GetComponent<MeshFilter>().sharedMesh,Horse.GetComponent<MeshRenderer>().sharedMaterials);
            foreach(var pose in Object.FindObjectsByType<UlfrPose>(FindObjectsInactive.Include))
            {
                var man=pose.transform.parent;
                if(man && man.name=="Fyrdman" && man.position.x is >21 and <27 && man.position.z is >-42 and <-36)Landing.Add(man);
            }
            sub=Services.Events.Subscribe<SequenceStarted>(Stage);
        }

        void OnDestroy(){sub?.Dispose();if(horseSkin)Destroy(horseSkin);if(ridingSkin)Destroy(ridingSkin);if(escortSkin)Destroy(escortSkin);}

        void Stage(in SequenceStarted e)
        {
            scene=e.Id;
            last=null;
            speaking=null;
            Memory.SetActive(false);
            bool road=scene is "dlg_ch06_walk" or "dlg_ch06_start";
            bool hall=scene=="dlg_ch06_king";
            travel.WalkOnly=road;
            body.OnRoad=true;
            Cart.gameObject.SetActive(scene=="dlg_ch06_start");
            Cross.gameObject.SetActive(scene=="dlg_ch06_procession");
            Cast[4].gameObject.SetActive(Has("ch5_spared_scout"));
            Cast[6].gameObject.SetActive(Has("ch4_cenwulf_tells_wessex"));
            bool boys=!road || !Cast[6].gameObject.activeSelf;
            Cast[7].gameObject.SetActive(boys);
            Cast[8].gameObject.SetActive(boys);
            Horse.name=Has("horse_sacrificed")?"Saxon grey":"Kolfaxi";
            Sun.transform.rotation=Quaternion.Euler(road?16:39,-37,0);
            Sun.color=road?new Color(1,.64f,.39f):new Color(1,.92f,.82f);
            RenderSettings.fogColor=road?new Color(.63f,.46f,.38f):new Color(.6f,.7f,.78f);
            void At(float x,float z,float turn=0)=>m.Warp(new V(x,.035f,z),Quaternion.Euler(0,turn,0));
            Chains.gameObject.SetActive(road || hall);
            PracticeBlade.gameObject.SetActive(road);
            if(!road) body.LockArms(V.zero,V.zero);
            if(road)
            {
                At(0,-144);
                Cast[10].position=new V(2,0,-151);
            }
            if(scene!="dlg_ch06_start")foreach(var gate in Gates)gate.localRotation=Quaternion.identity;
            if(scene=="dlg_ch06_walk") Cast[10].position=new V(2,0,-146);
            if(hall)
            {
                At(0,19);
                King.SetPositionAndRotation(new V(0,0,25),Quaternion.Euler(0,180,0));
                Bishop.SetPositionAndRotation(new V(2.6f,0,24),Quaternion.Euler(0,211,0));
                Monk.SetPositionAndRotation(new V(-2.9f,0,22),Quaternion.Euler(0,117,0));
                Captain.SetPositionAndRotation(new V(-1.8f,0,19),Quaternion.identity);
                Cast[3].position=new V(1.5f,0,18);
            }
            if(scene=="dlg_ch06_yard")
            {
                At(0,10,180);
                Captain.SetPositionAndRotation(new V(0,0,1),Quaternion.Euler(0,180,0));
                Cast[3].position=new V(9,0,2);
            }
            if(scene=="dlg_ch06_procession")
            {
                At(1,6,90);
                Captain.position=new V(-8,0,7);
                Bishop.position=new V(23,0,1);
                Monk.position=new V(21,0,2);
            }
            if(scene=="dlg_ch06_baptism")
            {
                At(23,-43,180);
                Bishop.SetPositionAndRotation(new V(23,0,-45),Quaternion.identity);
                King.SetPositionAndRotation(new V(26,0,-40),Quaternion.Euler(0,225,0));
                Monk.SetPositionAndRotation(new V(20,0,-40),Quaternion.Euler(0,135,0));
                Cast[7].position=new V(19,0,-39);
                Cast[8].position=new V(18,0,-39);
            }
            if(scene=="dlg_ch06_wynstan") At(23,-36,-60);
            if(scene is "dlg_ch06_wynstan" or "dlg_ch06_hereswith")
            {
                Monk.SetPositionAndRotation(new V(-18,0,scene=="dlg_ch06_wynstan"?-8:-20),Quaternion.Euler(0,155,0));
                if(scene=="dlg_ch06_hereswith") At(-18,-22,180);
            }
            if(scene=="dlg_ch06_roam" || (first && scene is "dlg_ch06_visits" or "dlg_ch06_relic" or "dlg_ch06_hostages" or "dlg_ch06_memories" or "dlg_ch06_rest"))
            {
                King.SetPositionAndRotation(new V(0,0,25),Quaternion.Euler(0,180,0));
                Monk.SetPositionAndRotation(new V(-18,0,-8),Quaternion.Euler(0,155,0));
                Bishop.position=new V(25,0,10);
                Cast[7].position=new V(14,0,-62);
                Cast[8].position=new V(16,0,-62);
                Cast[9].position=new V(-24,0,-22);
                Cast[3].position=new V(-2,0,-139);
                Cast[4].position=new V(1,0,-139);
                Captain.position=new V(-11,0,6);
                if(Has("sq_relic_returned")) GameObject.Find("Ketil")?.SetActive(false);
            }
            if(first && scene is "dlg_ch06_rumours" or "dlg_ch06_listen" or "dlg_ch06_tablet" or "dlg_ch06_roam" or "dlg_ch06_visits" or "dlg_ch06_relic" or "dlg_ch06_hostages" or "dlg_ch06_memories" or "dlg_ch06_rest")
                At(-10,-26,160);
            // Eight of the fyrd wait at the landing: on the bank, not in the river, and not on Leofrun's birthday.
            foreach(var man in Landing)
            {
                if(man.position.z<-39)man.position+=V.forward*5;
                man.gameObject.SetActive(scene!="dlg_sq_birthday");
            }
            StageWelcome();
            SetWest();
            SetProof();
            SetTwelfth();
            SetFen();
            SetSwanholm();
            first=false;
        }

        public void Begin(BeatObjective objective)
        {
            if(objective.BeatId is "ch10_bank" or "ch11_roam" or "ch12_roam"){roaming=true;return;}
            if(objective.BeatId.StartsWith("ch12_")){BeginSwan(objective);return;}
            if(objective.BeatId.StartsWith("ch11_")){BeginFen(objective);return;}
            if(objective.BeatId.StartsWith("ch10_")){BeginRescue(objective);return;}
            if(objective.BeatId.StartsWith("ch09_")||objective.BeatId.StartsWith("sq_")||objective.BeatId.StartsWith("ch08_")){StartErrand(objective);return;}
            if(objective.BeatId.Contains("ch07")){BeginWelcome(objective);return;}
            roaming=objective.BeatId=="ch06_roam";
            if(roaming)
            {
                const string key="{Interact}";
                objective.Objective=(Has("ch7_complete")?"Cyneburh  •  ":"Chapter 6 complete  •  ")+key+"   Wax tablet";
                objective.Hint=Has("ch7_complete")?"Companions, side quests and rest":"Chapter 7, side quests and rest";
                return;
            }
            if(objective.BeatId!="enc_ch06_listen") return;
            market=objective;
            int found=0;
            for(int i=0;i<5;i++) if(Heard(i)) found++;
            for(int i=0;i<5;i++)
            {
                if(Heard(i))continue;
                if(!market.Marker)
                {
                    market.Marker=Spots[i];
                    market.Objective=$"Listen at the {Labels[i]}  •  {found}/5 tales, link two after three";
                }
            }
            if(!market.Marker) m.FinishObjective(this,"cross");
        }

        bool Heard(int i)=>Has(i==4?"a2_heard_gate_boots":"a2_"+Places[i]);
        public void End()
        {
            if(fenGoal)EndFen();
            if(rescue){rescue.Marker=null;rescue=null;}
            StopErrand();
            EndWelcome();
            roaming=false;
            if(market) market.Marker=null;
            market=null;
        }

        void Update()
        {
            if(Time.deltaTime<=0) return;
            if(fenGoal)FenTick();
            if(rescue)RescueTick();
            if(errand)ErrandTick();
            if(welcomeGoal) TickWelcome();
            if(roaming && travel.Input.InteractPressed) {m.FinishObjective(this);return;}
            if(scene=="dlg_ch06_walk" && travel.WalkOnly && m.Current && m.Current.Zone)
            {
                var p=m.Player.position;
                if(Mathf.Abs(p.x)>3 || p.z>m.Current.transform.position.z+2 || p.z< -145)
                {
                    m.Warp(new V(0,.04f,Mathf.Clamp(p.z,-144,m.Current.transform.position.z-2)),Quaternion.identity);
                    Services.Events.Raise(new ObjectiveNote("Beornoth pulls the chain. Stay on the road."));
                }
            }
            if(!market) return;
            for(int i=0;i<5;i++)
                if(!Heard(i) && (m.Player.position+V.up-Spots[i].position).sqrMagnitude<4)
                {
                    m.FinishObjective(this,Places[i]);
                    return;
                }
        }

        void LateUpdate()
        {
            var modes=Services.Get<GameModeService>();
            if(modes.Has(GameMode.Menu)) return;
            Horn.SetPositionAndRotation(hornRest.position,hornRest.rotation);   // whoever holds it this frame takes it up again
            var film=m.Runner.Timeline;
            bool drill=modes.Current==GameMode.ShieldWall;
            bool dialogue=modes.Current==GameMode.Dialogue;
            bool direct=film.Playing || dialogue || drill;
            if(Brain.enabled==direct) Brain.enabled=!direct;
            body.OnRoad=!lesson.Fighting && !FightingKnives && !InBattle;
            travel.Locked=FenLocked || drill || dialogue || film.Playing || riding || board!=null || errand && errand.BeatId is "sq_horn" or "sq_wrestle";
            if(Punt.gameObject.activeInHierarchy)PolePose();
            else if(skating)body.Skate(stroke,glide*.1f);
            if(Swan.gameObject.activeSelf)SwanPose(film.Playing,film.Playing?film.CutsceneId:null);
            if(riding)MountedPose();
            else if(errand && errand.BeatId=="sq_horn")
            {
                Cup.gameObject.SetActive(true);
                float lift=Mathf.SmoothStep(0,1,(clock-threshold+.55f)/.55f);
                body.Wield(Cup,new V(.26f-lift*.2f,1.13f+.36f*lift,.4f-.16f*lift),Quaternion.Euler(0,0,-32*lift));
            }
            else if(errand && errand.BeatId=="sq_wrestle")
            {
                var grip=(m.Player.position+Captain.position)*.5f+V.up*(1.2f+.09f*Mathf.Sin(clock*6));
                body.LockArms(grip-V.right*.24f,grip+V.right*.24f);
                Captain.GetComponentInChildren<UlfrPose>().LockArms(grip+V.right*.24f,grip-V.right*.24f);
            }
            if(scene=="dlg_ch09_door" && escortWitness && m.Current)KeepUp(escortWitness,1.75f,5.4f);
            if(scene=="dlg_sq_escort"&&m.Current)KeepUp(Priest,2,4.9f);
            if(drill) return;
            if(Memory.activeSelf && !film.Playing) Memory.SetActive(false);
            float z=m.Player.position.z;
            var feet=m.Player.position;
            if(feet.x>14 && z< -40.5f && z> -57.5f)
            {
                ripples.SetVector("_Shallows",new Vector4(feet.x,feet.z,0,1));
                River.SetPropertyBlock(ripples);
            }
            else if(River.HasPropertyBlock()) River.SetPropertyBlock(null);
            if(Parrett.gameObject.activeInHierarchy)
            {
                ripples.SetVector("_Shallows",new Vector4(feet.x,feet.z,0,z>1100&&z<1124?1:0));
                Parrett.SetPropertyBlock(ripples);
            }
            if(PracticeBlade.gameObject.activeSelf)
                Cast[5].GetComponentInChildren<UlfrPose>().Wield(PracticeBlade,new V(.31f,1.1f,.33f),Quaternion.Euler(-38,0,0));
            if(Chains.gameObject.activeSelf)
            {
                bool kneeling=scene=="dlg_ch06_start" || scene=="dlg_ch06_king" && (!film.Playing || film.ShotIndex>=2);
                Chains.SetPositionAndRotation(m.Player.TransformPoint(0,kneeling?.83f:1.03f,kneeling?.53f:.4f),m.Player.rotation);
                body.LockArms(Chains.TransformPoint(-.106f,0,0),Chains.TransformPoint(.106f,0,0));
            }
            if(scene=="dlg_ch06_walk")
            {
                Captain.position=new V(-1.2f,0,z+1.8f);
                Captain.rotation=Quaternion.Euler(0,dialogue?150:0,0);
            }
            if(scene=="dlg_ch06_procession")
            {
                float along=Mathf.Clamp(z-3,-39,0);
                Bishop.position=new V(23,0,along);
                Cross.position=Bishop.position+new V(-.34f,0,-.28f);
                Bishop.GetComponentInChildren<UlfrPose>().CatchWrist(Cross.position+V.up*1.21f);
                Monk.position=new V(21,0,along+2.5f);
                Choir[0].position=new V(22,0,along+1.15f);
                Choir[1].position=new V(24,0,along+1.15f);
                Cast[5].position=new V(25,0,-20);
            }
            if(!direct) return;
            if(film.Playing)
            {
                Shot(film.CutsceneId,film.ShotIndex,Mathf.Clamp01(film.ShotElapsed/film.ShotDuration));
                return;
            }
            if(scene=="dlg_ch06_king") body.Kneel(0,-12,true);
            if(Has("a2_played_dead") && m.Runner.LastSpeaker=="child" && z < -110) body.Kneel(0,18);
            string speaker=m.Runner.WaitingChoice?null:m.Runner.LastSpeaker;
            if(last==speaker && speaking) {Portrait(speaking);return;}
            last=speaker;
            Transform actor=speaker switch
            {
                "eadric"=>King,"sigtrygg"=>Jarl,"kolbeinn"=>Rower,"aethelhard"=>Bishop,"wynstan"=>Monk,"beornoth"=>Captain,"saebald"=>Cast[3],
                "child"=>Cast[5],"cuthwine"=>Cast[4],"cenwulf"=>Cast[6],"tosti"=>Cast[7],"bersi"=>Cast[8],
                "hereswith"=>Cast[9],"cenwulf_old"=>Cast[6],"waldric"=>Waldric,"eydis"=>Sister,"ealhstan"=>Priest,_=>m.Player
            };
            if(actor==m.Player && speaker!=null && speaker!="player")
            {
                var face=GameObject.Find(char.ToUpperInvariant(speaker[0])+speaker.Substring(1));
                if(face) actor=face.transform;
            }
            speaking=actor;
            Portrait(actor);
        }

        /// <summary>Follows at the player's own pace, quicker only when left behind.</summary>
        void KeepUp(Transform who,float near,float most)
        {
            var gap=m.Player.position-who.position;gap.y=0;
            float speed=UlfrPose.CatchUp(gap.magnitude-near,most);
            if(speed<=0)return;
            who.rotation=Quaternion.RotateTowards(who.rotation,Quaternion.LookRotation(gap),Time.deltaTime*300);
            who.position+=gap.normalized*Mathf.Min(speed*Time.deltaTime,gap.magnitude-near);
        }

        void Frame(V eye,V target)
        {
            Focus=target;Wolf.Settings.Unity.FocusPuller.Aim(target);
            Brain.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(target-eye));
        }

        void Portrait(Transform actor,float distance=1.48f)
        {
            var pose=actor.GetComponentInChildren<UlfrPose>();
            V face=pose && pose.Head?pose.Head.position:actor.position+V.up*1.58f;
            V focus=face-V.up*.11f;
            foreach(float side in Angles)
            {
                V sight=(actor.forward+actor.right*side).normalized;
                V eye=focus+sight*distance+V.up*.17f;
                if(!Physics.CheckSphere(eye,.12f) && (!Physics.Linecast(eye,focus,out var hit) || hit.transform.IsChildOf(actor)))
                {Frame(eye,focus);return;}
            }
            Frame(focus+actor.forward*.83f+V.up*.22f,focus);
        }

        void Shot(string id,int i,float t)
        {
            if(id.StartsWith("cs_ch12_")){SwanShot(id,i,t);return;}
            if(id.StartsWith("cs_ch11_")){FenShot(id,i,t);return;}
            if(id.StartsWith("cs_ch10_")){TwelfthShot(id,i,t);return;}
            if(id.StartsWith("cs_ch09_")){ProofShot(id,i,t);return;}
            if(id.StartsWith("cs_sq_")||id.StartsWith("cs_ch08_")){ErrandShot(id,i,t);return;}
            if(id.StartsWith("cs_ch07_")){WelcomeShot(id,i,t);return;}
            if(id=="cs_ch06_cart")
            {
                float z=-160+Mathf.Min(i+t,6)*2.66f;
                Cart.position=new V(0,0,z);
                Yule.Stride(Legs,z*4.2f,i==6?0:1,false);
                foreach(var wheel in Wheels)wheel.localRotation=Quaternion.Euler((z+160)*Mathf.Rad2Deg/.52f,0,0);
                Captain.position=new V(-1.62f,0,z+.2f);
                Captain.rotation=Quaternion.identity;
                m.Motor.Teleport(new V(0,.74f,z),Quaternion.Euler(0,90,0));
                body.Kneel(0,-10,true);
                Chains.position=m.Player.TransformPoint(0,.84f,.55f);
                for(int j=0;j<2;j++)
                    Gates[j].localRotation=Quaternion.Euler(0,(j==0?-1:1)*Mathf.SmoothStep(92,0,i==6?t:0),0);
                if(i==0)Frame(new V(5,4.4f-t,-169+t*3),new V(0,2,z+4));
                else if(i==5) Frame(Chains.position+new V(.57f,.41f,-.34f),Chains.position);
                else if(i==1 || i==4) Portrait(Captain);
                else if(i==3)Frame(new V(.73f,1.63f,-152.3f),new V(2,1.48f,-151));
                else if(i==6) Frame(new V(2,1.15f,-140),new V(0,1.9f,-150));
                else Portrait(m.Player,1.75f-.28f*t);
                return;
            }
            if(id=="cs_ch06_hall_entry")
            {
                if(i==0)
                {
                    m.Motor.Teleport(new V(0,.04f,16.3f+2.7f*t),Quaternion.identity);
                    Frame(new V(.8f,2,13.6f+t*2.4f),new V(0,1.7f,22));
                }
                else if(i==1)
                {
                    if(m.Player.position.z<18.98f)m.Warp(new V(0,.04f,19),Quaternion.identity);
                    Frame(new V(-3.6f,2.6f,16),new V(0,1.3f,22));
                }
                else
                {
                    body.Kneel(0,-12,true);
                    if(i==2) Portrait(m.Player,2.2f);
                    else Portrait(i==4?Bishop:i==5?Monk:King,i==3?3-t:1.62f);
                }
                return;
            }
            if(id=="cs_ch06_baptism_refuse")
            {
                if(m.Player.position.z< -39)m.Warp(new V(23,0,-38),Quaternion.Euler(0,180,0));
                for(int j=0;j<2;j++)
                {
                    var boy=Cast[7+j];
                    boy.SetPositionAndRotation(new V(22+j*2,0,-43),Quaternion.Euler(0,180,0));
                    if(i==3+j)boy.GetComponentInChildren<UlfrPose>().Kneel(0,12,true);
                }
                Portrait(i==1?Bishop:i==2 || i==3?Cast[7]:i==4 || i==5?Cast[8]:m.Player,i==6?3:1.6f);
                return;
            }
            bool toast=i==2 && id.EndsWith("pretend");
            Memory.SetActive(toast);
            if(toast)
            {
                var pose=Memory.GetComponentInChildren<UlfrPose>();
                pose.Wield(Horn,new V(.32f,1.29f+.24f*t,.41f),Quaternion.Euler(0,0,0));
                Frame(new V(-13,1.42f,21+t*.24f),new V(-13,1.46f,23));
            }
            else if(i==2)Frame(new V(-20,1.35f,-8.9f),new V(-20,1.24f,-7.6f));
            else if(i==1 || i==3)
            {
                body.Kneel(0,20,true);
                Frame(new V(25.3f,1.28f,-44),new V(23,1,-44));
            }
            else Portrait(i==0 || (i==4 && id.EndsWith("accept"))?Bishop:i==5?King:i==6?Monk:m.Player);
        }
    }
}
