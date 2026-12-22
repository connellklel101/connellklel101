using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using Wolf.Cinematics;
using Wolf.Session;

namespace Wolf.Tests
{
    public class TitleVoyageTests
    {
        static readonly string Folder = System.Environment.GetEnvironmentVariable("WOLF_COURT_SHOTS");

        // What a player sees: the camera's picture with the menu drawn over it.
        static IEnumerator Picture(string name, TitleVoyage voyage, UIDocument menu, int w = 1920, int h = 1080)
        {
            if (string.IsNullOrEmpty(Folder)) yield break;
            Directory.CreateDirectory(Folder);
            var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var panel = menu.panelSettings;
            bool clear = panel.clearColor;
            var shot = new Texture2D(w, h, TextureFormat.RGB24, false);
            try
            {
                voyage.Lens.targetTexture = rt;
                panel.clearColor = false;
                panel.targetTexture = rt;
                yield return null;
                yield return null;
                yield return null; // WaitForEndOfFrame never comes in batch mode
                RenderTexture.active = rt;
                shot.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                RenderTexture.active = null;
                File.WriteAllBytes(Path.Combine(Folder, name + ".png"), shot.EncodeToPNG());
            }
            finally
            {
                voyage.Lens.targetTexture = null;
                panel.targetTexture = null;
                panel.clearColor = clear;
                Object.Destroy(shot);
                Object.Destroy(rt);
            }
        }

        // The title's shell keeps the controls; the next test needs them back.
        [UnityTearDown]
        public IEnumerator LeaveTheTitle()
        {
            var title = SceneManager.GetSceneByName(SessionFlow.TitleScene);
            if (!title.isLoaded) yield break;
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheTitle"));
            yield return SceneManager.UnloadSceneAsync(title);
            Core.Services.Get<Core.GameModeService>().Reset(Core.GameMode.Explore);
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator TheShipRidesALiveSea()
        {
            yield return SceneManager.LoadSceneAsync(SessionFlow.TitleScene);
            var voyage = Object.FindAnyObjectByType<TitleVoyage>();
            var menu = Object.FindObjectsByType<UIDocument>().First(d => d.rootVisualElement?.Q("page-title") != null);
            Assert.IsNotNull(voyage);
            Assert.AreEqual(4, voyage.Crashes.Length);
            Assert.IsTrue(voyage.SeaBed && voyage.Creak && voyage.Crashes.All(c => c), "a sea sound is missing");
            yield return new WaitForSecondsRealtime(1.5f);
            float low = 9, high = -9, tilt = 0, start = Time.realtimeSinceStartup;
            int picture = 0;
            float next = 0;
            while (Time.realtimeSinceStartup - start < 14)
            {
                var ship = voyage.Ship;
                low = Mathf.Min(low, ship.position.y);
                high = Mathf.Max(high, ship.position.y);
                tilt = Mathf.Max(tilt, Vector3.Angle(Vector3.up, ship.up));
                var eye = voyage.Lens.transform.position;
                Assert.Greater(eye.y, voyage.Sea.Height(eye.x, eye.z) + .1f, "the camera went under");
                if (Time.realtimeSinceStartup - start > next && picture < 7) { next += 1.7f; yield return Picture("title_" + picture++, voyage, menu); }
                yield return null;
            }
            TestContext.WriteLine($"heave {low:0.00} to {high:0.00} m, tilt {tilt:0.0} degrees, {voyage.Blows} blows");
            Assert.Greater(high - low, .15f, "the ship does not heave");
            Assert.Less(high - low, 1.8f, "the ship leaps");
            Assert.That(tilt, Is.InRange(1.5f, 18f));
            Assert.Greater(voyage.Blows, 4, "no wave broke on the hull");
            if (!string.IsNullOrEmpty(Folder))
            {
                var big = voyage.Lens.targetTexture = new RenderTexture(2560, 1440, 24);
                yield return PlayWait.Frames(20);
                var took = new System.Collections.Generic.List<float>();
                for (int i = 0; i < 240; i++) { yield return null; took.Add(Time.unscaledDeltaTime * 1000); }
                took.Sort();
                TestContext.WriteLine($"frame at 2560x1440: median {took[120]:0.0} ms, 95th {took[228]:0.0} ms");
                voyage.Lens.targetTexture = null;
                Object.Destroy(big);
            }
            foreach (TitleVoyage.Shot shot in System.Enum.GetValues(typeof(TitleVoyage.Shot)))
            {
                if (shot == TitleVoyage.Shot.Title) continue;
                voyage.Show(shot);
                yield return new WaitForSecondsRealtime(string.IsNullOrEmpty(Folder) ? .2f : 3.4f);
                yield return Picture("shot_" + shot, voyage, menu);
            }
        }

        [Test]
        public void TheShipFloatsLevelAndNeverCapsizes()
        {
            var sea = new OpenSea(3.1f);
            var ship = new ShipFloat(sea, -.05f);
            float worst = 0, mean = 0;
            for (int i = 0; i < 60 * 300; i++)
            {
                ship.Advance(1f / 60f);
                worst = Mathf.Max(worst, Quaternion.Angle(Quaternion.identity, ship.Rotation));
                mean += ship.Position.y;
            }
            Assert.Less(worst, 17f);
            Assert.That(mean / (60 * 300), Is.EqualTo(.05f).Within(.12f), "the hull should rest at its waterline");
        }
    }
}
