using UnityEngine;
using Unity.Cinemachine;
using Wolf.Core;
using Wolf.Player;
using Wolf.Story;
using Wolf.World;
using V=UnityEngine.Vector3;

namespace Wolf.Combat
{
    public sealed partial class AshbyRidge : MonoBehaviour
    {
        public ShieldWall Wall;
        public Transform Ravens,Cart,Beornoth,Eydis,Sigtrygg;
        public GameObject Villagers,Scout,Monk;
        public Light Sun;
        public CinemachineBrain Brain;
        float _held;
        bool _breaking;
        System.IDisposable _events;
        MissionDirector Mission=>Wall.Mission;
        void Awake()=>_events=Services.Events.Subscribe<SequenceStarted>(Stage);
        void OnDestroy()
        {
            _events?.Dispose();
            if(_escortSkin)Destroy(_escortSkin);
            if(_draughtSkin)Destroy(_draughtSkin);
        }

        void Stage(in SequenceStarted e)
        {
            var state=Services.Get<StoryService>().State;
            string id=e.Id;
            if(_praying!=null)EndDawn();
            bool riding=id is "dlg_ch05_cart" or "dlg_act1_end";
            SouthRoad(id,!state.Flag("horse_sacrificed").Truthy,state.Flag("wynstan_thrall").Truthy);
            if(_village || _scout || _jarl || _hymn)EndConversation();
            if(id=="dlg_ch05_camp")Convene();
            _village=id=="dlg_ch05_village";
            bool question=id=="dlg_ch05_scout";
            _hymn=id=="dlg_ch05_camp_river";
            if(_village || question || _jarl || _hymn)
            {
                Brain.enabled=false;
                Stow(true);
            }
            if(_village)
            {
                var elder=Villagers.transform.Find("AshbyElder").GetComponentInChildren<UlfrPose>(true);
                var child=Villagers.transform.Find("AshbyChild").GetComponentInChildren<UlfrPose>(true);
                elder.RankLean=16;
                elder.LockArms(new V(-5.08f,.91f,-67.15f),new V(-5.56f,1.12f,-67.41f));
                child.LockArms(new V(-5.23f,.72f,-67.41f),new V(-5.34f,.75f,-67.39f));
            }
            if(_lastMan)Wall.Water.SetPropertyBlock(null);
            _lastMan=null;
            Flock.gameObject.SetActive(false);
            bool after=id=="dlg_ch05_aftermath";
            if(!after)Aftermath(false);
            Prisoner(riding);
            bool camp=id.StartsWith("dlg_ch05_camp") || riding;
            bool dawn=id=="dlg_ch05_battle_morning" || after;
            bool captive=id is "dlg_ch05_collapse" or "dlg_ch05_aftermath" or "dlg_ch05_cart" or "dlg_act1_end";
            Sun.intensity=camp?.22f:dawn?1f:1.7f;
            Sun.color=camp?new Color(.51f,.63f,1):dawn?new Color(1,.71f,.48f):new Color(1,.92f,.78f);
            Sun.transform.rotation=Quaternion.Euler(camp?26:dawn?12:41,dawn?67:-38,0);
            RenderSettings.fogDensity=camp?.033f:dawn?.022f:.0104f;
            RenderSettings.fogColor=camp?new Color(.07f,.1f,.17f):dawn?new Color(.68f,.59f,.53f):new Color(.58f,.68f,.73f);
            RenderSettings.ambientLight=camp?new Color(.17f,.2f,.31f):new Color(.49f,.51f,.54f);
            Villagers.SetActive(id is "dlg_ch05_start" or "dlg_ch05_road" or "dlg_ch05_village");
            Scout.SetActive(!camp && !dawn && !captive);
            if(!Scout.activeSelf)Scout.transform.Find("Scout").gameObject.SetActive(true);
            if(question)
            {
                Sun.intensity=.65f;
                Sun.color=new Color(1,.57f,.34f);
                Sun.transform.rotation=Quaternion.Euler(9,-61,0);
                RenderSettings.fogColor=new Color(.44f,.33f,.35f);
                RenderSettings.ambientLight=new Color(.27f,.28f,.35f);
                var prisoner=Scout.transform.Find("Scout");
                prisoner.gameObject.SetActive(true);
                _scout=prisoner.GetComponentInChildren<UlfrPose>();
                _scout.Groom.Find("NoseWrap").gameObject.SetActive(true);
            }
            Monk.SetActive((_road || state.Flag("wynstan_joined").Truthy) && !captive);
            Eydis.gameObject.SetActive(!captive);
            Sigtrygg.gameObject.SetActive(!captive);
            Watch(id,state.Flag("ch4_psalter_bought").Truthy || state.Flag("ch4_psalter_tricked").Truthy);
            Beornoth.gameObject.SetActive(captive);
            Cart.position=captive?new V(2,0,17):new V(9.35f,0,-28);
            Wall.Danes.gameObject.SetActive(false);
            Wall.Fyrd.gameObject.SetActive(dawn);
            if(after)Aftermath(true);
            else if(dawn) Wall.Fyrd.position=V.forward*6;
            switch(id)
            {
                case "dlg_ch05_road": At(0,-87);break;
                case "dlg_ch05_village": At(-5,-69);break;
                case "dlg_ch05_scout": At(3,-48);break;
                case "dlg_ch05_camp": case "dlg_ch05_camp_menu": At(0,-25);break;
                case "dlg_ch05_battle_morning": At(0,-25);Dawn();break;
                case "dlg_ch05_camp_eydis": At(-9,-20);break;
                case "dlg_ch05_camp_wynstan": At(7,-28);break;
                case "dlg_ch05_camp_sigtrygg": At(-9,-32);break;
                case "dlg_ch05_camp_river": At(3,-7);break;
                case "dlg_ch05_collapse": Collapse(); break;
                case "dlg_ch05_aftermath": At(0,8); break;
                case "dlg_ch05_cart": case "dlg_act1_end": At(0,14);break;
            }
        }
        void At(float x,float z)=>Mission.Warp(new V(x,.06f,z),Quaternion.identity);

