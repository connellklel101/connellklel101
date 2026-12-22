using UnityEngine;
using Wolf.Combat;
using Wolf.Core;
using Wolf.Player;
using Wolf.Story;

namespace Wolf.World
{
    [DefaultExecutionOrder(145)]
    public sealed class Yule : MonoBehaviour, IObjectivePlay
    {
        public MissionDirector Mission;
        public PlayerInputReader Input;
        public Transform Horse, Saddle, Eydis, Jarl, Knife, Aim, Knot;
        public Transform[] Legs, Staves;
        public Mesh HorseMesh;
        public Material[] HorseMaterials;
        public GameObject Guests, DuelCrowd, Hammer;
        public Light Sun;
        public UlfrPose Ulfr;
        public PlayerCamera Rig;
        BeatObjective _beat;
        TraversalController _walk;
        WeaponSwing _gear;
        System.IDisposable _sequences;
        float _stride, _flight, _aimTime;
        int _throws, _hits, _rune;
        Vector3 _impact, _release;
        float _landed;
        bool _armed, _wide;
        static readonly string[] Runes = { "Thurs (thorn)", "Raido (road)", "Othala (home)" };

        internal static Mesh BindHorse(Transform Horse,Transform[] Legs,Mesh HorseMesh,Material[] HorseMaterials)
        {
            // Bind on the main thread. Unity 7 asserts when loading a scene-authored skin asynchronously.
            var skin=Horse.gameObject.AddComponent<SkinnedMeshRenderer>();
            skin.rootBone=Horse;
            var bones=new Transform[13];
            bones[12]=Horse;
            for(int i=0;i<4;i++)
            {
                bool front=i>=2;
                bones[i]=Legs[i];
                var knee=bones[i+4]=new GameObject(front?"Knee":"Hock").transform;
                var ankle=bones[i+8]=new GameObject("Fetlock").transform;
                knee.SetParent(Legs[i],false);
                ankle.SetParent(knee,false);
                float x=i%2==0?-.21f:.21f;
                knee.position=Horse.TransformPoint(x,front?.56f:.437f,front?.535f:-.67f);
                ankle.position=Horse.TransformPoint(x,.155f,front?.53f:-.666f);
            }
            skin.bones=bones;
            var _skinMesh=Instantiate(HorseMesh);
            var vertices=_skinMesh.vertices;
            var weights=new BoneWeight[vertices.Length];
            for(int i=0;i<vertices.Length;i++)
            {
                var v=vertices[i];
                int leg=(v.z<0?0:2)+(v.x<0?0:1);
                // Blend across one joint at a time so two-bone skinning also preserves the hooves.
                int a=leg,b=12;
                float t;
                if(v.y<.26f)
                {
                    b=leg+4;
                    a=leg+8;
                    t=Mathf.InverseLerp(.24f,.09f,v.y);
                }
                else if(v.y<.68f)
                {
                    b=leg;
                    a=leg+4;
                    t=Mathf.InverseLerp(.12f,-.12f,v.y-(leg<2?.437f:.56f));
                }
                // The belly stays whole down the middle.
                else t=Mathf.InverseLerp(1.17f,.68f,v.y)*Mathf.Clamp01((Mathf.Abs(v.z)-.19f)*6)*Mathf.Clamp01(Mathf.Abs(v.x)*11);
                float weight=Mathf.SmoothStep(0,1,t);
                if(weight<.5f){ (a,b)=(b,a); weight=1-weight; }
                weights[i]=new BoneWeight {boneIndex0=a,weight0=weight,boneIndex1=b,weight1=1-weight};
            }
            _skinMesh.bindposes=System.Array.ConvertAll(bones,bone=>bone.worldToLocalMatrix*Horse.localToWorldMatrix);
            _skinMesh.boneWeights=weights;
            skin.sharedMesh=_skinMesh;
            skin.sharedMaterials=HorseMaterials;
            return _skinMesh;
        }

