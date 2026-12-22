using Unity.Cinemachine;
using UnityEngine;
using Wolf.Story.Unity;

namespace Wolf.Cinematics
{
    // Haldwick beat 8. The Saga owns choices, timing and travel. This only stages its shots.
    [DefaultExecutionOrder(150)]
    public sealed class HaldwickFall : MonoBehaviour
    {
        public DialogueRunner Runner;
        public CinemachineBrain Brain;
        public GameObject Feast, PlayerVisual, HallCast, Strand;
        public Transform Father, Hrolf, Axe, Jarl, Ship, Torc, Sword;
        Wolf.Player.UlfrPose _father,_hrolf,_jarl;
        public Transform[] Oars;
        public Wolf.Player.UlfrPose[] Rowers;
        public MeshRenderer Sea;
        public Wolf.Player.UlfrPose Porter;
        public Transform Spoils;
        readonly Vector4[] _blades=new Vector4[6];
        MaterialPropertyBlock _wash;
        float _advance, _strike, _fall, _voyage;
        Vector3 _release;
        Quaternion _guard;
        bool _staged;

        bool _opening;
        float _openingFov, _far, _crossing;
        Vector3 _coast;
        Light _rim;
        MaterialPropertyBlock _wake;
        Wolf.Player.UlfrPose _watch;
        Vector3 _watchAt;
        Quaternion _watchFacing;

        AudioSource _surf, _hall, _fire, _lyre, _cues;
        Wolf.Player.UlfrPose _host;
        int _lastShot = -1;
        float _elapsed;
        bool _submerged;

        AudioSource Track(string clip = null)
        {
            var go = new GameObject("Opening " + (clip ?? "effects"));
            go.transform.SetParent(transform,false);
            var source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
            if (clip != null)
            {
                source.clip = Resources.Load<AudioClip>("Haldwick/"+clip);
                source.volume = 0;
                source.loop = true;
            }
            return source;
        }

        static void Mix(AudioSource source,float level)
        {
            if (!source.clip) return;
            if (level>0 && !source.isPlaying) source.Play();
            source.volume = Mathf.MoveTowards(source.volume,level,Time.unscaledDeltaTime*.74f);
            if (level==0 && source.volume==0 && source.isPlaying) source.Stop();
        }

        void Cue(string name,float gain)
        {
            var clip = Resources.Load<AudioClip>("Haldwick/"+name);
            if (clip) _cues.PlayOneShot(clip,gain);
        }

        void Score(int shot,float time,float t)
        {
            if (!_cues)
            {
                _surf=Track("surf");
                _fire=Track("fire");
                _hall=Track("hall");
                _lyre=Track("lyre");
                _cues=Track();
                _host=Feast.transform.Find("Eadwulf")?.GetComponentInChildren<Wolf.Player.UlfrPose>();
            }
            bool configured = Wolf.Core.Services.TryGet(out Wolf.Core.AudioVolumes mix);
            float bed = configured ? mix.Of(Wolf.Settings.Bus.Ambience) : 1;
            _cues.volume = configured ? mix.Of(Wolf.Settings.Bus.Effects) : 1;
            Mix(_surf,bed*(shot<3?.38f:shot<6?.16f:0));
            Mix(_hall,bed*(shot<6?0:shot==6?.92f:.51f));
            Mix(_fire,bed*(shot>=6?.62f:0));
            Mix(_lyre,shot==11?.24f*(configured?mix.Of(Wolf.Settings.Bus.Music):1):0);
            if (_host) _host.Toast = shot==7 && Runner.Timeline.Playing ?
                Mathf.SmoothStep(0,1,t*6)*(1-Mathf.SmoothStep(0,1,(t-.83f)*6)) : 0;
            if (shot!=_lastShot)
            {
                _elapsed=0;
                if (shot==2) Cue("horn",.86f);
                if (_lastShot==7 && shot==8) Cue("cheer",.13f);
                if (_lastShot==11 && shot==7) Cue("cheer",.1f);
                _lastShot=shot;
            }
            if (shot==4 && _elapsed<3.5f && time>=3.5f) Cue("gate",.43f);
            _elapsed=time;
        }

