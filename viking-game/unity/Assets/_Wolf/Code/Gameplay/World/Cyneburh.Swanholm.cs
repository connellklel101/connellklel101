using UnityEngine;
using Wolf.Core;
using Wolf.Player;
using V=UnityEngine.Vector3;

namespace Wolf.World
{
    // Chapter 12: the crossing of Wide Mere, the fire on Swanholm and the way home.
    public sealed partial class Cyneburh
    {
        public Transform Swan,Jarl,Rower,Skiff,Toy,Whittle,GreyWolf,Token,Pouch,Lantern,MereIce,MereWater,Tether;
        public Transform[] Ravens;
        public ParticleSystem Splash;
        /// <summary>Cracked ice over the springs: a man floored here goes through.</summary>
        public static readonly V[] ThinIce={new(815,0,391),new(818,0,403),new(810,0,381)};
        public const float ThinRadius=3.1f;
        /// <summary>0 at rest, 1 as Sigtrygg's blow lands (set by the ambush).</summary>
        public float JarlSwing {get;set;}
        bool remembering,jarlReady;
        bool Bound=>Has("a3_sigtrygg_captive")&&!Has("a3_sigtrygg_unbound");
        bool AtHartsey=>scene is "dlg_ch12_arrow" or "dlg_ch12_thaw" or "dlg_ch12_camp"||scene=="dlg_ch12_return"&&(Has("a3_sigtrygg_captive")||Has("a3_sigtrygg_killed"));

