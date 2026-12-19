using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Wolf.Cinematics;
using Wolf.Story.Unity;

namespace Wolf.UI
{
    /// <summary>
    /// The dialogue screen (tech 5.7.2, 5.7.4, 5.15): subtitles with speaker and tongue, the choice list with its
    /// timer and locked options, cutscene captions, fades and the hold-to-skip bar. It only shows what it is told.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class DialogueScreen : MonoBehaviour, IDialogueView, ICaptionView
    {
        VisualElement _line, _choices, _options, _timer, _timerFill, _caption, _fade, _skip, _skipFill;
        Label _speaker, _text, _prompt, _captionText;
        readonly List<VisualElement> _rows = new List<VisualElement>();
        readonly List<bool> _locked = new List<bool>();
        int _focus = -1;

        public event Action<int> Chosen;
        public int Focused => _focus;

        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            _line = root.Q("line"); _choices = root.Q("choices"); _options = root.Q("options");
            _timer = root.Q("timer"); _timerFill = root.Q("timer-fill"); _caption = root.Q("caption");
            _fade = root.Q("fade"); _skip = root.Q("skip"); _skipFill = root.Q("skip-fill");
            _speaker = root.Q<Label>("speaker"); _text = root.Q<Label>("text"); _prompt = root.Q<Label>("prompt");
            _captionText = root.Q<Label>("caption-text");
        }

        public void ShowLine(in DialogueLine line)
        {
            if (_line == null) return;
            _line.RemoveFromClassList("lang-norse");
            _line.RemoveFromClassList("lang-english");
            _line.RemoveFromClassList("lang-latin");
            if (!string.IsNullOrEmpty(line.Lang)) _line.AddToClassList("lang-" + line.Lang);
            _line.EnableInClassList("dlg-thought", line.Thought);
            _speaker.text = line.Speaker ?? "";
            _speaker.style.display = string.IsNullOrEmpty(line.Speaker) ? DisplayStyle.None : DisplayStyle.Flex;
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
                if (!string.IsNullOrEmpty(o.Hint))
                {
                    var hint = new Label(o.Hint);
                    hint.AddToClassList("dlg-option-hint");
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
