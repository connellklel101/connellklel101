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

        internal bool Voiced => !AutoAdvance || ReadingWpm <= 1000;
        readonly DialogueVoice _voice = new DialogueVoice();
        void OnDisable() => _voice.Stop();
        void LateUpdate()
        {
            _voice.Tick();
            if(_wait==Wait.Line && _voice.Speaking && Services.TryGet(out SettingsService cfg) && !cfg.Current.Accessibility.Subtitles)
                _view?.HideLine();
        }

        SagaProgram _program;
        SagaRunner _runner;
        StoryService _story;
        IDialogueView _view;
        readonly List<IEncounterHost> _hosts = new List<IEncounterHost>();
        readonly List<IBeatHost> _beatHosts = new List<IBeatHost>();
        readonly HashSet<string> _seenCutscenes = new HashSet<string>();
        readonly List<int> _shownToRunner = new List<int>();
        readonly List<ChoiceView> _shown = new List<ChoiceView>();
        InputAction _advance, _navigate, _submit, _skip;
        readonly InputAction[] _numbers = new InputAction[4];

        enum Wait { None, Line, Choice, Encounter, Cutscene, Beat, Stopped }
        Wait _wait = Wait.Stopped;
        float _lineLeft, _choiceLeft, _choiceTime, _choiceShownAt;
        int _defaultShown = -1;
        bool _inDialogue;
        string _choiceSequence = "";

        public bool Running => _wait != Wait.Stopped;
        public SagaProgram Program => _program ?? (_program = Build());
        public string CurrentSequence => _runner != null ? _runner.CurrentSequence : null;
        /// <summary>Where the last checkpoint resumes (SagaValidator.ResumeOf): its sequence, or the goto's after it.</summary>
        public string CheckpointSequence { get; private set; }
        /// <summary>The beat the story waits on in the world, or null.</summary>
        public string WaitingBeat { get; private set; }

        public void AddEncounterHost(IEncounterHost host) { if (!_hosts.Contains(host)) _hosts.Add(host); }
        public void RemoveEncounterHost(IEncounterHost host) => _hosts.Remove(host);
        public void AddBeatHost(IBeatHost host) { if (!_beatHosts.Contains(host)) _beatHosts.Add(host); }
        public void RemoveBeatHost(IBeatHost host) => _beatHosts.Remove(host);

        /// <summary>Leaves the beat the story waits on for another sequence (walking up to someone in the hall picks the
        /// talk the beat's choice would have). Only while a beat waits; false otherwise.</summary>
        public bool Jump(string sequence)
        {
            if (_wait != Wait.Beat || string.IsNullOrEmpty(sequence)) return false;
            WaitingBeat = null;
            _wait = Wait.None;
            _runner.Start(sequence);
            return true;
        }

        public string LastLineId { get; private set; }
        public string LastSpeaker { get; private set; }
        public bool WaitingChoice => _wait == Wait.Choice;

        /// <summary>Picks the <paramref name="shownIndex"/>th shown option of the choice on screen, as a click would.</summary>
        public void Choose(int shownIndex) => OnChosen(shownIndex);

        /// <summary>Stops the run where it is (the level is being left); nothing more of it plays.</summary>
        public void Halt()
        {
            _runner?.Halt(); // also stops a Next() that is entering the sequence which called this
            LeaveDialogue();
            WaitingBeat = null;
            _wait = Wait.Stopped;
        }

        void Awake()
        {
            _view = View as IDialogueView;
            if (_view != null) _view.Chosen += OnChosen;
            if (Timeline != null) Timeline.Dialogue = this;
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
            _voice.Stop();
            _story = Services.Get<StoryService>();
            LastLineId = LastSpeaker = null;
            _runner = new SagaRunner(Program, _story.State);
            _runner.SequenceEntered += id => Services.Events.Raise(new SequenceStarted(id));
            WaitingBeat = null;
            _wait = Wait.None;
            _runner.Start(sequence);
        }

        void Update()
        {
            switch (_wait)
            {
                case Wait.Line:
                    _lineLeft -= Time.unscaledDeltaTime;
                    if (Pressed(_advance) || (AutoAdvance && _lineLeft <= 0f && !_voice.Busy)) { _voice.Stop(); _view?.HideLine(); _wait = Wait.None; }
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
            if (_wait == Wait.Stopped) return; // entering this step's sequence halted the run (the level was left)
            switch (e.Kind)
            {
                case SagaEventKind.Line:
                {
                    var l = e.Line;
                    if (l.Speaker == "narrator") break;
                    LastLineId = l.LineId;
                    LastSpeaker = l.Speaker;
                    EnterDialogue();
                    string text = Fill(l.Text);
                    ShowLine(new DialogueLine(SpeakerName(l.Speaker, l.Name), text, l.Lang, false));
                    // Accelerated story traversal skips audio as well as reading time.
                    if (Voiced)
                    {
                        var clip = l.LineId!=null && l.LineId.StartsWith("pro_") ? Resources.Load<AudioClip>("Haldwick/" + l.LineId) : null;
                        _voice.Start(transform,l.Speaker,text,recording:clip);
                    }
                    break;
                }
                case SagaEventKind.Think:
                case SagaEventKind.Stage:
                    // Directions and inner narration never interrupt play or enter the transcript.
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
                    CheckpointSequence = SagaValidator.ResumeOf(Program.Find(e.Sequence), e.Statement) ?? e.Sequence;
                    Services.Events.Raise(new CheckpointReached(e.Command.Id));
                    break;
                case SagaEventKind.Chapter:
                    Wolf.Session.SessionFlow.ArchiveChapter(e.Command.Id,e.Sequence);
                    Services.Events.Raise(new ChapterStarted(e.Command.Id));
                    break;
                case SagaEventKind.Beat:
                    StartBeat(e.Command); // the mission director runs it in the world (5.7.6); with none, it passes through
                    break;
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
            _story.State.RecordLine(line.Speaker,line.Text);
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
            bool changesStory=false;
            foreach(var option in c.Options)
                if(option.Effects!=null || option.Body.Exists(step=>step is EffectsStatement)){changesStory=true;break;}
            bool turningPoint=c.Key || changesStory || e.Sequence is "dlg_ch10_fires" or "dlg_ch11_informer" or "dlg_ch11_council" or "dlg_ch11_boats" or "dlg_ch10_bank" or "dlg_ch12_truth";
            _view?.ShowChoices((turningPoint?"Permanent decision  •  ":"")+Fill(c.Prompt), _shown, turningPoint, timed);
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
            _story.State.RecordLine(_story.State.PlayerName,_shown[shownIndex].Text);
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

        void StartBeat(CommandStatement beat)
        {
            foreach (var h in _beatHosts)
            {
                if (!h.Handles(beat.Id)) continue;
                LeaveDialogue();
                _wait = Wait.Beat;
                WaitingBeat = beat.Id;
                string id = beat.Id;
                h.Begin(id, beat.Args, () =>
                {
                    if (_wait != Wait.Beat || WaitingBeat != id) return;
                    WaitingBeat = null;
                    _wait = Wait.None;
                });
                return;
            }
            Debug.Log("[Saga] beat " + beat.Id + " passes through: no host plays it here");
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
            _voice.Stop();
            _view?.HideLine();
            _view?.HideChoices();
            if (Services.TryGet<GameModeService>(out var modes) && modes.Current == GameMode.Dialogue) modes.Pop(GameMode.Dialogue);
        }

        void Stop(string sequence)
        {
            LeaveDialogue();
            WaitingBeat = null;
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
