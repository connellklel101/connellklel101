using System;
using System.Collections.Generic;
using Wolf.Save;

namespace Wolf.Settings
{
    /// <summary>
    /// profile.json (tech 4.5): settings, the Valhalla unlock, endings and tutorials seen, the last slot played.
    /// Keys this build doesn't know (from a newer build) are kept and written back unchanged.
    /// </summary>
    public sealed class Profile
    {
        public const int Schema = 1;

        public GameSettings Settings = new GameSettings();
        public bool ValhallaUnlocked;
        public readonly List<string> EndingsSeen = new List<string>();
        public readonly List<string> TutorialsSeen = new List<string>();
        public string LastSlot = "";

        readonly JsonObject _raw = new JsonObject();

        /// <summary>Adds an ending; false if it was already seen.</summary>
        public bool MarkEndingSeen(string id) => Add(EndingsSeen, id);
        public bool MarkTutorialSeen(string id) => Add(TutorialsSeen, id);
        public bool TutorialSeen(string id) => TutorialsSeen.Contains(id);

        static bool Add(List<string> list, string id)
        {
            if (string.IsNullOrEmpty(id) || list.Contains(id)) return false;
            list.Add(id);
            return true;
        }

        public string ToJson()
        {
            var o = _raw;
            o["schema"] = Schema;
            o["settings"] = Settings.ToJson(o.Obj("settings"));
            o["valhallaUnlocked"] = ValhallaUnlocked;
            o["endingsSeen"] = new List<object>(EndingsSeen);
            o["tutorialsSeen"] = new List<object>(TutorialsSeen);
            o["lastSlot"] = LastSlot ?? "";
            return Json.Write(o);
        }

        /// <summary>Throws <see cref="FormatException"/> on text that isn't a JSON object.</summary>
        public static Profile FromJson(string text)
        {
            if (!(Json.Read(text) is JsonObject o)) throw new FormatException("profile: not a JSON object");
            var p = new Profile();
            foreach (var key in o.Keys) p._raw[key] = o[key];
            p.Settings.Read(o.Obj("settings"));
            p.Settings.Clamp();
            p.ValhallaUnlocked = o["valhallaUnlocked"] is bool v && v;
            Strings(o.List("endingsSeen"), p.EndingsSeen);
            Strings(o.List("tutorialsSeen"), p.TutorialsSeen);
            p.LastSlot = o.Str("lastSlot");
            return p;
        }

        static void Strings(List<object> from, List<string> into)
        {
            foreach (var x in from) if (x is string s) Add(into, s);
        }
    }
}
