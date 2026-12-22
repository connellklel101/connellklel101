using System;
using Wolf.Session;

namespace Wolf.UI
{
    /// <summary>What a chapter, a place and a save are called on screen, from their ids.</summary>
    // shortcut: English text in code; move to the string tables with localization (tech 5.16).
    public static class Chapters
    {
        static readonly string[] Titles =
        {
            "The Night of Wolves", "Ulfr Sigtryggsson", "The Monastery Raid", "The Old Man in Chains", "The Spear-Thing",
            "The Ford at Ashby Ridge", "Heathen in a Christian Hall", "The Ealdorman’s Welcome", "The King’s Errand", "Proof",
            "Twelfth Night", "The Fen Kingdom", "Sigtrygg’s Truth"
        };

        public static int Count => Titles.Length;

        /// <summary>0 for the prologue, 11 for "ch11" and anything that starts so ("ch11_roam"); -1 for no chapter.</summary>
        public static int Number(string id)
        {
            if (string.IsNullOrEmpty(id)) return -1;
            if (id.StartsWith("pro", StringComparison.Ordinal)) return 0;
            return id.Length >= 4 && id.StartsWith("ch", StringComparison.Ordinal) && int.TryParse(id.Substring(2, 2), out int n) ? n : -1;
        }

        public static string Name(int n) => n == 0 ? "Prologue" : "Chapter " + n;

        /// <summary>A chapter past the list has no title yet: "".</summary>
        public static string Title(int n) => n >= 0 && n < Titles.Length ? Titles[n] : "";

        /// <summary>"Chapter 11: The Fen Kingdom", or as much of it as is known.</summary>
        public static string Full(string id)
        {
            int n = Number(id);
            if (n < 0) return "";
            string title = Title(n);
            return title.Length > 0 ? Name(n) + ": " + title : Name(n);
        }

        /// <summary>The chapter a sequence opens, or -1: only its first dated sequence shows a chapter card.</summary>
        public static int OpenedBy(string sequence) => sequence switch
        {
            "dlg_pro_start" => 0,
            "dlg_ch08_test" => 8,
            "dlg_ch09_board" => 9,
            "dlg_ch10_feast" => 10,
            "dlg_ch11_council" => 11,
            "dlg_ch12_arrow" => 12,
            _ => sequence != null && sequence.EndsWith("_start", StringComparison.Ordinal) ? Number(sequence.StartsWith("dlg_", StringComparison.Ordinal) ? sequence.Substring(4) : sequence) : -1,
        };

        public static string Place(string hub)
        {
            foreach (var h in SessionFlow.Hubs) if (h.id == hub) return h.title;
            return "";
        }

        /// <summary>"Autosave", "Quicksave", "Save 2".</summary>
        public static string Slot(string slot)
        {
            if (string.IsNullOrEmpty(slot)) return "";
            if (slot == "quick") return "Quicksave";
            string end = slot.Substring(slot.IndexOf('_') + 1);
            if (slot.StartsWith("auto_", StringComparison.Ordinal)) return end == "1" ? "Autosave" : "Autosave " + end;
            if (slot.StartsWith("manual_", StringComparison.Ordinal)) return "Save " + end;
            return char.ToUpperInvariant(slot[0]) + slot.Substring(1).Replace('_', ' ');
        }

        public static string Played(int seconds) => seconds < 60 ? "" : seconds < 3600 ? seconds / 60 + " min" : seconds / 3600 + " h " + (seconds / 60 % 60).ToString("00") + " min";
    }
}
