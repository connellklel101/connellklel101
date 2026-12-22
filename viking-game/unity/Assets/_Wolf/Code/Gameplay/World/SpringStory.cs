using System.Collections.Generic;
using UnityEngine;
using Wolf.Combat;
using Wolf.Core;
using Wolf.Stealth;
using V=UnityEngine.Vector3;

namespace Wolf.World
{
    public sealed class SpringStory : MonoBehaviour,IObjectivePlay
    {
        public Yule Home;
        public StealthDirector Watch;
        public Transform Cenwulf, Monk, Gate, Boat, Lock, LiftBar, Woods, Guide;
        public GameObject Captives, Collar, Scale;
        public Light PenLamp;
        readonly Queue<V> _trail=new();
        System.IDisposable _sub;
        BeatObjective _escape;
        bool _noticed, _released, _sale;
        float _unlock, _opening, _departure;
        MissionDirector Mission=>Home.Mission;
        V Feet=>Mission.Player.position;

        void Awake()=>_sub=Services.Events.Subscribe<SequenceStarted>(Stage);
        void OnDestroy()=>_sub?.Dispose();

        void Stage(in SequenceStarted e)
        {
            string id=e.Id;
            bool day=id=="dlg_ch03_start" || id=="dlg_ch03_homecoming" || id=="dlg_ch03_buy" ||
                id=="dlg_ch03_end" || id=="dlg_ch03_spring";
            bool dusk=id=="dlg_ch03_evening" || id=="dlg_ch03_leave";
            bool after=id=="dlg_ch03_end" || id=="dlg_ch03_spring";
            var state=Services.Get<StoryService>().State;
            Home.Sun.intensity=day?1.6f:dusk?.7f:.19f;
            Home.Sun.color=day?new Color(1,.905f,.74f):dusk?new Color(1,.57f,.31f):new Color(.54f,.70f,1);
            Home.Sun.transform.rotation=Quaternion.Euler(day?32:17,day?-44:114,0);
            RenderSettings.fogColor=day?new Color(.63f,.71f,.73f):dusk?new Color(.56f,.38f,.29f):new Color(.09f,.14f,.21f);
            RenderSettings.fogDensity=day?.0078f:.016f;
            RenderSettings.ambientLight=day?new Color(.52f,.55f,.59f):dusk?new Color(.38f,.32f,.31f):new Color(.21f,.25f,.34f);
            Home.Guests.SetActive(id=="dlg_ch03_evening");
            Home.Hammer.SetActive(false);
            Home.Jarl.position=new V(1,0,14);
            Home.Eydis.position=after?new V(-21,0,6):id=="dlg_ch03_eydis_talk" && state.TryGetCounter("bond.eydis",out int bond) && bond>=2?
                new V(43,0,8):new V(-3,0,10);
            Monk.gameObject.SetActive(state.Flag("wynstan_joined").Truthy);
            Scale.SetActive(id=="dlg_ch03_buy");
            Captives.SetActive(!after);
            Cenwulf.gameObject.SetActive(!after);
            _sale=id=="dlg_ch03_leave";
            bool woods=id=="dlg_ch03_free_partial" || id=="dlg_ch03_free_success";
            Collar.SetActive(!woods && !after && id!="dlg_ch03_free_caught");
            Cenwulf.SetPositionAndRotation(woods?new V(-29,0,-43):new V(30,0,-25.1f),Quaternion.Euler(0,180,0));
            if(after || woods || id=="dlg_ch03_free_caught") _opening=1;
            if(id=="dlg_ch03_free_caught") Cenwulf.position=new V(-1.1f,0,12);
            if(after) { _sale=false; Boat.position=new V(54,.24f,-34); }
            switch(id)
            {
                case "dlg_ch03_start": case "dlg_ch03_homecoming":
                    Mission.Warp(new V(47,.08f,-34),Quaternion.Euler(0,-63,0));break;
                case "dlg_ch03_evening": case "dlg_ch03_free_prep": case "dlg_ch03_buy":
                case "dlg_ch03_free_caught": case "dlg_ch03_spring":
                    Mission.Warp(new V(0,.08f,9),Quaternion.identity);break;
                case "dlg_ch03_pen": case "dlg_ch03_pen_leave": case "dlg_ch03_cenwulf_talk": case "dlg_ch03_leave":
                    Mission.Warp(new V(30,.08f,-28),Quaternion.identity);break;
                case "dlg_ch03_reckoning": case "dlg_ch03_wynstan_talk": case "dlg_ch03_eydis_talk": case "dlg_ch03_decide":
                    Mission.Warp(new V(44,.08f,5),Quaternion.identity);break;
                case "dlg_ch03_free_partial": case "dlg_ch03_free_success":
                    Mission.Warp(new V(-29,.08f,-46),Quaternion.identity);break;
                case "dlg_ch03_end":
                    Mission.Warp(new V(42,.08f,-34),Quaternion.Euler(0,90,0));break;
            }
        }

