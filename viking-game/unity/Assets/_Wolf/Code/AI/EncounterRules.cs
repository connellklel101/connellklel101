using System.Collections.Generic;
using Wolf.Combat;

namespace Wolf.AI
{
    public enum MoraleChoice { Fight, Flee, Surrender }

    /// <summary>
    /// The encounter director's pure rules (act1 2.5, combat 1.8), kept Unity-free so EditMode tests can check them.
    /// </summary>
    public static class EncounterRules
    {
        /// <summary>Enemies per wave: Skald one fewer (at least 1), Warrior as listed, Berserker and Valhalla one more.</summary>
        public static int WaveSize(int listed, Difficulty d)
        {
            if (listed <= 0) return 0;
            switch (d)
            {
                case Difficulty.Skald: return listed > 1 ? listed - 1 : 1;
                case Difficulty.Berserker:
                case Difficulty.Valhalla: return listed + 1;
                default: return listed;
            }
        }

        /// <summary>
        /// Which listed enemies a wave spawns, as indices into the list. A leader is never the one dropped; the extra
        /// fighter repeats the first non-leader (the first entry when every one is a leader).
        /// </summary>
        public static List<int> WaveRoster(IReadOnlyList<bool> isLeader, Difficulty d)
        {
            int n = isLeader != null ? isLeader.Count : 0;
            var roster = new List<int>(n + 1);
            for (int i = 0; i < n; i++) roster.Add(i);
            int size = WaveSize(n, d);
            if (size < n)
            {
                int drop = n - 1;
                for (int i = n - 1; i >= 0; i--) if (!isLeader[i]) { drop = i; break; }
                roster.Remove(drop);
            }
            else if (size > n)
            {
                int extra = 0;
                for (int i = 0; i < n; i++) if (!isLeader[i]) { extra = i; break; }
                roster.Add(extra);
            }
            return roster;
        }

        /// <summary>A group breaks when its leader dies or half of it is dead (combat 1.8).</summary>
        public static bool MoraleBroken(int groupSize, int dead, bool leaderDead) =>
            groupSize > 0 && (leaderDead || dead * 2 >= groupSize);

        /// <summary>
        /// What one fighter does when its group breaks: a leader fights on; otherwise a roll under its morale threshold
        /// fights on, a man under half health surrenders, the rest flee.
        /// </summary>
        public static MoraleChoice Decide(bool leader, float moraleThreshold, float roll, float healthShare)
        {
            if (leader || roll < moraleThreshold) return MoraleChoice.Fight;
            return healthShare < 0.5f ? MoraleChoice.Surrender : MoraleChoice.Flee;
        }
    }
}
