using System;
using System.Collections.Generic;

namespace Wolf.Story
{
    public enum EffectKind { Counter, Flag, Item, Codex, Thought, Quest, Player, Wound, Skill }

    /// <summary>One change that happened, for toasts, hints, telemetry and the event bus (tech 4.3).</summary>
    public readonly struct EffectResult
    {
        public readonly EffectKind Kind;
        public readonly string Key;    // kin, bond.eydis, the flag, item, codex or quest id, weapon …
        public readonly int Delta;     // what was really applied, after clamping
        public readonly int Now;       // the counter's or item count's new value
        public readonly string Text;   // flag value, quest status, thought text, player field value

        public EffectResult(EffectKind kind, string key, int delta, int now, string text = null)
        {
            Kind = kind; Key = key; Delta = delta; Now = now; Text = text;
        }

        public override string ToString() => Kind + " " + Key + (Delta != 0 ? (Delta > 0 ? " +" : " ") + Delta : "") + (Text != null ? " " + Text : "");
    }

    /// <summary>
    /// Compiled effects (tech 4.3): <c>kin +10; name -1; oath +1; bond.eydis +1; set f; set f = 2; clear f;
    /// give charter; take charter 2; codex sigtrygg; thought "…"; quest sq_x active "…"; playerName Ulfr;
    /// playerAge adult; weapon dane_axe; xp +30; skillpoint +1 "…"; hp -10; wound bleeding; skill id</c>.
    /// <see cref="Apply"/> is the only way story state changes, and it clamps every value.
    /// </summary>
    public sealed class Effects
    {
        readonly List<Op> _ops;
        public readonly string Source;

        Effects(List<Op> ops, string source) { _ops = ops; Source = source; }

        public int Count => _ops.Count;

        public static Effects Parse(string text)
        {
            var ops = new List<Op>();
            var lx = new Lexer(text);
            while (!lx.AtEnd)
            {
                if (lx.Accept(";")) continue;
                ops.Add(ParseOne(lx));
                if (!lx.AtEnd) lx.Expect(";");
            }
            return new Effects(ops, text ?? "");
        }

        public List<EffectResult> Apply(StoryState s)
        {
            var results = new List<EffectResult>(_ops.Count);
            foreach (var op in _ops) op.Apply(s, results);
            return results;
        }

        /// <summary>Flags these effects set or clear (for the validator and the bot's static checks).</summary>
        public IEnumerable<string> FlagsWritten()
        {
            foreach (var op in _ops) if (op is SetFlag f) yield return f.Id;
        }

        public override string ToString() => Source;

        // ---- parsing ----

        static Op ParseOne(Lexer lx)
        {
            string word = lx.ExpectIdent();
            switch (word)
            {
                case "set":
                {
                    string id = lx.ExpectIdent();
                    if (!lx.Accept("=")) return new SetFlag(id, Value.True);
                    return new SetFlag(id, ReadLiteral(lx));
                }
                case "clear": return new SetFlag(lx.ExpectIdent(), Value.False);
                case "give":
                case "take":
                {
                    string id = lx.ExpectIdent();
                    int n = lx.Peek.Kind == Tok.Number ? lx.Next().N : 1;
                    return new ItemOp(id, word == "give" ? n : -n);
                }
                case "codex": return new ListOp(EffectKind.Codex, lx.ExpectIdent());
                case "skill": return new ListOp(EffectKind.Skill, lx.ExpectIdent());
                case "wound": return new ListOp(EffectKind.Wound, lx.ExpectIdent());
                case "thought":
                {
                    var t = lx.Next();
                    if (t.Kind != Tok.Text) throw lx.Error("thought needs \"text\"");
                    return new ListOp(EffectKind.Thought, t.S);
                }
                case "quest":
                {
                    string id = lx.ExpectIdent();
                    string status = lx.ExpectIdent();
                    if (status != "active" && status != "done" && status != "failed") throw lx.Error("quest status must be active, done or failed");
                    string text = lx.Peek.Kind == Tok.Text ? lx.Next().S : null;
                    return new QuestOp(id, status, text);
                }
                case "playerName":
                case "playerAge":
                case "weapon":
                {
                    string v = lx.ExpectIdent();
                    if (word == "playerAge" && v != "child" && v != "teen" && v != "adult") throw lx.Error("playerAge must be child, teen or adult");
                    return new PlayerOp(word, v);
                }
            }

            string counter = word == "skillpoint" ? "skillpoints" : word;
            if (!StoryState.IsCounter(counter)) throw lx.Error("unknown effect '" + word + "'");
            int sign;
            if (lx.Accept("+")) sign = 1;
            else if (lx.Accept("-")) sign = -1;
            else throw lx.Error(word + " needs +N or -N");
            var num = lx.Next();
            if (num.Kind != Tok.Number) throw lx.Error(word + " needs a number");
            if (word == "skillpoint" && lx.Peek.Kind == Tok.Text) lx.Next(); // the reason is for the journal only
            return new Delta(counter, sign * num.N);
        }

