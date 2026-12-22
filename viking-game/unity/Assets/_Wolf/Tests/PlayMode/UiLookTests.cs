using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using Wolf.Combat;
using Wolf.Core;
using Wolf.Player;
using Wolf.Session;
using Wolf.Settings;
using Wolf.Story;
using Wolf.Story.Unity;
using Wolf.World;

namespace Wolf.Tests
{
    /// <summary>
    /// Every screen opened as a player would, at the sizes players use. With WOLF_UI_SHOTS set to a folder it also
    /// saves a picture of each (WOLF_UI_SIZE, "1920x1080" when unset), with the scene behind the interface.
    /// </summary>
    public sealed class UiLookTests
    {
        const string Painting = "Assets/_Wolf/UI/Frontend/SeaWolfTitle.png";
        string _root;
        SaveService _was;
        Texture2D _behind;
        VisualElement _wall;

        [SetUp]
        public void SetUp()
        {
            Time.captureDeltaTime = PlayWait.Frame;
            Services.TryGet(out _was);
            _root = Path.Combine(Path.GetTempPath(), "wolf-ui-" + System.Guid.NewGuid().ToString("N"));
            Services.Register(new SaveService(_root));
            Services.Get<StoryService>().Replace(new StoryState());
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            _wall?.RemoveFromHierarchy();
            var empty = SceneManager.CreateScene("Empty_" + System.Guid.NewGuid().ToString("N"));
            SceneManager.SetActiveScene(empty);
            for (int i = SceneManager.sceneCount - 1; i >= 0; i--)
            {
                var s = SceneManager.GetSceneAt(i);
                if (s != empty) yield return SceneManager.UnloadSceneAsync(s);
            }
            Services.Get<GameModeService>().Reset(GameMode.Explore);
        }

        [TearDown]
        public void TearDown()
        {
            if (_was != null) Services.Register(_was);
            if (Directory.Exists(_root)) Directory.Delete(_root, true);
            if (_behind) Object.Destroy(_behind);
            Time.captureDeltaTime = 0f;
            Time.timeScale = 1;
        }

        static string Folder => System.Environment.GetEnvironmentVariable("WOLF_UI_SHOTS");
        static Vector2Int Size
        {
            get
            {
                var p = (System.Environment.GetEnvironmentVariable("WOLF_UI_SIZE") ?? "1920x1080").Split('x');
                return new Vector2Int(int.Parse(p[0]), int.Parse(p[1]));
            }
        }

        static T Ui<T>(string name) where T : VisualElement
            => Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None).Select(d => d.rootVisualElement?.Q<T>(name)).FirstOrDefault(e => e != null);

        static IEnumerator Press(string name)
        {
            var b = Ui<Button>(name);
            Assert.IsNotNull(b, name);
            using (var submit = NavigationSubmitEvent.GetPooled()) { submit.target = b; b.SendEvent(submit); }
            yield return new WaitForSecondsRealtime(.6f);
        }

