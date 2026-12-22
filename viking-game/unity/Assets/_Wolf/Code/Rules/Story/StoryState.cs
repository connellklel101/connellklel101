using System.Collections.Generic;

namespace Wolf.Story
{
    /// <summary>
    /// The whole story state (tech 4.4; the prototype's state object, ENGINE 3). Pure data: it changes only
    /// through <see cref="Effects.Apply"/>, which clamps every value.
    /// </summary>
    public sealed class StoryState
    {
        public readonly int[] FactionValues = new int[Factions.Count];
        public int Name;        // -10..10, + leans Aldric
        public int Oath;        // 0..5
        public int Silver = 20;
        public int Memories;    // 0..12
        public int Xp, Level = 1, SkillPoints;
        public int Hp = 100, MaxHp = 100;
        public string PlayerName = "Aldric";
        public string PlayerAge = "child";
        public string Weapon = "bearded_axe";

        /// <summary>bond.eydis, bond.leofrun, bond.sigtrygg (0..5); trust.wynstan (0..5), trust.cenwulf (0..3).</summary>
        public readonly Dictionary<string, int> Bonds = new Dictionary<string, int>
        {
            { "bond.eydis", 0 }, { "bond.leofrun", 0 }, { "bond.sigtrygg", 0 },
            { "trust.wynstan", 0 }, { "trust.cenwulf", 0 },
        };

        public readonly Dictionary<string, Value> Flags = new Dictionary<string, Value>();
        public readonly Dictionary<string, int> Items = new Dictionary<string, int>();
        public readonly List<string> Codex = new List<string>();
        public bool Replay;
        public StoryState ReturnTo;
        public string HomeHub, SavedPose;
        public float SecondsPlayed;
        public readonly List<string> Transcript = new List<string>();
        public readonly List<string> Completed = new List<string>();
        public readonly List<string> Discovered = new List<string>();
        public void RecordLine(string speaker,string text)
        {
            if(string.IsNullOrWhiteSpace(text))return;
            if(Transcript.Count>=300)Transcript.RemoveAt(0);
            Transcript.Add(string.IsNullOrEmpty(speaker)?text:speaker+"  •  "+text);
        }

        public readonly List<string> Thoughts = new List<string>();
        public readonly List<string> Wounds = new List<string>();
        public readonly HashSet<string> Skills = new HashSet<string>();
        public readonly Dictionary<string, QuestEntry> Quests = new Dictionary<string, QuestEntry>();
        public readonly Dictionary<string, string> HubStates = new Dictionary<string, string>();
        public readonly List<ChoiceRecord> ChoicesLog = new List<ChoiceRecord>();

        /// <summary>Values the host supplies, not story state: difficulty, armour (tech 4.3 "context").</summary>
        public readonly Dictionary<string, string> Context = new Dictionary<string, string>
        {
            { "difficulty", "warrior" }, { "armour", "wool" },
        };

        public int Faction(Faction f) => FactionValues[(int)f];
        public Tier TierOf(Faction f) => Factions.TierOf(FactionValues[(int)f]);

        public Value Flag(string id) => Flags.TryGetValue(id, out var v) ? v : Value.False;
        public bool Has(string item) => Items.TryGetValue(item, out var n) && n > 0;

        /// <summary>aldric at +3 or more, ulfr at -3 or less, between otherwise (story bible 4.5).</summary>
        public string NameBand => Name >= 3 ? "aldric" : Name <= -3 ? "ulfr" : "between";

        /// <summary>The numeric counters conditions can read and effects can change.</summary>
        public bool TryGetCounter(string key, out int value)
        {
            if (Factions.TryParse(key, out var f)) { value = FactionValues[(int)f]; return true; }
            switch (key)
            {
                case "name": value = Name; return true;
                case "oath": value = Oath; return true;
                case "silver": value = Silver; return true;
                case "memories": value = Memories; return true;
                case "xp": value = Xp; return true;
                case "level": value = Level; return true;
                case "hp": value = Hp; return true;
                case "skillpoints": value = SkillPoints; return true;
            }
            return Bonds.TryGetValue(key, out value);
        }

        /// <summary>Whether conditions and effects may use this name as a counter (a fixed set, not this state's keys).</summary>
        public static bool IsCounter(string key) =>
            Factions.TryParse(key, out _) || key == "name" || key == "oath" || key == "silver" || key == "memories" ||
            key == "xp" || key == "level" || key == "hp" || key == "skillpoints" ||
            key == "bond.eydis" || key == "bond.leofrun" || key == "bond.sigtrygg" || key == "trust.wynstan" || key == "trust.cenwulf";

        /// <summary>The string-valued context names: weapon, nameband, playerName, playerAge, difficulty, armour.</summary>
        public bool TryGetText(string key, out string value)
        {
            switch (key)
            {
                case "weapon": value = Weapon; return true;
                case "nameband": value = NameBand; return true;
                case "playerName": value = PlayerName; return true;
                case "playerAge": value = PlayerAge; return true;
            }
            return Context.TryGetValue(key, out value);
        }
    }

    public sealed class QuestEntry
    {
        public string Status = "active";
        public string Text = "";
    }

    public readonly struct ChoiceRecord
    {
        public readonly string Sequence, LineId;
        public readonly int Option;
        public ChoiceRecord(string sequence, string lineId, int option) { Sequence = sequence; LineId = lineId; Option = option; }
    }
}
