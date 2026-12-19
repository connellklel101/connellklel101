using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using Wolf.Cinematics;
using Wolf.Core;

namespace Wolf.Story.Unity
{
    /// <summary>
    /// The game's Saga host (tech 5.7.1): steps a <see cref="SagaRunner"/> over the session's story state and does
    /// what each step asks: subtitles and reading time, choices with timers, encounters, cutscenes, checkpoints and
    /// chapter starts. The runner never waits on time; this does. Every change it applies is published on the bus.
    /// </summary>
    public sealed class DialogueRunner : MonoBehaviour
    {
        public SagaScriptAsset[] Scripts = new SagaScriptAsset[0];
        [Tooltip("external.txt files: sequences in Saga files not loaded here. A jump to one ends the run cleanly (SagaEventKind.Exit).")]
        public TextAsset[] External = new TextAsset[0];
        public CutsceneDef[] Cutscenes = new CutsceneDef[0];
        public TimelineDirector Timeline;
        [Tooltip("A component implementing IDialogueView (the dialogue screen).")] public MonoBehaviour View;
        public InputActionAsset Actions;
        [Tooltip("Words per minute for reading time when no voice plays (tech 5.7.1).")] public float ReadingWpm = 150f;
        public float MinLineSeconds = 1.5f;
        public bool AutoAdvance;
        [Tooltip("The accessibility setting: timed choices wait for ever.")] public bool UntimedChoices;
        public string StartSequence = "";

        SagaProgram _program;
        SagaRunner _runner;
        StoryService _story;
        IDialogueView _view;
        readonly List<IEncounterHost> _hosts = new List<IEncounterHost>();
        readonly HashSet<string> _seenCutscenes = new HashSet<string>();
        readonly List<int> _shownToRunner = new List<int>();
        readonly List<ChoiceView> _shown = new List<ChoiceView>();
        InputAction _advance, _navigate, _submit, _skip;
        readonly InputAction[] _numbers = new InputAction[4];

        enum Wait { None, Line, Choice, Encounter, Cutscene, Stopped }
        Wait _wait = Wait.Stopped;
        float _lineLeft, _choiceLeft, _choiceTime, _choiceShownAt;
        int _defaultShown = -1;
        bool _inDialogue;
        string _choiceSequence = "";

        public bool Running => _wait != Wait.Stopped;
        public SagaProgram Program => _program ?? (_program = Build());
        public string CurrentSequence => _runner != null ? _runner.CurrentSequence : null;

        public void AddEncounterHost(IEncounterHost host) { if (!_hosts.Contains(host)) _hosts.Add(host); }
        public void RemoveEncounterHost(IEncounterHost host) => _hosts.Remove(host);

        void Awake()
        {
            _view = View as IDialogueView;
            if (_view != null) _view.Chosen += OnChosen;
            if (Timeline != null && View is ICaptionView captions) Timeline.SetCaptions(captions);
            if (Actions != null)
            {
                var map = Actions.FindActionMap("Dialogue", true);
                _advance = map.FindAction("Advance"); _navigate = map.FindAction("Navigate"); _submit = map.FindAction("Submit");
                _skip = map.FindAction("Skip");
                for (int i = 0; i < 4; i++) _numbers[i] = map.FindAction("Option" + (i + 1));
                map.Enable();
                if (Timeline != null) Timeline.SkipHeld = () => _skip != null && _skip.IsPressed();
            }
        }

        void Start()
        {
            if (!string.IsNullOrEmpty(StartSequence)) Begin(StartSequence);
        }

        SagaProgram Build()
        {
            var files = new List<SagaFile>();
            foreach (var s in Scripts) if (s != null) files.Add(s.Parse());
            var p = new SagaProgram(files);
            foreach (var x in External) if (x != null) p.AddExternal(x.text);
            foreach (var e in p.Errors) Debug.LogError("[Saga] " + e);
            return p;
        }

        /// <summary>Starts a sequence on the session's story state (new game, a checkpoint, a hub's next chapter).</summary>
        public void Begin(string sequence)
        {
            _story = Services.Get<StoryService>();
            _runner = new SagaRunner(Program, _story.State);
            _runner.SequenceEntered += id => Services.Events.Raise(new SequenceStarted(id));
            _runner.Start(sequence);
            _wait = Wait.None;
        }

        void Update()
        {
            switch (_wait)
            {
                case Wait.Line:
                    _lineLeft -= Time.unscaledDeltaTime;
                    if (Pressed(_advance) || (AutoAdvance && _lineLeft <= 0f)) { _view?.HideLine(); _wait = Wait.None; }
                    break;
                case Wait.Choice:
                    UpdateChoice();
                    break;
            }

            // Run steps until one needs the player or the world; a guard keeps one frame bounded.
            for (int guard = 0; _wait == Wait.None && guard < 256; guard++) Step();
        }

