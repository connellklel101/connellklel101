using System;
using System.Collections.Generic;
using System.Text;

namespace Wolf.Story
{
    public enum Tok { Ident, Number, Text, Op, End }

    public readonly struct Token
    {
        public readonly Tok Kind;
        public readonly string S;
        public readonly int N;
        public Token(Tok kind, string s, int n = 0) { Kind = kind; S = s; N = n; }
        public bool Is(string op) => Kind == Tok.Op && S == op;
        public override string ToString() => Kind == Tok.End ? "end of text" : Kind == Tok.Text ? "\"" + S + "\"" : S;
    }

    /// <summary>Raised for any text the condition or effect grammar (tech 4.3) cannot read.</summary>
    public sealed class GrammarException : FormatException
    {
        public GrammarException(string message, string source) : base(message + " in: " + source) { }
    }

    /// <summary>Splits condition and effect text into tokens. Identifiers may hold dots (bond.eydis).</summary>
    public sealed class Lexer
    {
        readonly List<Token> _tokens = new List<Token>();
        int _at;
        public readonly string Source;

        public Lexer(string source)
        {
            Source = source ?? "";
            int i = 0;
            string s = Source;
            while (i < s.Length)
            {
                char c = s[i];
                if (char.IsWhiteSpace(c)) { i++; continue; }
                if (char.IsLetter(c) || c == '_')
                {
                    int start = i;
                    while (i < s.Length && (char.IsLetterOrDigit(s[i]) || s[i] == '_' || s[i] == '.')) i++;
                    _tokens.Add(new Token(Tok.Ident, s.Substring(start, i - start)));
                    continue;
                }
                if (char.IsDigit(c))
                {
                    int start = i;
                    while (i < s.Length && char.IsDigit(s[i])) i++;
                    string digits = s.Substring(start, i - start);
                    if (!int.TryParse(digits, out int n)) throw new GrammarException("number too large: " + digits, Source);
                    _tokens.Add(new Token(Tok.Number, digits, n));
                    continue;
                }
                if (c == '"')
                {
                    var sb = new StringBuilder();
                    i++;
                    while (i < s.Length && s[i] != '"')
                    {
                        if (s[i] == '\\' && i + 1 < s.Length)
                        {
                            i++;
                            sb.Append(s[i] == 'n' ? '\n' : s[i]); // \n is a newline (Saga text rule); \" and \\ are themselves
                            i++;
                            continue;
                        }
                        sb.Append(s[i++]);
                    }
                    if (i >= s.Length) throw new GrammarException("unclosed string", Source);
                    i++;
                    _tokens.Add(new Token(Tok.Text, sb.ToString()));
                    continue;
                }
                string two = i + 1 < s.Length ? s.Substring(i, 2) : "";
                if (two == "&&" || two == "||" || two == "==" || two == "!=" || two == "<=" || two == ">=")
                {
                    _tokens.Add(new Token(Tok.Op, two));
                    i += 2;
                    continue;
                }
                if ("!<>()=,;+-".IndexOf(c) >= 0)
                {
                    _tokens.Add(new Token(Tok.Op, c.ToString()));
                    i++;
                    continue;
                }
                throw new GrammarException("unexpected '" + c + "'", Source);
            }
        }

        public Token Peek => _at < _tokens.Count ? _tokens[_at] : new Token(Tok.End, "");
        public bool AtEnd => _at >= _tokens.Count;
        public Token Next() { var t = Peek; if (_at < _tokens.Count) _at++; return t; }

        public bool Accept(string op)
        {
            if (!Peek.Is(op)) return false;
            _at++;
            return true;
        }

        public void Expect(string op)
        {
            if (!Accept(op)) throw Error("expected '" + op + "' but found " + Peek);
        }

        public string ExpectIdent()
        {
            var t = Next();
            if (t.Kind != Tok.Ident) throw Error("expected a name but found " + t);
            return t.S;
        }

        public GrammarException Error(string message) => new GrammarException(message, Source);
    }
}
