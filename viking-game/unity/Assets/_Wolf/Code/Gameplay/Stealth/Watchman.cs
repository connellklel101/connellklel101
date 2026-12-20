using UnityEngine;

namespace Wolf.Stealth
{
    /// <summary>
    /// A guard in a stealth encounter. The <see cref="StealthDirector"/> sets his <see cref="Detection"/>; he acts on
    /// it: Calm walks his patrol (or stands his post), Suspicious stops and turns to where he saw or heard something,
    /// Searching walks there, Alert stands (the director decides what being caught means).
    /// </summary>
    public sealed class Watchman : MonoBehaviour
    {
        public Transform[] Patrol = new Transform[0];
        public float Speed = 1.1f, SearchSpeed = 0.9f, Wait = 2.5f, TurnSpeed = 150f, Eye = 1.6f;

        public bool Active { get; set; }
        public float Detection { get; set; }
        public Vector3? LastKnown { get; set; }
        public Alertness Level => StealthRules.Level(Detection);
        public Vector3 EyePoint => transform.position + Vector3.up * Eye;

        Vector3 _home;
        Quaternion _homeFacing;
        int _next;
        float _waited;
        bool _homed;

        void Awake() => Post();

        // Lazily too: a watchman built switched off never woke before the director first sends him home.
        void Post()
        {
            if (_homed) return;
            _homed = true;
            _home = transform.position;
            _homeFacing = transform.rotation;
        }

        /// <summary>A noise reached him: at least Suspicious, looking that way.</summary>
        public void Hear(Vector3 at)
        {
            Detection = Mathf.Max(Detection, StealthRules.HeardFloor);
            LastKnown = at;
        }

        public void Calm()
        {
            Detection = 0f;
            LastKnown = null;
        }

        /// <summary>Back to his post, facing as he did at the start (when the encounter ends).</summary>
        public void Home()
        {
            Post();
            Calm();
            transform.SetPositionAndRotation(_home, _homeFacing);
            _next = 0;
            _waited = 0f;
        }

        void Update()
        {
            if (!Active) return;
            float dt = Time.deltaTime;
            switch (Level)
            {
                case Alertness.Calm:
                    if (Detection <= 0f) LastKnown = null;
                    Walk(dt);
                    break;
                case Alertness.Suspicious:
                    if (LastKnown.HasValue) Face(LastKnown.Value, dt);
                    break;
                case Alertness.Searching:
                    if (LastKnown.HasValue && Face(LastKnown.Value, dt) < 30f) Step(LastKnown.Value, SearchSpeed, 1.5f, dt);
                    break;
            }
        }

        void Walk(float dt)
        {
            if (Patrol.Length == 0)
            {
                if (Vector3.Distance(Flat(transform.position), Flat(_home)) > 0.3f) { if (Face(_home, dt) < 30f) Step(_home, Speed, 0.2f, dt); }
                else transform.rotation = Quaternion.RotateTowards(transform.rotation, _homeFacing, TurnSpeed * dt);
                return;
            }
            var to = Patrol[_next % Patrol.Length];
            if (to == null) return;
            if (Vector3.Distance(Flat(transform.position), Flat(to.position)) <= 0.25f)
            {
                transform.rotation = Quaternion.RotateTowards(transform.rotation, to.rotation, TurnSpeed * dt);
                _waited += dt;
                if (_waited >= Wait) { _waited = 0f; _next++; }
                return;
            }
            if (Face(to.position, dt) < 30f) Step(to.position, Speed, 0.2f, dt);
        }

        /// <summary>Turns toward <paramref name="at"/>; returns the angle still left.</summary>
        float Face(Vector3 at, float dt)
        {
            Vector3 d = Flat(at) - Flat(transform.position);
            if (d.sqrMagnitude < 1e-4f) return 0f;
            var want = Quaternion.LookRotation(d);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, want, TurnSpeed * dt);
            return Quaternion.Angle(transform.rotation, want);
        }

        void Step(Vector3 at, float speed, float stopAt, float dt)
        {
            Vector3 d = Flat(at) - Flat(transform.position);
            float left = d.magnitude - stopAt;
            if (left <= 0f) return;
            transform.position += d.normalized * Mathf.Min(left, speed * dt);
        }

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
