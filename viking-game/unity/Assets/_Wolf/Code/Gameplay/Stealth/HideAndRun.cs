using UnityEngine;
using Wolf.Player;
using Wolf.Session;
using Wolf.World;
using V2 = System.Numerics.Vector2;

namespace Wolf.Stealth
{
    /// <summary>
    /// The Prologue's run back to the hall through the burning yard (act1 3, beat 7): raiders come in 10-15 m behind
    /// the boy each time he leaves a safe pocket, fires flare and beams fall as he passes their marks. Raiders lose
    /// him in a pocket. Caught by a raider, a fire or a beam: black, and back to the last safe pocket (about 5 s).
    /// The goal (the hall door) is the mission director's.
    /// </summary>
    public sealed class HideAndRun : MonoBehaviour, IObjectivePlay
    {
        [Tooltip("The way back, start (behind the boy, where raiders come from) to the hall, on the ground.")]
        public Transform[] Route = new Transform[0];
        public HideSpot[] Pockets = new HideSpot[0];
        public Raider[] Raiders = new Raider[0];
        [Tooltip("Fires and beams; beams past the difficulty's count stay out.")]
        public Hazard[] Hazards = new Hazard[0];
        [Tooltip("Switched off while the run is on (the yard's night watch).")]
        public GameObject[] HideDuring = new GameObject[0];
        public float RestartSeconds = 5f, GiveUpSeconds = 4f;
        public string RaiderLine = "A hand closes on your collar.", FireLine = "The heat drives you back.", BeamLine = "Burning thatch comes down.";

        readonly Retry _retry = new Retry();
        V2[] _route = new V2[0];
        MissionDirector _mission;
        TraversalController _body;
        Transform _player;
        Vector3 _pocket;
        Quaternion _pocketFacing;
        float _pocketAt, _speed;
        int _sent;
        bool _running, _inPocket, _wasInPocket, _restarting;

        public bool Running => _running;
        public float Progress { get; private set; }
        public bool InPocket => _inPocket;
        public float CoverProgress
        {
            get
            {
                if(!_inPocket || !_running)return 0;
                float lost=GiveUpSeconds;
                foreach(var r in Raiders)
                    if(r && r.gameObject.activeSelf)lost=Mathf.Min(lost,r.Lost);
                return GiveUpSeconds>0?Mathf.Clamp01(lost/GiveUpSeconds):1;
            }
        }
        public int Restarts { get; private set; }
        public int RaidersOut
        {
            get
            {
                int n = 0;
                foreach (var r in Raiders) if (r != null && r.gameObject.activeSelf) n++;
                return n;
            }
        }

        public void Begin(BeatObjective objective)
        {
            _mission = objective != null ? objective.GetComponentInParent<MissionDirector>() : null;
            _player = _mission != null ? _mission.Player : null;
            _body = _player != null ? _player.GetComponent<TraversalController>() : null;
            var d = SessionFlow.RunDifficulty();
            _speed = HideAndRunRules.RaiderSpeed(d);

            _route = new V2[Route.Length];
            for (int i = 0; i < Route.Length; i++) _route[i] = new V2(Route[i].position.x, Route[i].position.z);
            foreach (var g in HideDuring) if (g != null) g.SetActive(false);
            int beams = HideAndRunRules.Beams(d);
            foreach (var h in Hazards)
            {
                if (h == null) continue;
                bool on = h.Kind != HazardKind.Beam || beams-- > 0;
                h.gameObject.SetActive(on);
                if (on) h.Rearm();
            }
            PutAway();
            Restarts = 0;
            _sent = 0;
            _running = true;
            if (_player != null) { _pocket = _player.position; _pocketFacing = _player.rotation; }
            _pocketAt = Progress = _player != null ? RouteMath.Progress(_route, Flat2(_player.position)) : 0f;
            _inPocket = _wasInPocket = false;
            _restarting = false;
            Wave();
            Debug.Log("[Raid] " + (objective != null ? objective.BeatId : "?") + ": route " + RouteMath.Length(_route).ToString("0") + " m, " + d + ", raiders at " + _speed + " m/s");
        }

        public void End()
        {
            if (!_running) return;
            _running = false;
            _retry.Stop();
            PutAway();
            foreach (var g in HideDuring) if (g != null) g.SetActive(true);
            Debug.Log("[Raid] done after " + Restarts + " restart(s)");
        }

