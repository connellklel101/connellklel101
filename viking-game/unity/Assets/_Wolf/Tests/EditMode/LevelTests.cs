using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Wolf.Story;
using Wolf.World;

namespace Wolf.Tests
{
    public sealed class InteractionRulesTests
    {
        [Test]
        public void NearerAndMoreAheadScoresHigher()
        {
            Assert.Greater(InteractionRules.Score(1f, 1f, 2.2f), InteractionRules.Score(2f, 1f, 2.2f));
            Assert.Greater(InteractionRules.Score(1.5f, 1f, 2.2f), InteractionRules.Score(1.5f, 0.6f, 2.2f));
        }

        [TestCase(2.3f, 1f)]  // out of reach
        [TestCase(1.5f, 0.2f)] // outside the cone
        [TestCase(1.5f, -1f)]  // behind
        public void OutOfReachOrConeIsNothing(float distance, float dot) => Assert.Less(InteractionRules.Score(distance, dot, 2.2f), 0f);

        [Test]
        public void RightBesideCountsWhicheverWayYouFace() => Assert.GreaterOrEqual(InteractionRules.Score(0.4f, -1f, 2.2f), 0f);

        [Test]
        public void PickTakesTheBestAndIgnoresMisses()
        {
            Assert.AreEqual(2, InteractionRules.Pick(new[] { 0.2f, -1f, 0.7f, 0.5f }, 4));
            Assert.AreEqual(-1, InteractionRules.Pick(new[] { -1f, -1f }, 2));
            Assert.AreEqual(0, InteractionRules.Pick(new[] { 0.2f, 0.9f }, 1)); // only the first count are looked at
        }
    }

    public sealed class CheckpointRuleTests
    {
        static SagaReport Validate(string text) => SagaValidator.Validate(new SagaProgram(new[] { SagaParser.Parse(text, "t.saga") }));

        [Test]
        public void ACheckpointMayFollowOnlyStaging()
        {
            Assert.IsTrue(Validate("=== s\n[amb: fire]\ncheckpoint s_cp\nplayer: A. #ln:a\nreturn\n").Ok);
            var bad = Validate("=== s\nplayer: A. #ln:a\ncheckpoint s_cp\nreturn\n");
            Assert.IsFalse(bad.Ok);
            StringAssert.Contains("checkpoint s_cp must come before", bad.Errors.Single().Message);
        }

        [Test]
        public void ACheckpointJustBeforeAGotoResumesThere()
        {
            var p = new SagaProgram(new[] { SagaParser.Parse("=== s\nplayer: A. #ln:a\ncheckpoint s_cp\ngoto t\n=== t\nplayer: B. #ln:b\nreturn\n", "t.saga") });
            Assert.IsTrue(SagaValidator.Validate(p).Ok);
            var s = p.Find("s");
            Assert.AreEqual("t", SagaValidator.ResumeOf(s, s.Body.OfType<CommandStatement>().Single(c => c.Word == "checkpoint")));
        }

        [Test]
        public void TheActOneScriptsAreValid()
        {
            const string dir = "Assets/_Wolf/Content/Saga/act1/";
            var p = new SagaProgram(new[] { "prologue.saga", "ch01.saga" }.Select(f => SagaParser.Parse(File.ReadAllText(dir + f), f)));
            p.AddExternal(File.ReadAllText(dir + "external.txt"));
            var report = SagaValidator.Validate(p);
            Assert.IsTrue(report.Ok, string.Join("\n", report.Errors));
        }
    }

    /// <summary>L_haldwick_867 plays every beat and walk-encounter of the Prologue it holds, and stands the player
    /// somewhere for every checkpoint there (read from the scene's YAML: no scene load).</summary>
    public sealed class HaldwickLevelTests
    {
        const string Scene = "Assets/_Wolf/Scenes/Levels/act1/L_haldwick_867.unity";
        const string Saga = "Assets/_Wolf/Content/Saga/act1/prologue.saga";
        static readonly string[] HeldSequences =
            { "dlg_pro_hall", "dlg_pro_night", "dlg_pro_postern", "dlg_pro_attack", "dlg_pro_table" };

        static string SceneText()
        {
            Assert.IsTrue(File.Exists(Scene), Scene + " is missing: run Wolf/Levels/Build Haldwick 867");
            return File.ReadAllText(Scene);
        }

        [Test]
        public void EveryBeatAndStealthEncounterHasAnObjective()
        {
            var scene = SceneText();
            var ids = Regex.Matches(File.ReadAllText(Saga), @"^\s*(?:beat (\S+)|encounter stealth (\S+))", RegexOptions.Multiline)
                .Cast<Match>().Select(m => m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value).ToList();
            Assert.That(ids, Has.Count.GreaterThanOrEqualTo(5));
            foreach (var id in ids) StringAssert.Contains("BeatId: " + id + "\n", scene.Replace("\r", ""), "no objective for " + id);
        }

        [Test]
        public void EveryCheckpointedSequenceHasASpawn()
        {
            var scene = SceneText().Replace("\r", "");
            var saga = File.ReadAllText(Saga).Replace("\r", "");
            foreach (var seq in HeldSequences)
            {
                StringAssert.Contains("=== " + seq + "\ncheckpoint ", saga, seq + " has no checkpoint at its top");
                StringAssert.Contains("Sequence: " + seq + "\n", scene, "no spawn for " + seq);
            }
        }
    }
}