        void SetSwanholm()
        {
            bool active=scene.StartsWith("dlg_ch12_");
            Swan.gameObject.SetActive(active&&scene is not ("dlg_ch12_arrow" or "dlg_ch12_camp"));
            MereIce.gameObject.SetActive(scene!="dlg_ch12_thaw");
            MereWater.gameObject.SetActive(scene=="dlg_ch12_thaw");
            if(!active)return;
            void Put(Transform a,float x,float z,float yaw=180)=>a.SetPositionAndRotation(new V(x,.03f,z),Quaternion.Euler(0,yaw,0));
            void Lie(Transform a,float x,float z,float yaw)=>a.SetPositionAndRotation(new V(x,.19f,z),Quaternion.Euler(-90,yaw,0));
            EndMemory();
            Sun.color=scene=="dlg_ch12_ambush"||scene=="dlg_ch12_search"?new Color(.68f,.75f,.88f):new Color(.86f,.89f,.95f);
            if(scene is "dlg_ch12_thaw" or "dlg_ch12_camp")
            {
                Sun.color=new Color(1,.9f,.74f);
                RenderSettings.fogColor=new Color(.62f,.72f,.76f);
            }
            if(AtHartsey)
            {
                Put(Captain,612.4f,316,205);Put(Monk,scene=="dlg_ch12_arrow"?614.8f:614,scene=="dlg_ch12_arrow"?315:293,220);
                if(scene=="dlg_ch12_arrow")
                {
                    Put(Cast[7],615.6f,317,215);Put(SaltEye,615.6f,317,215);
                    string who=Services.Get<StoryService>().State.Flag("a3_truce_messenger").ToString();
                    Cast[7].gameObject.SetActive(who=="tosti");
                    SaltEye.gameObject.SetActive(who is "forager" or "hogni");
                    WarpWest(616,302,-20);
                }
                else if(scene=="dlg_ch12_return")
                {
                    WarpWest(613.4f,312);
                    Put(King,613,316,190);Put(Monk,615,312,350);
                    if(Has("a3_sigtrygg_killed"))Lie(Jarl,611.7f,312.6f,0);
                    else Put(Jarl,611.9f,312.4f,20);
                    Jarl.gameObject.SetActive(true);
                }
                else
                {
                    SaltEye.gameObject.SetActive(true);
                    if(first||scene=="dlg_ch12_thaw"||m.Player.position.x<609)WarpWest(614,300);
                }
                Jarl.gameObject.SetActive(scene=="dlg_ch12_return");
                Rower.gameObject.SetActive(false);Skiff.gameObject.SetActive(false);
                foreach(var t in new[]{Toy,Whittle,GreyWolf,Token,Tether})t.gameObject.SetActive(false);
                return;
            }
            // Everyone the meeting was meant to exclude stays at Hartsey.
            Put(King,619,304,216);Put(Bishop,620,304,215);Put(Captain,615,301,128);
            RenderSettings.fogColor=new Color(.7f,.76f,.82f);
            Sun.transform.rotation=Quaternion.Euler(27,-41,0);
            bool gone=Has("a3_sigtrygg_forgiven")||Has("a3_sigtrygg_rejected"),dead=Has("a3_sigtrygg_killed");
            bool after=scene is "dlg_ch12_ambush" or "dlg_ch12_search" or "dlg_ch12_return";
            bool told=scene=="dlg_ch12_choice"||scene is "dlg_ch12_forgive" or "dlg_ch12_reject" or "dlg_ch12_kill" or "dlg_ch12_bind";
            Put(Jarl,800,402.5f);
            Jarl.gameObject.SetActive(!after||dead||Bound||Has("a3_sigtrygg_forgiven")||Has("a3_sigtrygg_unbound")||scene=="dlg_ch12_search");
            MoveSkiff(0);
            Rower.gameObject.SetActive(!after);Skiff.gameObject.SetActive(!after);
            Put(Monk,786,383,48);
            foreach(var t in Ravens)t.gameObject.SetActive(scene=="dlg_ch12_search");
            Toy.gameObject.SetActive(!after||Has("a3_horse_left"));
            Whittle.gameObject.SetActive(scene is "dlg_ch12_crossing" or "dlg_ch12_truth");
            Token.gameObject.SetActive(told);
            Token.position=new V(800.62f,.53f,402.42f);
            Token.localScale=V.one*.55f;
            Tether.localScale=V.one*1.5f;
            if(jarlReady)Jarl.GetComponentInChildren<UlfrPose>(true).LockArms(V.zero,V.zero);
            jarlReady=true;
            Tether.gameObject.SetActive(after&&Bound);
            GreyWolf.gameObject.SetActive(!Has("a3_grey_wolf_taken"));
            RestAxe();
            switch(scene)
            {
                case "dlg_ch12_crossing":WarpWest(800,20);Put(Monk,801.4f,21,0);break;
                case "dlg_ch12_ambush":
                case "dlg_ch12_search":
                    WarpWest(797.3f,399);
                    Put(Monk,794.6f,407,125);
                    if(dead)Lie(Jarl,800.2f,401.4f,96);
                    else if(Bound)Put(Jarl,793.4f,408,140);
                    else Put(Jarl,802.4f,398,20);
                    Lie(Ravens[0],796,404,34);Lie(Ravens[1],806,406,250);
                    break;
                case "dlg_ch12_return":
                    WarpWest(800,70,180);Put(Monk,801.4f,70,205);
                    break;
                default:WarpWest(800,397.4f);break;
            }
        }

        void MoveSkiff(float out_)
        {
            Skiff.position=new V(806+out_*.21f,.09f,417+out_);
            Rower.SetPositionAndRotation(Skiff.position+new V(0,.04f,-.7f),Quaternion.Euler(0,196,0));
            Rower.GetComponentInChildren<UlfrPose>(true).Carry();
        }
        void RestAxe()=>GreyWolf.SetPositionAndRotation(new V(799.15f,.48f,402.2f),Quaternion.Euler(-24,150,90));

        void BeginSwan(BeatObjective o)
        {
            fenGoal=o;glide=stroke=steer=chill=0;skating=true;
            travel.SetCrouch(false);
            m.CameraTarget.ShoulderHeight=1.72f;
            o.Hint="Follow the smoke • The western reeds hide thin ice";
        }

