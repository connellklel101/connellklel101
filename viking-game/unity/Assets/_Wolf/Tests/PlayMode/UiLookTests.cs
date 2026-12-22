using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using Wolf.Combat;
using Wolf.Core;
using Wolf.Session;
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
            yield return Shot("pause");
            yield return Press("journal-Journal  &  travel");
            foreach (var page in new[] { "Quests", "Dialogue", "Bonds", "Travel", "Replay", "Tools" })
            {
                yield return Press("journal-" + page);
                yield return Shot("journal_" + page.ToLowerInvariant());
            }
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
            yield return Shot("hud_fight");
        }
    }
}
