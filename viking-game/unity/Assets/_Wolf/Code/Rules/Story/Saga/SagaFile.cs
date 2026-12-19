using System.Collections.Generic;

namespace Wolf.Story
{
    /// <summary>One parsed .saga file: its sequences and the errors found while parsing it.</summary>
    public sealed class SagaFile
    {
        public readonly string Name;
        public readonly List<SagaSequence> Sequences = new List<SagaSequence>();
        public readonly List<SagaError> Errors = new List<SagaError>();

        public SagaFile(string name) { Name = name; }
    }

    /// <summary>A sequence: "=== id [place= checkpoint= music=]" and its top-level block.</summary>
    public sealed class SagaSequence
    {
        public string Id, File, Place, Checkpoint, Music;
        public int Line;
        public readonly List<SagaStatement> Body = new List<SagaStatement>();
    }
}
