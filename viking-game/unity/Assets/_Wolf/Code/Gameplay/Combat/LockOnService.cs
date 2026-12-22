using UnityEngine;
using Wolf.Player;

namespace Wolf.Combat
{
    /// <summary>
    /// The player's targeting (tech 5.2, act1 3). Soft lock: the nearest living enemy within 12 m in a 60 degree
    /// cone of the view, used to aim attacks. Hard lock (the LockOn button toggles it): the body faces and strafes
    /// round the target and the lock-on camera takes over; a stick flick or a mouse-wheel notch moves it to the next
    /// target left or right. A dead, far or lost target, or a head blow, drops the hard lock.
    /// </summary>
    [DefaultExecutionOrder(-60)]
    public sealed class LockOnService : MonoBehaviour
    {
        public Combatant Self;
        public PlayerInputReader Input;
        public TraversalController Traversal;
        public PlayerCamera Camera;
        [Tooltip("The view the cone points along (the main camera if empty).")] public Transform View;
        public float ConeDegrees = 60f, Range = 12f, SwitchRange = 15f, KeepRange = 18f;

        public Combatant Soft { get; private set; }
        public Combatant Hard { get; private set; }
        /// <summary>The hard lock, else the soft one: what attacks turn to.</summary>
        public Combatant Target => Hard != null ? Hard : Soft;

        bool _switchArmed = true;

        void Awake()
        {
            if (Self == null) Self = GetComponent<Combatant>();
            if (Input == null) Input = GetComponent<PlayerInputReader>();
            if (Traversal == null) Traversal = GetComponent<TraversalController>();
        }

        void OnEnable() { if (Self != null) Self.Hit += OnHit; }

        void OnDisable()
        {
            if (Self != null) Self.Hit -= OnHit;
            Drop();
        }

        void OnHit(Combatant attacker, HitResult r)
        {
            if (r.Wound == Wound.HeadBlow) Drop();
        }

        void Update()
        {
            if (Self == null) return;
            if (!ReferenceEquals(Hard, null) && (Hard == null || Hard.IsDead || !Hard.isActiveAndEnabled || Self.IsDead || (Hard.transform.position - Self.transform.position).sqrMagnitude > KeepRange * KeepRange))
                Drop();

            Vector3 look = ViewForward();
            Soft = Pick(look, ConeDegrees * 0.5f, Range);
            if (Input == null) return;

            if (Input.LockOnPressed)
            {
                if (Hard != null) Drop();
                else Lock(Soft != null ? Soft : Pick(look, 180f, Range));
            }

            if(Hard && Input.Live)
            {
                if(Input.Actions.FindAction("Gameplay/PreviousTarget")?.WasPressedThisFrame()==true)Switch(-1,look);
                else if(Input.Actions.FindAction("Gameplay/NextTarget")?.WasPressedThisFrame()==true)Switch(1,look);
            }
            Vector2 flick = Input.SwitchTarget;
            float v = Mathf.Abs(flick.x) >= Mathf.Abs(flick.y) ? flick.x : -flick.y; // the wheel: up is left, down is right
            if (_switchArmed && Mathf.Abs(v) > 0.5f)
            {
                _switchArmed = false;
                if (Hard != null) Switch(v > 0f ? 1 : -1, look);
            }
            else if (Mathf.Abs(v) < 0.2f) _switchArmed = true;
        }

        Vector3 ViewForward()
        {
            var view = View != null ? View : (UnityEngine.Camera.main != null ? UnityEngine.Camera.main.transform : Self.transform);
            Vector3 f = view.forward;
            f.y = 0f;
            return f.sqrMagnitude > 0.0001f ? f.normalized : Self.transform.forward;
        }

        /// <summary>The nearest living hostile within <paramref name="range"/> and <paramref name="halfAngle"/> of <paramref name="forward"/>.</summary>
        Combatant Pick(Vector3 forward, float halfAngle, float range)
        {
            Combatant best = null;
            float bestSq = range * range;
            var all = CombatRoster.Get().All;
            Vector3 me = Self.transform.position;
            for (int i = 0; i < all.Count; i++)
            {
                var c = all[i];
                if (c.IsDead || !Self.IsHostileTo(c)) continue;
                Vector3 to = c.transform.position - me;
                to.y = 0f;
                float sq = to.sqrMagnitude;
                if (sq > bestSq || Vector3.Angle(forward, to) > halfAngle) continue;
                best = c;
                bestSq = sq;
            }
            return best;
        }

        /// <summary>The next target clockwise (+1) or anticlockwise (-1) of the current one, seen from the player.</summary>
        void Switch(int side, Vector3 forward)
        {
            var all = CombatRoster.Get().All;
            Vector3 me = Self.transform.position;
            float current = Vector3.SignedAngle(forward, Flat(Hard.transform.position - me), Vector3.up);
            Combatant best = null;
            float bestStep = float.MaxValue;
            for (int i = 0; i < all.Count; i++)
            {
                var c = all[i];
                if (c == Hard || c.IsDead || !Self.IsHostileTo(c)) continue;
                Vector3 to = Flat(c.transform.position - me);
                if (to.sqrMagnitude > SwitchRange * SwitchRange) continue;
                float step = (Vector3.SignedAngle(forward, to, Vector3.up) - current) * side;
                if (step <= 0f) step += 360f; // wrap round behind
                if (step < bestStep) { best = c; bestStep = step; }
            }
            if (best != null) Lock(best);
        }

        static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }

        public void Lock(Combatant target)
        {
            if (target == null) return;
            Hard = target;
            if (Traversal != null) Traversal.Facing = target.transform;
            if (Camera != null) Camera.SetLockTarget(target.LockPoint);
        }

        public void Drop()
        {
            if (ReferenceEquals(Hard, null)) return; // a destroyed target still needs the camera and facing cleared
            Hard = null;
            if (Traversal != null) Traversal.Facing = null;
            if (Camera != null) Camera.SetLockTarget(null);
        }
    }
}
