using UnityEngine;
using UnityEngine.InputSystem;
using Wolf.Core;
using Wolf.Combat;
using Wolf.Player;
using V=UnityEngine.Vector3;

namespace Wolf.World
{
    public sealed partial class Cyneburh
    {
        public Transform Household,Osric,Leofrun,Prince,Steward,Bassa,Waldric,Hound,Ships,Guide,Cup,Jug,Signet;
        BeatObjective welcomeGoal;
        bool FightingKnives=>m.Current && m.Current.BeatId=="enc_ch07_tannery";
        float elapsed,risk,turn;
        int leg;
        string action, crouch;
        string Evidence()
        {
            var clues=new System.Collections.Generic.List<string>();
            if(Has("a2_wife"))clues.Add("high jug");
            if(Has("a2_sleeve"))clues.Add("sleeve");
            if(Has("a2_maid"))clues.Add("grey coat");
            if(Has("a2_guard"))clues.Add("early exit");
            if(Has("a2_groom"))clues.Add("separate cup");
            if(Has("a2_monk"))clues.Add("chapel");
            if(Has("a2_jug"))clues.Add("clean rim");
            if(Has("a2_cloth"))clues.Add("woad");
            if(Has("a2_lock"))clues.Add("wax");
            return clues.Count==0?"Tablet • Fresh wolfsbane, Bassa’s pour":"Tablet • "+string.Join(" / ",clues);
        }
        string Links()
        {
            var proof=new System.Collections.Generic.List<string>();
            if(Has("a2_keys_link"))proof.Add("keys");
            if(Has("a2_bassa_alive"))proof.Add("confession");
            if(Has("a2_tette_found"))proof.Add("seller");
            return proof.Count==0?"0/2 links • No testimony yet":$"{proof.Count} links (need 2) • "+string.Join(" / ",proof);
        }
        static readonly V[] Lane={new(-21,0,-69),new(-21,0,-81),new(-26,0,-88),new(-26,0,-101),new(-21,0,-109),new(-21,0,-119)};
        static readonly string[] Feast={"prince","captain","gate_keys"};
        static readonly string[] Witness={"wife","boy","maid","guard","groom","monk"};
        static readonly string[] Search={"jug","cloth","lock"};
        static readonly string[] Findings={"High jug","Blue cloth","Cellar lock"};
        static readonly V[] Clues={new(-9,.95f,-25),new(-14,.25f,-26),new(-17.95f,1,-26.77f)};
        Transform[] guests,witnesses;
        string[] marks;
        void StageWelcome()
        {
            bool active=scene.StartsWith("dlg_ch07_");
            Household.gameObject.SetActive(active);
            if(!active)
            {
                if(scene=="dlg_ch06_roam" && Has("ch7_complete"))Cast[10].position=new V(2,0,-151);
                return;
            }
            foreach(var goal in m.Objectives)
                if(goal.BeatId is "ch07_hunig" or "ch07_breguswith" or "ch07_tette" or "ch07_steward")goal.Hint=Links();
            Osric.GetComponentInChildren<UlfrPose>().LockArms(V.zero,V.zero);
            Signet.gameObject.SetActive(false);
            Hound.gameObject.SetActive(false);
            Cup.gameObject.SetActive(false);
            Jug.gameObject.SetActive(false);
            if(guests==null)
            {
                guests=new[]{Prince,Captain,Monk};
                witnesses=new[]{Household.Find("Saethryth"),Household.Find("Ecgi"),Household.Find("Alfdis"),Has("ch5_spared_scout")?Cast[4]:Cast[3],Prince,Household.Find("Oswig")};
            }
            void Place(Transform actor,float x,float z,float yaw) => actor.SetPositionAndRotation(new V(x,.03f,z),Quaternion.Euler(0,yaw,0));
            void At(float x,float z,float yaw=0)
            {
                m.Warp(new V(x,.06f,z),Quaternion.Euler(0,yaw,0));
                m.CameraTarget.GetComponentInParent<PlayerCamera>().SnapBehind();
            }
            bool tail=scene=="dlg_ch07_tail",fight=scene=="dlg_ch07_tannery",night=tail||fight;
            bool arrival=scene is "dlg_ch07_start" or "dlg_ch07_leofrun";
            bool feast=scene=="dlg_ch07_feast",cup=scene=="dlg_ch07_cup",bed=scene=="dlg_ch07_infirmary";
            bool late=scene is "dlg_ch07_market" or "dlg_ch07_cynewald" or "dlg_ch07_roam";
            King.position=new V(0,.03f,25);
            Bishop.position=new V(25,0,10);
            Place(Cast[9],-18,-24,0);
            Place(Cast[10],3.6f,16,-104);
            Place(Cast[3],-2,14,150);
            Place(Cast[4],2,14,-150);
            Place(Osric,0,21,180);
            Place(Leofrun,1.65f,21,210);
            Place(Steward,2.9f,15,-60);
            Place(Captain,-2.6f,17,70);
            Place(Monk,2.8f,19,-100);
            Place(Bassa,2.4f,22.6f,220);
            Bassa.gameObject.SetActive(!late);
            Ships.position=V.zero;
            if(night||feast||cup)
            {
                Sun.transform.rotation=Quaternion.Euler(23,-58,0);
                Sun.color=night?new Color(.32f,.46f,.79f):new Color(1,.59f,.29f);
                RenderSettings.fogColor=night?new Color(.045f,.075f,.14f):new Color(.53f,.31f,.21f);
            }
            if(arrival)
            {
                At(0,20.18f);
                if(scene=="dlg_ch07_leofrun" && Has("a2_pushed_osric"))Place(Osric,-1.2f,22,162);
            }
            if(feast)
            {
                Place(Osric,-2.4f,26,158);
                Place(Leofrun,2.5f,25,205);
                if(first||(!Has("a2_prince")&&!Has("a2_captain")&&!Has("a2_gate_keys")))At(0,19);
            }
            if(cup)
            {
                At(0,23,180);
                Place(Bassa,-.85f,22.61f,64);
                Place(Osric,0,17,0);
                Place(Captain,1.3f,22,-44);
            }
            if(bed||scene is "dlg_ch07_search" or "dlg_ch07_witnesses" or "dlg_ch07_link")
            {
                Place(Captain,-16,-22,240);
                Place(Monk,-19.45f,-23,93);
                if(bed||first)At(-18,-22,180);
            }
            if(night)
            {
                travel.SetCrouch(false);
                At(-21,tail?-60:-117,180);
                Place(Bassa,-21,tail?-69:-123,180);
                Place(Monk,-18,-61,224);
            }
            if(late)
            {
                if(first||scene=="dlg_ch07_market")At(-21,-69,180);
                Place(Osric,-24,-72,43);
                Place(Steward,-21,-72,0);
                Place(Monk,-18,-8,155);
                Place(Captain,-11,6,144);
                Place(Leofrun,-23,-22,141);
                Place(Cast[3],-14,-63,235);
            }
        }

