using NUnit.Framework;
using Wolf.Combat;

namespace Wolf.Tests
{
    public class CombatRulesTests
    {
        static AttackSnapshot Light(WeaponKind w = WeaponKind.BeardedAxe) => new AttackSnapshot { Weapon = w, Zone = HitZone.Body };
        static AttackSnapshot Heavy(WeaponKind w = WeaponKind.BeardedAxe) => new AttackSnapshot { Weapon = w, Heavy = true, Zone = HitZone.Body };
        static DefenceSnapshot Guard(float heldFor = 1f) => new DefenceSnapshot { Blocking = true, BlockHeldFor = heldFor, HasShield = true, ShieldIntegrity = 100, Weapon = WeaponKind.BeardedAxe, Stamina = 100 };

        [TestCase(Difficulty.Skald, 0.29f, true)] [TestCase(Difficulty.Skald, 0.31f, false)]
        [TestCase(Difficulty.Warrior, 0.19f, true)] [TestCase(Difficulty.Warrior, 0.21f, false)]
        [TestCase(Difficulty.Valhalla, 0.11f, true)] [TestCase(Difficulty.Valhalla, 0.13f, false)]
        public void ParryWindowByDifficulty(Difficulty d, float heldFor, bool parried)
        {
            var r = DamageResolver.Resolve(Light(), Guard(heldFor), d, 0.99f);
            Assert.AreEqual(parried ? HitOutcome.Parried : HitOutcome.Blocked, r.Outcome);
        }

        [Test]
        public void SwordWidensTheParryAndAPerfectParryOpensARiposte()
        {
            var g = Guard(0.23f);
            g.Weapon = WeaponKind.Sword; // 0.20 x 1.2 = 0.24
            var r = DamageResolver.Resolve(Light(), g, Difficulty.Warrior, 0.99f);
            Assert.AreEqual(HitOutcome.Parried, r.Outcome);
            Assert.IsTrue(r.AttackerStaggered && r.RiposteOpen);
            Assert.AreEqual(-10f, r.DefenderStamina);
            Assert.AreEqual(15, r.DefenderValour);
        }

        [Test]
        public void BlocksOnlyInTheFrontArc()
        {
            var front = Light(); front.AngleFromFront = 59f;
            var side = Light(); side.AngleFromFront = 61f;
            var back = Light(); back.AngleFromFront = -170f;
            Assert.AreEqual(HitOutcome.Blocked, DamageResolver.Resolve(front, Guard(), Difficulty.Warrior, 1f).Outcome);
            Assert.AreEqual(HitOutcome.Hit, DamageResolver.Resolve(side, Guard(), Difficulty.Warrior, 1f).Outcome);
            Assert.AreEqual(HitOutcome.Hit, DamageResolver.Resolve(back, Guard(), Difficulty.Warrior, 1f).Outcome);
        }

        [Test]
        public void BlockCostsScaleWithArmourAndChipTheShield()
        {
            var g = Guard();
            g.Armour = ArmourKind.Mail;
            var r = DamageResolver.Resolve(Light(), g, Difficulty.Warrior, 1f);
            Assert.AreEqual(8f * 1.15f, r.DefenderStamina, 1e-4);
            Assert.AreEqual(6f, r.ShieldDamage);
            Assert.AreEqual(0, r.Damage);
        }

        [Test]
        public void HeavyAxeBlowsHookAndShatterALindenShield()
        {
            var g = Guard();
            var r = DamageResolver.Resolve(Heavy(), g, Difficulty.Warrior, 1f);
            Assert.AreEqual(HitOutcome.Hooked, r.Outcome);
            Assert.AreEqual(1f, r.HookSeconds);

            int blows = 0;
            float integrity = 100;
            var h = Heavy(WeaponKind.DaneAxe);
            while (integrity > 0 && blows < 20)
            {
                g.ShieldIntegrity = integrity;
                var b = DamageResolver.Resolve(h, g, Difficulty.Warrior, 1f);
                integrity -= b.ShieldDamage;
                blows++;
                if (b.ShieldShattered) Assert.AreEqual(10, b.AttackerValour);
            }
            Assert.That(blows, Is.InRange(5, 8), "combat 1.3: about 6-8 heavy axe hits shatter a linden shield");
        }

