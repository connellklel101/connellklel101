using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Wolf.Combat;

namespace Wolf.Tests
{
    /// <summary>
    /// Tech 5.3 through the real components: two Combatants 1.3 m apart, face to face. The attacker's light swing
    /// runs wind-up, active and the HitDetector's sweep into the defender's hurtboxes; the defender's guard is raised
    /// with BlockDown early (a block) or just before the blade lands (a parry).
    /// </summary>
    public sealed class CombatComponentTests
    {
        Combatant _attacker, _defender;
        HitResult? _got;

        [SetUp]
        public void SetUp()
        {
            Time.captureDeltaTime = PlayWait.Frame;
            _attacker = Fighter("Attacker", Vector3.zero, Vector3.forward, Team.Player, 11);
            _defender = Fighter("Defender", new Vector3(0f, 0f, 1.3f), Vector3.back, Team.Enemy, 12);
            _got = null;
            _defender.Hit += OnHit;
        }

        [TearDown]
        public void TearDown()
        {
            Object.Destroy(_attacker.gameObject);
            Object.Destroy(_defender.gameObject);
            Time.captureDeltaTime = 0f;
        }

        void OnHit(Combatant by, HitResult r) => _got = r;

        static Combatant Fighter(string name, Vector3 at, Vector3 facing, Team team, int seed)
        {
            var go = new GameObject(name);
            go.SetActive(false); // fields first, then Awake (which reads the weapon and shield)
            go.transform.SetPositionAndRotation(at, Quaternion.LookRotation(facing));
            var c = go.AddComponent<Combatant>();
            c.Team = team;
            c.Weapon = WeaponKind.Sword;
            c.HasShield = true;
            c.WoundSeed = seed;
            go.SetActive(true);
            return c;
        }

        [UnityTest]
        public IEnumerator UnguardedLightSwingDealsDamage()
        {
            yield return null;
            _attacker.RequestLight();
            yield return PlayWait.Until(() => _got.HasValue, 120);

            Assert.IsTrue(_got.HasValue, "the swing never reached the defender's hurtboxes");
            Assert.AreEqual(HitOutcome.Hit, _got.Value.Outcome);
            Assert.Greater(_got.Value.Damage, 0);
            Assert.AreEqual(CombatTables.MaxHealth - _got.Value.Damage, _defender.Health);
        }

        [UnityTest]
        public IEnumerator HeldGuardBlocksTheSwing()
        {
            _defender.BlockDown();
            yield return PlayWait.Until(() => _defender.State == ActionState.Blocking, 600); // past the parry window (time-based; batch frames are fast): a plain block
            Assert.AreEqual(ActionState.Blocking, _defender.State);

            _attacker.RequestLight();
            yield return PlayWait.Until(() => _got.HasValue, 120);

            Assert.IsTrue(_got.HasValue, "the swing never reached the defender's hurtboxes");
            Assert.AreEqual(HitOutcome.Blocked, _got.Value.Outcome);
            Assert.AreEqual(CombatTables.MaxHealth, _defender.Health);
            Assert.Less(_defender.ShieldIntegrity, _defender.ShieldMax, "a block chips the shield");
        }

        [UnityTest]
        public IEnumerator GuardRaisedJustBeforeTheBladeParries()
        {
            bool parried = false;
            _defender.Parried += _ => parried = true;
            yield return null;
            _attacker.RequestLight();
            yield return PlayWait.Until(() => _attacker.State == ActionState.Windup && _attacker.TimeToActive <= 0.1f, 60);
            Assert.AreEqual(ActionState.Windup, _attacker.State);
            _defender.BlockDown(); // a fresh press: the parry window (0.2 s on Warrior, x1.2 for a sword) opens now

            yield return PlayWait.Until(() => _got.HasValue, 60);
            Assert.IsTrue(_got.HasValue, "the swing never reached the defender's hurtboxes");
            Assert.AreEqual(HitOutcome.Parried, _got.Value.Outcome);
            Assert.IsTrue(parried);
            Assert.AreEqual(CombatTables.MaxHealth, _defender.Health);
            Assert.AreEqual(ActionState.Staggered, _attacker.State);
            Assert.IsTrue(_defender.RiposteOpen);
        }
    }
}
