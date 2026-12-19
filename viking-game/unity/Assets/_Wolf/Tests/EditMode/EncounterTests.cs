using NUnit.Framework;
using Wolf.AI;
using Wolf.Combat;

namespace Wolf.Tests
{
    public class EncounterTests
    {
        [TestCase(Difficulty.Skald, 3, 2)] [TestCase(Difficulty.Skald, 1, 1)]
        [TestCase(Difficulty.Warrior, 3, 3)]
        [TestCase(Difficulty.Berserker, 3, 4)] [TestCase(Difficulty.Valhalla, 1, 2)]
        [TestCase(Difficulty.Valhalla, 0, 0)]
        public void WaveSizeByDifficulty(Difficulty d, int listed, int expected) =>
            Assert.AreEqual(expected, EncounterRules.WaveSize(listed, d));

        [Test]
        public void SkaldDropsTheLastNonLeader()
        {
            var roster = EncounterRules.WaveRoster(new[] { false, false, true }, Difficulty.Skald);
            CollectionAssert.AreEqual(new[] { 0, 2 }, roster);
        }

        [Test]
        public void SkaldKeepsALoneLeader()
        {
            CollectionAssert.AreEqual(new[] { 0 }, EncounterRules.WaveRoster(new[] { true }, Difficulty.Skald));
        }

        [Test]
        public void BerserkerAddsTheFirstNonLeader()
        {
            var roster = EncounterRules.WaveRoster(new[] { true, false, false }, Difficulty.Berserker);
            CollectionAssert.AreEqual(new[] { 0, 1, 2, 1 }, roster);
        }

        [Test]
        public void WarriorSpawnsAsListed()
        {
            CollectionAssert.AreEqual(new[] { 0, 1 }, EncounterRules.WaveRoster(new[] { false, true }, Difficulty.Warrior));
        }

        [TestCase(4, 1, false, false)] [TestCase(4, 2, false, true)] [TestCase(5, 2, false, false)]
        [TestCase(5, 1, true, true)] [TestCase(0, 0, true, false)] [TestCase(1, 0, false, false)]
        public void MoraleBreaksAtHalfDeadOrTheLeader(int size, int dead, bool leaderDead, bool broken) =>
            Assert.AreEqual(broken, EncounterRules.MoraleBroken(size, dead, leaderDead));

        [TestCase(true, 0f, 0.99f, 0.1f, MoraleChoice.Fight)]
        [TestCase(false, 0.5f, 0.3f, 1f, MoraleChoice.Fight)]
        [TestCase(false, 0.5f, 0.7f, 0.4f, MoraleChoice.Surrender)]
        [TestCase(false, 0.5f, 0.7f, 0.9f, MoraleChoice.Flee)]
        [TestCase(false, 0f, 0f, 1f, MoraleChoice.Flee)]
        public void BrokenGroupChoice(bool leader, float threshold, float roll, float health, MoraleChoice expected) =>
            Assert.AreEqual(expected, EncounterRules.Decide(leader, threshold, roll, health));
    }
}
