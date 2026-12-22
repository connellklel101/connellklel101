using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Wolf.Combat;
using Wolf.Core;
using Wolf.Save;
using Wolf.Session;
using Wolf.Story;
using Wolf.Story.Unity;
using Wolf.World;

namespace Wolf.Tests
{
    /// <summary>
    /// New Game to the last chapter there is, in one sitting: every level hands over to the next with what was chosen
    /// before. Films are run through quickly and fights are given to the player; what each asks of the hands is tested in HaldwickTests.
    /// </summary>
    public sealed class WholeStoryTests
    {
        static readonly FieldInfo Shown = typeof(DialogueRunner).GetField("_shown", BindingFlags.NonPublic | BindingFlags.Instance);
        const string Last = "ch12_roam";   // the last chapter's free roam; move it on with the story
        string _root;
        SaveService _was;

        [SetUp]
        public void SetUp()
        {
            Time.captureDeltaTime = PlayWait.Frame;
            Services.TryGet(out _was);
            _root = Path.Combine(Path.GetTempPath(), "wolf-story-" + System.Guid.NewGuid().ToString("N"));
            Services.Register(new SaveService(_root));
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            var empty = SceneManager.CreateScene("Empty_" + System.Guid.NewGuid().ToString("N"));
            SceneManager.SetActiveScene(empty);
            for (int i = SceneManager.sceneCount - 1; i >= 0; i--)
            {
                var s = SceneManager.GetSceneAt(i);
                if (s != empty) yield return SceneManager.UnloadSceneAsync(s);
            }
            Services.Get<GameModeService>().Reset(GameMode.Explore);
            if (_was != null) Services.Register(_was);
            if (Directory.Exists(_root)) Directory.Delete(_root, true);
            Time.captureDeltaTime = 0;
        }

        /// <summary>One sitting answers from the top of each list, the other from the bottom. A question that comes back gets the next answer.</summary>
        [UnityTest, Timeout(900000)]
        public IEnumerator FromTheFirstNightToTheThaw([Values(false, true)] bool fromTheBottom)
        {
            SessionFlow.NewGame(Difficulty.Warrior);
            var story = Services.Get<StoryService>();
            var asked = new Dictionary<string, int>();
            var levels = new List<string>();
            var path = new List<string>();
            DialogueRunner r = null;
            MissionDirector m = null;
            string last = null;
            int still = 0;
            for (int n = 0; n < 90000; n++)
            {
                yield return null;
                if (SessionFlow.Loading) { still = 0; continue; }
                if (!r)
                {
                    r = Object.FindAnyObjectByType<DialogueRunner>();
                    if (!r) continue;
                    r.AutoAdvance = true; r.MinLineSeconds = .01f; r.ReadingWpm = 1e6f;
                    m = Object.FindAnyObjectByType<MissionDirector>();
                }
                string scene = SceneManager.GetActiveScene().name;
                if (levels.LastOrDefault() != scene) levels.Add(scene);
                if (scene == SessionFlow.TitleScene || !r.Running) break;
                var o = m ? m.Current : null;
                string now = r.CurrentSequence + "/" + r.LastLineId + "/" + (o ? o.BeatId + o.Progress : r.WaitingBeat) + "/" + (r.Timeline ? r.Timeline.CutsceneId + r.Timeline.ShotIndex : "");
                if (path.LastOrDefault() != r.CurrentSequence) { path.Add(r.CurrentSequence); Debug.Log("[Whole] " + scene + " " + r.CurrentSequence); }
                still = now == last ? still + 1 : 0;
                last = now;
                Assert.Less(still, 1800, "stuck in " + scene + " at " + now + (o ? " (" + o.Objective + ")" : ""));
                if (r.Timeline && r.Timeline.Playing) { r.Timeline.Advance(3); continue; }
                if (r.WaitingChoice)
                {
                    var answers = ((List<ChoiceView>)Shown.GetValue(r)).Select((c, i) => (c.Locked, i)).Where(c => !c.Locked).Select(c => c.i).ToArray();
                    string key = r.CurrentSequence + "/" + r.LastLineId;
                    asked.TryGetValue(key, out int times);
                    asked[key] = times + 1;
                    Assert.Less(times, 60, "the same question again and again: " + key);
                    int pick = times % answers.Length;
                    r.Choose(answers[fromTheBottom ? answers.Length - 1 - pick : pick]);
                    continue;
                }
                if (o && o.BeatId == Last) break;
                if (!o || still % 12 != 6) continue;
                if (o.Play is IObjectivePlay play) m.FinishObjective(play, Outcome(r, o.BeatId, asked, fromTheBottom));
                else if (o.Zone) m.Warp(o.Zone.transform.position - Vector3.up * .5f, Quaternion.identity);
                else
                {
                    var next = o.Targets.FirstOrDefault(t => t && t.Usable(story.State));
                    if (next) next.Activate();
                }
            }
            Debug.Log("[Whole] " + string.Join(" ", story.State.Flags.Keys.OrderBy(k => k)));
            Debug.Log("[Whole] " + path.Count + " sequences, " + asked.Count + " questions, through " + string.Join(", ", levels));
            Assert.AreEqual(Last, m && m.Current ? m.Current.BeatId : null, "ended in " + levels.LastOrDefault() + " at " + last);
        }

        /// <summary>The next way this encounter can go: won first in one sitting, lost first in the other.</summary>
        static string Outcome(DialogueRunner r, string id, Dictionary<string, int> asked, bool fromTheBottom)
        {
            var found = r.Program.Sequences.SelectMany(q => All(q.Body)).OfType<EncounterStatement>().FirstOrDefault(e => e.Id == id);
            if (found == null || found.Results.Count == 0) return "win";
            asked.TryGetValue(id, out int times);
            asked[id] = times + 1;
            Assert.Less(times, 60, "the same encounter again and again: " + id);
            int n = found.Results.Count, pick = times % n;
            return found.Results[fromTheBottom ? n - 1 - pick : pick].Label;
        }

        static IEnumerable<SagaStatement> All(IEnumerable<SagaStatement> body) => body.SelectMany(x => new[] { x }.Concat(x.Blocks().SelectMany(All)));
    }
}
