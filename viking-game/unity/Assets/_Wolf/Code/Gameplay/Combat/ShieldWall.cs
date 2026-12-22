using UnityEngine;
using UnityEngine.InputSystem;
using Wolf.Core;
using Wolf.Player;
using Wolf.World;

namespace Wolf.Combat
{
    public sealed class ShieldWall : MonoBehaviour, IObjectivePlay
    {
        public MissionDirector Mission;
        public AshbyRidge Ridge;
        public bool Drill;
        bool Lane=>_goal && _goal.BeatId=="enc_ch08_lane";
        bool Door=>_goal && _goal.BeatId=="enc_ch10_door";
        Vector3 Origin=>Door?new Vector3(0,0,9):Lane?new Vector3(220,0,1052):Vector3.zero;
        public PlayerInputReader Input;
        public Transform Danes, Fyrd, Shield, Spear, View;
        public MeshRenderer Water;
        MaterialPropertyBlock _wash;
        public int Beat { get; private set; }
        public bool Window { get; private set; }
        public int Strength { get; private set; }
        public enum Order { Brace, Lock, Heave, Stab }
        static readonly Order[] Orders = {
            Order.Brace, Order.Lock, Order.Heave, Order.Stab,
            Order.Lock, Order.Brace, Order.Stab, Order.Heave,
            Order.Brace, Order.Heave, Order.Lock, Order.Stab
        };
        public Order Command => Drill && !Door ? (Beat%2==0 ? Order.Brace : Order.Heave) : Orders[Beat%Orders.Length];
        const float ResponseSeconds=1.35f;
        int Count=>Drill?12:Ridge?16:Orders.Length;

        BeatObjective _goal;
        float _time, _push, _lunge, _impact, _lean;
        bool _resolved;
        Vector3 _camera;
        string[] _keys;
        UlfrPose[] _danes,_fyrd;

        bool _montage;
        Quaternion _angle;
        void LateUpdate()
        {
            if (Drill || Ridge || !Mission || !Mission.Runner.Timeline) return;
            var film=Mission.Runner.Timeline;
            if(!film.Playing || film.CutsceneId!="cs_pro_montage_875_1") { ResetView(); return; }
            if(!_montage)
            {
                _camera=View.position; _angle=View.rotation;
                _danes=Danes.GetComponentsInChildren<UlfrPose>(true);
                _fyrd=Fyrd.GetComponentsInChildren<UlfrPose>(true);
                _montage=true;
            }
            float t=film.ShotElapsed;
            float u=Mathf.Clamp01(t/Mathf.Max(.1f,film.ShotDuration));
            float hit=Mathf.Max(0,Mathf.Sin(t*3.2f));
            _impact=hit*hit;
            _lunge=_impact*.89f;
            _lean=.74f;
            Pose(Time.deltaTime);
            int shot=film.ShotIndex;
            Vector3 focus=new Vector3(0,1.14f,.6f);
            Vector3 eye;
            switch(shot%4)
            {
                case 0: eye=new Vector3(-4+7*u,3.6f-1.4f*u,-4.8f); break;
                case 1: eye=new Vector3(5.7f-.8f*u,1.16f+.54f*u,.77f); break;
                case 2: eye=new Vector3(1.6f-3*u,2.45f,3.88f); break;
                default: eye=new Vector3(-4.45f,1.86f,.12f+u); break;
            }
            View.SetPositionAndRotation(eye,Quaternion.LookRotation(focus-eye));
        }

        void ResetView()
        {
            if(!_montage) return;
            _montage=false;
            _impact=_lunge=_lean=0;
            View.SetPositionAndRotation(_camera,_angle);
            Danes.localRotation=Fyrd.localRotation=Quaternion.identity;
        }

