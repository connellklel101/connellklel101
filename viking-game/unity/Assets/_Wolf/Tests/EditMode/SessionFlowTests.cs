using System.IO;
using NUnit.Framework;
using Wolf.Core;
using Wolf.Save;
using Wolf.Session;

namespace Wolf.Tests
{
    public class SessionFlowTests
    {
        string _root;
        SaveService _saves;

        [SetUp]
        public void SetUp()
        {
            _root = Path.Combine(Path.GetTempPath(), "wolf-slots-" + System.Guid.NewGuid().ToString("N"));
            _saves = new SaveService(_root);
            Services.Register(_saves);
        }

        [TearDown]
        public void TearDown()
        {
            Services.Unregister(_saves);
            Directory.Delete(_root, true);
        }

        void Write(string slot, string kind, string at, string difficulty = null)
        {
            var save = new SaveGame { Slot = slot, Kind = kind, SavedAtUtc = at, Chapter = "ch01" };
            if (difficulty != null) save.Other["difficulty"] = difficulty;
            _saves.Write(save);
        }

        [Test]
        public void SlotsAreNewestFirstWithTheirDetails()
        {
            Write("auto_1", "checkpoint", "2026-12-01T10:00:00Z");
            Write("manual", "manual", "2026-12-02T10:00:00Z", "berserker");
            var slots = SessionFlow.Slots();
            Assert.AreEqual(2, slots.Count);
            Assert.AreEqual("manual", slots[0].Slot);
            Assert.AreEqual("berserker", slots[0].Difficulty);
            Assert.AreEqual("ch01", slots[1].Chapter);
            Assert.IsTrue(slots[0].SavedLocal.HasValue);
            Assert.AreEqual("manual", SessionFlow.Latest().Slot);
            Assert.AreEqual("auto_1", SessionFlow.Latest("checkpoint").Slot);
        }

        [Test]
        public void ADamagedSlotShowsItsBackupAndListingChangesNothing()
        {
            Write("auto_1", "checkpoint", "2026-12-01T10:00:00Z");
            Write("auto_1", "checkpoint", "2026-12-03T10:00:00Z"); // the first write is now the .bak
            File.WriteAllText(_saves.PathOf("auto_1"), "{ broken");
            Write("auto_2", "checkpoint", "2026-12-02T10:00:00Z");
            File.WriteAllText(_saves.PathOf("auto_2"), "not json"); // new slot: no .bak

            var slots = SessionFlow.Slots();
            var one = slots.Find(s => s.Slot == "auto_1");
            var two = slots.Find(s => s.Slot == "auto_2");
            Assert.IsTrue(one.Damaged && one.Readable, "falls back to its .bak");
            Assert.AreEqual("2026-12-01T10:00:00Z", one.SavedAtUtc);
            Assert.IsTrue(two.Damaged && !two.Readable);
            Assert.AreEqual("auto_1", SessionFlow.Latest().Slot, "an unreadable slot is never offered to Continue");
            Assert.AreEqual(3, Directory.GetFiles(_saves.Folder).Length, "listing made no .bad copies");
        }

        [Test]
        public void ManualSavesFillFreeSlotsThenOverwriteTheOldest()
        {
            Write("manual_1", "manual", "2026-12-05T10:00:00Z");
            Assert.AreEqual("manual_2", SessionFlow.NextManualSlot(out bool full));
            Assert.IsFalse(full);
            for (int n = 2; n <= SessionFlow.ManualSlots; n++) Write("manual_" + n, "manual", "2026-12-0" + (n % 9 + 1) + "T11:00:00Z");
            Write("manual_7", "manual", "2026-11-30T10:00:00Z");
            Assert.AreEqual("manual_7", SessionFlow.NextManualSlot(out full));
            Assert.IsTrue(full);
        }
    }
}