        void OnDisable() => StopScore();

        void StopScore()
        {
            if (_host) _host.Toast=0;
            if (_hound) { _hound.rotation=_dogFacing; _hound=null; }
            if (!_cues) return;
            _surf.Stop(); _hall.Stop(); _fire.Stop(); _lyre.Stop(); _cues.Stop();
            _lastShot=-1;
        }

        void Crossing(int shot,float t)
        {
            if (_wake == null)
            {
                // Stage open water beyond the playable shoreline and its terrain.
                _coast=Strand.transform.position;
                Strand.transform.position=_coast+Vector3.back*500;
                _wake = new MaterialPropertyBlock();
                _rim=new GameObject("Sea moonlight").AddComponent<Light>();
                _rim.transform.SetParent(Ship,false);
                _rim.transform.localPosition=new Vector3(3,5,1);
                _rim.color=new Color(.61f,.78f,1);
                _rim.range=15;
                _rim.intensity=34;
                Ship.Find("Aldric").gameObject.SetActive(false);
                Strand.SetActive(true);
                foreach(var rower in Rowers) rower.enabled=false;
            }
            _crossing += Time.unscaledDeltaTime;
            float crossing = Mathf.Min(_crossing,32);
            Ship.localPosition = new Vector3(0,.12f+.065f*Mathf.Sin(1.65f*crossing),-36+.74f*crossing);
            Ship.localRotation = Quaternion.Euler(.65f*Mathf.Cos(crossing),0,2*Mathf.Sin(crossing));
            Monastery.Row(Ship,Oars,Rowers,crossing,Sea,_wake,_blades);
            bool dipped = _blades[0].z>0 && _blades[0].w==0;
            if (dipped && !_submerged) Cue("oar",.59f);
            _submerged = dipped;
            var centre=Ship.position;
            if (shot==0)
                Frame(centre+new Vector3(15-4*t,2.8f-1.33f*t,7-3*t),centre+Vector3.up*1.62f);
            else if (shot==1)
                Frame(centre+new Vector3(6.8f,.74f+1.17f*t,5.2f-7*t),centre+new Vector3(0,1.15f,2.4f-3.3f*t));
            else
                Frame(centre+new Vector3(2.56f,1.8f,3.8f-1.4f*t),centre+new Vector3(-.4f,1.29f,.9f));
        }

        void GateWatch(int shot,float t)
        {
            if (!_watch)
            {
                _watch=Feast.transform.Find("Cenwulf").GetComponentInChildren<Wolf.Player.UlfrPose>();
                _watchAt=_watch.transform.position;
                _watchFacing=_watch.transform.rotation;
                _watch.Trainer.gameObject.SetActive(false);
                _watch.PupilSword.gameObject.SetActive(false);
            }
            float press=shot==4 ? Mathf.SmoothStep(0,1,(t-.19f)*2) : 1;
            float strain=shot==4 ? Mathf.SmoothStep(0,1,(t-.55f)*7) : 1-Mathf.SmoothStep(0,1,t*2);
            _watch.transform.SetPositionAndRotation(new Vector3(-32.9f,0,-50.35f-.26f*press-.035f*strain),Quaternion.Euler(0,180,0));
            var bolt=new Vector3(-32.9f,1.18f,-51.055f+.3f*(1-press));
            _watch.TestBar(bolt,strain);
            if(shot==4) Frame(new Vector3(-31.18f-.47f*t,1.62f,-49.47f-.47f*t),bolt+Vector3.up*.25f);
            else Frame(new Vector3(-34.44f+.22f*t,1.44f+.23f*t,-50.98f),bolt+new Vector3(0,.21f+.14f*t,.27f));
        }

        Transform _hound;
        Quaternion _dogFacing;
        Wolf.Player.UlfrPose _child;

