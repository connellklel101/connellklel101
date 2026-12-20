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
using Wolf.Stealth;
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

        /// <summary>The Sculta shield (viking-game/art/sculta): its model, not the stand-in disc, on the hall's walls and every raider.</summary>
        [UnityTest]
        public IEnumerator ShieldsHangInTheHallAndRaidersCarryThem()
        {
            yield return Enter("dlg_pro_hall");
            var all = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include);
            var wall = all.Where(t => t.name == "WallShield").ToArray();
            var carried = all.Where(t => t.name == "Shield" && t.parent != null && t.parent.name.StartsWith("Raider_")).ToArray();
            Assert.AreEqual(8, wall.Length, "shields on the hall's walls");
            Assert.AreEqual(6, carried.Length, "a shield for each raider");
            foreach (var s in wall.Concat(carried))
            {
                var parts = s.GetComponentsInChildren<MeshRenderer>(true);
                Assert.GreaterOrEqual(parts.Length, 10, s.name + " is the stand-in disc, not the model");
                Assert.IsEmpty(s.GetComponentsInChildren<Collider>(true), s.name + " must not block anyone");
            }
            foreach (var s in wall)
            {
                var b = s.GetComponentsInChildren<MeshRenderer>().Select(r => r.bounds).Aggregate((x, y) => { x.Encapsulate(y); return x; });
                Assert.AreEqual(0.86f, b.size.y, 0.03f, "a shield is about 0.86 m across, rim to rim");
                Assert.Less(Mathf.Abs(b.center.x), 7.25f, "it hangs inside the hall");
                Assert.Less(Mathf.Max(Mathf.Abs(b.min.x), Mathf.Abs(b.max.x)), 7.26f, "it sits in front of the wall, not in it");
                Assert.Less(Vector3.Dot(s.forward, new Vector3(s.position.x, 0f, 0f)), 0f, "its face turns into the hall");
            }
        }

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

        /// <summary>Plays the night trail up to the yard's stealth encounter.</summary>
        static IEnumerator ToTheYard()
        {
            yield return Enter("dlg_pro_night");
            yield return PlayWait.Until(() => Runner.WaitingBeat == "pro_b05_tracks", 600);
            var interaction = GameObject.FindWithTag("Player").GetComponent<InteractionSystem>();
            foreach (var clue in new[] { "Clue_Flour", "Clue_Bone", "Clue_Well" }) { interaction.Use(Find(clue)); yield return null; }
            yield return PlayWait.Until(() => Director.Current != null && Director.Current.BeatId == "enc_pro_yard", 120);
            Assert.AreEqual("enc_pro_yard", Director.Current.BeatId);
        }

        static T Named<T>(string name) where T : Component
            => Object.FindObjectsByType<T>(FindObjectsInactive.Include).Single(c => c.name == name);

        static void Put(GameObject player, Vector3 at, Vector3 facing)
            => player.GetComponent<LocomotionMotor>().Teleport(at, Quaternion.LookRotation(facing));

        [UnityTest]
        public IEnumerator AWatchmanWhoSeesTheBoyCarriesHimBackToHisHidingSpot()
        {
            yield return ToTheYard();
            var stealth = Object.FindAnyObjectByType<StealthDirector>();
            Assert.IsTrue(stealth.Running);
            Assert.AreEqual(2, stealth.Live.Count, "Warrior: two watchmen walk");
            stealth.CarrySeconds = 1f;
            var player = GameObject.FindWithTag("Player");
            var body = player.GetComponent<TraversalController>();

            // Hide crouched by the kennels a moment: that becomes the place to go back to.
            var kennels = Named<HideSpot>("Hide_Kennels").transform.position;
            body.SetCrouch(true);
            Put(player, new Vector3(kennels.x, 0.05f, kennels.z), Vector3.forward);
            yield return PlayWait.Until(() => stealth.Hidden, 60);
            Assert.IsTrue(stealth.Hidden);

            // Then stand up in his lantern light, three metres in front of him.
            body.SetCrouch(false);
            var w = Named<Watchman>("Watchman_Well");
            w.Active = false; // holds still, still watching
            Put(player, w.transform.position + w.transform.forward * 3f + Vector3.up * 0.05f, -w.transform.forward);
            yield return PlayWait.Until(() => stealth.Catches == 1, 600);
            Assert.AreEqual(1, stealth.Catches, "never caught; peak " + stealth.Peak);
            yield return PlayWait.Until(() => !stealth.CarryingBack, 240);
            Assert.Less(Vector3.Distance(Flat(player.transform.position), Flat(kennels)), 1.5f, "not back at the kennels");
            Assert.IsFalse(body.Locked);
            Assert.IsTrue(body.Crouched, "put back hiding");
            Assert.AreEqual("enc_pro_yard", Director.Current.BeatId, "being seen is no fail");
        }

        [UnityTest]
        public IEnumerator ACrouchingBoyInAHidingSpotIsNeverSeen()
        {
            yield return ToTheYard();
            var stealth = Object.FindAnyObjectByType<StealthDirector>();
            var player = GameObject.FindWithTag("Player");
            var body = player.GetComponent<TraversalController>();
            var spot = Named<HideSpot>("Hide_Well").transform.position;
            var w = Named<Watchman>("Watchman_Well");
            w.Active = false;
            w.transform.SetPositionAndRotation(new Vector3(spot.x, 0f, spot.z - 3f), Quaternion.LookRotation(Vector3.forward));

            body.SetCrouch(true);
            Put(player, new Vector3(spot.x, 0.05f, spot.z), Vector3.forward);
            yield return PlayWait.Frames(120);
            Assert.IsTrue(stealth.Hidden);
            Assert.AreEqual(0f, w.Detection, "seen while hidden");

            body.SetCrouch(false); // standing up in it is no hiding
            yield return PlayWait.Frames(60);
            Assert.IsFalse(stealth.Hidden);
            Assert.Greater(w.Detection, 0f, "not seen standing in the open, 3 m in front of him");
        }

        [UnityTest]
        public IEnumerator TheRunBackSendsRaidersAndACatchRestartsAtTheLastPocket()
        {
            yield return Enter("dlg_pro_attack");
            // The horn cutscene plays first, on real time (cutscenes run unscaled), so wait in seconds, not frames.
            yield return Seconds(() => Runner.WaitingBeat == "pro_b07_escape", 90f);
            Assert.AreEqual("pro_b07_escape", Runner.WaitingBeat, "the story is at " + Runner.CurrentSequence);
            var run = Object.FindAnyObjectByType<HideAndRun>();
            Assert.IsTrue(run.Running);
            run.RestartSeconds = 1f;
            Assert.AreEqual(2, run.RaidersOut, "raiders come through the postern behind him");
            Assert.IsFalse(Named<Watchman>("Watchman_Well").gameObject.activeInHierarchy, "the watch is gone in the raid");
            var player = GameObject.FindWithTag("Player");
            Vector3 start = player.transform.position;

            // Standing still at the postern, the raiders catch him; he starts again where he came in.
            yield return PlayWait.Until(() => run.Restarts == 1, 900);
            Assert.AreEqual(1, run.Restarts, "never caught");
            yield return PlayWait.Frames(90);
            Assert.Less(Vector3.Distance(Flat(player.transform.position), Flat(start)), 1.5f);
            Assert.AreEqual(2, run.RaidersOut, "they come again");

            // In a safe pocket they lose him and give up.
            var pocket = Named<HideSpot>("Pocket_Handcart").transform.position;
            Put(player, new Vector3(pocket.x, 0.05f, pocket.z), Vector3.right);
            yield return PlayWait.Until(() => run.RaidersOut == 0, 600);
            Assert.AreEqual(0, run.RaidersOut);
            Assert.AreEqual(1, run.Restarts, "caught in a safe pocket");

            // The great door ends the run, and the story goes on to the hall.
            var door = Director.Current.Zone.transform.position;
            Put(player, new Vector3(door.x, 0.05f, door.z), Vector3.forward);
            yield return PlayWait.Until(() => !run.Running, 60);
            Assert.IsFalse(run.Running);
            Assert.IsNull(Runner.WaitingBeat);
            yield return Seconds(() => Runner.CurrentSequence == "dlg_pro_table", 90f); // after the hall cutscene
            Assert.AreEqual("dlg_pro_table", Runner.CurrentSequence);
        }

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);

        static IEnumerator Seconds(System.Func<bool> done, float seconds)
        {
            float until = Time.realtimeSinceStartup + seconds;
            while (!done() && Time.realtimeSinceStartup < until) yield return null;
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
