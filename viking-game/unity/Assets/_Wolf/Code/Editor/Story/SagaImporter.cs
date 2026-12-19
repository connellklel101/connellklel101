using System.IO;
using UnityEditor.AssetImporters;
using Wolf.Story;
using Wolf.Story.Unity;

namespace Wolf.Editor
{
    /// <summary>Imports a .saga file as a SagaScriptAsset; parse errors show as import errors ("file:line: ...").</summary>
    [ScriptedImporter(1, "saga")]
    public sealed class SagaImporter : ScriptedImporter
    {
        public override void OnImportAsset(AssetImportContext ctx)
        {
            string text = File.ReadAllText(ctx.assetPath);
            string file = Path.GetFileName(ctx.assetPath);
            SagaFile parsed = SagaParser.Parse(text, file);

            var asset = UnityEngine.ScriptableObject.CreateInstance<SagaScriptAsset>();
            asset.name = Path.GetFileNameWithoutExtension(ctx.assetPath);
            asset.Set(file, text, parsed);
            ctx.AddObjectToAsset("saga", asset);
            ctx.SetMainObject(asset);

            foreach (SagaError e in parsed.Errors) ctx.LogImportError(e.ToString(), asset);
        }
    }
}
