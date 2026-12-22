using UnityEngine;
using Wolf.Core;
using Wolf.Player;
using Wolf.World;

namespace Wolf.Combat
{
    /// <summary>Spring 871. Sigtrygg teaches the guard, then alternates slow cuts and overheads.</summary>
    [DefaultExecutionOrder(20)]
    public sealed class SwordLesson : MonoBehaviour, IObjectivePlay
    {
        public MissionDirector Mission;
        public Combatant Ulfr, Sigtrygg;
        public GameObject Gate;
        public int PupilTouches { get; private set; }
        public int JarlTouches { get; private set; }
        public int Goal { get; private set; }
        public bool Court;
        public bool Fighting { get; private set; }

        BeatObjective _objective;
        LocomotionMotor _teacher;
        PlayerCombat _controls;
        int _line, _cut;
        float _wait, _break;
        bool _walking;

        Renderer steel,wood;

        public void ArmForBattle(bool on)
        {
            var weapon=Ulfr.GetComponent<WeaponSwing>();
            // Keep the steel visible at the belt once a battle ends. Training uses the wooden blade.
            weapon.Blade=steel;
            steel.enabled=true;
            wood.enabled=false;
            var grip=weapon.Pivot.Find("Grip");
            if(grip)grip.gameObject.SetActive(true);
            Ulfr.Practice=!on;
            _controls.enabled=_controls.LockOn.enabled=weapon.enabled=on;
            weapon.Pivot.gameObject.SetActive(true);
            if(weapon.Shield)weapon.Shield.gameObject.SetActive(on);
        }

        void Awake()
        {
            _teacher = Sigtrygg.GetComponent<LocomotionMotor>();
            _controls = Ulfr.GetComponent<PlayerCombat>();
            if (!Court) Ulfr.GetComponent<WeaponSwing>().ShieldOffset = Vector3.down * .16f;
            // Only the visible model changes. The original sweep and attack cues still use the same pivot.
            var trainer = Resources.Load<GameObject>("Waster").GetComponent<MeshRenderer>();
            foreach (var fighter in new[] { Ulfr, Sigtrygg })
            {
                var weapon = fighter.GetComponent<WeaponSwing>();
                if(fighter==Ulfr)steel=weapon.Blade;
                weapon.Blade.enabled = false;
                var grip = weapon.Pivot.Find("Grip");
                if (grip) grip.gameObject.SetActive(false);
                weapon.Blade = Instantiate(trainer, weapon.Pivot, false);
                if(fighter==Ulfr)wood=weapon.Blade;
                float reach = weapon.Pivot.Find("Tip").localPosition.z;
                weapon.Blade.transform.localScale = new Vector3(1, 1, reach / .8f);
            }
            Equip(false);
        }

        void Equip(bool on)
        {
            if(on)
            {
                var gear=Ulfr.GetComponent<WeaponSwing>();
                gear.Blade=wood;
                wood.enabled=true;
                steel.enabled=false;
                var grip=gear.Pivot.Find("Grip");
                if(grip)grip.gameObject.SetActive(false);
            }
            _controls.enabled = on;
            _controls.LockOn.enabled = on;
            foreach (var fighter in new[] { Ulfr, Sigtrygg })
            {
                var weapon = fighter.GetComponent<WeaponSwing>();
                weapon.enabled = on;
                if (weapon.Pivot != null) weapon.Pivot.gameObject.SetActive(on);
                if (weapon.Shield != null) weapon.Shield.gameObject.SetActive(on);
            }
        }

        public void Begin(BeatObjective objective)
        {
            _objective = objective;
            _walking = objective.BeatId == "pro_b09_walk";
            if (_walking) return;
            Fighting = true;
            Gate.SetActive(true);
            Equip(true);
            Goal = Court ? 3 : Ulfr.Difficulty == Difficulty.Skald ? 2 : Ulfr.Difficulty == Difficulty.Valhalla ? 5 : 3;
            Sigtrygg.Light.Windup = 1.05f;
            Sigtrygg.Heavy.Windup = 1.45f;
            Sigtrygg.Light.Recovery = Sigtrygg.Heavy.Recovery = 1.15f;
            Sigtrygg.AimAt = Ulfr.transform;
            Ulfr.Hit += OnBlade;
            Sigtrygg.Hit += OnBlade;
            Services.Events.Raise(new EncounterStarted(objective.BeatId, "combat"));
            ResetBout();
            if (Court) { _controls.Traversal.Locked = false; return; }
            _cut = -3;
            _controls.Traversal.Locked = true;
            _wait = .55f;
            Note("Watch his sword.");
        }