        internal static void Stride(Transform[] legs,float phase,float amount,bool trot)
        {
            // The walk lands one hoof at a time. At a trot the diagonal pairs move together.
            for(int i=0;i<4;i++)
            {
                bool front=i>=2;
                var leg=legs[i];
                var knee=leg.GetChild(0);
                var ankle=knee.GetChild(0);
                float t=phase+(i%2)*Mathf.PI+(front?(trot?Mathf.PI:Mathf.PI*.5f):0);
                float swing=Mathf.Max(0,-Mathf.Cos(t));
                float lift=swing*swing*amount;
                float flex=(front?1:-1)*(trot?48:29)*lift;
                float reach=(trot?31:14)*Mathf.Sin(t)*amount;
                float upper=reach-flex*(front?.49f:.38f);
                leg.localRotation=Quaternion.Euler(upper,0,0);
                knee.localRotation=Quaternion.Euler(flex,0,0);
                ankle.localRotation=Quaternion.Euler(14*lift-upper-flex,0,0);
                // Pin the sole during stance, including when the reins are released.
                var p=leg.localPosition;
                p.y+=.155f+lift*(trot?.19f:.105f)-leg.parent.InverseTransformPoint(ankle.position).y;
                leg.localPosition=p;
            }
        }

        void Awake()
        {
            _skinMesh=BindHorse(Horse,Legs,HorseMesh,HorseMaterials);
            foreach(Transform guest in Guests.transform)
            {
                if(guest.name!="Guest")continue;
                // Each board has two guests, one metre either side of its centre.
                float z=guest.localPosition.z;
                float board=7*Mathf.Round(z/7);
                var pose=guest.GetComponentInChildren<UlfrPose>(true);
                pose.TableSide=Mathf.Sign(Vector3.Dot(pose.transform.right,Guests.transform.forward)*(board-z));
                pose.TablePhase=board*1.31f+guest.localPosition.x;
            }
            _walk = Input.GetComponent<TraversalController>();
            _gear = Input.GetComponent<WeaponSwing>();
            Furnish();
            _sequences = Services.Events.Subscribe<SequenceStarted>(Stage);
        }

        Mesh _skinMesh;

        void OnDestroy()
        {
            _sequences?.Dispose();
            if(_skinMesh) Destroy(_skinMesh);
        }

        bool _seated, _peace;
        float _toastTime;
        Transform _seat;

        void Furnish()
        {
            var hall=Guests.transform.parent;
            if(Rig) Rig.AddRoom(hall.TransformPoint(0,2,22),new Vector3(12.4f,6,46));
            _seat=hall.Find("High seat");
            if(!_seat) return;
            var oak=hall.Find("JarlTable").GetComponentInChildren<MeshRenderer>().sharedMaterial;
            var trim=hall.Find("Seat back").GetComponent<MeshRenderer>().sharedMaterial;
            foreach(var centre in new[]{new Vector3(0,.51f,42.19f),new Vector3(2,.51f,39)})
            {
                float facing=centre.x==0?-1:1;
                HallCraft.Wood(hall,oak,"Throne cushion",centre,new Vector3(.88f,.13f,.7f));
                foreach(int side in new[]{-1,1})
                {
                    Vector3 edge=centre+Vector3.right*side*.413f;
                    HallCraft.Wood(hall,oak,"Arm rest",edge+Vector3.up*.28f,new Vector3(.099f,.095f,.76f));
                    HallCraft.Wood(hall,oak,"Leg",edge+new Vector3(0,-.09f,.28f*facing),new Vector3(.093f,.76f,.09f));
                    HallCraft.Wood(hall,oak,"Upright",edge+new Vector3(0,.45f,-.36f*facing),new Vector3(.111f,1.87f,.112f));
                    HallCraft.Wood(hall,trim,"Finial",edge+new Vector3(0,1.39f,-.36f*facing),Vector3.one*.138f).localRotation=Quaternion.Euler(0,0,45);
                }
                for(int i=-2;i<=2;i++)
                    HallCraft.Wood(hall,oak,"Seat stave",centre+new Vector3(i*.148f,.49f,-.38f*facing),
                        new Vector3(.142f,1.28f-.093f*Mathf.Abs(i),.086f));
            }
            foreach(var spawn in Mission.Spawns)
                if(spawn && spawn.Sequence=="dlg_ch01_toast") spawn.transform.position=new Vector3(2,.04f,39);
        }

