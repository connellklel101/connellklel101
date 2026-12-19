namespace Wolf.Story
{
    /// <summary>A problem found in a Saga file: parse errors, validator errors and warnings.</summary>
    public sealed class SagaError
    {
        public readonly string File;
        public readonly int Line;
        public readonly string Message;

        public SagaError(string file, int line, string message) { File = file; Line = line; Message = message; }

        public override string ToString() => File + ":" + Line + ": " + Message;
    }
}
