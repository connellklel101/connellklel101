using UnityEngine;
using UnityEngine.InputSystem;
using Wolf.Core;

namespace Wolf.Player
{
    /// <summary>
    /// Reads the Gameplay map of WolfControls once a frame for the player's components. Holds no state but presses
    /// seen this frame; the game mode decides which map is on (tech 3.6).
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class PlayerInputReader : MonoBehaviour
    {
        public InputActionAsset Actions;
        [Tooltip("Mouse look degrees per pixel; stick look degrees per second.")]
        public float MouseSensitivity = 0.12f, StickSpeed = 160f;

        InputActionMap _map;
        System.IDisposable _modeSub;
        InputAction _move, _look, _sprint, _walk, _crouch, _attack, _heavy, _block, _dodge, _kick, _lockOn, _switch, _interact;

        public Vector2 Move { get; private set; }
        /// <summary>Look this frame in degrees (x yaw, y pitch), already scaled for mouse or stick.</summary>
        public Vector2 LookDegrees { get; private set; }
        public bool SprintHeld => _sprint != null && _sprint.IsPressed();
        public bool WalkHeld => _walk != null && _walk.IsPressed();
        public bool CrouchPressed => _crouch != null && _crouch.WasPressedThisFrame();
        public bool AttackPressed => _attack != null && _attack.WasPressedThisFrame();
        public bool AttackReleased => _attack != null && _attack.WasReleasedThisFrame();
        public bool AttackHeld => _attack != null && _attack.IsPressed();
        public bool HeavyPressed => _heavy != null && _heavy.WasPressedThisFrame();
        public bool BlockPressed => _block != null && _block.WasPressedThisFrame();
        public bool BlockHeld => _block != null && _block.IsPressed();
        public bool DodgePressed => _dodge != null && _dodge.WasPressedThisFrame();
        public bool KickPressed => _kick != null && _kick.WasPressedThisFrame();
        public bool LockOnPressed => _lockOn != null && _lockOn.WasPressedThisFrame();
        public Vector2 SwitchTarget => _switch != null ? _switch.ReadValue<Vector2>() : Vector2.zero;
        public bool InteractPressed => _interact != null && _interact.WasPressedThisFrame();

        /// <summary>Bots and PlayMode tests drive the player through this instead of devices.</summary>
        public Vector2? MoveOverride;
        /// <summary>The Gameplay map is on (the mode lets the player act).</summary>
        public bool Live => _map != null && _map.enabled;

        void OnEnable()
        {
            if (Actions == null) return;
            var map = Actions.FindActionMap("Gameplay", true);
            _move = map.FindAction("Move"); _look = map.FindAction("Look"); _sprint = map.FindAction("Sprint");
            _walk = map.FindAction("Walk"); _crouch = map.FindAction("Crouch"); _attack = map.FindAction("Attack");
            _heavy = map.FindAction("HeavyAttack"); _block = map.FindAction("Block"); _dodge = map.FindAction("Dodge");
            _kick = map.FindAction("Kick"); _lockOn = map.FindAction("LockOn"); _switch = map.FindAction("SwitchTarget");
            _interact = map.FindAction("Interact");
            _map = map;
            _modeSub = Services.Events.Subscribe<ModeChanged>(OnMode);
            if (Services.TryGet<GameModeService>(out var modes)) Apply(modes.Current);
            else map.Enable();
        }

        void OnDisable()
        {
            _modeSub?.Dispose();
            _modeSub = null;
            _map?.Disable();
        }

        void OnMode(in ModeChanged e) => Apply(e.New);

        /// <summary>The game mode decides the input map (tech 3.6): the body is the player's only in these modes.</summary>
        void Apply(GameMode mode)
        {
            bool on = mode == GameMode.Explore || mode == GameMode.Combat || mode == GameMode.Stealth;
            if (on) _map.Enable(); else _map.Disable();
        }

        void Update()
        {
            Move = MoveOverride ?? (_move != null ? Vector2.ClampMagnitude(_move.ReadValue<Vector2>(), 1f) : Vector2.zero);
            if (_look == null) { LookDegrees = Vector2.zero; return; }
            Vector2 raw = _look.ReadValue<Vector2>();
            bool mouse = _look.activeControl != null && _look.activeControl.device is Pointer;
            LookDegrees = mouse ? raw * MouseSensitivity : raw * (StickSpeed * Time.deltaTime);
        }
    }
}