        void OnDestroy() => End();

        void Update()
        {
            if (!_running || _player == null) return;
            float dt = Time.deltaTime;
            if (_retry.Running) { _retry.Tick(dt); return; }

            Vector3 feet = _player.position;
            bool crouched = _body != null && _body.Crouched;
            Progress = RouteMath.Progress(_route, Flat2(feet));
            _inPocket = false;
            foreach (var p in Pockets)
                if (p != null && p.Hides(feet, crouched)) { _inPocket = true; _pocket = feet; _pocketFacing = _player.rotation; _pocketAt = Progress; break; }
            if (_restarting) { _restarting = false; if (!_inPocket) Wave(); }
            else if (_wasInPocket && !_inPocket) Wave();
            _wasInPocket = _inPocket;

            foreach (var h in Hazards)
            {
                if (h == null || !h.gameObject.activeSelf) continue;
                if (h.Armed && !_inPocket && Progress >= h.TriggerAt) h.Set();
                if (h.Catches(feet)) { Caught(h.Kind == HazardKind.Fire ? FireLine : BeamLine, h.name); return; }
            }

            foreach (var r in Raiders)
            {
                if (r == null || !r.gameObject.activeSelf) continue;
                if (_inPocket)
                {
                    r.Lost += dt;
                    // Follow the escape route past cover instead of running into a wall.
                    var ahead=RouteMath.PointAt(_route,RouteMath.Progress(_route,Flat2(r.transform.position))+3f);
                    r.Target=new Vector3(ahead.X,feet.y,ahead.Y);
                    if (r.Lost >= GiveUpSeconds) r.gameObject.SetActive(false);
                    continue;
                }
                r.Lost = 0f;
                r.Target = feet;
                if (Vector3.Distance(Flat(r.transform.position), Flat(feet)) <= HideAndRunRules.CatchDistance) { Caught(RaiderLine, r.name); return; }
                if (RouteMath.Progress(_route, Flat2(r.transform.position)) < Progress - HideAndRunRules.ForgetBehind) r.gameObject.SetActive(false);
            }
        }

        /// <summary>Raiders come in behind the boy (at most <see cref="HideAndRunRules.MostRaiders"/> out at once).</summary>
        void Wave()
        {
            int sent = 0;
            foreach (var r in Raiders)
            {
                if (sent >= HideAndRunRules.PerWave || RaidersOut >= HideAndRunRules.MostRaiders) break;
                if (r == null || r.gameObject.activeSelf) continue;
                float roll = (_sent * 0.618f) % 1f; // spread, not random: the same run plays the same way
                var at2 = RouteMath.PointAt(_route, HideAndRunRules.SpawnAt(Progress, roll));
                float side = (_sent % 2 == 0 ? 1f : -1f) * (0.4f + roll * 0.8f);
                var at = new Vector3(at2.X, _player.position.y, at2.Y) + Vector3.Cross(Vector3.up, Ahead(at2)) * side;
                r.Come(at, _player.position, _speed);
                _sent++;
                sent++;
            }
        }

        Vector3 Ahead(V2 at)
        {
            var next = RouteMath.PointAt(_route, RouteMath.Progress(_route, at) + 1f);
            var d = new Vector3(next.X - at.X, 0f, next.Y - at.Y);
            return d.sqrMagnitude > 1e-6f ? d.normalized : Vector3.forward;
        }

        void Caught(string line, string by)
        {
            Restarts++;
            Debug.Log("[Raid] caught by " + by + " (" + Restarts + "); back to the pocket at " + _pocketAt.ToString("0.0") + " m");
            _retry.Begin(_mission, RestartSeconds, _pocket, _pocketFacing, line, Back);
        }

        void Back()
        {
            PutAway();
            foreach (var h in Hazards) if (h != null && h.gameObject.activeSelf && h.TriggerAt > _pocketAt) h.Rearm();
            _wasInPocket = false;
            _restarting = true;
        }

        void PutAway()
        {
            foreach (var r in Raiders) if (r != null) r.gameObject.SetActive(false);
        }

        static V2 Flat2(Vector3 v) => new V2(v.x, v.z);
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