        Unity.Cinemachine.CinemachineBrain _filmCamera;
        bool _ridingIn;
        void LateUpdate()
        {
            var film=Mission.Runner.Timeline;
            bool intro=film && film.Playing && film.CutsceneId=="cs_ch01_start_1";
            if (intro || _seated)
            {
                if(!_filmCamera)
                {
                    _filmCamera=Camera.main.GetComponent<Unity.Cinemachine.CinemachineBrain>();
                    _filmCamera.enabled=false;
                }
                float t=film.ShotElapsed;
                float u=Mathf.SmoothStep(0,1,t/Mathf.Max(.01f,film.ShotDuration));
                var lens=_filmCamera.transform;
                if(intro)
                {
                    if(!_ridingIn)
                    {
                        _ridingIn=true;
                        Horse.gameObject.SetActive(true);
                        Ulfr.enabled=_gear.enabled=false;
                        _gear.Pivot.gameObject.SetActive(false);
                        _gear.Shield.gameObject.SetActive(false);
                    }
                    int i=film.ShotIndex;
                    _stride+=Time.deltaTime*6;
                    Horse.position=Input.transform.position+Vector3.forward*(Mathf.Min(i,9)+u-10)*1.7f;
                    Stride(Legs,_stride,.72f,true);
                    Ulfr.transform.position=Saddle.position+Vector3.up*(.034f*Mathf.Cos(_stride*2));
                    Ulfr.Ride(Horse,.11f*Mathf.Sin(_stride*.33f));
                    Vector3 eye=i switch
                    {
                        0 => new Vector3(3.4f-4.6f*u,7.4f-2.6f*u,-45+15*u),
                        1 => new Vector3(-2.9f+1.6f*u,3.3f+1.9f*u,-33+7*u),
                        2 => new Vector3(-5+6*u,3.2f,-20+7*u),
                        3 => new Vector3(5-4*u,1.62f,-12+6*u),
                        4 or 8 => new Vector3(-1.15f+u,2.1f,4+6*u),
                        5 => Horse.position+new Vector3(2.7f,1.4f,10-4*u),
                        6 => Horse.position+new Vector3(1.8f-u,2.55f,2.5f),
                        7 => Horse.position+new Vector3(-2.1f+.25f*u,2.52f,1.6f-u),
                        _ => Horse.position+new Vector3(-2+3*u,2.6f,-4.7f)
                    };
                    lens.position=eye;
                    var at=i<4?new Vector3(0,2.5f,0):i==4||i==8?new Vector3(0,1.5f,36):Saddle.position+Vector3.up*.58f;
                    lens.LookAt(at);
                    Settings.Unity.FocusPuller.Aim(at);
                    return;
                }
                lens.position=new Vector3(3.87f+.17f*Mathf.Sin(_toastTime*.36f),1.69f+.16f*u,40.74f+.33f*u);
                lens.LookAt(new Vector3(1,1.26f,40.49f));
            }
            else if (_filmCamera)
            {
                _filmCamera.enabled=true;
                _filmCamera=null;
                if(_ridingIn)
                {
                    _ridingIn=false;
                    Horse.position=Input.transform.position;
                    Ulfr.transform.position=Saddle.position;
                }
            }
            if (!_peace) return;
            _gear.enabled=false;
            if (_gear.Pivot) _gear.Pivot.gameObject.SetActive(false);
            if (_gear.Shield) _gear.Shield.gameObject.SetActive(false);
            if (!_seated) return;
            _toastTime+=Time.deltaTime;
            float glance=Mathf.Sin(_toastTime*.81f);
            var root=Ulfr.transform;
            Ulfr.Sit(-.38f+.13f*glance,root.TransformPoint(-.27f,.87f,.52f),
                root.TransformPoint(.25f,.86f+.04f*glance,.53f),-10+2*glance);
        }

