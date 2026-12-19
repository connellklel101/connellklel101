using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Wolf.Save
{
    /// <summary>
    /// A small JSON reader and writer for saves (tech 4.5), with no package behind it. Objects keep their key
    /// order, so writing what was read gives the same text: the save checksum relies on that.
    /// Values are: null, bool, long, double, string, <see cref="JsonObject"/>, <see cref="List{T}"/> of object.
    /// </summary>
    public static class Json
    {
        public static string Write(object value)
        {
            var sb = new StringBuilder(4096);
            WriteValue(sb, value);
            return sb.ToString();
        }

        public static object Read(string text)
        {
            int i = 0;
            var v = ReadValue(text, ref i);
            SkipWs(text, ref i);
            if (i != text.Length) throw new FormatException("JSON: unexpected text at " + i);
            return v;
        }

        // ---- writing ----

        static void WriteValue(StringBuilder sb, object v)
        {
            switch (v)
            {
                case null: sb.Append("null"); break;
                case bool b: sb.Append(b ? "true" : "false"); break;
                case int n: sb.Append(n.ToString(CultureInfo.InvariantCulture)); break;
                case long n: sb.Append(n.ToString(CultureInfo.InvariantCulture)); break;
                case double d: sb.Append(d.ToString("R", CultureInfo.InvariantCulture)); break;
                case float f: sb.Append(((double)f).ToString("R", CultureInfo.InvariantCulture)); break;
                case string s: WriteString(sb, s); break;
                case JsonObject o:
                    sb.Append('{');
                    for (int i = 0; i < o.Count; i++)
                    {
                        if (i > 0) sb.Append(',');
                        WriteString(sb, o.KeyAt(i));
                        sb.Append(':');
                        WriteValue(sb, o.ValueAt(i));
                    }
                    sb.Append('}');
                    break;
                case System.Collections.IEnumerable list:
                    sb.Append('[');
                    bool first = true;
                    foreach (var item in list)
                    {
                        if (!first) sb.Append(',');
                        first = false;
                        WriteValue(sb, item);
                    }
                    sb.Append(']');
                    break;
                default: throw new ArgumentException("JSON: cannot write " + v.GetType().Name);
            }
        }

        static void WriteString(StringBuilder sb, string s)
        {
            sb.Append('"');
            foreach (char c in s)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < 0x20) sb.Append("\\u").Append(((int)c).ToString("x4"));
                        else sb.Append(c);
                        break;
                }
            }
            sb.Append('"');
        }

        // ---- reading ----

        static void SkipWs(string t, ref int i)
        {
            while (i < t.Length && (t[i] == ' ' || t[i] == '\n' || t[i] == '\r' || t[i] == '\t')) i++;
        }

        static object ReadValue(string t, ref int i)
        {
            SkipWs(t, ref i);
            if (i >= t.Length) throw new FormatException("JSON: unexpected end");
            char c = t[i];
            if (c == '{')
            {
                var o = new JsonObject();
                i++;
                SkipWs(t, ref i);
                if (i < t.Length && t[i] == '}') { i++; return o; }
                while (true)
                {
                    SkipWs(t, ref i);
                    if (i >= t.Length || t[i] != '"') throw new FormatException("JSON: expected a key at " + i);
                    string key = ReadString(t, ref i);
                    SkipWs(t, ref i);
                    Expect(t, ref i, ':');
                    o[key] = ReadValue(t, ref i);
                    SkipWs(t, ref i);
                    if (i < t.Length && t[i] == ',') { i++; continue; }
                    Expect(t, ref i, '}');
                    return o;
                }
            }
            if (c == '[')
            {
                var list = new List<object>();
                i++;
                SkipWs(t, ref i);
                if (i < t.Length && t[i] == ']') { i++; return list; }
                while (true)
                {
                    list.Add(ReadValue(t, ref i));
                    SkipWs(t, ref i);
                    if (i < t.Length && t[i] == ',') { i++; continue; }
                    Expect(t, ref i, ']');
                    return list;
                }
            }
            if (c == '"') return ReadString(t, ref i);
            if (Match(t, ref i, "true")) return true;
            if (Match(t, ref i, "false")) return false;
            if (Match(t, ref i, "null")) return null;
            return ReadNumber(t, ref i);
        }

        static void Expect(string t, ref int i, char c)
        {
            if (i >= t.Length || t[i] != c) throw new FormatException("JSON: expected '" + c + "' at " + i);
            i++;
        }

        static bool Match(string t, ref int i, string word)
        {
            if (string.CompareOrdinal(t, i, word, 0, word.Length) != 0) return false;
            i += word.Length;
            return true;
        }

        static string ReadString(string t, ref int i)
        {
            i++; // opening quote
            var sb = new StringBuilder();
            while (true)
            {
                if (i >= t.Length) throw new FormatException("JSON: unclosed string");
                char c = t[i++];
                if (c == '"') return sb.ToString();
                if (c != '\\') { sb.Append(c); continue; }
                if (i >= t.Length) throw new FormatException("JSON: bad escape");
                char e = t[i++];
                switch (e)
                {
                    case '"': sb.Append('"'); break;
                    case '\\': sb.Append('\\'); break;
                    case '/': sb.Append('/'); break;
                    case 'b': sb.Append('\b'); break;
                    case 'f': sb.Append('\f'); break;
                    case 'n': sb.Append('\n'); break;
                    case 'r': sb.Append('\r'); break;
                    case 't': sb.Append('\t'); break;
                    case 'u':
                        if (i + 4 > t.Length) throw new FormatException("JSON: bad \\u escape");
                        sb.Append((char)int.Parse(t.Substring(i, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
                        i += 4;
                        break;
                    default: throw new FormatException("JSON: bad escape \\" + e);
                }
            }
        }

        static object ReadNumber(string t, ref int i)
        {
            int start = i;
            if (i < t.Length && t[i] == '-') i++;
            bool real = false;
            while (i < t.Length && (char.IsDigit(t[i]) || t[i] == '.' || t[i] == 'e' || t[i] == 'E' || t[i] == '+' || t[i] == '-'))
            {
                if (t[i] == '.' || t[i] == 'e' || t[i] == 'E') real = true;
                i++;
            }
            string s = t.Substring(start, i - start);
            if (s.Length == 0 || s == "-") throw new FormatException("JSON: unexpected '" + (start < t.Length ? t[start] : ' ') + "' at " + start);
            if (!real && long.TryParse(s, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out long n)) return n;
            return double.Parse(s, NumberStyles.Float, CultureInfo.InvariantCulture);
        }
    }

    /// <summary>A JSON object that keeps its keys in the order they were added.</summary>
    public sealed class JsonObject
    {
        readonly List<string> _keys = new List<string>();
        readonly Dictionary<string, object> _values = new Dictionary<string, object>();

        public int Count => _keys.Count;
        public string KeyAt(int i) => _keys[i];
        public object ValueAt(int i) => _values[_keys[i]];
        public IEnumerable<string> Keys => _keys;
        public bool Has(string key) => _values.ContainsKey(key);

        public object this[string key]
        {
            get => _values.TryGetValue(key, out var v) ? v : null;
            set
            {
                if (!_values.ContainsKey(key)) _keys.Add(key);
                _values[key] = value;
            }
        }

        public JsonObject Obj(string key) => this[key] as JsonObject ?? new JsonObject();
        public List<object> List(string key) => this[key] as List<object> ?? new List<object>();
        public string Str(string key, string fallback = "") => this[key] as string ?? fallback;

        public int Int(string key, int fallback = 0)
        {
            switch (this[key])
            {
                case long n: return (int)n;
                case double d: return (int)d;
                default: return fallback;
            }
        }

        public double Num(string key, double fallback = 0)
        {
            switch (this[key])
            {
                case long n: return n;
                case double d: return d;
                default: return fallback;
            }
        }
    }
}
