using System.Collections.Generic;
using NUnit.Framework;
using Wolf.Combat;
using Wolf.Save;
using Wolf.Settings;

namespace Wolf.Tests
{
    public class SettingsTests
    {
        [Test]
        public void DefaultsAreTheDesignsAndAlreadyClamped()
        {
            var s = GameSettings.Defaults();
            Assert.IsFalse(s.Graphics.MotionBlur, "motion blur is off by default (5.17)");
            Assert.IsTrue(s.Accessibility.Subtitles, "subtitles are on by default (5.17)");
            Assert.AreEqual(QualityPreset.High, s.Graphics.Preset);
            Assert.IsTrue(s.IsPreset(QualityPreset.High));
            Assert.AreEqual(Difficulty.Warrior, s.Gameplay.Difficulty);
            var json = Json.Write(s.ToJson());
            Assert.AreEqual(json, Json.Write(s.Clone().Clamp().ToJson()), "defaults change nothing when clamped");
        }

        [Test]
        public void ClampPutsEveryValueInRange()
        {
            var s = new GameSettings();
            s.Graphics.RenderScale = 999; s.Graphics.FieldOfView = 10; s.Graphics.Brightness = -90; s.Graphics.Sharpness = -1;
            s.Graphics.FrameCap = 100; s.Graphics.Width = 1920; s.Graphics.Height = -5; s.Graphics.Monitor = -2;
            s.Audio.Music = 140; s.Audio.UI = -3;
            s.Gameplay.MouseSensY = float.NaN; s.Gameplay.StickSensX = 50f; s.Gameplay.HudOpacity = 0;
            s.Accessibility.UiScale = 300; s.Accessibility.CameraShake = -10;
            s.Graphics.Shadows = (ShadowQuality)42;
            s.Controls.Bindings = null;
            s.Clamp();
            Assert.AreEqual(200, s.Graphics.RenderScale);
            Assert.AreEqual(50, s.Graphics.FieldOfView);
            Assert.AreEqual(-50, s.Graphics.Brightness);
            Assert.AreEqual(0, s.Graphics.Sharpness);
            Assert.AreEqual(90, s.Graphics.FrameCap, "snapped to the nearest offered cap");
            Assert.AreEqual(0, s.Graphics.Width); Assert.AreEqual(0, s.Graphics.Height);
            Assert.AreEqual(0, s.Graphics.Monitor);
            Assert.AreEqual(100, s.Audio.Music); Assert.AreEqual(0, s.Audio.UI);
            Assert.AreEqual(1f, s.Gameplay.MouseSensY); Assert.AreEqual(5f, s.Gameplay.StickSensX);
            Assert.AreEqual(20, s.Gameplay.HudOpacity);
            Assert.AreEqual(120, s.Accessibility.UiScale); Assert.AreEqual(0, s.Accessibility.CameraShake);
            Assert.AreEqual(ShadowQuality.Off, s.Graphics.Shadows, "an undefined enum falls back to its first value");
            Assert.AreEqual("", s.Controls.Bindings);
        }

        [Test]
        public void PresetsSetTheDetailsAndAnyChangeMakesItCustom()
        {
            var s = new GameSettings();
            s.ApplyPreset(QualityPreset.Low);
            Assert.AreEqual(AntiAliasing.Off, s.Graphics.AntiAliasing);
            Assert.AreEqual(ShadowQuality.Low, s.Graphics.Shadows);
            Assert.IsTrue(s.IsPreset(QualityPreset.Low));
            Assert.IsFalse(s.IsPreset(QualityPreset.Ultra));
            s.Clamp();
            Assert.AreEqual(QualityPreset.Low, s.Graphics.Preset);

            s.Graphics.Shadows = ShadowQuality.Ultra;
            s.Clamp();
            Assert.AreEqual(QualityPreset.Custom, s.Graphics.Preset);

            s.ApplyPreset(QualityPreset.Ultra);
            s.Graphics.Bloom = false; // post effects aren't preset details
            s.Clamp();
            Assert.AreEqual(QualityPreset.Ultra, s.Graphics.Preset);
        }

        [Test]
        public void SavedMonitorFollowsTheScreenAcrossReorderingAndUnplugging()
        {
            var g = new GameSettings().Graphics;
            string[] names = {"Desk", "Side", "Side"};
            g.Monitor = 2;
            Assert.AreEqual(2,SettingsRules.MonitorIndex(g,names));
            g.MonitorName = "Side";
            Assert.AreEqual(2,SettingsRules.MonitorIndex(g,names));
            Assert.AreEqual(0,SettingsRules.MonitorIndex(g,new[]{"Side","Desk"}));
            Assert.AreEqual(-1,SettingsRules.MonitorIndex(g,new[]{"Desk"}));
            Assert.AreEqual(-1,SettingsRules.MonitorIndex(g,new string[0]));
        }

