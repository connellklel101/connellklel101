using NUnit.Framework;
using Wolf.Combat;
using Wolf.Stealth;
using V2 = System.Numerics.Vector2;

namespace Wolf.Tests
{
    /// <summary>Stealth's numbers (tech 5.6; act1 2.5 and 3).</summary>
    public sealed class StealthRulesTests
    {
        [Test]
        public void TheThresholdsAreTheDesignsAndOnlyAlertCatches()
        {
            Assert.AreEqual(Alertness.Calm, StealthRules.Level(0.34f));
            Assert.AreEqual(Alertness.Suspicious, StealthRules.Level(0.35f));
            Assert.AreEqual(Alertness.Searching, StealthRules.Level(0.7f));
            Assert.AreEqual(Alertness.Alert, StealthRules.Level(1f));
        }

        [Test]
        public void DifficultyScalesTheRateTheConesAndTheWatch()
        {
            Assert.AreEqual(0.6f, StealthRules.RateScale(Difficulty.Skald));
            Assert.AreEqual(1f, StealthRules.RateScale(Difficulty.Warrior));
            Assert.AreEqual(1.25f, StealthRules.RateScale(Difficulty.Berserker));
            Assert.AreEqual(1.4f, StealthRules.RateScale(Difficulty.Valhalla));
            Assert.AreEqual(9f, StealthRules.SightRange(Difficulty.Skald));
            Assert.AreEqual(12f, StealthRules.SightRange(Difficulty.Warrior));
            Assert.AreEqual(2, StealthRules.Watchmen(Difficulty.Warrior));
            Assert.AreEqual(3, StealthRules.Watchmen(Difficulty.Berserker));
            Assert.IsFalse(StealthRules.ShowsMeter(Difficulty.Valhalla));
            Assert.IsTrue(StealthRules.ShowsMeter(Difficulty.Skald));
        }

        [Test]
        public void NightHalvesSightUnlessTheBoyIsInTorchlight()
        {
            Assert.AreEqual(6f, StealthRules.EffectiveRange(12f, 0.2f));
            Assert.AreEqual(12f, StealthRules.EffectiveRange(12f, 0.8f));
            Assert.AreEqual(0.2f * StealthRules.ShadowScale, StealthRules.Light(0.2f, true, 0f), 1e-6f);
            Assert.AreEqual(0.8f, StealthRules.Light(0.2f, true, 0.8f));
        }

        [Test]
        public void TheConeIsSeventyDegreesWide()
        {
            Assert.IsTrue(StealthRules.InCone(10f, 34f, 12f));
            Assert.IsFalse(StealthRules.InCone(10f, 36f, 12f));
            Assert.IsFalse(StealthRules.InCone(13f, 0f, 12f));
        }

        [Test]
        public void HiddenIsInvisibleAndCrouchingInTheDarkIsSlow()
        {
            Assert.AreEqual(0f, StealthRules.Visibility(1f, StealthGait.Sprint, true));
            float dark = StealthRules.Fill(0f, 1f, StealthRules.Visibility(0.2f, StealthGait.Crouch, false), 5f, 6f, 1f);
            float lit = StealthRules.Fill(0f, 1f, StealthRules.Visibility(0.8f, StealthGait.Jog, false), 5f, 12f, 1f);
            Assert.Less(dark, 0.1f, "a crouching child in the dark takes many seconds to notice");
            Assert.Greater(lit, dark * 5f);
            Assert.AreEqual(0.5f, StealthRules.Fade(0.8f, 1f), 1e-6f);
            Assert.AreEqual(0f, StealthRules.Fade(0.1f, 1f));
        }

        [Test]
        public void AChildInWoolCrouchesSilently()
        {
            Assert.AreEqual(0f, StealthRules.NoiseRadius(StealthGait.Crouch, ArmourKind.Wool));
            Assert.AreEqual(8f, StealthRules.NoiseRadius(StealthGait.Sprint, ArmourKind.Wool));
            Assert.AreEqual(14f, StealthRules.NoiseRadius(StealthGait.Sprint, ArmourKind.LongMail));
            Assert.AreEqual(0f, StealthRules.NoiseRadius(StealthGait.Still, ArmourKind.Mail));
        }

        [Test]
        public void RaidersComeInTenToFifteenMetresBehind()
        {
            Assert.AreEqual(20f, HideAndRunRules.SpawnAt(30f, 0f));
            Assert.AreEqual(15f, HideAndRunRules.SpawnAt(30f, 1f));
            Assert.AreEqual(0f, HideAndRunRules.SpawnAt(4f, 0.5f));
            Assert.Less(HideAndRunRules.RaiderSpeed(Difficulty.Skald), HideAndRunRules.RaiderSpeed(Difficulty.Warrior));
            Assert.Less(HideAndRunRules.RaiderSpeed(Difficulty.Valhalla), 4f, "the boy's jog outruns them");
            Assert.AreEqual(3, HideAndRunRules.Beams(Difficulty.Berserker));
        }

        [Test]
        public void RouteProgressAndPointsAgree()
        {
            var route = new[] { new V2(0f, 0f), new V2(10f, 0f), new V2(10f, 10f) };
            Assert.AreEqual(20f, RouteMath.Length(route), 1e-4f);
            Assert.AreEqual(4f, RouteMath.Progress(route, new V2(4f, 3f)), 1e-4f);
            Assert.AreEqual(15f, RouteMath.Progress(route, new V2(13f, 5f)), 1e-4f);
            Assert.AreEqual(0f, RouteMath.Progress(route, new V2(-5f, 0f)), 1e-4f);
            var p = RouteMath.PointAt(route, 15f);
            Assert.AreEqual(10f, p.X, 1e-4f);
            Assert.AreEqual(5f, p.Y, 1e-4f);
            Assert.AreEqual(route[2], RouteMath.PointAt(route, 99f));
        }
    }
}
