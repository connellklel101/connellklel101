using System.Collections.Generic;
using UnityEngine;
using Wolf.Combat;
using Wolf.Core;
using Wolf.Player;
using Wolf.Session;
using Wolf.World;

namespace Wolf.Stealth
{
    /// <summary>
    /// One stealth encounter (tech 5.6), here the Prologue's child stealth in the yard (act1 3, pro_yard). Ten times a
    /// second it works out how visible the boy is (the night, the lights near him, his pace, whether he is hidden)
    /// and fills or empties each watchman's detection; noise turns a watchman's head. A watchman reaching Alert
    /// carries the boy back to the last hiding spot (about 8 s, a kind line); after three catches the route's
    /// lanterns dim. It cannot be lost. The goal (reaching the postern) is the mission director's.
    /// </summary>
    public sealed class StealthDirector : MonoBehaviour, IObjectivePlay
    {
        [Tooltip("The yard's watchmen in order: the first two always walk, the third from Berserker up.")]
        public Watchman[] Watchmen = new Watchman[0];
        [Tooltip("Joins the watch only when this story flag is set (Radbod at the brazier: pro_osric_saw_you).")]
        public Watchman FlagWatchman;
        public string FlagWatchmanIf = "pro_osric_saw_you";
        public HideSpot[] HideSpots = new HideSpot[0];
        [Range(0f, 1f)] public float SkyLight = 0.2f;
        public ArmourKind Armour = ArmourKind.Wool;
        public float CarrySeconds = 8f, TickSeconds = 0.1f;
        public string[] KindLines =
        {
            "\"Out of bed, little lord? Back you go, and not a word to your father.\"",
            "\"Ho, cub. The yard's no place for you tonight.\"",
            "\"Again? You've the feet of a fox, boy. Off with you.\"",
        };

        readonly List<Watchman> _live = new List<Watchman>();
        readonly Retry _retry = new Retry();
        readonly RaycastHit[] _hits = new RaycastHit[8];
        StealthLight[] _lights = new StealthLight[0];
        MissionDirector _mission;
        TraversalController _body;
        Transform _player;
        Vector3 _lastSpot;
        Quaternion _lastFacing;
        float _rateScale = 1f, _range = 12f, _tick;
        bool _running;

        public System.Action OnAlert;
        public bool Running => _running;
        public IReadOnlyList<Watchman> Live => _live;
        public int Catches { get; private set; }
        public bool Hidden { get; private set; }
        public bool InSight {get; private set;}
        public bool Audible {get; private set;}
        public float Visibility { get; private set; }
        public bool ShowsMeter { get; private set; } = true;
        public bool CarryingBack => _retry.Running;

        /// <summary>The highest detection of any watchman (the HUD's eye).</summary>
        public float Peak
        {
            get
            {
                float p = 0f;
                foreach (var w in _live) p = Mathf.Max(p, w.Detection);
                return p;
            }
        }

        public void Begin(BeatObjective objective)
        {
            _mission = objective != null ? objective.GetComponentInParent<MissionDirector>() : null;
            _player = _mission != null ? _mission.Player : null;
            _body = _player != null ? _player.GetComponent<TraversalController>() : null;
            var d = SessionFlow.RunDifficulty();
            _rateScale = StealthRules.RateScale(d);
            _range = StealthRules.SightRange(d);
            ShowsMeter = StealthRules.ShowsMeter(d);

            _live.Clear();
            int count = StealthRules.Watchmen(d);
            for (int i = 0; i < Watchmen.Length; i++)
                if (Watchmen[i] != null) Join(Watchmen[i], i < count);
            bool flag = Services.TryGet(out StoryService story) && story.State.Flag(FlagWatchmanIf).Truthy;
            if (FlagWatchman != null) Join(FlagWatchman, flag);

            _lights = FindObjectsByType<StealthLight>();
            foreach (var l in _lights) l.Dim(false);
            Catches = 0;
            _tick = 0f;
            if (_player != null) { _lastSpot = _player.position; _lastFacing = _player.rotation; }
            InSight=Audible=false;
            _running = true;
            Services.Register(this);
            Debug.Log("[Stealth] " + (objective != null ? objective.BeatId : "?") + ": " + _live.Count + " watchmen, " + d + ", sight " + _range + " m");
        }

        void Join(Watchman w, bool on)
        {
            w.gameObject.SetActive(on);
            w.Home();
            w.Active = on;
            if (on) _live.Add(w);
        }

