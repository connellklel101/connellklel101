using System.IO;
using NUnit.Framework;

namespace Wolf.Tests
{
    /// <summary>The built scenes' UI has its PanelSettings: without them UI Toolkit draws nothing, silently.</summary>
    public sealed class SceneWiringTests
    {
        [TestCase("Assets/_Wolf/Scenes/Frontend/S_frontend.unity")]
        [TestCase("Assets/_Wolf/Scenes/Sandboxes/S_story.unity")]
        [TestCase("Assets/_Wolf/Scenes/Levels/act1/L_haldwick_867.unity")]
        [TestCase("Assets/_Wolf/Resources/WolfShell.prefab")]
        public void EveryUiDocumentHasPanelSettings(string path)
        {
            Assert.IsTrue(File.Exists(path), path + " is missing: run its builder");
            var text = File.ReadAllText(path);
            StringAssert.Contains("m_PanelSettings: {fileID: 11400000", text, "no UIDocument with panel settings in " + path);
            StringAssert.DoesNotContain("m_PanelSettings: {fileID: 0}", text, "a UIDocument without panel settings in " + path);
        }
    }
}
