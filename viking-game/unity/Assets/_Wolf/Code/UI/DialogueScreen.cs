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
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class DialogueScreen : MonoBehaviour, IDialogueView, ICaptionView
    {
        VisualElement _root, _line, _choices, _options, _timer, _timerFill, _caption, _fade, _skip, _skipFill;
        Label _speaker, _tongue, _text, _prompt, _captionText;
        readonly List<VisualElement> _rows = new List<VisualElement>();
        readonly List<bool> _locked = new List<bool>();
        int _focus = -1;
        IDisposable _sub, _dates;
        VisualElement _dateCard;
        float _remaining, _dateFor;
        /// <summary>The date card holds the top of the screen: the boss bar waits for it.</summary>
        internal static bool DateShowing { get; private set; }
        /// <summary>A choice is open and the mouse is free for it.</summary>
        internal static bool Choosing { get; private set; }
        string _sequence;

        // Story bible section 2. Dates within a season are campaign anchors.
        static readonly (string sequence,int year,int month,int day,string place)[] Dates =
        {
            ("dlg_pro_start",867,10,6,"Haldwick"),
            ("dlg_pro_montage_871",871,7,6,"Sword training"),
            ("dlg_pro_montage_875",875,8,6,"The first raid"),
            ("dlg_ch01_start",882,12,21,"Yule"),
            ("dlg_ch01_holmgang",882,12,22,"The duel"),
            ("dlg_ch02_start",883,3,10,"The monastery raid"),
            ("dlg_ch03_start",883,4,18,"Homecoming"),
            ("ch03_spring_tide",883,4,20,"Spring tide"),
            ("dlg_ch04_start",883,6,24,"Midsummer"),
            ("dlg_ch04_dawn",883,6,25,"Jorvik"),
            ("dlg_ch05_start",883,8,14,"Ashby Ridge"),
            ("dlg_ch05_battle_morning",883,8,15,"Ashby Ford"),
            ("dlg_ch06_start",883,8,21,"Wessex"),
            ("dlg_ch07_start",883,9,27,"Cyneburh"),
            ("dlg_ch08_test",883,10,5,"The king’s errand"),
            ("dlg_ch09_board",883,12,22,"Christmas court"),
            ("dlg_ch09_ring",883,12,23,"Christmas court"),
            ("dlg_ch09_vigil",883,12,24,"Christmas Eve"),
            ("dlg_ch09_witan",883,12,25,"The Witan"),
            ("dlg_ch09_horns",883,12,28,"Cyneburh"),
            ("dlg_ch10_feast",884,1,5,"Twelfth Night"),
            ("dlg_ch10_dawn",884,1,6,"The western bank"),
            ("dlg_ch11_council",884,1,14,"Hartsey"),
            ("dlg_ch11_scouts",884,2,1,"Candlemas Eve"),
            ("dlg_ch12_arrow",884,2,26,"Hartsey landing"),
            ("dlg_ch12_thaw",884,3,12,"The ice goes out")
        };

        void OnSequence(in SequenceStarted e)
        {
            _sequence=e.Id;
            ShowDate(e.Id);
        }

        void ShowDate(string id)
        {
            if (_dateCard == null) return;
            for (int i=0; i<Dates.Length; i++)
            {
                var d=Dates[i];
                if (d.sequence!=id) continue;
                var calendar=new System.Globalization.JulianCalendar();
                DateTime Date(int k) => calendar.ToDateTime(Dates[k].year,Dates[k].month,Dates[k].day,0,0,0,0);
                var today=Date(i);
                string elapsed="";
                if (i>0)
                {
                    int last=i-1;
                    if (Dates[last].sequence=="ch03_spring_tide" && !Services.Get<StoryService>().State.Flag("cenwulf_sold").Truthy)
                        last--;
                    var previous=Date(last);
                    int months=(d.year-Dates[last].year)*12+d.month-Dates[last].month;
                    if (d.day<Dates[last].day) months--;
                    var parts=new List<string>();
                    void Add(int n,string unit) { if(n>0) parts.Add(n+" "+unit+(n==1?"":"s")); }
                    Add(months/12,"year");
                    Add(months%12,"month");
                    Add((today-calendar.AddMonths(previous,months)).Days,"day");
                    elapsed="   ·   "+string.Join(", ",parts)+" later";
                }
                string month=System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(d.month);
                _dateCard.Q<Label>("date-place").text=d.place+elapsed;
                _dateCard.Q<Label>("date-day").text=$"{today.DayOfWeek}, {d.day} {month} {d.year} AD";
                int chapter=Chapters.OpenedBy(id);
                string title=Chapters.Title(chapter);
                _dateCard.Q("date-chapter").EnableInClassList("dlg-hidden",title.Length==0);
                if(title.Length>0)
                {
                    _dateCard.Q<Label>("date-number").text=Chapters.Name(chapter);
                    _dateCard.Q<Label>("date-title").text=title;
                }
                _dateCard.RemoveFromClassList("dlg-hidden");
                _dateCard.style.opacity=0;
                _dateFor=_remaining=title.Length>0?6.5f:5;
                return;
            }
        }

        void Update()
        {
            if (_remaining<=0) return;
            // the pause menu, the journal and the map lie over the scene: the card waits behind them, unseen
            bool menu=Services.TryGet(out GameModeService modes) && modes.Has(GameMode.Menu);
            _dateCard.style.visibility=menu?Visibility.Hidden:Visibility.Visible;
            if (menu || AudioListener.pause) return;
            _remaining-=Time.unscaledDeltaTime;
            DateShowing=_remaining>0;
            if (_remaining<=0) _dateCard.AddToClassList("dlg-hidden");
            else _dateCard.style.opacity=Mathf.Clamp01(Mathf.Min(_remaining*1.4f,(_dateFor-_remaining)*2.5f));
        }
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
            _speaker = root.Q<Label>("speaker"); _tongue = root.Q<Label>("tongue"); _text = root.Q<Label>("text"); _prompt = root.Q<Label>("prompt");
            _captionText = root.Q<Label>("caption-text");
            _dateCard=root.Q("date-card");
            _dates=Services.Events.Subscribe<SequenceStarted>(OnSequence);
            _sub = Services.Events.Subscribe<SettingsChanged>(OnSettings);
            ApplySettings();
        }

        void OnDisable()
        {
            HideChoices();
            _dates?.Dispose();
            DateShowing=false;
            _remaining=0;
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
            if (_root != null) MenuKit.Spacing(_root);
            _hints = settings.Current.Gameplay.Hints;
            for (int i = 0; i <= (int)SubtitleSize.Huge; i++) _root?.EnableInClassList("dlg-size-" + i, i == (int)x.SubtitleSize);
            var bg = new Color(1f, 1f, 1f, x.SubtitleBackground / 100f); // the plate is already dark
            if(_captionText!=null)_captionText.style.fontSize=22+5*(int)x.SubtitleSize;
            _line.style.unityBackgroundImageTintColor = bg; // a player's value, so a runtime style (tech 5.15)
            if (_captionText != null) _captionText.style.unityBackgroundImageTintColor = bg; // captions are subtitles too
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
            _tongue.text = string.IsNullOrEmpty(line.Lang) ? "" : char.ToUpperInvariant(line.Lang[0]) + line.Lang.Substring(1);
            _speaker.text = line.Speaker ?? "";
            int hue=0;
            foreach(char c in _speaker.text)hue=(31*hue+c)%360;
            _speaker.style.color=Services.TryGet(out SettingsService cfg)&&cfg.Current.Gameplay.SpeakerColours
                ? new StyleColor(Color.HSVToRGB(hue/360f,.38f,1f)) : new StyleColor(StyleKeyword.Null);
            _speaker.style.display = !_speakerNames || string.IsNullOrEmpty(line.Speaker) ? DisplayStyle.None : DisplayStyle.Flex;
            _text.text = Emphasis(line.Text ?? "");
            Appear(_line);
        }

        /// <summary>Shows a hidden part with a short rise; one already up just stays.</summary>
        static void Appear(VisualElement e)
        {
            if (!e.ClassListContains("dlg-hidden")) return;
            if (!MenuKit.ReducedMotion)
            {
                e.AddToClassList("dlg-enter");
                e.schedule.Execute(() => e.RemoveFromClassList("dlg-enter")).StartingIn(20);
            }
            e.RemoveFromClassList("dlg-hidden");
        }

        public void HideLine() => _line?.AddToClassList("dlg-hidden");

        public void ShowChoices(string prompt, IReadOnlyList<ChoiceView> options, bool key, bool timed)
        {
            if (_choices == null) return;
            if (_sequence=="dlg_ch03_leave") ShowDate("ch03_spring_tide");
            _options.Clear();
            _rows.Clear();
            _locked.Clear();
            _prompt.text = prompt ?? "";
            _prompt.style.display = string.IsNullOrEmpty(prompt) ? DisplayStyle.None : DisplayStyle.Flex;
            _choices.EnableInClassList("dlg-key", key);
            _timer.style.display = timed ? DisplayStyle.Flex : DisplayStyle.None;
            SetTimer(1f);

            bool pad = Glyphs.UsingPad;
            for (int i = 0; i < options.Count; i++)
            {
                var o = options[i];
                int index = i;
                var row = new VisualElement();
                row.AddToClassList("dlg-option");
                row.EnableInClassList("dlg-option--locked", o.Locked);
                if (!pad) // the number keys pick an option; a pad only moves and confirms
                {
                    var num = new Label();
                    Glyphs.Put(num, (i + 1).ToString(), false);
                    num.AddToClassList("dlg-option-num");
                    row.Add(num);
                }
                var words = new VisualElement();
                words.AddToClassList("dlg-option-words");
                var text = new Label(o.Text);
                text.AddToClassList("dlg-option-text");
                words.Add(text);
                row.Add(words);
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
            Appear(_choices);
            if (Services.TryGet(out GameModeService modes)) modes.ChoiceMenuOpen = true;
            Choosing = true;
        }

        public void SetTimer(float share)
        {
            if (_timerFill != null) _timerFill.style.width = Length.Percent(Mathf.Clamp01(share) * 100f);
            _timer?.EnableInClassList("dlg-timer--short", share < .3f);
        }

        public void HideChoices()
        {
            _choices?.AddToClassList("dlg-hidden");
            if (Services.TryGet(out GameModeService modes)) modes.ChoiceMenuOpen = false;
            Choosing = false;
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

        static string Emphasis(string text)
        {
            if (!text.Contains("*")) return text;
            return System.Text.RegularExpressions.Regex.Replace(text, @"\*([^*]+)\*", "<i>$1</i>");
        }

        public void ShowCaption(string text)
        {
            if (_caption == null) return;
            _captionText.text = Emphasis(text);
            Appear(_caption);
        }

        public void HideCaption() => _caption?.AddToClassList("dlg-hidden");

        public void SetFade(string fade)
        {
            if (_fade == null) return;
            // A gentle wash leaves faces visible behind the captions.
            if (fade == "white" || fade == "red")
            {
                _fade.style.backgroundColor = fade == "white" ? new Color(.98f,.94f,.84f) : new Color(.42f,.035f,.017f);
                _fade.style.opacity = .42f;
            }
            else if (fade == "black" || fade == "out")
            {
                _fade.style.backgroundColor = Color.black;
                _fade.style.opacity = 1f;
            }
            else _fade.style.opacity = 0f;
        }

        public void SetSkipProgress(float share)
        {
            if (_skip == null) return;
            _skip.EnableInClassList("dlg-hidden", share < 0f);
            if (share >= 0f) _skipFill.style.width = Length.Percent(share * 100f);
        }
    }
}
