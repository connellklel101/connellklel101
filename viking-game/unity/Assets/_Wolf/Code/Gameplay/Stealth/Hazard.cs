using UnityEngine;
using Wolf.World;

namespace Wolf.Stealth
{
    public enum HazardKind { Fire, Beam }

    /// <summary>
    /// A fire that flares or a beam that falls in the hide-and-run, set off when the boy is <see cref="TriggerAt"/>
    /// metres along the route. It warns first (the fire roars up, the beam shakes), then catches anyone in its zone:
    /// a fire while it burns, a beam only as it lands (then it lies there, a log in the way).
    /// </summary>
    [RequireComponent(typeof(ReachZone))]
    public sealed class Hazard : MonoBehaviour
    {
        public HazardKind Kind;
        public float TriggerAt = 10f, Warn = 1.2f, Burn = 6f;
        [Tooltip("Grows and glows while a fire burns; tips over as a beam falls (it pivots at its foot).")]
        public Transform Body, Flame;
        public Light Glow;

        enum State { Armed, Warning, Live, Spent }
        State _state;
        float _t;
        ReachZone _zone;
        Quaternion _upright;
        Vector3 _scale;
        float _glow;

        public bool Deadly => _state == State.Live;
        public bool Armed => _state == State.Armed;

        void Awake()
        {
            _zone = GetComponent<ReachZone>();
            if (Body != null) { _upright = Body.localRotation; _scale = Body.localScale; }
            if (Glow != null) _glow = Glow.intensity;
            Rearm();
        }

        public bool Catches(Vector3 feet) => Deadly && _zone.Contains(feet + Vector3.up * 0.5f);

        public void Set()
        {
            if (_state != State.Armed) return;
            _state = State.Warning;
            _t = 0f;
        }

        public void Rearm()
        {
            _state = State.Armed;
            _t = 0f;
            if (Body != null)
            {
                Body.localRotation = _upright;
                Body.localScale = Kind == HazardKind.Fire ? _scale * 0.25f : _scale;
            }
            if (Glow != null) Glow.intensity = Kind == HazardKind.Fire ? _glow * 0.2f : _glow;
        }

        void LateUpdate()
        {
            if(Flame)Flame.rotation=Quaternion.identity;
        }

        void Update()
        {
            if (_state == State.Armed || _state == State.Spent) return;
            _t += Time.deltaTime;
            if (_state == State.Warning)
            {
                float k = Mathf.Clamp01(_t / Warn);
                if (Kind == HazardKind.Fire)
                {
                    if (Body != null) Body.localScale = _scale * Mathf.Lerp(0.25f, 0.6f, k);
                    if (Glow != null) Glow.intensity = _glow * Mathf.Lerp(0.2f, 0.7f, k) * (0.8f + (Firelight.Calm ? .04f : .2f) * Mathf.Sin(_t * 30f));
                }
                else if (Body != null) Body.localRotation = _upright * Quaternion.Euler(Mathf.Sin(_t * 40f) * 3f * k, 0f, 0f);
                if (_t >= Warn) { _state = State.Live; _t = 0f; }
                return;
            }
            // Live
            if (Kind == HazardKind.Fire)
            {
                if (Body != null) Body.localScale = _scale * (1f + 0.08f * Mathf.Sin(_t * 12f));
                if (Glow != null) Glow.intensity = _glow * (0.9f + (Firelight.Calm ? .02f : .1f) * Mathf.Sin(_t * 23f));
                if (_t >= Burn)
                {
                    _state = State.Spent;
                    if (Body != null) Body.localScale = _scale * 0.2f;
                    if (Glow != null) Glow.intensity = _glow * 0.15f;
                }
            }
            else
            {
                const float fall = 0.45f;
                if (Body != null) Body.localRotation = _upright * Quaternion.Euler(90f * Mathf.Clamp01(_t / fall), 0f, 0f);
                if (_t >= fall) _state = State.Spent;
            }
        }
    }
}
