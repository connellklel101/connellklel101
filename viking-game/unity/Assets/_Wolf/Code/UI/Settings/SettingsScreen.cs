using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Wolf.Core;
using Wolf.Settings;
using Wolf.Settings.Unity;
using G = Wolf.Settings.GameSettings;

namespace Wolf.UI
{
    /// <summary>
    /// The settings screen (tech 5.15, 5.17), opened from the title and the pause menu. It edits a draft of the
    /// player's settings. Most changes apply live (throttled, since every apply writes profile.json); the display
    /// mode, monitor, resolution and refresh rate wait for Apply, then a 15 s "keep these?" countdown puts the old
    /// ones back unless confirmed. Input comes from the Menu map with this screen's own focus; UI Toolkit's widgets
    /// are never focusable here, so its own navigation can't move or step anything twice.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed partial class SettingsScreen : MonoBehaviour, ISettingsScreen
    {
        [Tooltip("WolfControls, the asset the game reads: its Menu map drives this screen and rebinding changes it.")]
        public InputActionAsset Controls;

        const float KeepSeconds = 15f, RepeatDelay = 0.4f, RepeatEvery = 0.09f, LiveEvery = 0.2f;
        static readonly string[] TabNames = { "Graphics", "Audio", "Gameplay", "Controls", "Accessibility" };
        static readonly string[] TabKeys = { G.GraphicsKey, G.AudioKey, G.GameplayKey, G.ControlsKey, G.AccessibilityKey };

        SettingsService _settings;
        G _draft;
        SettingsApplier _applier;
        VisualElement _screen, _tabs, _footer, _dialogLayer;
        ScrollView _body, _dialogList;
        Label _hint, _hintName, _dialogTitle, _dialogText;
        readonly List<Label> _tabLabels = new List<Label>();
        readonly List<SettingRow> _rows = new List<SettingRow>(), _dialogRows = new List<SettingRow>();
        SettingRow _footerRow;
        int _tab, _focus = -1, _pageFocus;
        bool _dialogOpen, _pushedMode, _menuWasOn, _liveDirty, _waitRelease;
        Action _dialogCancel, _onClosed;
        float _keepLeft = -1f, _liveAt, _navNext;
        int _navDir;
        InputActionMap _menu;
        InputAction _navigate, _submit, _cancel, _tabPrev, _tabNext;

        public bool IsOpen { get; private set; }
        List<SettingRow> Active => _dialogOpen ? _dialogRows : _rows;
        SettingRow Focused => _focus >= 0 && _focus < Active.Count ? Active[_focus] : null;

        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            _screen = root.Q("settings"); _tabs = root.Q("tabs"); _footer = root.Q("footer"); _dialogLayer = root.Q("dialog-layer");
            _body = root.Q<ScrollView>("body"); _dialogList = root.Q<ScrollView>("dialog-list");
            _hint = root.Q<Label>("hint"); _hintName = root.Q<Label>("hint-name"); _dialogTitle = root.Q<Label>("dialog-title"); _dialogText = root.Q<Label>("dialog-text");
            if (_screen == null) { Debug.LogWarning("[Settings] the UIDocument has no Settings.uxml"); return; }

            _tabs.Clear();
            _tabLabels.Clear();
            for (int i = 0; i < TabNames.Length; i++)
            {
                int index = i;
                var tab = new Label(TabNames[i]);
                tab.AddToClassList("wolf-tab");
                tab.RegisterCallback<ClickEvent>(_ => SwitchTab(index));
                _tabs.Add(tab);
                _tabLabels.Add(tab);
            }
            root.Q("tab-prev").RegisterCallback<ClickEvent>(_ => SwitchTab(_tab - 1));
            root.Q("tab-next").RegisterCallback<ClickEvent>(_ => SwitchTab(_tab + 1));
            BuildFooter();
            Glyphs.Legend(root.Q("keys"), Controls, ("Menu/Submit", "Select"), ("Menu/Cancel", "Back"));
            var prev = root.Q<Label>("tab-prev");
            var next = root.Q<Label>("tab-next");
            void Keys()
            {
                if (!IsOpen || _tabPrev == null || _tabNext == null) return;
                bool pad = Glyphs.UsingPad;
                Glyphs.Put(prev, Glyphs.Of(_tabPrev, pad), pad);
                Glyphs.Put(next, Glyphs.Of(_tabNext, pad), pad);
            }
            _tabs.schedule.Execute(Keys).Every(150);

            _menu = Controls != null ? Controls.FindActionMap("Menu") : null;
            if (_menu != null)
            {
                _navigate = _menu.FindAction("Navigate"); _submit = _menu.FindAction("Submit"); _cancel = _menu.FindAction("Cancel");
                _tabPrev = _menu.FindAction("TabPrev"); _tabNext = _menu.FindAction("TabNext");
            }
            else Debug.LogWarning("[Settings] no Controls asset with a Menu map: keyboard and gamepad can't drive the screen");
            Services.Register<ISettingsScreen>(this);
        }

