using System;
using UnityEngine;
using Wolf.AI;

namespace Wolf.Combat
{
    public enum EncounterKind { Combat, Holmgang, Skirmish }

    /// <summary>All dead: every wave beaten. Survive: still standing after <see cref="EncounterDef.SurviveSeconds"/>. Leader dead: any leader falls.</summary>
    public enum WinRule { AllDead, Survive, LeaderDead }

    [Serializable]
    public sealed class EncounterWave
    {
        [Tooltip("Enemies as listed for Warrior; the director adds or drops one by difficulty (act1 2.5).")]
        public EnemyArchetype[] Enemies;
        [Tooltip("Names of scene objects to spawn at, used in turn; empty: round the director.")]
        public string[] SpawnPoints;
    }

    /// <summary>
    /// One fight (tech 4.1 EncounterDef, act1 3): waves, how it is won, and the story effects of sparing or killing
    /// men who surrender (combat 1.8). It is lost when the player dies; a holmgang ends at first blood.
    /// </summary>
    [CreateAssetMenu(menuName = "Wolf/Combat/Encounter", fileName = "enc_")]
    public sealed class EncounterDef : ScriptableObject
    {
        public string Id = "encounter";
        public EncounterKind Kind = EncounterKind.Combat;
        public EncounterWave[] Waves;

        [Header("Winning")]
        public WinRule Win = WinRule.AllDead;
        [Tooltip("Survive: seconds to hold out.")] public float SurviveSeconds = 60f;
        [Tooltip("Seconds between a wave's end (the checkpoint) and the next wave.")] public float WaveDelay = 3f;

        [Header("Morale (combat 1.8)")]
        [Tooltip("Killing the leader or half a wave makes the weaker flee or surrender. Off for duels.")] public bool Morale = true;
        [Tooltip("Story effects when a surrendered man is left alone (once per encounter).")] public string SpareEffects = "folk +2";
        [Tooltip("Story effects when a surrendered man is killed (once per encounter).")] public string KillSurrenderedEffects = "army +1";
        [Tooltip("Seconds a surrendered man must be left alone to count as spared.")] public float SpareSeconds = 10f;

        public string KindWord => Kind == EncounterKind.Holmgang ? "holmgang" : Kind == EncounterKind.Skirmish ? "skirmish" : "combat";
    }
}
