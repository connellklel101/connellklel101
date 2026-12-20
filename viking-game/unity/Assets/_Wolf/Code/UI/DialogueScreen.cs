using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Wolf.Cinematics;
using Wolf.Core;
using Wolf.Settings;
using Wolf.Story.Unity;

namespace Wolf.UI
{
    /// <summary>
    /// The dialogue screen (tech 5.7.2, 5.7.4, 5.15): subtitles with speaker and tongue, the choice list with its
    /// timer and locked options, cutscene captions, fades and the hold-to-skip bar. It only shows what it is told, as
    /// the player's subtitle settings and hint level (tech 5.17) say.
    /// shortcut: Subtitles off hides nothing yet: every line is text only (no voice-over), so hiding it would lose it;
    /// hide voiced lines once DialogueLine says which are voiced.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class DialogueScreen : MonoBehaviour, IDialogueView, ICaptionView
    {
        // --iron-soft's colour: the subtitle background setting sets only its opacity
        static readonly Color LineBackground = new Color(20f / 255f, 22f / 255f, 25f / 255f);

        VisualElement _root, _line, _choices, _options, _timer, _timerFill, _caption, _fade, _skip, _skipFill;
        Label _speaker, _text, _prompt, _captionText;
        readonly List<VisualElement> _rows = new List<VisualElement>();
        readonly List<bool> _locked = new List<bool>();
        int _focus = -1;
        IDisposable _sub;
        bool _speakerNames = true, _langTags = true;
        HintLevel _hints = HintLevel.Subtle;

        public event Action<int> Chosen;
        public int Focused => _focus;

        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            _root = root.Q("root");
            _line = root.Q("line"); _choices = root.Q("choices"); _options = root.Q("options");
            _timer = root.Q("timer"); _timerFill = root.Q("timer-fill"); _caption = root.Q("caption");
            _fade = root.Q("fade"); _skip = root.Q("skip"); _skipFill = root.Q("skip-fill");
            _speaker = root.Q<Label>("speaker"); _text = root.Q<Label>("text"); _prompt = root.Q<Label>("prompt");
            _captionText = root.Q<Label>("caption-text");
            _sub = Services.Events.Subscribe<SettingsChanged>(OnSettings);
            ApplySettings();
        }

        void OnDisable()
        {
            _sub?.Dispose();
            _sub = null;
        }

        void OnSettings(in SettingsChanged e)
        {
            if (e.Section == GameSettings.AccessibilityKey || e.Section == GameSettings.GameplayKey) ApplySettings();
        }

        void ApplySettings()
        {
            if (_line == null || !Services.TryGet(out SettingsService settings)) return;
            var x = settings.Current.Accessibility;
            _speakerNames = x.SpeakerNames;
            _langTags = x.LanguageTags;
            _hints = settings.Current.Gameplay.Hints;
            for (int i = 0; i <= (int)SubtitleSize.Huge; i++) _root?.EnableInClassList("dlg-size-" + i, i == (int)x.SubtitleSize);
            var bg = LineBackground;
            bg.a = x.SubtitleBackground / 100f;
            _line.style.backgroundColor = bg; // a player's value, so a runtime style (tech 5.15)
            if (_captionText != null) _captionText.style.backgroundColor = bg; // captions are subtitles too
            if (!_speakerNames) _speaker.style.display = DisplayStyle.None;
        }

        public void ShowLine(in DialogueLine line)
        {
            if (_line == null) return;
            _line.RemoveFromClassList("lang-norse");
            _line.RemoveFromClassList("lang-english");
            _line.RemoveFromClassList("lang-latin");
            if (_langTags && !string.IsNullOrEmpty(line.Lang)) _line.AddToClassList("lang-" + line.Lang);
            _line.EnableInClassList("dlg-thought", line.Thought);
            _speaker.text = line.Speaker ?? "";
            _speaker.style.display = !_speakerNames || string.IsNullOrEmpty(line.Speaker) ? DisplayStyle.None : DisplayStyle.Flex;
            _text.text = line.Text ?? "";
            _line.RemoveFromClassList("dlg-hidden");
        }