        void Supper(float t)
        {
            if (!_hound)
            {
                _hound=Feast.transform.Find("Hwita");
                _dogFacing=_hound.rotation;
                _child=Feast.transform.Find("Leofrun").GetComponentInChildren<Wolf.Player.UlfrPose>();
                _hound.rotation=Quaternion.Euler(0,-49,0);
            }
            float offer=Mathf.SmoothStep(0,1,t*2.4f)*(1-Mathf.SmoothStep(0,1,(t-.72f)*3.6f));
            _child.ShareSupper(_hound.position+_hound.forward*.78f+Vector3.up*.51f,offer);
        }

        void ClearInserts()
        {
            if(_wake!=null)
            {
                Destroy(_rim.gameObject);
                Strand.SetActive(false);
                Strand.transform.position=_coast;
                Ship.Find("Aldric").gameObject.SetActive(true);
                _wake=null;
            }
            if(_watch)
            {
                _watch.transform.SetPositionAndRotation(_watchAt,_watchFacing);
                _watch.Trainer.gameObject.SetActive(true);
                _watch.PupilSword.gameObject.SetActive(true);
                _watch=null;
            }
        }

        void OpeningShot()
        {
            var lens=Brain.GetComponent<Camera>();
            if (!_opening)
            {
                _opening=true;
                _openingFov=lens.fieldOfView;
                _far=lens.farClipPlane;
                Brain.enabled=false;
            }
            var film=Runner.Timeline;
            float t=film.Playing ? Mathf.SmoothStep(0,1,film.ShotElapsed/Mathf.Max(.01f,film.ShotDuration)) : 0;
            int shot=Runner.CurrentSequence=="dlg_pro_start" ? Mathf.Clamp(film.ShotIndex,0,10) :
                Runner.LastSpeaker=="godric_scop" ? 11 : Runner.LastSpeaker=="player" ? 10 : 7;
            Score(shot,film.ShotElapsed,t);
            lens.farClipPlane=shot<=2 ? 32 : _far;
            lens.fieldOfView=shot switch { 0=>51-5*t, 1=>46, 2=>48, 6=>56-5*t, 7=>41-3*t, 10=>44-4*t, _=>44 };
            if(shot==9) Supper(t);
            else if(_hound) { _hound.rotation=_dogFacing; _hound=null; }
            if(shot<=2) { Crossing(shot,t); return; }
            if(shot is 4 or 5)
            {
                if(_wake!=null) ClearInserts();
                GateWatch(shot,t);
                return;
            }
            ClearInserts();
            switch(shot)
            {
                case 3: Frame(new Vector3(4.8f-3.2f*t,3.6f-1.93f*t,-34.2f+9.5f*t),new Vector3(0,2.86f-1.06f*t,-19)); break;
                case 6: Frame(new Vector3(.48f,2.36f-.68f*t,-11+5*t),new Vector3(.71f,1.38f,5)); break;
                case 7: Frame(new Vector3(.75f-.54f*t,1.74f+.18f*t,16.32f+.24f*t),new Vector3(0,1.79f,18.3f)); break;
                case 8: Frame(new Vector3(1.36f+.26f*t,1.64f,-.94f),new Vector3(2.6f,1.58f,-.4f)); break;
                case 9: Frame(new Vector3(-3.05f+.33f*t,.83f,13.56f+t*.22f),new Vector3(-2.27f,.67f,15.56f)); break;
                case 11: Frame(new Vector3(3.28f,1.54f,-4.94f),new Vector3(2.4f,1.38f,-6.5f)); break;
                default: Frame(new Vector3(.25f,1.24f,15.14f+.22f*t),PlayerVisual.transform.position+Vector3.up*1.12f); break;
            }
        }

