using System.Linq;
using NUnit.Framework;
using Wolf.Story;
using Wolf.Story.Bot;

namespace Wolf.Tests
{
    public class BotWalkerTests
    {
        const string Branchy =
            "=== start\n" +
            "choice:\n" +
            "    -> \"Left\" { set went_left } #ln:b_left\n" +
            "        goto left\n" +
            "    -> \"Right\" #ln:b_right\n" +
            "        goto right\n" +
            "    -> \"Rich\" requires silver >= 999 \"no\" #ln:b_rich\n" +
            "goto left\n" +
            "=== left\n" +
            "encounter combat enc_l:\n" +
            "    win:\n" +
            "        { set won }\n" +
            "    lose:\n" +
            "        { set lost }\n" +
            "end act1\n" +
            "=== right\n" +
            "end act1\n";

        static SagaProgram Program(string text) => SagaProgram.FromTexts(text, "bot.saga");

        [Test]
        public void SameSeedSameReport()
        {
            var a = RandomWalker.RunMany(Program(Branchy), "start", 50, 42);
            var b = RandomWalker.RunMany(Program(Branchy), "start", 50, 42);
            Assert.AreEqual(a.OptionsTaken.OrderBy(k => k.Key), b.OptionsTaken.OrderBy(k => k.Key));
            Assert.AreEqual(a.ResultsTaken.OrderBy(k => k.Key), b.ResultsTaken.OrderBy(k => k.Key));
        }

        [Test]
        public void XorShiftIsDeterministicAndInRange()
        {
            var a = new XorShiftRandom(7);
            var b = new XorShiftRandom(7);
            for (int i = 0; i < 100; i++)
            {
                int x = a.Next(6);
                Assert.AreEqual(x, b.Next(6));
                Assert.That(x, Is.InRange(0, 5));
            }
        }

        [Test]
        public void CoversAHealthyProgram()
        {
            var r = RandomWalker.RunMany(Program(Branchy), "start", 100, 1);
            Assert.AreEqual(100, r.Runs);
            Assert.AreEqual(100, r.CleanEnds);
            Assert.IsEmpty(r.DeadEnds);
            Assert.AreEqual(0, r.CappedRuns);
            Assert.AreEqual(3, r.SequencesEntered.Count);
            Assert.IsFalse(r.OptionsTaken.ContainsKey("b_rich"), "a locked option is never taken");
            Assert.IsTrue(r.OptionsTaken.ContainsKey("b_left") && r.OptionsTaken.ContainsKey("b_right"));
            Assert.IsTrue(r.ResultsTaken.ContainsKey("enc_l:win") && r.ResultsTaken.ContainsKey("enc_l:lose"));
            Assert.IsTrue(r.FlagsSet.SetEquals(new[] { "went_left", "won", "lost" }));
        }

        [Test]
        public void FindsDeadEndsInABrokenProgram()
        {
            const string broken =
                "=== start\n" +
                "choice:\n" +
                "    -> \"A\" #ln:x_a\n" +
                "        goto missing_place\n" +
                "    -> \"B\" #ln:x_b\n" +
                "        goto stub\n" +
                "goto stub\n" +
                "=== stub\n" +
                "player: Nothing after this. #ln:x_c\n";
            var r = RandomWalker.RunMany(Program(broken), "start", 40, 3);
            Assert.AreEqual(0, r.CleanEnds);
            Assert.IsTrue(r.DeadEnds.Keys.Any(k => k.Contains("unknown sequence missing_place")));
            Assert.IsTrue(r.DeadEnds.Keys.Any(k => k.Contains("stub falls off its end")));
        }

        [Test]
        public void CountsCappedRuns()
        {
            var r = RandomWalker.RunMany(Program("=== start\nplayer: again #ln:z\ngoto start\n"), "start", 3, 1, stepCap: 100);
            Assert.AreEqual(3, r.CappedRuns);
            Assert.IsEmpty(r.DeadEnds);
        }
    
        [Test]
        public void ExternalTargetIsAWarningAndACleanExit()
        {
            var p = Program("=== start\nplayer: Off to the next chapter. #ln:e1\ngoto later_chapter\n");
            Assert.IsFalse(SagaValidator.Validate(p).Ok);
            p.AddExternal("# not written yet\nlater_chapter   # ch02\n");
            var v = SagaValidator.Validate(p);
            Assert.IsTrue(v.Ok);
            StringAssert.Contains("external sequence later_chapter", v.Warnings.Single().Message);
            var r = RandomWalker.RunMany(p, "start", 5, 1);
            Assert.IsEmpty(r.DeadEnds);
            Assert.AreEqual(5, r.CleanEnds);
            Assert.AreEqual(5, r.Exits["later_chapter"]);
        }

        [Test]
        public void CappedRunsFailTheCheck()
        {
            var r = RandomWalker.RunMany(Program("=== a\nbob: hi #ln:x1\ngoto a\n"), "a", 3, 1, stepCap: 100);
            Assert.AreEqual(3, r.CappedRuns);
            Assert.IsTrue(r.Failed);
            Assert.IsFalse(RandomWalker.RunMany(Program(Branchy), "start", 10, 1).Failed);
        }

        [Test]
        public void AReturnWithNoCallerIsADeadEnd()
        {
            var r = RandomWalker.RunMany(Program("=== a\nbob: hi #ln:x1\nreturn\n"), "a", 10, 1);
            Assert.AreEqual(0, r.CleanEnds);
            Assert.AreEqual(10, r.DeadEnds["return with no caller in a (the story stops)"]);
            var called = RandomWalker.RunMany(Program("=== a\ncall b\nend act1\n=== b\nbob: hi #ln:x1\nreturn\n"), "a", 5, 1);
            Assert.AreEqual(5, called.CleanEnds);
            Assert.IsEmpty(called.DeadEnds);
        }
}
}
