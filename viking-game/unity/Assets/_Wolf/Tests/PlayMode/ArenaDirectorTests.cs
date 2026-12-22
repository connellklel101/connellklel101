using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Wolf.AI;
using Wolf.Combat;
using Wolf.Core;

namespace Wolf.Tests
{
    /// <summary>
    /// The built S_combat_arena (SandboxBuilder) plays: its CombatDirector begins the encounter on start, and once
    /// wave 1's raiders are killed through Combatant.TakeHit it raises the checkpoint and WaveCleared(1).
    /// </summary>
    public sealed class ArenaDirectorTests
    {
        const string ArenaPath = "Assets/_Wolf/Scenes/Sandboxes/S_combat_arena.unity";

        Scene _arena;
        CombatDirector _director;

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (_director != null && _director.IsRunning) _director.End("yield"); // pops Combat mode before the scene goes
            if (_arena.IsValid() && _arena.isLoaded)
            {
                SceneManager.SetActiveScene(SceneManager.CreateScene("AfterArena"));
                yield return SceneManager.UnloadSceneAsync(_arena);
            }
            Time.captureDeltaTime = 0f;
        }

        [UnityTest]
        public IEnumerator DirectorClearsWaveOneWhenItsRaidersAreKilled()
        {
            Time.captureDeltaTime = PlayWait.Frame;
#if UNITY_EDITOR
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(ArenaPath, new LoadSceneParameters(LoadSceneMode.Additive));
#else
            yield return SceneManager.LoadSceneAsync("S_combat_arena", LoadSceneMode.Additive);
#endif
            _arena = SceneManager.GetSceneByPath(ArenaPath);
            Assert.IsTrue(_arena.IsValid() && _arena.isLoaded, "S_combat_arena is missing: run Wolf.EditorTools.SandboxBuilder.BuildAllBatch");
            SceneManager.SetActiveScene(_arena);

            _director = Object.FindAnyObjectByType<CombatDirector>();
            Assert.IsNotNull(_director, "the arena has no CombatDirector");
            yield return PlayWait.Until(() => _director.IsRunning && _director.Enemies.Count > 0, 120);
            Assert.IsTrue(_director.IsRunning, "the director did not begin on start");
            Assert.AreEqual(0, _director.Wave);
            Assert.IsNotNull(_director.Player, "the director has no player");

            int cleared = -1;
            string checkpoint = null;
            _director.WaveCleared += next => cleared = next;
            using (Services.Events.Subscribe((in CheckpointReached e) => checkpoint = e.Id))
            {
                int waveOne = _director.Enemies.Count;
                Assert.AreEqual(2, waveOne, "wave 1 is two raiders on Warrior");
                for (int i = 0; i < waveOne; i++) Kill(_director.Enemies[i].Self, _director.Player);
                yield return PlayWait.Until(() => cleared >= 0, 60);
            }

            Assert.AreEqual(1, cleared);
            Assert.AreEqual("sandbox_arena.wave1", checkpoint);
            Assert.IsTrue(_director.IsRunning, "two waves are still to come");
            Assert.IsFalse(_director.Player.IsDead);
        }

        /// <summary>The test hook: unblockable head blows through the real damage path until the man is down.</summary>
        internal static void Kill(Combatant victim, Combatant by)
        {
            var blow = new AttackSnapshot { Weapon = WeaponKind.DaneAxe, Heavy = true, Unblockable = true, Zone = HitZone.Head, DamageScale = 5f };
            for (int i = 0; i < 20 && !victim.IsDead; i++) victim.TakeHit(blow, by);
            Assert.IsTrue(victim.IsDead, victim.name + " would not die");
        }
    }
}