        bool _directing, _leftBower;
        float _sceneTime;
        string _sceneName;
        Wolf.Player.UlfrPose _teacher;
        Transform _uncle;
        Vector3 _uncleHome;
        Quaternion _uncleTurn;
        Wolf.Stealth.HideAndRun _run;
        bool _invasion;
        void Betrayal(bool whisper,bool gate,bool attack,int shot,float t)
        {
            if(whisper || gate)
            {
                if(!_uncle)
                {
                    _uncle=Feast.transform.Find("Osric");
                    _uncleHome=_uncle.position;
                    _uncleTurn=_uncle.rotation;
                }
                if(whisper)
                    _uncle.SetPositionAndRotation(new Vector3(1.72f+.11f*Mathf.Sin(_sceneTime),.25f,18.39f),Quaternion.Euler(0,254,0));
                else
                {
                    float approach=shot==0?t:1;
                    float aside=shot<4?0:shot==4?t:1;
                    _uncle.SetPositionAndRotation(new Vector3(-32.94f+1.38f*aside,0,-49.41f-1.12f*approach),Quaternion.Euler(0,180+67*aside,0));
                    if(shot is 1 or 2 or 3)
                    {
                        float lift=shot==1?0:shot==2?t:1;
                        _uncle.GetComponentInChildren<Wolf.Player.UlfrPose>().TestBar(new Vector3(-32.94f,1.17f+.23f*lift,-51.01f),1-lift);
                    }
                }
            }
            else if(_uncle)
            {
                _uncle.SetPositionAndRotation(_uncleHome,_uncleTurn);
                _uncle=null;
            }
            if((gate && shot>=4) || (attack && Runner.Timeline.CutsceneId=="cs_pro_attack_1"))
            {
                if(!_run) _run=FindAnyObjectByType<Wolf.Stealth.HideAndRun>();
                if(!_run || _run.Running)return;
                _invasion=true;
                for(int i=0;i<_run.Raiders.Length;i++)
                {
                    var raider=_run.Raiders[i];
                    float path=(gate ? shot-4+t : shot+3+t)*3.42f-i*1.14f;
                    bool visible=path>.15f;
                    raider.gameObject.SetActive(visible);
                    if(!visible) continue;
                    var at=new Vector3(-34.55f+path,0,-50-.29f*Mathf.Min(path,8.5f)+(i%2==0?.32f:-.32f));
                    raider.Come(at,at,0);
                    raider.transform.rotation=Quaternion.Euler(0,path<8.5f?106:90,0);
                }
            }
            else if(_invasion)
            {
                if(!_run.Running) foreach(var r in _run.Raiders) r.gameObject.SetActive(false);
                _invasion=false;
            }
        }

