using System;

namespace Wolf.Combat
{
    public enum HitOutcome { Hit, Blocked, Parried, Dodged, Hooked, GuardBroken }

    /// <summary>What the attacker brings to one blow.</summary>
    public struct AttackSnapshot
    {
        public WeaponKind Weapon;
        public bool Heavy;
        public bool Unblockable;
        public bool Riposte;
        public HitZone Zone;
        /// <summary>Where the blow comes from, in degrees from the defender's facing (0 = straight ahead).</summary>
        public float AngleFromFront;
        public float DamageScale; // abilities, legendary bonuses; 0 means 1
    }

    /// <summary>What the defender has at the moment the blow lands.</summary>
    public struct DefenceSnapshot
    {
        public bool Blocking;
        /// <summary>Seconds since block was pressed; negative when it was not pressed this guard.</summary>
        public float BlockHeldFor;
        public bool HasShield;
        public float ShieldIntegrity;
        public WeaponKind Weapon;
        public ArmourKind Armour;
        public HelmetKind Helmet;
        public float Stamina;
        public bool Winded;
        public bool PlayerStep;
        public bool Dodging;      // inside the dodge's invulnerable time
        public bool ShieldHooked; // a hook pulled the shield down and it is still down
        public bool BrokenShieldArm;
    }

    public struct HitResult
    {
        public HitOutcome Outcome;
        public int Damage;
        public float DefenderStamina;    // stamina the defender pays (negative: given back)
        public float ShieldDamage;
        public bool ShieldShattered;
        public Wound Wound;
        public bool AttackerStaggered;   // a perfect parry
        public bool DefenderStaggered;
        public bool RiposteOpen;
        public float HookSeconds;
        public int AttackerValour, DefenderValour;
        /// <summary>Holmgang "first blood": a heavy hit or a riposte that lands on the body (act1 3).</summary>
        public bool FirstBlood;
    }

    /// <summary>
    /// Resolves one blow (tech 5.3): dodge, parry, block, hook or hit, with stamina, shield chip, wounds and Valour.
    /// Pure and deterministic: the caller passes the wound roll (0..1) from its own named random stream.
    /// </summary>
    public static class DamageResolver
    {
        public static HitResult Resolve(in AttackSnapshot a, in DefenceSnapshot d, Difficulty difficulty, float woundRoll)
        {
            var r = new HitResult();
            var w = CombatTables.Weapon(a.Weapon);
            var dw = CombatTables.Weapon(d.Weapon);
            bool inArc = Math.Abs(NormalizeAngle(a.AngleFromFront)) <= CombatTables.BlockArcDegrees / 2f;

            if (d.Dodging && (d.PlayerStep || (!a.Heavy && !a.Unblockable)))
            {
                r.Outcome = HitOutcome.Dodged;
                return r;
            }

            bool canGuard = inArc && d.Blocking && !d.Winded && !a.Unblockable && !d.ShieldHooked && (d.HasShield || dw.TwoHanded);
            if (canGuard)
            {
                float window = CombatTables.ParryWindow(difficulty) * dw.ParryBonus;
                if (d.BlockHeldFor >= 0f && d.BlockHeldFor <= window)
                {
                    r.Outcome = HitOutcome.Parried;
                    r.DefenderStamina = -CombatTables.ParryRefund;
                    r.AttackerStaggered = true;
                    r.RiposteOpen = true;
                    r.DefenderValour = CombatTables.ValourParry;
                    return r;
                }

                float armourMod = CombatTables.StaminaModifier(d.Armour);
                float cost = (a.Heavy ? CombatTables.CostBlockHeavy : CombatTables.CostBlockLight) * armourMod;
                if (d.Stamina < cost)
                {
                    // Not enough left to hold the guard: it breaks, the fighter is winded and half the blow lands.
                    r.Outcome = HitOutcome.GuardBroken;
                    r.DefenderStamina = d.Stamina;
                    r.DefenderStaggered = true;
                    r.Damage = Damage(a, d, w, 0.5f);
                    if (a.Heavy && d.HasShield && d.Stamina < CombatTables.BrokenArmStamina && CombatTables.WoundsOn(difficulty) && !d.BrokenShieldArm)
                        r.Wound = Wound.BrokenShieldArm;
                    r.AttackerValour = CombatTables.ValourHit;
                    return r;
                }

                r.DefenderStamina = cost;
                if (d.HasShield)
                {
                    float chip = a.Heavy ? w.ShieldChipHeavy : w.ShieldChipLight;
                    if (d.BrokenShieldArm) chip *= 2f; // integrity effectively halved (combat 1.5)
                    r.ShieldDamage = Math.Min(chip, d.ShieldIntegrity);
                    if (d.ShieldIntegrity - chip <= 0f)
                    {
                        r.ShieldShattered = true;
                        r.AttackerValour += CombatTables.ValourShieldBreak;
                    }
                    if (a.Heavy && d.Stamina - cost < CombatTables.BrokenArmStamina && CombatTables.WoundsOn(difficulty) && !d.BrokenShieldArm)
                        r.Wound = Wound.BrokenShieldArm;
                }
                else
                {
                    r.Damage = Damage(a, d, w, 0.5f); // a weapon block lets half through
                }

                if (a.Heavy && w.Hooks && d.HasShield && !r.ShieldShattered)
                {
                    r.Outcome = HitOutcome.Hooked;
                    r.HookSeconds = CombatTables.HookSeconds;
                }
                else r.Outcome = HitOutcome.Blocked;
                return r;
            }

            r.Outcome = HitOutcome.Hit;
            r.Damage = Damage(a, d, w, 1f);
            r.AttackerValour = CombatTables.ValourHit;
            r.DefenderStaggered = a.Heavy || a.Riposte;
            r.FirstBlood = (a.Heavy || a.Riposte) && a.Zone == HitZone.Body;
            if (a.Heavy && CombatTables.WoundsOn(difficulty)) r.Wound = RollWound(a, d, w, woundRoll);
            return r;
        }

        static int Damage(in AttackSnapshot a, in DefenceSnapshot d, in WeaponStats w, float share)
        {
            float raw = (a.Heavy ? w.Heavy : w.Light) * (a.DamageScale > 0f ? a.DamageScale : 1f) * (a.Riposte ? 1.5f : 1f);
            float protection = CombatTables.Protection(d.Armour) + (a.Zone == HitZone.Head ? CombatTables.HelmetProtection(d.Helmet) : 0f);
            return Math.Max(1, (int)Math.Round(raw * (1f - protection) * share));
        }

        static Wound RollWound(in AttackSnapshot a, in DefenceSnapshot d, in WeaponStats w, float roll)
        {
            if (a.Zone == HitZone.Head)
            {
                if (d.Helmet == HelmetKind.Spectacle) return Wound.None;
                float chance = d.Helmet == HelmetKind.None ? CombatTables.WoundChanceHead : CombatTables.WoundChanceBody;
                return roll < chance ? Wound.HeadBlow : Wound.None;
            }
            if (roll >= CombatTables.WoundChanceBody) return Wound.None;
            if (a.Zone == HitZone.Legs) return Wound.LameLeg;
            return w.Blade ? Wound.Bleeding : Wound.CrackedRibs;
        }

        static float NormalizeAngle(float deg)
        {
            deg %= 360f;
            if (deg > 180f) deg -= 360f;
            if (deg < -180f) deg += 360f;
            return deg;
        }
    }
}
