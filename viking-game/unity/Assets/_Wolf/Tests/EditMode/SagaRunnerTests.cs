using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Wolf.Story;

namespace Wolf.Tests
{
    public class SagaRunnerTests
    {
        static SagaRunner Run(string text, string start = "s", StoryState state = null)
        {
            var file = SagaParser.Parse(text, "t.saga");
            Assert.IsEmpty(file.Errors, string.Join("\n", file.Errors));
            var r = new SagaRunner(new SagaProgram(new[] { file }), state ?? new StoryState());
            r.Start(start);
            return r;
        }

        /// <summary>Line and think ids up to the next choice, encounter or end.</summary>
        static List<string> Lines(SagaRunner r, out SagaEvent stop)
        {
            var ids = new List<string>();
            while (true)
            {
                var e = r.Next();
                if (e.Kind == SagaEventKind.Line) ids.Add(e.Line.LineId);
                else if (e.Kind == SagaEventKind.Think) ids.Add(e.Think.LineId);
                else if (e.Kind != SagaEventKind.Stage && e.Kind != SagaEventKind.EffectsApplied && e.Kind != SagaEventKind.Checkpoint
                         && e.Kind != SagaEventKind.Cutscene && e.Kind != SagaEventKind.Beat && e.Kind != SagaEventKind.Quest
                         && e.Kind != SagaEventKind.Chapter)
                {
                    stop = e;
                    return ids;
                }
            }
        }

        [Test]
        public void LinesInOrderThenFinished()
        {
            var r = Run("=== s\n[stage: dusk]\neydis(mood=soft, lang=english): Hello, {playerName}. #ln:a\nthink: Hm. #ln:b voiced\nreturn\n");
            Assert.AreEqual(SagaEventKind.Stage, r.Next().Kind);
            var line = r.Next();
            Assert.AreEqual(SagaEventKind.Line, line.Kind);
            Assert.AreEqual("eydis", line.Line.Speaker);
            Assert.AreEqual("soft", line.Line.Mood);
            Assert.AreEqual("english", line.Line.Lang);
            Assert.AreEqual("s", line.Sequence);
            Assert.IsTrue(r.Next().Think.Voiced);
            Assert.AreEqual(SagaEventKind.Finished, r.Next().Kind);
            Assert.AreEqual(SagaEventKind.Finished, r.Next().Kind);
        }

        [Test]
        public void EffectsAreApplied()
        {
            var state = new StoryState();
            var r = Run("=== s\n{ kin +10; set met }\nquest sq_a active \"Go\"\nreturn\n", state: state);
            var e = r.Next();
            Assert.AreEqual(SagaEventKind.EffectsApplied, e.Kind);
            Assert.AreEqual(2, e.Results.Count);
            Assert.AreEqual(10, state.Faction(Faction.Kin));
            Assert.IsTrue(state.Flag("met").Truthy);
            Assert.AreEqual(SagaEventKind.Quest, r.Next().Kind);
            Assert.AreEqual("Go", state.Quests["sq_a"].Text);
        }

        const string ChoiceText =
            "=== s\n" +
            "choice \"Which?\":\n" +
            "    -> \"Hidden\" if kin > 50 #ln:o_hidden\n" +
            "    -> \"Locked\" requires silver >= 100 \"Too poor\" #ln:o_locked\n" +
            "    -> \"Take\" { set took; silver -5 } #ln:o_take\n" +
            "        player: Taken. #ln:after_take\n" +
            "    -> \"Leave\" #ln:o_leave\n" +
            "player: Then. #ln:then\n" +
            "return\n";

        [Test]
        public void ChoiceHidesLocksAndLogs()
        {
            var state = new StoryState();
            var r = Run(ChoiceText, state: state);
            var e = r.Next();
            Assert.AreEqual(SagaEventKind.Choice, e.Kind);
            Assert.AreEqual("Which?", e.Choice.Prompt);
            Assert.IsFalse(e.Options[0].Visible);
            Assert.IsTrue(e.Options[1].Visible);
            Assert.IsTrue(e.Options[1].Locked);
            Assert.AreEqual("Too poor", e.Options[1].LockReason);
            Assert.IsTrue(e.Options[2].CanChoose);
            Assert.Throws<InvalidOperationException>(() => r.Next());
            Assert.Throws<InvalidOperationException>(() => r.Choose(0));
            Assert.Throws<InvalidOperationException>(() => r.Choose(1));

            var results = r.Choose(2);
            Assert.AreEqual(2, results.Count);
            Assert.IsTrue(state.Flag("took").Truthy);
            Assert.AreEqual(15, state.Silver);
            Assert.AreEqual(1, state.ChoicesLog.Count);
            Assert.AreEqual("s", state.ChoicesLog[0].Sequence);
            Assert.AreEqual("o_take", state.ChoicesLog[0].LineId);
            Assert.AreEqual(2, state.ChoicesLog[0].Option);
            Assert.AreEqual(new[] { "after_take", "then" }, Lines(r, out var stop).ToArray());
            Assert.AreEqual(SagaEventKind.Finished, stop.Kind);
        }

        [Test]
        public void ConditionsChangeWhatIsOffered()
        {
            var state = new StoryState();
            Effects.Parse("kin +60; silver +100").Apply(state);
            var e = Run(ChoiceText, state: state).Next();
            Assert.IsTrue(e.Options.All(o => o.CanChoose));
        }

        [Test]
        public void NoChoosableOptionIsAnError()
        {
            var r = Run("=== s\nchoice:\n    -> \"A\" if kin > 50 #ln:a\nreturn\n");
            var e = r.Next();
            Assert.AreEqual(SagaEventKind.Error, e.Kind);
            StringAssert.Contains("can be chosen", e.Message);
            Assert.AreEqual(SagaEventKind.Finished, r.Next().Kind);
        }

