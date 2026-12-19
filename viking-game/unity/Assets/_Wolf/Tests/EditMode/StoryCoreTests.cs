using System.Linq;
using NUnit.Framework;
using Wolf.Story;

namespace Wolf.Tests
{
    public class StoryCoreTests
    {
        static StoryState Apply(string effects, StoryState s = null)
        {
            s = s ?? new StoryState();
            Effects.Parse(effects).Apply(s);
            return s;
        }

        static bool Test(string cond, StoryState s) => Condition.Parse(cond).Test(s);

        [TestCase(100, Tier.Sworn)] [TestCase(75, Tier.Sworn)] [TestCase(74, Tier.Honoured)]
        [TestCase(40, Tier.Honoured)] [TestCase(39, Tier.Trusted)] [TestCase(10, Tier.Trusted)]
        [TestCase(9, Tier.Neutral)] [TestCase(-9, Tier.Neutral)] [TestCase(-10, Tier.Distrusted)]
        [TestCase(-39, Tier.Distrusted)] [TestCase(-40, Tier.Hostile)] [TestCase(-74, Tier.Hostile)]
        [TestCase(-75, Tier.BloodEnemy)] [TestCase(-100, Tier.BloodEnemy)]
        public void TierBoundaries(int value, Tier tier) => Assert.AreEqual(tier, Factions.TierOf(value));

        [Test]
        public void EffectsClampEveryValue()
        {
            var s = Apply("kin +150; army -150; name +20; oath +9; silver -999; bond.eydis +9; trust.cenwulf +9; trust.wynstan -3; memories +20; hp -500");
            Assert.AreEqual(100, s.Faction(Faction.Kin));
            Assert.AreEqual(-100, s.Faction(Faction.Army));
            Assert.AreEqual(10, s.Name);
            Assert.AreEqual(5, s.Oath);
            Assert.AreEqual(0, s.Silver);
            Assert.AreEqual(5, s.Bonds["bond.eydis"]);
            Assert.AreEqual(3, s.Bonds["trust.cenwulf"]);
            Assert.AreEqual(0, s.Bonds["trust.wynstan"]);
            Assert.AreEqual(12, s.Memories);
            Assert.AreEqual(1, s.Hp);
        }

        [Test]
        public void ResultsReportTheDeltaReallyApplied()
        {
            var s = new StoryState();
            s.FactionValues[(int)Faction.Kin] = 95;
            var r = Effects.Parse("kin +10; oath +1").Apply(s);
            Assert.AreEqual(2, r.Count);
            Assert.AreEqual("kin", r[0].Key);
            Assert.AreEqual(5, r[0].Delta);
            Assert.AreEqual(100, r[0].Now);
            Assert.AreEqual(1, r[1].Now);
        }

        [Test]
        public void FlagsItemsAndJournal()
        {
            var s = Apply("set spared_saxon_boy; set a2_poison_trail = \"steward\"; set a2_ashby_held = 2; " +
                          "give bandage 3; take bandage; give charter; codex sigtrygg; codex sigtrygg; " +
                          "thought \"I know that voice\"; quest sq_thrall active \"Find the thrall\"; " +
                          "playerName Ulfr; playerAge adult; weapon dane_axe; skillpoint +1 \"Hunter's patience\"; skill wolf.fury.1");
            Assert.IsTrue(s.Flag("spared_saxon_boy").Truthy);
            Assert.AreEqual("steward", s.Flag("a2_poison_trail").Text);
            Assert.AreEqual(2, s.Flag("a2_ashby_held").Int);
            Assert.AreEqual(2, s.Items["bandage"]);
            Assert.IsTrue(s.Has("charter"));
            Assert.AreEqual(1, s.Codex.Count);
            Assert.AreEqual("I know that voice", s.Thoughts.Single());
            Assert.AreEqual("active", s.Quests["sq_thrall"].Status);
            Assert.AreEqual("Ulfr", s.PlayerName);
            Assert.AreEqual("adult", s.PlayerAge);
            Assert.AreEqual("dane_axe", s.Weapon);
            Assert.AreEqual(1, s.SkillPoints);
            Assert.IsTrue(s.Skills.Contains("wolf.fury.1"));

            Apply("clear spared_saxon_boy; take charter 5", s);
            Assert.IsFalse(s.Flag("spared_saxon_boy").Truthy);
            Assert.IsFalse(s.Has("charter"));
        }

