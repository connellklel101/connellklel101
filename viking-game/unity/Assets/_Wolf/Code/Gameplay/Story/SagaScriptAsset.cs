using System;
using UnityEngine;

namespace Wolf.Story.Unity
{
    /// <summary>One imported .saga file (made by Wolf.Editor's SagaImporter): its source and sequence ids.</summary>
    public sealed class SagaScriptAsset : ScriptableObject
    {
        [SerializeField] string fileName;
        [SerializeField, TextArea] string source;
        [SerializeField] string[] sequenceIds = new string[0];

        [NonSerialized] SagaFile _parsed;

        public string FileName => fileName;
        public string Source => source;
        public string[] SequenceIds => sequenceIds;

        /// <summary>Called by the importer: keeps the text and the ids of the sequences it parsed to.</summary>
        public void Set(string file, string text, SagaFile parsed)
        {
            fileName = file;
            source = text;
            sequenceIds = new string[parsed.Sequences.Count];
            for (int i = 0; i < sequenceIds.Length; i++) sequenceIds[i] = parsed.Sequences[i].Id;
            _parsed = parsed;
        }

        /// <summary>The core's parse of the source, made once per instance.</summary>
        public SagaFile Parse() => _parsed ?? (_parsed = SagaParser.Parse(source ?? "", fileName));
    }
}