        void Stage(in SequenceStarted e)
        {
            bool quiet=e.Id.StartsWith("dlg_ch01_hall") || e.Id=="dlg_ch01_toast" || e.Id=="dlg_ch01_insult" || e.Id=="dlg_ch01_fireside";
            if(_seated && e.Id=="dlg_ch01_insult")
                Mission.Warp(new Vector3(2,.04f,38.05f),Quaternion.Euler(0,-28,0));
            if (_peace && !quiet)
            {
                _gear.Pivot.gameObject.SetActive(true);
                _gear.Shield.gameObject.SetActive(true);
            }
            if(quiet || _peace) _gear.enabled=!quiet;
            _peace=quiet;
            Ulfr.OnRoad=quiet;
            _seated=e.Id=="dlg_ch01_toast";
            if(_seat) _seat.GetComponent<BoxCollider>().enabled=!_seated;
            if (_seated) _toastTime=0;
            switch (e.Id)
            {
                case "dlg_ch01_hall_entry":
                case "dlg_ch01_hall":
                    Eydis.position = new Vector3(-3,0,10);
                    break;
                case "dlg_ch01_toast":
                    Hammer.SetActive(true);
                    Eydis.position = new Vector3(-2,0,39);
                    break;
                case "dlg_ch01_night":
                case "dlg_ch01_weapon":
                case "dlg_ch01_vigil":
                    Hammer.SetActive(false);
                    Guests.SetActive(false);
                    Eydis.position = new Vector3(-21,0,6);
                    Sun.intensity = .15f;
                    RenderSettings.fogColor = new Color(.12f,.16f,.29f);
                    RenderSettings.ambientLight = new Color(.19f,.24f,.38f);
                    break;
                case "dlg_ch01_cloak":
                case "dlg_ch01_holmgang":
                    Guests.SetActive(false);
                    DuelCrowd.SetActive(true);
                    Eydis.position = new Vector3(36,0,-26);
                    Sun.intensity = 1.35f;
                    RenderSettings.fogColor = new Color(.8f,.66f,.61f);
                    RenderSettings.ambientLight = new Color(.43f,.48f,.58f);
                    break;
                case "dlg_ch01_fireside":
                case "dlg_ch01_winter":
                    Guests.SetActive(false);
                    DuelCrowd.SetActive(false);
                    Jarl.position = new Vector3(1,0,14);
                    Eydis.position = new Vector3(-21,0,6);
                    Sun.intensity = .24f;
                    break;
            }
        }

        static void Note(string text) => Services.Events.Raise(new ObjectiveNote(text));

        public void Begin(BeatObjective objective)
        {
            _beat = objective;
            switch (objective.BeatId)
            {
                case "ch01_ride":
                    _walk.Locked = true;
                    Horse.gameObject.SetActive(true);
                    Ulfr.enabled = _gear.enabled = false;
                    _gear.Pivot.gameObject.SetActive(false);
                    _gear.Shield.gameObject.SetActive(false);
                    Mission.CameraTarget.ShoulderHeight = 2.35f;
                    break;
                case "ch01_feast":
                    var state = Services.Get<StoryService>().State;
                    int visits = 0;
                    for (int i=0; i<5; i++)
                        if (state.Flag(objective.Targets[i].HideIfFlag).Truthy) visits++;
                    var hrolf = objective.Targets[5];
                    hrolf.Live = visits >= 2;
                    bool greeted = state.Flag(hrolf.HideIfFlag).Truthy;
                    objective.Targets[6].Live = visits >= 4 && greeted;
                    objective.Objective = visits >= 4 && greeted ? "Take your place at the high table for the toast."
                        : visits >= 2 && !greeted ? "Greet Hrolf at his table."
                        : $"Make the rounds at Yule.    {visits} / 4 conversations";
                    objective.Marker = visits >= 4 && greeted ? objective.Targets[6].PromptAt
                        : visits >= 2 && !greeted ? hrolf.PromptAt : null;
                    break;
                case "enc_ch01_knives":
                    _walk.Locked = true;
                    Eydis.position = new Vector3(-4.4f,0,12);
                    Rig.enabled = false;
                    Rig.Orbit.HorizontalAxis.Value = 0;
                    Rig.Orbit.VerticalAxis.Value = Rig.Orbit.VerticalAxis.Center;
                    Mission.CameraTarget.ShoulderHeight = 1.95f;
                    Mission.Warp(Knot.position - new Vector3(0,Knot.position.y,4.5f),Quaternion.identity);
                    Aim.gameObject.SetActive(true);
                    _gear.enabled=false;
                    _gear.Pivot.gameObject.SetActive(false);
                    _gear.Shield.gameObject.SetActive(false);
                    Ulfr.HeldKnife=Instantiate(Knife,Knife.parent);
                    Ulfr.HeldKnife.gameObject.SetActive(true);
                    Ulfr.ThrowTime=0;
                    _throws = _hits = 0;
                    _wide = _armed = false;
                    _flight = _aimTime = 0;
                    Note("Hold {Attack} to aim. Release over the knot. Three hits win.");
                    break;
                case "ch01_staves":
                    MarkStaves(0);
                    Note("The thorn guards the road. The road leads home.");
                    break;
            }
        }