        void Step()
        {
            var e = _runner.Next();
            switch (e.Kind)
            {
                case SagaEventKind.Line:
                {
                    var l = e.Line;
                    EnterDialogue();
                    ShowLine(new DialogueLine(SpeakerName(l.Speaker, l.Name), Fill(l.Text), l.Lang, false));
                    break;
                }
                case SagaEventKind.Think:
                    EnterDialogue();
                    ShowLine(new DialogueLine(null, Fill(e.Think.Text), null, true));
                    break;
                case SagaEventKind.Stage:
                    // Staging hints drive shots, looks and moves once those systems exist; narration staging shows as a caption line.
                    if (e.Stage.Kind == "stage" && !string.IsNullOrEmpty(e.Stage.Text) && !e.Stage.Text.Contains("="))
                    {
                        EnterDialogue();
                        ShowLine(new DialogueLine(null, Fill(e.Stage.Text), null, false));
                    }
                    break;
                case SagaEventKind.EffectsApplied:
                case SagaEventKind.Quest:
                    _story.Publish(e.Results);
                    break;
                case SagaEventKind.Choice:
                    EnterDialogue();
                    ShowChoice(e);
                    break;
                case SagaEventKind.Encounter:
                    LeaveDialogue();
                    StartEncounter(e.Encounter);
                    break;
                case SagaEventKind.Cutscene:
                    PlayCutscene(e.Command);
                    break;
                case SagaEventKind.Checkpoint:
                    Services.Events.Raise(new CheckpointReached(e.Command.Id));
                    break;
                case SagaEventKind.Chapter:
                    Services.Events.Raise(new ChapterStarted(e.Command.Id));
                    break;
                case SagaEventKind.Beat:
                    break; // the mission director runs objectives (5.7.6); until it exists, beats pass straight through
                case SagaEventKind.Hub:
                case SagaEventKind.End:
                case SagaEventKind.Finished:
                    Stop(e.Sequence);
                    break;
                case SagaEventKind.Exit:
                    // shortcut: the target lives in a Saga file this host has not loaded; the run ends as at a hub until it is.
                    Debug.Log("[Saga] " + e.Sequence + " leaves for " + e.Message + ", which is not loaded");
                    Stop(e.Sequence);
                    break;
                case SagaEventKind.Error:
                    Debug.LogError("[Saga] " + e.Message);
                    Stop(e.Sequence);
                    break;
            }
        }

        void ShowLine(in DialogueLine line)
        {
            _view?.ShowLine(line);
            int words = CountWords(line.Text);
            _lineLeft = Mathf.Max(MinLineSeconds, words * 60f / ReadingWpm);
            _wait = Wait.Line;
        }

        void ShowChoice(SagaEvent e)
        {
            var c = e.Choice;
            _shown.Clear();
            _shownToRunner.Clear();
            _defaultShown = -1;
            for (int i = 0; i < e.Options.Count; i++)
            {
                var o = e.Options[i];
                if (!o.Visible) continue;
                if (o.IsDefault && !o.Locked) _defaultShown = _shown.Count; // a locked default can't be taken: the timer falls to the first allowed
                _shownToRunner.Add(i);
                _shown.Add(new ChoiceView(Fill(o.Text), o.Locked, o.LockReason, null));
            }
            bool timed = c.Timer > 0 && !UntimedChoices;
            _choiceTime = _choiceLeft = c.Timer;
            _choiceShownAt = Time.unscaledTime;
            _choiceSequence = e.Sequence ?? "";
            _view?.ShowChoices(Fill(c.Prompt), _shown, c.Key, timed);
            _wait = Wait.Choice;
            if (_view == null) OnChosen(FirstChoosable()); // no screen (a headless run): take the first allowed option
        }

        void UpdateChoice()
        {
            if (_view != null && _navigate != null && _navigate.WasPressedThisFrame())
            {
                float y = _navigate.ReadValue<Vector2>().y;
                if (Mathf.Abs(y) > 0.5f) _view.MoveFocus(y > 0 ? -1 : 1);
            }
            if (Pressed(_submit) && _view != null && _view.Focused >= 0) { OnChosen(_view.Focused); return; }
            for (int i = 0; i < 4; i++)
                if (Pressed(_numbers[i]) && i < _shown.Count && !_shown[i].Locked) { OnChosen(i); return; }

            if (_choiceTime > 0f && !UntimedChoices)
            {
                _choiceLeft -= Time.unscaledDeltaTime;
                _view?.SetTimer(_choiceLeft / _choiceTime);
                if (_choiceLeft <= 0f) OnChosen(_defaultShown >= 0 ? _defaultShown : FirstChoosable()); // the silent option
            }
        }