        public Transform Muster,Council,Escort, Draught, Wheels, Column, Yoke;
        public Transform[] EscortLegs, DraughtLegs;
        public Mesh HorseMesh;
        public Material[] HorseMaterials;
        Mesh _escortSkin,_draughtSkin;
        UlfrPose _rider;

        void Team(bool riding)
        {
            if(riding && !_draughtSkin)
            {
                if(!_escortSkin)_escortSkin=Yule.BindHorse(Escort,EscortLegs,HorseMesh,HorseMaterials);
                _draughtSkin=Yule.BindHorse(Draught,DraughtLegs,HorseMesh,HorseMaterials);
                _rider=Beornoth.GetComponentInChildren<UlfrPose>(true);
            }
            Escort.gameObject.SetActive(riding);
            Draught.gameObject.SetActive(riding);
            _rider.enabled=!riding;
            if(!riding)Beornoth.SetPositionAndRotation(new V(0,0,10),Quaternion.Euler(0,180,0));
        }

        void March()
        {
            // Slow to a stop before the woods even if captions are held open.
            float distance=Mathf.Min(_journey*.85f,12);
            float stride=distance*4.45f;
            float gait=Mathf.Clamp01((12-distance)*1.4f);
            Cart.position=new V(.55f,.012f*Mathf.Sin(distance*11)*gait,16+distance);
            Wheels.localRotation=Quaternion.Euler(distance*Mathf.Rad2Deg/.653f,0,0);
            Walk(Draught,DraughtLegs,new V(0,0,3.32f),stride);
            Walk(Escort,EscortLegs,new V(-2.19f,0,.25f),stride+.86f);
            void Walk(Transform horse,Transform[] legs,V offset,float phase)
            {
                horse.position=Cart.position+offset+V.up*(.015f*gait*Mathf.Cos(phase*2)-Cart.position.y);
                Yule.Stride(legs,phase,gait,false);
            }
            Beornoth.SetPositionAndRotation(Escort.TransformPoint(0,.98f,0),Quaternion.identity);
            _rider.Ride(Escort,.22f*Mathf.Sin(_journey));
        }

