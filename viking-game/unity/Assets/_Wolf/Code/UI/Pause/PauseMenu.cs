using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Wolf.Cinematics;
using Wolf.Combat;
using Wolf.Core;
using Cursor = UnityEngine.Cursor;
using Wolf.Session;
using Wolf.Story.Unity;

namespace Wolf.UI
{
    /// <summary>
    /// The pause menu (tech 5.15) for play scenes. Gameplay's or Menu's Pause opens it (never while loading or over
    /// another menu); it stops game time and world audio (UiSounds ignore the listener pause) and holds the dialogue
    /// runner and the cutscene director, which count unscaled time. Cancel or Pause again resumes.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed partial class PauseMenu : MonoBehaviour
    {
        public InputActionAsset Controls;
        public VisualTreeAsset ConfirmDialogTree;

        VisualElement _root, _menu, _column;
        Button _resume, _settings, _reload, _save, _quit;
        Label _note;
        ConfirmDialog _confirm;
        InputAction _menuPause, _cancel, _playPause, _tabPrev, _tabNext;
        readonly List<Behaviour> _held = new List<Behaviour>();
        float _timeBefore = 1f;
        bool _inSettings;
        int _settingsClosedFrame = -1, _releaseFrame = -1;

        public bool IsOpen { get; private set; }

        void OnEnable()
        {
            var doc = GetComponent<UIDocument>().rootVisualElement;
            _root = doc.Q("root");
            _menu = _root.Q("menu");
            _column = _root.Q("column");
            _note = _root.Q<Label>("note");
            _resume = _root.Q<Button>("resume"); _settings = _root.Q<Button>("settings"); _reload = _root.Q<Button>("reload");
            _save = _root.Q<Button>("save"); _quit = _root.Q<Button>("quit");
            _confirm = new ConfirmDialog(_root, ConfirmDialogTree);
            MenuKit.MoveSounds(_root);

            SetupBook();
            _book.SendToBack();
            Glyphs.Legend(_root.Q("keys"), Controls, ("Menu/Submit", "Select"), ("Menu/Cancel", "Back"));
            _photoBar = doc.Q("photo"); _photoNote = doc.Q<Label>("photo-note");
            Glyphs.Legend(doc.Q("photo-keys"), Controls, ("Menu/Navigate", "Orbit"), ("Menu/TabPrev", ""), ("Menu/TabNext", "Zoom"), ("Menu/Submit", "Take photo"), ("Menu/Cancel", "Back"));
            MenuKit.Wire(_resume, Close, UiSound.Back);
            MenuKit.Wire(_settings, OpenSettings);
            MenuKit.Wire(_reload, () => _confirm.Ask("Go back to the last checkpoint? Anything since then is lost.", "Reload", "Stay", Reload));
            MenuKit.Wire(_save, Save, null);
            MenuKit.Wire(_root.Q<Button>("title"), () => _confirm.Ask("Quit to the title? Anything since your last save is lost.", "Quit to title", "Stay", ToTitle));
            MenuKit.Wire(_quit, () => _confirm.Ask("Quit the game? Anything since your last save is lost.", "Quit", "Stay", SessionFlow.QuitGame));
            MenuKit.Show(_quit, SessionFlow.CanQuit);

            if (Controls != null)
            {
                var menu = Controls.FindActionMap("Menu", true);
                _menuPause = menu.FindAction("Pause", true);
                _cancel = menu.FindAction("Cancel", true);
                _tabPrev = menu.FindAction("TabPrev", true);
                _tabNext = menu.FindAction("TabNext", true);
                _playPause = Controls.FindActionMap("Gameplay", true).FindAction("Pause", true);
                menu.Enable(); // menus only read it; the Gameplay map is switched by the mode (PlayerInputReader)
            }
        }

        void OnDisable()
        {
            StopPhoto();
            if (IsOpen) Close();
            Release();
            Capture(false);
        }

        void LateUpdate()
        {
            // Check after menu changes and restore capture if Windows released it during Alt-Tab.
            Capture((_photo && Application.isFocused) || Services.TryGet(out GameModeService modes) && modes.CaptureMouse(Application.isFocused));
        }

        static void Capture(bool locked)
        {
            if (Application.isBatchMode) return;
            var state = locked ? CursorLockMode.Locked : CursorLockMode.None;
            if (Cursor.lockState != state) Cursor.lockState = state;
            if (Cursor.visible == locked) Cursor.visible = !locked;
        }

        void Update()
        {
            if (!IsOpen && _held.Count > 0 && Time.frameCount >= _releaseFrame) Release();
            // the Cancel that closed settings this frame must not close the pause menu too
            if (_inSettings || _cancel == null || Time.frameCount == _settingsClosedFrame) return;
            if(_photo){ PhotoInput();return; }
            if(!IsOpen && CanOpen() && Shortcut())return;
            if (IsOpen)
            {
                if (_reading && !_confirm.IsOpen)
                {
                    if (_tabPrev.WasPressedThisFrame()) { TurnPage(-1); return; }
                    if (_tabNext.WasPressedThisFrame()) { TurnPage(1); return; }
                }
                if (!(_cancel.WasPressedThisFrame() || _menuPause.WasPressedThisFrame())) return;
                if (_confirm.IsOpen) _confirm.Cancel();
                else if(_reading)BackToPause();
                else { MenuKit.Sound(UiSound.Back); Close(); }
            }
            else if ((_menuPause.WasPressedThisFrame() || _playPause.WasPressedThisFrame()) && CanOpen()) Open();
        }

        static bool CanOpen() => Services.TryGet(out GameModeService modes) && !modes.Has(GameMode.Loading) && !modes.Has(GameMode.Menu);

        public void Open()
        {
            if (IsOpen) return;
            IsOpen = true;
            _timeBefore = Time.timeScale; // may be a hit-stop's: HitStopRunner waits out a pause and ends it after
            Time.timeScale = 0f;
            AudioListener.pause = true;
            Release(); // a resume one frame ago may still hold some
            // a director left running would finish under the menu and its Cutscene mode would never be popped
            Hold(FindObjectsByType<DialogueRunner>(FindObjectsInactive.Exclude));
            Hold(FindObjectsByType<TimelineDirector>(FindObjectsInactive.Exclude));
            Services.Get<GameModeService>().Push(GameMode.Menu);

            bool canSave = SessionFlow.CanSave, valhalla = SessionFlow.RunDifficulty() == Difficulty.Valhalla || SessionFlow.Replaying || SessionFlow.Visiting;
            MenuKit.Show(_save, !valhalla); // tech 5.18: a Valhalla run has no manual saves and no reloads
            MenuKit.Show(_reload, !valhalla);
            _save.SetEnabled(canSave);
            bool noCheckpoint = !valhalla && SessionFlow.Latest("checkpoint") == null;
            _reload.SetEnabled(!noCheckpoint);
            _note.text = SessionFlow.Visiting?"Visiting • Return via the journal":SessionFlow.Replaying?"Replay • Saves are protected":((canSave ? "" : "You can't save during a scene or a fight. ") + (noCheckpoint ? "No checkpoint yet." : "")).Trim();
            Summary();
            MenuKit.Spacing(_root);
            MenuKit.Show(_root, true);
            MenuKit.Enter(_menu, _column);
            MenuKit.Sound(UiSound.Select);
            MenuKit.FocusSoon(_resume);
        }

        /// <summary>Where the player stands in the saga: the chapter, the time played and what to do next.</summary>
        void Summary()
        {
            int chapter = Chapters.Number(CheckpointService.ChapterOf(FindAnyObjectByType<Wolf.Story.Unity.DialogueRunner>()?.CurrentSequence ?? ""));
            var beat = FindAnyObjectByType<Wolf.World.MissionDirector>()?.Current;
            _root.Q<Label>("where-number").text = chapter < 0 ? "" : Chapters.Name(chapter);
            _root.Q<Label>("where-title").text = Chapters.Title(chapter);
            _root.Q<Label>("where-played").text = Services.TryGet(out StoryService story) ? Chapters.Played((int)story.State.SecondsPlayed) : "";
            Glyphs.Write(_root.Q<Label>("where-objective"), beat ? beat.Objective : "", Controls, Glyphs.UsingPad);
        }

        public void Close()
        {
            if (!IsOpen) return;
            StopPhoto();
            if(_reading)BackToPause();
            IsOpen = false;
            if (_confirm.IsOpen) _confirm.Cancel();
            MenuKit.Show(_root, false);
            Time.timeScale = _timeBefore;
            AudioListener.pause = false;
            // next frame: the Submit that pressed Resume must not also advance the line or pick a choice
            _releaseFrame = Time.frameCount + 1;
            if (Services.TryGet(out GameModeService modes) && modes.Current == GameMode.Menu) modes.Pop(GameMode.Menu);
        }

        void Hold<T>(T[] found) where T : Behaviour
        {
            foreach (var b in found)
                if (b.enabled) { b.enabled = false; _held.Add(b); }
        }

        void Release()
        {
            foreach (var b in _held) if (b != null) b.enabled = true;
            _held.Clear();
        }

        void OpenSettings()
        {
            if (!Services.TryGet(out ISettingsScreen screen)) { Fail("Settings are not available here.", null); return; }
            MenuKit.Show(_root.Q("keys"), false);
            _inSettings = true;
            MenuKit.Show(_menu, false);
            screen.Open(() =>
            {
                MenuKit.Show(_root.Q("keys"), true);
                _inSettings = false;
                _settingsClosedFrame = Time.frameCount;
                MenuKit.Spacing(_root);
                MenuKit.Show(_menu, true);
                MenuKit.Enter(_menu, _column);
                MenuKit.FocusSoon(_settings);
            });
        }

        void Save()
        {
            if (!SessionFlow.CanSave) { MenuKit.Sound(UiSound.Error); return; }
            string slot = SessionFlow.NextManualSlot(out bool full);
            if (full) _confirm.Ask("Every save slot is in use. Write over the oldest?", "Overwrite", "Cancel", () => SaveTo(slot));
            else SaveTo(slot);
        }

        void SaveTo(string slot)
        {
            try { SessionFlow.SaveManual(slot); }
            catch (Exception e) when (e is System.IO.IOException || e is UnauthorizedAccessException)
            {
                Fail("The save could not be written.", e);
                return;
            }
            MenuKit.Sound(UiSound.Confirm);
            _note.text = "Saved.";
        }

        // shortcut: "checkpoint" is the newest save of that kind on disk; move to the checkpoint system's own
        // reload once one exists.
        void Reload()
        {
            var slot = SessionFlow.Latest("checkpoint");
            if (slot == null) { Fail("There is no checkpoint to go back to.", null); return; }
            try { SessionFlow.Load(slot.Slot); }
            catch (Exception e) { Fail("The checkpoint could not be loaded.", e); return; }
            Leaving();
        }

        void ToTitle()
        {
            try { SessionFlow.QuitToTitle(); }
            catch (InvalidOperationException e) { Fail("The title screen is missing from the build.", e); return; }
            Leaving();
        }

        /// <summary>A load has begun (SessionFlow has restored time and the mode stack): get out of the way.</summary>
        void Leaving()
        {
            if (!SessionFlow.Loading) { Fail("That scene is missing from the build.", null); return; }
            IsOpen = false;
            _held.Clear();
            if(_reading)BackToPause();
            MenuKit.Show(_root, false);
        }

        void Fail(string message, Exception e)
        {
            if (e != null) Debug.LogException(e);
            MenuKit.Sound(UiSound.Error);
            _confirm.Ask(message, "OK", null, null);
        }
    }
}
