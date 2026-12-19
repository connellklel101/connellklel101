using System.Collections.Generic;

namespace Wolf.Story
{
    /// <summary>
    /// The Saga validator (tech 6.5): parse and duplicate errors, bad goto/call targets (a target in <see cref="SagaProgram.External"/> is only a warning), sequences that fall off
    /// their end (or end on a call), timer choices without exactly one default, encounters with no results; warnings for flags read
    /// but never set and flags set but never read.
    /// </summary>
    public static class SagaValidator
    {
        public static SagaReport Validate(SagaProgram program)
        {
            var report = new SagaReport();
            report.Errors.AddRange(program.Errors);
            var read = new Dictionary<string, SagaError>();
            var written = new Dictionary<string, SagaError>();

            foreach (var seq in program.Sequences)
            {
                string file = seq.File;
                if (seq.Body.Count > 0)
                {
                    var last = seq.Body[seq.Body.Count - 1];
                    bool ends = last is JumpStatement jl && jl.Kind != JumpKind.Call || last is CommandStatement c && (c.Word == "end" || c.Word == "hub");
                    if (!ends) report.Errors.Add(new SagaError(file, last.Line, "sequence " + seq.Id + " falls off its end (finish with goto, end, hub or return)"));
                }

                foreach (var st in SagaStatement.All(seq.Body))
                {
                    switch (st)
                    {
                        case JumpStatement j when j.Kind != JumpKind.Return && program.IsExternal(j.Target):
                            report.Warnings.Add(new SagaError(file, st.Line, j.Kind.ToString().ToLowerInvariant() + " to external sequence " + j.Target));
                            break;
                        case JumpStatement j when j.Kind != JumpKind.Return && program.Find(j.Target) == null:
                            report.Errors.Add(new SagaError(file, st.Line, j.Kind.ToString().ToLowerInvariant() + " to unknown sequence " + j.Target));
                            break;
                        case ChoiceStatement ch:
                        {
                            int defaults = 0;
                            foreach (var o in ch.Options)
                            {
                                if (o.IsDefault) defaults++;
                                if (o.IsDefault && ch.Timer > 0 && (o.If != null || o.Requires != null))
                                    report.Errors.Add(new SagaError(file, o.Line, "a timed choice's default option must always be choosable (no if or requires)"));
                                Note(read, o.If?.FlagsRead(), file, o.Line);
                                Note(read, o.Requires?.FlagsRead(), file, o.Line);
                                Note(written, o.Effects?.FlagsWritten(), file, o.Line);
                            }
                            if (ch.Timer > 0 && defaults != 1)
                                report.Errors.Add(new SagaError(file, st.Line, "a timed choice needs exactly one default option (found " + defaults + ")"));
                            if (ch.Timer == 0 && defaults > 1)
                                report.Errors.Add(new SagaError(file, st.Line, "a choice has more than one default option"));
                            break;
                        }
                        case EncounterStatement e:
                        {
                            if (e.Results.Count == 0) report.Errors.Add(new SagaError(file, st.Line, "encounter " + e.Id + " has no result blocks"));
                            var labels = new HashSet<string>();
                            foreach (var r in e.Results)
                                if (!labels.Add(r.Label)) report.Errors.Add(new SagaError(file, r.Line, "encounter " + e.Id + " has two '" + r.Label + "' results"));
                            break;
                        }
                        case IfStatement i:
                            foreach (var b in i.Branches) Note(read, b.Condition?.FlagsRead(), file, b.Line);
                            break;
                        case EffectsStatement fx:
                            Note(written, fx.Effects.FlagsWritten(), file, st.Line);
                            break;
                    }
                }
            }

            foreach (var kv in read)
                if (!written.ContainsKey(kv.Key))
                    report.Warnings.Add(new SagaError(kv.Value.File, kv.Value.Line, "flag " + kv.Key + " is read but never set"));
            foreach (var kv in written)
                if (!read.ContainsKey(kv.Key))
                    report.Warnings.Add(new SagaError(kv.Value.File, kv.Value.Line, "flag " + kv.Key + " is set but never read"));
            return report;
        }

        static void Note(Dictionary<string, SagaError> into, IEnumerable<string> flags, string file, int line)
        {
            if (flags == null) return;
            foreach (var f in flags)
                if (!into.ContainsKey(f)) into[f] = new SagaError(file, line, f);
        }
    }
}