        void OnDisable()
        {
            if (IsOpen) Close();
            Services.Unregister<ISettingsScreen>(this);
        }

        public void Open(Action onClosed)
        {
            if (IsOpen) return;
            if (_screen == null || !Services.TryGet(out _settings))
            {
                Debug.LogWarning("[Settings] can't open: no Settings.uxml or no SettingsService");
                onClosed?.Invoke();
                return;
            }
            _onClosed = onClosed;
            IsOpen = true;
            _applier = GetComponentInParent<SettingsApplier>();
            _draft = _settings.Current.Clone();
            // The row shows the run's own difficulty, so a change from it is one the applier sees (tech 5.18).
            if (!OnTitle) _draft.Gameplay.Difficulty = RunDifficulty();
            _pushedMode = Services.TryGet(out GameModeService modes);
            if (_pushedMode) modes.Push(GameMode.Menu);
            if (_menu != null) { _menuWasOn = _menu.enabled; _menu.Enable(); }
            _waitRelease = true; // the press that opened the screen must not act in it too
            MenuKit.Spacing(_screen.parent);
            _screen.RemoveFromClassList("wolf-hidden");
            // Take UI Toolkit's focus off the menu behind: its focused button would still take Enter and navigation.
            _screen.focusable = true;
            _screen.Focus();
            MenuKit.Enter(_screen.Q("frame"));
            ShowTab(0);
        }

        void Close()
        {
            _rebind?.Cancel();
            if (_keepLeft >= 0f) RevertDisplay(); // closed mid-countdown: unconfirmed is reverted
            HideDialog();
            if (_liveDirty) ApplyLive();
            _settings.Flush();
            if (_menu != null && !_menuWasOn) _menu.Disable();
            // a scene load since Open resets the stack, and Pop throws on the base mode
            if (_pushedMode && Services.TryGet(out GameModeService modes) && modes.Current == GameMode.Menu) modes.Pop(GameMode.Menu);
            _pushedMode = false;
            _screen.AddToClassList("wolf-hidden");
            IsOpen = false;
            var done = _onClosed;
            _onClosed = null;
            done?.Invoke();
        }

        void Update()
        {
            if (!IsOpen) return;
            float now = Time.unscaledTime;
            if (_keepLeft >= 0f)
            {
                _keepLeft -= Time.unscaledDeltaTime;
                if (_keepLeft <= 0f) { RevertDisplay(); HideDialog(); Cue(UiSound.Back); }
                else _dialogText.text = CountdownText();
            }
            if (_liveDirty && now >= _liveAt) ApplyLive();

            if (_rebind != null || _menu == null) return;
            if (_waitRelease)
            {
                if (_submit.IsPressed() || _cancel.IsPressed() || _navigate.ReadValue<Vector2>().sqrMagnitude > 0.25f) return;
                _waitRelease = false;
                _navDir = 0;
            }
            Navigate(now);
            if (_submit.WasPressedThisFrame()) Focused?.Press?.Invoke();
            else if (_cancel.WasPressedThisFrame()) Back();
            else if (_tabPrev.WasPressedThisFrame()) SwitchTab(_tab - 1);
            else if (_tabNext.WasPressedThisFrame()) SwitchTab(_tab + 1);
        }

        void Navigate(float now)
        {
            var v = _navigate.ReadValue<Vector2>();
            int dir = v.sqrMagnitude < 0.25f ? 0 : Mathf.Abs(v.y) >= Mathf.Abs(v.x) ? (v.y > 0f ? 1 : 2) : (v.x < 0f ? 3 : 4);
            if (dir == _navDir)
            {
                if (dir == 0 || now < _navNext) return;
                _navNext = now + RepeatEvery;
            }
            else
            {
                _navDir = dir;
                if (dir == 0) return;
                _navNext = now + RepeatDelay;
            }
            if (dir <= 2) MoveFocus(dir == 1 ? -1 : 1);
            else Focused?.Step?.Invoke(dir == 3 ? -1 : 1);
        }

