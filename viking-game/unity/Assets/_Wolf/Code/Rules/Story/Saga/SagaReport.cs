using System.Collections.Generic;

namespace Wolf.Story
{
    /// <summary>What <see cref="SagaValidator.Validate"/> found. Errors fail the import; warnings are reported.</summary>
    public sealed class SagaReport
    {
        public readonly List<SagaError> Errors = new List<SagaError>();
        public readonly List<SagaError> Warnings = new List<SagaError>();
        public bool Ok => Errors.Count == 0;
    }
}
