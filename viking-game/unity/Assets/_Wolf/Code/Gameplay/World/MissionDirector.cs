using System;
using System.Collections.Generic;
using UnityEngine;
using Wolf.Core;
using Wolf.Player;
using Wolf.Session;
using Wolf.Story.Unity;

namespace Wolf.World
{
    /// <summary>
    /// A level's mission director (tech 5.7.6). The Saga runs the story; where it says <c>beat</c>, or starts an
    /// encounter this level plays as a walk (child stealth before the StealthDirector exists), this sets the matching
    /// <see cref="BeatObjective"/> live and tells the runner when the player has done it. It also stands the player
    /// at <see cref="SpawnPoint"/>s and leaves the level when the story moves past it.
    /// </summary>
    public sealed class MissionDirector : MonoBehaviour, IBeatHost, IEncounterHost
    {
        public DialogueRunner Runner;
        public Transform Player;
        public LocomotionMotor Motor;
        [Tooltip("The orbit camera's target: snapped after a spawn, so the camera doesn't sweep across the map.")]
        public CameraTarget CameraTarget;
        public BeatObjective[] Objectives = new BeatObjective[0];
        public SpawnPoint[] Spawns = new SpawnPoint[0];
        [Tooltip("Encounter kinds this level plays as its objective (reach the goal) until their director exists.")]
        public string[] EncounterKinds = { "stealth" };
        [Tooltip("Sequences that belong to another scene: when the story reaches one, the level hands over to LeaveTo.")]
        public string[] LeaveOn = new string[0];
        public string LeaveTo = SessionFlow.StoryScene;

        BeatObjective _current;
        IObjectivePlay _play;
        Action _done;
        Action<string> _encounterDone;
        GameMode? _pushed;
        bool _firstSequence = true, _leaving;
        int _found;
        IDisposable _sub;

        public BeatObjective Current => _current;
        public int Found => _found;

        /// <summary>Where the HUD points: the zone, or the next target not yet used; null when nothing is live.</summary>
        public Vector3? MarkerPoint
        {
            get
            {
                if (_current == null) return null;
                if (_current.Marker != null) return _current.Marker.position;
                if (_current.Goal == BeatGoal.Reach) return _current.Zone != null ? _current.Zone.transform.position : (Vector3?)null;
                var story = Services.TryGet(out StoryService s) ? s.State : null;
                foreach (var t in _current.Targets)
                    if (t != null && t.Usable(story)) return t.PromptPoint;
                return null;
            }
        }

        void Awake()
        {
            if (Runner == null) Runner = FindAnyObjectByType<DialogueRunner>();
            if (Player == null) { var p = GameObject.FindWithTag("Player"); if (p != null) Player = p.transform; }
            if (Motor == null && Player != null) Motor = Player.GetComponent<LocomotionMotor>();
            Runner.AddBeatHost(this);
            Runner.AddEncounterHost(this);
            foreach (var o in Objectives)
                foreach (var t in o.Targets)
                    if (t != null) { t.Live = false; t.Activated -= OnUsed; t.Activated += OnUsed; }
            // Before the runner's Start begins the first sequence, so the first spawn is seen.
            _sub = Services.Events.Subscribe<SequenceStarted>(OnSequence);
        }

        void OnDestroy()
        {
            _sub?.Dispose();
            if (Runner != null) { Runner.RemoveBeatHost(this); Runner.RemoveEncounterHost(this); }
            PopMode();
        }

        // ---- IBeatHost / IEncounterHost ----

        public bool Handles(string beatId) => Find(beatId) != null;

        public void Begin(string beatId, IReadOnlyDictionary<string, string> args, Action done) => Go(Find(beatId), done, null);

        bool IEncounterHost.Handles(string kind) => Array.IndexOf(EncounterKinds, kind) >= 0;

        void IEncounterHost.Begin(string kind, string id, IReadOnlyDictionary<string, string> config, IReadOnlyList<string> results, Action<string> done)
        {
            var o = Find(id);
            string win = Contains(results, "win") ? "win" : results.Count > 0 ? results[0] : "win";
            if (o == null)
            {
                Debug.LogWarning("[Mission] no objective for encounter " + id + " in this level; taking '" + win + "'");
                done(win);
                return;
            }
            if ((kind == "stealth" || kind == "shieldwall") && Services.TryGet(out GameModeService modes))
            {
                _pushed = kind == "stealth" ? GameMode.Stealth : GameMode.ShieldWall;
                modes.Push(_pushed.Value);
            }
            Go(o, null, result => done(Contains(results, result) ? result : win));
        }

        // ---- the live objective ----