        void Back()
        {
            if (_dialogOpen) { _dialogCancel?.Invoke(); return; }
            if (DisplayPending())
            {
                OpenDialog("Unsaved display changes", "Preview your new screen settings before leaving?", CancelDialog);
                DialogButtons(new[] { "Apply", "Discard", "Cancel" }, new Action[] {
                    () => { HideDialog(); ApplyDisplay(); }, Close, CancelDialog });
                return;
            }
            Cue(UiSound.Back);
            Close();
        }

        // ---- tabs, rows and focus ----

        void SwitchTab(int index)
        {
            if (!IsOpen || _dialogOpen) return;
            ShowTab(index);
            Cue(UiSound.Tab);
        }

        void ShowTab(int index)
        {
            _tab = (index % TabNames.Length + TabNames.Length) % TabNames.Length;
            for (int i = 0; i < _tabLabels.Count; i++) _tabLabels[i].EnableInClassList("wolf-tab--active", i == _tab);
            _body.Clear();
            _rows.Clear();
            _focus = -1;
            switch (_tab)
            {
                case 0: BuildGraphics(); break;
                case 1: BuildAudio(); break;
                case 2: BuildGameplay(); break;
                case 3: BuildControls(); break;
                default: BuildAccessibility(); break;
            }
            _rows.Add(_footerRow);
            RefreshAll();
            MenuKit.Enter(_body);
            _body.scrollOffset = Vector2.zero;
            Focus(0);
        }

        void MoveFocus(int delta)
        {
            int n = Active.Count;
            if (n == 0) return;
            Focus(((_focus + delta) % n + n) % n);
            Cue(UiSound.Move);
        }

        void Focus(int index)
        {
            var list = Active;
            Focused?.Root.RemoveFromClassList("wolf-row--focus");
            if (list.Count == 0) { _focus = -1; ShowHint(); return; }
            _focus = Mathf.Clamp(index, 0, list.Count - 1);
            var row = list[_focus];
            row.Root.AddToClassList("wolf-row--focus");
            var scroll = _dialogOpen ? _dialogList : _body;
            // Next frame: Unity 7's ScrollTo throws on rows built this frame (no layout yet).
            var target = row.Root;
            scroll.schedule.Execute(() => { if (scroll.contentContainer.Contains(target)) scroll.ScrollTo(target); });
            ShowHint();
        }

        void ShowHint()
        {
            var row = Focused;
            _hint.text = row?.Hint ?? "";
            _hintName.text = row?.Name ?? "";
            MenuKit.Show(_hintName, _hintName.text.Length > 0);
            _hint.EnableInClassList("wolf-hint--warn", row != null && row.Warn);
        }

        void RefreshAll()
        {
            if (_tab == 0)
            {
                _displays.Clear();
                Screen.GetDisplayLayout(_displays);
                RefreshOutput();
            }
            foreach (var row in _rows) row.Refresh?.Invoke();
            ShowHint();
        }

        void AddRow(SettingRow row)
        {
            _rows.Add(row);
            _body.Add(row.Root);
            Track(row);
        }

        /// <summary>The pointer focuses what it is over, as the stick would.</summary>
        void Track(SettingRow row) => row.Root.RegisterCallback<PointerEnterEvent>(_ =>
        {
            int i = Active.IndexOf(row);
            if (i < 0 || i == _focus) return;
            Focus(i);
            Cue(UiSound.Hover);
        });

        /// <summary>A row of cells (buttons, bindings): left/right picks a cell, Submit or a click presses it.
        /// A cell <paramref name="enabled"/> refuses is greyed and skipped.</summary>
        SettingRow Cells(VisualElement root, string hint, IList<VisualElement> cells, IList<Action> presses, Func<int, bool> enabled = null)
        {
            var row = new SettingRow(root, hint);
            int col = -1;
            bool On(int i) => enabled == null || enabled(i);
            void Show(int c)
            {
                if (col >= 0) cells[col].RemoveFromClassList("wolf-cell--focus");
                col = c;
                if (col >= 0) cells[col].AddToClassList("wolf-cell--focus");
            }
            row.Step = d =>
            {
                for (int k = 1; k <= cells.Count; k++)
                {
                    int c = ((col + d * k) % cells.Count + cells.Count) % cells.Count;
                    if (!On(c)) continue;
                    if (c != col) { Show(c); Cue(UiSound.Move); }
                    return;
                }
            };
            row.Press = () =>
            {
                if (col >= 0 && On(col)) presses[col]();
                else Cue(UiSound.Error);
            };
            row.Refresh = () =>
            {
                for (int i = 0; i < cells.Count; i++) cells[i].EnableInClassList("wolf-cell--off", !On(i));
                if (col >= 0 && On(col)) return;
                int first = -1;
                for (int i = 0; i < cells.Count && first < 0; i++) if (On(i)) first = i;
                Show(first);
            };
            for (int i = 0; i < cells.Count; i++)
            {
                int c = i;
                cells[i].AddToClassList("wolf-cell");
                cells[i].RegisterCallback<ClickEvent>(_ =>
                {
                    if (!On(c)) { Cue(UiSound.Error); return; }
                    int r = Active.IndexOf(row);
                    if (r >= 0) Focus(r);
                    Show(c);
                    presses[c]();
                });
            }
            row.Refresh();
            return row;
        }

