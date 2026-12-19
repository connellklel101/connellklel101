using UnityEngine;

namespace Wolf.Combat
{
    /// <summary>
    /// One attack's timing and feel (tech 5.3). Damage, chip, hooks and cleave come from the weapon
    /// (<see cref="CombatTables.Weapon"/>); this holds what differs per attack. Timings are seconds for now (the
    /// placeholder swings are procedural); they become normalized clip times when clips arrive.
    /// The <c>Default*</c> factories let scenes fight before any asset exists.
    /// </summary>
    [CreateAssetMenu(menuName = "Wolf/Combat/Attack", fileName = "Attack")]
    public sealed class AttackDef : ScriptableObject
    {
        public AttackKind Kind;
        [Min(0.01f)] public float Windup = 0.3f, Active = 0.15f, Recovery = 0.3f;
        [Tooltip("Before the armour modifier.")] public int StaminaCost = CombatTables.CostLight;
        [Tooltip("Seconds a staggering hit (heavy or riposte) staggers the target."), Min(0.05f)] public float Stagger = 0.6f;
        [Tooltip("Targets one swing can hit; 0 = the weapon's cleave.")] public int Cleave;
        public TelegraphKind Telegraph;
        [Tooltip("Camera impulse force on a landed blow, before the accessibility shake slider.")] public float Impulse = 0.3f;
        [Tooltip("Metres in front of the body the blow reaches (used without weapon sockets, and for kick and bash).")] public float Reach = 1.6f;
        [Tooltip("Abilities and legendary weapons; 1 = as the table says.")] public float DamageScale = 1f;

        public bool Heavy => Kind == AttackKind.Heavy || Kind == AttackKind.Unblockable;
        public bool Unblockable => Kind == AttackKind.Unblockable;
        /// <summary>Kick and bash shove instead of cutting; they never go through the damage resolver.</summary>
        public bool Shove => Kind == AttackKind.Kick || Kind == AttackKind.Bash;

        public static AttackDef DefaultLight(WeaponKind w) =>
            Make(w + " light", AttackKind.Light, LightWindup(w), 0.15f, 0.3f, CombatTables.CostLight, TelegraphKind.Light, 0.25f, ReachOf(w));

        public static AttackDef DefaultHeavy(WeaponKind w) =>
            Make(w + " heavy", AttackKind.Heavy, HeavyWindup(w), 0.2f, w == WeaponKind.DaneAxe ? 0.6f : 0.5f, CombatTables.CostHeavy, TelegraphKind.Heavy, 0.7f, ReachOf(w));

        /// <summary>Bosses and Dane-axe berserkers: a held 1.0-1.2 s wind-up, no block, no dodge i-frames.</summary>
        public static AttackDef DefaultUnblockable(WeaponKind w) =>
            Make(w + " unblockable", AttackKind.Unblockable, w == WeaponKind.DaneAxe ? 1.2f : 1.0f, 0.25f, 0.6f, CombatTables.CostHeavy, TelegraphKind.Unblockable, 1f, ReachOf(w));

        public static AttackDef DefaultKick() => Make("kick", AttackKind.Kick, 0.2f, 0.12f, 0.35f, CombatTables.CostLight, TelegraphKind.Light, 0.3f, 1.2f);

        public static AttackDef DefaultBash() => Make("bash", AttackKind.Bash, 0.18f, 0.12f, 0.3f, CombatTables.CostBash, TelegraphKind.Light, 0.4f, 1.3f);

        static AttackDef Make(string name, AttackKind kind, float windup, float active, float recovery, int cost, TelegraphKind tell, float impulse, float reach)
        {
            var d = CreateInstance<AttackDef>();
            d.name = name;
            d.Kind = kind; d.Windup = windup; d.Active = active; d.Recovery = recovery; d.StaminaCost = cost;
            d.Telegraph = tell; d.Impulse = impulse; d.Reach = reach;
            return d;
        }

        static float LightWindup(WeaponKind w)
        {
            switch (w)
            {
                case WeaponKind.Seax: case WeaponKind.Unarmed: return 0.25f;
                case WeaponKind.Sword: return 0.28f;
                case WeaponKind.Spear: return 0.3f;
                case WeaponKind.BeardedAxe: return 0.32f;
                default: return 0.35f; // Dane axe
            }
        }

        static float HeavyWindup(WeaponKind w)
        {
            switch (w)
            {
                case WeaponKind.Seax: case WeaponKind.Unarmed: return 0.6f;
                case WeaponKind.Sword: case WeaponKind.Spear: return 0.7f;
                case WeaponKind.BeardedAxe: return 0.8f;
                default: return 0.9f;
            }
        }

        public static float ReachOf(WeaponKind w)
        {
            switch (w)
            {
                case WeaponKind.Unarmed: return 1f;
                case WeaponKind.Seax: return 1.2f;
                case WeaponKind.DaneAxe: return 2f;
                case WeaponKind.Spear: return 2.4f;
                default: return 1.6f;
            }
        }
    }
}
