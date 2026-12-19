namespace Wolf.Story
{
    /// <summary>The five factions, in save and display order (story bible 4).</summary>
    public enum Faction { Kin, Army, Crown, Church, Folk }

    /// <summary>Standing tiers, lowest first, so they compare in order.</summary>
    public enum Tier { BloodEnemy, Hostile, Distrusted, Neutral, Trusted, Honoured, Sworn }

    public static class Factions
    {
        public const int Count = 5;
        public const int Min = -100, Max = 100;

        public static string Key(Faction f)
        {
            switch (f)
            {
                case Faction.Kin: return "kin";
                case Faction.Army: return "army";
                case Faction.Crown: return "crown";
                case Faction.Church: return "church";
                default: return "folk";
            }
        }

        public static bool TryParse(string key, out Faction f)
        {
            switch (key)
            {
                case "kin": f = Faction.Kin; return true;
                case "army": f = Faction.Army; return true;
                case "crown": f = Faction.Crown; return true;
                case "church": f = Faction.Church; return true;
                case "folk": f = Faction.Folk; return true;
                default: f = Faction.Kin; return false;
            }
        }

        /// <summary>Tier thresholds as the TierTable asset (tech 4.1) and the prototype (ENGINE 3).</summary>
        public static Tier TierOf(int value)
        {
            if (value >= 75) return Tier.Sworn;
            if (value >= 40) return Tier.Honoured;
            if (value >= 10) return Tier.Trusted;
            if (value > -10) return Tier.Neutral;
            if (value > -40) return Tier.Distrusted;
            if (value > -75) return Tier.Hostile;
            return Tier.BloodEnemy;
        }

        /// <summary>The tier's id as conditions write it: blood_enemy, hostile … sworn.</summary>
        public static string TierId(Tier t)
        {
            switch (t)
            {
                case Tier.BloodEnemy: return "blood_enemy";
                case Tier.Hostile: return "hostile";
                case Tier.Distrusted: return "distrusted";
                case Tier.Neutral: return "neutral";
                case Tier.Trusted: return "trusted";
                case Tier.Honoured: return "honoured";
                default: return "sworn";
            }
        }
    }
}
