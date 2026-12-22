using UnityEngine;
using Wolf.Core;
using Wolf.Player;
using Wolf.Story;
using Wolf.World;

namespace Wolf.Combat
{
    public sealed class BjarkiDuel : MonoBehaviour, IObjectivePlay
    {
        public MissionDirector Mission;
        public CombatDirector Fight;
        public Transform Cloak, AxeHead;
        public GameObject[] Shields;
        Combatant _ulfr, _bjarki;
        LocomotionMotor _motor;
        PlayerCombat _controls;
        BeatObjective _objective;
        int _blow, _sets, _warnings;
        bool _edge, _angry, _call, _calm;
        float _wait, _held, _exchange;
        string _result;
        int _display = -1;

        public void Begin(BeatObjective objective)
        {
            _objective = objective;
            var state = Services.Get<StoryService>().State;
            _angry = state.Flag("ch1_answer_goat").Truthy;
            _call = state.Flag("ch1_told_eydis_afraid").Truthy;
            _calm = state.Flag("ch1_answer_ignored").Truthy;
            _ulfr = Fight.Player;
            _controls = _ulfr.GetComponent<PlayerCombat>();
            _controls.enabled = _controls.LockOn.enabled = true;
            _controls.GetComponent<TraversalController>().SetCrouch(false);

            var w = state.Weapon == "sword" ? WeaponKind.Sword :
                state.Weapon == "dane_axe" ? WeaponKind.DaneAxe : WeaponKind.BeardedAxe;
            _ulfr.Weapon = w;
            _ulfr.Light = AttackDef.DefaultLight(w);
            _ulfr.Heavy = AttackDef.DefaultHeavy(w);
            _ulfr.Unblockable = AttackDef.DefaultUnblockable(w);
            _ulfr.Revive(1);
            _ulfr.SpareShields = w == WeaponKind.DaneAxe ? 0 : 2;
            _ulfr.HasShield = w != WeaponKind.DaneAxe;
            var swing = _ulfr.GetComponent<WeaponSwing>();
            float reach = AttackDef.ReachOf(w);
            _ulfr.GetComponent<HitDetector>().Tip.localPosition = Vector3.forward*(reach-.48f);
            swing.Blade.transform.localScale = new Vector3(.05f,.065f,reach-.6f);
            AxeHead.gameObject.SetActive(w != WeaponKind.Sword);
            Fight.Ended += Finished;
            Fight.Begin(Fight.Encounter);
            var brain = Fight.Enemies[0];
            brain.StandDown(true);
            brain.enabled = false; // Bjarki stays on the cloak instead of circling at four metres.
            _bjarki = brain.Self;
            _bjarki.SpareShields = 2;
            _bjarki.AimAt = _ulfr.transform;
            _bjarki.Light.Windup = _angry ? .32f : .4f;
            _bjarki.Heavy.Windup = _angry ? .71f : .84f;
            _motor = brain.GetComponent<LocomotionMotor>();
            _controls.LockOn.Lock(_bjarki);
            _ulfr.ShieldShattered += Exchange;
            _bjarki.ShieldShattered += Exchange;
            _wait = 2.6f;
            Note("First blood. Land a heavy body blow or riposte. Stay on the cloak.");
        }

        void Exchange()
        {
            _exchange = Combatant.ShieldSwapSeconds;
            Note("Shields! Stand back.");
        }

        void Note(string text)
        {
            if (_ulfr.Difficulty != Difficulty.Valhalla) Services.Events.Raise(new ObjectiveNote(text));
        }

        void Finished(string result) => _result = result;

        static int Count(Combatant c) => c.SpareShields + (c.ShieldUp ? 1 : 0);

        void Update()
        {
            if (_objective == null) return;
            if (_result != null)
            {
                Mission.FinishObjective(this, _result);
                return;
            }
            float dt = Time.deltaTime;
            if (dt <= 0 || !_controls.Input.Live) return;
            _held = _controls.Input.InteractHeld ? _held + dt : 0;
            if (_held >= 2) { Fight.Yield(); return; }
            int status = Count(_ulfr)*1000 + Count(_bjarki)*100 + Mathf.FloorToInt(_held*10);
            if (status != _display)
            {
                _display = status;
                for (int i=0;i<Shields.Length;i++) Shields[i].SetActive(i%2 < (i<2 ? _ulfr : _bjarki).SpareShields);
                if (_ulfr.Difficulty != Difficulty.Valhalla)
                    _objective.Objective = _held > 0 ? $"Yielding   {_held:0.0} / 2 s" :
                        $"Shields   Ulfr {Count(_ulfr)}    Bjarki {Count(_bjarki)}     Hold {{Interact}} 2 s to yield.";
            }
            var pos = _ulfr.transform.position - Cloak.position;
            float edge = Mathf.Max(Mathf.Abs(pos.x), Mathf.Abs(pos.z));
            if (edge > 1.72f)
            {
                Services.Get<StoryService>().Apply(Effects.Parse(_warnings >= 2 ? "army -5" : "kin -5; army -5"));
                Fight.End("lose");
                return;
            }
            if (!_edge && edge > 1.35f)
            {
                _edge = true;
                if (++_warnings == 2) Services.Get<StoryService>().Apply(Effects.Parse("kin -5"));
                Note("Heel on the fringe! Step in.");
            }
            if (edge < 1.18f) _edge = false;
            if (_exchange > 0) { _exchange -= dt; return; }
            if (!_bjarki.CanAct) return;
            Vector3 delta = _ulfr.transform.position - _bjarki.transform.position;
            delta.y = 0;
            if (delta.sqrMagnitude < .001f) return;
            _bjarki.transform.rotation = Quaternion.LookRotation(delta);
            var target = _ulfr.transform.position - delta.normalized*1.03f - Cloak.position;
            target = new Vector3(Mathf.Clamp(target.x,-1.25f,1.25f),0,Mathf.Clamp(target.z,-1.25f,1.25f));
            var step = Cloak.position + target - _bjarki.transform.position;
            step.y = 0;
            _motor.Move(Vector3.ClampMagnitude(step/dt,2.35f),dt);
            if ((_wait -= dt) > 0 || delta.magnitude > 1.24f)
            {
                if (_blow == 0 && (_calm || _sets == 0) && _wait > .5f) _bjarki.BlockDown(false);
                else _bjarki.BlockUp();
                return;
            }
            _bjarki.BlockUp();
            _blow++;
            bool shove = _blow == 1 && _bjarki.ShieldUp && _ulfr.Difficulty != Difficulty.Skald && (_sets == 0 || _calm);
            if (shove) _bjarki.RequestBash();
            else if (_blow == 3 || !_bjarki.ShieldUp) _bjarki.RequestHeavy();
            else _bjarki.RequestLight();
            _wait = .17f;
            if (_blow == 3)
            {
                if (_call) Note("Eydis — Three! Strike after the axe falls.");
                _blow = 0;
                _sets++;
                _wait = _ulfr.Difficulty == Difficulty.Skald ? 2 : _angry ? 1.5f : 1.2f;
            }
        }

        public void End()
        {
            Fight.Ended -= Finished;
            _ulfr.ShieldShattered -= Exchange;
            _bjarki.ShieldShattered -= Exchange;
            _controls.enabled = _controls.LockOn.enabled = false;
            _ulfr.Revive(1);
            _bjarki.CancelAttack();
            _bjarki.BlockUp();
            if (_result == "win") _bjarki.GetComponent<Wolf.AI.EnemyBrain>().Visual.localPosition = Vector3.down*.48f;
            _objective = null;
        }
    }
}
