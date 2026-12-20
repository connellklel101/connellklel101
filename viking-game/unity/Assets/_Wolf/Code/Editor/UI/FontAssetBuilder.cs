using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.TextCore.Text;

namespace Wolf.EditorTools
{
    /// <summary>
    /// TextCore font assets for the UI theme (tech 5.15): Alegreya the body face, Cinzel the display face, each with its
    /// bold and italic cuts in the weight table and Noto Sans Runic behind both for the runes. Theme.uss names them.
    /// Batch: -executeMethod Wolf.EditorTools.FontAssetBuilder.BuildBatch. An asset that exists is kept, so its guid holds.
    /// </summary>
    public static class FontAssetBuilder
    {
        const string Dir = "Assets/_Wolf/UI/Shared/Fonts/";

        [MenuItem("Wolf/Build Font Assets")]
        public static void Build()
        {
            var runes = Make("NotoSansRunic-Regular", null);
            var body = Make("Alegreya-Regular", runes);
            body.fontWeightTable[4].italicTypeface = Make("Alegreya-Italic", runes);
            body.fontWeightTable[7].regularTypeface = Make("Alegreya-Bold", runes);
            body.fontWeightTable[7].italicTypeface = Make("Alegreya-BoldItalic", runes);
            var display = Make("Cinzel-Regular", runes);
            display.fontWeightTable[7].regularTypeface = Make("Cinzel-Bold", runes);
            EditorUtility.SetDirty(body);
            EditorUtility.SetDirty(display);
            AssetDatabase.SaveAssets();
            // A theme imported before the assets existed holds a dead url: read it again.
            AssetDatabase.ImportAsset("Assets/_Wolf/UI/Shared/Theme.uss", ImportAssetOptions.ForceUpdate);
            Debug.Log("[Fonts] built: " + body.name + ", " + display.name + ", " + runes.name);
        }

        public static void BuildBatch()
        {
            try { Build(); EditorApplication.Exit(0); }
            catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        static FontAsset Make(string name, FontAsset fallback)
        {
            string path = Dir + name + " SDF.asset";
            var asset = AssetDatabase.LoadAssetAtPath<FontAsset>(path);
            if (asset == null)
            {
                var font = AssetDatabase.LoadAssetAtPath<Font>(Dir + name + ".ttf");
                if (font == null) throw new InvalidOperationException("missing font " + Dir + name + ".ttf");
                // Dynamic: glyphs are added from the font as text needs them, in the editor and in the player.
                asset = FontAsset.CreateFontAsset(font, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
                if (asset == null) throw new InvalidOperationException("TextCore could not read " + name);
                asset.name = name + " SDF";
                AssetDatabase.CreateAsset(asset, path);
                asset.atlasTextures[0].name = name + " Atlas";
                asset.material.name = name + " Material";
                AssetDatabase.AddObjectToAsset(asset.atlasTextures[0], asset);
                AssetDatabase.AddObjectToAsset(asset.material, asset);
            }
            // The build ships an empty atlas, so glyphs the editor added never bloat it (not public in TextCore).
            var so = new SerializedObject(asset);
            var clear = so.FindProperty("m_ClearDynamicDataOnBuild");
            if (clear != null) { clear.boolValue = true; so.ApplyModifiedPropertiesWithoutUndo(); }
            if (fallback != null) asset.fallbackFontAssetTable = new System.Collections.Generic.List<FontAsset> { fallback };
            EditorUtility.SetDirty(asset);
            return asset;
        }
    }
}
