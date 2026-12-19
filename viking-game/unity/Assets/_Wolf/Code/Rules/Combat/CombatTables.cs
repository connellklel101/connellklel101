using System;

namespace Wolf.Combat
{
    public enum Difficulty { Skald, Warrior, Berserker, Valhalla }
    public enum WeaponKind { Unarmed, Sword, BeardedAxe, DaneAxe, Spear, Seax }
    public enum ArmourKind { Wool, Gambeson, Mail, LongMail, LordsMail }
    public enum HelmetKind { None, OpenFaced, Spectacle }
    public enum HitZone { Body, Head, Legs }
    public enum Wound { None, Bleeding, CrackedRibs, BrokenShieldArm, LameLeg, HeadBlow }

    public readonly struct WeaponStats
    {
        public readonly int Light, Heavy;          // damage before armour
        public readonly int ShieldChipLight, ShieldChipHeavy;
        public readonly bool TwoHanded, Hooks, Blade;
        public readonly int Cleave;                // enemies one swing can hit
        public readonly float ParryBonus;          // x parry window
        public WeaponStats(int light, int heavy, int chipLight, int chipHeavy, bool twoHanded, bool hooks, bool blade, int cleave, float parryBonus)
        {
            Light = light; Heavy = heavy; ShieldChipLight = chipLight; ShieldChipHeavy = chipHeavy;
            TwoHanded = twoHanded; Hooks = hooks; Blade = blade; Cleave = cleave; ParryBonus = parryBonus;
        }
    }

    /// <summary>
    /// Starting values from combat-and-skills.md Part 1 and act1-missions 2.5 and 3. Damage numbers are this file's
    /// reading of the doc's "Medium / High / Very High"; tuning moves to CombatTuningDef assets later (tech 3.8).
    /// </summary>
    public static class CombatTables
    {
        public const int MaxHealth = 100, MaxStamina = 100, MaxValour = 100;
        public const int CostLight = 10, CostHeavy = 25, CostBlockLight = 8, CostBlockHeavy = 20, CostDodge = 15, CostBash = 15;
        public const int ParryRefund = 10;
        public const float Regen = 20f, RegenDelay = 0.6f, WindedSeconds = 2f, WindedSlow = 0.3f;
        public const float BlockArcDegrees = 120f, HookSeconds = 1f, RiposteSeconds = 1f, DodgeInvulnerable = 0.25f;
        public const int ValourHit = 5, ValourParry = 15, ValourKill = 20, ValourShieldBreak = 10;
        public const float WoundChanceBody = 0.15f, WoundChanceHead = 0.25f;
        public const int BrokenArmStamina = 20;

        public static WeaponStats Weapon(WeaponKind w)
        {
            switch (w)
            {
                case WeaponKind.Sword: return new WeaponStats(12, 26, 5, 12, false, false, true, 1, 1.2f);
                case WeaponKind.BeardedAxe: return new WeaponStats(14, 30, 6, 15, false, true, true, 1, 1f);
                case WeaponKind.DaneAxe: return new WeaponStats(20, 42, 8, 20, true, true, true, 2, 1f);
                case WeaponKind.Spear: return new WeaponStats(12, 26, 5, 12, false, false, true, 1, 1f);
                case WeaponKind.Seax: return new WeaponStats(8, 16, 3, 6, false, false, true, 1, 1f);
                default: return new WeaponStats(4, 9, 2, 4, false, false, false, 1, 1f);
            }
        }

        public static float Protection(ArmourKind a)
        {
            switch (a)
            {
                case ArmourKind.Gambeson: return 0.15f;
                case ArmourKind.Mail: return 0.30f;
                case ArmourKind.LongMail: return 0.40f;
                case ArmourKind.LordsMail: return 0.45f;
                default: return 0.05f;
            }
        }

        public static float StaminaModifier(ArmourKind a)
        {
            switch (a)
            {
                case ArmourKind.Gambeson: return 1.05f;
                case ArmourKind.Mail: return 1.15f;
                case ArmourKind.LongMail: return 1.25f;
                case ArmourKind.LordsMail: return 1.2f;
                default: return 1f;
            }
        }

        public static float HelmetProtection(HelmetKind h) => h == HelmetKind.Spectacle ? 0.15f : h == HelmetKind.OpenFaced ? 0.10f : 0f;

        public static float ParryWindow(Difficulty d)
        {
            switch (d)
            {
                case Difficulty.Skald: return 0.30f;
                case Difficulty.Berserker: return 0.15f;
                case Difficulty.Valhalla: return 0.12f;
                default: return 0.20f;
            }
        }

        public static int MaxAttackers(Difficulty d) => d == Difficulty.Skald ? 1 : d == Difficulty.Warrior ? 2 : 3;
        public static bool WoundsOn(Difficulty d) => d != Difficulty.Skald;

        /// <summary>The story's difficulty word (Context "difficulty") to the enum.</summary>
        public static Difficulty ParseDifficulty(string s)
        {
            switch (s)
            {
                case "skald": return Difficulty.Skald;
                case "berserker": return Difficulty.Berserker;
                case "valhalla": return Difficulty.Valhalla;
                case "warrior": case null: case "": return Difficulty.Warrior;
            }
            throw new ArgumentException("unknown difficulty " + s);
        }
    }
}
