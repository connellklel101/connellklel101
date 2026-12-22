using UnityEngine;
using Wolf.Core;
using Wolf.Settings;

namespace Wolf.Combat
{
    /// <summary>
    /// Plays a fighter's combat sounds from its own events and state changes: swings, dodges, what each blow it takes
    /// came to, a shattered shield and its fall. Every Combatant gets one (RequireComponent).
    /// </summary>
    public sealed class CombatSounds : MonoBehaviour
    {
        public CombatSoundSet Set;
        Combatant _self;
        AudioSource _source;
        ActionState _last;
        float _landsIn;

        void Awake()
        {
            if (Set == null) Set = Resources.Load<CombatSoundSet>("CombatSoundSet");
            _self = GetComponent<Combatant>();
            _source = gameObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.spatialBlend = 1f;
            _source.rolloffMode = AudioRolloffMode.Linear;
            _source.minDistance = 2f;
            _source.maxDistance = 40f;
        }

        void OnEnable()
        {
            _self.Hit += OnHit;
            _self.ShieldShattered += OnShattered;
        }

        void OnDisable()
        {
            _self.Hit -= OnHit;
            _self.ShieldShattered -= OnShattered;
        }

        void LateUpdate()
        {
            var now = _self.State;
            if (_landsIn > 0 && (_landsIn -= Time.deltaTime) <= 0) World.Fx.Kick(transform.position - transform.forward * .4f, Vector3.zero, 2.6f);
            if (now != _last) Show(now);
            if (now == _last || Set == null) { _last = now; return; }
            if (now == ActionState.Active && _self.CurrentAttack != null)
            {
                var k = _self.CurrentAttack.Kind;
                Play(k == AttackKind.Light || k == AttackKind.Bash ? Set.SwingLight : k == AttackKind.Kick ? null : Set.SwingHeavy);
            }
            else if (now == ActionState.Dodging) Play(Set.Dodge);
            else if (now == ActionState.Dead) Play(Set.BodyFall);
            _last = now;
        }

        void Show(ActionState now)
        {
            var a = _self.CurrentAttack;
            if (now == ActionState.Active && a != null && !a.Shove && (a.Heavy || _self.CurrentIsRiposte)) BladeTrail.Follow(_self);
            else if (now == ActionState.Dodging) World.Fx.Kick(transform.position, Vector3.zero, 1.3f);
            else if (now == ActionState.Dead || now == ActionState.KnockedDown) _landsIn = .5f;
        }

        void OnHit(Combatant attacker, HitResult r)
        {
            if (Set == null) return;
            bool kick = attacker != null && attacker.CurrentAttack != null && attacker.CurrentAttack.Kind == AttackKind.Kick;
            switch (r.Outcome)
            {
                case HitOutcome.Hit: Play(kick ? Set.Kick : Set.FleshHit); break;
                case HitOutcome.Parried:
                    var ring = Resources.Load<AudioClip>("Haldwick/steel");
                    Play(ring ? ring : Set.Parry);
                    break;
                case HitOutcome.Blocked:
                case HitOutcome.Hooked:
                case HitOutcome.GuardBroken: Play(kick ? Set.Kick : _self.HasShield ? Set.ShieldBlock : Set.Clash); break;
            }
        }

        void OnShattered() => Play(Set != null ? Set.ShieldBreak : null);

        void Play(AudioClip clip)
        {
            if (clip == null) return;
            float bus = Services.TryGet(out AudioVolumes v) ? v.Of(Bus.Effects) : 1f;
            _source.pitch = 1f + Random.Range(-Set.PitchJitter, Set.PitchJitter);
            _source.PlayOneShot(clip, bus);
        }
    }
}