        static Label ButtonCell(string text, bool primary = false)
        {
            var b = new Label(text);
            b.AddToClassList("wolf-button");
            if (primary) b.AddToClassList("wolf-button--primary");
            return b;
        }

        void BuildFooter()
        {
            _footer.Clear();
            var cells = new List<VisualElement> { ButtonCell("Apply", true), ButtonCell("Revert"), ButtonCell("Reset tab"), ButtonCell("Back") };
            foreach (var c in cells) _footer.Add(c);
            _footerRow = Cells(_footer, "Apply and Revert act on the display mode, monitor, resolution and refresh rate; everything else applies at once.",
                cells, new Action[] { ApplyDisplay, RevertPending, AskReset, Back }, i => i > 1 || (IsOpen && DisplayPending()));
            Track(_footerRow);
        }

        // ---- applying ----

        void Changed()
        {
            _draft.Clamp(); // also turns the preset to Custom when a detail option leaves it
            _liveDirty = true;
            RefreshAll();
        }

        void ApplyLive()
        {
            _liveDirty = false;
            _liveAt = Time.unscaledTime + LiveEvery;
            var next = _draft.Clone();
            CopyDisplay(_settings.Current.Graphics, next.Graphics); // the display waits for Apply
            _settings.Apply(next);
            MenuKit.Spacing(_screen.parent);
        }

        static void CopyDisplay(G.GraphicsSection from, G.GraphicsSection to)
        {
            to.Display = from.Display; to.Monitor = from.Monitor; to.MonitorName = from.MonitorName; to.Width = from.Width; to.Height = from.Height; to.RefreshHz = from.RefreshHz;
        }

        bool DisplayPending()
        {
            var a = _draft.Graphics; var b = _settings.Current.Graphics;
            return a.Display != b.Display || a.Monitor != b.Monitor || a.MonitorName != b.MonitorName || a.Width != b.Width || a.Height != b.Height || a.RefreshHz != b.RefreshHz;
        }

        void ApplyDisplay()
        {
            if (!DisplayPending()) return;
            if (_liveDirty) ApplyLive();
            if (!_applier) { Cue(UiSound.Error); return; }
            _displays.Clear();
            Screen.GetDisplayLayout(_displays);
            int index = MonitorIndex();
            if (index < 0)
            {
                RefreshAll();
                OpenDialog("Screen disconnected", "Select a connected monitor and try again.", CancelDialog);
                DialogButtons(new[] { "Back" }, new Action[] { CancelDialog });
                return;
            }
            Gx.Monitor = index;
            Gx.MonitorName = _displays[index].name;
            _applier.ApplyDisplay(_draft.Clone().Graphics);
            Cue(UiSound.Confirm);
            _keepLeft = KeepSeconds;
            OpenDialog("Keep these settings?", CountdownText(), RevertAndHide);
            DialogButtons(new[] { "Keep and save", "Revert" }, new Action[] { KeepDisplay, RevertAndHide });
        }

        string CountdownText() => Gx.MonitorName + "  •  " + DisplayModes[(int)Gx.Display] +
            "  •  Reverting in " + Mathf.CeilToInt(_keepLeft) + " s";

        void KeepDisplay()
        {
            if (_applier.Moving) return;
            if (!TargetScreen().Equals(Screen.mainWindowDisplayInfo) || MonitorIndex()<0)
            {
                RevertAndHide();
                return;
            }
            _keepLeft = -1f;
            _settings.Apply(_draft);
            HideDialog();
            Cue(UiSound.Confirm);
            RefreshAll();
        }