        void Go(BeatObjective o, Action done, Action<string> encounterDone)
        {
            Clear();
            _current = o;
            _done = done;
            _encounterDone = encounterDone;
            _found = 0;
            if (o.Goal == BeatGoal.FindAll) o.Progress = 0f;
            foreach (var t in o.Targets) if (t != null) { t.Live = true; t.Used = false; }
            Debug.Log("[Mission] " + o.BeatId + ": " + o.Objective);
            _play = o.Play as IObjectivePlay;
            _play?.Begin(o);
            if(SessionFlow.IsHub(o.BeatId) && Services.TryGet(out StoryService story))
            {
                if(story.State.SavedPose!=null)
                {
                    var parts=story.State.SavedPose.Split(' ');
                    story.State.SavedPose=null;
                    bool Number(int i,out float f)=>float.TryParse(parts[i],System.Globalization.NumberStyles.Float,
                        System.Globalization.CultureInfo.InvariantCulture,out f) && float.IsFinite(f);
                    if(parts.Length==5 && parts[0]==o.BeatId && Number(1,out float x) && Number(2,out float y) &&
                        Number(3,out float z) && Number(4,out float yaw))
                    {
                        var pos=new Vector3(x,y,z);
                        if(Vector3.Distance(pos,Player.position)<500 &&
                           Physics.Raycast(pos+Vector3.up*.4f,Vector3.down,1.5f,~0,QueryTriggerInteraction.Ignore))
                            Warp(pos,Quaternion.Euler(0,yaw,0));
                    }
                }
                if(!story.State.Discovered.Contains(o.BeatId))story.State.Discovered.Add(o.BeatId);
                if(SessionFlow.Visiting)o.Hint="Visiting • Open the journal to return";
            }
        }

        void Update()
        {
            if (_current != null && _current.Goal == BeatGoal.Reach && _current.Zone != null && Player != null
                && _current.Zone.Contains(Player.position + Vector3.up * 0.5f))
                Complete();
        }

        void OnUsed(Interactable it)
        {
            if (_current == null || Array.IndexOf(_current.Targets, it) < 0) return;
            switch (_current.Goal)
            {
                case BeatGoal.Talk:
                    if (string.IsNullOrEmpty(it.Sequence)) { Complete(); return; }
                    Clear(); // the runner starts the talk; when it comes back to this beat, the objective goes live again
                    Runner.Jump(it.Sequence);
                    return;
                case BeatGoal.FindAll:
                    it.Used = true;
                    _found++;
                    if (!string.IsNullOrEmpty(it.FoundNote)) Services.Events.Raise(new ObjectiveNote(it.FoundNote));
                    int need = _current.Count > 0 ? _current.Count : _current.Targets.Length;
                    _current.Progress = (float)_found / need;
                    if (_found >= need) Complete();
                    return;
                default:
                    Complete();
                    return;
            }
        }

        public void FinishObjective(IObjectivePlay play, string result = "win")
        {
            if (play != null && play == _play) Complete(result);
        }

        void Complete(string result = "win")
        {
            if(SessionFlow.Visiting)return;
            var done = _done;
            var encounterDone = _encounterDone;
            string id = _current != null ? _current.BeatId : "";
            if(result=="win" && _current && !string.IsNullOrEmpty(_current.Objective) && Services.TryGet(out StoryService book))
            {
                var entries=book.State.Completed;
                if(!entries.Contains(_current.Objective))entries.Add(_current.Objective);
            }
            Clear();
            PopMode();
            Debug.Log("[Mission] " + id + " done");
            done?.Invoke();
            encounterDone?.Invoke(result);
        }

        void Clear()
        {
            if (_current != null) foreach (var t in _current.Targets) if (t != null) t.Live = false;
            var play = _play;
            _play = null;
            play?.End();
            _current = null;
            _done = null;
            _encounterDone = null;
        }

        void PopMode()
        {
            if (_pushed == null || !Services.TryGet(out GameModeService modes)) { _pushed = null; return; }
            if (modes.Current == _pushed.Value) modes.Pop(_pushed.Value);
            _pushed = null;
        }

        // ---- sequences: spawns and leaving ----

        void OnSequence(in SequenceStarted e)
        {
            bool first = _firstSequence;
            _firstSequence = false;
            if (_leaving) return;
            if (Array.IndexOf(LeaveOn, e.Id) >= 0)
            {
                _leaving = true;
                Clear();
                PopMode();
                Runner.Halt();
                Debug.Log("[Mission] " + e.Id + " belongs to " + LeaveTo + "; leaving");
                SessionFlow.Travel(LeaveTo, e.Id);
                return;
            }
            foreach (var s in Spawns)
                if (s != null && s.Sequence == e.Id && (first || s.OnEnter))
                {
                    Warp(s.transform.position, s.transform.rotation);
                    break;
                }
        }

        /// <summary>Puts the player at <paramref name="at"/> and snaps the camera after them (spawns, carry-backs, restarts).</summary>
        public void Warp(Vector3 at, Quaternion rotation)
        {
            Vector3 from = Player != null ? Player.position : at;
            if (Motor != null) Motor.Teleport(at, rotation);
            else if (Player != null) Player.SetPositionAndRotation(at, rotation);
            if (CameraTarget != null)
            {
                CameraTarget.Snap();
                Unity.Cinemachine.CinemachineCore.OnTargetObjectWarped(CameraTarget.transform, at - from);
            }
        }

        BeatObjective Find(string id)
        {
            foreach (var o in Objectives) if (o != null && o.BeatId == id) return o;
            return null;
        }

        static bool Contains(IReadOnlyList<string> list, string s)
        {
            for (int i = 0; i < list.Count; i++) if (list[i] == s) return true;
            return false;
        }
    }
}
