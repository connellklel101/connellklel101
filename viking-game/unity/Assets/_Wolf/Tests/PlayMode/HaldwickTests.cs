using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Wolf.Combat;
using Wolf.Cinematics;
using UnityEngine.UIElements;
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
    /// and clues moves the story, reaching places finishes walks, checkpoints save, and the montage leaves for the steading.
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

        static IEnumerator Enter(string sequence, string level = Level)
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
            var previous=Runner;
            SessionFlow.Travel(level, sequence);
            yield return PlayWait.Until(() => SceneManager.GetActiveScene().name == level && Runner != null && Runner!=previous, 600);
            Assert.AreEqual(level, SceneManager.GetActiveScene().name, level + " did not load: is it in the build list?");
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
        public IEnumerator CenwulfSpeaksAtHisHeadAndFadesWithDistance()
        {
            yield return Enter("dlg_pro_hall");
            yield return PlayWait.Until(() => Runner.WaitingBeat == "pro_b02_hall",600);
            var teacher = Find("Cenwulf");
            var pose = teacher.GetComponentInChildren<UlfrPose>();
            var skin = pose.GetComponentInChildren<SkinnedMeshRenderer>();
            var player = GameObject.FindWithTag("Player");
            var motor = player.GetComponent<LocomotionMotor>();
            var near = teacher.transform.position+teacher.transform.forward*1.2f;
            motor.Teleport(near,Quaternion.LookRotation(-teacher.transform.forward));
            Runner.ReadingWpm = 150;
            Assert.IsTrue(Runner.Jump("dlg_pro_scar"));
            yield return null;
            yield return PlayWait.Until(() => Runner.LastSpeaker=="cenwulf",40);
            Assert.AreEqual("cenwulf",Runner.LastSpeaker,Runner.CurrentSequence+" "+Runner.LastLineId+" "+Runner.AutoAdvance+" "+Time.unscaledDeltaTime);
            Runner.AutoAdvance = false;
            var voice = Runner.transform.Find("Dialogue voice").GetComponent<AudioSource>();
            yield return PlayWait.Until(() => voice.clip != null,600);
            Assert.IsTrue(voice.clip,"Missing speech audio");
            Assert.Greater(voice.clip.length,1f);
            Assert.Greater(voice.spatialBlend,.5f);
            Assert.Less(Vector3.Distance(voice.transform.position,pose.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Head).position),.05f);
            var jaw = skin.sharedMesh.GetBlendShapeIndex("Speech");
            Assert.GreaterOrEqual(jaw,0);
            var samples = new float[voice.clip.samples];
            voice.clip.GetData(samples,0);
            int peak = System.Array.FindIndex(samples,x=>Mathf.Abs(x)>.1f);
            Assert.Greater(peak,0);
            voice.timeSamples=peak;
            yield return null;
            Assert.Greater(skin.GetBlendShapeWeight(jaw),0);
            Assert.Greater(skin.GetBlendShapeWeight(skin.sharedMesh.GetBlendShapeIndex("LipRound")),0);
            float volume = voice.volume;
            Assert.Greater(volume,0);
            motor.Teleport(near+Vector3.right*15,Quaternion.identity);
            yield return PlayWait.Frames(2);
            Assert.Less(voice.volume,volume*.35f);
            Assert.Greater(voice.volume,0f);
            motor.Teleport(near+Vector3.right*45,Quaternion.identity);
            yield return PlayWait.Frames(2);
            Assert.AreEqual(0f,voice.volume);
            Runner.Halt();
            Assert.IsNull(voice.clip);
            Assert.AreEqual(0f,skin.GetBlendShapeWeight(jaw));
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

            var dog=GameObject.Find("Hwita").GetComponentInChildren<SkinnedMeshRenderer>();
            var harp = GameObject.Find("Godric_Scop").GetComponentInChildren<UlfrPose>();
            Assert.IsTrue(harp.Lyre && GameObject.Find("Cakes") && GameObject.Find("Trout"));
            int chest=dog.sharedMesh.GetBlendShapeIndex("Inhale");
            float start=dog.GetBlendShapeWeight(chest);
            yield return PlayWait.Frames(30);
            Assert.AreNotEqual(start,dog.GetBlendShapeWeight(chest),"Hwita should breathe during the hall beat.");
            CloseUp("hound",dog.transform.parent,new Vector3(1.1f,.75f,1.5f),new Vector3(0,.32f,.1f));
            CloseUp("hound_face",dog.transform.parent,new Vector3(.4f,.68f,1.25f),new Vector3(0,.58f,.5f));
            Assert.AreEqual("dlg_pro_hall", Runner.CurrentSequence);

            // Stand in front of Cenwulf, facing him: he is the one in focus, and using him starts his scene.
            var cenwulf = Find("Cenwulf");
            var player = GameObject.FindWithTag("Player");
            var teacherPose = cenwulf.GetComponentInChildren<UlfrPose>();
            var head = teacherPose.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Head);
            var before = head.localRotation;
            Vector3 at = cenwulf.transform.position + cenwulf.transform.forward * 1.2f;
            player.GetComponent<LocomotionMotor>().Teleport(at, Quaternion.LookRotation(-cenwulf.transform.forward));
            var interaction = player.GetComponent<InteractionSystem>();
            yield return PlayWait.Until(() => interaction.Focus == cenwulf, 30);
            Assert.AreSame(cenwulf, interaction.Focus);
            yield return PlayWait.Frames(24);
            Assert.Greater(Quaternion.Angle(before, head.localRotation), 4f, "Cenwulf should look down at Aldric.");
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
            Assert.Less(Vector3.Distance(player.transform.position, new Vector3(15.5f, 0f, -25f)), 1f, "start inside the bower");

            var interaction = player.GetComponent<InteractionSystem>();
            var root = GameObject.Find("Hud").GetComponent<UIDocument>().rootVisualElement;
            var flour = Find("Clue_Flour");
            var original = flour.transform.position;
            flour.transform.position = player.transform.position + player.transform.forward * 2.3f;
            yield return PlayWait.Frames(3);
            Assert.IsNull(interaction.Focus);
            Assert.IsFalse(root.Q("marker").ClassListContains("wolf-hidden"), "Keep pointing until the clue is in reach");
            flour.transform.position = original;
            CaptureView("bower");
            var trail = Director.Current;
            int found = 0;
            foreach (var clue in new[] { "Clue_Flour", "Clue_Bone", "Clue_Well" })
            {
                if (clue == "Clue_Well")
                {
                    player.GetComponent<LocomotionMotor>().Teleport(new Vector3(0f,.05f,-38.8f),Quaternion.identity);
                    yield return PlayWait.Frames(12);
                }
                Assert.IsTrue(interaction.Use(Find(clue)), clue);
                Assert.AreEqual(++found / 3f, trail.Progress, .001f);
                yield return PlayWait.Frames(2);
                if (found < 3)
                    Assert.AreEqual(100f * found / 3f, root.Q("objective-fill").style.width.value.value, .1f);
            }

            for (int frame=0; frame<120 && Director.Current?.BeatId!="enc_pro_yard"; frame++)
            {
                yield return null;
                Assert.Less(Vector3.Distance(Camera.main.transform.position,player.transform.position),5f,
                    "Stay at the well during the yard narration.");
            }
            Assert.AreEqual("enc_pro_yard", Director.Current.BeatId);
            Assert.AreEqual(GameMode.Stealth, Services.Get<GameModeService>().Current);
            yield return PlayWait.Frames(2);
            CaptureView("yard-well");
            Assert.Less(Vector3.Distance(Camera.main.transform.position,player.transform.position),5f,
                "The bower shot must not resume when the investigation becomes stealth.");
            var guard=Named<Watchman>("Watchman_Well").GetComponentInChildren<UlfrPose>();
            var rig=guard.GetComponent<Animator>();
            Assert.Less(Vector3.Distance(guard.WatchLamp.position,rig.GetBoneTransform(HumanBodyBones.RightHand).position),.1f);
            Assert.Less(Vector3.Distance(guard.WatchPole.position,rig.GetBoneTransform(HumanBodyBones.LeftHand).position),.1f);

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
            var yard=GameObject.Find("Haldwick/Yard").transform;
            foreach(string model in new[]{"Laden hay cart","Hayrick","Brazier_Well basket","Postern","Ravine"})
                Assert.IsTrue(yard.Find(model).GetComponent<MeshRenderer>().enabled,model);
            Assert.IsFalse(yard.Find("HayCart").GetComponent<MeshRenderer>().enabled);
            Assert.IsTrue(yard.Find("Haystack").GetComponent<Collider>().enabled);
            Assert.IsTrue(GameObject.Find("Ground").GetComponent<MeshRenderer>().sharedMaterial.IsKeywordEnabled("HALDWICK"));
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
            yield return PlayWait.Frames(8);
            Assert.IsTrue(run.InPocket);
            Assert.That(run.CoverProgress,Is.InRange(.001f,.99f));
            var hud=GameObject.Find("Hud").GetComponent<UIDocument>().rootVisualElement;
            Assert.IsFalse(hud.Q("objective-track").ClassListContains("wolf-hidden"));
            StringAssert.Contains("Stay hidden",hud.Q<Label>("objective").text);
            Assert.IsTrue(run.Raiders.All(r=>r.GetComponentInChildren<Wolf.Player.UlfrPose>(true).RaidAxe));
            Assert.IsTrue(run.Hazards.All(h=>h.Body.GetComponentInChildren<ParticleSystem>(true)));
            yield return PlayWait.Until(() => run.RaidersOut == 0, 600);
            yield return PlayWait.Frames(2);
            Assert.AreEqual(1f,run.CoverProgress);
            StringAssert.Contains("Run for the hall",hud.Q<Label>("objective").text);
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

        [UnityTest]
        public IEnumerator OpeningReturnsToTheHallClearOfTheRearWall()
        {
            yield return Enter("dlg_pro_start");
            yield return AdvanceUntil(()=>Runner.Timeline.Playing && Runner.Timeline.ShotIndex==1);
            yield return PlayWait.Frames(2);
            var film = Object.FindAnyObjectByType<HaldwickFall>();
            Assert.IsTrue(film.Strand.activeInHierarchy);
            CheckSea(film.Sea,"night_sea");
            Assert.IsFalse(film.Ship.Find("Aldric").gameObject.activeSelf);
            Assert.Less(Vector3.Angle(Camera.main.transform.forward,film.Ship.position+Vector3.up-Camera.main.transform.position),25f);
            yield return AdvanceUntil(()=>Runner.Timeline.ShotIndex==4);
            yield return PlayWait.Frames(2);
            Assert.IsFalse(film.Strand.activeSelf);
            var watch = Find("Cenwulf").GetComponentInChildren<UlfrPose>();
            Assert.IsFalse(watch.Trainer.gameObject.activeSelf);
            Assert.Less(Vector3.Distance(watch.transform.position,Camera.main.transform.position),3f);
            yield return AdvanceUntil(()=>Runner.WaitingChoice);
            Runner.Choose(0);
            yield return AdvanceUntil(()=>Runner.WaitingBeat=="pro_b02_hall");
            yield return PlayWait.Frames(12);
            Assert.IsTrue(watch.Trainer.gameObject.activeSelf);
            Assert.IsTrue(film.Ship.Find("Aldric").gameObject.activeSelf);
            Assert.Greater(Camera.main.transform.position.z,13.5f);
            Assert.Less(Camera.main.transform.position.z,19.5f);
            Assert.AreEqual(13.5f,Director.Player.position.z,.2f);
        }

        [UnityTest]
        public IEnumerator SpringTideDateFollowsTheSale()
        {
            yield return Enter("dlg_ch03_leave",SessionFlow.SpringLevel);
            yield return PlayWait.Until(()=>Runner.WaitingChoice,180);
            var date=Runner.View.GetComponent<UIDocument>().rootVisualElement.Q("date-card");
            StringAssert.Contains("2 days later",date.Q<Label>("date-place").text);
            StringAssert.Contains("20 April 883",date.Q<Label>("date-day").text);
        }

        [UnityTest]
        public IEnumerator TrainingDateShowsElapsedTime()
        {
            yield return Enter("dlg_pro_montage_871",SessionFlow.TrainingLevel);
            yield return PlayWait.Until(()=>Runner.Timeline.Playing,120);
            var doc=Runner.View.GetComponent<UIDocument>();
            var date=doc.rootVisualElement.Q("date-card");
            Assert.IsFalse(date.ClassListContains("dlg-hidden"));
            StringAssert.Contains("3 years, 9 months later",date.Q<Label>("date-place").text);
            StringAssert.Contains("6 July 871",date.Q<Label>("date-day").text);
            yield return PanelStudy(doc,"training-date");
        }

        [UnityTest]
        public IEnumerator OpeningFramesAndSoundBeds()
        {
            yield return Enter("dlg_pro_start");
            var film = Runner.Timeline;
            yield return PlayWait.Until(()=>film.Playing,120);
            var date=Runner.View.GetComponent<UIDocument>().rootVisualElement.Q("date-card");
            StringAssert.Contains("6 October 867",date.Q<Label>("date-day").text);
            for(int i=0;i<11;i++)
            {
                Assert.AreEqual(i,film.ShotIndex);
                film.Advance(film.ShotDuration*.55f);
                yield return PlayWait.Frames(3);
                CaptureView($"Haldwick{i:00}");
                string bed = i<6 ? "surf" : "hall";
                var source=GameObject.Find("Opening "+bed).GetComponent<AudioSource>();
                Assert.AreEqual(bed,source.clip.name);
                Assert.Greater(source.volume,0);
                film.Advance(film.ShotDuration);
                yield return null;
            }
            yield return AdvanceUntil(()=>Runner.WaitingChoice);
            Runner.Choose(0);
            yield return AdvanceUntil(()=>Runner.CurrentSequence=="dlg_pro_hall");
            yield return PlayWait.Frames(2);
            Assert.IsFalse(GameObject.Find("Opening hall").GetComponent<AudioSource>().isPlaying);
        }

        [UnityTest]
        public IEnumerator NewGamePlaysTheVoicedOpening()
        {
            Time.captureDeltaTime = 0;
            SessionFlow.NewGame(Difficulty.Warrior);
            yield return Seconds(()=> Runner && Runner.Timeline && Runner.Timeline.Playing,20);
            var film=Runner.Timeline;
            Assert.AreEqual("cs_pro_start_1",film.CutsceneId);
            var fade=Runner.View.GetComponent<UIDocument>().rootVisualElement.Q("fade");
            var father=GameObject.Find("Eadwulf").GetComponentInChildren<SkinnedMeshRenderer>();
            int mouth=father.sharedMesh.GetBlendShapeIndex("Speech");
            bool toast=false;
            for(int i=0;i<11;i++)
            {
                Assert.IsTrue(film.Playing);
                Assert.AreEqual(i,film.ShotIndex);
                float limit=Time.realtimeSinceStartup+28;
                bool played=false,visible=false;
                while(film.Playing && film.ShotIndex==i && Time.realtimeSinceStartup<limit)
                {
                    var audio=film.GetComponentInChildren<AudioSource>();
                    played |= audio && audio.isPlaying && audio.timeSamples>0 && audio.clip.name==$"opening{i:00}";
                    visible |= film.ShotElapsed>1.2f && fade.resolvedStyle.opacity<.1f;
                    if(i==7 && father.GetBlendShapeWeight(mouth)>2) toast=true;
                    yield return null;
                }
                Assert.AreEqual(i==7,played,"Only Eadwulf speaks during the opening, shot "+i);
                Assert.IsTrue(visible,"Obscured shot "+i);
                Debug.Log("[Opening] Played shot "+i);
            }
            Assert.IsTrue(toast,"Eadwulf should deliver the toast.");
            yield return PlayWait.Frames(3);
            Assert.IsFalse(film.Playing);
            Assert.AreEqual("dlg_pro_feast",Runner.CurrentSequence);
            yield return Seconds(()=>Runner.LastLineId=="pro_0001",4);
            Assert.AreEqual("pro_0001",Runner.LastLineId);
            var poet=Runner.GetComponentsInChildren<AudioSource>().FirstOrDefault(x=>x.clip && x.clip.name=="pro_0001");
            Assert.IsNotNull(poet,"Godric should lead directly out of the opening.");
            Assert.AreEqual("pro_0001",poet.clip.name);
            Assert.IsTrue(poet.isPlaying);
        }

        static IEnumerator Seconds(System.Func<bool> done, float seconds)
        {
            float until = Time.realtimeSinceStartup + seconds;
            while (!done() && Time.realtimeSinceStartup < until) yield return null;
        }

        [UnityTest]
        public IEnumerator TheTableAndShipCarryBothDecisionsIntoTheMontage()
        {
            yield return Enter("dlg_pro_table");
            Time.captureDeltaTime = 0f;
            var stage = Object.FindAnyObjectByType<Wolf.Cinematics.HaldwickFall>();
            Assert.IsNotNull(stage);
            bool raised=false;
            yield return Seconds(() =>
            {
                raised |= Runner.LastLineId=="pro_0119" && stage.Axe.position.y>1.5f;
                return Runner.WaitingChoice;
            }, 85f);
            Assert.IsTrue(raised,"Hrolf should lift the axe before Sigtrygg stops it.");
            Assert.IsTrue(Runner.WaitingChoice, Runner.CurrentSequence + " " + Runner.Timeline.CutsceneId);
            Assert.IsTrue(stage.Jarl.gameObject.activeInHierarchy);
            Assert.IsFalse(stage.Feast.activeSelf);
            Assert.Less(stage.Father.up.y, .1f);
            Assert.That(stage.Torc.position.y,Is.InRange(.02f,.04f));
            Assert.That(stage.Sword.position.y,Is.InRange(.02f,.06f));
            Assert.AreEqual("Hew",stage.Axe.name);
            Assert.Less(Vector3.Distance(Camera.main.transform.position, stage.Jarl.position), 4f);
            Runner.Choose(0);
            yield return Seconds(() => Runner.WaitingChoice, 85f);
            Assert.AreEqual("dlg_pro_carried", Runner.CurrentSequence);
            Assert.IsTrue(stage.Strand.activeInHierarchy);
            Assert.IsNotNull(stage.Strand.transform.Find("Shore"));
            Assert.IsNotNull(stage.Porter);
            Assert.IsNotNull(GameObject.Find("Haldwick/Yard/BurhDoor"));
            Assert.That(stage.Spoils.GetComponent<MeshFilter>().sharedMesh.bounds.size.x,Is.InRange(.7f,.76f));
            Assert.IsNotNull(stage.Ship.Find("WolfStem"));
            Assert.AreEqual(6,stage.Rowers.Length);
            var wash=new MaterialPropertyBlock();
            stage.Sea.GetPropertyBlock(wash);
            Assert.AreEqual(6,wash.GetVectorArray("_Blades").Length);
            Assert.Greater(wash.GetVector("_HallFire").w,0);
            float z = stage.Ship.position.z;
            yield return null;
            Assert.Less(stage.Ship.position.z, z);
            Runner.Choose(0);
            yield return PlayWait.Until(() => SceneManager.GetActiveScene().name == SessionFlow.TrainingLevel, 600);
            Assert.AreEqual(SessionFlow.TrainingLevel, SceneManager.GetActiveScene().name);
            var flags = Services.Get<StoryService>().State.Flags;
            Assert.IsTrue(flags.ContainsKey("name_said"));
            Assert.IsTrue(flags.ContainsKey("pro_called_for_leofrun"));
        }

        [UnityTest]
        public IEnumerator SwordLessonRetriesThenRewardsOnlyARealWin()
        {
            yield return Enter("dlg_pro_spar", SessionFlow.TrainingLevel);
            var lesson = Object.FindAnyObjectByType<Wolf.Combat.SwordLesson>();
            yield return PlayWait.Until(() => lesson.Fighting, 120);
            Assert.IsTrue(lesson.Fighting);
            Assert.AreEqual(3, lesson.Goal);
            Assert.AreEqual("dlg_pro_spar", _saves.Read("auto_1").Resume.Sequence);
            var pupil = lesson.Ulfr;
            var teacher = lesson.Sigtrygg;
            yield return PlayWait.Frames(3);
            foreach (var fighter in new[] { pupil, teacher })
            {
                var swing = fighter.GetComponent<Wolf.Combat.WeaponSwing>();
                var rig = fighter.GetComponentInChildren<Animator>();
                Assert.IsTrue(swing.Shield.Find("Round shield/grip"));
                var blade = swing.Blade.GetComponent<MeshFilter>().sharedMesh;
                Assert.AreEqual(3, blade.subMeshCount);
                Assert.AreEqual(swing.Pivot.Find("Tip").localPosition.z, blade.bounds.max.z * swing.Blade.transform.localScale.z, .001f);
                Assert.Less(Vector3.Distance(swing.Blade.transform.position, rig.GetBoneTransform(HumanBodyBones.RightHand).position), .09f);
            }
            yield return PlayWait.Until(() => teacher.CurrentAttack == teacher.Heavy, 420);
            Assert.AreSame(teacher.Heavy, teacher.CurrentAttack);
            Assert.Greater(Vector3.Distance(pupil.transform.position, teacher.transform.position), 2.5f);
            Assert.AreEqual(0, lesson.JarlTouches);
            yield return Seconds(() => lesson.JarlTouches == 3, 35f);
            Assert.AreEqual(3, lesson.JarlTouches, teacher.State.ToString());
            yield return Seconds(() => lesson.JarlTouches == 0, 5f);
            Assert.AreEqual(0, lesson.JarlTouches);
            Assert.AreEqual(0, Services.Get<StoryService>().State.Xp);
            Assert.AreEqual(Wolf.Combat.CombatTables.MaxHealth, pupil.Health);
            for (int i = 1; i <= 3; i++)
            {
                yield return Seconds(() => teacher.State == Wolf.Combat.ActionState.Windup, 8f);
                Assert.AreEqual(ActionState.Windup, teacher.State);
                pupil.BlockDown(false);
                yield return Seconds(() => teacher.State == Wolf.Combat.ActionState.Recovery, 5f);
                Assert.AreEqual(ActionState.Recovery, teacher.State);
                Assert.AreEqual(0, lesson.JarlTouches);
                pupil.BlockUp();
                pupil.RequestLight();
                yield return Seconds(() => lesson.PupilTouches == i, 3f);
                Assert.AreEqual(i, lesson.PupilTouches);
                Assert.AreEqual(Wolf.Combat.CombatTables.MaxHealth, teacher.Health);
            }
            yield return PlayWait.Until(() => Runner.WaitingChoice, 480);
            Assert.IsTrue(Runner.WaitingChoice);
            Assert.IsFalse(lesson.Fighting);
            Assert.AreEqual(10, Services.Get<StoryService>().State.Xp);
            Runner.Choose(0);
            yield return PlayWait.Until(() => Runner.WaitingChoice, 480);
            Assert.IsTrue(Runner.WaitingChoice);
            Runner.Choose(0);
            yield return PlayWait.Until(() => SceneManager.GetActiveScene().name == SessionFlow.WallLevel, 600);
            Assert.AreEqual(SessionFlow.WallLevel, SceneManager.GetActiveScene().name);
            yield return null;
            Assert.AreEqual("dlg_pro_montage_875", Runner.CurrentSequence);
            Assert.IsTrue(Services.Get<StoryService>().State.Flags.ContainsKey("pro_told_sigtrygg_gate"));
        }

        [UnityTest]
        public IEnumerator SwordLessonWalkLeadsThroughBothChoicesToPractice()
        {
            yield return Enter("dlg_pro_steading", SessionFlow.TrainingLevel);
            yield return PlayWait.Until(() => Runner.WaitingBeat == "pro_b09_walk", 100);
            Assert.AreEqual("pro_b09_walk", Runner.WaitingBeat);
            var lesson = Object.FindAnyObjectByType<Wolf.Combat.SwordLesson>();
            var input = lesson.Ulfr.GetComponent<PlayerInputReader>();
            input.MoveOverride = Vector2.up;
            yield return PlayWait.Until(() => Runner.WaitingChoice, 3550);
            input.MoveOverride = null;
            Assert.IsTrue(Runner.WaitingChoice, lesson.Ulfr.transform.position.ToString());
            Runner.Choose(0);
            yield return PlayWait.Until(() => Runner.WaitingChoice, 480);
            Assert.IsTrue(Runner.WaitingChoice);
            Runner.Choose(0);
            yield return PlayWait.Until(() => lesson.Fighting, 480);
            Assert.IsTrue(lesson.Fighting);
            Assert.IsTrue(Services.Get<StoryService>().State.Flags.ContainsKey("pro_norse_answer"));
            var save = _saves.Read("auto_2");
            Assert.AreEqual("dlg_pro_spar", save.Resume.Sequence);
            Assert.AreEqual(SessionFlow.TrainingLevel, save.Resume.Scene);
        }

        [UnityTest]
        public IEnumerator WallHeldByFollowingTheOrders() => PlayWall(true);

        [UnityTest]
        public IEnumerator WallBreaksButTheRaidContinues() => PlayWall(false);

        static IEnumerator Obey(ShieldWall wall,int count)
        {
            var pad = InputSystem.AddDevice<Gamepad>();
            try
            {
                for (int i = 0; i < count; i++)
                {
                    yield return PlayWait.Until(() => wall.Window, 300);
                    Assert.AreEqual(i, wall.Beat);
                    Assert.IsTrue(wall.Window);
                    Assert.That(wall.Mission.Current.Progress,Is.InRange(.8f,1f));
                    var wash=new MaterialPropertyBlock();
                    wall.Water.GetPropertyBlock(wash);
                    Assert.AreEqual(wall.Ridge?7f:3f,wash.GetVector("_Ford").z);
                    var button = wall.Command switch {
                        ShieldWall.Order.Brace => GamepadButton.LeftShoulder,
                        ShieldWall.Order.Lock => GamepadButton.West,
                        ShieldWall.Order.Heave => GamepadButton.East,
                        _ => GamepadButton.RightShoulder
                    };
                    InputSystem.QueueStateEvent(pad, new GamepadState(button));
                    yield return PlayWait.Frames(3);
                    Assert.IsFalse(wall.Window);
                    Assert.AreEqual(0f,wall.Mission.Current.Progress);
                    if(wall.Command==ShieldWall.Order.Stab)
                    {
                        Assert.Greater(Vector3.Dot(wall.Spear.up,wall.Danes.forward),.45f);
                        var tip=wall.Spear.Find("WallSpear").TransformPoint(0,1.435f,0);
                        Assert.Less(tip.z,wall.Fyrd.position.z-.18f);
                        var rig=wall.Spear.parent.GetComponentInChildren<UlfrPose>().GetComponent<Animator>();
                        Assert.Less(Vector3.Distance(rig.GetBoneTransform(HumanBodyBones.RightHand).position,wall.Spear.position),.15f);
                    }
                    InputSystem.QueueStateEvent(pad, new GamepadState());
                    yield return PlayWait.Frames(3);
                    Assert.AreEqual(5, wall.Strength);
                }
            }
            finally { InputSystem.RemoveDevice(pad); }
        }

        [UnityTest]
        public IEnumerator BathhouseLanternRevealsTheStranger()
        {
            yield return Enter("dlg_ch04_reveal",SessionFlow.JorvikLevel);
            yield return PlayWait.Until(()=>Runner.Timeline.Playing,300);
            Assert.AreEqual("cs_ch04_reveal_1",Runner.Timeline.CutsceneId);
            yield return PlayWait.Frames(3);
            var stranger=GameObject.Find("Hooded stranger");
            var hood=stranger.GetComponentInChildren<UlfrPose>().Groom.Find("Hood");
            Assert.IsFalse(hood.gameObject.activeSelf);
            Assert.IsTrue(GameObject.Find("Lantern glow").GetComponent<Light>().enabled);
            Assert.AreEqual(.33f,Camera.main.transform.position.x,.01f);
            for(int i=0;i<90 && Runner.Timeline.Playing;i++)Runner.Timeline.Advance(1);
            yield return PlayWait.Frames(2);
            Assert.IsTrue(Camera.main.GetComponents<Behaviour>().Single(b=>b.GetType().Name=="CinemachineBrain").enabled);
        }

        [UnityTest]
        public IEnumerator ListenThroughTheBrokenBathhouseWall()
        {
            yield return Enter("dlg_ch04_follow",SessionFlow.JorvikLevel);
            yield return PlayWait.Until(()=>Runner.WaitingChoice,300);
            Runner.Choose(1);
            yield return PlayWait.Until(()=>Runner.WaitingChoice,300);
            Runner.Choose(0);
            var watch=Object.FindAnyObjectByType<StealthDirector>();
            for(int i=0;i<600 && !watch.Running;i++)
            {
                if(Runner.Timeline.Playing)Runner.Timeline.Advance(1);
                yield return null;
            }
            Assert.IsTrue(watch.Running,Runner.LastLineId);
            Director.Warp(new Vector3(0,.05f,43),Quaternion.identity);
            yield return PlayWait.Frames(35);
            StringAssert.Contains("Listen",Director.Current.Objective);
            var hud=GameObject.Find("Hud").GetComponent<UIDocument>().rootVisualElement;
            var progress=hud.Q("objective-fill");
            Assert.IsFalse(hud.Q("objective-track").ClassListContains("wolf-hidden"));
            Assert.AreEqual(LengthUnit.Percent,progress.style.width.value.unit);
            Assert.That(progress.style.width.value.value,Is.InRange(.1f,99f));
            yield return PlayWait.Until(()=>Runner.CurrentSequence is "dlg_ch04_reveal" or "dlg_ch04_partial",480);
            Assert.IsTrue(Runner.CurrentSequence is "dlg_ch04_reveal" or "dlg_ch04_partial",Runner.CurrentSequence);
            Assert.IsFalse(watch.Running);
            yield return PlayWait.Frames(2);
            Assert.IsTrue(hud.Q("objective-track").ClassListContains("wolf-hidden"));
        }

        [UnityTest]
        public IEnumerator MarketInsertsReturnTheCameraToUlfr()
        {
            yield return Enter("dlg_ch04_market",SessionFlow.JorvikLevel);
            var lens=Camera.main;
            var brain=lens.GetComponents<Behaviour>().Single(b=>b.GetType().Name=="CinemachineBrain");
            yield return PlayWait.Until(()=>Runner.LastLineId=="ch04_0053",500);
            Assert.IsFalse(brain.enabled);
            Assert.AreEqual(-9.38f,lens.transform.position.z,.02f);
            yield return PlayWait.Until(()=>Runner.LastLineId=="ch04_0059",500);
            Assert.AreEqual("ch04_0059",Runner.LastLineId);
            yield return null;
            Assert.AreEqual(17.97f,lens.transform.position.x,.02f);
            Assert.IsNotNull(GameObject.Find("Fork"));
            Assert.IsNotNull(GameObject.Find("Cap"));
            yield return PlayWait.Until(()=>Runner.WaitingChoice,500);
            Assert.IsTrue(Runner.WaitingChoice);
            Assert.IsFalse(brain.enabled);
            Assert.AreEqual(-4.42f,lens.transform.position.z,.02f);
            Runner.Choose(2);
            yield return PlayWait.Until(()=>Runner.LastLineId=="ch04_0080",500);
            Assert.AreEqual("ch04_0080",Runner.LastLineId);
            yield return PlayWait.Frames(3);
            Assert.IsTrue(brain.enabled);
        }

        [UnityTest]
        public IEnumerator MidsummerCheckpointCanMarchToAshby()
        {
            yield return Enter("dlg_ch04_midsummer",SessionFlow.JorvikLevel);
            yield return PlayWait.Until(()=>Runner.WaitingBeat=="ch04_roam",600);
            Assert.AreEqual("ch04_roam",Runner.WaitingBeat);
            Director.Warp(new Vector3(0,.05f,-33),Quaternion.identity);
            yield return PlayWait.Until(()=>Runner.WaitingChoice,180);
            Assert.IsTrue(Runner.WaitingChoice);
            Runner.Choose(0);
            yield return PlayWait.Until(()=>SceneManager.GetActiveScene().name==SessionFlow.AshbyLevel,1200);
            Assert.AreEqual(SessionFlow.AshbyLevel,SceneManager.GetActiveScene().name);
            yield return null;
            Assert.AreEqual("dlg_ch05_start",Runner.CurrentSequence);
        }

        [UnityTest]
        public IEnumerator AshbySouthRoad()
        {
            Services.Get<StoryService>().Apply(Wolf.Story.Effects.Parse("set wynstan_joined; set wynstan_thrall"));
            yield return Enter("dlg_ch05_start",SessionFlow.AshbyLevel);
            yield return PlayWait.Frames(4);
            var ridge=Object.FindAnyObjectByType<AshbyRidge>();
            Assert.AreEqual(18,ridge.Column.childCount);
            Assert.IsTrue(ridge.Yoke.gameObject.activeInHierarchy);
            Assert.IsTrue(ridge.Escort.gameObject.activeInHierarchy);
            var gear=Director.Player.GetComponentInChildren<Wolf.Combat.WeaponSwing>();
            Assert.IsFalse(gear.enabled);
            Assert.Less(gear.Shield.localPosition.z,0);
            yield return AdvanceUntil(()=>Runner.Timeline.ShotIndex==7);
            yield return null;
            yield return AdvanceUntil(()=>Runner.WaitingBeat=="ch05_road");
            yield return PlayWait.Frames(5);
            Assert.AreEqual("ch05_road",Runner.WaitingBeat);
            Director.Warp(new Vector3(0,.06f,-87),Quaternion.identity);
            yield return AdvanceUntil(()=>Runner.LastLineId=="ch05_0001");
            yield return null;
            yield return AdvanceUntil(()=>Runner.WaitingChoice);
            Assert.IsTrue(Runner.WaitingChoice);
            yield return PlayWait.Frames(6);
            Runner.Choose(0);
            yield return AdvanceUntil(()=>Runner.WaitingBeat=="ch05_village");
            Assert.AreEqual("ch05_village",Runner.WaitingBeat);
            Director.Warp(new Vector3(-5,.06f,-69),Quaternion.identity);
            yield return AdvanceUntil(()=>Runner.CurrentSequence=="dlg_ch05_village");
            Assert.AreEqual("dlg_ch05_village",Runner.CurrentSequence);
            Assert.IsFalse(gear.enabled);
            Assert.IsFalse(ridge.Column.gameObject.activeSelf);
            Assert.IsFalse(ridge.Yoke.gameObject.activeSelf);
            Assert.IsFalse(ridge.Escort.gameObject.activeSelf);
        }

        [UnityTest]
        public IEnumerator RoadCheckpointWithoutKolfaxi()
        {
            Services.Get<StoryService>().Apply(Wolf.Story.Effects.Parse("set horse_sacrificed; set wynstan_joined"));
            yield return Enter("dlg_ch05_road",SessionFlow.AshbyLevel);
            yield return AdvanceUntil(()=>Runner.WaitingChoice);
            var ridge=Object.FindAnyObjectByType<AshbyRidge>();
            Assert.IsTrue(Runner.WaitingChoice);
            Assert.IsFalse(ridge.Yoke.gameObject.activeSelf);
            Assert.IsFalse(ridge.Escort.gameObject.activeSelf);
            Runner.Choose(1);
            yield return AdvanceUntil(()=>Runner.WaitingBeat=="ch05_village");
            Director.Warp(new Vector3(-5,.06f,-69),Quaternion.identity);
            yield return AdvanceUntil(()=>Runner.CurrentSequence=="dlg_ch05_village");
            Assert.AreEqual("dlg_ch05_village",Runner.CurrentSequence);
        }

        [UnityTest]
        public IEnumerator AshbyVillageFamily()
        {
            yield return Enter("dlg_ch05_village",SessionFlow.AshbyLevel);
            yield return PlayWait.Frames(4);
            var ridge=Object.FindAnyObjectByType<AshbyRidge>();
            var family=ridge.Villagers.transform;
            Assert.IsNotNull(family.parent.Find("Chancel"));
            Assert.IsNotNull(family.parent.Find("Well"));
            var ruins=family.parent.Find("Burnt crofts");
            Assert.AreEqual(7,ruins.Cast<Transform>().Count(t=>t.name=="Cinders"));
            Assert.IsNotNull(ruins.Find("Broken wain/WainWheels"));
            Assert.IsNotNull(family.parent.Find("Well track"));
            var horse=ruins.Find("ToyHorse").GetComponent<MeshRenderer>();
            Assert.That(horse.bounds.size.x,Is.InRange(.24f,.43f));
            var elder=family.Find("AshbyElder").GetComponentInChildren<SkinnedMeshRenderer>();
            var child=family.Find("AshbyChild").GetComponentInChildren<SkinnedMeshRenderer>();
            Assert.AreNotEqual(elder.sharedMaterial.mainTexture,child.sharedMaterial.mainTexture);
            Assert.Less(child.bounds.size.y,elder.bounds.size.y*.8f);
            yield return AdvanceUntil(()=>Runner.WaitingChoice);
            yield return PlayWait.Frames(3);
            Assert.IsFalse(Director.Player.GetComponentInChildren<Wolf.Combat.WeaponSwing>().enabled);
            Assert.IsTrue(Runner.WaitingChoice);
            Runner.Choose(0);
            yield return AdvanceUntil(()=>Runner.WaitingBeat=="ch05_scout");
            yield return PlayWait.Frames(3);
            Assert.AreEqual("ch05_scout",Runner.WaitingBeat);
            Assert.IsTrue(Director.Player.GetComponentInChildren<Wolf.Combat.WeaponSwing>().enabled);
            Assert.IsTrue(((Behaviour)Camera.main.GetComponent("CinemachineBrain")).enabled);
        }

        [UnityTest]
        public IEnumerator AshbyScoutByTheFire() => QuestionScout(1,0);

        [UnityTest]
        public IEnumerator AshbyScoutSword() => QuestionScout(0,2);

        [UnityTest]
        public IEnumerator AshbyScoutSilence() => QuestionScout(0,1);

        static IEnumerator QuestionScout(int translation,int fate)
        {
            yield return Enter("dlg_ch05_scout",SessionFlow.AshbyLevel);
            yield return AdvanceUntil(()=>Runner.WaitingChoice);
            yield return PlayWait.Frames(3);
            var ridge=Object.FindAnyObjectByType<AshbyRidge>();
            var prisoner=ridge.Scout.transform.Find("Scout");
            var pose=prisoner.GetComponentInChildren<UlfrPose>();
            Assert.IsNotNull(ridge.Scout.transform.Find("Hrolf's fire/WatchFire"));
            Assert.IsFalse(pose.enabled);
            Assert.IsTrue(pose.Groom.Find("NoseWrap").gameObject.activeInHierarchy);
            Assert.IsTrue(Runner.WaitingChoice);
            Runner.Choose(translation);
            yield return AdvanceUntil(()=>Runner.WaitingChoice);
            yield return PlayWait.Frames(3);
            Assert.IsTrue(Runner.WaitingChoice);
            Assert.IsTrue(pose.enabled);
            Runner.Choose(fate);
            yield return AdvanceUntil(()=>Runner.WaitingBeat=="ch05_camp");
            yield return PlayWait.Frames(3);
            Assert.AreEqual("ch05_camp",Runner.WaitingBeat);
            Assert.IsTrue(Services.Get<StoryService>().State.Flag(fate==0?"ch5_spared_scout":"ch5_scout_died").Truthy);
            Assert.IsFalse(prisoner.gameObject.activeInHierarchy);
            Assert.IsTrue(Director.Player.GetComponentInChildren<Wolf.Combat.WeaponSwing>().enabled);
            Director.Warp(new Vector3(0,.06f,-25),Quaternion.identity);
            yield return AdvanceUntil(()=>Runner.CurrentSequence=="dlg_ch05_camp");
            Assert.AreEqual("dlg_ch05_camp",Runner.CurrentSequence);
            Assert.IsFalse(ridge.Scout.activeSelf);
            Assert.IsTrue(prisoner.gameObject.activeSelf);
        }

        [UnityTest]
        public IEnumerator AshbyCouncilAtDusk()
        {
            yield return Enter("dlg_ch05_camp",SessionFlow.AshbyLevel);
            yield return PlayWait.Frames(4);
            var ridge=Object.FindAnyObjectByType<AshbyRidge>();
            Assert.IsTrue(ridge.Council.gameObject.activeInHierarchy);
            var jarl=ridge.Council.Find("Arnbjorn");
            var chair=ridge.Council.Find("Chair");
            Assert.IsNotNull(ridge.Council.Find("AshMap"));
            yield return AdvanceUntil(()=>Runner.Timeline.ShotIndex==3);
            yield return PlayWait.Frames(2);
            Assert.IsTrue(ridge.Escort.gameObject.activeSelf);
            Assert.Greater(jarl.position.y,.7f);
            yield return AdvanceUntil(()=>Runner.LastLineId=="ch05_0092");
            yield return PlayWait.Frames(2);
            Assert.Less(Camera.main.transform.forward.y,-.8f);
            yield return AdvanceUntil(()=>Runner.LastLineId=="ch05_0095");
            yield return PlayWait.Frames(2);
            Assert.AreEqual("ch05_0095",Runner.LastLineId);
            yield return AdvanceUntil(()=>Runner.LastLineId=="ch05_0097");
            yield return PlayWait.Frames(2);
            Assert.IsFalse(ridge.Escort.gameObject.activeSelf);
            Assert.AreEqual(chair.position,jarl.position);
            Assert.Less(Vector3.Dot(chair.forward,jarl.forward),-.99f);
            yield return AdvanceUntil(()=>Runner.WaitingChoice);
            yield return PlayWait.Frames(3);
            Assert.IsFalse(Director.Player.GetComponentInChildren<Wolf.Combat.WeaponSwing>().enabled);
            Assert.IsTrue(Runner.WaitingChoice);
            Runner.Choose(2);
            yield return AdvanceUntil(()=>Runner.CurrentSequence=="dlg_ch05_camp_menu");
            yield return PlayWait.Frames(3);
            Assert.AreEqual("dlg_ch05_camp_menu",Runner.CurrentSequence);
            Assert.IsFalse(ridge.Council.gameObject.activeSelf);
            Assert.IsFalse(ridge.Escort.gameObject.activeSelf);
            Assert.IsTrue(Director.Player.GetComponentInChildren<Wolf.Combat.WeaponSwing>().enabled);
        }

        [UnityTest]
        public IEnumerator AshbyCampVisits()
        {
            Services.Get<StoryService>().Apply(Wolf.Story.Effects.Parse("set wynstan_joined; set ch4_psalter_bought"));
            yield return Enter("dlg_ch05_camp_menu",SessionFlow.AshbyLevel);
            yield return PlayWait.Frames(4);
            var ridge=Object.FindAnyObjectByType<AshbyRidge>();
            var gear=Director.Player.GetComponentInChildren<Wolf.Combat.WeaponSwing>();
            Assert.IsTrue(ridge.Psalter.gameObject.activeInHierarchy);
            foreach(var (name,x,z) in new[]{("eydis",-9,-20),("wynstan",7,-28),("sigtrygg",-9,-32)})
            {
                yield return AdvanceUntil(()=>Runner.WaitingChoice);
                Assert.AreEqual("dlg_ch05_camp_menu",Runner.CurrentSequence);
                Assert.IsTrue(gear.enabled);
                Runner.Choose(0);
                yield return AdvanceUntil(()=>Runner.WaitingBeat!=null);
                Assert.AreEqual("ch05_"+name,Runner.WaitingBeat);
                Director.Warp(new Vector3(x,.06f,z),Quaternion.identity);
                yield return AdvanceUntil(()=>Runner.CurrentSequence=="dlg_ch05_camp_"+name);
                yield return PlayWait.Frames(3);
                Assert.IsFalse(gear.enabled);
                yield return AdvanceUntil(()=>Runner.WaitingChoice);
                yield return PlayWait.Frames(2);
                Runner.Choose(0);
                if(name=="sigtrygg")
                {
                    yield return AdvanceUntil(()=>Runner.Timeline.Playing);
                    yield return PlayWait.Frames(2);
                    Assert.Less(ridge.GreyShield.position.x,ridge.Sigtrygg.position.x);
                    yield return AdvanceUntil(()=>Runner.WaitingChoice);
                    Runner.Choose(0);
                }
                yield return AdvanceUntil(()=>Runner.CurrentSequence=="dlg_ch05_camp_menu");
                Assert.AreEqual("dlg_ch05_camp_menu",Runner.CurrentSequence);
                Assert.IsTrue(gear.enabled);
            }
        }

        [UnityTest]
        public IEnumerator AshbyFordHymn()
        {
            yield return Enter("dlg_ch05_camp_river",SessionFlow.AshbyLevel);
            yield return PlayWait.Frames(4);
            var ridge=Object.FindAnyObjectByType<AshbyRidge>();
            Assert.IsTrue(ridge.NightCamp.Find("Ford watch/Saxon sentry").gameObject.activeInHierarchy);
            Assert.IsFalse(ridge.Psalter.gameObject.activeInHierarchy);
            Assert.IsFalse(Director.Player.GetComponentInChildren<Wolf.Combat.WeaponSwing>().enabled);
            yield return AdvanceUntil(()=>Runner.LastLineId=="ch05_0227");
            yield return PlayWait.Frames(2);
            yield return AdvanceUntil(()=>Runner.WaitingChoice);
            yield return PlayWait.Frames(2);
            Assert.IsTrue(Runner.WaitingChoice);
            Runner.Choose(0);
            yield return PlayWait.Frames(3);
            yield return AdvanceUntil(()=>Runner.WaitingChoice);
            Assert.IsTrue(Runner.WaitingChoice);
            Runner.Choose(0);
            yield return AdvanceUntil(()=>Runner.CurrentSequence=="dlg_ch05_camp_menu");
            Assert.AreEqual("dlg_ch05_camp_menu",Runner.CurrentSequence);
            Assert.IsTrue(Services.Get<StoryService>().State.Flag("ch5_spoke_across_river").Truthy);
            Assert.IsTrue(Director.Player.GetComponentInChildren<Wolf.Combat.WeaponSwing>().enabled);
            yield return AdvanceUntil(()=>Runner.WaitingChoice);
            Runner.Choose(2);
            yield return AdvanceUntil(()=>Runner.WaitingBeat=="ch05_rest");
            Assert.AreEqual("ch05_rest",Runner.WaitingBeat);
            Director.Warp(new Vector3(5,.06f,-20),Quaternion.identity);
            yield return AdvanceUntil(()=>Runner.CurrentSequence=="dlg_ch05_battle_morning");
            Assert.AreEqual("dlg_ch05_battle_morning",Runner.CurrentSequence);
            Assert.IsFalse(ridge.NightCamp.gameObject.activeSelf);
        }

        [UnityTest]
        public IEnumerator AshbyMorningMuster()
        {
            yield return Enter("dlg_ch05_battle_morning",SessionFlow.AshbyLevel);
            yield return PlayWait.Frames(4);
            var ridge=Object.FindAnyObjectByType<AshbyRidge>();
            var film=Runner.Timeline;
            for(int i=0;i<9;i++)
            {
                yield return AdvanceUntil(()=>film.ShotIndex==i);
                yield return null;
                Assert.AreEqual(i,film.ShotIndex);
                Assert.IsTrue(ridge.Muster.gameObject.activeInHierarchy);
                if(i==5)
                {
                    var fighter=ridge.Wall.Fyrd.GetChild(1);
                    Assert.IsFalse(fighter.GetComponentInChildren<UlfrPose>().enabled);
                    Assert.Less(fighter.Find("Shield").localPosition.y,.6f);
                }
            }
            yield return AdvanceUntil(()=>Runner.WaitingChoice);
            Assert.IsTrue(Runner.WaitingChoice);
            Runner.Choose(1);
            yield return AdvanceUntil(()=>film.Playing);
            for(int i=0;i<5;i++)
            {
                yield return AdvanceUntil(()=>film.ShotIndex==i);
                film.Advance(i==2?1.63f:.54f);
                yield return null;
                var volley=ridge.Muster.Find("Volley");
                Assert.AreEqual(i==2,volley.gameObject.activeInHierarchy);
                if(i==2)
                {
                    Assert.Less(ridge.Wall.Danes.position.y,-.35f);
                    Assert.IsTrue(volley.Cast<Transform>().Any(a=>a.gameObject.activeSelf && a.up.y<0));
                    Assert.IsTrue(ridge.Wall.Water.HasPropertyBlock());
                    yield return PlayWait.Frames(16);
                    Assert.Greater(ridge.Spray.particleCount,0);
                }
            }
            yield return AdvanceUntil(()=>Runner.WaitingBeat=="ch05_hinge");
            yield return null;
            Assert.AreEqual("ch05_hinge",Runner.WaitingBeat);
            Assert.AreEqual(Vector3.zero,ridge.Wall.Danes.position);
            Assert.IsTrue(ridge.Wall.Fyrd.GetComponentsInChildren<UlfrPose>().All(a=>a.enabled));
            Assert.IsFalse(ridge.Muster.gameObject.activeSelf);
            Assert.IsFalse(ridge.Wall.Water.HasPropertyBlock());
            Assert.IsFalse(ridge.Wall.Danes.gameObject.activeSelf);
        }

        [UnityTest]
        public IEnumerator GapCheckpointCarriesTheBattleIntoTheShallows()
        {
            Services.Get<StoryService>().Apply(Wolf.Story.Effects.Parse("set ch5_held_long; set eydis_saw_betrayal"));
            yield return Enter("dlg_ch05_collapse",SessionFlow.AshbyLevel);
            yield return PlayWait.Frames(3);
            var ridge=Object.FindAnyObjectByType<AshbyRidge>();
            var film=Runner.Timeline;
            string key="";
            for(int i=0;i<360 && Runner.CurrentSequence=="dlg_ch05_collapse";i++)
            {
                if(film.Playing)
                {
                    string shot=film.CutsceneId+"_"+film.ShotIndex;
                    if(key!=shot)
                    {
                        key=shot;
                        yield return null;
                        if(key=="cs_ch05_collapse_1_1")
                        {
                            film.Advance(.82f);
                            yield return PlayWait.Frames(3);
                            var grip=ridge.Ravens.Find("Grim/War axe");
                            Assert.IsTrue(grip.gameObject.activeInHierarchy);
                            Assert.Greater(grip.localPosition.y,1.45f);
                        }
                        if(key=="cs_ch05_collapse_5_0")
                            Assert.IsFalse(ridge.Wall.Danes.Find("Eydis/Shield").gameObject.activeSelf);
                        if(key=="cs_ch05_collapse_7_2")
                        {
                            Assert.IsTrue(ridge.Flock.gameObject.activeInHierarchy);
                            Assert.AreEqual(13,ridge.Flock.childCount);
                            Assert.Greater(Camera.main.transform.forward.y,.8f);
                        }
                    }
                    film.Advance(.65f);
                }
                yield return null;
            }
            Assert.AreEqual("dlg_ch05_aftermath",Runner.CurrentSequence);
            Assert.IsFalse(ridge.Flock.gameObject.activeSelf);
            Assert.IsTrue(ridge.Wall.Fyrd.gameObject.activeSelf);
            Assert.IsFalse(ridge.Wall.Danes.gameObject.activeSelf);
        }

        [UnityTest]
        public IEnumerator AshbyAftermathCheckpoint()
        {
            yield return Enter("dlg_ch05_aftermath",SessionFlow.AshbyLevel);
            yield return PlayWait.Frames(5);
            var ridge=Object.FindAnyObjectByType<AshbyRidge>();
            var pose=Director.Player.GetComponentInChildren<UlfrPose>();
            Assert.IsFalse(pose.enabled);
            Assert.IsFalse(Camera.main.GetComponents<Behaviour>().Single(b=>b.GetType().Name=="CinemachineBrain").enabled);
            Assert.IsTrue(ridge.Wall.Fyrd.gameObject.activeInHierarchy);
            yield return AdvanceUntil(()=>Runner.LastLineId=="ch05_0261");
            yield return null;
            var pole=ridge.Wall.Fyrd.GetChild(0).Find("Spear");
            Assert.Less(pole.up.y,-.4f);
            yield return AdvanceUntil(()=>Runner.WaitingChoice);
            Assert.IsTrue(Runner.WaitingChoice);
            yield return PlayWait.Frames(24);
            Assert.Greater(pole.up.y,.75f);
            Assert.IsNull(ridge.Wall.Fyrd.Find("Cuthwine"));
            Runner.Choose(0);
            yield return null;
            yield return AdvanceUntil(()=>Runner.WaitingChoice);
            Assert.IsTrue(Runner.WaitingChoice);
            Runner.Choose(0);
            yield return AdvanceUntil(()=>Runner.CurrentSequence=="dlg_ch05_cart");
            yield return null;
            Assert.AreEqual("dlg_ch05_cart",Runner.CurrentSequence);
            Assert.IsTrue(ridge.Escort.gameObject.activeInHierarchy);
            Assert.IsFalse(ridge.Wall.Fyrd.gameObject.activeInHierarchy);
            Assert.That(ridge.Cart.InverseTransformPoint(pose.transform.position).y,Is.InRange(1f,1.15f));
        }

        [UnityTest]
        public IEnumerator SparedScoutReturnsToTheFord()
        {
            Services.Get<StoryService>().Apply(Wolf.Story.Effects.Parse("set ch5_spared_scout"));
            yield return Enter("dlg_ch05_aftermath",SessionFlow.AshbyLevel);
            for(int i=0;i<2;i++)
            {
                yield return AdvanceUntil(()=>Runner.WaitingChoice);
                Assert.IsTrue(Runner.WaitingChoice);
                Runner.Choose(1);
                yield return null;
            }
            yield return AdvanceUntil(()=>Runner.LastSpeaker=="cuthwine");
            Assert.AreEqual("ch05_0304",Runner.LastLineId);
            yield return null;
            var witness=GameObject.Find("Cuthwine").transform;
            Assert.IsNotNull(witness.Find("Spear/WallSpear"));
            Assert.IsTrue(witness.GetComponentInChildren<UlfrPose>().Groom.Find("NoseWrap").gameObject.activeInHierarchy);
            Assert.Greater(witness.position.z,4.75f);
            yield return AdvanceUntil(()=>Runner.CurrentSequence=="dlg_ch05_cart");
            Assert.AreEqual("dlg_ch05_cart",Runner.CurrentSequence);
            Assert.IsFalse(witness.gameObject.activeInHierarchy);
        }

        [UnityTest]
        public IEnumerator CartCheckpointPlacesUlfrOnTheStraw()
        {
            yield return Enter("dlg_ch05_cart",SessionFlow.AshbyLevel);
            yield return PlayWait.Frames(5);
            var ridge=Object.FindAnyObjectByType<AshbyRidge>();
            var pose=Director.Player.GetComponentInChildren<UlfrPose>();
            var rig=pose.GetComponent<Animator>();
            var head=ridge.Cart.InverseTransformPoint(rig.GetBoneTransform(HumanBodyBones.Head).position);
            Assert.IsFalse(Camera.main.GetComponents<Behaviour>().Single(b=>b.GetType().Name=="CinemachineBrain").enabled);
            Assert.IsFalse(pose.enabled);
            Assert.IsNotNull(ridge.Cart.Find("Litter"));
            Assert.IsTrue(ridge.Cart.Find("Fetters").gameObject.activeInHierarchy);
            Assert.IsTrue(rig.GetBoneTransform(HumanBodyBones.Head).Find("Dressing").gameObject.activeInHierarchy);
            Assert.That(head.y,Is.InRange(.99f,1.27f),head.ToString());
            Assert.That(head.z,Is.InRange(-1.05f,-.56f),head.ToString());
            Assert.IsTrue(ridge.Escort.gameObject.activeInHierarchy && ridge.Draught.gameObject.activeInHierarchy);
            float z=ridge.Cart.position.z;
            var wheels=ridge.Wheels.localRotation;
            yield return PlayWait.Frames(8);
            Assert.Greater(ridge.Cart.position.z,z);
            Assert.Greater(Quaternion.Angle(wheels,ridge.Wheels.localRotation),.01f);
            Assert.That(ridge.Escort.InverseTransformPoint(ridge.Beornoth.position).y,Is.EqualTo(.98f).Within(.01f));
            yield return AdvanceUntil(()=>Runner.Timeline.ShotIndex==4);
            yield return null;
            Assert.Greater(Camera.main.transform.forward.y,.8f);
        }

        [UnityTest]
        public IEnumerator AshbyHingeHoldsUntilTheRavensWithdraw()
        {
            yield return Enter("dlg_ch05_battle_morning",SessionFlow.AshbyLevel);
            Time.captureDeltaTime=.1f;
            yield return AdvanceUntil(()=>Runner.WaitingChoice);
            Assert.IsTrue(Runner.WaitingChoice);
            Runner.Choose(0);
            yield return AdvanceUntil(()=>Runner.WaitingBeat=="ch05_hinge");
            Assert.AreEqual("ch05_hinge",Runner.WaitingBeat);
            Director.Warp(new Vector3(0,.06f,-5),Quaternion.identity);
            var wall=Object.FindAnyObjectByType<ShieldWall>();
            yield return PlayWait.Until(()=>wall.Window,360);
            Assert.IsTrue(wall.Window);
            var warrior=wall.Ridge.Ravens.GetComponentInChildren<UlfrPose>();
            Assert.IsTrue(warrior && warrior.Headgear);
            var head=warrior.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Head);
            var offset=head.InverseTransformPoint(warrior.Headgear.position);
            yield return Obey(wall,16);
            Assert.Less(Vector3.Distance(head.TransformPoint(offset),warrior.Headgear.position),.008f);
            Assert.Less(wall.Ridge.Ravens.localPosition.z,-7f);
            yield return AdvanceUntil(()=>Runner.CurrentSequence=="dlg_ch05_collapse");
            Assert.AreEqual("dlg_ch05_collapse",Runner.CurrentSequence);
            Assert.IsTrue(Services.Get<StoryService>().State.Flag("ch5_held_long").Truthy);
            Assert.IsFalse(Services.Get<GameModeService>().Has(GameMode.ShieldWall));
        }

        static IEnumerator AdvanceUntil(System.Func<bool> done)
        {
            for(int frame=0;frame<600 && !done();frame++)
            {
                if(Runner.Timeline.Playing) Runner.Timeline.Advance(1);
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator AshbyRecapLeadsToCyneburh()
        {
            yield return Enter("dlg_act1_end",SessionFlow.AshbyLevel);
            yield return PlayWait.Until(()=>SceneManager.GetActiveScene().name==SessionFlow.CourtLevel && Runner,900);
            Assert.AreEqual(SessionFlow.CourtLevel,SceneManager.GetActiveScene().name);
            Assert.IsTrue(Director && Runner);
        }

        [UnityTest]
        public IEnumerator CourtWardrobe()
        {
            yield return Enter("dlg_ch06_roam",SessionFlow.CourtLevel);
            var slots=new System.Collections.Generic.HashSet<string>();
            int portraits=0;
            foreach(var pose in Object.FindObjectsByType<UlfrPose>(FindObjectsInactive.Include))
            {
                if(!pose.isActiveAndEnabled || !pose.Groom) continue;
                var body=pose.GetComponentInChildren<SkinnedMeshRenderer>();
                int index=body.sharedMesh.GetBlendShapeIndex(pose.CastSlot);
                if(index<0)continue;
                Assert.IsTrue(slots.Add(pose.CastSlot),pose.CastSlot);
                Assert.AreEqual(100f,body.GetBlendShapeWeight(index),pose.CastSlot);
                if(!body.enabled || portraits>=16)continue;
                var centre=pose.Groom.TransformPoint(0,1.47f,.04f);
                ArtStudy("Court-"+portraits.ToString("00"),centre+pose.transform.TransformDirection(new Vector3(.29f,.085f,.84f)),centre);
                portraits++;
            }
            Assert.IsNotEmpty(slots);
        }

        [UnityTest]
        public IEnumerator CourtRoutesReachEveryObjective()
        {
            yield return Enter("dlg_ch06_roam",SessionFlow.CourtLevel);
            yield return AdvanceUntil(()=>Runner.WaitingBeat=="ch06_roam");
            CheckRoutes(false);
        }

        [UnityTest]
        public IEnumerator TablesAndHearthsStopTheWalker()
        {
            yield return Enter("dlg_ch06_roam",SessionFlow.CourtLevel);
            yield return AdvanceUntil(()=>Runner.WaitingBeat=="ch06_roam");
            var m=Director;
            var body=m.Player.GetComponent<CharacterController>();
            Vector3 Walk(Vector3 from,Vector3 way)
            {
                m.Warp(from,Quaternion.identity);
                Physics.SyncTransforms();
                for(int i=0;i<60;i++)body.Move(way*.05f+Vector3.down*.02f);
                return m.Player.position;
            }
            var hall=new Vector3(0,.2f,20.5f);
            Assert.Less(Walk(hall,Vector3.forward).z,23.5f,"the king's table");
            Assert.Greater(Walk(new Vector3(-1.6f,.2f,22.1f),Vector3.left).x,-3.6f,"the hearth");
            Assert.Greater(Walk(new Vector3(0,.2f,18),Vector3.forward).z,20.5f,"the floor between them is free");
        }

        [UnityTest]
        public IEnumerator FenNightRoutes()
        {
            var state=Services.Get<StoryService>().State;
            state.Flags["ch10_complete"]=Wolf.Story.Value.True;
            for(int route=0;route<3;route++)
            {
                foreach(var k in new[]{"a3_camp_betrayed","a3_wrong_accused","a3_informer_caught"})state.Flags.Remove(k);
                yield return Enter(route==2?"dlg_ch11_raid":"dlg_ch11_informer",SessionFlow.CourtLevel);
                var m=Director;
                var raid=m.GetComponent<SomersetRaid>();
                int answers=0,fights=0;
                for(int i=0;i<500;i++)
                {
                    var o=m.Current;
                    if(Runner.Timeline.Playing)Runner.Timeline.Advance(6);
                    else if(Runner.WaitingChoice)Runner.Choose(route==0&&answers++==0?2:0);
                    else if(o)
                    {
                        if(o.BeatId=="ch11_truce")break;
                        if(o.Zone)m.Warp(o.transform.position-Vector3.up*.96f,Quaternion.identity);
                        else if(o.Play==raid)
                        {
                            fights++;
                            yield return PlayWait.Frames(6);
                            foreach(var enemy in raid.Fight.Enemies)
                                enemy.Self.TakeHit(new AttackSnapshot{Weapon=WeaponKind.Sword,DamageScale=50,Unblockable=true},raid.Fight.Player);
                            yield return PlayWait.Until(()=>!raid.Fight.IsRunning,90);
                        }
                    }
                    yield return null;
                }
                Assert.AreEqual("ch11_truce",Runner.WaitingBeat);
                Assert.AreEqual(route==0?0:1,fights);
                Assert.AreEqual(route==0,state.Flag("a3_informer_caught").Truthy);
                Assert.AreEqual(route==1,state.Flag("a3_wrong_accused").Truthy);
                Assert.AreEqual(route!=0,state.Flag("a3_camp_betrayed").Truthy);
            }
        }

        [UnityTest]
        public IEnumerator SwanholmTruce([Values(0,1,2,3)] int answer)
        {
            var state=Services.Get<StoryService>().State;
            state.Flags["ch11_complete"]=Wolf.Story.Value.True;
            state.Flags["a3_truce_messenger"]=Wolf.Story.Value.Of("tosti");
            yield return Enter("dlg_ch12_arrow",SessionFlow.CourtLevel);
            var m=Director;
            var c=m.GetComponent<Cyneburh>();
            var raid=m.GetComponent<SomersetRaid>();
            var input=m.Player.GetComponent<PlayerInputReader>();
            float JarlHead()=>c.Jarl.GetComponentInChildren<Animator>().GetBoneTransform(HumanBodyBones.Head).position.y;
            int crossings=0,waves=0,talk=0;
            bool truth=false,sank=false,answered=false;
            for(int i=0;i<1500;i++)
            {
                var o=m.Current;
                if(Runner.CurrentSequence=="dlg_ch12_truth"&&!truth&&!Runner.Timeline.Playing&&talk++>12)
                {
                    truth=true;
                    Assert.Less(JarlHead(),1.42f,"Sigtrygg sits by the fire");
                    CaptureView("truth");
                }
                if(Runner.Timeline.Playing)Runner.Timeline.Advance(9);
                else if(Runner.WaitingChoice)
                {
                    bool major=Runner.CurrentSequence=="dlg_ch12_choice"&&!answered;
                    answered|=major;
                    Runner.Choose(major?answer:0); // the killing blow asks again: 0 is "Strike."
                }
                else if(o)
                {
                    if(o.BeatId=="ch12_roam")break;
                    if(o.Zone)
                    {
                        yield return PlayWait.Frames(12);
                        CaptureView(o.BeatId+answer);
                        m.Warp(o.transform.position-Vector3.up*.96f,Quaternion.identity);
                    }
                    else if(o.Play==raid)
                    {
                        Assert.IsTrue(raid.Fight.IsRunning);
                        yield return PlayWait.Frames(8);
                        CaptureView("ambush"+answer);
                        Assert.AreEqual(answer==0||answer==3,c.Jarl.gameObject.activeSelf&&JarlHead()>1.3f,"Sigtrygg stands to fight");
                        for(int wave=0;wave<2;wave++)
                        {
                            Assert.AreEqual(wave,raid.Fight.Wave);
                            waves++;
                            var first=raid.Fight.Enemies.First(e=>e&&!e.Self.IsDead);
                            if(wave==0)
                            {
                                first.GetComponent<LocomotionMotor>().Teleport(Cyneburh.ThinIce[0]+Vector3.up*.05f,Quaternion.identity);
                                first.Self.Stagger(1);
                                yield return PlayWait.Until(()=>first.Self.IsDead,60);
                                sank=first.Self.IsDead&&first.transform.position.y< -1;
                            }
                            foreach(var enemy in raid.Fight.Enemies)
                                if(enemy)enemy.Self.TakeHit(new AttackSnapshot{Weapon=WeaponKind.Sword,DamageScale=50,Unblockable=true},raid.Fight.Player);
                            int now=wave;
                            yield return PlayWait.Until(()=>!raid.Fight.IsRunning||raid.Fight.Wave>now,600);
                            yield return PlayWait.Frames(4);
                            if(wave==0)
                            {
                                Assert.AreEqual(answer!=2,c.Jarl.gameObject.activeSelf&&c.Jarl.position.y<.1f,"Sigtrygg returns");
                                CaptureView("grim"+answer);
                            }
                        }
                    }
                    else
                    {
                        float end=o.BeatId=="ch12_mere"?190:374,start=m.Player.position.z;
                        input.MoveOverride=Vector2.up;
                        yield return PlayWait.Frames(50);
                        Assert.Greater(m.Player.position.z-start,.3f,o.BeatId);
                        CaptureView(o.BeatId);
                        if(o.BeatId=="ch12_mere")
                        {
                            input.MoveOverride=Vector2.zero;
                            m.Warp(new Vector3(772,.04f,112),Quaternion.identity);
                            yield return PlayWait.Until(()=>m.Player.position.x>781,240);
                            Assert.Greater(m.Player.position.x,781,"The reeds hide thin ice");
                            input.MoveOverride=Vector2.up;
                        }
                        m.Warp(new Vector3(800,.04f,end-.3f),Quaternion.identity);
                        yield return PlayWait.Until(()=>m.Current!=o,90);
                        input.MoveOverride=null;
                        crossings++;
                    }
                }
                yield return null;
            }
            Assert.AreEqual("ch12_roam",Runner.WaitingBeat,Runner.CurrentSequence+" "+m.Current?.BeatId);
            CaptureView("thaw"+answer);
            Assert.AreEqual(2,crossings);Assert.AreEqual(2,waves);Assert.IsTrue(truth);Assert.IsTrue(sank,"The ice broke");
            Assert.IsTrue(state.Flag(new[]{"a3_sigtrygg_forgiven","a3_sigtrygg_rejected","a3_sigtrygg_killed","a3_sigtrygg_unbound"}[answer]).Truthy);
            Assert.IsTrue(state.Flag("ch12_complete").Truthy);
        }

        [UnityTest]
        public IEnumerator FenCrossing()
        {
            var pad=InputSystem.AddDevice<Gamepad>();
            var state=Services.Get<StoryService>().State;
            state.Flags["ch10_complete"]=Wolf.Story.Value.True;
            state.Flags["a2_saved_leofrun"]=Wolf.Story.Value.True;
            state.FactionValues[(int)Wolf.Story.Faction.Folk]=45;
            try
            {
                yield return Enter("dlg_ch10_bank",SessionFlow.CourtLevel);
                var m=Director;
                var c=m.GetComponent<Cyneburh>();
                var raid=m.GetComponent<SomersetRaid>();
                var input=m.Player.GetComponent<PlayerInputReader>();
                int battles=0,runs=0,rows=0,bank=0;
                for(int i=0;i<2400;i++)
                {
                    var o=m.Current;
                    if(Runner.Timeline.Playing)Runner.Timeline.Advance(6);
                    else if(Runner.WaitingChoice)
                        Runner.Choose(Runner.CurrentSequence=="dlg_ch10_bank"&&bank++<2?1:0);
                    else if(o)
                    {
                        if(o.BeatId=="ch11_roam")break;
                        if(o.BeatId=="ch10_bank")m.FinishObjective(c);
                        else if(o.Zone)m.Warp(o.transform.position-Vector3.up*.96f,Quaternion.identity);
                        else if(o.Play==raid)
                        {
                            Assert.IsTrue(raid.Fight.IsRunning);
                            battles++;
                            yield return PlayWait.Frames(6);
                            CaptureView(o.BeatId);
                            foreach(var enemy in raid.Fight.Enemies)
                                enemy.Self.TakeHit(new AttackSnapshot{Weapon=WeaponKind.Sword,DamageScale=50,Unblockable=true},raid.Fight.Player);
                            yield return PlayWait.Until(()=>!raid.Fight.IsRunning,90);
                        }
                        else if(o.Marker||o.BeatId=="ch11_channel")
                        {
                            if(o.Marker)m.Warp(o.Marker.position+new Vector3(0,.05f,-1.3f),Quaternion.identity);
                            else
                            {
                                Assert.Less(rows,4);
                                if(rows==1){input.MoveOverride=Vector2.right;yield return PlayWait.Frames(2);input.MoveOverride=null;}
                                rows++;
                            }
                            yield return PlayWait.Frames(3);
                            CaptureView(o.BeatId);
                            InputSystem.QueueStateEvent(pad,new GamepadState(GamepadButton.West));
                            yield return PlayWait.Frames(3);
                            InputSystem.QueueStateEvent(pad,new GamepadState());
                            yield return PlayWait.Frames(2);
                        }
                        else
                        {
                            runs++;
                            float end=o.BeatId switch{"ch11_punt"=>146,"ch11_landing"=>300,"ch11_lode_punt"=>451,"ch11_skates"=>699,"ch11_mere"=>1102,_=>0};
                            Assert.Greater(end,0,o.BeatId);
                            float start=m.Player.position.z;
                            input.MoveOverride=Vector2.up;
                            yield return PlayWait.Frames(35);
                            Assert.Greater(m.Player.position.z-start,.3f,o.BeatId);
                            CaptureView(o.BeatId);
                            if(o.BeatId=="ch11_skates")
                            {
                                input.MoveOverride=Vector2.zero;
                                m.Warp(new Vector3(597,.04f,493),Quaternion.identity);
                                yield return PlayWait.Until(()=>m.Player.position.z<480,180);
                                Assert.Less(m.Player.position.z,480);
                                input.MoveOverride=Vector2.up;
                            }
                            m.Warp(new Vector3(600,.04f,end-.3f),Quaternion.identity);
                            yield return PlayWait.Until(()=>m.Current!=o,90);
                            input.MoveOverride=null;
                        }
                    }
                    yield return null;
                }
                Assert.AreEqual("ch11_roam",Runner.WaitingBeat,Runner.CurrentSequence+" "+m.Current?.BeatId);
                Assert.AreEqual(3,battles);Assert.AreEqual(5,runs);Assert.AreEqual(4,rows);
                foreach(string key in new[]{"bank_wounded_done","bank_roll_done","a3_fen_scouts","ch11_complete"})
                    Assert.IsTrue(state.Flag(key).Truthy,key);
            }
            finally{InputSystem.RemoveDevice(pad);}
        }

        [UnityTest]
        public IEnumerator TwelfthRescues()
        {
            var state=Services.Get<StoryService>().State;
            state.Flags["ch9_complete"]=Wolf.Story.Value.True;
            state.Flags["ch8_complete"]=Wolf.Story.Value.True;
            state.Flags["a2_eydis_captured"]=Wolf.Story.Value.True;
            state.Flags["a2_waldric_spared"]=Wolf.Story.Value.True;
            state.Flags["a2_case_strength"]=Wolf.Story.Value.Of(2);
            var pad=InputSystem.AddDevice<Gamepad>();
            try
            {
                for(int route=0;route<3;route++)
                {
                    foreach(var key in new[]{"ch10_complete","a2_saved_leofrun","a2_saved_king","a2_saved_wynstan","a2_eydis_escaped"})state.Flags.Remove(key);
                    yield return Enter(route==0?"dlg_ch10_letter":"dlg_ch10_fires",SessionFlow.CourtLevel);
                    var m=Director;
                    var c=m.GetComponent<Cyneburh>();
                    var raid=m.GetComponent<SomersetRaid>();
                    int fights=0,actions=0;
                    for(int i=0;i<1350;i++)
                    {
                        var o=m.Current;
                        if(Runner.Timeline.Playing)Runner.Timeline.Advance(6);
                        else if(Runner.WaitingChoice)Runner.Choose(Runner.CurrentSequence=="dlg_ch10_fires"?route:0);
                        else if(o)
                        {
                            if(o.BeatId=="ch10_bank")break;
                            if(o.BeatId=="ch07_roam")m.FinishObjective(c);
                            else if(o.Zone)m.Warp(o.transform.position-Vector3.up*.96f,Quaternion.identity);
                            else if(o.Play is ShieldWall wall)
                            {
                                Assert.AreEqual(8,wall.Strength);
                                yield return PlayWait.Frames(5);
                                CaptureView("door");
                                m.FinishObjective(wall,"win");
                            }
                            else if(o.Play==raid)
                            {
                                Assert.IsTrue(raid.Fight.IsRunning,o.BeatId);
                                Assert.That(m.Player.position.x,Is.EqualTo(370+route*30).Within(.5f));
                                fights++;
                                if(fights==1||fights==3)
                                {
                                    int x=370+route*30;
                                    for(int z=fights==1?5:69;z<=(fights==1?40:103);z++)
                                    {
                                        var feet=new Vector3(x,0,z);
                                        foreach(var hit in Physics.OverlapCapsule(feet+Vector3.up*.55f,feet+Vector3.up*1.5f,.4f,~0,QueryTriggerInteraction.Ignore))
                                            if(!hit.GetComponentInParent<Combatant>())Assert.Fail($"Street blocked by {hit.name} at {feet}");
                                    }
                                }
                                yield return PlayWait.Frames(5);
                                Assert.Greater(Camera.main.transform.position.y,.12f,o.BeatId);
                                CaptureView(o.BeatId);
                                foreach(var enemy in raid.Fight.Enemies)
                                    enemy.Self.TakeHit(new AttackSnapshot{Weapon=WeaponKind.Sword,DamageScale=50,Unblockable=true},raid.Fight.Player);
                                yield return PlayWait.Until(()=>!raid.Fight.IsRunning,80);
                            }
                            else
                            {
                                actions++;
                                Assert.IsTrue(c.Blockades[route].gameObject.activeInHierarchy);
                                Assert.IsTrue(o.Marker,o.BeatId);
                                m.Warp(o.Marker.position+new Vector3(0,.06f,-1.6f),Quaternion.identity);
                                yield return PlayWait.Frames(3);
                                Assert.Greater(Camera.main.transform.position.y,.12f,o.BeatId);
                                if(actions==1)CaptureView(o.BeatId);
                                InputSystem.QueueStateEvent(pad,new GamepadState(GamepadButton.West));
                                yield return PlayWait.Frames(3);
                                InputSystem.QueueStateEvent(pad,new GamepadState());
                                yield return PlayWait.Frames(2);
                                Assert.LessOrEqual(actions,4);
                            }
                        }
                        yield return null;
                    }
                    Assert.AreEqual("ch10_bank",Runner.WaitingBeat,Runner.CurrentSequence+" "+m.Current?.BeatId);
                    Assert.AreEqual(4,fights);
                    Assert.AreEqual(new[]{4,2,3}[route],actions);
                    Assert.IsTrue(state.Flag("ch10_complete").Truthy);
                    Assert.IsTrue(state.Flag("a2_saved_"+new[]{"king","leofrun","wynstan"}[route]).Truthy);
                    Assert.IsFalse(c.Blockades[route].gameObject.activeInHierarchy);
                }
                Assert.IsTrue(state.Flag("a2_note_read").Truthy);
            }
            finally{InputSystem.RemoveDevice(pad);}
        }

        [UnityTest]
        public IEnumerator ProofAndAutumnErrands()
        {
            foreach(string route in new[]{"border","byre","mill","board"})
            {
                yield return Enter("dlg_ch09_"+route,SessionFlow.CourtLevel);
                var m=Director;
                var c=m.GetComponent<Cyneburh>();
                var raid=m.GetComponent<SomersetRaid>();
                int fights=0;
                for(int i=0;i<1300;i++)
                {
                    var o=m.Current;
                    if(Runner.Timeline.Playing)Runner.Timeline.Advance(6);
                    else if(Runner.WaitingChoice)Runner.Choose(Runner.CurrentSequence=="dlg_ch09_ring"?1:0);
                    else if(o)
                    {
                        if(o.BeatId=="ch07_roam")break;
                        if(o.Zone)m.Warp(o.transform.position-Vector3.up*.96f,Quaternion.identity);
                        else if(o.Play==raid)
                        {
                            Assert.IsTrue(raid.Fight.IsRunning);
                            fights++;
                            yield return PlayWait.Frames(5);
                            CaptureView(o.BeatId);
                            foreach(var enemy in raid.Fight.Enemies)
                                enemy.Self.TakeHit(new AttackSnapshot{Weapon=WeaponKind.Sword,DamageScale=50,Unblockable=true},raid.Fight.Player);
                            yield return PlayWait.Until(()=>!raid.Fight.IsRunning,80);
                        }
                        else
                        {
                            Assert.IsTrue(c.Chest.gameObject.activeInHierarchy,o.BeatId);
                            yield return PlayWait.Frames(4);
                            CaptureView("vigil");
                            var pad=InputSystem.AddDevice<Gamepad>();
                            try
                            {
                                m.Warp(c.Chest.position+Vector3.forward*1.25f,Quaternion.Euler(0,180,0));
                                InputSystem.QueueStateEvent(pad,new GamepadState(GamepadButton.West));
                                yield return PlayWait.Frames(3);
                                InputSystem.QueueStateEvent(pad,new GamepadState());
                                yield return PlayWait.Frames(2);
                                Assert.AreNotSame(o,m.Current);
                            }
                            finally { InputSystem.RemoveDevice(pad); }
                        }
                    }
                    yield return null;
                }
                Assert.AreEqual("ch07_roam",Runner.WaitingBeat,Runner.CurrentSequence+" "+m.Current?.BeatId);
                Assert.AreEqual(route=="board"?2:route=="border"?0:1,fights);
            }
            Assert.IsTrue(Services.Get<StoryService>().State.Flag("ch9_complete").Truthy);
        }

        [UnityTest]
        public IEnumerator WolvesRunAtTheSpring()
        {
            yield return Enter("dlg_sq_selwood",SessionFlow.CourtLevel);
            yield return AdvanceUntil(()=>
            {
                var o=Director.Current;
                if(o && o.BeatId=="sq_wolves")return true;
                if(o && o.Zone)Director.Warp(o.transform.position-Vector3.up*.96f,Quaternion.identity);
                return false;
            });
            Assert.AreEqual("sq_wolves",Director.Current.BeatId);
            var wolf=Object.FindObjectsByType<SkinnedMeshRenderer>(FindObjectsSortMode.None).First(s=>s.sharedMesh.name.Contains("Wolf") && s.transform.parent.position.x<256);
            int Pose(string id)=>wolf.sharedMesh.GetBlendShapeIndex(id);
            float gather=0,reach=0,snap=0;
            int shot=0;
            var at=wolf.transform.parent.position;
            yield return Seconds(()=>
            {
                gather=Mathf.Max(gather,wolf.GetBlendShapeWeight(Pose("Gather")));
                reach=Mathf.Max(reach,wolf.GetBlendShapeWeight(Pose("Reach")));
                snap=Mathf.Max(snap,wolf.GetBlendShapeWeight(Pose("Snap")));
                if(shot==0 && gather>0)shot=1;
                if(shot==1 && wolf.GetBlendShapeWeight(Pose("Gather"))>70){CloseUp("wolf_gather",wolf.transform.parent,new Vector3(2.2f,.8f,.6f),new Vector3(0,.5f,0));shot=2;}
                if(shot==2 && wolf.GetBlendShapeWeight(Pose("Reach"))>70){CloseUp("wolf_reach",wolf.transform.parent,new Vector3(2.2f,.8f,.6f),new Vector3(0,.5f,0));CaptureView("wolf_player",1200,675);shot=3;}
                if(shot==3 && snap>70){CloseUp("wolf_snap",wolf.transform.parent,new Vector3(1.1f,.9f,1.6f),new Vector3(0,.6f,.3f));CaptureView("wolf_bite",1200,675);shot=4;}
                return shot==4;
            },12);
            Assert.Greater(gather,70);
            Assert.Greater(reach,70);
            Assert.Greater(snap,70,"The wolf should snap before its bite lands.");
            Assert.Greater(Vector3.Distance(at,wolf.transform.parent.position),2);
        }

        [UnityTest]
        public IEnumerator WestPaths()
        {
            yield return Enter("dlg_sq_selwood",SessionFlow.CourtLevel);
            yield return AdvanceUntil(()=>Director.Current);
            CheckRoutes(true);
        }

        [UnityTest]
        public IEnumerator JournalTravelAndReplayProtectCampaign()
        {
            var keys=InputSystem.AddDevice<Gamepad>();
            try
            {
                yield return Enter("dlg_ch11_camp",SessionFlow.CourtLevel);
                yield return AdvanceUntil(()=>Runner.WaitingBeat=="ch11_roam");
                var state=Services.Get<StoryService>().State;
                state.Discovered.Add("ch04_roam");
                state.RecordLine("Ulfr","The ferry is ready.");
                state.Completed.Add("Watch the fire");
                state.SecondsPlayed=3700;
                Assert.IsTrue(state.Discovered.Contains("ch11_roam"));
                IEnumerator Press(GamepadButton key)
                {
                    InputSystem.QueueStateEvent(keys,new GamepadState(key));
                    yield return PlayWait.Frames(3);
                    InputSystem.QueueStateEvent(keys,new GamepadState());
                    yield return PlayWait.Frames(3);
                }
                yield return PlayWait.Frames(8);
                var input=Director.Player.GetComponent<PlayerInputReader>();
                Assert.IsTrue(input.Live,"Gameplay map inactive");
                Assert.IsTrue(SessionFlow.CanSave,"Not at a safe point");
                Assert.IsTrue(GameObject.Find("PauseMenu")!=null,"Shell missing");
                var pause=GameObject.Find("PauseMenu").GetComponent<UIDocument>();
                var resume=pause.rootVisualElement.Q<Button>("resume");
                pause.SendMessage("Open");
                yield return PlayWait.Frames(4);
                Assert.IsTrue(resume.worldBound.width>0);
                yield return PanelStudy(pause,"pause");
                pause.SendMessage("Close");
                yield return PlayWait.Frames(4);
                Director.Warp(new Vector3(614,.055f,285),Quaternion.identity);
                yield return PlayWait.Frames(3);
                yield return Press(GamepadButton.DpadRight);
                Assert.IsTrue(_saves.Exists("quick"));
                var saved=_saves.Read("quick");
                Assert.AreEqual("dlg_ch11_camp",saved.Resume.Sequence);
                Assert.IsTrue(saved.Other.Has("roamPose"));
                var start=Runner;
                SessionFlow.Load("quick");
                yield return Seconds(()=>Runner && Runner!=start && Runner.WaitingBeat=="ch11_roam",12);
                Assert.That(Director.Player.position.z,Is.EqualTo(285).Within(.3));
                state=Services.Get<StoryService>().State;
                Assert.IsTrue(saved.Story.Transcript.Contains("Ulfr  •  The ferry is ready."));
                Assert.IsTrue(saved.Story.Completed.Contains("Watch the fire"));
                Assert.GreaterOrEqual(saved.Story.SecondsPlayed,3700);
                yield return Press(GamepadButton.DpadUp);
                Assert.AreEqual(GameMode.Menu,Services.Get<GameModeService>().Current);
                var ui=Object.FindObjectsByType<UIDocument>().First(d=>d.rootVisualElement?.Q<Button>("journal-Travel")!=null);
                IEnumerator Click(string label)
                {
                    var b=ui.rootVisualElement.Q<Button>("journal-"+label);
                    Assert.IsNotNull(b,label);
                    Assert.IsTrue(b.enabledInHierarchy,label);
                    using(var submit=NavigationSubmitEvent.GetPooled()){submit.target=b;b.SendEvent(submit);}
                    yield return PlayWait.Frames(4);
                }
                var dir=System.Environment.GetEnvironmentVariable("WOLF_COURT_SHOTS");
                if(!string.IsNullOrEmpty(dir))
                {
                    Directory.CreateDirectory(dir);
                    var panel=ui.panelSettings;
                    var original=panel.targetTexture;
                    var rt=new RenderTexture(1280,720,24);
                    var shot=new Texture2D(1280,720,TextureFormat.RGB24,false);
                    try
                    {
                        panel.targetTexture=rt;
                        foreach(string page in new[]{"Quests","Travel","Tools"})
                        {
                            yield return Click(page);
                            var oldTarget=RenderTexture.active;
                            RenderTexture.active=rt;
                            try{shot.ReadPixels(new Rect(0,0,1280,720),0,0);}
                            finally{RenderTexture.active=oldTarget;}
                            File.WriteAllBytes(Path.Combine(dir,page+".png"),shot.EncodeToPNG());
                        }
                    }
                    finally{panel.targetTexture=original;Object.Destroy(shot);Object.Destroy(rt);}
                }
                yield return Click("Dialogue");
                Assert.IsTrue(ui.rootVisualElement.Query<Label>().ToList().Any(l=>l.text.Contains("ferry is ready")));
                yield return Click("Bonds");
                yield return Click("Replay");
                yield return Click("Tools");
                yield return Click("Photo mode");
                Assert.IsNotNull(GameObject.Find("Photo view"));
                yield return Press(GamepadButton.East);
                Assert.IsNull(GameObject.Find("Photo view"));
                yield return Press(GamepadButton.East);
                yield return Press(GamepadButton.DpadUp);
                yield return Click("Travel");
                yield return Click("Visit   /   Jorvik");
                yield return Seconds(()=>Runner && SceneManager.GetActiveScene().name==SessionFlow.JorvikLevel,12);
                Assert.AreEqual(SessionFlow.JorvikLevel,SceneManager.GetActiveScene().name);
                Runner.AutoAdvance=true;
                yield return Seconds(()=>Runner && Runner.WaitingBeat=="ch04_roam",8);
                Assert.AreEqual("ch04_roam",Runner.WaitingBeat);
                Assert.IsTrue(SessionFlow.Visiting);
                Assert.IsFalse(SessionFlow.CanSave);
                SessionFlow.Visit("ch11_roam");
                yield return Seconds(()=>Runner && Runner.WaitingBeat=="ch11_roam",60);   // a cold load on a busy machine takes 20 s
                Assert.AreSame(state,Services.Get<StoryService>().State);
                Assert.IsFalse(SessionFlow.Visiting);
                SessionFlow.ArchiveChapter("ch11","dlg_ch11_camp");
                var slots=SessionFlow.Slots();
                Assert.IsFalse(slots.Any(s=>s.Slot.StartsWith(SessionFlow.ArchivePrefix)));
                var before=slots.Select(s=>File.ReadAllText(_saves.PathOf(s.Slot))).ToArray();
                var previous=Runner;
                SessionFlow.Load(SessionFlow.ArchivePrefix+"ch11");
                yield return Seconds(()=>Runner && Runner!=previous && Runner.WaitingBeat=="ch11_roam",60);   // a cold load on a busy machine takes 20 s
                Assert.IsTrue(SessionFlow.Replaying);
                Assert.IsFalse(SessionFlow.CanSave);
                CollectionAssert.AreEqual(before,SessionFlow.Slots().Select(s=>File.ReadAllText(_saves.PathOf(s.Slot))).ToArray());
            }
            finally{InputSystem.RemoveDevice(keys);}
        }

        static IEnumerator PanelStudy(UIDocument doc,string name)
        {
            var dir=System.Environment.GetEnvironmentVariable("WOLF_COURT_SHOTS");
            if(string.IsNullOrEmpty(dir))yield break;
            Directory.CreateDirectory(dir);
            var panel=doc.panelSettings;
            var original=panel.targetTexture;
            var clear=panel.clearColor;
            var rt=new RenderTexture(1280,720,24);
            var shot=new Texture2D(1280,720,TextureFormat.RGB24,false);
            try
            {
                panel.clearColor=true;
                panel.targetTexture=rt;
                yield return new WaitForSecondsRealtime(.58f);
                var previous=RenderTexture.active;
                RenderTexture.active=rt;
                try { shot.ReadPixels(new Rect(0,0,1280,720),0,0); }
                finally { RenderTexture.active=previous; }
                File.WriteAllBytes(Path.Combine(dir,name+".png"),shot.EncodeToPNG());
            }
            finally { panel.targetTexture=original;panel.clearColor=clear;Object.Destroy(shot);Object.Destroy(rt); }
        }

        [UnityTest]
        public IEnumerator TitleCanContinueAtHartsey()
        {
            var save=new Wolf.Save.SaveGame{Chapter="ch11",SavedAtUtc="2026-12-21T11:00:00Z",
                Resume=new Wolf.Save.ResumePoint{Scene=SessionFlow.CourtLevel,Sequence="dlg_ch11_camp",Kind="checkpoint",Id="fen_camp"}};
            save.Story.Flags["ch11_complete"]=Wolf.Story.Value.True;
            _saves.Write(save);
            SessionFlow.QuitToTitle();
            yield return PlayWait.Until(()=>SceneManager.GetActiveScene().name==SessionFlow.TitleScene,600);
            yield return PlayWait.Frames(15);
            var doc=Object.FindObjectsByType<UIDocument>().First(d=>d.rootVisualElement?.Q<Button>("continue")!=null);
            var root=doc.rootVisualElement;
            var button=root.Q<Button>("continue");
            Assert.AreEqual(DisplayStyle.Flex,button.resolvedStyle.display);
            Assert.AreEqual(DisplayStyle.Flex,root.Q<Button>("load").resolvedStyle.display);
            yield return new WaitForSecondsRealtime(.48f);
            yield return PanelStudy(doc,"title");
            Assert.IsFalse(root.Q("page-title").ClassListContains("wolf-enter"));
            Assert.Greater(root.Q<Button>("new-game").resolvedStyle.opacity,.98f);
            foreach(var page in new[]{"load","load-back","new-game","new-back","credits","credits-back"})
            {
                var target=root.Q<Button>(page);
                Assert.IsTrue(target.worldBound.width>0,page);
                using(var submit=NavigationSubmitEvent.GetPooled()){submit.target=target;target.SendEvent(submit);}
                yield return PlayWait.Frames(15);
                if(page=="new-game")yield return PanelStudy(doc,"difficulty");
                if(page=="credits")Assert.Greater(root.Q<ScrollView>("credits-scroll").scrollOffset.y,0);
            }
            using(var ev=NavigationSubmitEvent.GetPooled()){ev.target=button;button.SendEvent(ev);}
            yield return Seconds(()=>Runner && Runner.WaitingBeat=="ch11_roam",60);   // a cold load on a busy machine takes 20 s
            Assert.AreEqual(SessionFlow.CourtLevel,SceneManager.GetActiveScene().name);
            Assert.AreEqual("ch11_roam",Runner.WaitingBeat);
            Assert.IsTrue(Services.Get<StoryService>().State.Flag("ch11_complete").Truthy);
        }

        [UnityTest]
        public IEnumerator RiverAndFenRoutesReachEveryObjective()
        {
            yield return Enter("dlg_ch10_bank",SessionFlow.CourtLevel);
            var m=Director;
            var c=m.GetComponent<Cyneburh>();
            int tested=0,tools=0;
            void CheckArea(string sequence,int x,int z,RectInt area)
            {
                Services.Events.Raise(new SequenceStarted(sequence));
                // Clear Ulfr's own capsule from the starting cell before probing the map.
                m.Warp(new Vector3(0,.055f,5),Quaternion.identity);
                Physics.SyncTransforms();
                var reached=Walkable(new Vector2Int(x,z),area);
                Assert.IsNotEmpty(reached,sequence);
                bool Inside(Vector3 at)=>area.Contains(new Vector2Int(Mathf.RoundToInt(at.x),Mathf.RoundToInt(at.z)));
                foreach(var goal in m.Objectives.Where(g=>g.Zone && Inside(g.transform.position)))
                {
                    Assert.IsTrue(reached.Any(p=>goal.Zone.Contains(new Vector3(p.x,.5f,p.y))),goal.BeatId);
                    tested++;
                }
                foreach(var tool in c.FenTools.Where(t=>Inside(t.position)))
                {
                    Assert.IsTrue(reached.Any(p=>Vector3.Distance(tool.position,new Vector3(p.x,0,p.y))<2.75f),tool.name);
                    tools++;
                }
            }
            CheckArea("dlg_ch10_bank",400,103,new RectInt(386,97,29,17));
            CheckArea("dlg_ch11_council",611,300,new RectInt(609,270,34,55));
            CheckArea("dlg_ch11_scouts",586,310,new RectInt(558,305,34,44));
            CheckArea("dlg_ch11_foragers",607,699,new RectInt(570,693,63,63));
            CheckArea("dlg_ch11_mere",600,1102,new RectInt(570,1095,63,73));
            CheckArea("dlg_ch12_search",799,406,new RectInt(790,390,24,24));
            Assert.AreEqual(m.Objectives.Count(o=>o.Zone && (o.BeatId.StartsWith("ch11_") || o.BeatId.StartsWith("ch12_"))),tested);
            Assert.AreEqual(c.FenTools.Length,tools);
        }

        static System.Collections.Generic.HashSet<Vector2Int> Walkable(Vector2Int start,RectInt bounds)
        {
            var open=new System.Collections.Generic.Queue<Vector2Int>();
            var seen=new System.Collections.Generic.HashSet<Vector2Int>();
            var reached=new System.Collections.Generic.HashSet<Vector2Int>();
            open.Enqueue(start);
            while(open.Count>0)
            {
                var cell=open.Dequeue();
                if(!bounds.Contains(cell))continue;
                if(!seen.Add(cell))continue;
                var p=new Vector3(cell.x,0,cell.y);
                if(Physics.CheckCapsule(p+Vector3.up*.52f,p+Vector3.up*1.48f,.4f,~0,QueryTriggerInteraction.Ignore))continue;
                reached.Add(cell);
                open.Enqueue(cell+Vector2Int.right);open.Enqueue(cell+Vector2Int.left);
                open.Enqueue(cell+Vector2Int.up);open.Enqueue(cell+Vector2Int.down);
            }
            return reached;
        }

        void CheckRoutes(bool west)
        {
            var reached=west ? Walkable(new Vector2Int(220,0),new RectInt(186,-18,94,1174))
                : Walkable(new Vector2Int(0,-144),new RectInt(-32,-148,65,181));
            foreach(var goal in Director.Objectives.Where(x=>x.Zone && x.transform.position.x<300 && (x.transform.position.x>100)==west))
                Assert.IsTrue(reached.Any(p=>goal.Zone.Contains(new Vector3(p.x,.5f,p.y))),goal.BeatId);
            if(west)return;
            foreach(var spot in Director.GetComponent<Cyneburh>().Spots)
                Assert.IsTrue(reached.Any(p=>Vector3.Distance(spot.position,new Vector3(p.x,1,p.y))<2),spot.name);
        }

        [UnityTest]
        public IEnumerator TanneryLosingBassaKeepsTheCaseOpen()
        {
            yield return Enter("dlg_ch07_tannery",SessionFlow.CourtLevel);
            var battle=Director.GetComponent<Tannery>();
            yield return PlayWait.Until(()=>battle.Knives.IsRunning,120);
            var fatal=new AttackSnapshot{Weapon=WeaponKind.BeardedAxe,DamageScale=50,Unblockable=true};
            battle.Bearer.TakeHit(fatal,battle.Knives.Enemies[0].Self);
            Assert.IsTrue(battle.Bearer.IsDead);
            foreach(var enemy in battle.Knives.Enemies)enemy.Self.TakeHit(fatal,battle.Knives.Player);
            yield return AdvanceUntil(()=>Runner.WaitingBeat=="ch07_hunig");
            Assert.IsTrue(Services.Get<StoryService>().State.Flag("a2_bassa_dead").Truthy);
            Assert.IsFalse(battle.Bearer.enabled);
        }

        [UnityTest]
        public IEnumerator WestRoadAndBargain()
        {
            var state=Services.Get<StoryService>().State;
            state.FactionValues[(int)Wolf.Story.Faction.Kin]=30;
            yield return Enter("dlg_ch07_roam",SessionFlow.CourtLevel);
            var m=Director;
            var r=Runner;
            var c=m.GetComponent<Cyneburh>();
            Assert.AreEqual("Wolf/Current",c.Parrett.sharedMaterial.shader.name);
            var raid=m.GetComponent<SomersetRaid>();
            var input=m.Player.GetComponent<PlayerInputReader>();
            int battles=0;
            var travelled=new System.Collections.Generic.HashSet<string>();
            bool started=false;
            for(int n=0;n<1600;n++)
            {
                if(r.Timeline.Playing)r.Timeline.Advance(4);
                else if(r.WaitingChoice)r.Choose(r.CurrentSequence=="dlg_ch08_river"?2:0);
                else if(m.Current)
                {
                    var o=m.Current;
                    if(o.BeatId=="ch07_roam")
                    {
                        if(started)break;
                        started=true;
                        m.FinishObjective(c);
                    }
                    else if(o.Zone)m.Warp(o.transform.position-Vector3.up*.96f,Quaternion.identity);
                    else if(o.Play==raid)
                    {
                        Assert.IsTrue(raid.Fight.IsRunning);
                        battles++;
                        if(o.BeatId=="enc_ch08_farm")Assert.LessOrEqual(raid.Fight.Enemies.Count,4);
                        if(o.BeatId=="enc_ch08_pen")CaptureView("pen");
                        foreach(var enemy in raid.Fight.Enemies)
                            enemy.Self.TakeHit(new AttackSnapshot{Weapon=WeaponKind.Sword,DamageScale=50,Unblockable=true},raid.Fight.Player);
                        yield return PlayWait.Until(()=>!raid.Fight.IsRunning,80);
                    }
                    else if(o.Play is ShieldWall wall)
                    {
                        Assert.AreEqual(7,wall.Strength);
                        yield return PlayWait.Frames(5);
                        CaptureView("lane");
                        m.FinishObjective(wall,"win");
                    }
                    else if(o.Play==c)
                    {
                        Assert.IsTrue(travelled.Add(o.BeatId),o.BeatId);
                        input.MoveOverride=Vector2.up;
                        var start=m.Player.position;
                        yield return PlayWait.Frames(34);
                        Assert.Greater(Vector3.Distance(start,m.Player.position),.35f,o.BeatId);
                        Assert.IsTrue(c.Mount.gameObject.activeInHierarchy);
                        CaptureView(o.BeatId);
                        float z=o.BeatId=="ch08_road"?499:o.BeatId=="ch08_canter"?985:6;
                        m.Warp(new Vector3(220,.055f,z),m.Player.rotation);
                        yield return PlayWait.Until(()=>m.Current!=o,60);
                        input.MoveOverride=null;
                    }
                }
                yield return null;
            }
            Assert.IsTrue(state.Flag("ch8_complete").Truthy,r.CurrentSequence+" "+m.Current?.BeatId);
            Assert.IsTrue(state.Flag("a2_translated_straight").Truthy);
            Assert.IsTrue(state.Flag("a2_pen_saved").Truthy);
            Assert.AreEqual(3,travelled.Count);Assert.AreEqual(3,battles);
            Assert.AreEqual("ch07_roam",r.WaitingBeat);
            Assert.Less(m.Player.position.x,34);
        }

        [UnityTest]
        public IEnumerator WestRiverRoutes()
        {
            foreach(var route in new[]{"capture","free"})
            {
                yield return Enter("dlg_ch08_"+route,SessionFlow.CourtLevel);
                var raid=Director.GetComponent<SomersetRaid>();
                yield return PlayWait.Until(()=>raid.Fight.IsRunning,300);
                Assert.IsTrue(raid.Fight.IsRunning);
                Assert.AreEqual(route=="capture",raid.Fight.Enemies.Count==1);
                yield return PlayWait.Frames(6);
                CaptureView(route);
                foreach(var enemy in raid.Fight.Enemies)
                    enemy.Self.TakeHit(new AttackSnapshot{Weapon=WeaponKind.Sword,DamageScale=50,Unblockable=true},raid.Fight.Player);
                for(int i=0;i<240&&Runner.CurrentSequence!="dlg_ch08_look";i++)
                {
                    if(Runner.Timeline.Playing)Runner.Timeline.Advance(4);
                    yield return null;
                }
                Assert.AreEqual("dlg_ch08_look",Runner.CurrentSequence);
                Assert.IsTrue(Services.Get<StoryService>().State.Flag(route=="capture"?"a2_eydis_captured":"a2_eydis_freed").Truthy);
            }
        }

        [UnityTest]
        public IEnumerator WestSideRoutes()
        {
            foreach(var seq in new[]{"letters","hermit","wager","tafl"})
            {
                var state=Services.Get<StoryService>().State;
                for(int j=7;j<=12;j++)state.Flags["a2_memory_"+j]=Wolf.Story.Value.True;
                yield return Enter("dlg_sq_"+seq,SessionFlow.CourtLevel);
                var m=Director;var r=Runner;var c=m.GetComponent<Cyneburh>();
                int birthday=0;
                for(int n=0;n<650 && r.WaitingBeat!="ch07_roam";n++)
                {
                    var o=m.Current;
                    if(r.Timeline.Playing)r.Timeline.Advance(4);
                    else if(r.WaitingChoice)r.Choose(r.CurrentSequence=="dlg_sq_birthday"&&birthday++==0?1:0);
                    else if(o&&o.Zone)m.Warp(o.transform.position-Vector3.up*.96f,Quaternion.identity);
                    else if(o&&o.Play==c)
                    {
                        yield return PlayWait.Frames(4);
                        Assert.IsNotEmpty(o.Objective);
                        CaptureView(o.BeatId);
                        if(o.BeatId=="sq_race")
                        {
                            var input=m.Player.GetComponent<PlayerInputReader>();
                            input.MoveOverride=Vector2.up;
                            m.Warp(new Vector3(220,.055f,1139.8f),Quaternion.identity);
                            yield return PlayWait.Frames(32);
                            Assert.Less(m.Player.forward.z,-.8f);
                            m.Warp(new Vector3(220,.055f,3.2f),m.Player.rotation);
                            yield return PlayWait.Frames(10);
                            input.MoveOverride=null;
                        }
                        else m.FinishObjective(c,"win");
                    }
                    yield return null;
                }
                Assert.AreEqual("ch07_roam",r.WaitingBeat,r.CurrentSequence+" "+m.Current?.BeatId);
                Assert.IsTrue(state.Flag(seq=="tafl"?"a2_tafl_1":"sq_"+seq+"_done").Truthy);
            }
        }

        [UnityTest]
        public IEnumerator WelcomeThroughCourt()
        {
            var state=Services.Get<StoryService>().State;
            state.Flags["pro_promised_leofrun"]=Wolf.Story.Value.True;
            state.Flags["a2_yard_test_won"]=Wolf.Story.Value.True;
            yield return Enter("dlg_ch06_roam",SessionFlow.CourtLevel);
            var m=Director;
            var r=Runner;
            var c=m.GetComponent<Cyneburh>();
            var battle=m.GetComponent<Tannery>();
            var pad=InputSystem.AddDevice<Gamepad>();
            bool followed=false,seen=false,examined=false;
            int accusations=0;
            try
            {
                for(int n=0;n<2200 && r.WaitingBeat!="ch07_roam";n++)
                {
                    var o=m.Current;
                    if(r.Timeline.Playing)r.Timeline.Advance(3);
                    else if(r.WaitingChoice)
                    {
                        int pick=r.CurrentSequence switch
                        {
                            "dlg_ch06_roam"=>5,
                            "dlg_ch07_link"=>1,
                            "dlg_ch07_market"=>accusations++==0?2:0,
                            _=>0
                        };
                        r.Choose(pick);
                    }
                    else if(o)
                    {
                        if(o.Zone)m.Warp(o.transform.position-Vector3.up*.96f,Quaternion.identity);
                        else if(o.BeatId=="ch06_roam")m.FinishObjective(c);
                        else if(o.BeatId=="ch07_stagger")m.Warp(new Vector3(0,.04f,14),Quaternion.identity);
                        else if(o.BeatId=="tail_ch07_bassa")
                        {
                            if(!seen)
                            {
                                m.Warp(c.Bassa.position+Vector3.forward*2,Quaternion.identity);
                                seen=o.Progress>.15f;
                                if(seen)CaptureView("pursuit");
                            }
                            else
                            {
                                if(!followed)Assert.IsNotEmpty(o.Hint);
                                Time.captureDeltaTime=.125f;
                                m.Warp(c.Bassa.position+Vector3.forward*7,Quaternion.identity);
                                m.Player.GetComponent<TraversalController>().SetCrouch(true);
                                followed=true;
                            }
                        }
                        else if(o.Play==battle)
                        {
                            Time.captureDeltaTime=PlayWait.Frame;
                            Assert.IsTrue(battle.Knives.IsRunning);
                            Assert.IsTrue(battle.Bearer.enabled);
                            Assert.IsTrue(battle.Knives.Enemies.Count>=3);
                            Assert.IsFalse(battle.Knives.Player.Practice);
                            yield return PlayWait.Frames(8);
                            CaptureView("tannery");
                            Assert.Greater(Vector3.Dot(Camera.main.transform.forward,Vector3.back),.5f);
                            foreach(var enemy in battle.Knives.Enemies)
                                enemy.Self.TakeHit(new AttackSnapshot{Weapon=WeaponKind.Sword,DamageScale=50,Unblockable=true},battle.Knives.Player);
                            yield return PlayWait.Until(()=>!battle.Knives.IsRunning,60);
                        }
                        else if(o.Marker)
                        {
                            m.Warp(new Vector3(o.Marker.position.x,.07f,o.Marker.position.z-1.3f),Quaternion.identity);
                            if(o.BeatId=="enc_ch07_search")examined=true;
                            Assert.IsTrue(m.Player.GetComponent<TraversalController>().Input.Live,Services.Get<GameModeService>().Current.ToString());
                            InputSystem.QueueStateEvent(pad,new GamepadState(GamepadButton.West));
                            yield return PlayWait.Frames(3);
                            InputSystem.QueueStateEvent(pad,new GamepadState());
                            yield return PlayWait.Frames(2);
                        }
                    }
                    yield return null;
                }
                Assert.AreEqual("ch07_roam",r.WaitingBeat,r.CurrentSequence+" "+m.Current?.Objective);
                Assert.IsTrue(followed && seen && examined);
                foreach(var key in new[]{"a2_leofrun_promise_kept","a2_bassa_alive","a2_tette_shielded","ch7_complete"})
                    Assert.IsTrue(state.Flag(key).Truthy,key);
                Assert.AreEqual("steward",state.Flag("a2_poison_trail").Text);
                Assert.IsFalse(battle.Bearer.enabled);
            }
            finally{InputSystem.RemoveDevice(pad);Time.captureDeltaTime=PlayWait.Frame;}
        }

        [UnityTest]
        public IEnumerator CourtJourney()
        {
            var state=Services.Get<StoryService>().State;
            state.Items["charter"]=1;
            state.Items["thor_hammer"]=1;
            state.Flags["wynstan_thrall"]=Wolf.Story.Value.True;
            yield return Enter("dlg_ch06_start",SessionFlow.CourtLevel);
            var m=Director;
            var r=Runner;
            var court=m.GetComponent<Cyneburh>();
            var lesson=m.GetComponent<SwordLesson>();
            var wall=m.GetComponent<ShieldWall>();
            int evidence=0;
            for(int n=0;n<1600 && r.WaitingBeat!="ch06_roam";n++)
            {
                if(r.Timeline.Playing) r.Timeline.Advance(3);
                else if(r.WaitingChoice) r.Choose(0);
                else if(m.Current)
                {
                    var o=m.Current;
                    if(o.Zone) m.Warp(o.transform.position-Vector3.up*.96f,Quaternion.identity);
                    else if(o.Play==lesson)
                    {
                        Assert.AreEqual(3,lesson.Goal);
                        m.FinishObjective(lesson,"win");
                    }
                    else if(o.Play==wall)
                    {
                        Assert.IsTrue(wall.Drill);
                        if(n%5==0)m.FinishObjective(wall);
                    }
                    else if(o.Play==court)
                    {
                        Assert.NotNull(o.Marker);
                        if(Vector3.Distance(m.Player.position,o.Marker.position)>2)
                        {
                            m.Warp(o.Marker.position-Vector3.up*.96f,Quaternion.identity);
                            evidence++;
                        }
                    }
                }
                yield return null;
            }
            Assert.AreEqual("ch06_roam",r.WaitingBeat,r.CurrentSequence+" "+m.Current?.BeatId);
            Assert.AreEqual(3,evidence);
            foreach(string key in new[]{"a2_identity_backed","a2_wynstan_freed","a2_yard_test_won","a2_lesson","a2_baptized_true","a2_ribs_bound","a2_deduction","ch6_complete"})
                Assert.IsTrue(state.Flag(key).Truthy,key);
            Assert.IsTrue(state.Has("thor_hammer") && state.Has("wax_tablet"));
        }

        [UnityTest]
        public IEnumerator CourtLossAndMissedDrillStillReachProcession()
        {
            yield return Enter("dlg_ch06_yard",SessionFlow.CourtLevel);
            var m=Director;
            var lesson=m.GetComponent<SwordLesson>();
            var wall=m.GetComponent<ShieldWall>();
            yield return AdvanceUntil(()=>Runner.WaitingBeat=="ch06_yard");
            m.Warp(new Vector3(0,.04f,-2),Quaternion.identity);
            yield return AdvanceUntil(()=>lesson.Fighting);
            Assert.IsTrue(lesson.Fighting);
            Time.captureDeltaTime=.06f;
            yield return PlayWait.Until(()=>wall.Beat>=1,1300);
            Assert.AreEqual(3,lesson.JarlTouches);
            Assert.IsFalse(lesson.Gate.activeSelf);
            Assert.IsTrue(wall.Danes.gameObject.activeInHierarchy);
            yield return PlayWait.Until(()=>Runner.WaitingBeat=="ch06_minster",1500);
            Assert.AreEqual("ch06_minster",Runner.WaitingBeat);
            Assert.AreEqual(5,wall.Strength);
            var s=Services.Get<StoryService>().State;
            Assert.AreEqual(1,s.SkillPoints);
            Assert.IsFalse(s.Flag("a2_yard_test_won").Truthy);
            Assert.IsTrue(Director.Player.GetComponent<TraversalController>().enabled);
        }

        [UnityTest]
        public IEnumerator CourtOptionalQuestsAndMemories()
        {
            yield return Enter("dlg_ch06_roam",SessionFlow.CourtLevel);
            var m=Director;
            var r=Runner;
            var state=Services.Get<StoryService>().State;
            yield return AdvanceUntil(()=>r.WaitingBeat=="ch06_roam");
            for(int visit=0;visit<12;visit++)
            {
                m.FinishObjective(m.GetComponent<Cyneburh>());
                yield return AdvanceUntil(()=>r.WaitingChoice);
                Assert.IsTrue(r.WaitingChoice,"tablet "+visit);
                r.Choose(visit<6?0:1);
                for(int i=0;i<240 && r.WaitingBeat!="ch06_roam";i++)
                {
                    if(r.WaitingChoice)r.Choose(visit==0?1:0);
                    if(m.Current && m.Current.Zone)m.Warp(m.Current.transform.position-Vector3.up*.96f,Quaternion.identity);
                    yield return null;
                }
                Assert.AreEqual("ch06_roam",r.WaitingBeat,r.CurrentSequence);
            }
            Assert.AreEqual(6,state.Memories);
            foreach(var id in new[]{"sq_relic_prayed","sq_hostages_protected","a2_herbal","a2_watch","a2_chronicle","a2_audience","a2_minster_drain"})
                Assert.IsTrue(state.Flag(id).Truthy,id);
        }

        static void ArtStudy(string name,Vector3 eye,Vector3 focus)
        {
            if(string.IsNullOrEmpty(System.Environment.GetEnvironmentVariable("WOLF_COURT_SHOTS"))) return;
            var cam=Camera.main.transform;
            var saved=new Pose(cam.position,cam.rotation);
            try
            {
                cam.SetPositionAndRotation(eye,Quaternion.LookRotation(focus-eye));
                CaptureView(name);
            }
            finally { cam.SetPositionAndRotation(saved.position,saved.rotation); }
        }

        /// <summary>A picture of a model where it stands in the game; both points are in its own space.</summary>
        static void CloseUp(string shot,Transform subject,Vector3 eye,Vector3 look)
        {
            var view=Camera.main.transform;
            var at=view.position;var turn=view.rotation;
            view.position=subject.TransformPoint(eye);
            view.LookAt(subject.TransformPoint(look));
            CaptureView(shot,1200,900);
            view.SetPositionAndRotation(at,turn);
        }

        static void CaptureView(string shot,int width=960,int height=540)
        {
            var folder=System.Environment.GetEnvironmentVariable("WOLF_COURT_SHOTS");
            if(string.IsNullOrEmpty(folder))return;
            Directory.CreateDirectory(folder);
            var camera=Camera.main;
            var old=RenderTexture.active;
            var target=camera.targetTexture;
            var rt=RenderTexture.GetTemporary(width,height,24);
            var image=new Texture2D(width,height,TextureFormat.RGB24,false);
            try
            {
                camera.targetTexture=rt;
                camera.Render();
                RenderTexture.active=rt;
                image.ReadPixels(new Rect(0,0,width,height),0,0);
                File.WriteAllBytes(Path.Combine(folder,shot+".png"),image.EncodeToPNG());
            }
            finally
            {
                Object.Destroy(image);
                camera.targetTexture=target;
                RenderTexture.active=old;
                RenderTexture.ReleaseTemporary(rt);
            }
        }

        static void CheckSea(MeshRenderer sea,string name)
        {
            Assert.That(sea.GetComponent<MeshFilter>().sharedMesh.vertexCount,Is.GreaterThan(50000));
            Assert.That(sea.sharedMaterial.renderQueue,Is.GreaterThan(2500));
            Assert.IsTrue(sea.sharedMaterial.shader.isSupported);
            CaptureView(name);
        }

        [UnityTest]
        public IEnumerator CourtCameraClearance()
        {
            yield return Enter("dlg_ch06_roam",SessionFlow.CourtLevel);
            yield return PlayWait.Until(()=>Runner.WaitingBeat=="ch06_roam",600);
            var c=Director.GetComponent<Cyneburh>();
            var camera=Camera.main;
            var film=Runner.Timeline;
            film.enabled=false; // Advance each shot manually at fixed sample times.
            var lens=Object.FindAnyObjectByType<Wolf.Settings.Unity.SettingsApplier>().Lens;
            Assert.AreEqual(0,lens.Focus,"play is sharp throughout");
            int focused=0;
            var issues=new System.Collections.Generic.HashSet<string>();
            // The carved beams and roof meshes do not have gameplay colliders.
            foreach(string name in new[]{"CourtCraft","CourtCart","CourtEast","CourtWest"})
            {
                var mesh=Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include).First(f=>f.name==name);
                mesh.gameObject.AddComponent<MeshCollider>().sharedMesh=mesh.sharedMesh;
            }
            foreach(var mesh in GameObject.Find("Town houses").GetComponentsInChildren<MeshFilter>())
                if(mesh.name.EndsWith("LOD0") || mesh.name.StartsWith("Craft_"))mesh.gameObject.AddComponent<MeshCollider>().sharedMesh=mesh.sharedMesh;
            int count=0;
            foreach(var def in Runner.Cutscenes.Where(x=>x.Id.StartsWith("cs_ch06_") || x.Id.StartsWith("cs_ch07_") || x.Id.StartsWith("cs_ch12_") || x.Id.StartsWith("cs_ch11_") || x.Id.StartsWith("cs_ch10_") || x.Id.StartsWith("cs_ch09_") || x.Id.StartsWith("cs_ch08_") || x.Id.StartsWith("cs_sq_")))
            {
                Services.Events.Raise(new SequenceStarted(def.Sequence));
                film.Play(def,null,false,()=>{});
                for(int i=0;i<def.Shots.Count;i++)
                {
                    string shot=def.Id+"_"+i;
                    count++;
                    int samples=def.Id.StartsWith("cs_ch06_")?3:11;
                    for(int sample=0;sample<samples;sample++)
                    {
                        yield return null;
                        yield return null;
                        Assert.AreEqual(i,film.ShotIndex,shot);
                        var eye=camera.transform.position;
                        Vector3 ray=c.Focus-eye;
                        Assert.That(ray.magnitude,Is.GreaterThan(.6f),shot);
                        if(Physics.CheckSphere(eye,.11f)) issues.Add(shot+" lens inside collider");
                        if(def.Id=="cs_ch10_gates") foreach(var hat in c.Watchmen.Select(w=>w.GetComponentInChildren<Wolf.Player.UlfrPose>().Headgear).Where(h=>h))
                            if(Vector3.Distance(hat.GetComponentInChildren<Renderer>().bounds.center,hat.GetComponentInParent<Animator>().GetBoneTransform(HumanBodyBones.Head).position)>.35f) issues.Add(shot+" helmet off its head");
                        if(shot!="cs_ch10_rescue_wynstan_3" && Physics.Raycast(eye,ray,out var hit,ray.magnitude-.52f))
                            issues.Add(shot+" blocked by "+hit.transform.name);
                        if(sample==samples/2) {CaptureView(shot);if(lens.Focus>0)focused++;}
                        float leap=film.ShotDuration*.99f/(samples-1);
                        if(sample==samples/2-1 && !string.IsNullOrEmpty(System.Environment.GetEnvironmentVariable("WOLF_COURT_SHOTS")))
                        {
                            // A photograph is taken of people moving at their real pace, not of one long jump.
                            int parts=Mathf.CeilToInt(leap/.04f);
                            float clock=Time.captureDeltaTime;
                            Time.captureDeltaTime=leap/parts;
                            for(int part=0;part<parts;part++){film.Advance(leap/parts);yield return null;}
                            Time.captureDeltaTime=clock;
                        }
                        else film.Advance(sample==samples-1?film.ShotDuration:leap);
                    }
                }
            }
            Assert.AreEqual(256,count);
            Assert.That(focused,Is.GreaterThan(120),"shots with somebody to focus on");
            yield return PlayWait.Frames(3);
            Assert.AreEqual(0,lens.Focus,"sharp again after the last shot");
            Assert.IsEmpty(issues,string.Join(", ",issues));
        }

        [UnityTest]
        public IEnumerator AllActOneShotsReachTheCaptionViewAndClearOnExit()
        {
            yield return Enter("dlg_ch06_roam",SessionFlow.CourtLevel);
            yield return PlayWait.Until(()=>Runner.WaitingBeat=="ch06_roam",600);
            var root=Runner.View.GetComponent<UIDocument>().rootVisualElement;
            var caption=root.Q<Label>("caption-text");
            var box=root.Q("caption");
            var fade=root.Q("fade");
            var timeline=Runner.Timeline;
            var modes=Services.Get<GameModeService>();
            var before=modes.Current;
            var ids=Runner.Cutscenes.Select(d=>d.Id).ToArray();
            Assert.AreEqual(ids.Length,ids.Distinct().Count());
            var calls=Directory.GetFiles("Assets/_Wolf/Content/Saga/act1","*.saga")
                .SelectMany(p=>File.ReadLines(p)).Select(l=>l.Trim()).Where(l=>l.StartsWith("cutscene "))
                .Select(l=>l.Split(' ')[1]).Distinct().ToArray();
            CollectionAssert.AreEquivalent(calls,ids);
            int shots=0;
            foreach(var def in Runner.Cutscenes)
            {
                Assert.IsNotEmpty(def.Shots,def.Id);
                int finished=0;
                timeline.SkipHeld=()=>false;
                timeline.Play(def,null,false,()=>finished++);
                for(int i=0;i<def.Shots.Count;i++)
                {
                    var shot=def.Shots[i];
                    Assert.AreEqual(GameMode.Cutscene,modes.Current,def.Id);
                    Assert.AreEqual(i,timeline.ShotIndex,def.Id);
                    bool silent=string.IsNullOrWhiteSpace(shot.Speaker) || shot.Speaker=="narrator";
                    Assert.AreEqual(silent,box.ClassListContains("dlg-hidden"),def.Id);
                    if (!silent)
                        Assert.AreEqual(shot.Caption.Replace("*",""),caption.text.Replace("<i>","").Replace("</i>",""),def.Id);
                    float expected=shot.Fade switch { "black"=>1f, "red" or "white"=>.42f, _=>0f };
                    Assert.AreEqual(expected,fade.style.opacity.value,def.Id);
                    float duration=CutsceneDef.ShotSeconds(shot);
                    Assert.GreaterOrEqual(duration,3f);
                    timeline.Advance(duration-.1f);
                    if(shot.Fade=="black") Assert.AreEqual(0f,fade.style.opacity.value,def.Id);
                    if(shot.Fade=="out") Assert.AreEqual(1f,fade.style.opacity.value,def.Id);
                    Assert.AreEqual(i,timeline.ShotIndex,def.Id);
                    timeline.Advance(.11f);
                    shots++;
                }
                Assert.AreEqual(1,finished,def.Id);
                Assert.IsFalse(timeline.Playing,def.Id);
                Assert.AreEqual(before,modes.Current,def.Id);
                timeline.Play(def,null,shots%2==0,()=>finished++);
                timeline.SkipHeld=()=>true;
                timeline.Advance(timeline.SkipHold*.5f);
                Assert.IsTrue(timeline.Playing,def.Id);
                timeline.Advance(timeline.SkipHold*.5f);
                Assert.AreEqual(2,finished,def.Id);
                Assert.IsTrue(box.ClassListContains("dlg-hidden"),def.Id);
                Assert.AreEqual(0,fade.style.opacity.value,def.Id);
                Assert.AreEqual(before,modes.Current,def.Id);
            }
            Debug.Log($"[Shots] {ids.Length} cutscenes / {shots} shots and replay skips");
        }

        [UnityTest]
        public IEnumerator HudTracksObjectivesBeyondTheCamera()
        {
            yield return Enter("dlg_ch05_start",SessionFlow.AshbyLevel);
            yield return AdvanceUntil(()=>Runner.WaitingBeat=="ch05_road");
            yield return PlayWait.Frames(5);
            var root=GameObject.Find("Hud").GetComponent<UIDocument>().rootVisualElement;
            var marker=root.Q("marker");
            var bearing=root.Q("bearing");
            var distance=root.Q<Label>("metres");
            var pin=new GameObject("Target").transform;
            Director.Current.Marker=pin;
            var lens=Camera.main.transform;
            pin.position=lens.position+lens.forward*20;
            yield return PlayWait.Frames(3);
            Assert.IsFalse(marker.ClassListContains("wolf-hidden"));
            Assert.IsFalse(bearing.ClassListContains("hud-bearing--edge"));
            Vector3 offset=pin.position-Director.Player.position;
            offset.y=0;
            Assert.AreEqual(Mathf.RoundToInt(offset.magnitude)+" m",distance.text);
            pin.position=lens.position-lens.forward*20;
            yield return PlayWait.Frames(3);
            Assert.IsTrue(bearing.ClassListContains("hud-bearing--edge"));
            Assert.Greater(marker.style.top.value.value,root.layout.height*.76f);
            pin.position=lens.position+lens.right*30+lens.forward*3;
            yield return PlayWait.Frames(3);
            Assert.Greater(marker.style.left.value.value,root.layout.width*.88f);
            pin.position=Director.Player.position;
            yield return PlayWait.Frames(3);
            Assert.IsTrue(marker.ClassListContains("wolf-hidden"));
        }

        [UnityTest]
        public IEnumerator ImpactRespectsReducedFlicker()
        {
            yield return Enter("dlg_ch04_midsummer",SessionFlow.JorvikLevel);
            yield return PlayWait.Until(()=>Runner.WaitingBeat=="ch04_roam",600);
            var access=Services.Get<SettingsService>().Current.Accessibility;
            var stop=Services.Get<HitStopService>();
            var camera=Camera.main;
            var data=camera.GetComponent("UniversalAdditionalCameraData");
            Assert.IsNotNull(data);
            Assert.IsTrue((bool)data.GetType().GetProperty("renderPostProcessing").GetValue(data));
            bool reduce=access.ReduceFlicker,impact=access.ImpactFrames;
            try
            {
                access.ReduceFlicker=false;access.ImpactFrames=true;
                stop.Request(1);
                yield return null;
                Assert.IsTrue(stop.Stopped);
                CaptureView("impact");
                access.ReduceFlicker=true;
                yield return PlayWait.Frames(1);
                CaptureView("restrained");
                yield return Seconds(()=>stop.Impact<=0,1);
                Assert.AreEqual(0,stop.Impact,.001f);
            }
            finally {access.ReduceFlicker=reduce;access.ImpactFrames=impact;stop.Cancel();}
        }

        [UnityTest]
        public IEnumerator RunningDrainsTheDisplayedCombatStamina()
        {
            yield return Enter("dlg_ch04_midsummer",SessionFlow.JorvikLevel);
            yield return PlayWait.Until(()=>Runner.WaitingBeat=="ch04_roam",600);
            var travel=Director.Player.GetComponent<TraversalController>();
            var fighter=Director.Player.GetComponent<Combatant>();
            var bar=GameObject.Find("Hud").GetComponent<UIDocument>().rootVisualElement.Q("stamina-fill");
            var pad=InputSystem.AddDevice<Gamepad>();
            try
            {
                travel.Input.MoveOverride=Vector2.up*.55f;
                InputSystem.QueueStateEvent(pad,new GamepadState(GamepadButton.LeftStick));
                yield return PlayWait.Frames(65);
                Assert.AreEqual(Gait.Sprint,travel.Gait);
                Assert.Less(fighter.Stamina.Share,.93f);
                Assert.AreEqual(fighter.Stamina.Share*100,bar.style.width.value.value,1f);
                float spent=fighter.Stamina.Share;
                travel.Input.MoveOverride=Vector2.zero;
                yield return PlayWait.Frames(90);
                Assert.AreEqual(spent,fighter.Stamina.Share,.01f);
                yield return PlayWait.Frames(60);
                Assert.Greater(fighter.Stamina.Share,spent);
                Assert.AreEqual(fighter.Stamina.Share*100,bar.style.width.value.value,1f);
            }
            finally {travel.Input.MoveOverride=null;InputSystem.RemoveDevice(pad);}
        }

        [UnityTest]
        public IEnumerator VitalsFollowTheCurrentPlayerAndSettings()
        {
            yield return Enter("dlg_ch04_midsummer",SessionFlow.JorvikLevel);
            yield return PlayWait.Until(()=>Runner.WaitingBeat=="ch04_roam",600);
            var root=GameObject.Find("Hud").GetComponent<UIDocument>().rootVisualElement;
            var health=root.Q("health-fill");
            var energy=root.Q("stamina-fill");
            var actor=Director.Player.GetComponent<Combatant>();
            var settings=Services.Get<SettingsService>().Current.Gameplay;
            bool h=settings.ShowHealth,s=settings.ShowStamina;
            try
            {
                settings.ShowHealth=settings.ShowStamina=true;
                actor.Revive(.25f);
                actor.Stamina.SpendRaw(actor.Stamina.Max*.6f);
                yield return PlayWait.Frames(2);
                Assert.AreEqual(LengthUnit.Percent,health.style.width.value.unit);
                Assert.AreEqual(25,health.style.width.value.value,.01f);
                Assert.AreEqual(40,energy.style.width.value.value,.01f);
                actor.Stamina.SpendRaw(actor.Stamina.Max);
                yield return PlayWait.Frames(2);
                Assert.AreEqual(0,energy.style.width.value.value,.01f);
                actor.Revive(1);
                yield return PlayWait.Frames(2);
                Assert.AreEqual(100,health.style.width.value.value,.01f);
                Assert.AreEqual(100,energy.style.width.value.value,.01f);
                settings.ShowHealth=false;
                yield return PlayWait.Frames(2);
                Assert.IsTrue(root.Q("health").ClassListContains("wolf-hidden"));
                Assert.IsFalse(root.Q("stamina").ClassListContains("wolf-hidden"));
            }
            finally {settings.ShowHealth=h; settings.ShowStamina=s;}
        }

        IEnumerator PlayWall(bool hold)
        {
            yield return Enter(hold ? "dlg_pro_montage_875" : "dlg_pro_ford", SessionFlow.WallLevel);
            var wall = Object.FindAnyObjectByType<ShieldWall>();
            yield return Seconds(() => wall.Window, 85f);
            Assert.IsTrue(wall.Window);
            Assert.IsTrue(wall.Input.Live);
            Assert.AreEqual(8, wall.Danes.childCount);
            Assert.AreEqual(8, wall.Fyrd.childCount);
            Assert.AreEqual("dlg_pro_ford", _saves.Read("auto_1").Resume.Sequence);
            if (hold) yield return Obey(wall,12);
            yield return PlayWait.Until(() => SceneManager.GetActiveScene().name == SessionFlow.FarmLevel, 2000);
            Assert.AreEqual(SessionFlow.FarmLevel, SceneManager.GetActiveScene().name);
            yield return null;
            Assert.AreEqual("dlg_pro_farmstead", Runner.CurrentSequence);
            var state = Services.Get<StoryService>().State;
            Assert.AreEqual(hold, state.Flags.ContainsKey("pro_wall_held"));
            Assert.AreEqual(!hold, state.Flags.ContainsKey("pro_wall_broke"));
            Assert.AreEqual(hold ? 15 : 0, state.Xp);
            Assert.IsFalse(Services.Get<GameModeService>().Has(GameMode.ShieldWall));
        }

        [UnityTest]
        public IEnumerator FarmRaidFromBrokenWallToMercy()
        {
            Services.Get<StoryService>().Apply(Wolf.Story.Effects.Parse("set pro_wall_broke"));
            yield return Enter("dlg_pro_farmstead", SessionFlow.FarmLevel);
            var raid = Object.FindAnyObjectByType<FarmRaid>();
            var fight = raid.Fight;
            yield return PlayWait.Until(() => fight.IsRunning, 480);
            Assert.IsTrue(fight.IsRunning);
            Assert.AreEqual(3, fight.Enemies.Count);
            ArtStudy("Harvest",new Vector3(3.32f,1.04f,-19),new Vector3(5.1f,.66f,-16));
            foreach(var foe in fight.Enemies)
            {
                var gear=foe.GetComponent<WeaponSwing>();
                Assert.IsTrue(gear.Blade && gear.Pivot);
                Assert.AreEqual(foe.Self.Weapon==WeaponKind.Spear?"GuardSpear":"AxeHaft",gear.Blade.name);
                Assert.That(foe.GetComponent<HitDetector>().Tip.localPosition.z,
                    Is.EqualTo(AttackDef.ReachOf(foe.Self.Weapon)-.48f).Within(.001f));
            }
            Assert.IsTrue(fight.Enemies.All(foe=>!foe.Out));
            Assert.Less(fight.Player.transform.position.z, -24);
            Assert.IsTrue(raid.Gate.activeSelf);
            Assert.IsTrue(raid.LeftWing.GetComponent<BoxCollider>().enabled);
            Assert.AreEqual(0,Quaternion.Angle(raid.RightWing.localRotation,Quaternion.identity),.01f);
            Assert.IsFalse(raid.Boy.activeSelf);
            ArenaDirectorTests.Kill(fight.Enemies[0].Self,fight.Player);
            yield return PlayWait.Frames(12);
            Assert.IsTrue(fight.IsRunning && fight.Enemies.Skip(1).All(enemy=>!enemy.Out));
            foreach (var enemy in fight.Enemies.Skip(1)) ArenaDirectorTests.Kill(enemy.Self, fight.Player);
            yield return PlayWait.Until(() => Runner.WaitingBeat == "pro_b10_gate", 360);
            Assert.IsFalse(raid.Gate.activeSelf);
            // Gate travel takes .88 scaled seconds, including any combat slowdown.
            yield return new WaitForSeconds(.92f);
            Physics.SyncTransforms();
            Assert.That(Quaternion.Angle(raid.LeftWing.localRotation,Quaternion.identity),Is.GreaterThan(88f),$"Gate {raid.Gate.activeSelf} time {Time.timeScale} dt {Time.deltaTime}");
            Assert.Less(raid.LeftWing.GetComponent<BoxCollider>().bounds.max.x,-2.6f);
            Assert.Greater(raid.RightWing.GetComponent<BoxCollider>().bounds.min.x,2.6f);
            var input = fight.Player.GetComponent<PlayerInputReader>();
            input.MoveOverride = Vector2.up;
            yield return PlayWait.Until(() => fight.IsRunning, 950);
            input.MoveOverride = null;
            Assert.AreSame(raid.Yard, fight.Current);
            Assert.AreEqual("dlg_pro_yard", _saves.Read("auto_2").Resume.Sequence);
            Assert.IsTrue(raid.Slinger.activeSelf);
            ArenaDirectorTests.Kill(fight.Player, fight.Enemies[0].Self);
            yield return PlayWait.Until(() => !fight.IsRunning, 60);
            Assert.AreEqual("lose", fight.Result);
            // Hit-stop uses unscaled time, so a fixed frame count can expire during the death blow.
            yield return Seconds(() => fight.IsRunning, 8f);
            Assert.IsTrue(fight.IsRunning);
            Assert.AreSame(raid.Yard, fight.Current);
            Assert.IsFalse(fight.Player.IsDead);
            Assert.AreEqual(3, fight.Enemies.Count);
            yield return Seconds(() => raid.Stone.activeSelf, 8f);
            Assert.IsTrue(raid.Stone.activeSelf);
            foreach (var enemy in fight.Enemies) ArenaDirectorTests.Kill(enemy.Self, fight.Player);
            yield return Seconds(() => Runner.WaitingBeat == "pro_b10_byre", 8f);
            Assert.AreEqual("pro_b10_byre", Runner.WaitingBeat);
            Assert.IsFalse(raid.Stone.activeSelf);
            Assert.IsFalse(raid.Slinger.activeSelf);
            input.MoveOverride = Vector2.up;
            yield return PlayWait.Until(() => Runner.WaitingChoice, 1000);
            input.MoveOverride = null;
            Assert.IsTrue(Runner.WaitingChoice, fight.Player.transform.position.ToString());
            Assert.IsTrue(raid.Boy.activeSelf);
            Assert.AreEqual("dlg_pro_woodpile", _saves.Read("auto_3").Resume.Sequence);
            yield return FarmChoice(0);
        }

        [UnityTest]
        public IEnumerator FarmRaidSlingerAimsAtRelease()
        {
            yield return Enter("dlg_pro_yard", SessionFlow.FarmLevel);
            var raid = Object.FindAnyObjectByType<FarmRaid>();
            var fight = raid.Fight;
            yield return PlayWait.Until(() => fight.IsRunning, 120);
            Assert.IsTrue(fight.IsRunning);
            foreach (var enemy in fight.Enemies) enemy.StandDown(true);
            yield return PlayWait.Until(() => raid.Stone.activeSelf, 300);
            Assert.IsTrue(raid.Stone.activeSelf);
            raid.Mission.Warp(new Vector3(-3,.04f,6), Quaternion.identity);
            yield return PlayWait.Until(() => !raid.Stone.activeSelf, 90);
            Assert.AreEqual(CombatTables.MaxHealth, fight.Player.Health);
            yield return PlayWait.Until(() => fight.Player.Health < CombatTables.MaxHealth, 350);
            Assert.Less(fight.Player.Health, CombatTables.MaxHealth);
        }

        [UnityTest]
        public IEnumerator FarmRaidResumeAtWoodpile()
        {
            yield return Enter("dlg_pro_woodpile", SessionFlow.FarmLevel);
            yield return PlayWait.Until(() => Runner.WaitingChoice, 420);
            Assert.IsTrue(Runner.WaitingChoice);
            Assert.IsFalse(Object.FindAnyObjectByType<FarmRaid>().Fight.IsRunning);
            yield return FarmChoice(1);
        }

        static IEnumerator FarmChoice(int index)
        {
            Runner.Choose(index);
            yield return PlayWait.Until(() => SceneManager.GetActiveScene().name == SessionFlow.ShipLevel, 720);
            Assert.AreEqual(SessionFlow.ShipLevel, SceneManager.GetActiveScene().name);
            yield return null;
            Assert.AreEqual("dlg_pro_landing", Runner.CurrentSequence);
            var state = Services.Get<StoryService>().State;
            Assert.AreEqual(index == 0, state.Flags.ContainsKey("spared_saxon_boy"));
            Assert.AreEqual(index == 1, state.Flags.ContainsKey("killed_saxon_boy"));
            Assert.AreEqual(index == 0 ? 1 : -1, state.Name);
        }

        [UnityTest]
        public IEnumerator ShipWalkAndMercyLeadToChapterOne()
        {
            var story = Services.Get<StoryService>();
            story.Apply(Wolf.Story.Effects.Parse("set spared_saxon_boy"));
            yield return Enter("dlg_pro_landing", SessionFlow.ShipLevel);
            yield return PlayWait.Until(() => Runner.WaitingBeat == "pro_b10_ship", 120);
            Assert.AreEqual("pro_b10_ship", Runner.WaitingBeat);
            var input = Director.Player.GetComponent<PlayerInputReader>();
            input.MoveOverride = Vector2.up;
            yield return PlayWait.Until(() => Runner.WaitingChoice, 1200);
            input.MoveOverride = null;
            Assert.IsTrue(Runner.WaitingChoice, Director.Player.position.ToString());
            Assert.AreEqual("pro_0226", Runner.LastLineId);
            Assert.AreEqual("dlg_pro_ships", _saves.Read("auto_2").Resume.Sequence);
            var night = Object.FindAnyObjectByType<Wolf.Cinematics.ShipNight>();
            yield return null;
            Assert.IsTrue(night.Jarl.gameObject.activeInHierarchy);
            Assert.AreEqual(night.Ship, Director.Player.parent);
            Runner.Choose(2);
            yield return PlayWait.Until(() => Runner.Timeline.Playing, 300);
            Assert.AreEqual("cs_pro_ships_1", Runner.Timeline.CutsceneId);
            Assert.AreEqual(1, story.State.Bonds["bond.sigtrygg"]);
            Assert.AreEqual(1, story.State.Name);
            yield return Seconds(() => SceneManager.GetActiveScene().name == SessionFlow.YuleLevel, 40);
            Assert.AreEqual(SessionFlow.YuleLevel, SceneManager.GetActiveScene().name);
            yield return null;
            Assert.AreEqual("dlg_ch01_start", Runner.CurrentSequence);
            Assert.AreEqual("adult", story.State.PlayerAge);
            Assert.IsTrue(story.State.Flags.ContainsKey("spared_saxon_boy"));
        }

        [UnityTest]
        public IEnumerator ShipCheckpointRemembersTheKill()
        {
            var story = Services.Get<StoryService>();
            story.Apply(Wolf.Story.Effects.Parse("set killed_saxon_boy"));
            yield return Enter("dlg_pro_ships", SessionFlow.ShipLevel);
            yield return PlayWait.Until(() => Runner.WaitingChoice, 360);
            Assert.IsTrue(Runner.WaitingChoice);
            Assert.AreEqual("pro_0236", Runner.LastLineId);
            Assert.AreEqual(SessionFlow.ShipLevel, _saves.Read("auto_1").Resume.Scene);
            Runner.Choose(0);
            yield return PlayWait.Until(() => Runner.Timeline.Playing, 300);
            Assert.AreEqual("cs_pro_ships_1", Runner.Timeline.CutsceneId);
            Assert.AreEqual(-1, story.State.Name);
            Assert.AreEqual(0, story.State.Bonds["bond.sigtrygg"]);
        }

        [UnityTest]
        public IEnumerator ShipSigtryggComfortsUlfrAfterTheConfession()
        {
            var story = Services.Get<StoryService>();
            story.Apply(Wolf.Story.Effects.Parse("set killed_saxon_boy"));
            yield return Enter("dlg_pro_ships", SessionFlow.ShipLevel);
            yield return PlayWait.Until(() => Runner.WaitingChoice, 360);
            Assert.IsTrue(Runner.WaitingChoice);
            Runner.AutoAdvance = false;
            Runner.Choose(1);
            var night = Object.FindAnyObjectByType<Wolf.Cinematics.ShipNight>();
            yield return new WaitForSecondsRealtime(1.1f);
            ArtStudy("Mail",night.Mail.TransformPoint(.14f,.32f,.43f),night.Mail.position);
            var wrist = night.Sigtrygg.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.LeftHand);
            var shoulder = night.Ulfr.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.RightUpperArm);
            Assert.Less(Vector3.Distance(wrist.position, shoulder.position), .25f);
            Assert.AreEqual(1, story.State.Bonds["bond.sigtrygg"]);
            Assert.AreEqual(1, story.State.Name);
        }

        [UnityTest]
        public IEnumerator StrandsFollowTheHead()
        {
            yield return Enter("dlg_ch04_midsummer",SessionFlow.JorvikLevel);
            yield return PlayWait.Until(()=>Runner.WaitingBeat=="ch04_roam",600);
            var pose=Director.Player.GetComponentInChildren<UlfrPose>();
            var skin=pose.GetComponentInChildren<SkinnedMeshRenderer>().sharedMesh;
            foreach(var shape in new[]{"LidClose","LipRound","Speech"})
                Assert.GreaterOrEqual(skin.GetBlendShapeIndex(shape),0,shape);
            var detail=pose.Groom.Find("Fine strands");
            Assert.IsNotNull(detail,pose.Groom.name);
            Assert.AreEqual(pose.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Head),detail.parent.parent);
            Assert.Greater(detail.GetComponent<MeshFilter>().sharedMesh.vertexCount,10000);
            Assert.Greater(detail.GetComponent<LODGroup>().GetLODs()[0].screenRelativeTransitionHeight,0);
            var centre=pose.Groom.GetComponent<MeshRenderer>().bounds.center;
            var eye=centre+pose.transform.TransformDirection(new Vector3(.23f,.22f,.31f));
            detail.gameObject.SetActive(false);
            ArtStudy("before",eye,centre);
            detail.gameObject.SetActive(true);
            ArtStudy("after",eye,centre);
            var fleece=pose.GetComponentsInChildren<SkinnedMeshRenderer>().Single(r=>r.name=="Winter fleece");
            Assert.IsTrue(fleece.bones.SequenceEqual(pose.GetComponentInChildren<SkinnedMeshRenderer>().bones));
            ArtStudy("fleece",pose.Groom.TransformPoint(.68f,1.59f,.77f),pose.Groom.TransformPoint(.1f,1.38f,.04f));
        }

        static void CheckCast(Transform actor,string role)
        {
            var pose=actor.GetComponentInChildren<UlfrPose>(true);
            Assert.IsTrue(pose && pose.Companion && pose.FittedEyes && pose.Groom && pose.Brooches,role);
            var skin=pose.GetComponentInChildren<SkinnedMeshRenderer>(true);
            Assert.AreEqual(role,skin.sharedMesh.name);
            var groom=pose.Groom.GetComponent<MeshFilter>().sharedMesh.bounds;
            Assert.That(groom.max.z,Is.LessThan(.235f),role);
            Assert.That(groom.max.y,Is.GreaterThan(1.61f),role);
            Assert.AreEqual(role,skin.sharedMaterial.GetTexture("_BaseMap").name);
            if(pose.gameObject.activeInHierarchy)
            {
                Assert.IsNotNull(pose.Groom.Find("Fine strands"),role);
                Assert.AreEqual(pose.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Head),pose.Groom.parent);
            }
        }

        [UnityTest]
        public IEnumerator DetailedMapsLoadTheirArt()
        {
            int dressed=0,houses=0,ranks=0;
            int faces=0;
            var portraits=new System.Collections.Generic.HashSet<string>();
            var rankLooks=new System.Collections.Generic.HashSet<string>();
            var identities=new System.Collections.Generic.HashSet<string>();
            foreach(var step in new[]{
                (Level,"dlg_pro_hall","Haldwick"),
                (SessionFlow.TrainingLevel,"dlg_pro_steading","Steading"),
                (SessionFlow.WallLevel,"dlg_pro_ford","Stream"),
                (SessionFlow.FarmLevel,"dlg_pro_yard","Farm"),
                (SessionFlow.ShipLevel,"dlg_pro_landing","Ship"),
                (SessionFlow.YuleLevel,"dlg_ch01_arrive","Yule"),
                  (SessionFlow.MonasteryLevel,"dlg_ch02_start","Monastery"),
                  (SessionFlow.SpringLevel,"dlg_ch03_start","Spring"),
                  (SessionFlow.JorvikLevel,"dlg_ch04_start","Jorvik"),
                  (SessionFlow.AshbyLevel,"dlg_ch05_start","Ashby")})
            {
                yield return Enter(step.Item2,step.Item1);
                yield return PlayWait.Frames(3);
                Assert.AreEqual("Wolf/Northern Sky",RenderSettings.skybox.shader.name);
                Assert.IsTrue(RenderSettings.skybox.shader.isSupported);
                if(step.Item3=="Haldwick")
                {
                    var suppers=Object.FindObjectsByType<MeshRenderer>().Where(m=>m.name is "HighSupper" or "TrestleEast" or "TrestleWest").ToArray();
                    Assert.AreEqual(9,suppers.Length);
                    foreach(var feast in suppers)
                    {
                        Assert.IsNull(feast.GetComponent<Collider>());
                        Assert.AreEqual("Feast",feast.sharedMaterial.mainTexture.name);
                        Assert.AreEqual("Wolf/Tallow",feast.sharedMaterials[1].shader.name);
                        Assert.AreEqual(feast.name=="HighSupper"?1.05f:.8f,feast.bounds.min.y,.005f);
                    }
                    var dog=GameObject.Find("Hwita");
                    Assert.IsTrue(dog.transform.Find("Body").GetComponent<CapsuleCollider>().enabled);
                    var hound=dog.GetComponentInChildren<SkinnedMeshRenderer>();
                    Assert.AreEqual(1,dog.GetComponentsInChildren<Renderer>().Count(m=>m.enabled));
                    Assert.AreEqual("Hwita",hound.sharedMaterial.mainTexture.name);
                    Assert.That(hound.bounds.size.z,Is.InRange(1.25f,2f));
                    Assert.IsTrue(hound.GetComponent<Animation>().isPlaying);
                    Assert.AreEqual(4,hound.sharedMesh.blendShapeCount);
                    var hanging=GameObject.Find("BoarWeave");
                    Assert.AreEqual("BoarWeave",hanging.GetComponent<MeshRenderer>().sharedMaterial.mainTexture.name);
                    Assert.IsNull(hanging.GetComponent<Collider>());
                    Assert.AreEqual(10f,hanging.GetComponent<MeshRenderer>().bounds.size.x,.15f);
                    var fire=GameObject.Find("Fire").GetComponent<ParticleSystem>();
                    Assert.IsTrue(fire.GetComponent<ParticleSystemRenderer>().sharedMaterial.GetTexture("_Noise") && fire.main.startSize3D);
                    var shader=fire.GetComponent<ParticleSystemRenderer>().sharedMaterial.shader;
                    Assert.AreEqual("Wolf/Hearth",shader.name);
                    Assert.IsTrue(shader.isSupported);
                    Assert.IsFalse(GameObject.Find("Embers").GetComponent<MeshRenderer>().enabled);
                    Assert.AreEqual(3,GameObject.Find("AshAndOak").GetComponent<MeshFilter>().sharedMesh.subMeshCount);
                    Assert.IsTrue(GameObject.Find("Woodsmoke").GetComponent<ParticleSystem>().isPlaying);
                }
                if(step.Item3=="Steading")
                {
                    var fields=GameObject.Find("Outfields");
                    Assert.IsEmpty(fields.GetComponentsInChildren<Collider>(true));
                    Assert.AreEqual(12,fields.GetComponentsInChildren<MeshRenderer>().Count(m=>m.sharedMaterial.shader.name=="Wolf/Bent Grass"));
                    Assert.IsTrue(fields.GetComponentsInChildren<ParticleSystem>().Any(ps=>ps.name=="Peat smoke"));
                    var panes=fields.transform.Find("CroftWindows").GetComponent<MeshRenderer>();
                    Assert.AreEqual("Wolf/Horn Pane",panes.sharedMaterial.shader.name);
                    Assert.IsTrue(panes.sharedMaterial.shader.isSupported);
                    var box=GameObject.Find("HorseTrough");
                    Assert.IsTrue(box.GetComponent<BoxCollider>().enabled);
                    Assert.IsFalse(box.GetComponent<MeshRenderer>().enabled);
                    var basin=box.transform.parent.Find("OakTrough").GetComponent<MeshRenderer>();
                    var water=box.transform.parent.Find("Water").GetComponent<MeshRenderer>();
                    Assert.AreEqual("Wolf/Current",water.sharedMaterial.shader.name);
                    Assert.That(basin.bounds.max.y-water.bounds.max.y,Is.InRange(.06f,.15f));
                    Assert.AreEqual(2,box.transform.parent.Cast<Transform>().Count(t=>t.name=="StackLashings"));
                }
                if(step.Item3=="Ashby")
                {
                    var byre=GameObject.Find("Burning byre");
                    Assert.IsFalse(byre.GetComponent<MeshRenderer>().enabled);
                    Assert.IsTrue(byre.GetComponent<BoxCollider>().enabled);
                    Assert.AreEqual(7,byre.transform.Find("Scorched").GetComponent<MeshFilter>().sharedMesh.subMeshCount);
                    Assert.AreEqual(11,GameObject.Find("Field hospital").transform.childCount);
                    Assert.IsNotNull(GameObject.Find("Prison cart").transform.Find("WainBody"));
                    Assert.IsNotNull(GameObject.Find("Prison cart").transform.Find("WainWheels"));
                }
                if(step.Item3=="Jorvik")
                {
                    var span=GameObject.Find("GateSpan").GetComponent<MeshRenderer>().bounds;
                    Assert.LessOrEqual(span.min.y,GameObject.Find("Lintel").GetComponent<MeshRenderer>().bounds.max.y);
                    Assert.GreaterOrEqual(span.max.y,7.6f);
                    var stalls=GameObject.Find("Ouse market").transform;
                    var wash=new MaterialPropertyBlock();
                    GameObject.Find("River").GetComponent<Renderer>().GetPropertyBlock(wash);
                    var moorings=wash.GetVectorArray("_Moorings");
                    Assert.AreEqual(3,moorings.Length);
                    for(int i=0;i<3;i++)
                    {
                        var hull=GameObject.Find("Ouse ship "+i).transform.position;
                        Assert.AreEqual(new Vector4(hull.x,hull.z,0,1),moorings[i]);
                    }
                    var piers=GameObject.Find("Ouse berths").GetComponentsInChildren<BoxCollider>();
                    Assert.AreEqual(3,piers.Length);
                    foreach(var pier in piers)Assert.AreEqual(.065f,pier.bounds.max.y,.001f);
                    var cargo=GameObject.Find("Ouse cargo").transform;
                    Assert.AreEqual(6,cargo.childCount);
                    foreach(Transform load in cargo)Assert.Less(load.GetComponent<Renderer>().bounds.max.z,14);
                    var baths=GameObject.Find("Roman baths").transform;
                    Assert.AreEqual(16,baths.childCount);
                    Assert.IsNotNull(baths.Find("Cald"));
                    Assert.IsTrue(GameObject.Find("Broken sill").GetComponent<BoxCollider>().enabled);
                    Assert.AreEqual(24,GameObject.Find("Burgesses").GetComponentsInChildren<BoxCollider>().Length);
                    Assert.AreEqual(12,GameObject.Find("Western tents").transform.childCount);
                    Assert.AreEqual(5,stalls.childCount);
                    foreach(Transform stall in stalls)
                    {
                        var board=stall.Find("Counter");
                        Assert.IsTrue(board.GetComponent<BoxCollider>().enabled);
                        int index=stall.GetSiblingIndex();
                        var goods=board.Find(new[]{"Amber","Jars","Eels","Codices","Blades"}[index]);
                        Assert.IsNotNull(goods);
                        Assert.AreEqual(.96f,goods.GetComponent<Renderer>().bounds.min.y,.025f);
                        if(index==2)Assert.IsNotNull(board.Find("Chalice"));
                    }
                }
                if(step.Item3=="Monastery")
                {
                    var charter=Object.FindAnyObjectByType<Monastery>().Charter;
                    Assert.AreEqual("Deed",charter.GetComponent<MeshRenderer>().sharedMaterial.mainTexture.name);
                    var desk=charter.transform.parent;
                    Assert.AreEqual("Lector",desk.name);
                    Assert.AreEqual("Wolf/Tallow",desk.Find("Quill").GetComponent<MeshRenderer>().sharedMaterials[3].shader.name);
                    Assert.AreEqual(desk.GetComponent<MeshRenderer>().bounds.max.y,charter.transform.position.y,.002f);
                    var west=GameObject.Find("Abbey west front").transform;
                    Assert.AreEqual(6,west.Cast<Transform>().Count(t=>t.name=="Belfry"));
                    Assert.That(west.Find("Spire").GetComponent<MeshRenderer>().bounds.max.y,Is.InRange(13f,13.1f));
                    Assert.That(west.Find("WestCross").GetComponent<MeshRenderer>().bounds.min.y,Is.GreaterThan(6f));
                    Assert.IsEmpty(west.GetComponentsInChildren<Collider>());
                }
                if(step.Item3 is "Ship" or "Monastery" or "Spring" or "Jorvik")
                {
                    var decks=Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include)
                        .Where(r=>r.name=="HullDeck").ToArray();
                    Assert.AreEqual(step.Item3=="Jorvik"?3:step.Item3=="Monastery"?2:1,decks.Length);
                    foreach(var deck in decks)
                    {
                        var ship=deck.transform.parent;
                        Assert.IsNull(ship.Find("Gunwale"));
                        Assert.AreEqual(6,ship.Find("Clinker").GetComponent<MeshRenderer>().sharedMaterials.Length);
                        Assert.That(ship.Find("WolfStem").localPosition.z,Is.InRange(5.9f,6.1f));
                        Assert.AreEqual(.43f,ship.Find("SeaChest").GetComponent<MeshFilter>().sharedMesh.bounds.max.y,.002f);
                        Assert.AreEqual(4,ship.Find(ship.name=="Sea-Wolf"?"Passage":"Furled").GetComponent<MeshRenderer>().sharedMaterials.Length);
                        Assert.AreEqual(-2.8f,ship.Find("Spar").localPosition.z,.001f);
                        Assert.AreEqual(18,ship.Cast<Transform>().Count(t=>t.name=="SeaShield"));
                    }
                }
                if(step.Item3 is "Stream" or "Ship" or "Spring" or "Jorvik" or "Ashby")
                {
                    var water=GameObject.Find(step.Item3=="Stream"?"Stream":"River").GetComponent<MeshRenderer>().sharedMaterial;
                    Assert.AreEqual("Wolf/Current",water.shader.name);
                    Assert.IsTrue(water.shader.isSupported);
                }
                if(step.Item3 is "Yule" or "Spring")
                {
                    var yule=Object.FindAnyObjectByType<Yule>();
                    var supperHall=GameObject.Find("Longhouse").transform;
                    Assert.AreEqual(8,supperHall.Cast<Transform>().Count(t=>t.name=="HallBoard"));
                    Assert.AreEqual(2,supperHall.Cast<Transform>().Count(t=>t.name=="High taper"));
                    Assert.IsNotNull(supperHall.Find("JarlScreen"));
                    Assert.IsNotNull(supperHall.Find("RavenCrest"));
                    Assert.AreEqual(2,supperHall.Cast<Transform>().Count(t=>t.name=="HangingBowl" && t.Find("Porch fire")));
                    var leaves=supperHall.Cast<Transform>().Where(t=>t.name=="HallLeaf").ToArray();
                    Assert.AreEqual(2,leaves.Length);
                    foreach(var leaf in leaves)
                    {
                        var bounds=leaf.GetComponent<BoxCollider>().bounds;
                        Assert.Greater(Mathf.Abs(bounds.center.x)-bounds.extents.x,2.45f);
                        Assert.Less(bounds.max.z,.32f);
                    }
                    Assert.AreEqual(14,supperHall.Cast<Transform>().Count(t=>t.name=="RavenWeave"));
                    Assert.AreEqual(2,supperHall.Cast<Transform>().Count(t=>t.name=="GablePost"));
                    foreach(Transform shield in supperHall.Cast<Transform>().Where(t=>t.name=="House shield"))
                        Assert.Greater(Mathf.Abs(Mathf.Abs(shield.localPosition.x)-3.5f),.62f);
                    Assert.AreSame(supperHall.Find("OathHammer").gameObject,yule.Hammer);
                    Assert.Greater(supperHall.Find("Floor").GetComponent<BoxCollider>().bounds.max.z,44.85f);
                    Assert.IsNotNull(supperHall.Find("YulePurse"));
                    Assert.IsTrue(supperHall.Find("High seat").GetComponent<BoxCollider>().enabled);
                    Assert.AreEqual(.79f,supperHall.Find("YuleHigh").GetComponent<MeshRenderer>().bounds.min.y,.005f);
                    var beams=supperHall.Cast<Transform>().Where(t=>t.name=="HallTruss").ToArray();
                    Assert.AreEqual(7,beams.Length);
                    foreach(var beam in beams)
                        Assert.Greater(beam.GetComponent<MeshRenderer>().bounds.min.y,5f);
                    if(step.Item3=="Spring")
                    {
                        var scale=Object.FindAnyObjectByType<SpringStory>().Scale.transform;
                        var balance=scale.Find("BronzeBalance");
                        Assert.AreEqual(.87f,balance.localPosition.y,.001f);
                        Assert.IsNotNull(scale.Find("Weighing trestle"));
                        Assert.AreEqual(1.34f,GameObject.Find("SpringChest").GetComponent<MeshRenderer>().bounds.size.x,.01f);
                    }
                    var sedges=GameObject.Find("Roadside sedges").GetComponentsInChildren<MeshRenderer>();
                    Assert.AreEqual(step.Item3=="Yule"?12:11,sedges.Length);
                    var land=GameObject.Find("Sigtrygg's steading").transform;
                    Assert.AreEqual(2,land.Cast<Transform>().Count(t=>t.name=="Stakes"));
                    Assert.AreEqual(2,land.Cast<Transform>().Count(t=>t.name=="GatePillar"));
                    Assert.AreEqual(2,land.Cast<Transform>().Count(t=>t.name==(step.Item3=="Yule"?"WindDrift":"EarthFoot")));
                    foreach(Transform panel in land.Cast<Transform>().Where(t=>t.name=="Palisade" || t.name=="Gate"))
                    {
                        Assert.IsTrue(panel.GetComponent<BoxCollider>().enabled);
                        Assert.IsFalse(panel.GetComponent<MeshRenderer>().enabled);
                    }
                    foreach(var patch in sedges)
                    {
                        Assert.AreEqual("Wolf/Bent Grass",patch.sharedMaterial.shader.name);
                        Assert.AreEqual(step.Item3=="Yule"?1f:0f,patch.sharedMaterial.GetFloat("_Frost"));
                        Assert.Less(patch.bounds.size.z,29f);
                    }
                    var road=GameObject.Find("Grove path").GetComponent<MeshRenderer>().sharedMaterial;
                    Assert.AreEqual("Wolf/Thaw",road.shader.name);
                    Assert.IsTrue(road.shader.isSupported);
                    Assert.AreEqual(step.Item3=="Spring",road.IsKeywordEnabled("MEADOW"));
                    Assert.IsNotNull(road.GetTexture("_BankBump"));
                    var soil=GameObject.Find(step.Item3+"Soil").GetComponent<MeshRenderer>();
                    CollectionAssert.Contains(soil.sharedMaterials,road);
                    int water=System.Array.FindIndex(soil.sharedMaterials,m=>m.IsKeywordEnabled("PUDDLE"));
                    Assert.GreaterOrEqual(water,0);
                    var bed=soil.GetComponent<MeshFilter>().sharedMesh;
                    var fan=bed.GetTriangles(water);
                    Assert.Greater(fan.Length,72);
                    Assert.AreEqual(0,fan.Length%72);
                    var uv=bed.uv;
                    Assert.AreEqual(0f,uv[fan[0]].x);
                    Assert.AreEqual(1f,uv[fan[1]].x);
                    Assert.AreNotEqual(uv[fan[0]].y,uv[fan[72]].y);
                    var roads=Object.FindAnyObjectByType<WinterRoads>();
                    Assert.IsNotNull(roads.Pouch.Find("WinterPurse"));
                    Assert.IsNotNull(roads.LostHammer.Find("LostHammer"));
                    Assert.IsNotNull(roads.Lantern.Find("RoadBeacon"));
                    Assert.IsFalse(roads.Lantern.Find("Flame").gameObject.activeSelf);
                    Assert.IsNotNull(roads.Lantern.Find("Flame/Fire").GetComponent<ParticleSystem>());
                    var torches=GameObject.Find("Sigtrygg's steading").transform.Cast<Transform>().Where(t=>t.name=="Grove torch").ToArray();
                    Assert.AreEqual(12,torches.Length);
                    foreach(var torch in torches)
                        Assert.That(torch.Find("RoadBeacon").GetComponent<MeshRenderer>().bounds.max.y,
                            Is.EqualTo(torch.Find("Fire").position.y).Within(.06f));
                    var seax=yule.Knife.Find("Seax").GetComponent<MeshFilter>().sharedMesh;
                    Assert.AreEqual(.43f,seax.bounds.size.z,.002f);
                    Assert.AreEqual("Wolf/Knife Aim",yule.Aim.GetComponent<MeshRenderer>().sharedMaterial.shader.name);
                    Assert.IsTrue(GameObject.Find("Target").GetComponent<BoxCollider>().enabled);
                    var board=GameObject.Find("KnifeBoard").GetComponent<MeshRenderer>();
                    Assert.AreEqual(yule.Knot.position.z,board.bounds.min.z,.01f);
                    var forge=GameObject.Find("Forge");
                    Assert.IsTrue(forge.GetComponent<BoxCollider>().enabled);
                    Assert.IsFalse(forge.GetComponent<MeshRenderer>().enabled);
                    var smithy=GameObject.Find("SmithRoof").GetComponent<MeshRenderer>();
                    StringAssert.StartsWith(step.Item3=="Yule"?"snow_":"brown_mud_",smithy.sharedMaterials[3].name);
                    Assert.That(GameObject.Find("BloomForge").GetComponent<MeshRenderer>().bounds.max.y,Is.InRange(1.15f,1.28f));
                    Assert.That(GameObject.Find("SmithStump").GetComponent<MeshRenderer>().bounds.max.y,Is.InRange(1.26f,1.4f));
                    var hearth=GameObject.Find("LongFire");
                    Assert.IsNull(hearth.GetComponent<Collider>());
                    Assert.That(hearth.GetComponent<MeshRenderer>().bounds.size.z,Is.InRange(19f,20f));
                    var hall=GameObject.Find("Longhouse").GetComponentsInChildren<MeshRenderer>();
                    Assert.AreEqual(40,hall.Count(r=>r.name=="Log"&&!r.enabled));
                    Assert.AreEqual(5,hall.Count(r=>r.name=="Hearth"&&r.GetComponent<BoxCollider>().enabled));
                    var horse=Object.FindAnyObjectByType<Yule>().HorseMaterials;
                    Assert.AreEqual(3,horse.Distinct().Count());
                    Assert.IsTrue(horse.All(m=>m.GetTexture("_BaseMap") && m.GetTexture("_BumpMap")));
                }
                foreach(string suffix in new[]{"Land","Craft","Soil"})
                {
                    var art=GameObject.Find(step.Item3+suffix);
                    Assert.IsTrue(art,step.Item1);
                    Assert.IsNull(art.GetComponent<Collider>());
                    var mesh=art.GetComponent<MeshFilter>().sharedMesh;
                    Assert.Greater(mesh.vertexCount,0);
                    var materials=art.GetComponent<MeshRenderer>().sharedMaterials;
                    Assert.AreEqual(mesh.subMeshCount,materials.Length);
                    Assert.IsTrue(materials.All(m=>m && m.shader.isSupported));
                }
                int helmets=0,people=0,shields=0;
                var checkedMeshes=new System.Collections.Generic.HashSet<Mesh>();
                foreach(var filter in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include))
                {
                    if(!filter.TryGetComponent<MeshRenderer>(out var renderer)) continue;
                    var mesh=filter.sharedMesh;
                    string label=step.Item1+" / "+filter.name;
                    Assert.IsTrue(mesh,"Missing mesh on "+label);
                    Assert.Greater(mesh.vertexCount,0,label);
                    Assert.IsTrue(float.IsFinite(mesh.bounds.size.sqrMagnitude),label);
                    var slots=renderer.sharedMaterials;
                    Assert.IsTrue(slots.Length>=mesh.subMeshCount && slots.All(m=>m && m.shader && m.shader.isSupported),label);
                    if(mesh.name==step.Item3+"Land" && step.Item3 is not ("Ship" or "Monastery"))
                    {
                        Assert.AreEqual("Wolf/Uplands",slots[0].shader.name,label);
                        Assert.AreEqual(1f,slots[1].GetFloat("_Trees"),label);
                        Assert.AreEqual(step.Item3=="Yule"?1f:0f,slots[0].GetFloat("_Winter"),label);
                    }
                    if(mesh.name.StartsWith("FordBlade") || mesh.name.StartsWith("FordHilt"))
                    {
                        Assert.Greater(mesh.vertexCount,80,label);
                        Assert.That(mesh.bounds.size.z,Is.InRange(.97f,1.03f),label);
                        Assert.IsTrue(mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord0),label);
                    }
                    if(filter.name.StartsWith("board") && filter.name.Length==6 && char.IsDigit(filter.name[5]))
                    {
                        shields++;
                        Assert.IsTrue(mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord0),label);
                        Assert.IsTrue(slots[0].GetTexture("_BaseMap"),label);
                    }
                    Assert.IsFalse(filter.name.StartsWith("Attire_"),label);
                    if(filter.name is "Stone0" or "Stone1" or "Stone2" or "OakCask0")
                        Assert.That(renderer.bounds.size.magnitude,Is.InRange(.05f,12f),label);
                    if(filter.name is "Hewn timbers and reedwork" or "Scorched")
                    {
                        houses++;
                        Assert.AreEqual(filter.name=="Scorched"?7:5,mesh.subMeshCount,label);
                        Assert.IsFalse(filter.GetComponent<Collider>(),label);
                    }
                    if(!mesh.name.StartsWith("Helm_") || !checkedMeshes.Add(mesh)) continue;
                    Assert.IsTrue(mesh.vertices.All(v=>float.IsFinite(v.sqrMagnitude)),label);
                    Assert.AreEqual(mesh.vertexCount,mesh.normals.Length,label);
                    Assert.AreEqual(mesh.vertexCount,mesh.uv.Length,label);
                }
                foreach(var actor in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include))
                    if(actor.name is "Eydis" or "GreyJarl" or "Sigtrygg" or "Asgeir" or "Hrolf" or "Grim" or "Beornoth" or "Father" or "Eadwulf")
                        CheckCast(actor,actor.name switch { "GreyJarl"=>"Sigtrygg", "Father"=>"Eadwulf", _=>actor.name });
                foreach(var pose in Object.FindObjectsByType<UlfrPose>(FindObjectsInactive.Include))
                {
                    var anim=pose.GetComponent<Animator>();
                    var skin=pose.GetComponentInChildren<SkinnedMeshRenderer>(true);
                    Assert.IsTrue(anim && anim.avatar && anim.avatar.isHuman && anim.avatar.isValid,step.Item1);
                    Assert.IsTrue(skin && skin.sharedMesh && skin.sharedMesh.vertexCount>1000,step.Item1);
                    Assert.AreEqual(skin.sharedMesh.bindposeCount,skin.bones.Length,step.Item1);
                    Assert.IsTrue(skin.bones.All(bone=>bone!=null),step.Item1);
                    if(pose.isActiveAndEnabled && !string.IsNullOrEmpty(pose.CastSlot))
                    {
                        int slot=skin.sharedMesh.GetBlendShapeIndex(pose.CastSlot);
                        if(slot>=0)
                        {
                            Assert.AreEqual(100f,skin.GetBlendShapeWeight(slot),pose.CastSlot);
                            faces++;
                        }
                    }
                    if(pose.isActiveAndEnabled && pose.Groom && skin.enabled && portraits.Add(skin.sharedMesh.name))
                    {
                        var head=anim.GetBoneTransform(HumanBodyBones.Head);
                        var centre=pose.Groom.TransformPoint(0,1.674f,.054f);
                        if(Vector3.Distance(head.position,centre)<.35f)
                            ArtStudy("Cast-"+skin.sharedMesh.name,centre+pose.transform.TransformDirection(new Vector3(.134f,.065f,.41f)),centre);
                    }
                    foreach(string slot in new[]{"_BaseMap","_BumpMap","_MetallicGlossMap","_OcclusionMap","_DetailMask","_DetailNormalMap"})
                        Assert.IsTrue(skin.sharedMaterial.GetTexture(slot),step.Item1+" missing "+slot);
                    if(skin.sharedMesh.name is "Russet" or "Dark" or "Flax" or "Iron")
                    {
                        ranks++;
                        var id=skin.sharedMaterial.GetTexture("_BaseMap").name;
                        rankLooks.Add(id);
                        StringAssert.StartsWith(skin.sharedMesh.name,id);
                        Assert.IsTrue(pose.FittedEyes && pose.Companion && pose.Groom,id);
                        Assert.AreEqual(skin.sharedMesh.name+"Beard",pose.Groom.name);
                        Assert.IsTrue(pose.Headgear || pose.Groom.childCount>0,id);
                    }
                    if(pose.Groom && pose.Groom.name.StartsWith("hair"))
                    {
                        dressed++;
                        var id=skin.sharedMaterial.GetTexture("_BaseMap").name;
                        identities.Add(id);
                        Assert.AreEqual(id+"Locks",pose.Groom.GetComponent<MeshRenderer>().sharedMaterial.GetTexture("_BaseMap").name);
                        Assert.IsTrue(pose.FittedEyes && pose.Companion,id);
                        var outfit=skin.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single(r=>r!=skin);
                        Assert.AreEqual(outfit.sharedMesh.bindposeCount,outfit.bones.Length,id);
                        Assert.IsTrue(outfit.bones.Zip(skin.bones,(own,like)=>own==like || own.name==like.name+" cloth").All(same=>same),id); // Drape hangs the skirt on bones of its own
                        Assert.IsTrue(outfit.sharedMaterial.GetTexture("_BaseMap"),id);
                        if(pose.isActiveAndEnabled)
                            Assert.IsTrue(Enumerable.Range(0,8).Any(i=>outfit.GetBlendShapeWeight(outfit.sharedMesh.GetBlendShapeIndex("Cut"+i))>=70),id);
                    }
                    people++;
                    if(!pose.Headgear) continue;
                    helmets++;
                    Assert.That(pose.Headgear.GetComponent<MeshFilter>().sharedMesh.bounds.size.x,Is.InRange(.21f,.26f));
                }
                Debug.Log($"[Models] {step.Item3} • {faces} faces so far, {people} rigged, {helmets} helmets, {shields} shield boards, {checkedMeshes.Count} distinct helmet meshes");
            }
            Assert.GreaterOrEqual(faces,83);
            Assert.GreaterOrEqual(ranks,106);
            Assert.AreEqual(16,rankLooks.Count);
            Assert.GreaterOrEqual(dressed,80);
            Assert.GreaterOrEqual(identities.Count,52);
            Assert.GreaterOrEqual(houses,24);
        }

        [UnityTest]
        public IEnumerator StagedPrologue()
        {
            foreach(var scene in new[]{"dlg_pro_scar","dlg_pro_postern","dlg_pro_attack"})
            {
                yield return Enter(scene);
                yield return PlayWait.Until(()=>Runner.Timeline.Playing,240);
                var film=Runner.Timeline;
                Assert.IsTrue(film.Playing,scene);
                for(int i=0;i<10 && film.Playing;i++)
                {
                    film.Advance(film.ShotDuration*.56f);
                    yield return PlayWait.Frames(3);
                    CaptureView(scene+i);
                    if(scene=="dlg_pro_postern" && i==5)
                        Assert.Greater(Object.FindAnyObjectByType<HideAndRun>().RaidersOut,1);
                    film.Advance(film.ShotDuration);
                }
                if(scene=="dlg_pro_attack")
                {
                    yield return AdvanceUntil(()=>Runner.WaitingBeat=="pro_b07_escape");
                    Assert.IsTrue(Object.FindAnyObjectByType<HideAndRun>().Running);
                }
            }
        }

        [UnityTest]
        public IEnumerator IndoorOrbitClearsWalls()
        {
            foreach(var room in new[]{
                ("dlg_pro_night",Level,"pro_b05_tracks",new Vector3(15,.04f,-25)),
                ("dlg_ch01_hall",SessionFlow.YuleLevel,"ch01_feast",new Vector3(4.9f,.06f,37)),
                ("dlg_ch02_archive_alone",SessionFlow.MonasteryLevel,"ch02_archive",new Vector3(10.17f,.06f,24.55f))})
            {
                yield return Enter(room.Item1,room.Item2);
                yield return AdvanceUntil(()=>Runner.WaitingBeat==room.Item3);
                Assert.AreEqual(room.Item3,Runner.WaitingBeat);
                if(room.Item3=="ch02_archive")
                {
                    Physics.SyncTransforms();
                    Assert.IsFalse(Physics.SphereCast(new Vector3(4,.98f,24.42f),.32f,Vector3.right,out var block,3.7f,
                        Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore),"Blocked entrance "+block.collider);
                }
                var rig=Object.FindAnyObjectByType<PlayerCamera>();
                var lens=Camera.main;
                Director.Warp(room.Item4,Quaternion.identity);
                rig.RecenterAfter=999;
                yield return PlayWait.Frames(16);
                for(int i=0;i<8;i++)
                {
                    Director.Player.rotation=Quaternion.Euler(0,i*45-180,0);
                    rig.SnapBehind();
                    yield return PlayWait.Frames(8);
                    var from=Director.CameraTarget.transform.position;
                    var to=lens.transform.position;
                    Assert.LessOrEqual(Vector3.Distance(from,to),2.2f,room.Item1+" "+i+" "+from+" "+to);
                    Assert.IsFalse(Physics.Linecast(from,to,out var hit,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
                        && !hit.transform.IsChildOf(Director.Player),room.Item1+i+" "+hit.collider);
                    foreach(var c in Physics.OverlapSphere(to,.27f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
                        Assert.IsTrue(c.transform.IsChildOf(Director.Player) || c is CharacterController,room.Item1+i+" "+c+" "+to);
                    CaptureView(room.Item1+i);
                }
            }
        }

        [UnityTest]
        public IEnumerator DirectedWinters()
        {
            foreach(var pair in new[]{("dlg_pro_montage_871",SessionFlow.TrainingLevel),("dlg_pro_montage_875",SessionFlow.WallLevel),("dlg_ch01_start",SessionFlow.YuleLevel)})
            {
                yield return Enter(pair.Item1,pair.Item2);
                yield return PlayWait.Until(()=>Runner.Timeline.Playing,120);
                var film=Runner.Timeline;
                Assert.IsTrue(film.Playing,pair.Item1);
                for(int i=0;i<16 && film.Playing;i++)
                {
                    yield return PlayWait.Frames(3);
                    var eye=Camera.main.transform.position;
                    film.Advance(film.ShotDuration*.53f);
                    yield return PlayWait.Frames(3);
                    CaptureView(pair.Item1+i.ToString("00"));
                    Assert.Greater(Vector3.Distance(eye,Camera.main.transform.position),.04f,pair.Item1+i);
                    film.Advance(film.ShotDuration);
                }
            }
        }

        [UnityTest]
        public IEnumerator HighTableAndSupper()
        {
            yield return Enter("dlg_ch01_toast",SessionFlow.YuleLevel);
            yield return PlayWait.Frames(10);
            var y=Object.FindAnyObjectByType<Yule>();
            Assert.Less(Vector3.Distance(y.Input.transform.position,new Vector3(2,0,39)),.32f);
            Assert.IsFalse(y.Input.GetComponent<WeaponSwing>().Pivot.gameObject.activeSelf);
            Assert.IsFalse(y.Input.GetComponent<WeaponSwing>().Shield.gameObject.activeSelf);
            CaptureView("table");
        }

        [UnityTest]
        public IEnumerator YuleRideToTheHall()
        {
            yield return Enter("dlg_ch01_arrive",SessionFlow.YuleLevel);
            var y = Object.FindAnyObjectByType<Yule>();
            yield return PlayWait.Until(()=>y.Horse.gameObject.activeSelf,120);
            Assert.IsTrue(y.Horse.gameObject.activeSelf);
            var bones=y.Horse.GetComponent<SkinnedMeshRenderer>().bones;
            Assert.AreEqual(13,bones.Length);
            Assert.IsNotNull(y.Horse.Find("KolfaxiHair"));
            Assert.IsNotNull(y.Horse.Find("KolfaxiBridle"));
            y.Input.MoveOverride = Vector2.up;
            yield return PlayWait.Frames(60);
            for(int i=8;i<12;i++)
                Assert.That(y.Horse.InverseTransformPoint(bones[i].position).y,Is.InRange(.154f,.346f));
            CloseUp("horse_side",y.Horse,new Vector3(4.2f,1.5f,.4f),new Vector3(0,1.2f,.1f));
            CloseUp("horse_front",y.Horse,new Vector3(2.4f,1.7f,3.2f),new Vector3(0,1.3f,.2f));
            CloseUp("horse_face",y.Horse,new Vector3(1.1f,1.95f,2.1f),new Vector3(0,1.85f,1.15f));
            yield return PlayWait.Frames(14);
            CloseUp("horse_stride",y.Horse,new Vector3(4.2f,1,.2f),new Vector3(0,.9f,.1f));
            yield return PlayWait.Until(()=>Runner.WaitingChoice,1600);
            Assert.GreaterOrEqual(y.Horse.position.z,-11);
            Assert.IsTrue(Runner.WaitingChoice);
            Runner.Choose(0);
            yield return PlayWait.Until(()=>Director.Player.position.z>=5,500);
            y.Input.MoveOverride = null;
            Assert.GreaterOrEqual(Director.Player.position.z,5);
        }

        [UnityTest]
        public IEnumerator YuleGuestsAndKnives() => KnifeMatch(false);

        [UnityTest]
        public IEnumerator YuleCanThrowTheLastKnifeWide() => KnifeMatch(true);

        static IEnumerator KnifeMatch(bool deliberateMiss)
        {
            yield return Enter("dlg_ch01_hall",SessionFlow.YuleLevel);
            yield return PlayWait.Until(()=>Runner.WaitingBeat=="ch01_feast",240);
            Assert.IsFalse(Find("High seat").Live);
            Assert.IsFalse(Find("Hrolf").Live);
            yield return PlayWait.Frames(20);
            var y = Object.FindAnyObjectByType<Yule>();
            Director.Warp(new Vector3(-3,.06f,8.6f),Quaternion.identity);
            var eydis=Find("Eydis").transform;
            CloseUp("eydis_face",eydis,new Vector3(.38f,1.68f,.85f),new Vector3(0,1.6f,0));
            CloseUp("eydis_side",eydis,new Vector3(1.15f,1.7f,.1f),new Vector3(0,1.58f,0));
            CloseUp("eydis_full",eydis,new Vector3(.9f,1.4f,2.5f),new Vector3(0,.95f,0));
            Assert.IsTrue(y.Input.GetComponent<InteractionSystem>().Use(Find("Eydis")));
            yield return PlayWait.Until(()=>y.Aim.gameObject.activeSelf,500);
            Assert.IsTrue(y.Aim.gameObject.activeSelf);
            yield return PlayWait.Frames(24);
            var pad=InputSystem.AddDevice<Gamepad>();
            try
            {
                for(int i=0;i<5;i++)
                {
                    if(i==4 && deliberateMiss)
                    {
                        InputSystem.QueueStateEvent(pad,new GamepadState(GamepadButton.West));
                        yield return PlayWait.Frames(3);
                        InputSystem.QueueStateEvent(pad,new GamepadState());
                        yield return PlayWait.Frames(45);
                        Assert.IsTrue(y.Knife.gameObject.activeSelf);
                        Assert.Less(y.Knife.position.y,1.7f);
                        Assert.Less(y.Knife.position.x,y.Knot.position.x-.8f);
                        yield return PlayWait.Frames(42);
                        Assert.That(y.Knife.position.y,Is.InRange(.02f,.06f));
                        Assert.That(y.Knife.position.x,Is.InRange(-4.93f,-4.15f));
                        break;
                    }
                    InputSystem.QueueStateEvent(pad,new GamepadState(GamepadButton.RightShoulder));
                    yield return PlayWait.Frames(3);
                    Assert.IsTrue(y.Aim.gameObject.activeSelf);
                    Assert.IsFalse(y.Knife.gameObject.activeSelf);
                    yield return PlayWait.Until(()=>Mathf.Abs(y.Aim.position.x-y.Knot.position.x)<.08f,110);
                    Assert.IsTrue(y.Ulfr.HeldKnife.gameObject.activeInHierarchy);
                    Assert.IsFalse(y.Input.GetComponent<Wolf.Combat.WeaponSwing>().Pivot.gameObject.activeSelf);
                    var aimed=y.Aim.position;
                    InputSystem.QueueStateEvent(pad,new GamepadState());
                    yield return PlayWait.Frames(3);
                    Assert.IsFalse(y.Aim.gameObject.activeSelf);
                    Assert.IsTrue(y.Knife.gameObject.activeSelf);
                    Assert.That(y.Knife.position.z,Is.InRange(y.Input.transform.position.z,y.Knot.position.z));
                    yield return PlayWait.Frames(27);
                    if(i==4) continue;
                    var tip=y.Knife.position+y.Knife.forward*.215f;
                    Assert.That(tip.z-y.Knot.position.z,Is.InRange(.02f,.05f));
                    Assert.Less(Vector2.Distance(tip,aimed),.055f);
                }
                var state=Services.Get<StoryService>().State;
                yield return PlayWait.Until(()=>state.Flag("ch1_beat_eydis_knives").Truthy || state.Flag("ch1_let_eydis_win").Truthy,120);
                Assert.AreEqual(deliberateMiss,state.Flag("ch1_let_eydis_win").Truthy);
                Assert.AreEqual(!deliberateMiss,state.Flag("ch1_beat_eydis_knives").Truthy);
                Assert.IsNull(y.Ulfr.HeldKnife);
                Assert.IsFalse(y.Input.GetComponent<Wolf.Combat.WeaponSwing>().Pivot.gameObject.activeSelf);
                Assert.IsFalse(y.Knife.gameObject.activeSelf);
            }
            finally { InputSystem.RemoveDevice(pad); }
        }

        [UnityTest]
        public IEnumerator YuleFeastResumeUnlocksToast()
        {
            Services.Get<StoryService>().Apply(Wolf.Story.Effects.Parse("set ch1_talked_eydis; set ch1_met_gytha; set ch1_heard_skald; set ch1_met_godi; set ch1_greeted_hrolf"));
            yield return Enter("dlg_ch01_hall",SessionFlow.YuleLevel);
            yield return PlayWait.Until(()=>Runner.WaitingBeat=="ch01_feast",240);
            Assert.IsTrue(Find("High seat").Live);
            var guests=Object.FindAnyObjectByType<Yule>().Guests.GetComponentsInChildren<UlfrPose>()
                .Where(p=>p.TableSide!=0).ToArray();
            Assert.AreEqual(16,guests.Length);
            Assert.AreEqual(8,guests.Count(p=>p.TableSide>0));
            var hands=guests.Select(p=>p.GetComponent<Animator>().GetBoneTransform(
                p.TableSide>0 ? HumanBodyBones.RightHand : HumanBodyBones.LeftHand)).ToArray();
            float low=2,high=0;
            for(int frame=0;frame<24;frame++)
            {
                yield return PlayWait.Frames(4);
                foreach(var hand in hands)
                {
                    var at=hand.position;
                    if(Mathf.Abs(at.x)<4.95f) Assert.Greater(at.y,.94f,"Wrist over the supper board");
                    low=Mathf.Min(low,at.y);
                    high=Mathf.Max(high,at.y);
                }
            }
            Assert.Greater(high-low,.15f);
            Assert.IsFalse(Find("Eydis").Usable(Services.Get<StoryService>().State));
        }

        [UnityTest]
        public IEnumerator YuleGroveReadsThreeStaves()
        {
            yield return Enter("dlg_ch01_vigil",SessionFlow.YuleLevel);
            yield return PlayWait.Until(()=>Runner.WaitingBeat=="ch01_grove",120);
            Director.Warp(new Vector3(-18,.06f,147),Quaternion.identity);
            yield return PlayWait.Until(()=>Runner.WaitingBeat=="ch01_staves",120);
            var pad=InputSystem.AddDevice<Gamepad>();
            try
            {
                var staves=Object.FindAnyObjectByType<Yule>().Staves;
                foreach(var stave in staves)
                {
                    Assert.IsNotNull(stave.Find(stave.name+"Post"));
                    Assert.IsTrue(stave.Find("Stave").GetComponent<BoxCollider>().enabled);
                    Assert.IsFalse(stave.Find("Stave").GetComponent<MeshRenderer>().enabled);
                }
                int count=0;
                foreach(int i in new[]{0,2,0,1,2})
                {
                    Director.Warp(staves[i].position+Vector3.back,Quaternion.identity);
                    InputSystem.QueueStateEvent(pad,new GamepadState(GamepadButton.West));
                    yield return PlayWait.Frames(3);
                    InputSystem.QueueStateEvent(pad,new GamepadState());
                    yield return PlayWait.Frames(3);
                    count=i==count?count+1:0;
                    for(int j=0;j<3;j++)
                    {
                        var marks=staves[j].Cast<Transform>().Where(t=>t.name=="Rune").ToArray();
                        Assert.GreaterOrEqual(marks.Length,3);
                        foreach(var mark in marks)
                            Assert.AreEqual(j<count,mark.GetComponent<MeshRenderer>().HasPropertyBlock());
                    }
                }
                Assert.IsTrue(Services.Get<StoryService>().State.Flag("ch1_read_staves").Truthy);
            }
            finally { InputSystem.RemoveDevice(pad); }
        }

        [UnityTest]
        public IEnumerator YuleHoldToYield()
        {
            yield return Enter("dlg_ch01_cloak",SessionFlow.YuleLevel);
            var fight=Object.FindAnyObjectByType<CombatDirector>();
            yield return PlayWait.Until(()=>fight.IsRunning,120);
            Assert.AreEqual(1,fight.Enemies.Count);
            CheckCast(fight.Enemies[0].transform,"Bjarki");
            var pad=InputSystem.AddDevice<Gamepad>();
            try
            {
                InputSystem.QueueStateEvent(pad,new GamepadState(GamepadButton.West));
                yield return PlayWait.Frames(45);
                Assert.IsTrue(fight.IsRunning);
                yield return PlayWait.Until(()=>Services.Get<StoryService>().State.Flag("yielded_to_bjarki").Truthy,150);
                Assert.IsTrue(Services.Get<StoryService>().State.Flag("yielded_to_bjarki").Truthy);
            }
            finally { InputSystem.RemoveDevice(pad); }
        }

        [UnityTest]
        public IEnumerator YuleBjarkiCanDrawFirstBlood()
        {
            Services.Get<StoryService>().Apply(Wolf.Story.Effects.Parse("weapon dane_axe"));
            yield return Enter("dlg_ch01_cloak",SessionFlow.YuleLevel);
            var fight=Object.FindAnyObjectByType<CombatDirector>();
            yield return PlayWait.Until(()=>fight.IsRunning,120);
            Assert.AreEqual(WeaponKind.DaneAxe,fight.Player.Weapon);
            Assert.IsFalse(fight.Player.HasShield);
            yield return PlayWait.Until(()=>!fight.IsRunning,1000);
            Assert.AreEqual("lose",fight.Result);
        }

        [UnityTest]
        public IEnumerator YuleStepOffTheCloak()
        {
            yield return Enter("dlg_ch01_cloak",SessionFlow.YuleLevel);
            var fight=Object.FindAnyObjectByType<CombatDirector>();
            yield return PlayWait.Until(()=>fight.IsRunning,120);
            Director.Warp(new Vector3(42,.08f,-25),Quaternion.identity);
            yield return PlayWait.Frames(8);
            var state=Services.Get<StoryService>().State;
            Assert.IsTrue(state.Flag("lost_to_bjarki").Truthy);
            Assert.IsFalse(state.Flag("yielded_to_bjarki").Truthy);
        }

        [UnityTest]
        public IEnumerator YuleFirstBloodGivesTheRansomChoice()
        {
            yield return Enter("dlg_ch01_cloak",SessionFlow.YuleLevel);
            var fight=Object.FindAnyObjectByType<CombatDirector>();
            yield return PlayWait.Until(()=>fight.IsRunning,120);
            yield return PlayWait.Frames(94);
            string blow="no contact";
            fight.Player.Dealt += (_,hit)=>blow=hit.Outcome.ToString();
            fight.Player.RequestHeavy();
            yield return PlayWait.Until(()=>!fight.IsRunning,150);
            Assert.AreEqual("win",fight.Result,blow);
            yield return Seconds(()=>Runner.WaitingChoice,60);
            Runner.Choose(2);
            yield return PlayWait.Frames(4);
            Assert.IsTrue(Services.Get<StoryService>().State.Flag("ch1_bjarki_ransomed").Truthy);
        }

        [UnityTest]
        public IEnumerator NightWatchReturnsControlAtTheShore()
        {
            yield return Enter("dlg_ch02_night",SessionFlow.MonasteryLevel);
            Runner.AutoAdvance=false;
            yield return PlayWait.Frames(8);
            var a=Object.FindAnyObjectByType<Monastery>();
            var u=a.Mission.Player.GetComponentInChildren<UlfrPose>();
            var e=a.Eydis.GetComponentInChildren<UlfrPose>();
            Assert.IsTrue(a.BeachSeat.activeInHierarchy);
            Assert.IsFalse(a.Camp.transform.Find("Flame").gameObject.activeInHierarchy);
            Assert.IsFalse(u.enabled || e.enabled);

            Runner.AutoAdvance=true;
            yield return PlayWait.Until(()=>Runner.LastLineId=="ch02_0436",900);
            Assert.AreEqual("ch02_0436",Runner.LastLineId);
            Runner.AutoAdvance=false;
            var ulfr=u.GetComponent<Animator>();
            var eydis=e.GetComponent<Animator>();
            float HeadGap()=>Vector3.Distance(ulfr.GetBoneTransform(HumanBodyBones.Head).position,eydis.GetBoneTransform(HumanBodyBones.Head).position);
            float first=HeadGap();
            yield return PlayWait.Frames(120);
            Assert.That(HeadGap(),Is.InRange(.26f,first-.12f));
            Assert.Greater(Vector3.Distance(ulfr.GetBoneTransform(HumanBodyBones.RightFoot).position,
                eydis.GetBoneTransform(HumanBodyBones.LeftFoot).position),.22f);
            Runner.AutoAdvance=true;
            for(int i=0;i<600 && Runner.WaitingBeat==null;i++)
            {
                Runner.Timeline.Advance(1);
                yield return null;
            }
            Assert.AreEqual("ch02_sail_home",Runner.WaitingBeat,Runner.CurrentSequence+" "+Runner.LastLineId+" "+Runner.Timeline.CutsceneId);
            Assert.IsFalse(a.BeachSeat.activeSelf);
            Assert.IsTrue(u.enabled && e.enabled);
            Assert.IsTrue(a.Lens.GetComponents<Behaviour>().Single(b=>b.GetType().Name=="CinemachineBrain").enabled);
        }

        [UnityTest]
        public IEnumerator WatchFireAtTheCampCheckpoint()
        {
            yield return Enter("dlg_ch02_camp",SessionFlow.MonasteryLevel);
            Runner.AutoAdvance=false;
            yield return PlayWait.Frames(6);
            var a=Object.FindAnyObjectByType<Monastery>();
            Assert.IsTrue(a.Camp.activeInHierarchy);
            Assert.IsFalse(a.Ship.gameObject.activeInHierarchy);
            Assert.AreEqual(2,a.Camp.transform.Cast<Transform>().Count(t=>t.name=="Pavilion"));
            Assert.AreEqual(12,GameObject.Find("Churchyard").transform.childCount);
            Assert.IsTrue(a.Camp.transform.Find("Flame").GetComponent<ParticleSystemRenderer>().sharedMaterial.GetTexture("_Noise"));
            Assert.IsTrue(a.Camp.transform.Find("Peat smoke").GetComponent<ParticleSystem>().isPlaying);
            Assert.IsFalse(a.Mission.Player.GetComponentInChildren<WeaponSwing>().enabled);
        }

        [UnityTest]
        public IEnumerator RowersKeepTheirGrip()
        {
            yield return Enter("dlg_ch02_start",SessionFlow.MonasteryLevel);
            Runner.AutoAdvance=false;
            var a=Object.FindAnyObjectByType<Monastery>();
            Assert.AreEqual(4,a.Oars.Length);
            yield return PlayWait.Frames(5);
            Assert.IsTrue(a.Ship.gameObject.activeInHierarchy);
            CheckSea(a.Water,"open_sea");
            if(!string.IsNullOrEmpty(System.Environment.GetEnvironmentVariable("WOLF_COURT_SHOTS")))
            {
                var camera=Camera.main;
                var original=camera.transform.position;
                try
                {
                    float distance=Vector3.Distance(original,a.Ship.position);
                    camera.transform.position-=camera.transform.forward*(distance*.15f)+camera.transform.right*(distance*.21f);
                    CaptureView("SeaWolfTitle",2560,1440);
                }
                finally {camera.transform.position=original;}
            }
            Assert.IsFalse(a.BeachSeat.transform.parent.Find("Beached Sea-Wolf").gameObject.activeSelf);
            Assert.IsNotNull(GameObject.Find("East archive"));

            var wash=new MaterialPropertyBlock();
            a.Water.GetPropertyBlock(wash);
            Assert.AreEqual(4,wash.GetVectorArray("_Blades").Length);
            Assert.AreEqual(1f,wash.GetVector("_Longship").z);
            float worst=0;
            for(int frame=0;frame<175;frame++)
            {
                yield return null;
                for(int i=0;i<a.Oars.Length;i++)
                {
                    var oar=a.Oars[i];
                    var rig=a.Rowers[i].GetComponent<Animator>();
                    var grip=oar.TransformPoint(-.84f,.04f,0);
                    var span=oar.right*.135f;
                    worst=Mathf.Max(worst,Vector3.Distance(rig.GetBoneTransform(HumanBodyBones.LeftHand).position,grip+span),
                        Vector3.Distance(rig.GetBoneTransform(HumanBodyBones.RightHand).position,grip-span));
                }
            }
            a.Water.GetPropertyBlock(wash);
            Assert.IsTrue(wash.GetVectorArray("_Blades").All(blade=>blade.z>0));
            Assert.Less(worst,.15f);
        }

        [UnityTest]
        public IEnumerator LiftLatchBeforeOpeningPen()
        {
            yield return Enter("dlg_ch03_free_wool",SessionFlow.SpringLevel);
            var story=Object.FindAnyObjectByType<SpringStory>();
            yield return PlayWait.Until(()=>story.Watch.Running,240);
            Director.Warp(new Vector3(30.7f,.08f,-27.1f),Quaternion.identity);
            yield return PlayWait.Frames(5);
            var pad=InputSystem.AddDevice<Gamepad>();
            try
            {
                InputSystem.QueueStateEvent(pad,new GamepadState(GamepadButton.West));
                yield return PlayWait.Frames(36);
                Assert.That(story.LiftBar.localEulerAngles.z,Is.InRange(16f,43f));
                Assert.Less(Quaternion.Angle(story.Gate.localRotation,Quaternion.identity),1);
                InputSystem.QueueStateEvent(pad,new GamepadState());
                yield return PlayWait.Frames(5);
                Assert.Less(Quaternion.Angle(story.LiftBar.localRotation,Quaternion.identity),1);
                Assert.IsTrue(story.Collar.activeSelf);
                InputSystem.QueueStateEvent(pad,new GamepadState(GamepadButton.West));
                yield return PlayWait.Frames(79);
                Assert.Greater(Vector3.Distance(story.Gate.position,story.Cenwulf.position),2.4f);
                yield return PlayWait.Frames(35);
                Assert.IsFalse(story.Collar.activeSelf);
                Assert.Greater(Quaternion.Angle(story.Gate.localRotation,Quaternion.identity),100);
                Assert.IsNotNull(story.Gate.Find("PenGate"));
                Assert.IsNotNull(story.Gate.parent.Find("PenStakes"));
                var road=GameObject.Find("Quay road").GetComponent<MeshRenderer>();
                Assert.IsTrue(road.sharedMaterial.IsKeywordEnabled("MEADOW"));
                Assert.IsTrue(road.sharedMaterial.shader.isSupported);
                Assert.IsNull(road.GetComponent<Collider>());
                Assert.AreEqual(4,story.Watch.HideSpots.Length);
                foreach(var spot in story.Watch.HideSpots)
                {
                    var stack=spot.transform.parent;
                    Assert.AreEqual(6,stack.GetComponentsInChildren<Collider>().Count(c=>c.name=="Log" && c.enabled));
                    Assert.AreEqual("OakRings",stack.Find("CoverOak").GetComponent<Renderer>().sharedMaterials[2].name);
                }
                Assert.Greater(story.Gate.parent.Find("PenAwning").GetComponent<Renderer>().bounds.min.y,2);
            }
            finally { InputSystem.RemoveDevice(pad); }
        }

        [UnityTest]
        public IEnumerator SpringMapKeepsDepartureSelectedUntilAnotherTaskIsChosen()
        {
            yield return Enter("dlg_ch03_spring",SessionFlow.SpringLevel);
            yield return PlayWait.Frames(30);
            StringAssert.Contains("Jorvik",Director.Current.Objective);
            var pad=InputSystem.AddDevice<Gamepad>();
            IEnumerator Tap(GamepadButton button)
            {
                InputSystem.QueueStateEvent(pad,new GamepadState(button));
                yield return PlayWait.Frames(3);
                InputSystem.QueueStateEvent(pad,new GamepadState());
                yield return PlayWait.Frames(3);
            }
            try
            {
                yield return Tap(GamepadButton.Select);
                Assert.AreEqual(GameMode.Menu,Services.Get<GameModeService>().Current);
                yield return Tap(GamepadButton.South);
                StringAssert.Contains("Jorvik",Director.Current.Objective);
                yield return Tap(GamepadButton.Select);
                yield return Tap(GamepadButton.DpadDown);
                yield return Tap(GamepadButton.DpadDown);
                yield return Tap(GamepadButton.South);
                Assert.AreEqual(GameMode.Explore,Services.Get<GameModeService>().Current);
                StringAssert.Contains("glint",Director.Current.Objective);
                Assert.IsNotNull(Resources.Load<Texture2D>("SpringAtlas"));
                var roads=Object.FindAnyObjectByType<WinterRoads>();
                yield return Tap(GamepadButton.Select);
                Assert.AreEqual(GameMode.Menu,Services.Get<GameModeService>().Current);
                var scale=Mathf.Min(Screen.width/1100f,Screen.height/780f);
                roads.ClickMap(new Vector2(Screen.width*.5f,Screen.height*.5f)+new Vector2(262-550,390-120)*scale);
                yield return PlayWait.Frames(3);
                Assert.AreEqual(GameMode.Explore,Services.Get<GameModeService>().Current);
                StringAssert.Contains("Waypoint",Director.Current.Objective);
                Assert.AreEqual(1,Time.timeScale);
                yield return Tap(GamepadButton.Select);
                InputSystem.QueueStateEvent(pad,new GamepadState { rightStick=Vector2.right });
                yield return PlayWait.Frames(8);
                InputSystem.QueueStateEvent(pad,new GamepadState());
                yield return Tap(GamepadButton.South);
                StringAssert.Contains("Waypoint",Director.Current.Objective);
                yield return Tap(GamepadButton.Select);
                yield return Tap(GamepadButton.South);
                StringAssert.Contains("glint",Director.Current.Objective);
                Director.Warp(new Vector3(48.55f,.14f,-34),Quaternion.identity);
                yield return PlayWait.Frames(5);
                StringAssert.Contains("Search the landing",Director.Current.Objective);
                yield return Tap(GamepadButton.West);
                Assert.IsTrue(Services.Get<StoryService>().State.Flag("winter_ring_found").Truthy);
                Assert.IsFalse(roads.SpringLanding.gameObject.activeSelf);
                Assert.IsFalse(roads.SpringLanding.Find("SilverKnot").gameObject.activeInHierarchy);
                var quay=roads.SpringLanding.parent;
                Assert.IsTrue(quay.Find("Mooring").gameObject.activeInHierarchy);
                Assert.AreEqual(.065f,quay.Find("QuayDeck").GetComponent<BoxCollider>().bounds.max.y,.001f);

                // The pin is two metres away but on the far side of the palisade.
                Director.Warp(new Vector3(12,.1f,-13),Quaternion.identity);
                yield return PlayWait.Frames(5);
                yield return Tap(GamepadButton.Select);
                roads.ClickMap(new Vector2(Screen.width*.5f,Screen.height*.5f)+new Vector2(322-550,390-450)*scale);
                yield return PlayWait.Frames(3);
                StringAssert.Contains("Waypoint",Director.Current.Objective);
                Director.Warp(new Vector3(12,.1f,-15),Quaternion.identity);
                yield return PlayWait.Frames(5);
                StringAssert.DoesNotContain("Waypoint",Director.Current.Objective);

                yield return Tap(GamepadButton.Select);
                roads.HoverMap(new Vector2(Screen.width*.5f,Screen.height*.5f)+new Vector2(750-550,390-310)*scale);
                Assert.AreEqual(GameMode.Menu,Services.Get<GameModeService>().Current);
                yield return Tap(GamepadButton.South);
                StringAssert.Contains("Eydis at the forge",Director.Current.Objective);
            }
            finally { InputSystem.RemoveDevice(pad); }
        }

        [UnityTest]
        public IEnumerator YuleWinterCheckpoint()
        {
            string saved=null;
            using(Services.Events.Subscribe<CheckpointSaved>((in CheckpointSaved e)=>saved=e.Id))
            {
                yield return Enter("dlg_ch01_winter",SessionFlow.YuleLevel);
                yield return PlayWait.Frames(30);
                Assert.AreEqual("ch01_cp_winter",saved);
                Assert.IsNotNull(Resources.Load<Texture2D>("WinterAtlas"));
            }
        }

        [UnityTest]
        public IEnumerator TheMontageLeavesForTheSteading()
        {
            yield return Enter("dlg_pro_montage_871");
            yield return PlayWait.Until(() => SceneManager.GetActiveScene().name == SessionFlow.TrainingLevel, 600);
            Assert.AreEqual(SessionFlow.TrainingLevel, SceneManager.GetActiveScene().name);
            yield return null;
            Assert.AreEqual("dlg_pro_montage_871", Runner.CurrentSequence);
        }
    }
}
