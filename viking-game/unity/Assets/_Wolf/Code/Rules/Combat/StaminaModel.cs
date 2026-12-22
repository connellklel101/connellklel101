using System;

namespace Wolf.Combat
{
    /// <summary>
    /// One combatant's stamina (combat 1.2, tech 5.3): costs scale with armour, regen 20/s after a 2 s pause,
    /// half while blocking, -30% with cracked ribs; reaching 0 leaves the fighter Winded for 2 s (slowed, no block).
    /// </summary>
    public sealed class StaminaModel
    {
        public float Current { get; private set; } = CombatTables.MaxStamina;
        public float Max = CombatTables.MaxStamina;
        public float ArmourModifier = 1f;
        public bool CrackedRibs;
        public float WindedLeft { get; private set; }
        float _sinceAction = 999f;

        public bool Winded => WindedLeft > 0f;
        public float Share => Current / Max;

        public float CostOf(int baseCost) => baseCost * ArmourModifier;

        /// <summary>Whether an action of this base cost may start now (Winded fighters can still act, at a cost).</summary>
        public bool CanAfford(int baseCost) => Current >= CostOf(baseCost) || (!Winded && Current > 0f);

        /// <summary>Pays for an action. Going to 0 (or below) starts Winded. Returns what was taken.</summary>
        public float Spend(int baseCost) => SpendRaw(CostOf(baseCost));

        /// <summary>Pays an amount already scaled by armour (the resolver's block costs). Negative gives stamina back.</summary>
        public float SpendRaw(float cost)
        {
            if (cost < 0f) { Restore(-cost); return cost; }
            float taken = Math.Min(cost, Current);
            Current -= taken;
            _sinceAction = 0f;
            if (Current <= 0f && cost > 0f)
            {
                Current = 0f;
                WindedLeft = CombatTables.WindedSeconds;
            }
            return taken;
        }

        public void Restore(float amount) => Current = Math.Min(Max, Current + amount);

        public void Tick(float dt, bool blocking, bool exerting = false)
        {
            if (WindedLeft > 0f) WindedLeft = Math.Max(0f, WindedLeft - dt);
            if (exerting) { _sinceAction = 0; return; }
            _sinceAction += dt;
            dt = Math.Min(dt, _sinceAction - CombatTables.RegenDelay);
            if (dt <= 0) return;
            float rate = CombatTables.Regen * (blocking ? 0.5f : 1f) * (CrackedRibs ? 0.7f : 1f);
            Restore(rate * dt);
        }
    }
}
