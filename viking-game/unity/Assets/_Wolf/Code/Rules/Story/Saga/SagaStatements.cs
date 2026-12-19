using System.Collections.Generic;

namespace Wolf.Story
{
    /// <summary>A statement in a Saga sequence (tech 7.2). Compound statements hold nested blocks.</summary>
    public abstract class SagaStatement
    {
        public int Line;

        /// <summary>The nested blocks (choice options, if branches, encounter results), for walkers.</summary>
        public virtual IEnumerable<List<SagaStatement>> Blocks() { yield break; }

        /// <summary>This statement and every statement nested under it, depth first.</summary>
        public static IEnumerable<SagaStatement> All(List<SagaStatement> block)
        {
            foreach (var st in block)
            {
                yield return st;
                foreach (var inner in st.Blocks())
                    foreach (var x in All(inner)) yield return x;
            }
        }
    }

    /// <summary><c>speaker(mood=…, lang=…, name=…, cam=…): text #ln:id</c></summary>
    public sealed class LineStatement : SagaStatement
    {
        public string Speaker, Text, LineId, Mood, Lang, Name, Cam;
    }

    /// <summary><c>think: text #ln:id [voiced]</c></summary>
    public sealed class ThinkStatement : SagaStatement
    {
        public string Text, LineId;
        public bool Voiced;
    }

    /// <summary><c>[stage: …]</c>, <c>[cam: …]</c>, <c>[music: id]</c> … hints for the host.</summary>
    public sealed class StageStatement : SagaStatement
    {
        public string Kind, Text;
    }

    /// <summary><c>{ effect; effect }</c></summary>
    public sealed class EffectsStatement : SagaStatement
    {
        public Effects Effects;
    }

    public sealed class ChoiceStatement : SagaStatement
    {
        public string Prompt;
        public int Timer;   // seconds; 0 = no timer
        public bool Key;
        public readonly List<ChoiceOption> Options = new List<ChoiceOption>();

        public override IEnumerable<List<SagaStatement>> Blocks()
        {
            foreach (var o in Options) yield return o.Body;
        }
    }

    /// <summary><c>-> "text" [{effects}] [if cond] [requires cond "reason"] [default] #ln:id</c></summary>
    public sealed class ChoiceOption
    {
        public int Line;
        public string Text, LineId, LockReason;
        public Effects Effects;      // null: none
        public Condition If;         // null: always shown
        public Condition Requires;   // null: never locked
        public bool IsDefault;
        public readonly List<SagaStatement> Body = new List<SagaStatement>();
    }

    /// <summary><c>if cond:</c> / <c>elif cond:</c> / <c>else:</c>; the else branch has a null condition.</summary>
    public sealed class IfStatement : SagaStatement
    {
        public readonly List<IfBranch> Branches = new List<IfBranch>();

        public override IEnumerable<List<SagaStatement>> Blocks()
        {
            foreach (var b in Branches) yield return b.Body;
        }
    }

    public sealed class IfBranch
    {
        public int Line;
        public Condition Condition;
        public readonly List<SagaStatement> Body = new List<SagaStatement>();
    }

    public enum JumpKind { Goto, Call, Return }

    /// <summary><c>goto id</c>, <c>call id</c>, <c>return</c>.</summary>
    public sealed class JumpStatement : SagaStatement
    {
        public JumpKind Kind;
        public string Target;   // null for return
    }

    /// <summary><c>encounter kind id [k=v …]:</c> then <c>result:</c> blocks.</summary>
    public sealed class EncounterStatement : SagaStatement
    {
        public string Kind, Id;
        public readonly Dictionary<string, string> Config = new Dictionary<string, string>();
        public readonly List<EncounterResult> Results = new List<EncounterResult>();

        public override IEnumerable<List<SagaStatement>> Blocks()
        {
            foreach (var r in Results) yield return r.Body;
        }
    }

    public sealed class EncounterResult
    {
        public int Line;
        public string Label;
        public readonly List<SagaStatement> Body = new List<SagaStatement>();
    }

    /// <summary>
    /// The one-line commands: <c>cutscene id [part=]</c>, <c>beat id type= minutes= systems=</c>,
    /// <c>hub place state=</c>, <c>checkpoint id</c>, <c>chapter id "title" place= year=</c>,
    /// <c>quest id status ["text"]</c> (Value = status, Title = text; also applied as an effect), <c>end kind</c>.
    /// </summary>
    public sealed class CommandStatement : SagaStatement
    {
        public string Word, Id, Value, Title;
        public readonly Dictionary<string, string> Args = new Dictionary<string, string>();
        public Effects Effects;   // quest only

        public string Arg(string key) => Args.TryGetValue(key, out var v) ? v : null;
    }
}
