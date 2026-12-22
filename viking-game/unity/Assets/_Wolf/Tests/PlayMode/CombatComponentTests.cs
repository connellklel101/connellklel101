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
            Object.DestroyImmediate(World.Fx.One.gameObject);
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
            // A parry stops the world for 80 ms of real time: longer than the next test's frames take.
            if (Wolf.Core.Services.TryGet(out Wolf.Core.HitStopService stop)) stop.Cancel();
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
        public IEnumerator SimpleCombatAssistsAHeldGuard()
        {
            var options=Wolf.Core.Services.Get<Wolf.Core.SettingsService>().Current.Gameplay;
            bool old=options.SimpleCombat;
            try
            {
                options.SimpleCombat=true;
                _attacker.BlockDown(false);
                yield return PlayWait.Frames(40);
                var hit=_attacker.TakeHit(new AttackSnapshot{Weapon=WeaponKind.Sword,Zone=HitZone.Body},_defender);
                Assert.AreEqual(HitOutcome.Parried,hit.Outcome);
                // Let the global parry hit-stop and the enemy stagger finish before tearing down the fighters.
                float deadline = Time.realtimeSinceStartup + 4f;
                while ((!_defender.CanAct || Time.timeScale != 1f) && Time.realtimeSinceStartup < deadline)
                    yield return null;
                Assert.IsTrue(_defender.CanAct, $"state {_defender.State}, remaining {_defender.Machine.Remaining}, scale {Time.timeScale}, dt {Time.deltaTime}, stop {Wolf.Core.Services.Get<Wolf.Core.HitStopService>().SecondsLeft}");
                Assert.AreEqual(1f,Time.timeScale);
            }
            finally{options.SimpleCombat=old;}
        }

        [UnityTest]
        public IEnumerator PlayerCanParryOnceAfterHoldingBlock()
        {
            _attacker.BlockDown(false);
            yield return null;
            var hit = _attacker.TakeHit(new AttackSnapshot{Weapon=WeaponKind.Sword,Zone=HitZone.Body},_defender);
            Assert.AreEqual(HitOutcome.Blocked,hit.Outcome);
            Assert.AreEqual(0,World.Fx.One.Blood.particleCount);
            Assert.IsTrue(_attacker.TryCounter());
            Assert.IsFalse(_attacker.TryCounter());
            Assert.AreEqual(ActionState.Staggered,_defender.State);
            yield return PlayWait.Until(()=>_attacker.CurrentIsRiposte,30);
            Assert.IsTrue(_attacker.CurrentIsRiposte);
        }

        [UnityTest]
        public IEnumerator DodgeCostsStaminaAndBeatsAnUnblockableCut()
        {
            _attacker.RequestDodge(Vector3.left);
            yield return null;
            Assert.That(_attacker.Stamina.Current,Is.LessThan(_attacker.Stamina.Max));
            var hit = _attacker.TakeHit(new AttackSnapshot{Weapon=WeaponKind.Sword,Unblockable=true},_defender);
            Assert.AreEqual(HitOutcome.Dodged,hit.Outcome);
            Assert.AreEqual(0,World.Fx.One.Blood.particleCount);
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
            Assert.Greater(World.Fx.One.Blood.particleCount,0);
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
