using UnityEngine;
using Wolf.Combat;

namespace Wolf.AI
{
    /// <summary>
    /// One enemy type (tech 4.1 EnemyArchetypeDef, 5.4; combat 1.9): kit, attacks and behaviour tuning. The director
    /// spawns it from <see cref="Prefab"/>, or builds a primitive placeholder when there is none.
    /// </summary>
    [CreateAssetMenu(menuName = "Wolf/AI/Enemy Archetype", fileName = "arch_")]
    public sealed class EnemyArchetype : ScriptableObject
    {
        public string Id = "raider";

        [Header("Kit")]
        public WeaponKind Weapon = WeaponKind.Sword;
        public ArmourKind Armour = ArmourKind.Wool;
        public HelmetKind Helmet = HelmetKind.None;
        public bool HasShield = true;
        [Range(1, CombatTables.MaxHealth)] public int Health = CombatTables.MaxHealth;
        [Tooltip("Attacks it picks from; empty means the weapon's light and heavy.")] public AttackDef[] Attacks;
        [Tooltip("Optional body; a primitive placeholder is built when empty.")] public GameObject Prefab;
        [Tooltip("The placeholder's body colour.")] public Color Colour = new Color(0.55f, 0.25f, 0.2f);

        [Header("Fighting")]
        [Range(0f, 1f)] public float Aggression = 0.5f;
        [Tooltip("Seconds between its attacks: aggression 1 waits the least, 0 the most.")] public float BreatherMin = 0.8f, BreatherMax = 2.5f;
        [Tooltip("Chance to guard an incoming swing, by difficulty: Skald, Warrior, Berserker, Valhalla.")]
        public float[] BlockChance = { 0.2f, 0.35f, 0.5f, 0.6f };
        [Tooltip("Chance to parry an incoming swing, by difficulty: Skald, Warrior, Berserker, Valhalla.")]
        public float[] ParryChance = { 0.05f, 0.15f, 0.25f, 0.35f };
        [Range(3f, 5f)] public float CircleDistance = 4f;
        public float ApproachSpeed = 3.5f, CircleSpeed = 1.4f, FleeSpeed = 5f;

        [Header("Morale")]
        [Tooltip("Leads its group: killing it breaks the group's morale; never flees or surrenders.")] public bool Leader;
        [Tooltip("Chance (0-1) it fights on when its group breaks. Fyrdmen low, hirdmen high.")]
        [Range(0f, 1f)] public float MoraleThreshold = 0.5f;

        [Header("Senses")]
        public float SightRange = 15f, SightAngle = 120f, HearingRange = 10f;

        public static float ByDifficulty(float[] table, Difficulty d) =>
            table != null && table.Length > (int)d ? Mathf.Clamp01(table[(int)d]) : 0f;

        public float Breather => Mathf.Lerp(BreatherMax, BreatherMin, Aggression);
    }
}