        static Value ReadLiteral(Lexer lx)
        {
            if (lx.Accept("-"))
            {
                var n = lx.Next();
                if (n.Kind != Tok.Number) throw lx.Error("expected a number after '-'");
                return Value.Of(-n.N);
            }
            var t = lx.Next();
            switch (t.Kind)
            {
                case Tok.Number: return Value.Of(t.N);
                case Tok.Text: return Value.Of(t.S);
                case Tok.Ident when t.S == "true": return Value.True;
                case Tok.Ident when t.S == "false": return Value.False;
            }
            throw lx.Error("expected a number, \"text\", true or false but found " + t);
        }

        // ---- operations ----

        abstract class Op
        {
            public abstract void Apply(StoryState s, List<EffectResult> into);
        }

        sealed class Delta : Op
        {
            readonly string _key;
            readonly int _by;
            public Delta(string key, int by) { _key = key; _by = by; }

            public override void Apply(StoryState s, List<EffectResult> into)
            {
                s.TryGetCounter(_key, out int old);
                int now = Clamp(s, _key, old + _by);
                Set(s, _key, now);
                into.Add(new EffectResult(EffectKind.Counter, _key, now - old, now));
            }

            /// <summary>Ranges from tech 4.3 and 4.4; bonds and trust clamp on every write (audit pass 2, F06).</summary>
            static int Clamp(StoryState s, string key, int v)
            {
                if (Factions.TryParse(key, out _)) return Math.Max(Factions.Min, Math.Min(Factions.Max, v));
                switch (key)
                {
                    case "name": return Math.Max(-10, Math.Min(10, v));
                    case "oath": return Math.Max(0, Math.Min(5, v));
                    case "memories": return Math.Max(0, Math.Min(12, v));
                    case "hp": return Math.Max(1, Math.Min(s.MaxHp, v));
                    case "level": return Math.Max(1, v);
                    case "trust.cenwulf": return Math.Max(0, Math.Min(3, v));
                }
                if (key.StartsWith("bond.") || key.StartsWith("trust.")) return Math.Max(0, Math.Min(5, v));
                return Math.Max(0, v); // silver, xp, skillpoints
            }

            static void Set(StoryState s, string key, int v)
            {
                if (Factions.TryParse(key, out var f)) { s.FactionValues[(int)f] = v; return; }
                switch (key)
                {
                    case "name": s.Name = v; return;
                    case "oath": s.Oath = v; return;
                    case "silver": s.Silver = v; return;
                    case "memories": s.Memories = v; return;
                    case "xp": s.Xp = v; return;
                    case "level": s.Level = v; return;
                    case "hp": s.Hp = v; return;
                    case "skillpoints": s.SkillPoints = v; return;
                }
                s.Bonds[key] = v;
            }
        }

        sealed class SetFlag : Op
        {
            public readonly string Id;
            readonly Value _v;
            public SetFlag(string id, Value v) { Id = id; _v = v; }

            public override void Apply(StoryState s, List<EffectResult> into)
            {
                s.Flags[Id] = _v;
                into.Add(new EffectResult(EffectKind.Flag, Id, 0, _v.Kind == ValueKind.Text ? 0 : _v.Int, _v.ToString()));
            }
        }

        sealed class ItemOp : Op
        {
            readonly string _id;
            readonly int _by;
            public ItemOp(string id, int by) { _id = id; _by = by; }

            public override void Apply(StoryState s, List<EffectResult> into)
            {
                s.Items.TryGetValue(_id, out int old);
                int now = Math.Max(0, old + _by);
                if (now == 0) s.Items.Remove(_id); else s.Items[_id] = now;
                into.Add(new EffectResult(EffectKind.Item, _id, now - old, now));
            }
        }

        sealed class ListOp : Op
        {
            readonly EffectKind _kind;
            readonly string _id;
            public ListOp(EffectKind kind, string id) { _kind = kind; _id = id; }

            public override void Apply(StoryState s, List<EffectResult> into)
            {
                bool added;
                switch (_kind)
                {
                    case EffectKind.Skill: added = s.Skills.Add(_id); break;
                    default:
                        var list = _kind == EffectKind.Codex ? s.Codex : _kind == EffectKind.Thought ? s.Thoughts : s.Wounds;
                        added = !list.Contains(_id);
                        if (added) list.Add(_id);
                        break;
                }
                if (added) into.Add(new EffectResult(_kind, _id, 1, 1, _kind == EffectKind.Thought ? _id : null));
            }
        }

        sealed class QuestOp : Op
        {
            readonly string _id, _status, _text;
            public QuestOp(string id, string status, string text) { _id = id; _status = status; _text = text; }

            public override void Apply(StoryState s, List<EffectResult> into)
            {
                if (!s.Quests.TryGetValue(_id, out var q)) s.Quests[_id] = q = new QuestEntry();
                q.Status = _status;
                if (_text != null) q.Text = _text;
                into.Add(new EffectResult(EffectKind.Quest, _id, 0, 0, _status));
            }
        }

        sealed class PlayerOp : Op
        {
            readonly string _field, _v;
            public PlayerOp(string field, string v) { _field = field; _v = v; }

            public override void Apply(StoryState s, List<EffectResult> into)
            {
                if (_field == "playerName") s.PlayerName = _v;
                else if (_field == "playerAge") s.PlayerAge = _v;
                else s.Weapon = _v;
                into.Add(new EffectResult(EffectKind.Player, _field, 0, 0, _v));
            }
        }
    }
}