        public void Begin(BeatObjective goal)
        {
            ResetView();
            _goal = goal;
            if(Ridge) Ridge.FormUp();
            _camera = View.position;
            _danes=Danes.GetComponentsInChildren<UlfrPose>(true);
            _fyrd=Fyrd.GetComponentsInChildren<UlfrPose>(true);
            _push=_impact=_lean=_lunge=0;
            Strength = Lane && Services.Get<StoryService>().State.Flag("a2_levy_enforced").Truthy?7:5;
            if(Door)
            {
                var state=Services.Get<StoryService>().State;
                if(state.Flag("a2_case_strength").Int>=2)Strength+=2;
                if(state.Flag("a2_waldric_spared").Truthy)Strength++;
            }
            Beat = 0;
            string Keys(string action)
            {
                var a = Input.Actions.FindAction("Gameplay/" + action, true);
                return a.GetBindingDisplayString(InputBinding.MaskByGroup("Keyboard&Mouse")) + " / " +
                       a.GetBindingDisplayString(InputBinding.MaskByGroup("Gamepad"));
            }
            _keys = new[] { "Brace! Hold " + Keys("Block"), "Lock shields! Press " + Keys("Interact"),
                            "Heave! Press " + Keys("Kick"), "Stab low! Press " + Keys("Attack") };
            if (Drill)
            {
                _keys[0]="Scyldas! "+_keys[0];
                _keys[2]="Stæpe! "+_keys[2];
                Danes.position=Origin;
                Fyrd.position=Origin+Vector3.forward*1.58f;
                Danes.gameObject.SetActive(true);
                Fyrd.gameObject.SetActive(true);
                _camera=Origin+new Vector3(0,3.6f,-4.2f);
                View.SetPositionAndRotation(_camera,Quaternion.Euler(29,0,0));
            }
            Prepare();
        }

        void Prepare()
        {
            _resolved = Window = false;
            _time = 2.2f - .35f * (Beat / 4);
            string task=Ridge && Beat>=8?"Hold the gap":"Hold the ford";
            _goal.Objective = $"{task}    {Beat + 1} / {Count}     Line strength {Strength} / 5";
            if(Drill) _goal.Objective=$"Fyrd drill    {Beat+1} / {Count}    {_keys[(int)Command]}";
            if(Door)_goal.Objective=$"Hall door   {Beat+1}/{Count}   Strength {Strength}   {_keys[(int)Command]}";
            if(Lane)_goal.Objective=$"Brueford   {Beat+1}/{Count}   Strength {Strength}   {_keys[(int)Command]}";
            string cue=Ridge && Beat==8?"Hrolf’s men are falling back!":"Get ready";
            Note(cue+" — "+_keys[(int)Command]);
        }

        static void Note(string text) => Services.Events.Raise(new ObjectiveNote(text));

        void Update()
        {
            if (_goal == null || Services.Get<GameModeService>().Current != GameMode.ShieldWall) return;
            float dt = Time.deltaTime;
            if (dt <= 0) return;
            if(Ridge) Ridge.Advance(dt,Beat);
            _time -= dt;
            if (_resolved)
            {
                if (_time <= 0)
                {
                    if (Strength == 0 || Beat == Count - 1)
                    {
                        var outcome=Strength==0?"lose":"win";
                        if(Ridge) outcome=Ridge.Result(outcome);
                        Mission.FinishObjective(this,outcome);
                        return;
                    }
                    Beat++;
                    Prepare();
                }
            }
            else
            {
                if (!Window && _time <= 0)
                {
                    Window = true;
                    _time = ResponseSeconds;
                    Note("NOW — " + _keys[(int)Command]);
                }
                if (Window)
                {
                    bool hit = Command switch {
                        Order.Brace => Input.BlockHeld, Order.Lock => Input.InteractPressed,
                        Order.Heave => Input.KickPressed, _ => Input.AttackPressed
                    };
                    if (hit || _time <= 0) Resolve(hit);
                }
            }
            _goal.Progress=Window?_time/ResponseSeconds:0;
            Pose(dt);
        }

        void Resolve(bool hit)
        {
            Window = false;
            _resolved = true;
            _time = 1.1f;
            _impact = 1;
            _lean = hit ? 1 : -1;
            if (hit)
            {
                if (Command == Order.Stab) _lunge = 1;
                _push += Command == Order.Heave ? .45f : .08f;
                Note(Command == Order.Stab ? "Under the rim!" : Command == Order.Heave ? "They give ground!" : "The line holds!");
            }
            else
            {
                if (Drill && !Lane && !Door) { Note("Stay in line. Follow the next call."); return; }
                Strength--;
                _push -= .35f;
                Note(Strength == 0 ? "The line buckles!" : $"Driven back!    Line strength {Strength} / 5");
            }
        }