        void ResetBout()
        {
            PupilTouches = JarlTouches = _cut = 0;
            _wait = 1.6f;
            _break = 0;
            Ulfr.Revive(1);
            if (_controls.Input != null && _controls.Input.BlockHeld) Ulfr.BlockDown(false);
            Sigtrygg.Revive(1);
            Mission.Warp(new Vector3(0, .04f, -2), Quaternion.identity);
            _teacher.Teleport(new Vector3(0, .04f, 1), Quaternion.Euler(0, 180, 0));
            _controls.LockOn.Lock(Sigtrygg);
            Score();
            Note("Block the cut, then tap Attack to counter.");
        }

        static void Note(string text) => Services.Events.Raise(new ObjectiveNote(text));

        void Score() => _objective.Objective = $"First to {Goal} clean touches     {(Court ? Services.Get<StoryService>().State.PlayerName : "Ulfr")}  {PupilTouches}    ·    {(Court ? "Beornoth" : "Sigtrygg")}  {JarlTouches}";

        void OnBlade(Combatant attacker, HitResult hit)
        {
            if (_cut < 0 || _break > 0 || attacker == null || attacker.CurrentAttack == null || attacker.CurrentAttack.Shove) return;
            if (hit.Outcome != HitOutcome.Hit)
            {
                if (attacker == Sigtrygg && (hit.Outcome == HitOutcome.Blocked || hit.Outcome == HitOutcome.Parried))
                    Note("Now! Tap Attack to counter.");
                return;
            }
            if (attacker == Ulfr) PupilTouches++;
            else JarlTouches++;
            Score();
            _break = 1.35f;
            Note(PupilTouches == Goal ? "Through his guard!" : JarlTouches == Goal ? (Court ? "His bout." : "His bout. Take guard and try again.")
                : attacker == Ulfr ? "Your touch." : "His touch. Watch his shoulder.");
        }