        [Test]
        public void UnblockableAndHookedGuardsLetTheBlowThrough()
        {
            var u = Heavy(); u.Unblockable = true;
            Assert.AreEqual(HitOutcome.Hit, DamageResolver.Resolve(u, Guard(), Difficulty.Warrior, 1f).Outcome);
            var g = Guard(); g.ShieldHooked = true;
            Assert.AreEqual(HitOutcome.Hit, DamageResolver.Resolve(Light(), g, Difficulty.Warrior, 1f).Outcome);
        }

        [Test]
        public void AnEmptyStaminaBarBreaksTheGuard()
        {
            var g = Guard();
            g.Stamina = 10;
            var r = DamageResolver.Resolve(Heavy(), g, Difficulty.Warrior, 1f);
            Assert.AreEqual(HitOutcome.GuardBroken, r.Outcome);
            Assert.AreEqual(Wound.BrokenShieldArm, r.Wound);
            Assert.AreEqual(14, r.Damage); // half of 30 through wool (5%): 14.25
            Assert.AreEqual(Wound.None, DamageResolver.Resolve(Heavy(), g, Difficulty.Skald, 0f).Wound, "no wounds on Skald");
        }

        [Test]
        public void HitsArmourWoundsAndFirstBlood()
        {
            var d = new DefenceSnapshot { Armour = ArmourKind.Mail, Stamina = 100 };
            var light = DamageResolver.Resolve(Light(), d, Difficulty.Warrior, 0f);
            Assert.AreEqual(10, light.Damage); // 14 x 0.7
            Assert.AreEqual(Wound.None, light.Wound, "only heavy hits wound");
            Assert.IsFalse(light.FirstBlood, "a light hit is a scratch");

            var heavy = DamageResolver.Resolve(Heavy(), d, Difficulty.Warrior, 0.1f);
            Assert.AreEqual(Wound.Bleeding, heavy.Wound);
            Assert.IsTrue(heavy.FirstBlood);
            Assert.AreEqual(Wound.None, DamageResolver.Resolve(Heavy(), d, Difficulty.Warrior, 0.2f).Wound);

            var head = Heavy(); head.Zone = HitZone.Head;
            Assert.AreEqual(Wound.HeadBlow, DamageResolver.Resolve(head, d, Difficulty.Warrior, 0.2f).Wound);
            d.Helmet = HelmetKind.Spectacle;
            Assert.AreEqual(Wound.None, DamageResolver.Resolve(head, d, Difficulty.Warrior, 0f).Wound);

            var dodge = new DefenceSnapshot { Dodging = true };
            Assert.AreEqual(HitOutcome.Dodged, DamageResolver.Resolve(Light(), dodge, Difficulty.Warrior, 1f).Outcome);
            Assert.AreEqual(HitOutcome.Hit, DamageResolver.Resolve(Heavy(), dodge, Difficulty.Warrior, 1f).Outcome, "i-frames only beat light attacks");
        }

        [Test]
        public void StaminaRegenWindedAndArmour()
        {
            var s = new StaminaModel { ArmourModifier = 1.15f };
            s.Spend(CombatTables.CostHeavy);
            Assert.AreEqual(100 - 25 * 1.15f, s.Current, 1e-4);
            s.Tick(3f, false, true);
            s.Tick(1.9f, false);
            Assert.AreEqual(100 - 25 * 1.15f, s.Current, 1e-4, "wait two seconds after exertion");
            s.Tick(.6f, false);
            Assert.AreEqual(100 - 25 * 1.15f + 10f, s.Current, 1e-3);
            s.Tick(1f, true);
            Assert.AreEqual(100 - 25 * 1.15f + 20f, s.Current, 1e-3, "half regen while blocking");

            for (int i = 0; i < 10; i++) s.Spend(CombatTables.CostHeavy);
            Assert.AreEqual(0f, s.Current);
            Assert.IsTrue(s.Winded);
            s.Tick(2.01f, false);
            Assert.IsFalse(s.Winded);
        }

        [Test]
        public void AttackTokensLimitAttackersInOrder()
        {
            var t = new AttackTokens(Difficulty.Warrior);
            Assert.IsTrue(t.Request(1));
            Assert.IsFalse(t.Request(2));
            Assert.IsFalse(t.Request(3));
            Assert.IsFalse(t.Request(4));
            t.Release(1);
            Assert.IsTrue(t.Request(2));
            Assert.AreEqual(1,t.HolderCount);
            t.Release(2);
            Assert.IsFalse(t.Request(4), "3 asked first");
            Assert.IsTrue(t.Request(3));
            Assert.AreEqual(1, new AttackTokens(Difficulty.Skald).Max);
        }
    }
}