        void RevertDisplay()
        {
            _keepLeft = -1f;
            CopyDisplay(_settings.Current.Graphics, Gx);
            if (_applier) _applier.ApplyDisplay(_settings.Current.Graphics);
            RefreshAll();
        }

        void RevertAndHide()
        {
            RevertDisplay();
            HideDialog();
            Cue(UiSound.Back);
        }

        /// <summary>The footer's Revert: drops display changes not applied yet.</summary>
        void RevertPending()
        {
            CopyDisplay(_settings.Current.Graphics, _draft.Graphics);
            RefreshAll();
            Cue(UiSound.Back);
        }

        void AskReset()
        {
            Cue(UiSound.Select);
            OpenDialog("Reset " + TabNames[_tab] + "?", "Every option on this tab goes back to its default.", CancelDialog);
            DialogButtons(new[] { "Cancel", "Reset" }, new Action[] { CancelDialog, ResetTab }); // Cancel first: the safe default
        }

        void ResetTab()
        {
            HideDialog();
            string key = TabKeys[_tab];
            if (key == G.ControlsKey)
            {
                if (Controls != null) Rebinds.ResetAll(Controls);
                _draft.Controls.Bindings = "";
            }
            else
            {
                var keep = _draft.Gameplay.Difficulty; // a reset never changes the run's difficulty (tech 5.18)
                var only = new Wolf.Save.JsonObject();
                only[key] = G.Defaults().ToJson()[key];
                _draft.Read(only);
                _draft.Gameplay.Difficulty = keep;
            }
            Changed();
            ShowTab(_tab);
            Focus(_rows.Count - 1);
            Cue(UiSound.Confirm);
        }

        // ---- the dialog: choice lists, confirms, the countdown, the rebind prompt ----

        void OpenDialog(string title, string text, Action cancel)
        {
            HideDialog();
            _pageFocus = _focus;
            _dialogOpen = true;
            _focus = -1;
            _dialogTitle.text = title;
            _dialogText.text = text ?? "";
            _dialogText.EnableInClassList("wolf-hidden", string.IsNullOrEmpty(text));
            _dialogCancel = cancel;
            _dialogLayer.RemoveFromClassList("wolf-hidden");
            MenuKit.Enter(_dialogLayer.Q("dialog"));
        }

        void HideDialog()
        {
            if (!_dialogOpen) return;
            _dialogOpen = false;
            _dialogLayer.AddToClassList("wolf-hidden");
            _dialogRows.Clear();
            _dialogList.Clear();
            _dialogCancel = null;
            _focus = _pageFocus;
            ShowHint();
        }

        void CancelDialog()
        {
            HideDialog();
            Cue(UiSound.Back);
        }

        void AddDialogRow(SettingRow row)
        {
            _dialogRows.Add(row);
            _dialogList.Add(row.Root);
            Track(row);
        }

        /// <summary>A row of dialog buttons, the first focused.</summary>
        void DialogButtons(string[] labels, Action[] presses)
        {
            var root = new VisualElement();
            root.AddToClassList("wolf-dialog__buttons");
            var cells = new List<VisualElement>();
            foreach (var l in labels) { var b = ButtonCell(l, cells.Count == 0); cells.Add(b); root.Add(b); }
            AddDialogRow(Cells(root, "", cells, presses));
            Focus(_dialogRows.Count - 1);
        }

        void OpenChoice(string title, string[] names, int current, Func<int, bool> allowed, Action<int> pick)
        {
            Cue(UiSound.Select);
            OpenDialog(title, null, CancelDialog);
            int focus = 0;
            for (int i = 0; i < names.Length; i++)
            {
                if (allowed != null && !allowed(i)) continue;
                int index = i;
                var line = new VisualElement();
                line.AddToClassList("wolf-row");
                line.EnableInClassList("wolf-row--selected", i == current);
                var label = new Label(names[i]);
                label.AddToClassList("wolf-row__label");
                line.Add(label);
                var row = new SettingRow(line, "");
                row.Press = () => { HideDialog(); pick(index); Cue(UiSound.Select); };
                line.RegisterCallback<ClickEvent>(_ => row.Press());
                if (i == current) focus = _dialogRows.Count;
                AddDialogRow(row);
            }
            Focus(focus);
        }

        static void Cue(UiSound sound)
        {
            if (Services.TryGet(out UiSounds sounds)) sounds.Play(sound);
        }
    }
}
