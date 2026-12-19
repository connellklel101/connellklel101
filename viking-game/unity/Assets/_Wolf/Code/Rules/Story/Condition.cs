using System.Collections.Generic;

namespace Wolf.Story
{
    /// <summary>
    /// A compiled condition (tech 4.3): flags, !, &amp;&amp;, ||, parentheses, counters compared with
    /// == != &lt; &lt;= &gt; &gt;=, tier(f), nameband, has(item), skill(id), has_capstone(id), hubstate(place),
    /// count(flag, …), and the context names weapon, difficulty, armour, playerName, playerAge.
    /// Parse once, test many times.
    /// </summary>
    public sealed class Condition
    {
        readonly Expr _root;
        public readonly string Source;

        Condition(Expr root, string source) { _root = root; Source = source; }

        /// <summary>Empty or null text is "always true", as an absent prototype condition.</summary>
        public static Condition Parse(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return new Condition(new Lit(Value.True), "");
            var lx = new Lexer(text);
            var root = ParseOr(lx);
            if (!lx.AtEnd) throw lx.Error("unexpected " + lx.Peek);
            return new Condition(root, text);
        }

        public bool Test(StoryState s) => _root.Eval(s).V.Truthy;

        /// <summary>Flags the condition reads (for the validator and the bot's static checks).</summary>
        public IEnumerable<string> FlagsRead()
        {
            var list = new List<string>();
            _root.Flags(list);
            return list;
        }

        public override string ToString() => Source;

        // ---- parsing ----

        static Expr ParseOr(Lexer lx)
        {
            var e = ParseAnd(lx);
            while (lx.Accept("||")) e = new Bin("||", e, ParseAnd(lx));
            return e;
        }

        static Expr ParseAnd(Lexer lx)
        {
            var e = ParseNot(lx);
            while (lx.Accept("&&")) e = new Bin("&&", e, ParseNot(lx));
            return e;
        }

        static Expr ParseNot(Lexer lx)
        {
            if (lx.Accept("!")) return new Not(ParseNot(lx));
            return ParseCmp(lx);
        }

        static Expr ParseCmp(Lexer lx)
        {
            var left = ParsePrimary(lx);
            var t = lx.Peek;
            if (t.Kind == Tok.Op && (t.S == "==" || t.S == "!=" || t.S == "<" || t.S == "<=" || t.S == ">" || t.S == ">="))
            {
                lx.Next();
                var right = ParsePrimary(lx);
                // A bare name on the right that is no counter or context name is a symbol: weapon == dane_axe.
                if (right is Name n && !n.IsKnown) right = new Lit(Value.Of(n.Id));
                var c = new Cmp(t.S, left, right);
                c.Check(lx);
                return c;
            }
            return left;
        }

        static Expr ParsePrimary(Lexer lx)
        {
            if (lx.Accept("("))
            {
                var e = ParseOr(lx);
                lx.Expect(")");
                return e;
            }
            if (lx.Accept("-"))
            {
                var num = lx.Next();
                if (num.Kind != Tok.Number) throw lx.Error("expected a number after '-'");
                return new Lit(Value.Of(-num.N));
            }
            var t = lx.Next();
            switch (t.Kind)
            {
                case Tok.Number: return new Lit(Value.Of(t.N));
                case Tok.Text: return new Lit(Value.Of(t.S));
                case Tok.Ident:
                    if (t.S == "true") return new Lit(Value.True);
                    if (t.S == "false") return new Lit(Value.False);
                    if (lx.Accept("(")) return ParseCall(t.S, lx);
                    return new Name(t.S);
            }
            throw lx.Error("unexpected " + t);
        }

        static Expr ParseCall(string fn, Lexer lx)
        {
            var args = new List<string>();
            if (!lx.Accept(")"))
            {
                do args.Add(lx.ExpectIdent()); while (lx.Accept(","));
                lx.Expect(")");
            }
            switch (fn)
            {
                case "tier":
                    if (args.Count != 1 || !Factions.TryParse(args[0], out var f)) throw lx.Error("tier() needs one faction key");
                    return new TierCall(f);
                case "has":
                case "skill":
                case "has_capstone":
                case "hubstate":
                    if (args.Count != 1) throw lx.Error(fn + "() needs one id");
                    return new Call(fn, args);
                case "count":
                    if (args.Count == 0) throw lx.Error("count() needs at least one flag");
                    return new Call(fn, args);
            }
            throw lx.Error("unknown function " + fn + "()");
        }

        // ---- evaluation ----

        /// <summary>A value plus, for ordered words (tiers, difficulty), the scale it is read on.</summary>
        readonly struct Operand
        {
            public readonly Value V;
            public readonly string Scale;
            public Operand(Value v, string scale = null) { V = v; Scale = scale; }
        }

        /// <summary>The position of an ordered word on its scale, or -1.</summary>
        static int ScaleIndex(string scale, string word)
        {
            if (scale == "tier")
            {
                for (int i = 0; i <= (int)Tier.Sworn; i++)
                    if (Factions.TierId((Tier)i) == word) return i;
                return -1;
            }
            if (scale == "difficulty")
            {
                switch (word)
                {
                    case "skald": return 0;
                    case "warrior": return 1;
                    case "berserker": return 2;
                    case "valhalla": return 3;
                }
            }
            return -1;
        }