        [TestCase(20, "hi")]
        [TestCase(5, "mid")]
        [TestCase(-20, "lo")]
        public void IfElifElse(int kin, string expected)
        {
            var state = new StoryState();
            Effects.Parse("kin " + (kin >= 0 ? "+" : "") + kin).Apply(state);
            var r = Run("=== s\nif kin >= 10:\n    player: Hi. #ln:hi\nelif kin > -10:\n    player: Mid. #ln:mid\nelse:\n    player: Lo. #ln:lo\nplayer: End. #ln:end\nreturn\n", state: state);
            Assert.AreEqual(new[] { expected, "end" }, Lines(r, out _).ToArray());
        }

        [Test]
        public void CallReturnsAndGotoReplaces()
        {
            var r = Run(
                "=== s\nplayer: 1 #ln:l1\ncall sub\nplayer: 3 #ln:l3\ngoto other\n" +
                "=== sub\nif true:\n    player: 2 #ln:l2\n    return\nplayer: never #ln:never\nreturn\n" +
                "=== other\nplayer: 4 #ln:l4\nreturn\n");
            var entered = new List<string>();
            r.SequenceEntered += entered.Add;
            Assert.AreEqual(new[] { "l1", "l2", "l3", "l4" }, Lines(r, out var stop).ToArray());
            Assert.AreEqual(SagaEventKind.Finished, stop.Kind);
            Assert.AreEqual(new[] { "sub", "other" }, entered.ToArray());
        }

        [Test]
        public void GotoInsideACalledSequenceDropsOnlyThatSequence()
        {
            var r = Run("=== s\ncall a\nplayer: back #ln:back\nreturn\n=== a\ngoto b\n=== b\nplayer: in b #ln:inb\nreturn\n");
            Assert.AreEqual(new[] { "inb", "back" }, Lines(r, out _).ToArray());
        }

        [TestCase("win", "won")]
        [TestCase("lose", "lost")]
        public void EncounterResultBranches(string result, string expected)
        {
            var r = Run("=== s\nencounter holmgang enc_a mode=duel:\n    win:\n        player: W #ln:won\n    lose:\n        player: L #ln:lost\nplayer: After #ln:after\nreturn\n");
            var e = r.Next();
            Assert.AreEqual(SagaEventKind.Encounter, e.Kind);
            Assert.AreEqual("enc_a", e.Encounter.Id);
            Assert.AreEqual("duel", e.Encounter.Config["mode"]);
            Assert.Throws<ArgumentException>(() => r.Resolve("draw"));
            r.Resolve(result);
            Assert.AreEqual(new[] { expected, "after" }, Lines(r, out _).ToArray());
        }

        [Test]
        public void HubAndEndStopTheRun()
        {
            var r = Run("=== s\nchapter ch1 \"One\" place=p year=870\nhub steading state=yule\n=== t\nend act1\n");
            Assert.AreEqual(SagaEventKind.Chapter, r.Next().Kind);
            var hub = r.Next();
            Assert.AreEqual(SagaEventKind.Hub, hub.Kind);
            Assert.AreEqual("yule", hub.Command.Arg("state"));
            Assert.AreEqual(SagaEventKind.Finished, r.Next().Kind);
            r.Start("t");
            Assert.AreEqual(SagaEventKind.End, r.Next().Kind);
            Assert.AreEqual(SagaEventKind.Finished, r.Next().Kind);
        }

        [Test]
        public void StepCapStopsAnEndlessLoop()
        {
            var r = Run("=== s\n{ silver +1 }\ngoto t\n=== t\ngoto s\n");
            r.StepCap = 50;
            SagaEvent e;
            int guard = 0;
            do e = r.Next(); while (e.Kind == SagaEventKind.EffectsApplied && ++guard < 1000);
            Assert.AreEqual(SagaEventKind.Error, e.Kind);
            Assert.IsTrue(r.HitCap);
            StringAssert.Contains("step cap", e.Message);
        }

        [Test]
        public void MissingTargetsAndFallOffAreErrors()
        {
            Assert.AreEqual(SagaEventKind.Error, Run("=== s\ngoto nowhere\n").Next().Kind);
            var r = Run("=== s\nplayer: x #ln:x\n");
            r.Next();
            StringAssert.Contains("falls off", r.Next().Message);
            var r2 = Run("=== s\nreturn\n", start: "missing");
            StringAssert.Contains("no sequence missing", r2.Next().Message);
        }
    
        [Test]
        public void AReturnWithNoCallerFinishesWithItsSequence()
        {
            var r = Run("=== s\nplayer: x #ln:x\nreturn\n");
            r.Next();
            var e = r.Next();
            Assert.AreEqual(SagaEventKind.Finished, e.Kind);
            Assert.AreEqual("s", e.Sequence, "the host needs the sequence to raise SequenceEnded");
            Assert.AreEqual(SagaRunner.ReturnedToHost, e.Message);
            Assert.IsNull(r.Next().Message);
        }

        [Test]
        public void AnExitCarriesTheSequenceThatLeft()
        {
            var p = SagaProgram.FromTexts("=== s\ngoto later\n", "t.saga");
            p.AddExternal("later\n");
            var r = new SagaRunner(p, new StoryState());
            r.Start("s");
            var e = r.Next();
            Assert.AreEqual(SagaEventKind.Exit, e.Kind);
            Assert.AreEqual("s", e.Sequence);
            Assert.AreEqual("later", e.Message);
        }
}
}