        void Pose(float dt)
        {
            _impact = Mathf.MoveTowards(_impact, 0, dt * 2);
            _lunge = Mathf.MoveTowards(_lunge, 0, dt * 1.6f);
            float z = Mathf.Lerp(Danes.position.z-Origin.z, (Lane?Beat*3.45f:0)+_push, dt * 5);
            Danes.position = Origin+Vector3.forward * z;
            float surge = Window ? .35f : .18f * _impact;
            float lean = _lean * _impact;
            Danes.localRotation = Quaternion.Euler(lean * 6, 0, 0);
            Fyrd.localRotation = Quaternion.Euler(Window ? -5 : lean * 8, 0, 0);
            Fyrd.position = Vector3.Lerp(Fyrd.position, Origin+Vector3.forward * (z + 1.58f - surge), dt * 8);
            View.position = _camera + new Vector3(0, -.065f * _impact, z);
            float raised = Input.BlockHeld || (Command == Order.Lock && lean > 0) ? 1 : 0;
            if (Window) raised = .65f + .35f * Mathf.Cos(_time * 10);
            Dress(_danes,true);
            Dress(_fyrd,false);

            if (!Drill) Wash(_impact);

            void Dress(UlfrPose[] line,bool allied)
            {
                foreach(var fighter in line)
                {
                    var pole=fighter.RankSpear;
                    var board=fighter.RankShield;
                    int slot=Mathf.RoundToInt(pole.parent.localPosition.x/.84f);
                    float phase=slot*2.38f+(allied?0:1.7f);
                    float breath=Mathf.Sin(Time.time*3.6f+phase);
                    bool leaving=Ridge && allied && slot>0 && Beat>=8;
                    bool strike=allied ? slot==0 || (slot+Beat)%3==0 : Window && (slot+Beat)%3==0;
                    float attack=leaving || !strike ? 0 : allied?_lunge:1;
                    float guard=leaving?0:allied?raised:Window?.2f:.7f;
                    float drive=leaving?0:allied?lean:-lean;
                    float ready=14+6*Mathf.Sin(phase)+3*breath;
                    float thrust=Mathf.SmoothStep(0,1,attack*2);
                    float grip=.974f+.024f*breath-.094f*thrust;
                    pole.localRotation=Quaternion.Slerp(pole.localRotation,
                        Quaternion.Euler(Mathf.Lerp(ready,104,thrust),0,0),1-Mathf.Exp(-22*dt));
                    pole.localPosition=Vector3.Lerp(pole.localPosition,
                        new Vector3(.282f,grip,.158f+.19f*thrust),1-Mathf.Exp(-18*dt));
                    // Slide the shaft back through the grip as it levels against the opposing shields.
                    float reach=Vector3.Dot(pole.up,pole.parent.forward);
                    float gap=Mathf.Abs(Fyrd.position.z-Danes.position.z);
                    float room=gap-.52f-pole.localPosition.z;
                    float slide=Mathf.Clamp(1.435f-room/Mathf.Max(.01f,reach),0,.94f);
                    pole.GetChild(0).localPosition=Vector3.down*slide;
                    board.localPosition=Vector3.Lerp(board.localPosition,
                        new Vector3(-.139f,1.02f+.204f*guard+.031f*breath+.108f*thrust,
                            .426f+.074f*drive+.026f*Mathf.Sin(phase)),1-Mathf.Exp(-14*dt));
                    board.localRotation=Quaternion.Euler(-6*guard,8+5*breath,3*breath);
                    fighter.RankLean=leaving?0:6+5*drive+6*thrust+1.6f*breath;
                }
            }
        }

        internal void Wash(float impact)
        {
            _wash??=new MaterialPropertyBlock();
            // The ravens turn independently, taking the right end of the line with them.
            _wash.SetVector("_Ford",new Vector4(Danes.position.z,Fyrd.position.z,Ridge?7:3,impact));
            if(Ridge)
            {
                var wing=Ridge.Ravens;
                _wash.SetVector("_Wing",new Vector4(wing.position.x,wing.position.z,wing.right.x,wing.right.z));
            }
            Water.SetPropertyBlock(_wash);
        }

        public void End()
        {
            _goal.Progress=0;
            _goal = null;
            if (Drill) { Danes.gameObject.SetActive(false); Fyrd.gameObject.SetActive(false); return; }
            Water.SetPropertyBlock(null);
            if(Ridge) { Ridge.StandDown(); return; }
            if (Strength == 0) View.Rotate(18, 0, -13);
            else Fyrd.position += Vector3.forward * 1.2f;
        }
    }
}