        abstract class Expr
        {
            public abstract Operand Eval(StoryState s);
            public virtual void Flags(List<string> into) { }
        }

        sealed class Lit : Expr
        {
            readonly Value _v;
            public Lit(Value v) { _v = v; }
            public Value V => _v;
            public override Operand Eval(StoryState s) => new Operand(_v);
        }

        sealed class Name : Expr
        {
            public readonly string Id;
            public Name(string id) { Id = id; }

            /// <summary>A counter or context name; anything else is read as a flag.</summary>
            public bool IsKnown => StoryState.IsCounter(Id) || IsText(Id);

            static bool IsText(string id) =>
                id == "weapon" || id == "nameband" || id == "playerName" || id == "playerAge" || id == "difficulty" || id == "armour";

            public override Operand Eval(StoryState s)
            {
                if (s.TryGetCounter(Id, out int n)) return new Operand(Value.Of(n));
                if (s.TryGetText(Id, out string text)) return new Operand(Value.Of(text), Id == "difficulty" ? "difficulty" : null);
                return new Operand(s.Flag(Id));
            }

            public override void Flags(List<string> into) { if (!IsKnown) into.Add(Id); }
        }

        sealed class Not : Expr
        {
            readonly Expr _e;
            public Not(Expr e) { _e = e; }
            public override Operand Eval(StoryState s) => new Operand(Value.Of(!_e.Eval(s).V.Truthy));
            public override void Flags(List<string> into) => _e.Flags(into);
        }

        sealed class Bin : Expr
        {
            readonly string _op;
            readonly Expr _a, _b;
            public Bin(string op, Expr a, Expr b) { _op = op; _a = a; _b = b; }

            public override Operand Eval(StoryState s)
            {
                bool a = _a.Eval(s).V.Truthy;
                bool r = _op == "&&" ? a && _b.Eval(s).V.Truthy : a || _b.Eval(s).V.Truthy;
                return new Operand(Value.Of(r));
            }

            public override void Flags(List<string> into) { _a.Flags(into); _b.Flags(into); }
        }

        sealed class Cmp : Expr
        {
            readonly string _op;
            readonly Expr _a, _b;
            public Cmp(string op, Expr a, Expr b) { _op = op; _a = a; _b = b; }

            /// <summary>An ordered word that is not on its scale is a typo: refuse it at parse time.</summary>
            public void Check(Lexer lx)
            {
                string scale = _a is TierCall ? "tier" : _a is Name n && n.Id == "difficulty" ? "difficulty" : null;
                if (scale != null && _b is Lit lit && lit.V.Kind == ValueKind.Text && ScaleIndex(scale, lit.V.Text) < 0)
                    throw lx.Error("'" + lit.V.Text + "' is not a " + scale);
            }

            public override Operand Eval(StoryState s)
            {
                var a = _a.Eval(s);
                var b = _b.Eval(s);
                string scale = a.Scale ?? b.Scale;
                int x, y;
                if (scale != null)
                {
                    x = a.V.Kind == ValueKind.Text ? ScaleIndex(scale, a.V.Text) : a.V.Int;
                    y = b.V.Kind == ValueKind.Text ? ScaleIndex(scale, b.V.Text) : b.V.Int;
                }
                else if (a.V.Kind == ValueKind.Text || b.V.Kind == ValueKind.Text)
                {
                    bool eq = a.V.Kind == ValueKind.Text && b.V.Kind == ValueKind.Text && a.V.Text == b.V.Text;
                    return new Operand(Value.Of(_op == "==" ? eq : _op == "!=" ? !eq : false));
                }
                else { x = a.V.Int; y = b.V.Int; }

                bool r;
                switch (_op)
                {
                    case "==": r = x == y; break;
                    case "!=": r = x != y; break;
                    case "<": r = x < y; break;
                    case "<=": r = x <= y; break;
                    case ">": r = x > y; break;
                    default: r = x >= y; break;
                }
                return new Operand(Value.Of(r));
            }

            public override void Flags(List<string> into) { _a.Flags(into); _b.Flags(into); }
        }

        sealed class TierCall : Expr
        {
            readonly Faction _f;
            public TierCall(Faction f) { _f = f; }
            public override Operand Eval(StoryState s) => new Operand(Value.Of((int)s.TierOf(_f)), "tier");
        }

        sealed class Call : Expr
        {
            readonly string _fn;
            readonly List<string> _args;
            public Call(string fn, List<string> args) { _fn = fn; _args = args; }

            public override Operand Eval(StoryState s)
            {
                switch (_fn)
                {
                    case "has": return new Operand(Value.Of(s.Has(_args[0])));
                    case "skill":
                    case "has_capstone": return new Operand(Value.Of(s.Skills.Contains(_args[0])));
                    case "hubstate": return new Operand(Value.Of(s.HubStates.TryGetValue(_args[0], out var st) ? st : ""));
                    default:
                        int n = 0;
                        foreach (var id in _args) if (s.Flag(id).Truthy) n++;
                        return new Operand(Value.Of(n));
                }
            }

            public override void Flags(List<string> into) { if (_fn == "count") into.AddRange(_args); }
        }
    }
}