        public void HideLine() => _line?.AddToClassList("dlg-hidden");

        public void ShowChoices(string prompt, IReadOnlyList<ChoiceView> options, bool key, bool timed)
        {
            if (_choices == null) return;
            _options.Clear();
            _rows.Clear();
            _locked.Clear();
            _prompt.text = prompt ?? "";
            _prompt.style.display = string.IsNullOrEmpty(prompt) ? DisplayStyle.None : DisplayStyle.Flex;
            _choices.EnableInClassList("dlg-key", key);
            _timer.style.display = timed ? DisplayStyle.Flex : DisplayStyle.None;
            SetTimer(1f);

            for (int i = 0; i < options.Count; i++)
            {
                var o = options[i];
                int index = i;
                var row = new VisualElement();
                row.AddToClassList("dlg-option");
                row.EnableInClassList("dlg-option--locked", o.Locked);
                var num = new Label((i + 1).ToString());
                num.AddToClassList("dlg-option-num");
                var text = new Label(o.Text);
                text.AddToClassList("dlg-option-text");
                row.Add(num);
                row.Add(text);
                // shortcut: Subtle and Full show the same hint (Subtle dimmer) until the Saga gives choices two hint levels
                if (_hints != HintLevel.Off && !string.IsNullOrEmpty(o.Hint))
                {
                    var hint = new Label(o.Hint);
                    hint.AddToClassList("dlg-option-hint");
                    hint.EnableInClassList("dlg-option-hint--subtle", _hints == HintLevel.Subtle);
                    row.Add(hint);
                }
                if (o.Locked && !string.IsNullOrEmpty(o.LockReason))
                {
                    var reason = new Label(o.LockReason);
                    reason.AddToClassList("dlg-option-reason");
                    row.Add(reason);
                }
                row.RegisterCallback<ClickEvent>(_ => Pick(index));
                row.RegisterCallback<PointerEnterEvent>(_ => Focus(index));
                _options.Add(row);
                _rows.Add(row);
                _locked.Add(o.Locked);
            }
            _focus = -1;
            MoveFocus(1);
            _choices.RemoveFromClassList("dlg-hidden");
        }

        public void SetTimer(float share)
        {
            if (_timerFill != null) _timerFill.style.width = Length.Percent(Mathf.Clamp01(share) * 100f);
        }

        public void HideChoices()
        {
            _choices?.AddToClassList("dlg-hidden");
            _rows.Clear();
            _locked.Clear();
            _focus = -1;
        }

        public void MoveFocus(int delta)
        {
            if (_rows.Count == 0) return;
            int i = _focus;
            for (int tries = 0; tries < _rows.Count; tries++)
            {
                i = ((i < 0 ? (delta > 0 ? -1 : 0) : i) + delta + _rows.Count) % _rows.Count;
                if (!_locked[i]) { Focus(i); return; }
            }
        }

        /// <summary>Chooses the focused option (Submit) or a numbered one (1-4).</summary>
        public void Pick(int index)
        {
            if (index < 0 || index >= _rows.Count || _locked[index]) return;
            Chosen?.Invoke(index);
        }

        void Focus(int index)
        {
            if (_focus >= 0 && _focus < _rows.Count) _rows[_focus].RemoveFromClassList("dlg-option--focus");
            _focus = index;
            if (_focus >= 0 && _focus < _rows.Count) _rows[_focus].AddToClassList("dlg-option--focus");
        }

        // ---- ICaptionView (placeholder cutscenes) ----

        public void ShowCaption(string text)
        {
            if (_caption == null) return;
            _captionText.text = text;
            _caption.RemoveFromClassList("dlg-hidden");
        }

        public void HideCaption() => _caption?.AddToClassList("dlg-hidden");

        public void SetFade(float black)
        {
            if (_fade != null) _fade.style.opacity = Mathf.Clamp01(black);
        }

        public void SetSkipProgress(float share)
        {
            if (_skip == null) return;
            _skip.EnableInClassList("dlg-hidden", share < 0f);
            if (share >= 0f) _skipFill.style.width = Length.Percent(share * 100f);
        }
    }
}
