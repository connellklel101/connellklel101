using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Wolf.Story;

namespace Wolf.Save
{
    /// <summary>Where a load resumes: the checkpoint or Saga sequence the state was saved at the start of (tech 4.5).</summary>
    public sealed class ResumePoint
    {
        public string Kind = "sequence";   // checkpoint | sequence | hub
        public string Id = "";
        public string Sequence = "";
        public string Scene = "";
        public string Spawn = "";
    }

    /// <summary>
    /// One save slot (tech 4.5, schema 1): a header, the settings at save, and the story state as it was at the
    /// start of <see cref="Resume"/>. Sections not built yet (player, world, playtime) are carried through
    /// untouched, so a save written by a later build loses nothing when this one rewrites it.
    /// </summary>
    public sealed class SaveGame
    {
        public const int Schema = 1;
        public const string GameId = "wolf-of-two-bloods";

        public string Build = "0.0.0";
        public string Unity = "";
        public string Slot = "auto_1";
        public string Kind = "checkpoint";
        public string SavedAtUtc = "";
        public string Chapter = "";
        public string LastHub = "";
        public ResumePoint Resume = new ResumePoint();
        public StoryState Story = new StoryState();

        /// <summary>Sections this build does not read yet, kept as read.</summary>
        public readonly JsonObject Other = new JsonObject();

        public string ToJson()
        {
            var body = Body();
            string bodyText = Json.Write(body);
            var header = new JsonObject
            {
                ["schema"] = (long)Schema,
                ["game"] = GameId,
                ["build"] = Build,
                ["unity"] = Unity,
                ["slot"] = Slot,
                ["kind"] = Kind,
                ["savedAtUtc"] = SavedAtUtc,
                ["chapterTitleKey"] = Chapter.Length > 0 ? "chap_" + Chapter + ".title" : "",
                ["checksum"] = "sha256:" + Sha256(bodyText),
            };
            // The header first, then the body's own text, so the checksum covers exactly what is on disk.
            return "{\"header\":" + Json.Write(header) + "," + bodyText.Substring(1);
        }

        /// <summary>Reads a save. Throws <see cref="SaveException"/> on a bad checksum, another game, or a newer schema.</summary>
        public static SaveGame FromJson(string text)
        {
            if (!(Json.Read(text) is JsonObject root)) throw new SaveException("not a save file");
            var header = root.Obj("header");
            if (header.Str("game") != GameId) throw new SaveException("not a Wolf of Two Bloods save");
            int schema = header.Int("schema");
            if (schema > Schema) throw new SaveException("this save is from a newer version of the game (schema " + schema + ")");
            if (schema < 1) throw new SaveException("unknown save schema " + schema);

            var body = new JsonObject();
            foreach (var key in root.Keys) if (key != "header") body[key] = root[key];
            if (header.Str("checksum") != "sha256:" + Sha256(Json.Write(body))) throw new SaveException("the save is damaged (checksum)");

            var save = new SaveGame
            {
                Build = header.Str("build"),
                Unity = header.Str("unity"),
                Slot = header.Str("slot"),
                Kind = header.Str("kind"),
                SavedAtUtc = header.Str("savedAtUtc"),
            };
            foreach (var key in body.Keys) if (key != "story") save.Other[key] = body[key];
            save.ReadStory(body.Obj("story"));
            return save;
        }

        JsonObject Body()
        {
            var body = new JsonObject();
            body["story"] = WriteStory();
            for (int i = 0; i < Other.Count; i++) if (Other.KeyAt(i) != "story") body[Other.KeyAt(i)] = Other.ValueAt(i);
            return body;
        }

        JsonObject WriteStory()
        {
            var s = Story;
            var factions = new JsonObject();
            for (int i = 0; i < Factions.Count; i++) factions[Factions.Key((Faction)i)] = (long)s.FactionValues[i];

            var bond = new JsonObject();
            var trust = new JsonObject();
            foreach (var kv in Sorted(s.Bonds))
            {
                if (kv.Key.StartsWith("bond.")) bond[kv.Key.Substring(5)] = (long)kv.Value;
                else trust[kv.Key.Substring(6)] = (long)kv.Value;
            }

            var flags = new JsonObject();
            foreach (var kv in Sorted(s.Flags))
                flags[kv.Key] = kv.Value.Kind == ValueKind.Text ? (object)kv.Value.Text
                              : kv.Value.Kind == ValueKind.Bool ? (object)kv.Value.Truthy : (long)kv.Value.Int;

            var items = new JsonObject();
            foreach (var kv in Sorted(s.Items)) items[kv.Key] = (long)kv.Value;

            var quests = new JsonObject();
            foreach (var kv in Sorted(s.Quests)) quests[kv.Key] = new JsonObject { ["status"] = kv.Value.Status, ["text"] = kv.Value.Text };

            var hubStates = new JsonObject();
            foreach (var kv in Sorted(s.HubStates)) hubStates[kv.Key] = kv.Value;

            var skills = new List<string>(s.Skills);
            skills.Sort(StringComparer.Ordinal);

            var log = new List<object>();
            foreach (var c in s.ChoicesLog) log.Add(new JsonObject { ["seq"] = c.Sequence, ["line"] = c.LineId, ["option"] = (long)c.Option });

            return new JsonObject
            {
                ["chapter"] = Chapter,
                ["resume"] = new JsonObject
                {
                    ["kind"] = Resume.Kind, ["id"] = Resume.Id, ["sequence"] = Resume.Sequence,
                    ["scene"] = Resume.Scene, ["spawn"] = Resume.Spawn,
                },
                ["lastHub"] = LastHub,
                ["hubStates"] = hubStates,
                ["playerName"] = s.PlayerName,
                ["playerAge"] = s.PlayerAge,
                ["weapon"] = s.Weapon,
                ["factions"] = factions,
                ["name"] = (long)s.Name,
                ["oath"] = (long)s.Oath,
                ["silver"] = (long)s.Silver,
                ["bond"] = bond,
                ["trust"] = trust,
                ["memories"] = (long)s.Memories,
                ["xp"] = (long)s.Xp,
                ["level"] = (long)s.Level,
                ["skillPoints"] = (long)s.SkillPoints,
                ["hp"] = (long)s.Hp,
                ["maxHp"] = (long)s.MaxHp,
                ["flags"] = flags,
                ["items"] = items,
                ["codex"] = new List<string>(s.Codex),
                ["secondsPlayed"] = (long)s.SecondsPlayed,
                ["transcript"] = new List<string>(s.Transcript),
                ["completedObjectives"] = new List<string>(s.Completed),
                ["discovered"] = new List<string>(s.Discovered),
                ["thoughts"] = new List<string>(s.Thoughts),
                ["wounds"] = new List<string>(s.Wounds),
                ["skills"] = skills,
                ["quests"] = quests,
                ["choicesLog"] = log,
            };
        }

