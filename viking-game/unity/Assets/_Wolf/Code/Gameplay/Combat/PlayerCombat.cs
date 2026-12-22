using System;
using UnityEngine;
using Wolf.Core;
using Wolf.Player;

namespace Wolf.Combat
{
    /// <summary>
    /// Drives the player's <see cref="Combatant"/> from the Gameplay input (combat 1.1): a tap of Attack is light,
    /// holding it 0.35 s (or HeavyAttack) is heavy, Block held guards (a fresh tap parries), Block + Attack bashes,
    /// Dodge steps the way the stick points (back without it), Kick kicks. Locks the TraversalController while an
    /// action owns the body, slows it while Winded, and pushes Combat mode for each encounter.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public sealed class PlayerCombat : MonoBehaviour
    {
        public Combatant Self;
        public PlayerInputReader Input;
        public TraversalController Traversal;
        public LockOnService LockOn;
        [Tooltip("Directions are relative to this (the main camera if empty).")] public Transform View;
        public float HeavyHoldSeconds = 0.35f;

        float _attackHeld;
        bool _attackPending, _blocking, _popPending;
        int _encounters;
        IDisposable _onStart, _onEnd;

        void Awake()
        {
            if (Self == null) Self = GetComponent<Combatant>();
            if (Input == null) Input = GetComponent<PlayerInputReader>();
            if (Traversal == null) Traversal = GetComponent<TraversalController>();
            if (LockOn == null) LockOn = GetComponent<LockOnService>();
            if (Self != null) Self.Team = Team.Player;
        }

        void OnEnable()
        {
            _onStart = Services.Events.Subscribe<EncounterStarted>(OnEncounterStarted);
            _onEnd = Services.Events.Subscribe<EncounterEnded>(OnEncounterEnded);
        }

        void OnDisable()
        {
            _onStart?.Dispose();
            _onEnd?.Dispose();
            _onStart = _onEnd = null;
            if (Traversal != null) { Traversal.CombatLocked = Traversal.KeepFacing = false; Traversal.CombatSpeed = 1f; }
        }

        void OnEncounterStarted(in EncounterStarted e)
        {
            if (_encounters++ == 0 && Services.TryGet(out GameModeService modes)) modes.Push(GameMode.Combat);
        }

        void OnEncounterEnded(in EncounterEnded e)
        {
            if (_encounters == 0 || --_encounters > 0) return;
            _popPending = true;
            TryPopCombat();
        }

        /// <summary>Pops Combat once it is on top again (a dialogue pushed over a fight pops first).</summary>
        void TryPopCombat()
        {
            if (!_popPending || !Services.TryGet(out GameModeService modes)) return;
            if (modes.Current == GameMode.Combat) { modes.Pop(GameMode.Combat); _popPending = false; }
            else if (!modes.Has(GameMode.Combat)) _popPending = false; // someone reset the stack
        }

        void Update()
        {
            if (_popPending) TryPopCombat();
            if (Self == null) return;
            if (Input != null && !Self.IsDead) ReadInput();
            if (Traversal != null)
            {
                Traversal.CombatLocked = Self.OwnsBody;
                Traversal.CombatSpeed = Self.SpeedScale;
                Traversal.KeepFacing = Self.Guarding;
            }
        }

        void ReadInput()
        {
            if (!Input.Live) _attackPending = false; // the map went off (dialogue, a cutscene): a held press is dropped, not swung
            var target = LockOn != null ? LockOn.Target : null;
            Self.AimAt = target != null ? target.transform : null;

            bool block = Input.BlockHeld;
            if (block != _blocking)
            {
                _blocking = block;
                if (block) Self.BlockDown(); else Self.BlockUp();
            }

            bool simple=Wolf.Core.Services.TryGet(out Wolf.Core.SettingsService cfg) && cfg.Current.Gameplay.SimpleCombat;
            if (simple && Input.Live && !block && Input.AttackHeld && Self.CanAct && !Self.RiposteOpen)
            {
                _attackPending=false;
                Self.RequestLight();
            }
            else if (Input.AttackPressed)
            {
                if (Self.TryCounter()) _attackPending = false;
                else if (Self.RiposteOpen) { Self.RequestLight(); _attackPending = false; }
                else if (block) { Self.RequestBash(); _attackPending = false; }
                else { _attackPending = true; _attackHeld = 0f; }
            }
            if (_attackPending)
            {
                if (Input.AttackHeld && (_attackHeld += Time.deltaTime) >= HeavyHoldSeconds) { Self.RequestHeavy(); _attackPending = false; }
                else if (!Input.AttackHeld) { Self.RequestLight(); _attackPending = false; }
            }
            if (Input.HeavyPressed) Self.RequestHeavy();
            if (Input.KickPressed) Self.RequestKick();
            if (Input.DodgePressed) Self.RequestDodge(ToWorld(Input.Move));
        }

        Vector3 ToWorld(Vector2 stick)
        {
            if (stick.sqrMagnitude < 0.04f) return Vector3.zero; // the Combatant steps back
            var view = View != null ? View : (Camera.main != null ? Camera.main.transform : transform);
            Vector3 fwd = view.forward;
            fwd.y = 0f;
            fwd = fwd.sqrMagnitude > 0.0001f ? fwd.normalized : transform.forward;
            return fwd * stick.y + Vector3.Cross(Vector3.up, fwd) * stick.x;
        }
    }
}
