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
            Assert.AreEqual("E   Wax tablet", Glyphs.Plain("{Interact}   Wax tablet", controls, false));
            Assert.AreEqual("X   Wax tablet", Glyphs.Plain("{Interact}   Wax tablet", controls, true));
            Assert.AreEqual("Hold E 2 s to yield.", Glyphs.Plain("Hold Interact 2 s to yield.", controls, false));
            Assert.AreEqual("Follow the road", Glyphs.Plain("Follow the road", controls, false));
            Assert.AreEqual("{Nothing}".Trim('{', '}'), Glyphs.Plain("{Nothing}", controls, false));
        }

        [Test]
        public void ALineWithKeysStandsAsideForWordsAndCaps()
        {
            var controls = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/_Wolf/Settings/Input/WolfControls.inputactions");
            var host = new VisualElement();
            var label = new Label();
            label.AddToClassList("hud-note");
            host.Add(label);
            Glyphs.Write(label, "Follow the road", controls, false);
            Assert.IsNull(Glyphs.Line(label), "plain words need no row");

            Glyphs.Write(label, "Brace! Hold {Block}\n{Interact} read", controls, false);
            var line = Glyphs.Line(label);
            Assert.AreEqual("Brace! Hold RMB\nE read", label.text);
            Assert.AreEqual(DisplayStyle.None, label.style.display.value);
            Assert.AreEqual(2, line.childCount);
            Assert.AreEqual(3, line[0].childCount);
            Assert.IsTrue(line[0][2].ClassListContains("wolf-key--mouse_r"));
            Assert.IsTrue(line[0][0].ClassListContains("hud-note"));
            Assert.IsFalse(line[0][2].ClassListContains("hud-note"));

            Glyphs.Write(label, "{Interact} read the stone", controls, true); // the same cells, dressed the other way about
            Assert.AreEqual(1, line.childCount);
            Assert.AreEqual("X", ((Label)line[0][0]).text);
            Assert.IsTrue(line[0][0].ClassListContains("wolf-key"));
            Assert.IsFalse(line[0][2].ClassListContains("wolf-key"));
            Assert.IsFalse(line[0][2].ClassListContains("wolf-key--mouse_r"));

            Glyphs.Write(label, "Done", controls, true);
            Assert.AreEqual(DisplayStyle.None, line.style.display.value);
            Assert.AreEqual("Done", label.text);
        }
    }
}
