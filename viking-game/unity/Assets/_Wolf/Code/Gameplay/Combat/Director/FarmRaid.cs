using UnityEngine;
using Wolf.Core;
using Wolf.World;
using Wolf.Player;

namespace Wolf.Combat
{
    // The two fights have separate Saga checkpoints so a yard retry keeps the field cleared.
    public sealed class FarmRaid : MonoBehaviour, IObjectivePlay
    {
        public bool Coast;
        public MissionDirector Mission;
        public CombatDirector Fight;
        public EncounterDef Field, Yard;
        public GameObject Gate, Asgeir, Boy, Slinger, Stone;
        public Transform FieldStart, YardStart, LeftWing, RightWing;
        const int SlingerId = int.MinValue;
        float _swing;
        EncounterDef _wave;
        float _retry, _shot;
        int _remaining;
        Vector3 _aim;

        System.IDisposable _sequence;
        void OnDestroy() => _sequence?.Dispose();

        void Awake()
        {
            Fight.Ended += Result;
            _sequence = Services.Events.Subscribe<SequenceStarted>(OnSequence);
        }

        void OnSequence(in SequenceStarted e)
        {
            if(Coast)
            {
                Gate.SetActive(e.Id=="dlg_ch02_landing" || e.Id=="dlg_ch02_close");
                return;
            }
            bool byre = e.Id == "dlg_pro_woodpile";
            Boy.SetActive(byre);
            if (byre)
            {
                Gate.SetActive(false);
                Fight.Player.GetComponent<TraversalController>().Locked = true;
                Fight.Player.GetComponent<PlayerCombat>().enabled = false;
            }
        }

        bool Broken => !Coast && Services.Get<StoryService>().State.Flags.ContainsKey("pro_wall_broke");

        public void Begin(BeatObjective objective)
        {
            _wave = objective.BeatId == Field.Id ? Field : Yard;
            Gate.SetActive(true);
            Asgeir.SetActive(_wave == Field && !Broken);
            Slinger.SetActive(_wave == Yard);
            StartWave();
        }

        void StartWave()
        {
            Transform start = _wave == Yard ? YardStart : FieldStart;
            Mission.Warp(start.position - (_wave == Field && Broken ? Vector3.forward * 7 : Vector3.zero), start.rotation);
            _remaining = -1;
            Fight.Begin(_wave);
            _shot = 4;
            Note(_wave == Yard ? "Slinger on the roof. Dodge when he casts!" :
                "Kick to break a guard. Block and attack together to bash.");
        }

        static void Note(string message) => Services.Events.Raise(new ObjectiveNote(message));

        void Result(string result)
        {
            if (result == "win") Mission.FinishObjective(this);
            if (result == "lose")
            {
                _retry = 2;
                Stone.SetActive(false);
                Note("Ulfr fell. Regrouping for another attempt.");
            }
        }

        void LateUpdate()
        {
            float target=Gate.activeSelf?0:1;
            if(_swing==target)return;
            _swing=Mathf.MoveTowards(_swing,target,Time.deltaTime/.88f);
            float angle=Mathf.SmoothStep(0,91,_swing);
            LeftWing.localRotation=Quaternion.Euler(0,-angle,0);
            RightWing.localRotation=Quaternion.Euler(0,angle,0);
        }

        void Update()
        {
            if (_wave == null || Time.deltaTime <= 0) return;
            if (_retry > 0)
            {
                if ((_retry -= Time.deltaTime) > 0) return;
                foreach (var foe in Fight.Enemies)
                    if (foe != null) Destroy(foe.gameObject);
                Fight.Player.Revive(1);
                StartWave();
                return;
            }
            if (!Fight.IsRunning) return;
            int remaining = 0;
            foreach (var enemy in Fight.Enemies)
                if (enemy != null && !enemy.Out) remaining++;
            if (_remaining != remaining)
            {
                _remaining = remaining;
                string place = Coast ? (_wave==Field?"The landing":"The cloister") : (_wave==Field?"Barley field":"Longhouse yard");
                Mission.Current.Objective = $"{place}    Defenders {_remaining}";
            }
            if (_wave != Yard) return;

            // Aim once at release. A step sideways during the flight is enough to evade the stone.
            _shot -= Time.deltaTime;
            var player = Fight.Player.transform;
            var origin = Slinger.transform.position + Vector3.up * 1.5f;
            if (_shot <= 1 && !Stone.activeSelf)
            {
                if (!Fight.Tokens.Request(SlingerId)) { _shot = 1; return; }
                _aim = player.position + Vector3.up;
                Stone.SetActive(true);
                Note("Sling! Move or raise your shield.");
            }
            if (!Stone.activeSelf) return;
            float t = Mathf.Clamp01(1 - _shot);
            Stone.transform.position = Vector3.Lerp(origin, _aim, t) + Vector3.up * (4.9f*t*(1-t));
            if (_shot > 0) return;
            Stone.SetActive(false);
            Fight.Tokens.Release(SlingerId);
            _shot = 5;
            if ((player.position + Vector3.up - _aim).sqrMagnitude > .55f) return;
            Vector3 direction = origin - player.position;
            direction.y = 0;
            Fight.Player.TakeHit(new AttackSnapshot { Weapon = WeaponKind.Unarmed, Zone = HitZone.Body,
                AngleFromFront = Vector3.SignedAngle(player.forward, direction, Vector3.up) }, null);
        }

        public void End()
        {
            Fight.Tokens?.Release(SlingerId);
            _wave = null;
            Gate.SetActive(false);
            Stone.SetActive(false);
            Slinger.SetActive(false);
            Fight.Player.GetComponent<LockOnService>().Drop();
            Fight.Player.CureWound(Wound.Bleeding);
        }
    }
}