        Transform _dressing;
        UlfrPose _prisoner;
        WeaponSwing _gear;
        float _journey;
        V _home;
        Quaternion _facing;

        bool _after;
        UlfrPose _thegn;
        Transform _guard,_pole,_witness;
        bool _arrived;
        static readonly V Bank=new V(0,.185f,6.91f);

        void Aftermath(bool active)
        {
            if(_after==active)return;
            _after=active;
            if(!active)
            {
                Wall.Fyrd.gameObject.SetActive(false);
                _thegn.enabled=true;
                TakePose(false);
                return;
            }
            TakePose(true);
            _thegn=Beornoth.GetComponentInChildren<UlfrPose>();
            _thegn.enabled=false;
            Beornoth.SetPositionAndRotation(new V(-.82f,0,6.99f),Quaternion.Euler(0,96,0));
            Wall.Fyrd.SetPositionAndRotation(V.zero,Quaternion.identity);
            Wall.Fyrd.gameObject.SetActive(true);
            int i=0;
            foreach(Transform man in Wall.Fyrd)
            {
                if(i++==0)
                {
                    _guard=man;
                    _pole=man.Find("Spear");
                    man.Find("Shield").gameObject.SetActive(false);
                    man.SetPositionAndRotation(new V(.93f,0,7.42f),Quaternion.Euler(0,-114,0));
                    continue;
                }
                var fallen=man.GetComponentInChildren<UlfrPose>();
                fallen.enabled=false;
                int column=(i-3)/2;
                float x=(i%2==0?1:-1)*(2.84f+2.75f*(column%3));
                float z=column<3?3.8f+.65f*Mathf.Sin(i):8.46f+.63f*Mathf.Cos(i);
                V p=i==2?new V(.88f,.391f,8.22f):new V(x,.13f,z);
                var facing=Quaternion.Euler(0,i==2?85:i*73,0);
                man.SetPositionAndRotation(p,facing*Quaternion.Euler(-90,0,i==2?-6:18*Mathf.Sin(i)));
                fallen.Recline(0,Mathf.Sin(i*2.43f));
                if(fallen.Headgear)fallen.Headgear.gameObject.SetActive(false);
                var shield=man.Find("Shield");
                var debris=p+facing*V.right*1.02f;
                debris.y=z>6?.075f:.113f;
                if(i==2)debris=new V(1.87f,.052f,8.63f);
                shield.SetPositionAndRotation(debris,Quaternion.Euler(-87,i*36,0));
                var shaft=man.Find("Spear");
                shaft.GetChild(0).localPosition=V.zero;
                shaft.SetPositionAndRotation(debris+new V(.36f,.07f,.12f),Quaternion.Euler(89,i*81,0));
            }
            if(Services.Get<StoryService>().State.Flag("ch5_spared_scout").Truthy)
            {
                _witness=Instantiate(Scout.transform.Find("Scout"),Wall.Fyrd);
                _witness.name="Cuthwine";
                _witness.SetPositionAndRotation(new V(1.6f,-4,4.75f),Quaternion.Euler(0,-34,0));
                var scout=_witness.GetComponentInChildren<UlfrPose>();
                var shaft=scout.RankSpear=Instantiate(_pole,_witness,false);
                shaft.name="Spear";
                shaft.localRotation=Quaternion.Euler(8,0,0);
                shaft.localPosition=new V(.28f,1,.2f);
                shaft.GetChild(0).localPosition=V.zero;
                scout.RankLean=9;
                scout.Groom.Find("NoseWrap").gameObject.SetActive(true);
            }
        }

