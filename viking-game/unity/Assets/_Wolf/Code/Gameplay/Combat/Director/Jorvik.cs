using UnityEngine;
using Wolf.Core;
using Wolf.Combat;
using Wolf.Stealth;
using V=UnityEngine.Vector3;

namespace Wolf.World
{
    public sealed class Jorvik : MonoBehaviour,IObjectivePlay
    {
        public MissionDirector Mission;
        public StealthDirector Watch;
        public CombatDirector Fight;
        public Light Sun;
        public Transform Eydis, Wynstan, Cenwulf, Jarl, Hrolf, Stranger, Guide;
        public GameObject Assembly;
        public Renderer River;
        public Transform[] Moorings;

        public void SetWaterline()
        {
            var wash=new MaterialPropertyBlock();
            River.GetPropertyBlock(wash);
            wash.SetVectorArray("_Moorings",System.Array.ConvertAll(Moorings,t=>new Vector4(t.position.x,t.position.z,0,1)));
            River.SetPropertyBlock(wash);
        }
        System.IDisposable _subscription;
        BeatObjective _active;
        float _heard, _retry;
        bool _noticed, _duel;
        V Feet=>Mission.Player.position;
        bool Has(string key)=>Services.Get<StoryService>().State.Flag(key).Truthy;

        void Awake()
        {
            SetWaterline();
            _subscription=Services.Events.Subscribe<SequenceStarted>(Stage);
            var shots=gameObject.AddComponent<Wolf.Cinematics.JorvikShots>();
            shots.Mission=Mission;
            shots.Hood=Stranger.GetComponentInChildren<Wolf.Player.UlfrPose>(true).Groom.Find("Hood").gameObject;
        }
        void OnDestroy()=>_subscription?.Dispose();

        void Stage(in SequenceStarted sequence)
        {
            string id=sequence.Id;
            bool night=id is "dlg_ch04_night" or "dlg_ch04_follow" or "dlg_ch04_reveal" or "dlg_ch04_partial" or "dlg_ch04_caught";
            bool dawn=id=="dlg_ch04_dawn" || id.StartsWith("dlg_ch04_tell");
            bool council=id is "dlg_ch04_thing" or "dlg_ch04_debate" or "dlg_ch04_silent" or "dlg_ch04_vote" or "dlg_ch04_after_thing";
            Sun.intensity=night?.21f:dawn?.85f:1.8f;
            Sun.color=night?new Color(.49f,.61f,1):dawn?new Color(1,.65f,.4f):new Color(1,.91f,.76f);
            Sun.transform.rotation=Quaternion.Euler(night?23:dawn?11:38,dawn?83:-43,0);
            RenderSettings.ambientLight=night?new Color(.16f,.19f,.28f):new Color(.48f,.49f,.54f);
            RenderSettings.fogColor=night?new Color(.05f,.09f,.16f):dawn?new Color(.74f,.58f,.44f):new Color(.65f,.73f,.79f);
            RenderSettings.fogDensity=night?.031f:dawn?.019f:.0078f;
            Assembly.SetActive(council || id=="dlg_ch04_camp_menu");
            Wynstan.gameObject.SetActive(Has("wynstan_joined"));
            Wynstan.position=dawn?new V(-5,0,-18):new V(21,0,-4);
            Cenwulf.gameObject.SetActive(Has("cenwulf_freed") || Has("cenwulf_bought"));
            Eydis.position=night && Has("ch4_eydis_came")?new V(-3,0,16):new V(28,0,-18);
            Jarl.position=council?new V(-2,0,10):dawn?new V(28,0,10):new V(-17,0,-12);
            Hrolf.position=night?new V(1,0,47):council?new V(2,0,10):new V(29,0,11);
            Stranger.gameObject.SetActive(night);
            if(id is "dlg_ch04_dawn" or "dlg_ch04_tell" or "dlg_ch04_midsummer" or "dlg_ch04_camp_menu" or "dlg_ch04_night" or "dlg_ch04_follow" or "dlg_ch04_arrival")
                Mission.Warp(new V(0,.06f,-18),Quaternion.identity);
            if(id=="dlg_ch04_market") Mission.Warp(new V(19.8f,.06f,-4.6f),Quaternion.Euler(0,-75,0));
            if(id=="dlg_ch04_thing") Mission.Warp(new V(0,.06f,6),Quaternion.identity);
            if(id=="dlg_ch04_caught") Mission.Warp(new V(0,.06f,36),Quaternion.identity);
        }

        public void Begin(BeatObjective objective)
        {
            _active=objective;
            _duel=objective.BeatId=="enc_ch04_caught";
            if(_duel) { StartDuel(); return; }
            _noticed=false;
            _heard=0;
            Watch.Armour=Has("ch4_wore_mail")?ArmourKind.Mail:ArmourKind.Wool;
            Eydis.position=Has("ch4_eydis_came")?new V(-3,0,16):new V(28,0,-18);
            Watch.OnAlert=Found;
            Watch.Begin(objective);
            objective.Marker=Guide;
        }
        void Found()=>Mission.FinishObjective(this,"caught");

        void StartDuel()
        {
            Mission.Warp(new V(0,.05f,36),Quaternion.identity);
            Fight.Player.Revive(1);
            Fight.Player.Armour=Has("ch4_wore_mail")?ArmourKind.Mail:ArmourKind.Wool;
            Fight.Begin(Fight.Encounter);
        }
        void ClearFoes()
        {
            foreach(var foe in Fight.Enemies) if(foe) Destroy(foe.gameObject);
        }
        public void End()
        {
            if(_active)_active.Progress=0;
            _active=null;
            if(_duel) { ClearFoes(); return; }
            Watch.OnAlert=null;
            Watch.End();
            foreach(var guard in Watch.Watchmen) guard.gameObject.SetActive(false);
        }
        void Update()
        {
            if(Feet.y< -2) Mission.Warp(new V(0,.1f,-18),Quaternion.identity);
            if(_active==null || Time.deltaTime<=0) return;
            if(_duel)
            {
                if(Fight.IsRunning) return;
                if(Fight.Result=="win") {Mission.FinishObjective(this);return;}
                _active.Objective="Grim drew blood. Try again.";
                _retry+=Time.deltaTime;
                if(_retry>1.8f)
                {
                    _retry=0;
                    ClearFoes();
                    _active.Objective="Draw first blood against Grim.";
                    StartDuel();
                }
                return;
            }
            if(Watch.Peak>=StealthRules.SearchingAt) _noticed=true;
            V gap=new V(0,0,43);
            Guide.position=(Feet.z<15?new V(0,0,16):gap)+V.up;
            bool near=V.Distance(Feet,gap)<2.5f;
            _heard=Mathf.Clamp(_heard+Time.deltaTime*(near?1:-2),0,5);
            _active.Progress=_heard/5;
            const string listening="Listen at the cracked wall\n";
            _active.Objective=near
                ? _heard<2.5f ? listening+"“Take Wessex if you can.”"
                : _noticed && !Has("ch4_eydis_came") ? listening+"“I’ll send word of the king’s movements.”"
                : listening+"“The boy. Sigtrygg’s pet. Does he remember?”"
                :
                Feet.z<15?"Follow Hrolf north through the old gate.":"Hide behind broken masonry. Reach the gap in the bathhouse wall.";
            if(_heard>=5)
            {
                int lines=_noticed?(Has("ch4_eydis_came")?5:3):6;
                Services.Get<StoryService>().Apply(Wolf.Story.Effects.Parse("set mini.linesHeard = "+lines));
                Mission.FinishObjective(this,_noticed?"partial":"win");
            }
        }
    }
}
