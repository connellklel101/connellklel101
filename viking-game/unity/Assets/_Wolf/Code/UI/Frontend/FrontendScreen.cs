using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Wolf.Combat;
using Wolf.Core;
using Wolf.Session;
using Wolf.Settings;

namespace Wolf.UI
{
    using Shot = Wolf.Cinematics.TitleVoyage.Shot;

    /// <summary>
    /// The title screen (tech 5.15): Continue, New Game (difficulty, 5.18), Load, Settings, Credits, Quit. Pages are
    /// shown one at a time; Cancel goes back one page. A start fades the title music out before the scene changes.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class FrontendScreen : MonoBehaviour
    {
        public InputActionAsset Controls;
        public VisualTreeAsset ConfirmDialogTree;
        public Wolf.Cinematics.TitleVoyage Voyage;
        [Tooltip("Seconds the start sound and the music's fade get before the scene loads.")] public float LeaveSeconds = 1.4f;
        public float CreditsSpeed = 45f;

        const string CantLoad = "That save could not be loaded.", CantStart = "The saga could not be started.";

        VisualElement _root, _title, _new, _load, _credits, _page;
        Button _continue, _newGame, _loadButton, _settings, _creditsButton, _quit, _valhalla;
        ScrollView _slots, _creditsScroll;
        Label _noSaves, _latestText;
        ConfirmDialog _confirm;
        InputAction _cancel;
        SlotInfo _latest;
        Button _returnTo;
        bool _leaving, _inSettings, _pushedMenu;

        void OnEnable()
        {
            _root = GetComponent<UIDocument>().rootVisualElement.Q("root");
            _root.Q("shade").generateVisualContent += DrawShade;
            _title = _root.Q("page-title"); _new = _root.Q("page-new"); _load = _root.Q("page-load"); _credits = _root.Q("page-credits");
            _slots = _root.Q<ScrollView>("slots"); _creditsScroll = _root.Q<ScrollView>("credits-scroll"); _noSaves = _root.Q<Label>("no-saves"); _latestText = _root.Q<Label>("latest");
            _continue = _root.Q<Button>("continue"); _newGame = _root.Q<Button>("new-game"); _loadButton = _root.Q<Button>("load");
            _settings = _root.Q<Button>("settings"); _creditsButton = _root.Q<Button>("credits"); _quit = _root.Q<Button>("quit");
            _confirm = new ConfirmDialog(_root, ConfirmDialogTree);
            MenuKit.MoveSounds(_root);

            MenuKit.Wire(_continue, () => { if (_latest != null) Leave(() => SessionFlow.Load(_latest.Slot), CantLoad); }, null);
            MenuKit.Wire(_newGame, () => Open(_new, _newGame));
            MenuKit.Wire(_loadButton, () => Open(_load, _loadButton));
            MenuKit.Wire(_settings, OpenSettings);
            MenuKit.Wire(_creditsButton, () => Open(_credits, _creditsButton));
            MenuKit.Wire(_quit, () => _confirm.Ask("Leave the game?", "Quit", "Stay", SessionFlow.QuitGame));
            MenuKit.Show(_quit, SessionFlow.CanQuit);
            foreach (var back in new[] { "new-back", "load-back", "credits-back" }) MenuKit.Wire(_root.Q<Button>(back), Back, UiSound.Back);

            WireDifficulty("diff-skald", Difficulty.Skald);
            WireDifficulty("diff-warrior", Difficulty.Warrior);
            WireDifficulty("diff-berserker", Difficulty.Berserker);
            _valhalla = WireDifficulty("diff-valhalla", Difficulty.Valhalla);

            if (Controls != null)
            {
                var menu = Controls.FindActionMap("Menu", true);
                _cancel = menu.FindAction("Cancel", true);
                menu.Enable();
            }
            Glyphs.Legend(_root.Q("keys"), Controls, ("Menu/Submit", "Select"), ("Menu/Cancel", "Back"));
            RefreshTitle();
            Show(_title, _latest != null ? _continue : _newGame);
        }

        // Keep the title legible over the sky while leaving the sail and prow in daylight.
        static void DrawShade(MeshGenerationContext context)
        {
            var area = context.visualElement.contentRect;
            var mesh = context.Allocate(6,12);
            void Column(float x, byte opacity)
            {
                var colour = new Color32(6,14,22,opacity);
                mesh.SetNextVertex(new Vertex { position = new Vector3(x,0,Vertex.nearZ), tint = colour });
                mesh.SetNextVertex(new Vertex { position = new Vector3(x,area.height,Vertex.nearZ), tint = colour });
            }
            Column(0,232);
            Column(area.width*.28f,196);
            Column(area.width*.56f,0);
            for(ushort i=0;i<=2;i+=2)
            {
                mesh.SetNextIndex(i);mesh.SetNextIndex((ushort)(i+2));mesh.SetNextIndex((ushort)(i+1));
                mesh.SetNextIndex((ushort)(i+1));mesh.SetNextIndex((ushort)(i+2));mesh.SetNextIndex((ushort)(i+3));
            }
        }

        void Start()
        {
            // Start, not OnEnable: SessionFlow resets the mode stack once the load that brought us here completes.
            if (Services.TryGet(out GameModeService modes) && modes.Current != GameMode.Menu) { modes.Push(GameMode.Menu); _pushedMenu = true; }
            if (Services.TryGet(out UiSounds sounds)) sounds.PlayMusic(sounds.FadeInSeconds); // the shell's: it outlives this scene
        }

        void OnDestroy()
        {
            if (_pushedMenu && Services.TryGet(out GameModeService modes) && modes.Current == GameMode.Menu) modes.Pop(GameMode.Menu);
        }

        void Update()
        {
            if (_leaving || _inSettings) return;
            if (_cancel != null && _cancel.WasPressedThisFrame())
            {
                if (_confirm.IsOpen) _confirm.Cancel();
                else if (_page != _title) { MenuKit.Sound(UiSound.Back); Back(); }
            }
            if (_page == _credits)
            {
                var offset = _creditsScroll.scrollOffset;
                offset.y += CreditsSpeed * Time.unscaledDeltaTime;
                _creditsScroll.scrollOffset = offset; // clamped by the ScrollView at the end
                FadeCredits();
            }
        }

        /// <summary>Each line comes up out of the dark at the foot of the roll and goes back into it at the top.</summary>
        void FadeCredits()
        {
            float from = _creditsScroll.worldBound.yMin, height = _creditsScroll.worldBound.height;
            if (!(height > 0f)) return;
            var lines = _creditsScroll.contentContainer;
            for (int i = 0; i < lines.childCount; i++)
            {
                var line = lines[i];
                float at = (line.worldBound.center.y - from) / height;
                line.style.opacity = Mathf.Clamp01(Mathf.Min(at - .02f, .98f - at) * 7f); // moves every frame, so a runtime style
            }
        }

        // ---- pages ----

        void Open(VisualElement page, Button from)
        {
            _returnTo = from;
            if (page == _load) BuildSlots();
            if (page == _new) RefreshDifficulty();
            if (page == _credits) _creditsScroll.scrollOffset = Vector2.zero;
            Show(page, page == _new ? _root.Q<Button>(DifficultyRow(CurrentDifficulty())) : page == _load ? FirstButton(_slots) ?? _root.Q<Button>("load-back") : _root.Q<Button>("credits-back"));
        }

        void Back()
        {
            if (_page == _title) return;
            RefreshTitle();
            Show(_title, _returnTo != null && _returnTo.resolvedStyle.display != DisplayStyle.None ? _returnTo : _newGame);
        }

        void Show(VisualElement page, VisualElement focus)
        {
            foreach (var p in new[] { _title, _new, _load, _credits }) MenuKit.Show(p, p == page);
            _page = page;
            _root.EnableInClassList("fe-inner",page != _title);
            _root.EnableInClassList("wolf-still", MenuKit.ReducedMotion);
            MenuKit.Spacing(_root);
            MenuKit.Enter(page, page == _title ? page.Q(className: "fe-menu") : page == _new ? page.Q("sagas") : page == _load ? _slots.contentContainer : null);
            Film(page == _new ? Shot.NewGame : page == _load ? Shot.Load : page == _credits ? Shot.Credits : Shot.Title);
            MenuKit.FocusSoon(focus);
        }

        void Film(Shot shot) { if (Voyage != null) Voyage.Show(shot); }

        void RefreshTitle()
        {
            _latest = SessionFlow.Latest();
            MenuKit.Show(_continue, _latest != null);
            if (_latest != null) _latestText.text = Joined("  •  ", Chapters.Full(_latest.Chapter), Chapters.Place(_latest.LastHub), Chapters.Played(_latest.Seconds));
            MenuKit.Show(_loadButton, SessionFlow.Slots().Count > 0); // nothing to load: no dead-end page
        }

        // ---- new game ----

        Button WireDifficulty(string name, Difficulty d)
        {
            var row = _root.Q<Button>(name);
            MenuKit.Wire(row, () => Pick(d), d == Difficulty.Valhalla ? UiSound.Select : (UiSound?)null);
            return row;
        }

        void RefreshDifficulty()
        {
            bool open = Services.TryGet(out SettingsService s) && s.Profile.ValhallaUnlocked;
            _valhalla.SetEnabled(open);
            _valhalla.EnableInClassList("fe-diff--warn", open);
            _valhalla.Q<Label>("valhalla-text").text = open
                ? "One life. Death ends the run, and there is no reload."
                : "Locked. Finish the saga once to walk this road.";
        }

        void Pick(Difficulty d)
        {
            if (d != Difficulty.Valhalla) { Leave(() => SessionFlow.NewGame(d), CantStart); return; }
            _confirm.Ask("In Valhalla, death ends the run for good. Begin anyway?", "Begin", "Back", () => Leave(() => SessionFlow.NewGame(d), CantStart));
        }

        static Difficulty CurrentDifficulty()
        {
            if (!Services.TryGet(out SettingsService s)) return Difficulty.Warrior;
            var d = s.Current.Gameplay.Difficulty;
            return d == Difficulty.Valhalla && !s.Profile.ValhallaUnlocked ? Difficulty.Warrior : d;
        }

        static string DifficultyRow(Difficulty d) => "diff-" + d.ToString().ToLowerInvariant();

        // ---- load ----

        void BuildSlots()
        {
            _slots.Clear();
            var slots = SessionFlow.Slots();
            MenuKit.Show(_noSaves, slots.Count == 0);
            MenuKit.Show(_slots, slots.Count > 0);
            foreach (var s in slots) _slots.Add(SlotRow(s));
        }

        VisualElement SlotRow(SlotInfo s)
        {
            var row = new VisualElement();
            row.AddToClassList("wolf-card");
            row.AddToClassList("fe-slot");
            row.RegisterCallback<FocusInEvent>(_ => row.AddToClassList("fe-slot--focus"));
            row.RegisterCallback<FocusOutEvent>(_ => row.RemoveFromClassList("fe-slot--focus"));
            var frame = new VisualElement();
            frame.AddToClassList("fe-slot__image");
            row.Add(frame);
            if (!AddPreview(frame, s.Preview))
            {
                var blank = new VisualElement();
                blank.AddToClassList("fe-slot__blank");
                frame.Add(blank);
            }

            int chapter = Chapters.Number(s.Chapter);
            string title = Chapters.Title(chapter), place = Chapters.Place(s.LastHub);
            var info = new VisualElement();
            info.AddToClassList("fe-slot__info");
            info.Add(Text(Chapters.Slot(s.Slot), "fe-slot__kind"));
            var name = Text(title.Length > 0 ? title : chapter >= 0 ? Chapters.Name(chapter) : Chapters.Slot(s.Slot), "fe-slot__name");
            name.AddToClassList("wolf-cinzel");
            info.Add(name);
            info.Add(Text(Joined("  •  ", title.Length > 0 ? Chapters.Name(chapter) : "", place, Word(s.Difficulty)), "fe-slot__detail"));
            if (s.Damaged) info.Add(Text(s.Readable ? "Damaged: it will load from its backup." : "Damaged beyond repair.", "fe-slot__damaged"));
            row.Add(info);

            var when = new VisualElement();
            when.AddToClassList("fe-slot__when");
            when.Add(Text(Chapters.Played(s.Seconds), "fe-slot__time"));
            if (s.SavedLocal.HasValue)
            {
                when.Add(Text(s.SavedLocal.Value.ToString("d MMMM yyyy"), "fe-slot__detail"));
                when.Add(Text(s.SavedLocal.Value.ToString("t"), "fe-slot__detail"));
            }
            row.Add(when);

            var load = new Button { text = "Load" };
            load.AddToClassList("wolf-button");
            load.AddToClassList("wolf-button--primary");
            load.SetEnabled(s.Readable);
            MenuKit.Wire(load, () => Leave(() => SessionFlow.Load(s.Slot), CantLoad), null);
            row.Add(load);

            var delete = new Button { text = "Delete" };
            delete.AddToClassList("wolf-button");
            MenuKit.Wire(delete, () => _confirm.Ask("Delete " + Chapters.Slot(s.Slot) + "? This cannot be undone.", "Delete", "Keep", () => Delete(s.Slot)));
            row.Add(delete);
            return row;
        }

        void Delete(string slot)
        {
            try { Services.Get<SaveService>().Delete(slot); }
            catch (Exception e) when (e is System.IO.IOException || e is UnauthorizedAccessException)
            {
                Fail("The save could not be deleted.", e);
                return;
            }
            BuildSlots();
            MenuKit.FocusSoon(FirstButton(_slots) ?? _root.Q<Button>("load-back"));
        }

        /// <summary>The picture kept in the save, cut to fill its frame; false when there is none that can be read.</summary>
        static bool AddPreview(VisualElement frame, string base64)
        {
            if (string.IsNullOrEmpty(base64) || base64.Length >= 150000) return false;
            var texture = new Texture2D(2, 2);
            try
            {
                if (texture.LoadImage(Convert.FromBase64String(base64), true))
                {
                    var image = new Image { image = texture, scaleMode = ScaleMode.ScaleAndCrop };
                    image.style.width = image.style.height = Length.Percent(100);
                    image.RegisterCallback<DetachFromPanelEvent>(_ => Destroy(texture));
                    frame.Add(image);
                    return true;
                }
            }
            catch (FormatException) { }
            Destroy(texture);
            return false;
        }

        static string Word(string id) => string.IsNullOrEmpty(id) ? "" : char.ToUpperInvariant(id[0]) + id.Substring(1);

        static string Joined(string between, params string[] parts) => string.Join(between, Array.FindAll(parts, p => !string.IsNullOrEmpty(p)));

        static Label Text(string text, string cls)
        {
            var l = new Label(text);
            l.AddToClassList(cls);
            return l;
        }

        static Button FirstButton(VisualElement under)
        {
            foreach (var b in under.Query<Button>().ToList()) if (b.enabledInHierarchy) return b;
            return null;
        }

        // ---- leaving, settings, errors ----

        /// <summary>Plays the start sound, fades the music, then runs <paramref name="go"/> (a scene load) once.</summary>
        void Leave(Action go, string failMessage)
        {
            if (_leaving) return;
            _leaving = true;
            _root.SetEnabled(false); // no button (Settings above all) may act during the fade
            MenuKit.Sound(UiSound.StartGame);
            if (Services.TryGet(out UiSounds sounds)) sounds.StopMusic(LeaveSeconds);
            _root.schedule.Execute(() =>
            {
                try { go(); }
                catch (Exception e)
                {
                    _leaving = false;
                    _root.SetEnabled(true);
                    if (Services.TryGet(out UiSounds again)) again.PlayMusic(1f);
                    Fail(failMessage, e);
                }
            }).StartingIn((long)(LeaveSeconds * 1000f));
        }

        void OpenSettings()
        {
            if (!Services.TryGet(out ISettingsScreen screen)) { Fail("Settings are not available here.", null); return; }
            _inSettings = true;
            MenuKit.Show(_title, false);
            MenuKit.Show(_root.Q("keys"), false);
            Film(Shot.Settings);
            screen.Open(() =>
            {
                MenuKit.Show(_root.Q("keys"), true);
                MenuKit.Spacing(_root);
                _inSettings = false;
                Show(_title, _settings);
            });
        }

        void Fail(string message, Exception e)
        {
            if (e != null) Debug.LogException(e);
            MenuKit.Sound(UiSound.Error);
            _confirm.Ask(message, "OK", null, null);
        }
    }
}