        void SwanTick(float dt)
        {
            float end=fenGoal.BeatId=="ch12_mere"?190:374,from=fenGoal.BeatId=="ch12_mere"?0:180;
            var motion=travel.Input.Move;
            var p=m.Player.position;
            // Wynstan's pace: he cannot skate.
            glide=Mathf.MoveTowards(glide,Mathf.Clamp01(motion.y)*6.8f,dt*5);
            steer=Mathf.MoveTowards(steer,motion.x*5,dt*12);
            float x=Mathf.Clamp(p.x+steer*dt,768,814);
            stroke+=dt*glide*.54f;
            m.Motor.Move(new V((x-p.x)/dt,0,glide),dt);
            float fall=end-62;
            bool down=p.z>fall&&p.z<fall+11;
            Monk.SetPositionAndRotation(down?new V(Monk.position.x,.03f,fall+3):new V(Mathf.Lerp(Monk.position.x,x+1.5f,dt*2),.03f,p.z+(p.z<fall?1.3f:-1.1f)),Quaternion.identity);
            bool thin=x<781&&(Mathf.Abs(p.z-112)<8||Mathf.Abs(p.z-287)<8);
            chill=Mathf.Clamp01(chill+dt*(thin?.95f:-1.8f));
            fenGoal.Progress=thin?chill:(p.z-from)/(end-from);
            fenGoal.Hint=thin?"Cracking • Steer east!":down?"Wynstan is down • He waves you on":"Follow the smoke • The western reeds hide thin ice";
            if(chill>=1)
            {
                WarpWest(790,p.z-12);chill=glide=steer=0;
                Services.Events.Raise(new ObjectiveNote("Thin ice • Back on the safe edge"));
            }
            fenGoal.Objective="Cross Wide Mere   •   "+Mathf.Max(0,Mathf.CeilToInt(end-p.z))+" m";
            if(p.z<end)return;
            m.FinishObjective(this);
        }

        void SwanPose(bool film,string cut)
        {
            var jarl=Jarl.GetComponentInChildren<UlfrPose>(true);
            var monk=Monk.GetComponentInChildren<UlfrPose>();
            if(remembering&&cut!="cs_ch12_the_hall")EndMemory();
            if(skating&&fenGoal)
            {
                float z=m.Player.position.z,fall=(fenGoal.BeatId=="ch12_mere"?190:374)-62;
                if(z>fall&&z<fall+11)monk.Kneel(0,24);
                else monk.Skate(stroke*1.3f+1,glide*.12f);
            }
            bool seat=scene is "dlg_ch12_crossing" or "dlg_ch12_truth" or "dlg_ch12_choice"||scene is "dlg_ch12_forgive" or "dlg_ch12_reject" or "dlg_ch12_kill" or "dlg_ch12_bind"&&!film;
            if(seat)
            {
                bool carving=scene is "dlg_ch12_crossing" or "dlg_ch12_truth"&&cut is not ("cs_ch12_ring" or "cs_ch12_silence");
                float cutStroke=carving?.03f*Mathf.Sin(Time.time*4.4f):0;
                var left=Jarl.TransformPoint(-.085f,.8f,.43f);
                var right=Jarl.TransformPoint(carving?.075f+cutStroke:.2f,carving?.86f:.64f,.43f-cutStroke);
                if(!carving)left=Jarl.TransformPoint(-.2f,.64f,.43f);
                jarl.Sit(.05f*Mathf.Sin(Time.time*.6f),left,right,-5);
                if(carving)
                {
                    Toy.SetPositionAndRotation(left+V.up*.075f,Jarl.rotation*Quaternion.Euler(8,72,14));
                    Whittle.SetPositionAndRotation(right+V.up*.045f,Jarl.rotation*Quaternion.Euler(20,-64,0));
                }
                else StandToy();
                Whittle.gameObject.SetActive(carving);
            }
            else if(!film)StandToy();
            if(scene is "dlg_ch12_truth" or "dlg_ch12_choice"&&cut!="cs_ch12_swanholm")
                body.Sit(.04f*Mathf.Sin(Time.time*.47f),m.Player.TransformPoint(-.2f,.64f,.43f),m.Player.TransformPoint(.2f,.64f,.43f),-3);
            if(scene is "dlg_ch12_ambush" or "dlg_ch12_search")
            {
                foreach(var t in Ravens)if(t.gameObject.activeSelf)t.GetComponentInChildren<UlfrPose>().Recline(0,t==Ravens[0]?.8f:-.7f);
                if(Has("a3_sigtrygg_killed"))jarl.Recline(0,.12f);
                else if(Bound){jarl.Kneel(0,8);BindWrists(jarl);monk.Kneel(0,14);}
                else if(Jarl.gameObject.activeSelf)
                    jarl.Wield(GreyWolf,new V(.33f,1.12f+.42f*JarlSwing,.36f),Quaternion.Euler(-52-58*JarlSwing,-8,0));
            }
            if(scene=="dlg_ch12_return"&&Jarl.gameObject.activeSelf&&AtHartsey)
            {
                if(Has("a3_sigtrygg_killed"))jarl.Recline(0,.12f);
                else BindWrists(jarl);
            }
        }
        void StandToy()=>Toy.SetPositionAndRotation(new V(800.95f,.53f,402.45f),Quaternion.Euler(0,205,0));
        void BindWrists(UlfrPose jarl)
        {
            var grip=Jarl.TransformPoint(0,jarl.Head.position.y>1.4f?.98f:.62f,.38f);
            jarl.LockArms(grip-Jarl.right*.045f,grip+Jarl.right*.045f);
            Tether.gameObject.SetActive(true);
            Tether.SetPositionAndRotation(grip,Jarl.rotation);
        }

