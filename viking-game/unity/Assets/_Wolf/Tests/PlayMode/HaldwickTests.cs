using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Wolf.Core;
using Wolf.Player;
using Wolf.Session;
using Wolf.Story.Unity;
using Wolf.World;

namespace Wolf.Tests
{
    /// <summary>
    /// L_haldwick_867 played as SessionFlow loads it (a checkpoint resume): the beats wait in the world, using people
    /// and clues moves the story, reaching places finishes walks, checkpoints save, and the montage leaves for S_story.
    /// Lines advance by themselves; nothing here needs a person at the keys.
    /// </summary>
    public sealed class HaldwickTests
    {
        const string Level = "L_haldwick_867";
        string _root;
        SaveService _saves, _was;

        [SetUp]
        public void SetUp()
        {
            Time.captureDeltaTime = PlayWait.Frame;
            Services.TryGet(out _was);
            _root = Path.Combine(Path.GetTempPath(), "wolf-level-" + System.Guid.NewGuid().ToString("N"));
            _saves = new SaveService(_root);
            Services.Register(_saves);
            Services.Get<StoryService>().Replace(new Wolf.Story.StoryState());
        }

        /// <summary>Leaves an empty scene and a fresh mode stack, so the next fixture finds nothing of the level.</summary>
        [UnityTearDown]
        public IEnumerator LeaveTheLevel()
        {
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
            Time.captureDeltaTime = 0f;
        }

        static DialogueRunner Runner => Object.FindAnyObjectByType<DialogueRunner>();
        static MissionDirector Director => Object.FindAnyObjectByType<MissionDirector>();

        static IEnumerator Enter(string sequence)
        {
            // Fast lines from the first: the runner shows its opening caption on the frame it starts.
            UnityEngine.Events.UnityAction<Scene, LoadSceneMode> fast = null;
            fast = (s, m) =>
            {
                SceneManager.sceneLoaded -= fast;
                var first = Runner;
                if (first != null) { first.AutoAdvance = true; first.MinLineSeconds = 0.01f; first.ReadingWpm = 1e6f; }
            };
            SceneManager.sceneLoaded += fast;
            SessionFlow.Travel(Level, sequence);
            yield return PlayWait.Until(() => SceneManager.GetActiveScene().name == Level && Runner != null, 600);
            Assert.AreEqual(Level, SceneManager.GetActiveScene().name, Level + " did not load: is it in the build list?");
            var r = Runner;
            r.AutoAdvance = true;
            r.MinLineSeconds = 0.01f;
            r.ReadingWpm = 1e6f;
        }

        static Interactable Find(string name) => Object.FindObjectsByType<Interactable>(FindObjectsSortMode.None).Single(i => i.name == name);

        [UnityTest]
        public IEnumerator TheHallWaitsUntilYouWalkUpToCenwulf()
        {
            string saved = null;
            using (Services.Events.Subscribe<CheckpointSaved>((in CheckpointSaved e) => saved = e.Id))
            {
                yield return Enter("dlg_pro_hall");
                yield return PlayWait.Until(() => Runner.WaitingBeat == "pro_b02_hall", 600);
                Assert.AreEqual("pro_b02_hall", Runner.WaitingBeat, "the story is at " + Runner.CurrentSequence + (Runner.WaitingChoice ? ", on a choice" : ""));
                Assert.AreEqual("pro_cp_hall", saved);
            }

            var resume = _saves.Read("auto_1");
            Assert.AreEqual("dlg_pro_hall", resume.Resume.Sequence);
            Assert.AreEqual(Level, resume.Resume.Scene);

            // The beat holds: nothing moves on by itself.
            yield return PlayWait.Frames(30);
            Assert.AreEqual("dlg_pro_hall", Runner.CurrentSequence);

            // Stand in front of Cenwulf, facing him: he is the one in focus, and using him starts his scene.
            var cenwulf = Find("Cenwulf");
            var player = GameObject.FindWithTag("Player");
            Vector3 at = cenwulf.transform.position + cenwulf.transform.forward * 1.2f;
            player.GetComponent<LocomotionMotor>().Teleport(at, Quaternion.LookRotation(-cenwulf.transform.forward));
            var interaction = player.GetComponent<InteractionSystem>();
            yield return PlayWait.Until(() => interaction.Focus == cenwulf, 30);
            Assert.AreSame(cenwulf, interaction.Focus);
            Assert.IsTrue(interaction.Use(cenwulf));
            yield return null;
            Assert.AreEqual("dlg_pro_scar", Runner.CurrentSequence);
            Assert.IsNull(Runner.WaitingBeat);
        }

        [UnityTest]
        public IEnumerator TheNightTrailThenTheYardReachThePostern()
        {
            yield return Enter("dlg_pro_night");
            yield return PlayWait.Until(() => Runner.WaitingBeat == "pro_b05_tracks", 600);
            Assert.AreEqual("pro_b05_tracks", Runner.WaitingBeat, "the story is at " + Runner.CurrentSequence + (Runner.WaitingChoice ? ", on a choice" : ""));
            var player = GameObject.FindWithTag("Player");
            Assert.Less(Vector3.Distance(player.transform.position, new Vector3(11.2f, 0f, -25f)), 1f, "not at the bower door");

            var interaction = player.GetComponent<InteractionSystem>();
            foreach (var clue in new[] { "Clue_Flour", "Clue_Bone", "Clue_Well" })
            {
                Assert.IsTrue(interaction.Use(Find(clue)), clue);
                yield return null;
            }

            yield return PlayWait.Until(() => Director.Current != null && Director.Current.BeatId == "enc_pro_yard", 120);
            Assert.AreEqual("enc_pro_yard", Director.Current.BeatId);
            Assert.AreEqual(GameMode.Stealth, Services.Get<GameModeService>().Current);

            var zone = Director.Current.Zone.transform.position;
            player.GetComponent<LocomotionMotor>().Teleport(new Vector3(zone.x, 0.05f, zone.z), Quaternion.identity);
            yield return PlayWait.Until(() => Runner.CurrentSequence == "dlg_pro_postern", 300);
            Assert.AreEqual("dlg_pro_postern", Runner.CurrentSequence);
            Assert.AreNotEqual(GameMode.Stealth, Services.Get<GameModeService>().Current);
        }

        [UnityTest]
        public IEnumerator TheMontageLeavesForTheStoryScene()
        {
            yield return Enter("dlg_pro_montage_871");
            yield return PlayWait.Until(() => SceneManager.GetActiveScene().name == SessionFlow.StoryScene, 600);
            Assert.AreEqual(SessionFlow.StoryScene, SceneManager.GetActiveScene().name);
            yield return null;
            Assert.AreEqual("dlg_pro_montage_871", Runner.CurrentSequence);
        }
    }
}