        [Test]
        public void ConditionsOverTheWholeGrammar()
        {
            var s = Apply("kin +20; crown +12; name +4; weapon dane_axe; set bjarki_dead; set a4_route = \"postern\"; " +
                          "give charter; set a3_task_1; set a3_task_3; set a3_task_4; bond.eydis +2; skill wolf_of_two_bloods");
            s.HubStates["sigtrygg_steading"] = "spring";

            Assert.IsTrue(Test("", s));
            Assert.IsTrue(Test("bjarki_dead", s));
            Assert.IsFalse(Test("!bjarki_dead", s));
            Assert.IsFalse(Test("monks_freed", s));
            Assert.IsTrue(Test("kin >= 10 && (crown >= 10 || has_capstone(wolf_of_two_bloods))", s));
            Assert.IsTrue(Test("tier(crown) >= trusted", s));
            Assert.IsFalse(Test("tier(crown) >= honoured", s));
            Assert.IsTrue(Test("tier(army) == neutral", s));
            Assert.IsTrue(Test("nameband == aldric", s));
            Assert.IsTrue(Test("a4_route == \"postern\"", s));
            Assert.IsTrue(Test("has(charter) && !has(boar_ring)", s));
            Assert.IsTrue(Test("hubstate(sigtrygg_steading) == spring", s));
            Assert.IsTrue(Test("weapon == dane_axe", s));
            Assert.IsTrue(Test("weapon != sword", s));
            Assert.IsTrue(Test("difficulty >= warrior && difficulty < berserker", s));
            Assert.IsTrue(Test("count(a3_task_1, a3_task_2, a3_task_3, a3_task_4, a3_task_5) >= 3", s));
            Assert.IsTrue(Test("bond.eydis == 2 && trust.wynstan == 0", s));
            Assert.IsTrue(Test("name > -3", s));
            Assert.IsTrue(Test("skill(wolf_of_two_bloods)", s));
        }

        [Test]
        public void NameBandEdges()
        {
            var s = new StoryState();
            Assert.AreEqual("between", s.NameBand);
            Apply("name -3", s);
            Assert.AreEqual("ulfr", s.NameBand);
            Apply("name +5", s);
            Assert.AreEqual("between", s.NameBand);
            Apply("name +1", s);
            Assert.AreEqual("aldric", s.NameBand);
        }

        [Test]
        public void FlagsReadAndWrittenAreListed()
        {
            CollectionAssert.AreEquivalent(new[] { "bjarki_dead", "monks_freed", "a3_task_1", "a3_task_2" },
                Condition.Parse("bjarki_dead && !monks_freed && kin > 3 && weapon == sword && count(a3_task_1, a3_task_2) > 0").FlagsRead());
            CollectionAssert.AreEquivalent(new[] { "a", "b" }, Effects.Parse("set a; kin +1; clear b").FlagsWritten());
        }

        [TestCase("kin >=")]
        [TestCase("tier(kin) >= friendly")]
        [TestCase("tier(vikings) > 1")]
        [TestCase("difficulty == hardest")]
        [TestCase("frobnicate(x)")]
        [TestCase("(kin > 1")]
        [TestCase("kin > 1 extra")]
        [TestCase("\"unclosed")]
        public void BadConditionsAreRefused(string text) => Assert.Throws<GrammarException>(() => Condition.Parse(text));

        [TestCase("kin 10")]
        [TestCase("dance +1")]
        [TestCase("set")]
        [TestCase("set f = sometimes")]
        [TestCase("quest sq_x lost")]
        [TestCase("playerAge elder")]
        [TestCase("kin +1 army +1")]
        [TestCase("thought nope")]
        public void BadEffectsAreRefused(string text) => Assert.Throws<GrammarException>(() => Effects.Parse(text));
    }
}