        bool EarlyFilm()
        {
            string scene=Runner.CurrentSequence;
            var film=Runner.Timeline;
            bool act=film && film.Playing;
            // The yard narration and stealth encounter share the bedroom sequence.
            if(scene!="dlg_pro_night") _leftBower=false;
            else if(Runner.WaitingBeat=="pro_b05_tracks") _leftBower=true;
            bool night=scene=="dlg_pro_night" && !_leftBower;
            bool lesson=scene=="dlg_pro_scar";
            bool gate=scene=="dlg_pro_postern";
            bool attack=scene=="dlg_pro_attack" && act;
            bool whisper=scene=="dlg_pro_tapestry" && Runner.WaitingBeat==null;
            if(_uncle || _invasion || whisper || gate || attack)
                Betrayal(whisper,gate,attack,act?film.ShotIndex:0,act?film.ShotElapsed/Mathf.Max(.01f,film.ShotDuration):0);
            if(!night && !lesson && !gate && !attack && !whisper)
            {
                if(_directing)
                {
                    _directing=false;
                    Brain.enabled=true;
                    if(scene=="dlg_pro_night")
                        FindAnyObjectByType<Wolf.Player.PlayerCamera>()?.SnapBehind();
                }
                return false;
            }
            if(_sceneName!=scene){_sceneName=scene;_sceneTime=0;}
            _sceneTime+=Time.deltaTime;
            _directing=true;
            Brain.enabled=false;
            float t=act?Mathf.SmoothStep(0,1,film.ShotElapsed/Mathf.Max(.01f,film.ShotDuration)):.5f-.5f*Mathf.Cos(.32f*_sceneTime);
            int shot=act?film.ShotIndex:0;
            if(night)
            {
                if(_sceneTime<3.5f)
                    Frame(new Vector3(17.4f-.3f*t,1.47f,-23.28f),new Vector3(15.44f,.95f,-25.24f));
                else Frame(new Vector3(16.75f-.91f*t,1.22f,-25.72f),new Vector3(12,.9f,-25));
            }
            else if(lesson)
            {
                if(!_teacher) _teacher=Feast.transform.Find("Cenwulf").GetComponentInChildren<Wolf.Player.UlfrPose>();
                var root=_teacher.transform;
                float cut=Mathf.Sin(_sceneTime*3.7f);
                if(!act && Runner.LastLineId is "pro_0066" or "pro_0067" or "pro_0068")
                    _teacher.Wield(_teacher.Trainer,new Vector3(.34f,1.09f+.16f*cut,.29f),Quaternion.Euler(-38+29*cut,13-24*cut,0));
                var focus=act && shot<3 ? _teacher.Trainer.position : root.position+Vector3.up*1.41f;
                Frame(root.TransformPoint(1.21f-.42f*t,act && shot<3?1.26f:1.62f,1.59f+.36f*t),focus);
            }
            else if(whisper)
                Frame(new Vector3(.44f+.78f*t,1.72f,16.4f),new Vector3(Runner.LastSpeaker=="osric"?1.31f:.54f,1.65f,18.3f));
            else if(gate && shot<4)
                Frame(new Vector3(-30.62f-.72f*t,1.72f+.14f*shot,-48.19f-.34f*shot),new Vector3(-33.18f,1.26f,-50.45f));
            else if(gate || film.CutsceneId=="cs_pro_attack_1" && shot<3)
            {
                // Follow the raiders along the lane south of the kennels.
                float x=-34.55f+(gate?shot-4+t:shot+3+t)*3.42f;
                Frame(new Vector3(x+3.65f,1.58f+.22f*shot,-53.48f),new Vector3(x-.76f,1.18f,-50-.29f*Mathf.Min(x+34.55f,8.5f)));
            }
            else
                Frame(new Vector3(-2.64f+3.48f*t,1.9f,-26+2*t),new Vector3(0,1.56f,-20));
            return true;
        }

        Transform _shutter;
        float _doorAngle=12;
        void Awake()
        {
            var rig=FindAnyObjectByType<Wolf.Player.PlayerCamera>();
            if(rig)
            {
                rig.AddRoom(new Vector3(0,2,1),new Vector3(15.3f,6,42.6f));
                rig.AddRoom(new Vector3(16,1.6f,-25),new Vector3(8,3.4f,6));
            }
            var house=GameObject.Find("Haldwick/Yard/Bower").transform;
            var shell=house.Find("Walls");
            var materials=shell.Find("Hewn timbers and reedwork").GetComponentInChildren<MeshRenderer>().sharedMaterials;
            shell.gameObject.SetActive(false);
            var leaf=new GameObject("Solar door ajar").transform;
            leaf.position=new Vector3(5.42f,.02f,21.62f);
            leaf.rotation=Quaternion.Euler(0,17,0);
            for(int i=0;i<6;i++)
                Wolf.World.HallCraft.Wood(leaf,materials[i%2],"Solar oak",new Vector3(0,1.07f,-.1f-i*.2f),new Vector3(.11f,2.14f,.196f),true);
            Wolf.World.HallCraft.Wood(leaf,materials[0],"Oak bolt",new Vector3(.09f,1.07f,-.59f),new Vector3(.12f,.14f,1.14f));
            var room=Wolf.World.HallCraft.Chamber(house,materials[0],materials[1],"Sleeping chamber",house.position,90,7.9f);
            _shutter=new GameObject("Bower hinge").transform;
            _shutter.SetParent(room,false);
            _shutter.localPosition=new Vector3(-.86f,0,-4.08f);
            _shutter.localRotation=Quaternion.Euler(0,_doorAngle,0);
            for(int i=0;i<7;i++)
                Wolf.World.HallCraft.Wood(_shutter,materials[i%2],"Door board",new Vector3(.122f+i*.242f,1.1f,0),new Vector3(.24f,2.2f,.096f),true);
            foreach(float y in new[]{.36f,1.73f})
                Wolf.World.HallCraft.Wood(_shutter,materials[0],"Brace",new Vector3(.85f,y,.066f),new Vector3(1.64f,.124f,.07f));
            Wolf.World.HallCraft.Wood(room,materials[0],"Bedstead",new Vector3(-1.39f,.19f,.23f),new Vector3(1.25f,.38f,2.36f),true);
            Wolf.World.HallCraft.Wood(room,materials[1],"Bolster",new Vector3(-1.39f,.46f,.98f),new Vector3(1.09f,.16f,.48f));
            var mission=GetComponent<Wolf.World.MissionDirector>();
            foreach(var spawn in mission.Spawns)
                if(spawn && spawn.Sequence=="dlg_pro_night") spawn.transform.position=new Vector3(15.5f,.04f,-25);
        }