        [Test]
        public void JsonRoundTripsEveryField()
        {
            var s = new GameSettings();
            s.ApplyPreset(QualityPreset.Medium);
            s.Graphics.MonitorName = "Side"; s.Graphics.Monitor = 2;
            s.Graphics.Display = DisplayMode.Windowed; s.Graphics.Width = 2560; s.Graphics.Height = 1440; s.Graphics.RefreshHz = 143.86f;
            s.Audio.Voice = 37; s.Audio.Mono = true;
            s.Gameplay.MouseSensX = 0.12f; s.Gameplay.Sprint = PressMode.Toggle; s.Gameplay.Difficulty = Difficulty.Skald; s.Gameplay.Hints = HintLevel.Full;
            s.Controls.Bindings = "{\"bindings\":[{\"path\":\"<Keyboard>/f\"}]}";
            s.Accessibility.ColourBlind = ColourBlind.Tritanopia; s.Accessibility.SubtitleSize = SubtitleSize.Huge;
            s.Accessibility.ImpactFrames = false;
            s.Accessibility.ReduceMenuMotion = true;

            var text = Json.Write(s.ToJson());
            var back = new GameSettings();
            back.Read((JsonObject)Json.Read(text));
            Assert.AreEqual(text, Json.Write(back.ToJson()));
            Assert.AreEqual(0.12f, back.Gameplay.MouseSensX);
            Assert.IsFalse(back.Accessibility.ImpactFrames);
            Assert.IsTrue(back.Accessibility.ReduceMenuMotion);
            StringAssert.Contains("\"sprint\":\"Toggle\"", text, "enums are written by name");
            Assert.AreEqual(text, Json.Write(s.Clone().ToJson()));
        }

        [Test]
        public void BadValuesInTheFileKeepTheDefaults()
        {
            var s = new GameSettings();
            s.Read((JsonObject)Json.Read("{\"graphics\":{\"shadows\":\"Blurry\",\"vSync\":\"yes\",\"renderScale\":75},\"audio\":[]}"));
            Assert.AreEqual(ShadowQuality.High, s.Graphics.Shadows);
            Assert.IsTrue(s.Graphics.VSync);
            Assert.AreEqual(75, s.Graphics.RenderScale);
            Assert.AreEqual(80, s.Audio.Music);
        }

        [Test]
        public void ChangedSectionsNamesOnlyWhatDiffers()
        {
            var a = new GameSettings();
            var b = a.Clone();
            CollectionAssert.IsEmpty(a.ChangedSections(b));
            b.Audio.Master = 10; b.Accessibility.ReduceFlicker = true;
            CollectionAssert.AreEqual(new[] { GameSettings.AudioKey, GameSettings.AccessibilityKey }, a.ChangedSections(b));
        }

        [Test]
        public void ProfileRoundTripsAndKeepsUnknownKeys()
        {
            var p = new Profile { ValhallaUnlocked = true, LastSlot = "manual_3" };
            Assert.IsTrue(p.MarkEndingSeen("ending_hearth"));
            Assert.IsFalse(p.MarkEndingSeen("ending_hearth"));
            p.MarkTutorialSeen("tut_parry");
            p.Settings.Audio.Music = 12;

            var text = p.ToJson().Replace("\"schema\":1,", "\"schema\":1,\"fromNewerBuild\":{\"x\":5},")
                                 .Replace("\"graphics\":{", "\"graphics\":{\"rayTracing\":true,");
            var back = Profile.FromJson(text);
            Assert.IsTrue(back.ValhallaUnlocked);
            Assert.AreEqual("manual_3", back.LastSlot);
            CollectionAssert.AreEqual(new[] { "ending_hearth" }, back.EndingsSeen);
            Assert.IsTrue(back.TutorialSeen("tut_parry"));
            Assert.AreEqual(12, back.Settings.Audio.Music);

            back.Settings = back.Settings.Clone(); // as SettingsService.Apply does
            var again = back.ToJson();
            StringAssert.Contains("\"fromNewerBuild\":{\"x\":5}", again);
            StringAssert.Contains("\"rayTracing\":true", again);
        }

        [Test]
        public void ProfileRejectsTextThatIsNotAnObject()
        {
            Assert.Throws<System.FormatException>(() => Profile.FromJson("[1,2]"));
            Assert.Throws<System.FormatException>(() => Profile.FromJson("{\"settings\":"));
            Assert.AreEqual(0, Profile.FromJson("{}").EndingsSeen.Count);
        }