        void RiverView()
        {
            var film=Mission.Runner.Timeline;
            bool opening=film.Playing && film.CutsceneId=="cs_ch05_aftermath_1";
            bool close=film.Playing && film.CutsceneId=="cs_ch05_aftermath_2";
            string line=Mission.Runner.LastLineId;
            bool threat=!opening && (close || line is "ch05_0261" or "ch05_0262" or "ch05_0263" or "ch05_0264");
            string speaker=Mission.Runner.LastSpeaker;
            if(speaker=="cuthwine" && _witness && !_arrived)
            {
                _arrived=true;
                _witness.position=new V(1.6f,0,4.75f);
            }
            if(_arrived)_witness.position=V.MoveTowards(_witness.position,new V(.73f,0,5.96f),Time.deltaTime*1.8f);
            _prisoner.transform.SetPositionAndRotation(Bank+V.forward*1.68f,Quaternion.Euler(-90,0,0));
            _prisoner.Recline(_journey);
            var t=_thegn.transform;
            _thegn.Kneel((speaker=="cuthwine"?14:0)+2*Mathf.Sin(_journey));
            var target=Bank+new V(0,.225f,.18f);
            var grip=_guard.TransformPoint(.26f,1.08f,.22f);
            var raised=_guard.rotation*Quaternion.Euler(14,0,0);
            var aim=threat?Quaternion.FromToRotation(V.up,target-grip):Quaternion.RotateTowards(_pole.rotation,raised,Time.deltaTime*420);
            _pole.SetPositionAndRotation(grip,aim);
            var shaft=_pole.GetChild(0);
            shaft.localPosition=threat?V.up*(V.Distance(target,grip)-1.435f):V.MoveTowards(shaft.localPosition,V.zero,Time.deltaTime);
            var lens=Wall.View;
            V at=Bank+V.up*.22f;
            if(opening)
            {
                int shot=film.ShotIndex;
                lens.position=Bank+(shot==0?new V(1.7f,3.78f,2.3f):shot==1?new V(-3,1.64f,3):new V(-1.6f,2.34f,-2.6f));
                if(shot==2)at=new V(-5,1,-23);
            }
            else if(speaker=="cuthwine" && _witness)
            {
                at=_witness.position+V.up*1.56f;
                lens.position=at+new V(-.57f,-.21f,.85f);
            }
            else if(!close && speaker=="saebald" && !threat)
            {
                at=_guard.position+V.up*1.51f;
                lens.position=at+new V(-1.24f,-.36f,-.18f);
            }
            else if(close || speaker=="beornoth" && !Mission.Runner.WaitingChoice)
            {
                lens.position=Bank+new V(.42f,.42f,-.55f);
                at=t.position+V.up*1.02f;
            }
            else if(!threat && !Mission.Runner.WaitingChoice)
            {
                lens.position=Bank+new V(.53f,.82f,-.48f);
                at+=V.forward*.16f;
            }
            else lens.position=Bank+new V(-.14f,1.57f,-1.04f);
            lens.LookAt(at);Wolf.Settings.Unity.FocusPuller.Aim(at);
        }

        void TakePose(bool active)
        {
            if(active)
            {
                _prisoner=Mission.Player.GetComponentInChildren<UlfrPose>();
                _gear=Mission.Player.GetComponentInChildren<WeaponSwing>();
                _home=_prisoner.transform.localPosition;
                _facing=_prisoner.transform.localRotation;
                _journey=0;
            }
            _gear.enabled=_prisoner.enabled=Brain.enabled=!active;
            _gear.Pivot.gameObject.SetActive(!active);
            _gear.Shield.gameObject.SetActive(!active);
            if(!active)
            {
                _prisoner.transform.SetLocalPositionAndRotation(_home,_facing);
                _prisoner=null;
            }
        }

