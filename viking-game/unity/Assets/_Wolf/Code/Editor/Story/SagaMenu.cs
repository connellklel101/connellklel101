using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using Wolf.Story;
using Wolf.Story.Unity;

namespace Wolf.Editor
{
    /// <summary>Validates every imported Saga file together (tech 6.5).</summary>
    public static class SagaMenu
    {
        [MenuItem("Wolf/Saga/Validate All")]
        public static void ValidateAllMenu() => ValidateAll();

        /// <summary>For -executeMethod Wolf.Editor.SagaMenu.ValidateAllBatch: exits 1 on any error.</summary>
        public static void ValidateAllBatch() => EditorApplication.Exit(ValidateAll().Ok ? 0 : 1);

        public static SagaReport ValidateAll()
        {
            var files = new List<SagaFile>();
            var externals = new HashSet<string>();
            foreach (string guid in AssetDatabase.FindAssets("t:" + nameof(SagaScriptAsset)))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var asset = AssetDatabase.LoadAssetAtPath(path, typeof(SagaScriptAsset)) as SagaScriptAsset;
                if (asset != null) files.Add(asset.Parse());
                externals.Add(Path.Combine(Path.GetDirectoryName(path), "external.txt"));
            }

            var program = new SagaProgram(files);
            // external.txt beside the Saga files lists sequences not written yet (as SagaCheck reads it)
            foreach (string x in externals)
                if (File.Exists(x)) program.AddExternal(File.ReadAllText(x));
            SagaReport report = SagaValidator.Validate(program);
            foreach (SagaError e in report.Errors) Debug.LogError("[Saga] " + e);
            foreach (SagaError w in report.Warnings) Debug.LogWarning("[Saga] " + w);
            Debug.Log("[Saga] validated " + files.Count + " file(s), " + program.Count + " sequence(s): "
                + report.Errors.Count + " error(s), " + report.Warnings.Count + " warning(s)");
            return report;
        }
    }
}
