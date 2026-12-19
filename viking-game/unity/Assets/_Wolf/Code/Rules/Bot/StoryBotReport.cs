using System.Collections.Generic;
using System.Text;

namespace Wolf.Story.Bot
{
    /// <summary>What the bot's runs found (tech 8.4): coverage, dead ends, capped runs, options taken, flags set.</summary>
    public sealed class StoryBotReport
    {
        public int Runs, CappedRuns, CleanEnds;
        public readonly HashSet<string> SequencesEntered = new HashSet<string>();
        /// <summary>Runner errors (missing targets, fall-off, no choosable option) and how often each happened.</summary>
        public readonly Dictionary<string, int> DeadEnds = new Dictionary<string, int>();
        /// <summary>Choice options taken, by #ln: id, with counts.</summary>
        public readonly Dictionary<string, int> OptionsTaken = new Dictionary<string, int>();
        /// <summary>Encounter results taken, as "enc_id:label", with counts.</summary>
        public readonly Dictionary<string, int> ResultsTaken = new Dictionary<string, int>();
        /// <summary>Runs that left by a jump to an external sequence, by target, with counts.</summary>
        public readonly Dictionary<string, int> Exits = new Dictionary<string, int>();
        public readonly HashSet<string> FlagsSet = new HashSet<string>();

        /// <summary>A dead end or a capped run (an endless loop with no way out) fails the check.</summary>
        public bool Failed => DeadEnds.Count > 0 || CappedRuns > 0;

        internal static void Count(Dictionary<string, int> d, string key) => d[key] = d.TryGetValue(key, out int n) ? n + 1 : 1;

        public string Summary(int totalSequences)
        {
            var sb = new StringBuilder();
            sb.Append("runs ").Append(Runs).Append(", sequences entered ").Append(SequencesEntered.Count).Append('/').Append(totalSequences)
              .Append(", dead ends ").Append(DeadEnds.Count).Append(", capped runs ").Append(CappedRuns)
              .Append(", options taken ").Append(OptionsTaken.Count).Append(", encounter results taken ").Append(ResultsTaken.Count).Append(", flags set ").Append(FlagsSet.Count);
            return sb.ToString();
        }
    }
}