        void ReadStory(JsonObject o)
        {
            var s = Story = new StoryState();
            Chapter = o.Str("chapter");
            LastHub = o.Str("lastHub");
            var r = o.Obj("resume");
            Resume = new ResumePoint { Kind = r.Str("kind", "sequence"), Id = r.Str("id"), Sequence = r.Str("sequence"), Scene = r.Str("scene"), Spawn = r.Str("spawn") };
            var hubStates = o.Obj("hubStates");
            foreach (var k in hubStates.Keys) s.HubStates[k] = hubStates.Str(k);

            s.PlayerName = o.Str("playerName", s.PlayerName);
            s.PlayerAge = o.Str("playerAge", s.PlayerAge);
            s.Weapon = o.Str("weapon", s.Weapon);
            var factions = o.Obj("factions");
            for (int i = 0; i < Factions.Count; i++)
                s.FactionValues[i] = Clamp(factions.Int(Factions.Key((Faction)i)), Factions.Min, Factions.Max);
            // Clamp on load too: a hand-edited or older save can never put a meter out of range (tech 4.3).
            s.Name = Clamp(o.Int("name"), -10, 10);
            s.Oath = Clamp(o.Int("oath"), 0, 5);
            s.Silver = Math.Max(0, o.Int("silver", s.Silver));
            s.Memories = Clamp(o.Int("memories"), 0, 12);
            s.Xp = Math.Max(0, o.Int("xp"));
            s.Level = Math.Max(1, o.Int("level", 1));
            s.SkillPoints = Math.Max(0, o.Int("skillPoints"));
            s.MaxHp = Math.Max(1, o.Int("maxHp", 100));
            s.Hp = Clamp(o.Int("hp", s.MaxHp), 1, s.MaxHp);

            var bond = o.Obj("bond");
            foreach (var k in bond.Keys) s.Bonds["bond." + k] = Clamp(bond.Int(k), 0, 5);
            var trust = o.Obj("trust");
            foreach (var k in trust.Keys) s.Bonds["trust." + k] = Clamp(trust.Int(k), 0, k == "cenwulf" ? 3 : 5);

            var flags = o.Obj("flags");
            foreach (var k in flags.Keys)
            {
                switch (flags[k])
                {
                    case bool b: s.Flags[k] = Value.Of(b); break;
                    case long n: s.Flags[k] = Value.Of((int)n); break;
                    case string text: s.Flags[k] = Value.Of(text); break;
                }
            }
            var items = o.Obj("items");
            foreach (var k in items.Keys) if (items.Int(k) > 0) s.Items[k] = items.Int(k);
            foreach (var v in o.List("codex")) if (v is string id) s.Codex.Add(id);
            s.SecondsPlayed = System.Math.Max(0,o.Int("secondsPlayed"));
            foreach(var v in o.List("transcript"))if(v is string line)s.RecordLine(null,line);
            foreach(var v in o.List("completedObjectives"))if(v is string goal)s.Completed.Add(goal);
            foreach(var v in o.List("discovered"))if(v is string place)s.Discovered.Add(place);
            foreach (var v in o.List("thoughts")) if (v is string id) s.Thoughts.Add(id);
            foreach (var v in o.List("wounds")) if (v is string id) s.Wounds.Add(id);
            foreach (var v in o.List("skills")) if (v is string id) s.Skills.Add(id);
            var quests = o.Obj("quests");
            foreach (var k in quests.Keys)
            {
                var q = quests.Obj(k);
                s.Quests[k] = new QuestEntry { Status = q.Str("status", "active"), Text = q.Str("text") };
            }
            foreach (var v in o.List("choicesLog"))
                if (v is JsonObject c) s.ChoicesLog.Add(new ChoiceRecord(c.Str("seq"), c.Str("line"), c.Int("option")));
        }

        static int Clamp(int v, int lo, int hi) => Math.Max(lo, Math.Min(hi, v));

        static List<KeyValuePair<string, T>> Sorted<T>(Dictionary<string, T> d)
        {
            var list = new List<KeyValuePair<string, T>>(d);
            list.Sort((a, b) => string.CompareOrdinal(a.Key, b.Key));
            return list;
        }

        static string Sha256(string text)
        {
            using (var sha = SHA256.Create())
            {
                var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(text));
                var sb = new StringBuilder(64);
                foreach (byte b in hash) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }

    public sealed class SaveException : Exception
    {
        public SaveException(string message) : base(message) { }
    }
}