        public void End()
        {
            if (!_running) return;
            _running = false;
            _retry.Stop();
            foreach (var w in _live) if (w != null) { w.Active = false; w.Home(); } // gone already when the scene unloads
            foreach (var l in _lights) if (l != null) l.Dim(false);
            Services.Unregister(this);
            Debug.Log("[Stealth] done after " + Catches + " catch(es)");
        }

        void OnDestroy() => End();

        void Update()
        {
            if (!_running || _player == null) return;
            if (_retry.Running) { _retry.Tick(Time.deltaTime); return; }
            _tick += Time.deltaTime;
            if (_tick < TickSeconds) return;
            float dt = _tick;
            _tick = 0f;
            Sense(dt);
        }

        void Sense(float dt)
        {
            Vector3 feet = _player.position;
            float height = _body != null && _body.Def != null ? (_body.Crouched ? _body.Def.CrouchHeight : _body.Def.Height) : 1.3f;
            Vector3 chest = feet + Vector3.up * height * 0.7f;
            bool crouched = _body != null && _body.Crouched;
            var gait = Gait();

            Hidden = false;
            foreach (var s in HideSpots)
                if (s != null && s.Hides(feet, crouched)) { Hidden = true; _lastSpot = feet; _lastFacing = _player.rotation; break; }

            float lit = 0f;
            foreach (var l in _lights) if (l != null && l.isActiveAndEnabled) lit = Mathf.Max(lit, l.LevelAt(chest));
            float light = StealthRules.Light(SkyLight, false, lit);
            Visibility = StealthRules.Visibility(light, gait, Hidden);
            float noise = StealthRules.NoiseRadius(gait, Armour);
            if (noise > 0f) Services.Events.Raise(new NoiseEmitted(feet, noise));
            InSight=Audible=false;
            float range = StealthRules.EffectiveRange(_range, light);

            foreach (var w in _live)
            {
                Vector3 to = chest - w.EyePoint;
                float dist = to.magnitude;
                float angle = Vector3.Angle(Flat(w.transform.forward), Flat(to));
                bool seen = Visibility >= StealthRules.Unseen && StealthRules.InCone(dist, angle, range) && Clear(w, chest, dist);
                InSight |= seen;
                if (seen)
                {
                    w.Detection = StealthRules.Fill(w.Detection, dt, Visibility, dist, range, _rateScale);
                    w.LastKnown = feet;
                }
                else w.Detection = StealthRules.Fade(w.Detection, dt);
                if (noise > 0f && Vector3.Distance(Flat(w.transform.position), Flat(feet)) <= noise) { Audible=true; w.Hear(feet); }
                if (w.Level == Alertness.Alert) { Caught(w); return; }
            }
        }

        StealthGait Gait()
        {
            if (_body == null) return StealthGait.Walk;
            if (_body.Crouched) return StealthGait.Crouch;
            switch (_body.Gait)
            {
                case Player.Gait.Still: return StealthGait.Still;
                case Player.Gait.Walk: return StealthGait.Walk;
                case Player.Gait.Sprint: return StealthGait.Sprint;
                default: return StealthGait.Jog;
            }
        }

        /// <summary>Nothing solid between his eye and the boy (the boy himself and the watchman's own parts don't count).</summary>
        bool Clear(Watchman w, Vector3 chest, float dist)
        {
            int n = Physics.RaycastNonAlloc(w.EyePoint, (chest - w.EyePoint) / dist, _hits, dist, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var t = _hits[i].transform;
                if (t.IsChildOf(w.transform) || t.IsChildOf(_player)) continue;
                if (_hits[i].distance < dist - 0.3f) return false;
            }
            return true;
        }

        void Caught(Watchman by)
        {
            Catches++;
            if (OnAlert != null) { OnAlert(); return; }
            string line = KindLines.Length > 0 ? KindLines[(Catches - 1) % KindLines.Length] : null;
            Debug.Log("[Stealth] caught by " + by.name + " (" + Catches + "); back to " + _lastSpot);
            _retry.Begin(_mission, CarrySeconds, _lastSpot, _lastFacing, line, Back);
        }

        void Back()
        {
            foreach (var w in _live) w.Calm();
            if (_body != null) _body.SetCrouch(true);
            if (Catches == StealthRules.CatchesBeforeDim)
            {
                foreach (var l in _lights) if (l != null && l.Route) l.Dim(true);
                Debug.Log("[Stealth] the route's lanterns dim");
            }
        }

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