        void Update()
        {
            if (_beat == null || !Input.Live || Time.deltaTime <= 0) return;
            switch (_beat.BeatId)
            {
                case "ch01_ride":
                    float speed = Mathf.Max(0,Input.Move.y)*6;
                    Mission.Motor.Move(Vector3.forward * speed,Time.deltaTime);
                    _stride += speed * Time.deltaTime * 2;
                    Horse.position = Input.transform.position;
                    Stride(Legs,_stride,Mathf.Clamp01(speed),true);
                    Ulfr.transform.position = Saddle.position + Vector3.up*(.035f*Mathf.Cos(_stride*2));
                    Ulfr.Ride(Horse,0);
                    break;
                case "enc_ch01_knives": Throw(); break;
                case "ch01_staves": ReadRunes(); break;
            }
        }

        const float FlightTime=.4f, BladeReach=.18f;
        void Throw()
        {
            if (_flight > 0)
            {
                _flight = Mathf.Max(0,_flight-Time.deltaTime);
                Ulfr.ThrowTime=FlightTime-_flight;
                if (Ulfr.ThrowTime<.08f)
                {
                    Knife.SetPositionAndRotation(Ulfr.HeldKnife.position,Ulfr.HeldKnife.rotation);
                    return;
                }
                float t = 1-_flight/(FlightTime-.08f);
                Knife.position = Vector3.Lerp(_release,_impact-Vector3.forward*BladeReach,t)
                    + Vector3.up*(1.5f*t*(1-t));
                Knife.rotation = Quaternion.Euler(720*t,0,0);
                if (_flight > 0) return;
                bool hit = Vector3.Distance(_impact,Knot.position) < .23f;
                if (hit) _hits++;
                _throws++;
                _landed=Time.time;
                Note(hit ? "A clean hit!" : "Wide of the knot.");
                return;
            }
            if (_throws==5 && _wide)
            {
                // Glance off the left edge, then slide between the trestles.
                float age=Time.time-_landed;
                float fall=Mathf.Clamp01(age/.635f);
                float slide=Mathf.Clamp01((age-.635f)/.52f);
                var floor=new Vector3(-4.04f,.04f,14.82f);
                var at=Vector3.Lerp(_impact-Vector3.forward*BladeReach,floor,fall);
                at.y=Mathf.Lerp(_impact.y,floor.y,fall*fall);
                at+=new Vector3(-.55f,0,-.48f)*slide*(2-slide);
                float bounce=Mathf.Clamp01((age-.635f)/.19f);
                at.y+=.175f*bounce*(1-bounce);
                Knife.SetPositionAndRotation(at,Quaternion.Euler(180*fall,120*fall+27*slide,90*fall));
                if (slide>=1) Mission.FinishObjective(this,"yield");
                return;
            }
            if (_throws<5 && Input.AttackPressed)
            {
                _armed=true;
                if (_throws>0) Ulfr.ThrowTime=-.2f;
                Ulfr.HeldKnife.gameObject.SetActive(true);
                Knife.gameObject.SetActive(false);
                Aim.gameObject.SetActive(true);
            }
            if (Knife.gameObject.activeSelf)
            {
                // Let the grip quiver around the buried tip.
                float age=Time.time-_landed;
                float tilt=6*Mathf.Sin(52*age)*Mathf.Exp(-10*age);
                Knife.rotation=Quaternion.Euler(tilt,0,0);
                Knife.position=_impact-Knife.forward*BladeReach;
                if (_throws==5)
                {
                    if (age>=.32f) Mission.FinishObjective(this,_hits>=3?"win":"lose");
                    return;
                }
            }
            _beat.Objective = $"Knives   {_hits} hits in {_throws} throws. Hold and release {{Attack}}." +
                (_throws == 4 ? " {Interact} to throw wide on purpose." : "");
            _wide = _throws == 4 && Input.InteractPressed;
            if (!_wide && !(_armed && Input.AttackReleased))
            {
                if (_armed)
                {
                    _aimTime += Time.deltaTime;
                    Ulfr.ThrowTime=Mathf.MoveTowards(Ulfr.ThrowTime,0,Time.deltaTime);
                }
                Aim.position = Knot.position + new Vector3(.69f*Mathf.Cos(_aimTime*2.6f),.1f*Mathf.Sin(_aimTime*5.2f),-.05f);
                return;
            }
            _armed = false;
            // Score the displayed point on the board, independent of the cursor's depth.
            _impact = _wide ? Knot.position+Vector3.left*.87f : Aim.position;
            _impact.z=Knot.position.z;
            Ulfr.HeldKnife.gameObject.SetActive(false);
            Ulfr.ThrowTime=0;
            _release=Input.transform.position+new Vector3(.28f,1.54f,.77f);
            _flight = FlightTime;
            Aim.gameObject.SetActive(false);
            Knife.SetPositionAndRotation(Ulfr.HeldKnife.position,Ulfr.HeldKnife.rotation);
            Knife.gameObject.SetActive(true);
        }