        void LateUpdate()
        {
            if (AudioListener.pause) return;
            if (Runner.CurrentSequence=="dlg_pro_night" && Runner.WaitingBeat=="pro_b05_tracks")
            {
                _doorAngle=Mathf.MoveTowards(_doorAngle,98,Time.deltaTime*80);
                _shutter.localRotation=Quaternion.Euler(0,_doorAngle,0);
            }
            if (EarlyFilm()) return;
            if (Runner.CurrentSequence is "dlg_pro_start" or "dlg_pro_feast")
            {
                OpeningShot();
                return;
            }
            if (_opening)
            {
                // The dais has less clearance than the orbit radius. Leave Aldric at the hall checkpoint.
                if (Runner.CurrentSequence=="dlg_pro_hall")
                {
                    var mission=GetComponent<Wolf.World.MissionDirector>();
                    foreach(var spawn in mission.Spawns)
                        if(spawn && spawn.Sequence=="dlg_pro_hall")
                        {
                            mission.Warp(spawn.transform.position,spawn.transform.rotation);
                            break;
                        }
                }
                ClearInserts();
                Brain.GetComponent<Camera>().fieldOfView=_openingFov;
                Brain.GetComponent<Camera>().farClipPlane=_far;
                Brain.enabled=true;
                StopScore();
                _opening=false;
            }
            bool carried = Runner.CurrentSequence == "dlg_pro_carried";
            if (!carried && Runner.CurrentSequence != "dlg_pro_table") return;
            if (!_staged)
            {
                _staged = true;
                Brain.enabled = false;
                var lens = Brain.GetComponent<Camera>();
                lens.clearFlags = CameraClearFlags.SolidColor;
                lens.backgroundColor = RenderSettings.fogColor;
                lens.fieldOfView = 49f;
                Feast.SetActive(false);
                PlayerVisual.SetActive(false);
                HallCast.SetActive(true);
                _father=Father.GetComponentInChildren<Wolf.Player.UlfrPose>(true);
                _hrolf=Hrolf.GetComponentInChildren<Wolf.Player.UlfrPose>(true);
                _jarl=Jarl.GetComponentInChildren<Wolf.Player.UlfrPose>(true);
            }

            var timeline = Runner.Timeline;
            string id = timeline.CutsceneId;
            int shot = timeline.Playing ? timeline.ShotIndex : int.MaxValue;
            bool spared = id == "cs_pro_table_2" || carried;
            bool duel = id == "cs_pro_table_1";
            bool struck = spared || (duel && shot >= 3);
            float dt = Time.unscaledDeltaTime;
            if (duel || spared) _advance = Mathf.MoveTowards(_advance, 1, dt / 7);
            if(duel && shot>=2 || spared)_advance=1;
            if(struck)
            {
                _strike=Mathf.SmoothStep(0,1,timeline.ShotElapsed/.42f);
                _fall=Mathf.SmoothStep(0,1,(timeline.ShotElapsed-.3f)/1.83f);
                if(shot>3 || spared)_strike=_fall=1;
            }
            float knee=Mathf.SmoothStep(0,1,_fall*2.8f);
            float pitch=Mathf.SmoothStep(0,1,(_fall-.39f)/.61f);
            Father.localPosition=new Vector3(-.48f,.207f*pitch,15.1f-1.07f*pitch);
            Father.localRotation=Quaternion.Euler(91*pitch,143-153*knee,0);
            if(struck)_father.FallForward(knee,pitch);
            if(knee==0 || _guard==default)
            {
                _father.Wield(Sword,new Vector3(.34f,1.16f,.34f),Quaternion.Euler(-53,41,0));
                _release=Sword.localPosition;
                _guard=Sword.localRotation;
            }
            if(knee>0)
            {
                Sword.localPosition=Vector3.Lerp(_release,new Vector3(-1.26f,.044f,15.17f),knee);
                Sword.localRotation=Quaternion.Slerp(_guard,Quaternion.Euler(0,-29,0),knee);
            }
            float drop=Mathf.SmoothStep(0,1,(_fall-.23f)*1.8f);
            Torc.localPosition=Vector3.Lerp(new Vector3(-.48f,1.52f-.42f*knee,15.1f),new Vector3(-1.14f,.022f,15.58f),drop);
            Torc.localRotation=Quaternion.Euler(15*(1-drop),143+170*drop,68*Mathf.Sin(drop*Mathf.PI));
            Hrolf.gameObject.SetActive(duel || spared);
            Hrolf.localPosition=new Vector3(.45f,0,Mathf.Lerp(5.6f,13.88f,_advance));
            float wind=duel && shot==2?Mathf.SmoothStep(0,1,timeline.ShotElapsed/.87f):struck?1:0;
            bool catchAxe=spared && shot<2;
            bool raise=catchAxe || duel && shot==int.MaxValue && Runner.LastLineId=="pro_0119";
            float hit=raise?0:_strike;
            var wrist=Vector3.Lerp(new Vector3(.39f,.91f,.27f),new Vector3(.31f,1.71f,.27f),wind);
            wrist=Vector3.Lerp(wrist,new Vector3(.23f,1.26f,.61f),hit);
            float lower=raise?0:Mathf.SmoothStep(0,1,_fall);
            wrist=Vector3.Lerp(wrist,new Vector3(.43f,.99f,.27f),lower);
            Axe.gameObject.SetActive(duel || spared);
            if(duel || spared)_hrolf.Wield(Axe,wrist,Quaternion.Euler(Mathf.Lerp(-41-68*wind,2+34*lower,hit),-11+48*lower,0));
            Jarl.gameObject.SetActive(spared);
            if(spared)
            {
                Jarl.localPosition=catchAxe?new Vector3(1.13f,0,14.11f):new Vector3(.57f,0,15.32f);
                Jarl.localRotation=Quaternion.Euler(0,catchAxe?-68:-19,0);
                if(catchAxe)_jarl.CatchWrist(_hrolf.WeaponWrist);
                else if(!carried)_jarl.Kneel(0,-8);
            }
            if (!carried)
            {
                if(catchAxe)Frame(new Vector3(.36f,1.59f,15.85f),new Vector3(.89f,1.68f,14.21f));
                else if(spared)Frame(new Vector3(.09f,.8f,16.74f),new Vector3(.42f,1.08f,15.41f));
                else if(duel && shot<2)Frame(new Vector3(1.3f,.9f,15.7f),Hrolf.position+Vector3.up*1.35f);
                else if(duel && shot==2)Frame(new Vector3(1.03f,1.59f,15.12f),Father.position+Vector3.up*1.47f);
                else if(duel && shot==3)Frame(new Vector3(-2.51f,1.19f,14.4f),new Vector3(0,1.16f-.58f*_fall,14.43f));
                else if(duel && shot==4)Frame(new Vector3(-1.79f,.38f,15.94f),new Vector3(-.85f,.143f,15.56f));
                else if(duel && shot==int.MaxValue)Frame(new Vector3(-.02f,.57f,16.1f),new Vector3(.46f,1.53f,13.91f));
                else Frame(new Vector3(.14f,.63f,16.55f),new Vector3(0,.88f,14.5f));
                return;
            }

            if(shot==0)
            {
                Frame(new Vector3(-1,1.85f,9-timeline.ShotElapsed*.65f),new Vector3(0,1.4f,18));
                Brain.transform.Rotate(0,0,175+3*Mathf.Sin(timeline.ShotElapsed*4));
            }
            else if(shot==1)
                Frame(new Vector3(-1.53f,2.05f,16.86f),new Vector3(-.46f,1.38f,18.93f));
            else if(shot==2)
            {
                var raid=Spoils.parent.parent;
                if(!raid.gameObject.activeSelf)
                {
                    raid.gameObject.SetActive(true);
                    int index=0;
                    foreach(Transform man in raid)
                    {
                        if(man.name!="Fyrdman")continue;
                        var fallen=man.GetComponentInChildren<Wolf.Player.UlfrPose>();
                        fallen.enabled=false;
                        fallen.Recline(0,Mathf.Sin(++index*2.43f));
                        if(fallen.Headgear)fallen.Headgear.gameObject.SetActive(false);
                    }
                }
                float t=timeline.ShotElapsed;
                float u=t/timeline.ShotDuration;
                Spoils.parent.localPosition=Vector3.Lerp(new Vector3(0,0,-26),new Vector3(-4.47f,0,-35.1f),u);
                Spoils.localPosition=new Vector3(0,.86f+.023f*Mathf.Sin(t*9.4f),.43f);
                Porter.LockArms(Spoils.TransformPoint(-.35f,.17f,-.054f),Spoils.TransformPoint(.35f,.17f,-.054f));
                float close=Mathf.SmoothStep(0,1,u);
                Frame(Vector3.Lerp(new Vector3(-6.15f,3.21f,-38),new Vector3(-4.84f,1.73f,-36.78f),close),
                    Vector3.Lerp(new Vector3(0,1.83f,-25),Spoils.position+Vector3.up*.42f,close));
            }
            else if(shot==3)
            {
                float push=Mathf.SmoothStep(0,1,timeline.ShotElapsed/timeline.ShotDuration);
                Frame(new Vector3(-30.85f-push*1.02f,1.21f-.81f*push,-49.69f),
                    Vector3.Lerp(new Vector3(-34.6f,1.27f,-50.52f),new Vector3(-32.97f,.28f,-51.01f),push));
            }
            else
            {
                if(_wash==null)
                {
                    // The playable hills cut across the retreat once the ship reaches open water.
                    Strand.transform.position += Vector3.back*500;
                    Strand.SetActive(true);
                    foreach(var rower in Rowers)rower.enabled=false;
                    _wash=new MaterialPropertyBlock();
                    var fire=Strand.transform.TransformPoint(0,8,16);
                    _wash.SetVector("_HallFire",new Vector4(fire.x,fire.y,fire.z,8));
                }
                _voyage += dt;
                Ship.localPosition = new Vector3(0, .12f + .06f * Mathf.Sin(_voyage * 1.65f), -18 * (1 - Mathf.Exp(-_voyage / 20)));
                Ship.localRotation = Quaternion.Euler(0, 0, 2 * Mathf.Sin(_voyage));
                Monastery.Row(Ship,Oars,Rowers,_voyage,Sea,_wash,_blades);
                if (shot == 4) Frame(Ship.position + new Vector3(8, 3, 9), Ship.position + Vector3.up);
                else Frame(Ship.position + new Vector3(3.85f, 2.1f, -5.3f), Strand.transform.position + new Vector3(0,5.3f,18));
            }
        }

        void Frame(Vector3 eye, Vector3 focus)
        {
            Brain.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(focus - eye));
            Wolf.Settings.Unity.FocusPuller.Aim(focus);
        }
    }
}
