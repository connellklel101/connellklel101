using NUnit.Framework;
using Wolf.Save;
using Wolf.Story;

namespace Wolf.Tests
{
    public class SaveTests
    {
        static SaveGame Sample()
        {
            var save = new SaveGame { Build = "0.1.7", Unity = "7000.0.0a22", Slot = "manual_2", Kind = "manual", SavedAtUtc = "2026-12-19T10:00:00Z", Chapter = "ch01", LastHub = "hub_winter" };
            save.Resume = new ResumePoint { Kind = "checkpoint", Id = "cp_ch01_holmgang", Sequence = "dlg_ch01_holmgang", Scene = "Ch01_Steading", Spawn = "ring" };
            Effects.Parse("kin +25; crown -12; name -4; oath +2; bond.eydis +3; trust.cenwulf +2; set bjarki_dead; set a2_route = \"postern\"; " +
                          "set a2_count = 3; clear spared_boy; give charter; give bandage 2; codex sigtrygg; thought \"Quote \\\"me\\\"\\nnow\"; " +
                          "quest sq_thrall active \"Find the thrall\"; playerName Ulfr; playerAge teen; weapon dane_axe; xp +40; hp -30; skill wolf.fury.1; wound bleeding")
                   .Apply(save.Story);
            save.Story.HubStates["sigtrygg_steading"] = "winter";
            save.Story.ChoicesLog.Add(new ChoiceRecord("dlg_pro_hall", "pro_0042", 1));
            return save;
        }

        [Test]
        public void RoundTripKeepsEverything()
        {
            var a = Sample();
            string text = a.ToJson();
            var b = SaveGame.FromJson(text);

            Assert.AreEqual(text, b.ToJson(), "a reloaded save writes the same bytes");
            var s = b.Story;
            Assert.AreEqual(25, s.Faction(Faction.Kin));
            Assert.AreEqual(-12, s.Faction(Faction.Crown));
            Assert.AreEqual(-4, s.Name);
            Assert.AreEqual(2, s.Oath);
            Assert.AreEqual(3, s.Bonds["bond.eydis"]);
            Assert.AreEqual(2, s.Bonds["trust.cenwulf"]);
            Assert.IsTrue(s.Flag("bjarki_dead").Truthy);
            Assert.AreEqual(ValueKind.Bool, s.Flag("spared_boy").Kind);
            Assert.IsFalse(s.Flag("spared_boy").Truthy);
            Assert.AreEqual("postern", s.Flag("a2_route").Text);
            Assert.AreEqual(3, s.Flag("a2_count").Int);
            Assert.AreEqual(2, s.Items["bandage"]);
            Assert.AreEqual("Quote \"me\"\nnow", s.Thoughts[0]);
            Assert.AreEqual("Find the thrall", s.Quests["sq_thrall"].Text);
            Assert.AreEqual("Ulfr", s.PlayerName);
            Assert.AreEqual("teen", s.PlayerAge);
            Assert.AreEqual("dane_axe", s.Weapon);
            Assert.AreEqual(70, s.Hp);
            Assert.IsTrue(s.Skills.Contains("wolf.fury.1"));
            Assert.AreEqual("winter", s.HubStates["sigtrygg_steading"]);
            Assert.AreEqual("pro_0042", s.ChoicesLog[0].LineId);
            Assert.AreEqual("dlg_ch01_holmgang", b.Resume.Sequence);
            Assert.AreEqual("ch01", b.Chapter);
            Assert.AreEqual("manual_2", b.Slot);
        }

        [Test]
        public void UnknownSectionsSurviveARewrite()
        {
            string text = Sample().ToJson();
            // A later build adds a section; this build must carry it through untouched.
            var root = (JsonObject)Json.Read(text);
            root["world"] = new JsonObject { ["day"] = 12L, ["chests"] = new System.Collections.Generic.List<object> { "c1", "c2" } };
            var header = (JsonObject)root["header"];
            var body = new JsonObject();
            foreach (var k in root.Keys) if (k != "header") body[k] = root[k];
            header["checksum"] = "sha256:" + Sha(Json.Write(body));

            var reread = SaveGame.FromJson(Json.Write(root)).ToJson();
            StringAssert.Contains("\"world\":{\"day\":12,\"chests\":[\"c1\",\"c2\"]}", reread);
        }

        [Test]
        public void DamagedOrForeignSavesAreRefused()
        {
            string text = Sample().ToJson();
            Assert.Throws<SaveException>(() => SaveGame.FromJson(text.Replace("\"oath\":2", "\"oath\":3")));
            Assert.Throws<SaveException>(() => SaveGame.FromJson(text.Replace("wolf-of-two-bloods", "another-game")));
            Assert.Throws<SaveException>(() => SaveGame.FromJson(text.Replace("\"schema\":1", "\"schema\":2")));
            Assert.Throws<System.FormatException>(() => SaveGame.FromJson(text.Substring(0, text.Length / 2)));
        }

        [Test]
        public void LoadingClampsOutOfRangeValues()
        {
            var save = Sample();
            save.Other["note"] = "x";
            var root = (JsonObject)Json.Read(save.ToJson());
            var story = (JsonObject)root["story"];
            story["oath"] = 99L;
            story["name"] = -50L;
            ((JsonObject)story["factions"])["kin"] = 500L;
            ((JsonObject)story["bond"])["eydis"] = 9L;
            var body = new JsonObject();
            foreach (var k in root.Keys) if (k != "header") body[k] = root[k];
            ((JsonObject)root["header"])["checksum"] = "sha256:" + Sha(Json.Write(body));

            var s = SaveGame.FromJson(Json.Write(root)).Story;
            Assert.AreEqual(5, s.Oath);
            Assert.AreEqual(-10, s.Name);
            Assert.AreEqual(100, s.Faction(Faction.Kin));
            Assert.AreEqual(5, s.Bonds["bond.eydis"]);
        }

        [Test]
        public void JsonReadsWhatItWrites()
        {
            var o = new JsonObject { ["a"] = 1L, ["b"] = -2.5, ["c"] = "x\u0001y", ["d"] = true, ["e"] = null, ["f"] = new System.Collections.Generic.List<object>() };
            string t = Json.Write(o);
            Assert.AreEqual(t, Json.Write(Json.Read(t)));
            Assert.AreEqual(-2.5, ((JsonObject)Json.Read(" { \"b\" : -2.5e0 } ")).Num("b"));
        }

        static string Sha(string text)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                var sb = new System.Text.StringBuilder();
                foreach (byte b in sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(text))) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}