        void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0) return;
            if (_walking) { Walk(dt); return; }
            if (!Fighting) return;
            if (_break > 0)
            {
                _break -= dt;
                if (_break > 0) return;
                if (PupilTouches == Goal) { Mission.FinishObjective(this); return; }
                if (JarlTouches == Goal) { if (Court) Mission.FinishObjective(this, "lose"); else ResetBout(); return; }
                _wait = 1.25f;
            }
            if (!Sigtrygg.CanAct) return;
            if (_cut < -1)
            {
                if ((_wait -= dt) > 0) return;
                if (_cut == -3) { Sigtrygg.RequestLight(); Note("Side cut. Watch his shoulder."); }
                else { Sigtrygg.RequestHeavy(); Note("Overhead. Watch the blade rise."); }
                _cut++;
                _wait = .4f;
                return;
            }
            if (_cut == -1)
            {
                _cut = 0;
                _controls.Traversal.Locked = false;
                Note("Block (RMB / LB), then attack (LMB / RB).");
                _wait = 2f;
            }
            Vector3 delta = Ulfr.transform.position - Sigtrygg.transform.position;
            delta.y = 0;
            if (delta.sqrMagnitude > .01f) Sigtrygg.transform.rotation = Quaternion.LookRotation(delta);
            Sigtrygg.BlockDown(false);
            _teacher.Move(delta.normalized * Mathf.Clamp((delta.magnitude - 1.02f) / dt, -1, 2.7f), dt);
            if ((_wait -= dt) > 0 || delta.magnitude > 1.16f) return;
            Sigtrygg.BlockUp();
            bool heavy = _cut++ % 2 != 0;
            if (heavy) Sigtrygg.RequestHeavy(); else Sigtrygg.RequestLight();
            Note(heavy ? "Overhead. Raise your shield!" : "Side cut. Block now!");
            _wait = 1.1f;
        }

        Unity.Cinemachine.CinemachineBrain _arrival;
        Transform _pupilVisual;
        Vector3 _pupilRest;
        void LateUpdate()
        {
            if(Court || !Mission || !Mission.Runner.Timeline) return;
            var film=Mission.Runner.Timeline;
            if(!film.Playing || film.CutsceneId!="cs_pro_montage_871_1")
            {
                if(_arrival) { _arrival.enabled=true; _arrival=null; if(_pupilVisual)_pupilVisual.localPosition=_pupilRest; }
                return;
            }
            if(!_arrival)
            {
                _arrival=Camera.main.GetComponent<Unity.Cinemachine.CinemachineBrain>();
                _arrival.enabled=false;
                _pupilVisual=Ulfr.GetComponentInChildren<UlfrPose>().transform;
                _pupilRest=_pupilVisual.localPosition;
            }
            float u=Mathf.SmoothStep(0,1,film.ShotElapsed/Mathf.Max(.01f,film.ShotDuration));
            var boy=Ulfr.transform;
            var pair=(boy.position+Sigtrygg.transform.position)*.5f;
            Vector3 focus,eye;
            int i=film.ShotIndex;
            if (_pupilVisual!=boy)
                _pupilVisual.localPosition=_pupilRest+Vector3.forward*(i==5?(u-1)*2.1f:0);
            if(i==0 || i==4)
            {
                eye=i==0 ? new Vector3(5-9*u,6+3*u,-39+20*u) : new Vector3(-5+6*u,2.25f,-23+12*u);
                focus=new Vector3(0,2,4);
            }
            else
            {
                focus=i==1?boy.position+Vector3.up*1.15f:pair+Vector3.up*1.17f;
                eye=i switch
                {
                    1 => boy.position+new Vector3(-1.55f+.88f*u,1.38f,1.59f),
                    2 => pair+new Vector3(2.4f,1.4f+.55f*u,1.2f-2*u),
                    3 => pair+new Vector3(-3.1f+.66f*u,1.66f,-1.11f),
                    _ => pair+new Vector3(1.5f-2.6f*u,2.69f-u,-5.42f)
                };
            }
            _arrival.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(focus-eye));
        }

        void Walk(float dt)
        {
            float z = Ulfr.transform.position.z;
            float lead = Mathf.Min(-3, z + 3.5f);
            _teacher.Move(Vector3.forward * Mathf.Clamp((lead - Sigtrygg.transform.position.z) / dt, 0, 6), dt);
            if (z < -165 + 29 * _line || _line >= 6) return;
            switch (_line++)
            {
                case 0: Note(Services.Get<StoryService>().State.Flags.ContainsKey("name_said")
                    ? "Sigtrygg — Keep up, little Saxon." : "Sigtrygg — Keep up, wolf-eyes."); break;
                case 1: Note("Sigtrygg — The hearth burns low. Eldr. Fire."); break;
                case 2: Note("Ulfr — Eldr. I know that one."); break;
                case 3: Note("Sigtrygg — And that round thing on the wall? Skjöldr."); break;
                case 4: Note("Ulfr — Shield. You want me to carry yours again?"); break;
                case 5: Note("Sigtrygg — Today you carry your own."); break;
            }
        }

        public void End()
        {
            if (!Ulfr || !Sigtrygg || !Mission || !gameObject.scene.isLoaded) return;
            if (_walking)
            {
                _walking = false;
                Mission.Warp(new Vector3(0, .04f, -3), Quaternion.identity);
                _teacher.Teleport(Vector3.zero, Quaternion.Euler(0, 180, 0));
                return;
            }
            Fighting = false;
            Ulfr.Hit -= OnBlade;
            Sigtrygg.Hit -= OnBlade;
            if (!Court && PupilTouches != Goal) return;
            if (Court) Gate.SetActive(false);
            Ulfr.Revive(1);
            Sigtrygg.Revive(1);
            Services.Events.Raise(new EncounterEnded(_objective.BeatId, "combat", PupilTouches == Goal ? "win" : "lose"));
            Equip(false);
            Mission.Warp(new Vector3(-1, .04f, 5), Quaternion.identity);
            _teacher.Teleport(new Vector3(.6f, .04f, 6), Quaternion.Euler(0, 240, 0));
        }
    }
}
