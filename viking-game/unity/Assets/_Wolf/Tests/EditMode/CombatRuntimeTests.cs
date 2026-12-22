using NUnit.Framework;
using Wolf.Core;

namespace Wolf.Tests
{
    /// <summary>The pure part of the combat runtime: hit-stop timing and merging (tech 5.3). No Unity objects.</summary>
    public class CombatRuntimeTests
    {
        const float Frame = 1f / 60f;

        [Test]
        public void LightImpactOnlyStopsLocally()
        {
            var s = new HitStopService();
            float local = s.Request(0.35f);
            s.Tick(Frame);
            Assert.IsFalse(s.Stopped);
            Assert.That(local, Is.InRange(HitStopService.LocalMin, HitStopService.LocalMax));
        }

        [Test]
        public void ImpactAccentFadesAfterHeavyContactAndResets()
        {
            var stop=new HitStopService();
            stop.Request(.35f);
            stop.Tick(Frame);
            Assert.Zero(stop.Impact);
            stop.Request(1);
            stop.Tick(Frame);
            Assert.AreEqual(1f,stop.Impact);
            stop.Tick(.05f);
            Assert.AreEqual(1f,stop.Impact);
            stop.Tick(.06f);
            Assert.That(stop.Impact,Is.InRange(.01f,.99f));
            stop.Tick(.16f);
            Assert.Zero(stop.Impact);
            stop.Request(.8f);
            stop.Tick(Frame);
            stop.Cancel();
            Assert.Zero(stop.Impact);
        }

        [Test]
        public void HeavyImpactStopsTheWorldFor50To80Ms()
        {
            var s = new HitStopService();
            s.Request(0.7f);
            s.Tick(Frame);
            Assert.IsTrue(s.Stopped);
            Assert.AreEqual(0.05f, s.SecondsLeft, 1e-4f);

            var t = new HitStopService();
            t.Request(1f);
            t.Tick(Frame);
            Assert.AreEqual(0.08f, t.SecondsLeft, 1e-4f);
        }

        [Test]
        public void SameFrameRequestsMergeLongestWins()
        {
            var s = new HitStopService();
            s.Request(1f);
            s.Request(0.7f);
            s.Request(0.2f);
            s.Tick(Frame);
            Assert.AreEqual(0.08f, s.SecondsLeft, 1e-4f);
        }

        [Test]
        public void StopRunsOutOnUnscaledTime()
        {
            var s = new HitStopService();
            s.Request(0.8f);
            s.Tick(Frame);
            float total = 0f;
            while (s.Stopped && total < 1f) { s.Tick(0.01f); total += 0.01f; }
            Assert.IsFalse(s.Stopped);
            Assert.That(total, Is.InRange(0.05f, 0.09f));
        }

        [Test]
        public void ShorterLaterRequestDoesNotCutARunningStop()
        {
            var s = new HitStopService();
            s.Request(1f);
            s.Tick(Frame);
            s.Request(0.7f);
            s.Tick(0.01f);
            Assert.AreEqual(0.07f, s.SecondsLeft, 1e-4f); // 0.08 - 0.01, not reset to 0.05
        }

        [Test]
        public void StrengthIsClampedAndCancelClears()
        {
            var s = new HitStopService();
            Assert.AreEqual(HitStopService.LocalMax, s.Request(5f), 1e-5f);
            Assert.AreEqual(HitStopService.LocalMin, s.Request(-1f), 1e-5f);
            s.Tick(Frame);
            Assert.IsTrue(s.Stopped);
            s.Cancel();
            Assert.IsFalse(s.Stopped);
        }
    }
}
