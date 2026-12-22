using System.Collections.Generic;
using UnityEngine;

namespace Wolf.Combat
{
    /// <summary>
    /// Finds what a swing touches during its Active time (tech 5.3): the capsule between the weapon's
    /// <see cref="Tip"/> and <see cref="Base"/> is swept from last frame's pose to this frame's in small steps
    /// (no allocation), one hit per target per swing, up to the cleave count. Without sockets, and for kick and
    /// bash, it checks a sphere in front of the body instead. Runs in LateUpdate, after the swing has posed the weapon.
    /// </summary>
    public sealed class HitDetector : MonoBehaviour
    {
        public Combatant Owner;
        public Transform Tip, Base;
        public float Radius = 0.08f;
        public LayerMask Mask = ~0;

        const int MaxSteps = 6;
        readonly Collider[] _buffer = new Collider[48];
        readonly List<Combatant> _struck = new List<Combatant>(8);
        AttackDef _attack;
        int _cleave;
        Vector3 _lastTip, _lastBase;

        public bool Sweeping => _attack != null;

        void Awake()
        {
            if (Owner == null) Owner = GetComponentInParent<Combatant>();
        }

        public void Begin(AttackDef attack, int cleave)
        {
            _attack = attack;
            _cleave = Mathf.Max(1, cleave);
            _struck.Clear();
            if (Tip != null && Base != null) { _lastTip = Tip.position; _lastBase = Base.position; }
        }

        public void End() => _attack = null;

        void LateUpdate()
        {
            if (_attack == null || Owner == null) return;
            if (_attack.Shove || Tip == null || Base == null) SphereAhead();
            else Sweep();
        }

        void Sweep()
        {
            Vector3 tip = Tip.position, bas = Base.position;
            int steps = Mathf.Clamp(Mathf.CeilToInt(Vector3.Distance(tip, _lastTip) / (Radius * 2f)), 1, MaxSteps);
            for (int i = 1; i <= steps && _attack != null; i++)
            {
                float t = (float)i / steps;
                Vector3 b = Vector3.Lerp(_lastBase, bas, t), e = Vector3.Lerp(_lastTip, tip, t);
                int n = Physics.OverlapCapsuleNonAlloc(b, e, Radius, _buffer, Mask, QueryTriggerInteraction.Collide);
                if (Take(n, b, e)) break;
            }
            _lastTip = tip;
            _lastBase = bas;
        }

        void SphereAhead()
        {
            var body = Owner.transform;
            float r = _attack.Reach * 0.5f;
            Vector3 centre = body.position + Vector3.up * 1.1f + body.forward * r;
            Take(Physics.OverlapSphereNonAlloc(centre, r, _buffer, Mask, QueryTriggerInteraction.Collide), centre, centre);
        }

        /// <summary>Strikes each new hostile combatant among the colliders found; true once the cleave count is spent.
        /// The zone is the victim's hurtbox the query (segment <paramref name="a"/>-<paramref name="b"/>) sinks deepest
        /// into: overlap order is arbitrary, and one query usually touches several of a fighter's zones.</summary>
        bool Take(int n, Vector3 a, Vector3 b)
        {
            if (n == _buffer.Length) Debug.LogWarning("HitDetector: overlap buffer full; some colliders were missed", this);
            for (int i = 0; i < n; i++)
            {
                if (!_buffer[i].TryGetComponent(out Hurtbox box) || box.Owner == null) continue;
                var victim = box.Owner;
                if (victim.IsDead || !Owner.IsHostileTo(victim) || _struck.Contains(victim)) continue;
                float best = Gap(_buffer[i], a, b);
                for (int j = i + 1; j < n; j++)
                {
                    if (!_buffer[j].TryGetComponent(out Hurtbox other) || other.Owner != victim) continue;
                    float d = Gap(_buffer[j], a, b);
                    if (d < best) { best = d; box = other; }
                }
                _struck.Add(victim);
                Owner.Strike(victim, box.Zone);
                if (_attack == null || _struck.Count >= _cleave) { _attack = null; return true; }
            }
            return false;
        }

        /// <summary>How far the query sits outside a hurtbox's surface (negative: inside), measured at the query's
        /// point nearest the box's centre.</summary>
        static float Gap(Collider col, Vector3 a, Vector3 b)
        {
            Vector3 centre = col.bounds.center;
            Vector3 q = Closest(centre, a, b);
            if (!(col is CapsuleCollider cap)) return (q - centre).magnitude;
            Vector3 up = cap.transform.up * Mathf.Max(0f, cap.height * 0.5f - cap.radius); // hurtboxes are vertical capsules
            return (Closest(q, centre - up, centre + up) - q).magnitude - cap.radius;
        }

        /// <summary>The point of the blade nearest a place.</summary>
        internal Vector3 Nearest(Vector3 to) => Closest(to, Base.position, Tip.position);

        static Vector3 Closest(Vector3 p, Vector3 a, Vector3 b)
        {
            Vector3 ab = b - a;
            float len = ab.sqrMagnitude;
            return len > 1e-8f ? a + ab * Mathf.Clamp01(Vector3.Dot(p - a, ab) / len) : a;
        }
    }
}