        [Test]
        public void ResolutionsAreDedupedSortedAndKeepTheCurrentOne()
        {
            var modes = new List<ScreenSize> { new ScreenSize(1920, 1080), new ScreenSize(1280, 720), new ScreenSize(1920, 1080), new ScreenSize(1920, 1200) };
            var list = SettingsRules.Resolutions(modes, new ScreenSize(1700, 900));
            CollectionAssert.AreEqual(new[] { new ScreenSize(1280, 720), new ScreenSize(1700, 900), new ScreenSize(1920, 1080), new ScreenSize(1920, 1200) }, list);

            var rates = SettingsRules.RefreshRates(new[] { (new ScreenSize(1920, 1080), 143.856), (new ScreenSize(1920, 1080), 60.0), (new ScreenSize(1920, 1080), 60.0001), (new ScreenSize(1280, 720), 75.0) }, new ScreenSize(1920, 1080));
            CollectionAssert.AreEqual(new[] { 60.0, 143.86 }, rates);
        }

        [Test]
        public void VolumeShareToDecibels()
        {
            Assert.AreEqual(0f, SettingsRules.ToDecibels(1f), 1e-4f);
            Assert.AreEqual(-6.0206f, SettingsRules.ToDecibels(0.5f), 1e-3f);
            Assert.AreEqual(-80f, SettingsRules.ToDecibels(0f));
            Assert.AreEqual(-80f, SettingsRules.ToDecibels(0.00001f));
            Assert.AreEqual(-80f, SettingsRules.ToDecibels(float.NaN));
        }

        [Test]
        public void DifficultyIsOnlyLoweredAndNeverToOrFromValhalla()
        {
            Assert.IsTrue(SettingsRules.CanChangeDifficulty(Difficulty.Berserker, Difficulty.Skald));
            Assert.IsTrue(SettingsRules.CanChangeDifficulty(Difficulty.Warrior, Difficulty.Warrior));
            Assert.IsFalse(SettingsRules.CanChangeDifficulty(Difficulty.Skald, Difficulty.Warrior));
            Assert.IsFalse(SettingsRules.CanChangeDifficulty(Difficulty.Valhalla, Difficulty.Berserker));
            Assert.IsFalse(SettingsRules.CanChangeDifficulty(Difficulty.Berserker, Difficulty.Valhalla));
            Assert.IsTrue(SettingsRules.CanChangeDifficulty(Difficulty.Valhalla, Difficulty.Valhalla));
            Assert.IsFalse(SettingsRules.CanStartOn(Difficulty.Valhalla, false));
            Assert.IsTrue(SettingsRules.CanStartOn(Difficulty.Valhalla, true));
        }

#if UNITY_5_3_OR_NEWER
        [Test]
        public void ServiceFallsBackToTheBackupAndKeepsTheDamagedFile()
        {
            string dir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "wolf_settings_" + System.Guid.NewGuid().ToString("N"));
            try
            {
                var bus = new Wolf.Core.EventBus();
                var first = new Wolf.Core.SettingsService(bus, dir);
                var next = first.Current.Clone();
                next.Graphics.Monitor = 1;
                next.Graphics.MonitorName = "Side";
                first.Apply(next);
                var saved = new Wolf.Core.SettingsService(bus, dir).Current.Graphics;
                Assert.AreEqual(1, saved.Monitor);
                Assert.AreEqual("Side", saved.MonitorName);
                next.Audio.Music = 33;
                var seen = new List<string>();
                using (bus.Subscribe((in Wolf.Core.SettingsChanged e) => seen.Add(e.Section)))
                    first.Apply(next);
                CollectionAssert.AreEqual(new[] { GameSettings.AudioKey }, seen);
                next.Audio.Music = 44;
                first.Apply(next); // profile.json has 44, its .bak 33

                System.IO.File.WriteAllText(first.FilePath, "{ broken");
                UnityEngine.TestTools.LogAssert.Expect(UnityEngine.LogType.Warning, new System.Text.RegularExpressions.Regex("unreadable"));
                var second = new Wolf.Core.SettingsService(bus, dir);
                Assert.AreEqual(33, second.Current.Audio.Music);
                Assert.AreEqual(1, System.IO.Directory.GetFiles(dir, "profile.json.bad-*").Length);
            }
            finally { if (System.IO.Directory.Exists(dir)) System.IO.Directory.Delete(dir, true); }
        }
#endif
    }
}