        void EndMemory()
        {
            if(!remembering)return;
            remembering=false;
            RoofFire.gameObject.SetActive(false);Hrolf.gameObject.SetActive(false);
            Pouch.gameObject.SetActive(false);Lantern.gameObject.SetActive(false);Sentry.gameObject.SetActive(false);
            foreach(var gate in Gates)gate.localRotation=Quaternion.identity;
            Cast[5].position=new V(1.4f,.03f,-117);
            Sun.color=new Color(.86f,.89f,.95f);
            Sun.transform.rotation=Quaternion.Euler(27,-41,0);
            RenderSettings.fogColor=new Color(.7f,.76f,.82f);
        }

        void SwanShot(string id,int i,float t)
        {
            var jarl=Jarl.GetComponentInChildren<UlfrPose>(true);
            void Stand(float x,float z,float yaw)
            {
                if(V.Distance(m.Player.position,new V(x,.055f,z))>.2f)WarpWest(x,z,yaw);
            }
            void Walk(Transform a,V from,V to)
            {
                var dir=to-from;
                a.SetPositionAndRotation(V.Lerp(from,to,t),Quaternion.LookRotation(dir));
            }
            if(id=="cs_ch12_swanholm")
            {
                if(i==0)
                {
                    m.Motor.Teleport(new V(800,.04f,380+4*t),Quaternion.identity);
                    Frame(new V(806,3.3f-.6f*t,362+5*t),new V(800,1.9f,398));
                }
                else if(i==1)Portrait(Jarl,2.5f-.7f*t);
                else if(i==2)Portrait(Rower,2.1f-.3f*t);
                else
                {
                    m.Motor.Teleport(new V(799.3f,.04f,393+3.1f*t),Quaternion.identity);
                    Frame(new V(801.05f,1.62f,404.3f),m.Player.position+V.up*1.3f);
                }
            }
            else if(id=="cs_ch12_ring")
            {
                Token.gameObject.SetActive(true);
                if(i==0)
                {
                    Token.position=new V(800.62f,.53f+.34f*(1-Mathf.SmoothStep(0,1,t*1.6f)),402.42f);
                    Frame(new V(801.35f,1.04f,401.45f),new V(800.62f,.58f,402.42f));
                }
                else if(i==3)Frame(new V(801.2f-.2f*t,.92f,401.5f),Token.position);
                else Portrait(Jarl,i==1?2:1.62f-.46f*t);
            }
            else if(id=="cs_ch12_silence")
            {
                if(i==0)Frame(new V(803.2f,1.1f,397.6f+t*.5f),new V(800,.6f,400));
                else if(i==1)Frame(new V(800.75f,1.13f,401),new V(800,.72f,402));
                else if(i==2)Frame(new V(792.8f,1.9f,390.3f),new V(786,1.05f,383));
                else Frame(new V(801.55f-.2f*t,.85f,401.45f),Toy.position);
            }
            else if(id=="cs_ch12_the_hall")HallShot(i,t);
            else if(id=="cs_ch12_forgive")
            {
                StandToy();
                if(i<2)
                {
                    Stand(802.7f,399.6f,0);
                    Jarl.SetPositionAndRotation(new V(802.7f,.03f,400.62f),Quaternion.Euler(0,180,0));
                    var grip=new V(802.7f,1.13f,400.11f);
                    if(i==0){jarl.CatchWrist(grip+V.right*.05f);body.CatchWrist(grip-V.right*.05f);Frame(new V(805.1f-.4f*t,1.62f,399.5f),new V(802.7f,1.3f,400.1f));}
                    else{jarl.Wield(Horn,new V(.2f,1.18f,.43f),Quaternion.Euler(0,-62,8));Portrait(Jarl,1.55f);}
                }
                else if(i==2){Walk(Jarl,new V(803.4f,.03f,403),new V(805.4f,.03f,413));Frame(new V(801,2.3f,399.5f),Jarl.position+V.up*1.2f);}
                else if(i==3)Portrait(Rower,1.85f);
                else
                {
                    MoveSkiff(22*t);
                    Jarl.SetPositionAndRotation(Skiff.position+new V(0,.04f,1),Quaternion.Euler(0,8,0));jarl.Carry();
                    jarl.CatchWrist(Jarl.TransformPoint(.34f,2.02f,.1f));
                    Frame(Skiff.position+new V(-5.2f,1.5f,-1.4f),Jarl.position+V.up*1.35f);
                }
            }
            else if(id=="cs_ch12_reject")
            {
                StandToy();
                if(i==0){jarl.Sit(0,Jarl.TransformPoint(-.2f,.64f,.43f),Jarl.TransformPoint(.2f,.64f,.43f),-5+13*Mathf.Sin(t*Mathf.PI));Portrait(Jarl,1.8f);}
                else if(i==1){Walk(Jarl,new V(802.2f,.03f,403.8f),new V(805.3f,.03f,413));Frame(new V(800,1.05f,400.95f),new V(802,.86f,404.6f));}
                else if(i==2)Portrait(Rower,1.8f);
                else if(i==3)
                {
                    MoveSkiff(22*t);
                    Jarl.SetPositionAndRotation(Skiff.position+new V(0,.04f,1),Quaternion.Euler(0,8,0));jarl.Carry();
                    Frame(Skiff.position+new V(-5.2f,1.5f,-1.4f),Jarl.position+V.up*1.3f);
                }
                else {Stand(800,397.4f,0);Frame(new V(805.5f+t,2.8f,391-t*2),new V(800,1,398.6f));}
            }
            else if(id=="cs_ch12_kill")
            {
                StandToy();
                if(i==0){Stand(800,400.95f-3.2f,0);Portrait(m.Player,1.75f);}
                else if(i==1){jarl.Sit(0,Jarl.TransformPoint(-.2f,.64f,.43f),Jarl.TransformPoint(.2f,.64f,.43f),-9);Portrait(Jarl,1.6f-.2f*t);}
                else if(i==2)Frame(new V(792.5f,3.4f,410.5f),new V(797,7.5f-3*t,406));
                else
                {
                    Jarl.SetPositionAndRotation(new V(800.2f,.19f,401.4f),Quaternion.Euler(-90,96,0));
                    jarl.Recline(0,.12f);
                    MoveSkiff(i==3?26*t:60);
                    if(i>3){Rower.gameObject.SetActive(false);Skiff.gameObject.SetActive(false);}
                    Stand(802.5f,401.5f,-95);
                    if(i==3)Frame(Skiff.position+new V(-4.2f,1.6f,-3.4f),Rower.position+V.up*1.35f);
                    // Five seconds, no line and no cut.
                    else if(i==4)Frame(new V(804.9f-.4f*t,1.72f,397.1f),new V(801.1f,.75f,401.5f));
                    else {Monk.GetComponentInChildren<UlfrPose>().Kneel(0,20);Frame(new V(789.6f,1.5f,385.4f),Monk.position+V.up*.8f);}
                }
            }
            else if(id=="cs_ch12_bind")
            {
                StandToy();
                Stand(801.15f,401.3f,-40);
                var bound=Jarl.TransformPoint(0,.74f,.42f);
                jarl.Sit(0,bound-Jarl.right*.05f,bound+Jarl.right*.05f,-6);
                Tether.SetPositionAndRotation(bound,Jarl.rotation);
                Tether.gameObject.SetActive(i>=1);
                if(i==0)Portrait(Jarl,1.9f);
                else if(i==1)Frame(new V(799.05f,1.25f,401),Tether.position);
                else if(i==2)Portrait(Rower,1.75f);
                else if(i==3){MoveSkiff(24*t);Frame(Skiff.position+new V(-4.2f,1.6f,-3.4f),Rower.position+V.up*1.35f);}
                else Frame(new V(795.6f,2.1f,396.6f+t),new V(800.4f,1,402));
            }
            else if(id=="cs_ch12_return")
            {
                float z=330-9*(i+t);
                if(i<2)
                {
                    m.Motor.Teleport(new V(800,.04f,z),Quaternion.Euler(0,180,0));
                    Monk.SetPositionAndRotation(new V(801.7f,.03f,z+1.2f),Quaternion.Euler(0,180,0));
                    body.Skate(z*.5f,.62f);Monk.GetComponentInChildren<UlfrPose>().Skate(z*.6f+1,.5f);
                    bool killed=Has("a3_sigtrygg_killed"),free=Has("a3_sigtrygg_forgiven")||Has("a3_sigtrygg_unbound");
                    Jarl.gameObject.SetActive(killed||Has("a3_sigtrygg_captive")||i==1&&free);
                    Skiff.gameObject.SetActive(killed||i==1&&!Has("a3_sigtrygg_captive"));
                    if(killed)
                    {
                        Skiff.position=new V(800,.09f,z+3.2f);
                        Jarl.SetPositionAndRotation(new V(800,.33f,z+4.1f),Quaternion.Euler(-90,180,0));jarl.Recline(0,.12f);
                    }
                    else if(Has("a3_sigtrygg_captive"))
                    {
                        Jarl.SetPositionAndRotation(new V(798.4f,.03f,z+1.4f),Quaternion.Euler(0,180,0));BindWrists(jarl);
                    }
                    else if(i==1)
                    {
                        Skiff.position=new V(822,.09f,360+7*t);
                        Jarl.SetPositionAndRotation(Skiff.position+V.up*.04f,Quaternion.Euler(0,200,0));
                        jarl.Carry();
                    }
                    if(i==0)Frame(new V(806,3.1f,z-13),new V(800,1.6f,z+2));
                    else if(killed||Has("a3_sigtrygg_captive"))Frame(new V(804.5f,1.8f,z-1.5f),Jarl.position+V.up*(killed?.4f:1.2f));
                    else Frame(new V(811,2.1f,345+t),Skiff.position+V.up*1.1f);
                }
                else if(i==2)Frame(new V(610.6f,4.4f-t,306.4f),new V(613,1.3f,314));
                else Portrait(Has("a3_sigtrygg_captive")?King:Captain,2-.3f*t);
            }
            else // cs_ch12_thaw
            {
                if(i==0)Frame(new V(786+3*t,9.5f-2*t,352+6*t),new V(800,1,398));
                else if(i==1)Frame(new V(790+2*t,.85f,374),new V(795,2.6f,404));
                else Frame(new V(615.4f-t,2.6f,308.5f),new V(610,1.35f,315.6f));
            }
        }