        public void Begin(BeatObjective objective)
        {
            _escape=objective;
            _noticed=_released=false;
            _opening=_unlock=0;
            _trail.Clear();
            Watch.Armour=Mission.Runner.CurrentSequence=="dlg_ch03_free_mail"?ArmourKind.Mail:ArmourKind.Wool;
            Watch.OnAlert=Discovered;
            Watch.Begin(objective);
            Services.Events.Raise(new ObjectiveNote(Watch.Armour==ArmourKind.Mail?
                "Your mail rings as you move. Crouch behind the log stacks.":"Stay low. Cross when the lanterns turn away."));
        }

        void Discovered()=>Mission.FinishObjective(this,"caught");
        public void End()
        {
            Watch.OnAlert=null;
            Watch.End();
            foreach(var guard in Watch.Watchmen) guard.gameObject.SetActive(false);
            _escape=null;
            _trail.Clear();
        }

        void Update()
        {
            float dt=Time.deltaTime;
            if(dt<=0) return;
            if(_sale && Services.Get<StoryService>().State.Flag("ch3_left_cenwulf_watched").Truthy)
            {
                _opening=1;
                Cenwulf.position=V.MoveTowards(Cenwulf.position,new V(30,0,-30),dt*1.4f);
                if(Mission.Runner.WaitingBeat!="ch03_landing")
                {
                    _departure+=dt;
                    Boat.position=new V(54,.24f,-34+_departure*1.64f);
                    Cenwulf.position=Boat.position+V.up*.08f;
                }
            }
            Boat.rotation=Quaternion.Euler(.7f*Mathf.Sin(Time.time),0,1.45f*Mathf.Cos(Time.time*.88f));
            LiftBar.localRotation=Quaternion.Euler(0,0,58*Mathf.SmoothStep(0,1,Mathf.Max(_unlock,_opening)));
            Gate.localRotation=Quaternion.Euler(0,-103*Mathf.SmoothStep(0,1,_opening),0);
            if(Mission.Runner.CurrentSequence=="dlg_ch03_buy" && Feet.z< -23 && V.Distance(Feet,Lock.position)<5)
            {
                _opening=1;
                Collar.SetActive(false);
            }
            if(_escape==null)
            {
                var beat=Mission.Current;
                if(beat!=null && beat.Zone!=null)
                {
                    var targetPoint=beat.Zone.transform.position;
                    Guide.position=WinterRoads.Guide(Feet,targetPoint,true);
                    beat.Marker=Guide;
                }
                return;
            }
            if(!Home.Input.Live) return;
            if(Watch.Peak>=StealthRules.SearchingAt) _noticed=true;
            V target=_released?Woods.position:Lock.position;
            Guide.position=WinterRoads.Guide(Feet,target,true)+V.up*.65f;
            _escape.Marker=Guide;
            if(!_released)
            {
                bool close=V.Distance(Feet,Lock.position)<2.42f && Feet.z< -26;
                _unlock=close && Home.Input.InteractHeld?Mathf.Min(1,_unlock+dt*.82f):0;
                // Step back before the gate sweeps inward.
                Cenwulf.position=V.MoveTowards(Cenwulf.position,new V(30,0,-25.1f+1.45f*_unlock),dt*1.6f);
                _escape.Objective=close?"Hold {Interact} to lift the latch   "+Mathf.RoundToInt(100*_unlock)+"%":
                    "Slip past the watch. Reach the latch on the south side of the pen.";
                if(_unlock<1) return;
                _released=true;
                Collar.SetActive(false);
                _trail.Enqueue(new V(30,0,-27.2f));
                _escape.Objective="Lead Cenwulf west to the trees. Slow down if he falls behind.";
                return;
            }
            _opening=Mathf.Min(1,_opening+dt*2);
            if(_opening<.88f) return;
            if(_trail.Count==0 || V.Distance(_last,Feet)>.48f)
            {
                _last=new V(Feet.x,0,Feet.z);
                _trail.Enqueue(_last);
            }
            if(_trail.Count>2)
            {
                V next=_trail.Peek();
                var delta=next-Cenwulf.position;
                if(delta.sqrMagnitude<.035f) _trail.Dequeue();
                else
                {
                    Cenwulf.rotation=Quaternion.RotateTowards(Cenwulf.rotation,Quaternion.LookRotation(delta),dt*330);
                    Cenwulf.position=V.MoveTowards(Cenwulf.position,next,dt*Wolf.Player.UlfrPose.CatchUp(V.Distance(Cenwulf.position,Feet)-.6f,4.6f));
                }
            }
            float gap=V.Distance(Cenwulf.position,Feet);
            if(gap>7) _escape.Objective="Wait for Cenwulf   •   "+Mathf.RoundToInt(gap)+" m behind";
            else _escape.Objective="Lead Cenwulf west to the marked trees. Stay out of the lantern light.";
            if(V.Distance(Feet,target)<3.4f && V.Distance(Cenwulf.position,target)<4.9f)
                Mission.FinishObjective(this,_noticed?"partial":"win");
        }
        V _last;
    }
}
