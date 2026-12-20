using UnityEditor;
using UnityEngine;

namespace Wolf.EditorTools
{
    /// <summary>Import settings for Assets/_Wolf/Audio (tech 5.14): short sounds decompressed on load, music and ambience streamed.</summary>
    public sealed class AudioImportRules : AssetPostprocessor
    {
        void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith("Assets/_Wolf/Audio/")) return;
            var imp = (AudioImporter)assetImporter;
            bool longForm = assetPath.Contains("/Music/") || assetPath.Contains("/Ambience/");
            var s = imp.defaultSampleSettings;
            s.compressionFormat = AudioCompressionFormat.Vorbis;
            s.loadType = longForm ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
            s.quality = longForm ? 0.7f : 0.8f;
            imp.defaultSampleSettings = s;
            imp.forceToMono = !longForm; // 3D one-shots: mono pans properly
            imp.loadInBackground = longForm;
        }
    }
}