        void BeginWelcome(BeatObjective goal)
        {
            welcomeGoal=goal;
            action=travel.Input.Actions.FindAction("Gameplay/Interact").GetBindingDisplayString();
            crouch=travel.Input.Actions.FindAction("Gameplay/Crouch").GetBindingDisplayString();
            elapsed=risk=turn=0;
            marks=null;
            switch(goal.BeatId)
            {
                case "enc_ch07_feast":marks=Feast;break;
                case "enc_ch07_witness":marks=Witness;break;
                case "enc_ch07_search":marks=Search;break;
                case "ch07_stagger":
                    Cup.gameObject.SetActive(false);
                    Jug.gameObject.SetActive(false);
                    travel.WalkOnly=true;
                    travel.SpeedScale=Has("a2_osric_warned")?.34f:.52f;
                    PlaceExit();
                    break;
                case "tail_ch07_bassa":leg=1;goal.Marker=Bassa;break;
                case "ch07_roam":goal.Objective=(Has("ch9_complete")?"Chapter 9 complete":Has("ch8_complete")?"Chapter 8 complete":"Chapter 7 complete")+"  •  "+action+"   Wax tablet";goal.Hint=Has("ch9_complete")?"Chapter 10 and Leofrun’s note":Has("ch8_complete")?"Chapter 9 and autumn errands":"Chapter 8, companions and side quests";break;
            }
            if(marks==Witness||marks==Search)goal.Hint=Evidence();
            if(goal.BeatId=="ch07_stagger")
            {
                goal.Hint="Poisoned • Follow the light through the doorway";
                Services.Events.Raise(new ScreenFade(.47f,15));
            }
            if(marks==Feast) goal.Hint=Has("a2_osric_warned")?"Osric is watching • Time for one conversation":"Speak to Wilfrith, Beornoth and Wynstan in any order";
            void PlaceExit()
            {
                Osric.position=new V(1.8f,0,17);
                Guide.position=new V(0,1,14);
                goal.Marker=Guide;
            }
        }