        /// <summary>Draws the panel to a picture; <paramref name="world"/> false keeps the last scene picture behind it.</summary>
        IEnumerator Shot(string name, float settle = 0)
        {
            if (string.IsNullOrEmpty(Folder)) yield break;
            Directory.CreateDirectory(Folder);
            var size = Size;
            var panel = Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None).First(d => d.rootVisualElement?.panel != null);
            var settings = panel.panelSettings;
            if (settle > 0) yield return new WaitForSecondsRealtime(settle);
            if (Camera.main)
            {
                var cam = Camera.main;
                var target = cam.targetTexture;
                var into = RenderTexture.GetTemporary(size.x, size.y, 24);
                cam.targetTexture = into;
                cam.Render();
                Grab(into, ref _behind);
                cam.targetTexture = target;
                RenderTexture.ReleaseTemporary(into);
            }
            var tree = panel.rootVisualElement.panel.visualTree;
            if (_wall?.parent != tree)
            {
                _wall = new VisualElement { pickingMode = PickingMode.Ignore };
                _wall.style.position = Position.Absolute;
                _wall.style.left = _wall.style.top = _wall.style.right = _wall.style.bottom = 0;
                _wall.style.unityBackgroundScaleMode = ScaleMode.ScaleAndCrop;
                tree.Insert(0, _wall);
            }
            _wall.style.backgroundImage = _behind;
            var rt = new RenderTexture(size.x, size.y, 24);
            Texture2D shot = null;
            settings.targetTexture = rt;
            yield return new WaitForSecondsRealtime(.5f);
            Grab(rt, ref shot);
            File.WriteAllBytes(Path.Combine(Folder, name + ".png"), shot.EncodeToPNG());
            settings.targetTexture = null;
            _wall.RemoveFromHierarchy();
            Object.Destroy(shot);
            rt.Release();
            Object.Destroy(rt);
        }

        static void Grab(RenderTexture from, ref Texture2D into)
        {
            if (!into || into.width != from.width || into.height != from.height)
            {
                if (into) Object.Destroy(into);
                into = new Texture2D(from.width, from.height, TextureFormat.RGB24, false);
            }
            var old = RenderTexture.active;
            RenderTexture.active = from;
            into.ReadPixels(new Rect(0, 0, from.width, from.height), 0, 0);
            into.Apply();
            RenderTexture.active = old;
        }

        // A few saves such as a player would have, the pictures cut from the title's painting.
        static void WriteSaves()
        {
            var saves = Services.Get<SaveService>();
            var art = new Texture2D(2, 2);
            if (File.Exists(Painting)) art.LoadImage(File.ReadAllBytes(Painting));
            string Cut(float x, float y, float w)
            {
                var small = RenderTexture.GetTemporary(200, 112);
                Graphics.Blit(art, small, new Vector2(w, w), new Vector2(x, y));
                Texture2D cut = null;
                Grab(small, ref cut);
                RenderTexture.ReleaseTemporary(small);
                string text = System.Convert.ToBase64String(cut.EncodeToJPG(78));
                Object.Destroy(cut);
                return text;
            }
            void Save(string slot, string kind, string chapter, string hub, string when, int seconds, string difficulty, string picture)
            {
                var s = new Wolf.Save.SaveGame { Slot = slot, Kind = kind, Chapter = chapter, LastHub = hub, SavedAtUtc = when,
                    Resume = new Wolf.Save.ResumePoint { Scene = SessionFlow.CourtLevel, Sequence = "dlg_ch11_camp", Kind = kind, Id = "fen_camp" } };
                s.Story.SecondsPlayed = seconds;
                s.Other["difficulty"] = difficulty;
                if (picture != null) s.Other["preview"] = picture;
                saves.Write(s);
            }
            Save("auto_1", "checkpoint", "ch11", "ch11_roam", "2026-12-21T19:42:00Z", 28260, "warrior", Cut(.5f, .2f, .45f));
            Save("quick", "manual", "ch11", "ch11_roam", "2026-12-21T19:10:00Z", 27010, "warrior", Cut(0f, .3f, .5f));
            Save("manual_1", "manual", "ch07", "ch07_roam", "2026-12-20T22:05:00Z", 17820, "warrior", Cut(.3f, .4f, .5f));
            Save("manual_2", "manual", "ch04", "ch04_roam", "2026-12-20T18:31:00Z", 9120, "warrior", null);
            Save("manual_3", "manual", "pro", "", "2026-12-19T20:12:00Z", 1260, "skald", Cut(.55f, .5f, .4f));
            Object.Destroy(art);
        }

        [UnityTest]
        public IEnumerator TitlePages()
        {
            WriteSaves();
            SessionFlow.QuitToTitle();
            yield return PlayWait.Until(() => SceneManager.GetActiveScene().name == SessionFlow.TitleScene, 600);
            yield return PlayWait.Frames(15);
            yield return new WaitForSecondsRealtime(1.5f);
            yield return Shot("title");
            yield return Press("new-game");
            yield return Shot("new_game", 3);
            yield return Press("new-back");
            yield return Press("load");
            yield return Shot("load", 3);
            yield return Press("load-back");
            yield return Press("credits");
            var roll = Ui<ScrollView>("credits-scroll");
            roll.scrollOffset = new Vector2(0, 560);
            yield return Shot("credits", 3);
            yield return Press("credits-back");
            yield return Press("quit");
            yield return Shot("confirm");
            yield return Press("no");
            yield return Press("settings");
            var tabs = Ui<VisualElement>("tabs");
            Assert.AreEqual(5, tabs.childCount);
            for (int i = 0; i < 5; i++)
            {
                using (var click = ClickEvent.GetPooled()) { click.target = tabs[i]; tabs[i].SendEvent(click); }
                yield return new WaitForSecondsRealtime(.5f);
                yield return Shot("settings_" + i, i == 0 ? 3 : 0);
            }
        }

        [UnityTest]
        public IEnumerator PlayScreens()
        {
            UnityEngine.Events.UnityAction<Scene, LoadSceneMode> fast = null;
            fast = (s, m) =>
            {
                SceneManager.sceneLoaded -= fast;
                var first = Object.FindAnyObjectByType<DialogueRunner>();
                if (first) { first.AutoAdvance = true; first.MinLineSeconds = .01f; first.ReadingWpm = 1e6f; }
            };
            SceneManager.sceneLoaded += fast;
            SessionFlow.Travel(SessionFlow.CourtLevel, "dlg_ch07_roam");
            yield return PlayWait.Until(() => SceneManager.GetActiveScene().name == SessionFlow.CourtLevel && Object.FindAnyObjectByType<DialogueRunner>(), 600);
            var runner = Object.FindAnyObjectByType<DialogueRunner>();
            for (int i = 0; i < 900 && runner.WaitingBeat != "ch07_roam"; i++)
            {
                if (runner.Timeline.Playing) runner.Timeline.Advance(1);
                yield return null;
            }
            Assert.AreEqual("ch07_roam", runner.WaitingBeat);
            var state = Services.Get<StoryService>().State;
            state.SecondsPlayed = 17820;
            foreach (var id in new[] { "ch01_roam", "ch03_roam", "ch04_roam", "ch06_roam" }) state.Discovered.Add(id);
            state.Quests["swan_road"] = new QuestEntry { Text = "Follow the swan road to the isle before the ice goes out." };
            state.Quests["the_tannery"] = new QuestEntry { Text = "Ask at the tannery who paid for the silence." };
            state.Completed.Add("Speak with the steward");
            state.Completed.Add("Bring the wax tablet to the hall");
            state.RecordLine("Beornoth", "You ride like a Dane and pray like a man who has forgotten the words.");
            state.RecordLine("Ulfr", "I have not forgotten them. I was never sure who was listening.");
            foreach (var k in state.Bonds.Keys.ToList()) state.Bonds[k] = 2;
            yield return PlayWait.Frames(30);

            var director = Object.FindAnyObjectByType<MissionDirector>();
            var player = director.Player;
            Services.Events.Raise(new ObjectiveNote("Quicksaved"));
            yield return PlayWait.Frames(20);
            yield return Shot("hud_roam");

            var used = director.Current.Targets.Concat(Object.FindObjectsByType<Interactable>(FindObjectsSortMode.None)).FirstOrDefault(t => t && t.Usable(state));
            if (used)
            {
                var side = Vector3.ProjectOnPlane(player.position - used.transform.position, Vector3.up).normalized;
                director.Warp(used.transform.position + side * 1.3f, Quaternion.LookRotation(-side));
                yield return PlayWait.Frames(45);
                yield return Shot("hud_prompt");
            }

            yield return Parts();

            var fighter = player.GetComponent<Combatant>();
            fighter.Revive(.38f);
            fighter.Stamina.SpendRaw(fighter.Stamina.Max * .55f);
            yield return PlayWait.Frames(4);
            yield return Shot("hud_hurt");
            fighter.Revive(1);

            var view = (IDialogueView)runner.View;
            view.ShowLine(new DialogueLine("Beornoth", "Your uncle’s silver bought that raid. I have seen the tally with my own eyes, and so has the king.", "english", false));
            yield return PlayWait.Frames(20);
            yield return Shot("dialogue_line");
            view.ShowLine(new DialogueLine("Sigtrygg", "You were never a thrall in my hall, Ulfr. You were my son.", "norse", false));
            view.ShowChoices("Permanent decision  •  What do you say to him?", new[]
            {
                new ChoiceView("“You are the only father I remember.”", false, null, "Kin will hear of it"),
                new ChoiceView("“Say it again, in front of the king.”", false, null, "The Crown will remember"),
                new ChoiceView("[Draw your axe]", false, null, "There is no way back"),
                new ChoiceView("“Swear it on the ring.”", true, "Needs an Oath-Token", null),
            }, true, true);
            view.SetTimer(.62f);
            yield return PlayWait.Frames(20);
            yield return Shot("dialogue_choices");
            view.HideChoices();
            view.HideLine();
            Services.Events.Raise(new SequenceStarted("dlg_ch12_arrow"));
            yield return PlayWait.Frames(30);
            yield return Shot("date_card");

            var pause = GameObject.Find("PauseMenu");
            pause.SendMessage("Open");
            yield return new WaitForSecondsRealtime(.6f);
            var card = Ui<VisualElement>("date-card");
            Assert.IsFalse(card.ClassListContains("dlg-hidden"), "the card should wait out the menu");
            Assert.AreEqual(Visibility.Hidden, card.resolvedStyle.visibility, "the chapter card shows through the pause menu");
            yield return Shot("pause");
            yield return Press("journal-Journal  &  travel");
            foreach (var page in new[] { "Quests", "Dialogue", "Bonds", "Travel", "Replay", "Tools" })
            {
                yield return Press("journal-" + page);
                yield return Shot("journal_" + page.ToLowerInvariant());
            }
            pause.SendMessage("Close");
            yield return PlayWait.Frames(4);
            Assert.AreEqual(Visibility.Visible, card.resolvedStyle.visibility, "the chapter card never came back");
        }

        /// <summary>Into a level at <paramref name="sequence"/> and on through its talk until <paramref name="there"/>.</summary>
        IEnumerator Reach(string level, string sequence, System.Func<bool> there)
        {
            UnityEngine.Events.UnityAction<Scene, LoadSceneMode> fast = null;
            fast = (s, m) =>
            {
                SceneManager.sceneLoaded -= fast;
                var first = Object.FindAnyObjectByType<DialogueRunner>();
                if (first) { first.AutoAdvance = true; first.MinLineSeconds = .01f; first.ReadingWpm = 1e6f; }
            };
            SceneManager.sceneLoaded += fast;
            SessionFlow.Travel(level, sequence);
            yield return PlayWait.Until(() => SceneManager.GetActiveScene().name == level && Object.FindAnyObjectByType<DialogueRunner>(), 600);
            var runner = Object.FindAnyObjectByType<DialogueRunner>();
            for (int i = 0; i < 1500 && !there(); i++)
            {
                if (runner.Timeline.Playing) runner.Timeline.Advance(1);
                if (runner.WaitingChoice) runner.Choose(0);
                var director = Object.FindAnyObjectByType<MissionDirector>();
                if (director && director.Current && director.Current.Zone) director.Warp(director.Current.transform.position - Vector3.up * .96f, Quaternion.identity);
                yield return null;
            }
            Assert.IsTrue(there(), sequence + " stopped at " + runner.CurrentSequence + ", " + runner.WaitingBeat);
            yield return PlayWait.Frames(30);
        }

        [UnityTest]
        public IEnumerator TaflIsPlayedOnTheBoard()
        {
            Cyneburh court = null;
            bool armed = false;
            PlayerCombat Arms() => Object.FindAnyObjectByType<MissionDirector>().Player.GetComponent<PlayerCombat>();
            yield return Reach(SessionFlow.CourtLevel, "dlg_sq_tafl", () =>
            {
                court = Object.FindAnyObjectByType<Cyneburh>();
                if (court && court.BoardOpen) return true;
                var director = Object.FindAnyObjectByType<MissionDirector>();
                if (director && director.Current && director.Current.Zone) armed = Arms() && Arms().enabled;
                return false;
            });
            Assert.IsFalse(Arms() && Arms().enabled, "a click on the board would swing the axe");
            var board = Ui<VisualElement>("tafl");
            Assert.IsFalse(board.ClassListContains("wolf-hidden"));
            Assert.IsTrue(Services.Get<GameModeService>().ChoiceMenuOpen, "the mouse is still the camera's");
            Assert.AreEqual(Enumerable.Range(0, 81).Count(court.Hunter), Ui<VisualElement>("tafl-men").Children().Count(e => !e.ClassListContains("wolf-hidden")));
            yield return Shot("tafl");

            int from = court.BoardKing, moves = court.BoardMoves, to = Enumerable.Range(0, 81).First(court.CanSlide);
            var squares = Ui<VisualElement>("tafl-squares");
            void Click(int cell)
            {
                var at = squares.LocalToWorld(new Vector2(cell % 9 * 64 + 32, cell / 9 * 64 + 32));
                using var press = PointerDownEvent.GetPooled(new Event { type = EventType.MouseDown, mousePosition = at, button = 0 });
                press.target = squares;
                squares.SendEvent(press);
            }
            Click(Enumerable.Range(0, 81).First(i => i != from && !court.CanSlide(i)));
            yield return PlayWait.Frames(3);
            Assert.AreEqual(from, court.BoardKing, "the king went where it can't");
            Click(to);
            yield return PlayWait.Frames(3);
            Assert.AreEqual(to, court.BoardKing);
            Assert.AreEqual(moves - 1, court.BoardMoves);
            yield return new WaitForSecondsRealtime(.4f);
            yield return Shot("tafl_moved");

            Object.FindAnyObjectByType<MissionDirector>().FinishObjective(court, "win");
            yield return PlayWait.Frames(4);
            Assert.IsTrue(board.ClassListContains("wolf-hidden"));
            Assert.AreEqual(armed, Arms() && Arms().enabled, "the axe is not as it was before the game");
        }

        [UnityTest]
        public IEnumerator TheChannelIsShownFromAbove()
        {
            Cyneburh fen = null;
            Services.Get<StoryService>().State.Flags["ch10_complete"] = Value.True;
            yield return Reach(SessionFlow.CourtLevel, "dlg_ch11_boats", () => (fen = Object.FindAnyObjectByType<Cyneburh>()) && fen.ChannelOpen);
            var ice = Ui<VisualElement>("channel-ice");
            Assert.IsFalse(Ui<VisualElement>("channel").ClassListContains("wolf-hidden"));
            Assert.AreEqual(Cyneburh.ChannelRows * Cyneburh.ChannelColumns, ice.childCount);
            Assert.AreEqual(2, ice.Children().Count(tile => !tile[0].ClassListContains("wolf-hidden")), "a cut takes two cells");
            var pad = InputSystem.AddDevice<Gamepad>();
            try
            {
                InputSystem.QueueStateEvent(pad, new GamepadState(GamepadButton.West));
                yield return PlayWait.Frames(3);
                InputSystem.QueueStateEvent(pad, new GamepadState());
                yield return PlayWait.Frames(3);
            }
            finally { InputSystem.RemoveDevice(pad); }
            Assert.AreEqual(2, ice.Children().Count(tile => tile.ClassListContains("hud-ice__tile--water")));
            yield return Shot("channel");
        }

        [UnityTest]
        public IEnumerator TheSteadingsMapAndTheHowToCards()
        {
            WinterRoads roads = null;
            var settings = Services.Get<SettingsService>();
            settings.Profile.TutorialsSeen.Clear();
            yield return Reach(SessionFlow.SpringLevel, "dlg_ch03_spring", () => (roads = Object.FindAnyObjectByType<WinterRoads>()) && Object.FindAnyObjectByType<MissionDirector>().Current?.Play is WinterRoads);
            var lesson = Ui<VisualElement>("lesson");
            for (float until = Time.realtimeSinceStartup + 20; Time.realtimeSinceStartup < until && lesson.ClassListContains("wolf-hidden");) yield return null;
            Assert.IsFalse(lesson.ClassListContains("wolf-hidden"), "no how-to card");
            Assert.IsTrue(settings.Profile.TutorialsSeen.Count > 0);
            yield return PlayWait.Frames(20);
            yield return Shot("lesson");

            var pad = InputSystem.AddDevice<Gamepad>();
            try
            {
                IEnumerator Tap(GamepadButton button)
                {
                    InputSystem.QueueStateEvent(pad, new GamepadState(button));
                    yield return PlayWait.Frames(3);
                    InputSystem.QueueStateEvent(pad, new GamepadState());
                    yield return PlayWait.Frames(3);
                }
                yield return Tap(GamepadButton.Select);
                Assert.IsTrue(roads.Browsing);
                Assert.IsFalse(Ui<VisualElement>("roads").ClassListContains("wolf-hidden"));
                yield return Shot("map");
                yield return Tap(GamepadButton.DpadDown);
                Assert.AreEqual(1, Ui<VisualElement>("roads-rows").Query(className: "road-row--lit").ToList().Count);
                InputSystem.QueueStateEvent(pad, new GamepadState { leftStick = Vector2.right });
                yield return PlayWait.Frames(30);
                InputSystem.QueueStateEvent(pad, new GamepadState());
                yield return PlayWait.Frames(3);
                Assert.IsTrue(roads.PinCursor.HasValue);
                yield return Shot("map_pin");
                yield return Tap(GamepadButton.East);
                Assert.IsTrue(Ui<VisualElement>("roads").ClassListContains("wolf-hidden"));
            }
            finally { InputSystem.RemoveDevice(pad); }

            var plain = settings.Current.Clone();
            var next = plain.Clone();
            next.Accessibility.ColourBlind = ColourBlind.Deuteranopia;
            next.Accessibility.DyslexiaFont = true;
            next.Gameplay.Signposting = Signposting.Guided;
            next.Gameplay.Tutorials = false;
            settings.Apply(next);
            try
            {
                Object.FindAnyObjectByType<MissionDirector>().Warp(new Vector3(0, .1f, -16), Quaternion.Euler(0, 135, 0)); // facing the way to go
                yield return PlayWait.Frames(60);
                Assert.IsTrue(lesson.ClassListContains("wolf-hidden"));
                Assert.IsTrue(Ui<VisualElement>("trail").Children().Any(e => !e.ClassListContains("wolf-hidden")), "no studs on the way");
                yield return Shot("hud_access");
                next = next.Clone();
                next.Gameplay.Signposting = Signposting.Minimal;
                settings.Apply(next);
                yield return PlayWait.Frames(4);
                Assert.IsTrue(Ui<VisualElement>("marker").ClassListContains("wolf-hidden"));
                Assert.IsFalse(Ui<VisualElement>("trail").Children().Any(e => !e.ClassListContains("wolf-hidden")));

                next = next.Clone();
                next.Gameplay.ShowToasts = false;
                settings.Apply(next);
                var note = GameObject.Find("Hud").GetComponent<UIDocument>().rootVisualElement.Q<Label>("note");
                string said = note.text;
                Services.Events.Raise(new ObjectiveNote("Paw-prints in the flour"));
                Assert.AreEqual(said, note.text, "a notice came through");
                Services.Events.Raise(new ObjectiveNote("Hold {Block}"));
                Assert.AreNotEqual(said, note.text, "a key cue was dropped");
            }
            finally { settings.Apply(plain); }

            var pause = GameObject.Find("PauseMenu");
            next = plain.Clone();
            next.Accessibility.DyslexiaFont = true;
            settings.Apply(next);
            pause.SendMessage("Open");
            yield return new WaitForSecondsRealtime(.6f);
            Assert.IsNotNull(Ui<VisualElement>("resume").parent.panel.visualTree.Query(className: "wolf-spaced").First());
            yield return Shot("spaced_pause");
            yield return Press("journal-Journal  &  travel");
            yield return Shot("spaced_journal");
            pause.SendMessage("Close");
            settings.Apply(plain);
            yield return PlayWait.Frames(4);
            pause.SendMessage("Open");
            yield return new WaitForSecondsRealtime(.6f);
            pause.SendMessage("StartPhoto");
            yield return PlayWait.Frames(4);
            Assert.IsFalse(Ui<VisualElement>("photo").ClassListContains("wolf-hidden"));
            yield return Shot("photo");
            pause.SendMessage("StopPhoto");
            Assert.IsTrue(Ui<VisualElement>("photo").ClassListContains("wolf-hidden"));
            pause.SendMessage("Close");
            yield return PlayWait.Frames(4);
        }

        /// <summary>The parts of the HUD that only some moments bring up, all at once, with the HUD itself held still.</summary>
        IEnumerator Parts()
        {
            var hud = (Behaviour)GameObject.Find("Hud").GetComponent("HudScreen");
            var root = hud.GetComponent<UIDocument>().rootVisualElement;
            hud.enabled = false;
            void On(string name, float x = float.NaN, float y = 0)
            {
                var e = root.Q(name);
                e.RemoveFromClassList("wolf-hidden");
                if (!float.IsNaN(x)) { e.style.left = x; e.style.top = y; }
            }
            void Key(string name, string text, string art = null)
            {
                var k = root.Q<Label>(name);
                k.text = text;
                k.AddToClassList("wolf-key");
                if (art != null) k.AddToClassList(art);
            }
            On("prompt", 1330, 520); Key("prompt-key", "E"); root.Q<Label>("prompt-text").text = "Read the wax tablet";
            On("defence"); Key("defence-key", "", "wolf-key--mouse_r"); root.Q<Label>("defence-label").text = "Parry now"; root.Q("defence-time").style.width = Length.Percent(60);
            root.Q("defence").AddToClassList("hud-defence--counter");
            On("stealth"); root.Q("eye").AddToClassList("hud-eye--searching"); On("eye-ask"); root.Q("meter-fill").style.width = Length.Percent(64);
            On("foe", 560, 470); root.Q("foe-health").style.width = Length.Percent(55); root.Q("foe-guard").style.width = Length.Percent(80);
            On("lock", 560, 560); On("marker", 420, 640); root.Q<Label>("metres").text = "48 m";
            On("saved"); root.Q("saved").style.opacity = 1; On("valour"); root.Q("valour-fill").style.width = Length.Percent(45);
            On("objective-track"); root.Q("objective-fill").style.width = Length.Percent(40);
            yield return Shot("hud_parts");
            foreach (var name in new[] { "prompt", "defence", "stealth", "eye-ask", "foe", "lock", "marker", "saved", "valour", "objective-track" }) root.Q(name).AddToClassList("wolf-hidden");
            foreach (var name in new[] { "foe", "lock" }) { root.Q(name).style.left = 0; root.Q(name).style.top = 0; }
            root.Q("eye").RemoveFromClassList("hud-eye--searching");
            hud.enabled = true;
            yield return PlayWait.Frames(4);
        }

        [UnityTest]
        public IEnumerator FightScreens()
        {
            UnityEngine.Events.UnityAction<Scene, LoadSceneMode> fast = null;
            fast = (s, m) =>
            {
                SceneManager.sceneLoaded -= fast;
                var first = Object.FindAnyObjectByType<DialogueRunner>();
                if (first) { first.AutoAdvance = true; first.MinLineSeconds = .01f; first.ReadingWpm = 1e6f; }
            };
            SceneManager.sceneLoaded += fast;
            SessionFlow.Travel(SessionFlow.YuleLevel, "dlg_ch01_holmgang");
            yield return PlayWait.Until(() => SceneManager.GetActiveScene().name == SessionFlow.YuleLevel && Object.FindAnyObjectByType<DialogueRunner>(), 600);
            var runner = Object.FindAnyObjectByType<DialogueRunner>();
            Combatant foe = null, me = null;
            for (int i = 0; i < 1500; i++)
            {
                if (runner.Timeline.Playing) runner.Timeline.Advance(1);
                if (runner.WaitingChoice) runner.Choose(0);
                var director = Object.FindAnyObjectByType<MissionDirector>();
                me = director && director.Player ? director.Player.GetComponent<Combatant>() : null;
                foe = me ? CombatRoster.Get().All.FirstOrDefault(c => c && !c.IsDead && me.IsHostileTo(c)) : null;
                if (foe && Services.Get<GameModeService>().Current == GameMode.Combat) break;
                yield return null;
            }
            Debug.Log("[UiLook] foe " + (foe ? foe.name : "none") + ", beat " + runner.WaitingBeat + ", sequence " + runner.CurrentSequence + ", mode " + Services.Get<GameModeService>().Current);
            Assert.IsTrue(foe && me, "no fight to look at");
            var aim = me.GetComponent<LockOnService>();
            aim.Lock(foe);
            VisualElement date = Ui<VisualElement>("date-card"), boss = Ui<VisualElement>("boss");
            yield return PlayWait.Frames(40);
            Time.timeScale = 0; // the card counts real seconds: hold the duel until it has gone
            for (int i = 0; i < 6000 && !date.ClassListContains("dlg-hidden"); i++)
            {
                Assert.IsTrue(boss.ClassListContains("wolf-hidden"), "the boss bar lies over the date card");
                yield return null;
            }
            Time.timeScale = 1;
            yield return PlayWait.Frames(40);
            Assert.IsFalse(boss.ClassListContains("wolf-hidden"), "no boss bar in a duel");
            for (int i = 0; i < 400 && !(foe.TimeToActive > .1f && foe.TimeToActive < .5f); i++) yield return null;
            Time.timeScale = 0; // his first blow may end the duel: look at it while it is on its way
            yield return Shot("hud_fight");

            var settings = Services.Get<SettingsService>();
            var plain = settings.Current.Clone();
            var next = plain.Clone();
            next.Accessibility.ColourBlind = ColourBlind.Deuteranopia;
            next.Audio.VisualCues = true;
            settings.Apply(next);
            try
            {
                bool Pointed() => Ui<VisualElement>("arrows").Children().Any(e => !e.ClassListContains("wolf-hidden"));
                yield return PlayWait.Frames(4);
                Assert.IsFalse(Pointed(), "an arrow toward a blow the player can see");
                ((Behaviour)Camera.main.GetComponent("CinemachineBrain")).enabled = false;
                Camera.main.transform.RotateAround(me.transform.position, Vector3.up, 180);
                yield return PlayWait.Frames(4);
                Assert.IsTrue(Pointed(), "no arrow toward an attack from behind");
                yield return Shot("hud_cue");
            }
            finally { settings.Apply(plain); }
        }
    }
}