        void Prisoner(bool riding)
        {
            if(riding==(_prisoner!=null))return;
            if(riding)
            {
                _dressing=Cart.Find("Dressing");
            }
            Team(riding);
            Cart.Find("Fetters").gameObject.SetActive(riding);
            _dressing.gameObject.SetActive(riding);
            TakePose(riding);
            if(!riding)
            {
                _dressing.SetParent(Cart,true);
                _dressing.SetLocalPositionAndRotation(V.zero,Quaternion.identity);
            }
        }

        void LateUpdate()
        {
            if(_praying!=null){ DawnView();return; }
            if(NightCamp.gameObject.activeSelf)ByTheFires();
            if(_road){ RoadView(); return; }
            if(_village || _scout || _jarl || _hymn)
            {
                if(Mission.Runner.WaitingBeat!=null)EndConversation();
                else if(_hymn)Hymn();
                else if(_jarl)CouncilView();
                else if(_village)VillageView();
                else ScoutView();
                return;
            }
            if(_lastMan){ GapView(); return; }
            if(!_prisoner)return;
            _journey+=Time.deltaTime;
            if(_after){ RiverView(); return; }
            March();
            var body=_prisoner.transform;
            body.SetPositionAndRotation(Cart.TransformPoint(0,1.076f,.9f),Cart.rotation*Quaternion.Euler(-90,0,0));
            if(_dressing.parent==Cart)
            {
                _prisoner.Recline(0);
                _dressing.SetParent(body.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Head),true);
            }
            _prisoner.Recline(_journey);
            var film=Mission.Runner.Timeline;
            int shot=film && film.Playing?film.ShotIndex:-1;
            var lens=Wall.View;
            if(shot==1)
            {
                lens.position=Cart.TransformPoint(-.41f,2.21f,1.36f);
                lens.LookAt(new V(-4,1.04f,-19));
                return;
            }
            if(shot==2)
            {
                lens.position=Cart.TransformPoint(-.82f,2.02f,1.92f);
                lens.LookAt(Escort.position+V.up*1.82f);
                return;
            }
            if(shot==4)
            {
                lens.position=Cart.TransformPoint(0,1.27f,-.8f);
                lens.rotation=Quaternion.Euler(-71,12+_journey*.42f,0);
                return;
            }
            bool close=shot==3 || shot<0;
            lens.position=Cart.TransformPoint(close?new V(.47f,1.86f,-.33f):new V(1.24f,3.12f,.36f));
            lens.LookAt(Cart.TransformPoint(close?new V(0,1.13f,-.69f):new V(0,1,0)));
        }

        public void FormUp()
        {
            _held=0;
            _breaking=false;
            Mission.Player.GetComponent<TraversalController>().Locked=true;
            Brain.enabled=false;
            Wall.View.SetPositionAndRotation(new V(.23f,2.44f,-2.23f),Quaternion.Euler(18,0,0));
            Wall.Danes.gameObject.SetActive(true);
            Wall.Fyrd.gameObject.SetActive(true);
            Wall.Fyrd.position=V.forward*1.58f;
        }
        public void Advance(float dt,int beat)
        {
            _held+=dt;
            if(beat<8) return;
            _breaking=true;
            Ravens.localPosition=V.MoveTowards(Ravens.localPosition,new V(3,0,-8),dt*2.4f);
            Ravens.localRotation=Quaternion.RotateTowards(Ravens.localRotation,Quaternion.Euler(0,-17,0),dt*32);
        }
        public string Result(string result)
        {
            Services.Get<StoryService>().Apply(Effects.Parse("set mini.survivedSec = "+Mathf.FloorToInt(_held)));
            return _breaking?"betrayed":result;
        }
        public void StandDown()
        {
            Wall.Danes.gameObject.SetActive(false);
            Wall.Fyrd.gameObject.SetActive(false);
            Mission.Player.GetComponent<TraversalController>().Locked=false;
            Brain.enabled=true;
            At(0,8);
        }
    }
}
