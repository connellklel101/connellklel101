using NUnit.Framework;
using UnityEditor;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Wolf.UI;

namespace Wolf.Tests
{
    public sealed class UiTextTests
    {
        [Test]
        public void ChaptersAreNamedFromTheirIds()
        {
            Assert.AreEqual(0, Chapters.Number("pro"));
            Assert.AreEqual(11, Chapters.Number("ch11_roam"));
            Assert.AreEqual(-1, Chapters.Number("sandbox"));
            Assert.AreEqual(-1, Chapters.Number(null));
            Assert.AreEqual("Chapter 11: The Fen Kingdom", Chapters.Full("ch11"));
            Assert.AreEqual("Chapter 40", Chapters.Full("ch40"));
            Assert.AreEqual("", Chapters.Full(""));
            Assert.AreEqual(3, Chapters.OpenedBy("dlg_ch03_start"));
            Assert.AreEqual(12, Chapters.OpenedBy("dlg_ch12_arrow"));
            Assert.AreEqual(-1, Chapters.OpenedBy("dlg_ch04_dawn"));
            Assert.AreEqual("", Chapters.Title(Chapters.OpenedBy("ch03_spring_tide")));
        }

        [Test]
        public void SavesReadAsAPlayerWouldNameThem()
        {
            Assert.AreEqual("Autosave", Chapters.Slot("auto_1"));
            Assert.AreEqual("Autosave 3", Chapters.Slot("auto_3"));
            Assert.AreEqual("Quicksave", Chapters.Slot("quick"));
            Assert.AreEqual("Save 10", Chapters.Slot("manual_10"));
            Assert.AreEqual("", Chapters.Played(59));
            Assert.AreEqual("21 min", Chapters.Played(1260));
            Assert.AreEqual("7 h 05 min", Chapters.Played(25500));
        }

        [Test]
        public void KeysAreDrawnForTheDeviceInUse()
        {
            var key = new Label();
            Glyphs.Put(key, "LMB", false);
            Assert.IsTrue(key.ClassListContains("wolf-key--mouse_l"));
            Assert.AreEqual("", key.text);
            Glyphs.Put(key, "E", false);
            Assert.IsFalse(key.ClassListContains("wolf-key--mouse_l"));
            Assert.AreEqual("E", key.text);
            Glyphs.Put(key, "X", true);
            Assert.IsTrue(key.ClassListContains("wolf-key--round"));

            var controls = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/_Wolf/Settings/Input/WolfControls.inputactions");
            string both = controls.FindAction("Gameplay/Interact").GetBindingDisplayString();
            StringAssert.Contains(" | ", both);
            Assert.AreEqual("E   Wax tablet", Glyphs.Plain(both + "   Wax tablet", controls, false));
            Assert.AreEqual("X   Wax tablet", Glyphs.Plain(both + "   Wax tablet", controls, true));
            Assert.AreEqual("Follow the road", Glyphs.Plain("Follow the road", controls, false));
        }
    }
}