        int FirstChoosable()
        {
            for (int i = 0; i < _shown.Count; i++) if (!_shown[i].Locked) return i;
            return -1;
        }

        void OnChosen(int shownIndex)
        {
            if (_wait != Wait.Choice || shownIndex < 0 || shownIndex >= _shownToRunner.Count || _shown[shownIndex].Locked) return;
            int runnerIndex = _shownToRunner[shownIndex];
            var log = _story.State.ChoicesLog;
            var results = _runner.Choose(runnerIndex);
            var rec = log[log.Count - 1];
            _view?.HideChoices();
            _view?.HideLine();
            Services.Events.Raise(new ChoiceMade(_choiceSequence, rec.LineId, runnerIndex, Time.unscaledTime - _choiceShownAt));
            _story.Publish(results);
            _wait = Wait.None;
        }

        void StartEncounter(EncounterStatement enc)
        {
            var labels = new List<string>();
            foreach (var r in enc.Results) labels.Add(r.Label);
            foreach (var h in _hosts)
            {
                if (!h.Handles(enc.Kind)) continue;
                _wait = Wait.Encounter;
                h.Begin(enc.Kind, enc.Id, enc.Config, labels, result =>
                {
                    if (_wait != Wait.Encounter) return;
                    _runner.Resolve(labels.Contains(result) ? result : labels[0]);
                    _wait = Wait.None;
                });
                return;
            }
            // No director for this kind yet (stealth, shield-wall ... come later): take the first listed result so the
            // story keeps going, and say so.
            string pick = labels.Contains("win") ? "win" : labels[0];
            Debug.LogWarning("[Saga] no host for encounter " + enc.Kind + " " + enc.Id + "; taking '" + pick + "'");
            _runner.Resolve(pick);
        }

        void PlayCutscene(CommandStatement cmd)
        {
            CutsceneDef def = null;
            foreach (var c in Cutscenes) if (c != null && c.Id == cmd.Id) { def = c; break; }
            if (def == null || Timeline == null)
            {
                Debug.LogWarning("[Saga] cutscene " + cmd.Id + " has no CutsceneDef yet; skipped");
                return;
            }
            LeaveDialogue();
            _wait = Wait.Cutscene;
            bool seen = !_seenCutscenes.Add(cmd.Id);
            Timeline.Play(def, cmd.Arg("part"), seen, () => _wait = Wait.None);
        }

        void EnterDialogue()
        {
            if (_inDialogue) return;
            _inDialogue = true;
            if (Services.TryGet<GameModeService>(out var modes)) modes.Push(GameMode.Dialogue);
        }

        void LeaveDialogue()
        {
            if (!_inDialogue) return;
            _inDialogue = false;
            _view?.HideLine();
            _view?.HideChoices();
            if (Services.TryGet<GameModeService>(out var modes) && modes.Current == GameMode.Dialogue) modes.Pop(GameMode.Dialogue);
        }

        void Stop(string sequence)
        {
            LeaveDialogue();
            _wait = Wait.Stopped;
            if (!string.IsNullOrEmpty(sequence)) Services.Events.Raise(new SequenceEnded(sequence));
        }

        string SpeakerName(string id, string oneOff)
        {
            if (!string.IsNullOrEmpty(oneOff)) return oneOff;
            if (id == "player") return _story.State.PlayerName;
            if (string.IsNullOrEmpty(id)) return null;
            // shortcut: title-cases the character id until CharacterDef display names exist (tech 4.1).
            var sb = new StringBuilder(id.Length);
            bool up = true;
            foreach (char ch in id)
            {
                if (ch == '_') { sb.Append(' '); up = true; continue; }
                sb.Append(up ? char.ToUpperInvariant(ch) : ch);
                up = false;
            }
            return sb.ToString();
        }

        /// <summary>Fills {playerName}, {weapon} and other text names from the story state.</summary>
        string Fill(string text)
        {
            if (string.IsNullOrEmpty(text) || text.IndexOf('{') < 0) return text;
            var sb = new StringBuilder(text.Length);
            for (int i = 0; i < text.Length; i++)
            {
                int close = text[i] == '{' ? text.IndexOf('}', i + 1) : -1;
                if (close > i && _story.State.TryGetText(text.Substring(i + 1, close - i - 1), out var v))
                {
                    sb.Append(v);
                    i = close;
                }
                else sb.Append(text[i]);
            }
            return sb.ToString();
        }

        static int CountWords(string s)
        {
            if (string.IsNullOrEmpty(s)) return 0;
            int n = 0;
            bool inWord = false;
            foreach (char c in s)
            {
                bool w = !char.IsWhiteSpace(c);
                if (w && !inWord) n++;
                inWord = w;
            }
            return n;
        }

        static bool Pressed(InputAction a) => a != null && a.WasPressedThisFrame();
    }
}
