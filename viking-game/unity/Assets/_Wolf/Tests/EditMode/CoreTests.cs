using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using Wolf.Core;
using Wolf.Save;
using Wolf.Story;

namespace Wolf.Tests
{
    public class CoreTests
    {
        readonly struct Ping { public readonly int N; public Ping(int n) { N = n; } }

        [Test]
        public void BusRaisesAndUnsubscribes()
        {
            var bus = new EventBus();
            var got = new List<int>();
            IDisposable second = null;
            var first = bus.Subscribe((in Ping p) => { got.Add(p.N); second?.Dispose(); });
            second = bus.Subscribe((in Ping p) => got.Add(100 + p.N));

            bus.Raise(new Ping(1)); // the first listener removes the second mid-raise; it must not run
            bus.Raise(new Ping(2));
            first.Dispose();
            bus.Raise(new Ping(3));

            CollectionAssert.AreEqual(new[] { 1, 2 }, got);
            Assert.AreEqual(0, bus.ListenerCount<Ping>());
        }

        [Test]
        public void MouseCaptureFollowsNestedMenusChoicesAndFocus()
        {
            var modes = new GameModeService(new EventBus());
            Assert.IsTrue(modes.CaptureMouse(true));
            modes.Push(GameMode.Combat);
            Assert.IsFalse(modes.CaptureMouse(false));
            Assert.IsTrue(modes.CaptureMouse(true));
            modes.Push(GameMode.Menu);
            modes.Push(GameMode.Menu);
            Assert.IsFalse(modes.CaptureMouse(true));
            modes.Pop(GameMode.Menu);
            Assert.IsFalse(modes.CaptureMouse(true));
            modes.Pop(GameMode.Menu);
            Assert.IsTrue(modes.CaptureMouse(true));
            modes.Push(GameMode.Dialogue);
            modes.ChoiceMenuOpen = true;
            Assert.IsFalse(modes.CaptureMouse(true));
            modes.ChoiceMenuOpen = false;
            Assert.IsTrue(modes.CaptureMouse(true));
        }

        [Test]
        public void ModeStackRaisesChanges()
        {
            var bus = new EventBus();
            var seen = new List<string>();
            bus.Subscribe((in ModeChanged m) => seen.Add(m.Old + ">" + m.New));
            var modes = new GameModeService(bus);
            modes.Push(GameMode.Stealth);
            modes.Push(GameMode.Dialogue);
            modes.Pop(GameMode.Dialogue);
            Assert.Throws<InvalidOperationException>(() => modes.Pop(GameMode.Combat));
            modes.Pop(GameMode.Stealth);
            Assert.Throws<InvalidOperationException>(() => modes.Pop(GameMode.Explore));
            CollectionAssert.AreEqual(new[] { "Explore>Stealth", "Stealth>Dialogue", "Dialogue>Stealth", "Stealth>Explore" }, seen);
            Assert.IsNull(GameModeService.TelemetryCode(GameMode.Loading));
            Assert.AreEqual("D", GameModeService.TelemetryCode(GameMode.Dialogue));
        }

        [Test]
        public void StoryServiceRaisesOneEventPerChange()
        {
            var bus = new EventBus();
            var story = new StoryService(bus);
            story.State.FactionValues[(int)Faction.Crown] = 5;
            var log = new List<string>();
            bus.Subscribe((in FactionChanged e) => log.Add("faction " + e.Faction + " " + e.Delta + " " + e.OldTier + ">" + e.NewTier));
            bus.Subscribe((in FlagChanged e) => log.Add("flag " + e.Id + " " + e.Old + ">" + e.New));
            bus.Subscribe((in CounterChanged e) => log.Add("counter " + e.Key + " " + e.Value));
            bus.Subscribe((in ItemChanged e) => log.Add("item " + e.Id + " " + e.Count));
            bus.Subscribe((in JournalChanged e) => log.Add("journal " + e.Kind + " " + e.Id));

            story.Apply(Effects.Parse("crown +10; set f = 2; oath +1; oath -3; give charter; codex x"));

            CollectionAssert.AreEqual(new[]
            {
                "faction Crown 10 Neutral>Trusted", "flag f false>2", "counter oath 1", "counter oath 0", "item charter 1", "journal Codex x",
            }, log);
        }

        [Test]
        public void SaveSlotsWriteReadAndFallBack()
        {
            string root = Path.Combine(Path.GetTempPath(), "wolf_save_test_" + Guid.NewGuid().ToString("N"));
            try
            {
                var saves = new SaveService(root);
                var a = new SaveGame { Slot = "auto_1" };
                a.Story.Oath = 2;
                saves.Write(a);
                a.Story.Oath = 3;
                saves.Write(a); // the first write is now the .bak

                Assert.AreEqual(3, saves.Read("auto_1").Story.Oath);
                File.WriteAllText(saves.PathOf("auto_1"), "{ broken");
                UnityEngine.TestTools.LogAssert.Expect(UnityEngine.LogType.Warning, new System.Text.RegularExpressions.Regex("unreadable"));
                Assert.AreEqual(2, saves.Read("auto_1").Story.Oath);
                Assert.Throws<ArgumentException>(() => saves.PathOf("../evil"));
            }
            finally
            {
                if (Directory.Exists(root)) Directory.Delete(root, true);
            }
        }
    }
}
