using System;

namespace Wolf.Story
{
    public enum ValueKind { Bool, Int, Text }

    /// <summary>A flag's or an expression's value: a bool, an int or a string (story bible 6 flag types).</summary>
    public readonly struct Value : IEquatable<Value>
    {
        public readonly ValueKind Kind;
        public readonly int Int;      // Bool: 0 or 1
        public readonly string Text;  // Text only

        Value(ValueKind kind, int i, string s) { Kind = kind; Int = i; Text = s; }

        public static readonly Value False = new Value(ValueKind.Bool, 0, null);
        public static readonly Value True = new Value(ValueKind.Bool, 1, null);
        public static Value Of(bool b) => b ? True : False;
        public static Value Of(int i) => new Value(ValueKind.Int, i, null);
        public static Value Of(string s) => new Value(ValueKind.Text, 0, s ?? "");

        /// <summary>The prototype's truthiness: false, 0 and "" are false.</summary>
        public bool Truthy => Kind == ValueKind.Text ? Text.Length > 0 : Int != 0;

        public bool Equals(Value o)
        {
            if (Kind == ValueKind.Text || o.Kind == ValueKind.Text)
                return Kind == o.Kind && Text == o.Text;
            return Int == o.Int;
        }
        public override bool Equals(object obj) => obj is Value v && Equals(v);
        public override int GetHashCode() => Kind == ValueKind.Text ? Text.GetHashCode() : Int;
        public override string ToString() => Kind == ValueKind.Text ? Text : Kind == ValueKind.Bool ? (Int != 0 ? "true" : "false") : Int.ToString();
    }
}
