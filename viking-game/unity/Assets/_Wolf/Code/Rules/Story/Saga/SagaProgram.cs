using System.Collections.Generic;

namespace Wolf.Story
{
    /// <summary>
    /// Every Saga file of the project merged: sequences by id. <see cref="Errors"/> holds the files' parse errors
    /// plus duplicate sequence ids and duplicate #ln: ids (the first one found is kept).
    /// </summary>
    public sealed class SagaProgram
    {
        public readonly List<SagaFile> Files = new List<SagaFile>();
        public readonly List<SagaError> Errors = new List<SagaError>();
        readonly Dictionary<string, SagaSequence> _sequences = new Dictionary<string, SagaSequence>();
        readonly Dictionary<string, SagaError> _lineIds = new Dictionary<string, SagaError>();

        /// <summary>
        /// Sequences known to live in Saga files not loaded here (a later chapter, the hubs). A goto or call to one is
        /// a validator warning, not an error, and the runner stops there with an <see cref="SagaEventKind.Exit"/> event.
        /// </summary>
        public readonly HashSet<string> External = new HashSet<string>();

        public SagaProgram(IEnumerable<SagaFile> files)
        {
            foreach (var f in files) Add(f);
        }

        /// <summary>Parses each (text, file name) pair and merges them.</summary>
        public static SagaProgram FromTexts(params string[] textThenName)
        {
            var files = new List<SagaFile>();
            for (int i = 0; i + 1 < textThenName.Length; i += 2) files.Add(SagaParser.Parse(textThenName[i], textThenName[i + 1]));
            return new SagaProgram(files);
        }

        public IEnumerable<SagaSequence> Sequences => _sequences.Values;
        public int Count => _sequences.Count;

        /// <summary>Adds the ids of an external.txt (one per line; blank lines and # comments skipped).</summary>
        public void AddExternal(string text)
        {
            foreach (var raw in text.Split('\n'))
            {
                int hash = raw.IndexOf('#');
                string id = (hash >= 0 ? raw.Substring(0, hash) : raw).Trim();
                if (id.Length > 0) External.Add(id);
            }
        }

        public bool IsExternal(string id) => id != null && Find(id) == null && External.Contains(id);

        public SagaSequence Find(string id) => id != null && _sequences.TryGetValue(id, out var s) ? s : null;

        void Add(SagaFile file)
        {
            Files.Add(file);
            Errors.AddRange(file.Errors);
            foreach (var seq in file.Sequences)
            {
                if (_sequences.TryGetValue(seq.Id, out var old))
                {
                    Errors.Add(new SagaError(file.Name, seq.Line, "duplicate sequence id " + seq.Id + " (first at " + old.File + ":" + old.Line + ")"));
                    continue;
                }
                _sequences[seq.Id] = seq;
                foreach (var st in SagaStatement.All(seq.Body))
                {
                    LineId(file.Name, st.Line, st is LineStatement l ? l.LineId : st is ThinkStatement t ? t.LineId : null);
                    if (st is ChoiceStatement c)
                        foreach (var o in c.Options) LineId(file.Name, o.Line, o.LineId);
                }
            }
        }

        void LineId(string file, int line, string id)
        {
            if (id == null) return;
            if (_lineIds.TryGetValue(id, out var first))
                Errors.Add(new SagaError(file, line, "duplicate line id " + id + " (first at " + first.File + ":" + first.Line + ")"));
            else _lineIds[id] = new SagaError(file, line, id);
        }
    }
}
