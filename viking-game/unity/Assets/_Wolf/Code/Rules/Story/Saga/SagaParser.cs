using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Wolf.Story
{
    /// <summary>
    /// Reads Saga Script text (tech 7 and the format contract) into a <see cref="SagaFile"/>. Errors are collected
    /// in <see cref="SagaFile.Errors"/>, never thrown; conditions and effects are compiled with
    /// <see cref="Condition.Parse"/> and <see cref="Effects.Parse"/>.
    /// </summary>
    public static class SagaParser
    {
        public const string Reserved = " think choice if elif else goto call return encounter cutscene beat hub checkpoint chapter quest end ";
        public const string StageKinds = " stage cam music sfx amb anim look move ";
        public const string EncounterKinds = " combat holmgang stealth shieldwall battle minigame chase tail ";

        public static bool IsReserved(string word) => In(Reserved, word);

        static bool In(string list, string word) => word.Length > 0 && word.IndexOf(' ') < 0 && list.IndexOf(" " + word + " ", StringComparison.Ordinal) >= 0;

        public static SagaFile Parse(string text, string fileName)
        {
            var file = new SagaFile(fileName ?? "");
            new Reader(file, text ?? "").Run();
            return file;
        }

        /// <summary>[a-z][a-z0-9_]*: sequence ids.</summary>
        public static bool IsSeqId(string s)
        {
            if (string.IsNullOrEmpty(s) || s[0] < 'a' || s[0] > 'z') return false;
            foreach (char c in s) if (!(c >= 'a' && c <= 'z' || c >= '0' && c <= '9' || c == '_')) return false;
            return true;
        }

        /// <summary>[a-z_][a-z0-9_]*: speakers.</summary>
        static bool IsSpeaker(string s)
        {
            if (string.IsNullOrEmpty(s) || !(s[0] == '_' || s[0] >= 'a' && s[0] <= 'z')) return false;
            foreach (char c in s) if (!(c >= 'a' && c <= 'z' || c >= '0' && c <= '9' || c == '_')) return false;
            return true;
        }

        /// <summary>Other ids (encounters, cutscenes, line ids, places): letters, digits, _ . -</summary>
        static bool IsWord(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            foreach (char c in s) if (!(char.IsLetterOrDigit(c) || c == '_' || c == '.' || c == '-')) return false;
            return true;
        }

        /// <summary>"\n" is a newline and "\\" a backslash; any other backslash stays as written.</summary>
        public static string Unescape(string s)
        {
            if (s.IndexOf('\\') < 0) return s;
            var sb = new StringBuilder(s.Length);
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '\\' && i + 1 < s.Length && (s[i + 1] == 'n' || s[i + 1] == '\\'))
                {
                    sb.Append(s[i + 1] == 'n' ? '\n' : '\\');
                    i++;
                }
                else sb.Append(s[i]);
            }
            return sb.ToString();
        }

        sealed class Bad : Exception
        {
            public Bad(string message) : base(message) { }
        }

        struct Src
        {
            public int No, Level;
            public string Text;
            public bool IsHeader => Text.StartsWith("===", StringComparison.Ordinal);
        }

        struct Word
        {
            public string Text;
            public bool Quoted;
        }

        sealed class Reader
        {
            readonly SagaFile _file;
            readonly List<Src> _lines = new List<Src>();
            int _at;

            public Reader(SagaFile file, string text)
            {
                _file = file;
                var raw = text.Split('\n');
                for (int i = 0; i < raw.Length; i++)
                {
                    string l = raw[i].TrimEnd('\r');
                    if (i == 0 && l.Length > 0 && l[0] == '\uFEFF') l = l.Substring(1);
                    int sp = 0;
                    bool tab = false;
                    while (sp < l.Length && (l[sp] == ' ' || l[sp] == '\t')) { if (l[sp] == '\t') tab = true; sp++; }
                    string body = l.Substring(sp).TrimEnd();
                    if (body.Length == 0 || body.StartsWith("//", StringComparison.Ordinal)) continue;
                    if (tab) { Error(i + 1, "tabs are not allowed in indentation (use 4 spaces)"); continue; }
                    if (sp % 4 != 0) { Error(i + 1, "indentation must be a multiple of 4 spaces"); continue; }
                    _lines.Add(new Src { No = i + 1, Level = sp / 4, Text = body });
                }
            }

            void Error(int line, string message) => _file.Errors.Add(new SagaError(_file.Name, line, message));

            public void Run()
            {
                while (_at < _lines.Count)
                {
                    var ln = _lines[_at++];
                    if (!ln.IsHeader) { Error(ln.No, "statement outside a sequence (expected '=== id')"); continue; }
                    if (ln.Level != 0) Error(ln.No, "a sequence header must start at column 0");
                    var seq = new SagaSequence { File = _file.Name, Line = ln.No };
                    try { Header(ln, seq); }
                    catch (Bad e) { Error(ln.No, e.Message); }
                    Block(seq.Body, 0);
                    if (seq.Body.Count == 0) Error(ln.No, "sequence " + seq.Id + " is empty");
                    if (seq.Id != null) _file.Sequences.Add(seq);
                }
            }

            static void Header(Src ln, SagaSequence seq)
            {
                var words = Words(ln.Text.Substring(3));
                if (words.Count == 0 || words[0].Quoted || !IsSeqId(words[0].Text)) throw new Bad("sequence id must match [a-z][a-z0-9_]*");
                seq.Id = words[0].Text;
                var seen = new HashSet<string>();
                for (int i = 1; i < words.Count; i++)
                {
                    Pair(words[i], out string k, out string v);
                    if (!seen.Add(k)) throw new Bad("sequence key '" + k + "' given twice");
                    if (k == "place") seq.Place = v;
                    else if (k == "checkpoint") seq.Checkpoint = v;
                    else if (k == "music") seq.Music = v;
                    else throw new Bad("unknown sequence key '" + k + "' (place, checkpoint, music)");
                }
            }

            /// <summary>Reads statements at exactly <paramref name="level"/> until a shallower line or a header.</summary>
            void Block(List<SagaStatement> into, int level)
            {
                while (_at < _lines.Count)
                {
                    var ln = _lines[_at];
                    if (ln.IsHeader || ln.Level < level) return;
                    if (ln.Level > level)
                    {
                        Error(ln.No, "unexpected indentation");
                        SkipChildren(level);
                        continue;
                    }
                    _at++;
                    var st = Statement(ln);
                    if (st != null) into.Add(st);
                }
            }

            void SkipChildren(int level)
            {
                while (_at < _lines.Count && !_lines[_at].IsHeader && _lines[_at].Level > level) _at++;
            }

            SagaStatement Statement(Src ln)
            {
                try
                {
                    var st = Parse(ln);
                    if (st != null) st.Line = ln.No;
                    return st;
                }
                catch (Bad e) { Error(ln.No, e.Message); }
                catch (GrammarException e) { Error(ln.No, e.Message); }
                SkipChildren(ln.Level);
                return null;
            }

            SagaStatement Parse(Src ln)
            {
                string t = ln.Text;
                if (t[0] == '[') return Stage(t);
                if (t[0] == '{')
                {
                    if (t[t.Length - 1] != '}') throw new Bad("effects must end with '}'");
                    return new EffectsStatement { Effects = Effects.Parse(t.Substring(1, t.Length - 2)) };
                }
                if (t.StartsWith("->", StringComparison.Ordinal)) throw new Bad("option outside a choice");

                string word = LeadingWord(t);
                string rest = t.Substring(word.Length);
                switch (word)
                {
                    case "think":
                        if (rest.Length > 0 && rest[0] == ':') return Think(rest.Substring(1));
                        break;
                    case "choice": return Choice(ln, rest);
                    case "if": return If(ln, rest);
                    case "elif":
                    case "else": throw new Bad(word + " without a matching if");
                    case "goto":
                    case "call":
                    {
                        var w = Words(rest);
                        if (w.Count != 1 || w[0].Quoted || !IsSeqId(w[0].Text)) throw new Bad(word + " needs one sequence id");
                        return new JumpStatement { Kind = word == "goto" ? JumpKind.Goto : JumpKind.Call, Target = w[0].Text };
                    }
                    case "return":
                        if (rest.Trim().Length > 0) throw new Bad("return takes nothing");
                        return new JumpStatement { Kind = JumpKind.Return };
                    case "encounter": return Encounter(ln, rest);
                    case "cutscene":
                    case "beat":
                    case "hub":
                    case "checkpoint":
                    case "chapter":
                    case "quest":
                    case "end": return Command(word, rest, t);
                }
                if (IsSpeaker(word) && !IsReserved(word) && rest.Length > 0 && (rest[0] == '(' || rest[0] == ':'))
                    return Line(word, rest);
                throw new Bad("unknown statement: " + t);
            }

            static string LeadingWord(string t)
            {
                int i = 0;
                while (i < t.Length && (char.IsLetterOrDigit(t[i]) || t[i] == '_')) i++;
                return t.Substring(0, i);
            }

            static SagaStatement Stage(string t)
            {
                if (t[t.Length - 1] != ']') throw new Bad("staging must end with ']'");
                string inner = t.Substring(1, t.Length - 2);
                int colon = inner.IndexOf(':');
                if (colon < 0) throw new Bad("staging is [kind: text]");
                string kind = inner.Substring(0, colon).Trim();
                if (!In(StageKinds, kind)) throw new Bad("unknown staging kind '" + kind + "'");
                return new StageStatement { Kind = kind, Text = inner.Substring(colon + 1).Trim() };
            }

            /// <summary>Splits "text #ln:id [voiced]" into the unescaped text, the id and the voiced mark.</summary>
            static string SplitText(string s, bool think, out string lineId, out bool voiced)
            {
                s = " " + s.Trim();
                int ix = s.LastIndexOf(" #ln:", StringComparison.Ordinal); // the last marker, as options: text may hold " #ln:"
                if (ix < 0) throw new Bad("line needs a #ln: id");
                string text = s.Substring(0, ix).Trim();
                var tail = s.Substring(ix + 5).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (tail.Length == 0 || !IsWord(tail[0])) throw new Bad("bad #ln: id");
                lineId = tail[0];
                voiced = think && tail.Length == 2 && tail[1] == "voiced";
                if (tail.Length > (voiced ? 2 : 1)) throw new Bad("unexpected text after #ln:" + lineId);
                if (text.Length == 0) throw new Bad("line has no text");
                return Unescape(text);
            }

            static SagaStatement Think(string rest)
            {
                var st = new ThinkStatement();
                st.Text = SplitText(rest, true, out st.LineId, out st.Voiced);
                return st;
            }

            static SagaStatement Line(string speaker, string rest)
            {
                var st = new LineStatement { Speaker = speaker };
                int i = 0;
                if (rest[0] == '(')
                {
                    var seen = new HashSet<string>();
                    int close = CloseParen(rest);
                    foreach (var part in SplitOutsideQuotes(rest.Substring(1, close - 1), ','))
                    {
                        string p = part.Trim();
                        if (p.Length == 0) continue;
                        int eq = p.IndexOf('=');
                        if (eq <= 0) throw new Bad("line keys are k=v");
                        string k = p.Substring(0, eq).Trim(), v = p.Substring(eq + 1).Trim();
                        if (v.Length >= 2 && v[0] == '"' && v[v.Length - 1] == '"') v = Unquote(v.Substring(1, v.Length - 2));
                        if (!seen.Add(k)) throw new Bad("line key '" + k + "' given twice");
                        switch (k)
                        {
                            case "mood": st.Mood = v; break;
                            case "lang":
                                if (v != "norse" && v != "english" && v != "latin") throw new Bad("lang must be norse, english or latin");
                                st.Lang = v;
                                break;
                            case "name": st.Name = v; break;
                            case "cam": st.Cam = v; break;
                            default: throw new Bad("unknown line key '" + k + "' (mood, lang, name, cam)");
                        }
                    }
                    i = close + 1;
                }
                if (i >= rest.Length || rest[i] != ':') throw new Bad("expected ':' after the speaker");
                st.Text = SplitText(rest.Substring(i + 1), false, out st.LineId, out _);
                return st;
            }

            static int CloseParen(string s)
            {
                bool q = false;
                for (int i = 1; i < s.Length; i++)
                {
                    if (q) { if (s[i] == '\\') i++; else if (s[i] == '"') q = false; }
                    else if (s[i] == '"') q = true;
                    else if (s[i] == ')') return i;
                }
                throw new Bad(q ? "unclosed quote" : "missing ')'");
            }

            static List<string> SplitOutsideQuotes(string s, char sep)
            {
                var parts = new List<string>();
                bool q = false;
                int start = 0;
                for (int i = 0; i < s.Length; i++)
                {
                    if (q) { if (s[i] == '\\') i++; else if (s[i] == '"') q = false; }
                    else if (s[i] == '"') q = true;
                    else if (s[i] == sep) { parts.Add(s.Substring(start, i - start)); start = i + 1; }
                }
                parts.Add(s.Substring(start));
                return parts;
            }

            /// <summary>Undoes a quoted string's escapes (as the Lexer's strings): \n is a newline, \x is x (\" and \\ too).</summary>
            static string Unquote(string s)
            {
                var sb = new StringBuilder(s.Length);
                for (int i = 0; i < s.Length; i++)
                {
                    if (s[i] == '\\' && i + 1 < s.Length) sb.Append(Escaped(s[++i]));
                    else sb.Append(s[i]);
                }
                return sb.ToString();
            }

            static char Escaped(char c) => c == 'n' ? '\n' : c;

            /// <summary>Space-separated words; "quoted strings" (with \" and \\) are one word.</summary>
            static List<Word> Words(string s)
            {
                var list = new List<Word>();
                int i = 0;
                while (i < s.Length)
                {
                    if (s[i] == ' ') { i++; continue; }
                    if (s[i] == '"')
                    {
                        var sb = new StringBuilder();
                        i++;
                        while (i < s.Length && s[i] != '"')
                        {
                            if (s[i] == '\\' && i + 1 < s.Length) { sb.Append(Escaped(s[i + 1])); i += 2; }
                            else sb.Append(s[i++]);
                        }
                        if (i >= s.Length) throw new Bad("unclosed quote");
                        i++;
                        list.Add(new Word { Text = sb.ToString(), Quoted = true });
                        continue;
                    }
                    int start = i;
                    while (i < s.Length && s[i] != ' ') i++;
                    list.Add(new Word { Text = s.Substring(start, i - start) });
                }
                return list;
            }

            static void Pair(Word w, out string k, out string v)
            {
                int eq = w.Quoted ? -1 : w.Text.IndexOf('=');
                if (eq <= 0 || eq == w.Text.Length - 1) throw new Bad("expected key=value but found '" + w.Text + "'");
                k = w.Text.Substring(0, eq);
                v = w.Text.Substring(eq + 1);
            }

            static string HeaderBody(string rest, string word)
            {
                rest = rest.Trim();
                if (rest.Length == 0 || rest[rest.Length - 1] != ':') throw new Bad(word + " must end with ':'");
                return rest.Substring(0, rest.Length - 1).Trim();
            }

            SagaStatement Choice(Src ln, string rest)
            {
                var st = new ChoiceStatement();
                var words = Words(HeaderBody(rest, "choice"));
                for (int i = 0; i < words.Count; i++)
                {
                    var w = words[i];
                    if (w.Quoted && i == 0) st.Prompt = w.Text;
                    else if (!w.Quoted && w.Text == "key") st.Key = true;
                    else if (!w.Quoted && w.Text.StartsWith("timer=", StringComparison.Ordinal))
                    {
                        if (!int.TryParse(w.Text.Substring(6), NumberStyles.None, CultureInfo.InvariantCulture, out st.Timer) || st.Timer <= 0)
                            throw new Bad("timer needs a whole number of seconds");
                    }
                    else throw new Bad("unexpected '" + w.Text + "' in choice (\"prompt\", timer=N, key)");
                }

                int level = ln.Level + 1;
                while (_at < _lines.Count && !_lines[_at].IsHeader && _lines[_at].Level == level)
                {
                    var ol = _lines[_at++];
                    try
                    {
                        if (!ol.Text.StartsWith("->", StringComparison.Ordinal)) throw new Bad("expected an option '-> \"text\" … #ln:id'");
                        var opt = Option(ol.Text.Substring(2).Trim());
                        opt.Line = ol.No;
                        st.Options.Add(opt);
                        Block(opt.Body, level + 1);
                    }
                    catch (Bad e) { Error(ol.No, e.Message); SkipChildren(level); }
                    catch (GrammarException e) { Error(ol.No, e.Message); SkipChildren(level); }
                }
                if (st.Options.Count == 0) Error(ln.No, "choice has no options");
                return st;
            }

            static ChoiceOption Option(string s)
            {
                if (s.Length == 0 || s[0] != '"') throw new Bad("option text must be in quotes");
                var sb = new StringBuilder();
                int i = 1;
                while (i < s.Length && s[i] != '"')
                {
                    if (s[i] == '\\' && i + 1 < s.Length) { sb.Append(Escaped(s[i + 1])); i += 2; }
                    else sb.Append(s[i++]);
                }
                if (i >= s.Length) throw new Bad("unclosed quote in option text");
                var opt = new ChoiceOption { Text = sb.ToString() };

                string rest = " " + s.Substring(i + 1);
                int ix = rest.LastIndexOf(" #ln:", StringComparison.Ordinal);
                if (ix < 0) throw new Bad("option needs a #ln: id");
                opt.LineId = rest.Substring(ix + 5).Trim();
                if (!IsWord(opt.LineId)) throw new Bad("bad #ln: id");

                foreach (var clause in Clauses(rest.Substring(0, ix).Trim()))
                {
                    string body = clause.Value.Trim();
                    switch (clause.Key)
                    {
                        case "":
                            if (body.Length == 0) break;
                            if (body[0] != '{' || body[body.Length - 1] != '}') throw new Bad("unexpected '" + body + "' in option");
                            opt.Effects = Effects.Parse(body.Substring(1, body.Length - 2));
                            break;
                        case "if":
                            if (body.Length == 0) throw new Bad("if needs a condition");
                            opt.If = Condition.Parse(body);
                            break;
                        case "requires":
                        {
                            if (body.Length < 2 || body[body.Length - 1] != '"') throw new Bad("requires needs a condition and a \"reason\"");
                            int open = body.Length - 2;
                            while (open >= 0 && !(body[open] == '"' && (open == 0 || body[open - 1] != '\\'))) open--;
                            if (open < 0) throw new Bad("unclosed quote in requires reason");
                            string cond = body.Substring(0, open).Trim();
                            if (cond.Length == 0) throw new Bad("requires needs a condition");
                            opt.Requires = Condition.Parse(cond);
                            opt.LockReason = Unquote(body.Substring(open + 1, body.Length - open - 2));
                            break;
                        }
                        case "default":
                            if (body.Length > 0) throw new Bad("unexpected '" + body + "' after default");
                            opt.IsDefault = true;
                            break;
                    }
                }
                return opt;
            }

            /// <summary>Splits an option's clauses at the words if, requires and default (outside quotes and braces).</summary>
            static List<KeyValuePair<string, string>> Clauses(string c)
            {
                var list = new List<KeyValuePair<string, string>>();
                var seen = new HashSet<string>();
                string key = "";
                int start = 0, depth = 0;
                bool q = false;
                for (int i = 0; i < c.Length; i++)
                {
                    char ch = c[i];
                    if (q) { if (ch == '\\') i++; else if (ch == '"') q = false; continue; }
                    if (ch == '"') { q = true; continue; }
                    if (ch == '{') depth++;
                    else if (ch == '}') depth--;
                    if (depth != 0 || (i > 0 && c[i - 1] != ' ' && c[i - 1] != '}')) continue;
                    foreach (var kw in new[] { "if", "requires", "default" })
                    {
                        int end = i + kw.Length;
                        if (string.CompareOrdinal(c, i, kw, 0, kw.Length) != 0 || (end < c.Length && c[end] != ' ' && (c[end] != '(' || kw == "default"))) continue;
                        list.Add(new KeyValuePair<string, string>(key, c.Substring(start, i - start)));
                        if (!seen.Add(kw)) throw new Bad("option has two '" + kw + "' clauses");
                        key = kw;
                        start = end;
                        i = end - 1;
                        break;
                    }
                }
                if (q) throw new Bad("unclosed quote in option");
                if (depth != 0) throw new Bad("unbalanced braces in option");
                list.Add(new KeyValuePair<string, string>(key, c.Substring(start)));
                return list;
            }

            SagaStatement If(Src ln, string rest)
            {
                var st = new IfStatement();
                var first = new IfBranch { Line = ln.No, Condition = CondOf(HeaderBody(rest, "if")) };
                st.Branches.Add(first);
                Block(first.Body, ln.Level + 1);
                if (first.Body.Count == 0) Error(ln.No, "empty if block");
                while (_at < _lines.Count && !_lines[_at].IsHeader && _lines[_at].Level == ln.Level)
                {
                    var el = _lines[_at];
                    string word = LeadingWord(el.Text);
                    if (word != "elif" && word != "else") break;
                    _at++;
                    var br = new IfBranch { Line = el.No };
                    try
                    {
                        string body = HeaderBody(el.Text.Substring(word.Length), word);
                        if (word == "else") { if (body.Length > 0) throw new Bad("else takes no condition"); }
                        else br.Condition = CondOf(body);
                    }
                    catch (Bad e) { Error(el.No, e.Message); SkipChildren(el.Level); continue; }
                    catch (GrammarException e) { Error(el.No, e.Message); SkipChildren(el.Level); continue; }
                    st.Branches.Add(br);
                    Block(br.Body, el.Level + 1);
                    if (br.Body.Count == 0) Error(el.No, "empty " + word + " block");
                    if (word == "else") break;
                }
                return st;
            }

            static Condition CondOf(string text)
            {
                if (text.Length == 0) throw new Bad("missing condition");
                return Condition.Parse(text);
            }

            SagaStatement Encounter(Src ln, string rest)
            {
                var words = Words(HeaderBody(rest, "encounter"));
                if (words.Count < 2) throw new Bad("encounter needs a kind and an id");
                if (!In(EncounterKinds, words[0].Text)) throw new Bad("unknown encounter kind '" + words[0].Text + "'");
                if (!IsWord(words[1].Text)) throw new Bad("bad encounter id");
                var st = new EncounterStatement { Kind = words[0].Text, Id = words[1].Text };
                for (int i = 2; i < words.Count; i++)
                {
                    Pair(words[i], out string k, out string v);
                    if (st.Config.ContainsKey(k)) throw new Bad("encounter key '" + k + "' given twice");
                    st.Config[k] = v;
                }

                int level = ln.Level + 1;
                while (_at < _lines.Count && !_lines[_at].IsHeader && _lines[_at].Level == level)
                {
                    var rl = _lines[_at++];
                    string label = rl.Text.Substring(0, rl.Text.Length - 1);
                    if (rl.Text[rl.Text.Length - 1] != ':' || LeadingWord(label) != label || label.Length == 0)
                    {
                        Error(rl.No, "expected a result label like 'win:'");
                        SkipChildren(level);
                        continue;
                    }
                    var res = new EncounterResult { Line = rl.No, Label = label };
                    st.Results.Add(res);
                    Block(res.Body, level + 1);
                }
                return st;
            }

            static SagaStatement Command(string word, string rest, string whole)
            {
                var st = new CommandStatement { Word = word };
                var plain = new List<string>();
                foreach (var w in Words(rest))
                {
                    if (w.Quoted)
                    {
                        if (st.Title != null) throw new Bad(word + " takes one quoted text");
                        st.Title = w.Text;
                    }
                    else if (w.Text.IndexOf('=') >= 0)
                    {
                        Pair(w, out string k, out string v);
                        if (st.Args.ContainsKey(k)) throw new Bad(word + " key '" + k + "' given twice");
                        st.Args[k] = v;
                    }
                    else plain.Add(w.Text);
                }
                if (plain.Count == 0 || !IsWord(plain[0])) throw new Bad(word + " needs an id");
                st.Id = plain[0];

                string[] keys;
                int words = 1;
                bool title = false;
                switch (word)
                {
                    case "cutscene": keys = new[] { "?part" }; break;
                    case "beat": keys = new[] { "type", "minutes", "systems" }; break;
                    case "hub": keys = new[] { "state" }; break;
                    case "checkpoint": keys = new string[0]; break;
                    case "chapter": keys = new[] { "place", "year" }; title = true; break;
                    case "quest": keys = new string[0]; words = 2; break;
                    default:
                        keys = new string[0];
                        if (st.Id != "act1" && st.Id != "act2" && st.Id != "act3" && st.Id != "act4" && st.Id != "game")
                            throw new Bad("end must be act1, act2, act3, act4 or game");
                        break;
                }
                if (plain.Count != words) throw new Bad(word + " has " + plain.Count + " plain words, expected " + words);
                if (title && st.Title == null) throw new Bad(word + " needs a \"title\"");
                if (!title && st.Title != null && word != "quest") throw new Bad(word + " takes no quoted text");
                foreach (var k in st.Args.Keys)
                    if (Array.IndexOf(keys, k) < 0 && Array.IndexOf(keys, "?" + k) < 0) throw new Bad("unknown " + word + " key '" + k + "'");
                foreach (var k in keys)
                    if (k[0] != '?' && !st.Args.ContainsKey(k)) throw new Bad(word + " needs " + k + "=");

                if (word == "beat" && !float.TryParse(st.Args["minutes"], NumberStyles.Float, CultureInfo.InvariantCulture, out _))
                    throw new Bad("beat minutes must be a number");
                if (word == "chapter" && !int.TryParse(st.Args["year"], NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
                    throw new Bad("chapter year must be a whole number");
                if (word == "quest")
                {
                    st.Value = plain[1];
                    st.Effects = Effects.Parse(whole); // the quest effect has the same shape (tech 4.3)
                }
                return st;
            }
        }
    }
}