        void EndWelcome()
        {
            if(!welcomeGoal)return;
            if(welcomeGoal.BeatId=="ch07_stagger")
            {
                Services.Events.Raise(new ScreenFade(0,.35f));
                travel.WalkOnly=false;
                travel.SpeedScale=1;
            }
            welcomeGoal.Hint=null;
            welcomeGoal.Progress=0;
            welcomeGoal.Marker=null;
            welcomeGoal=null;
        }

        void TickWelcome()
        {
            elapsed+=Time.deltaTime;
            if(marks!=null){Investigate();return;}
            if(welcomeGoal.BeatId=="tail_ch07_bassa"){Follow();return;}
            if(welcomeGoal.BeatId=="ch07_stagger")
            {
                welcomeGoal.Progress=Mathf.Clamp01(elapsed/15);
                if(elapsed>=15||m.Player.position.z<15)m.FinishObjective(this);
                return;
            }
            if(travel.Input.InteractPressed)m.FinishObjective(this);
        }

        void Investigate()
        {
            int found=0,nearest=-1;
            float range=float.MaxValue;
            for(int j=0;j<marks.Length;j++)
            {
                if(Has("a2_"+marks[j])){found++;continue;}
                var pos=marks==Search?Clues[j]:(marks==Feast?guests:witnesses)[j].position+V.up;
                float d=V.Distance(m.Player.position+V.up,pos);
                if(d>=range)continue;
                range=d;
                nearest=j;
                Guide.position=pos;
            }
            if(nearest<0)return;
            welcomeGoal.Marker=Guide;
            string label=marks==Search?Findings[nearest]:(marks==Feast?guests:witnesses)[nearest].name;
            int need=marks==Witness?4:marks.Length;
            string title=marks==Search?"Buttery":marks==Witness?"Witnesses":"Feast";
            welcomeGoal.Progress=Mathf.Clamp01((float)found/need);
            bool close=range<2.35f;
            if(close && marks==Search && Physics.Linecast(m.Player.position+V.up*1.5f,Guide.position,out var obstacle,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
                close=V.Distance(obstacle.point,Guide.position)<.33f || obstacle.transform.IsChildOf(m.Player);
            welcomeGoal.Objective=$"{title}  {found}/{(found>=need?marks.Length:need)}   •   {(close?action+"  ":"")}{label}";
            if(close && travel.Input.InteractPressed)
                m.FinishObjective(this,marks[nearest]=="gate_keys"?"keys":marks[nearest]);
        }

        void Follow()
        {
            float d=V.Distance(m.Player.position,Bassa.position);
            float dt=Time.deltaTime;
            bool looking=turn>0;
            V delta=m.Player.position-Bassa.position;
            bool visible=!Physics.Linecast(Bassa.position+V.up*1.65f+delta.normalized*.45f,m.Player.position+V.up*(travel.Crouched?.84f:1.63f),out var hit,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)||hit.transform.IsChildOf(m.Player);
            bool heard=travel.Speed>3.3f && d<(Has("ch4_wore_mail")?10:8);
            bool ahead=V.Dot(Bassa.forward,delta.normalized)>.55f;
            bool danger=d<3 || heard || (ahead&&visible&&d<(travel.Crouched?6:13));
            bool losing=d>19;
            float alarm=lesson.Ulfr.Difficulty switch {Difficulty.Skald=>.34f,Difficulty.Valhalla=>.72f,_=>.55f};
            risk=Mathf.Clamp01(risk+dt*(danger?alarm:losing?.25f:-.38f));
            welcomeGoal.Progress=risk;
            welcomeGoal.Objective=losing?"Losing Bassa • Close the gap":danger?heard?"Loud footsteps • Slow down":"Exposed • Drop back or hide":looking?"He’s looking back • Stay low":"Unseen • Follow Bassa at a distance";
            welcomeGoal.Hint=losing?"Move closer before the bar fills":heard?"Mail and running carry further in the lane":
                !visible?"In cover • The crates block his view":travel.Crouched?"Crouched • Stay six paces back":
                looking||danger?crouch+"   Crouch or take cover":leg<Lane.Length && V.Distance(Bassa.position,Lane[leg])<3 && leg<Lane.Length-1?
                    "He’s slowing down • Find cover":crouch+"   Crouch when he glances back";
            if(risk>=1)
            {
                int from=Mathf.Max(0,leg-1);
                var p=Lane[from];
                Bassa.position=p;
                m.Warp(p+V.forward*7,Quaternion.Euler(0,180,0));
                turn=risk=0;
                Services.Events.Raise(new ObjectiveNote(losing?"Trail lost • Back to the last corner":"Spotted • Try this corner again"));
                return;
            }
            if(looking)
            {
                turn-=dt;
                Bassa.rotation=Quaternion.RotateTowards(Bassa.rotation,Quaternion.identity,dt*220);
                return;
            }
            if(leg==Lane.Length)
            {
                if(d<10)m.FinishObjective(this);
                else welcomeGoal.Objective="Bassa has stopped • Approach the tannery";
                return;
            }
            V to=Lane[leg]-Bassa.position;
            if(to.sqrMagnitude<.01f){leg++;if(leg<Lane.Length)turn=3;return;}
            Bassa.rotation=Quaternion.RotateTowards(Bassa.rotation,Quaternion.LookRotation(to),dt*280);
            Bassa.position=V.MoveTowards(Bassa.position,Lane[leg],1.52f*dt);
        }

        void WelcomeShot(string id,int i,float t)
        {
            if(id=="cs_ch07_arrival")
            {
                if(i<2)
                {
                    Ships.position=V.right*(2-i-t)*2;
                    Frame(i==0?new V(37+t*2,5.3f,-34):new V(37,2.3f,-39-t),new V(i==0?50:44,2.1f,-46));
                }
                else if(i==2)Portrait(Waldric,2);
                else if(i==3)Portrait(Cast[3]);
                else if(i==4)Frame(new V(-3,2.1f,19+t*.55f),new V(.86f,1.36f,21));
                else if(i==5)Portrait(King,2.5f);
                else if(i==9)Frame(new V(2.45f-t*.4f,1.68f,20.55f),new V(0,1.46f,20.6f));

                else Frame(new V(i==11?-.77f:.73f,1.69f,19.85f+(i==6?.44f*t:0)),new V(0,1.61f,21));
                if(i>=9)
                {
                    Signet.gameObject.SetActive(true);
                    var hand=Osric.GetComponentInChildren<Animator>().GetBoneTransform(HumanBodyBones.LeftMiddleProximal);
                    if(!hand)hand=Osric.GetComponentInChildren<Animator>().GetBoneTransform(HumanBodyBones.LeftHand);
                    Signet.SetPositionAndRotation(hand.position,hand.rotation);
                    if(i==10)Frame(hand.position+new V(.73f,.18f,-.16f),hand.position);
                    Osric.GetComponentInChildren<UlfrPose>().LockArms(new V(.28f,1.36f,20.32f),new V(-.28f,1.35f,20.32f));
                }
                return;
            }
            if(id=="cs_ch07_lookback")
            {
                Hound.gameObject.SetActive(i==2);
                if(i==0)
                {
                    Osric.rotation=Quaternion.Euler(0,180,0);
                    Leofrun.SetPositionAndRotation(new V(1.65f,0,21-3*t),Quaternion.Euler(0,180,0));
                    Osric.position=new V(.72f,0,20-3*t);
                    Frame(new V(3.65f,1.89f,16),Leofrun.position+V.up*1.37f);
                }
                else if(i==1)
                {
                    Leofrun.position=new V(1.65f,0,18);
                    Leofrun.rotation=Quaternion.Euler(0,Mathf.Lerp(180,326,t),0);
                    Frame(new V(1.25f,1.63f,19.36f),Leofrun.position+V.up*1.46f);
                }
                else if(i==2)Frame(new V(-2,.51f,20.8f),new V(-1,.36f,22));
                else if(i==3)Portrait(Prince);
                else Portrait(m.Player);
                return;
            }
            if(id=="cs_ch07_cup")
            {
                Cup.gameObject.SetActive(true);
                Jug.gameObject.SetActive(i<2);
                float lift=i==2?t:i==3?1:0;
                body.Wield(Cup,new V(.26f-lift*.2f,1.13f+.36f*lift,.4f-.16f*lift),Quaternion.Euler(0,0,-32*lift));
                if(i<2)Bassa.GetComponentInChildren<UlfrPose>().Wield(Jug,new V(.23f,1.43f,.48f),Quaternion.Euler(0,0,42*t));
                if(i==0)Portrait(Bassa);
                else if(i==1)Frame(new V(-.7f,1.7f,21.53f),Cup.position+V.up*.115f);
                else if(i==2)Portrait(m.Player);
                else if(i==3)Portrait(Captain);
                else Portrait(Osric,2.2f-.85f*t);
                return;
            }
            if(i==0)
            {
                Cup.gameObject.SetActive(false);
                Jug.gameObject.SetActive(false);
                m.Motor.Teleport(new V(0,.04f,14.7f),Quaternion.Euler(0,180,0));
                body.FallForward(Mathf.SmoothStep(0,1,t),0);
                Frame(new V(1.4f,1.44f-t*.89f,13.65f),new V(0,.86f,14.7f));
            }
            else Portrait(Cast[9],1.17f+t*.44f);
        }
    }
}