        // Haldwick, 867, from Sigtrygg's eye height. The king's hall stands in for the burh he burned.
        void HallShot(int i,float t)
        {
            remembering=true;
            Sun.color=new Color(.42f,.3f,.3f);
            Sun.transform.rotation=Quaternion.Euler(14,-37,0);
            RenderSettings.fogColor=new Color(.17f,.085f,.06f);
            RoofFire.gameObject.SetActive(i>=2);
            Hrolf.gameObject.SetActive(true);
            Lantern.gameObject.SetActive(i==0);Pouch.gameObject.SetActive(i==1);Sentry.gameObject.SetActive(i==0);
            var boy=Cast[5];
            boy.SetPositionAndRotation(new V(0,.03f,24),Quaternion.Euler(0,180,0));
            boy.GetComponentInChildren<UlfrPose>().Kneel(0,-16);
            for(int j=0;j<2;j++)Gates[j].localRotation=Quaternion.Euler(0,(j==0?-1:1)*(i==0?Mathf.SmoothStep(0,88,t*1.5f-.3f):88),0);
            void Set(float x,float z,float yaw)=>Hrolf.SetPositionAndRotation(new V(x,.03f,z),Quaternion.Euler(0,yaw,0));
            if(i==0)
            {
                Set(-1.1f,-153.2f,0);
                Sentry.gameObject.SetActive(true);
                Sentry.SetPositionAndRotation(new V(.35f,.03f,-147.6f),Quaternion.Euler(0,180,0));
                float swing=34*Mathf.Sin(t*Mathf.PI*6);
                Sentry.GetComponentInChildren<UlfrPose>().Wield(Lantern,new V(.34f,1.5f,.38f),Quaternion.Euler(0,0,swing));
                Frame(new V(.7f,1.9f,-154.4f+t),new V(.38f,1.55f,-150.8f));
            }
            else if(i==1)
            {
                Set(0,-157,180);
                Hrolf.GetComponentInChildren<UlfrPose>().Wield(Pouch,new V(.14f,1.2f,.46f),Quaternion.identity);
                Frame(new V(.12f,1.86f,-158.75f),new V(.05f,1.42f,-157));
            }
            else if(i==2){Set(.5f,18+2.2f*t,0);Frame(new V(-.2f,1.9f,13.8f+1.6f*t),Hrolf.position+V.up*1.35f);}
            else if(i==3){Set(4,20,40);Frame(new V(.24f,1.22f,21.75f+.2f*t),new V(0,.52f,24));}
            else if(i==4){Set(4,20,40);Frame(new V(0,1.9f,20.4f),new V(1.2f,4.5f+.4f*t,17.4f));}
            else if(i==5){Set(.3f,15.6f+2.8f*t,0);Frame(new V(-.1f,1.9f,22.7f),Hrolf.position+V.up*1.5f);}
            else
            {
                Hrolf.gameObject.SetActive(false);
                Memory.SetActive(true);
                Memory.transform.SetPositionAndRotation(new V(0,.03f,9-2.4f*t),Quaternion.Euler(0,180,0));
                boy.SetPositionAndRotation(Memory.transform.position+new V(.44f,0,-.1f),Quaternion.Euler(0,180,0));
                Memory.GetComponentInChildren<UlfrPose>().CatchWrist(boy.position+V.up*.95f);
                Frame(new V(1.5f,1.5f,3.9f-2*t),Memory.transform.position+V.up*1.1f);
            }
        }
    }
}
