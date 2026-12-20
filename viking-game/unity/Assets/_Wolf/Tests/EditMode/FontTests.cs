using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine.TextCore.Text;

namespace Wolf.Tests
{
    /// <summary>The theme's faces exist and draw every character the game's text uses (tech 5.15: never the default font).</summary>
    public sealed class FontTests
    {
        const string Fonts = "Assets/_Wolf/UI/Shared/Fonts/";

        [Test]
        public void ThemeNamesFontAssetsThatExist()
        {
            var theme = File.ReadAllText("Assets/_Wolf/UI/Shared/Theme.uss");
            var urls = Regex.Matches(theme, "-unity-font-definition:\\s*url\\(\"([^\"]+)\"\\)").Select(m => m.Groups[1].Value).ToList();
            Assert.That(urls.Count, Is.GreaterThanOrEqualTo(2), "the theme sets no body or display face");
            foreach (var url in urls)
                Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<FontAsset>("Assets/_Wolf/UI/Shared/" + url), url + ": run Wolf.EditorTools.FontAssetBuilder");
        }

        [TestCase("Alegreya-Regular")]
        [TestCase("Alegreya-Italic")]
        [TestCase("Alegreya-Bold")]
        [TestCase("Alegreya-BoldItalic")]
        [TestCase("Cinzel-Regular")]
        [TestCase("Cinzel-Bold")]
        public void FaceDrawsEveryCharacterInTheGame(string face)
        {
            var asset = AssetDatabase.LoadAssetAtPath<FontAsset>(Fonts + face + " SDF.asset");
            Assert.IsNotNull(asset, face + ": run Wolf.EditorTools.FontAssetBuilder");
            bool all = asset.HasCharacters(UsedCharacters(), out uint[] missing, true, true);
            Assert.IsTrue(all, face + " (with its fallbacks) lacks " + string.Join(" ", (missing ?? new uint[0]).Select(c => "U+" + c.ToString("X4"))));
        }

        /// <summary>Printable ASCII and everything else the story, the UI and the code's strings use.</summary>
        static string UsedCharacters()
        {
            var used = new HashSet<char>(Enumerable.Range(32, 95).Select(c => (char)c));
            foreach (var file in Directory.EnumerateFiles("Assets/_Wolf", "*.*", SearchOption.AllDirectories))
                if (file.EndsWith(".saga") || file.EndsWith(".json") || file.EndsWith(".uxml") || file.EndsWith(".cs"))
                    foreach (char c in File.ReadAllText(file))
                        if (c > 126 && !char.IsSurrogate(c)) used.Add(c);
            return new string(used.ToArray());
        }
    }
}