        void MarkStaves(int count)
        {
            _rune=count;
            var lit=new MaterialPropertyBlock();
            lit.SetColor("_BaseColor",new Color(3f,2f,.8f));
            lit.SetColor("_EmissionColor",new Color(2.45f,1.17f,.26f));
            for(int i=0;i<Staves.Length;i++)
                foreach(Transform t in Staves[i])
                    if(t.name=="Rune") t.GetComponent<MeshRenderer>().SetPropertyBlock(i<count?lit:null);
        }

        void ReadRunes()
        {
            int near = -1;
            for (int i=0;i<Staves.Length;i++)
                if ((Input.transform.position-Staves[i].position).sqrMagnitude < 5) near = i;
            _beat.Objective = $"Read the staves in order.   {_rune} / 3   Thorn, road, home." +
                (near >= 0 ? "   {Interact} " + Runes[near] : "");
            if (near < 0 || !Input.InteractPressed) return;
            if (near != _rune)
            {
                MarkStaves(0);
                Note("Start again with the thorn.");
                return;
            }
            Note(Runes[_rune]);
            MarkStaves(_rune+1);
            if (_rune == 3)
            {
                Services.Get<StoryService>().Apply(Effects.Parse("set ch1_read_staves"));
                Mission.FinishObjective(this);
            }
        }

        public void End()
        {
            if (_beat.BeatId == "ch01_ride")
            {
                Ulfr.transform.localPosition = Vector3.zero;
                Ulfr.enabled = _gear.enabled = true;
                _gear.Pivot.gameObject.SetActive(true);
                Horse.position = new Vector3(3,0,-8);
                Stride(Legs,0,0,true);
                Mission.CameraTarget.ShoulderHeight = 1.55f;
            }
            if (_beat.BeatId == "enc_ch01_knives")
            {
                Destroy(Ulfr.HeldKnife.gameObject);
                Ulfr.HeldKnife=null;
                _gear.enabled=!_peace;
                _gear.Pivot.gameObject.SetActive(!_peace);
                Aim.gameObject.SetActive(false);
                Knife.gameObject.SetActive(false);
                Mission.CameraTarget.ShoulderHeight = 1.55f;
                Rig.enabled = true;
            }
            _walk.Locked = false;
            _beat = null;
        }
    }
}
