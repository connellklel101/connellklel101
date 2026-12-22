using System;
using System.Collections.Generic;
using Wolf.Combat;

namespace Wolf.Settings
{
    public readonly struct ScreenSize : IEquatable<ScreenSize>
    {
        public readonly int Width, Height;
        public ScreenSize(int width, int height) { Width = width; Height = height; }
        public bool Equals(ScreenSize o) => Width == o.Width && Height == o.Height;
        public override bool Equals(object o) => o is ScreenSize s && Equals(s);
        public override int GetHashCode() => Width * 65536 + Height;
        public override string ToString() => Width + " x " + Height;
    }

    /// <summary>Pure helpers the settings screens and the applier share.</summary>
    public static class SettingsRules
    {
        // Old profiles only have the index. Prefer the saved name if the OS reordered screens.
        public static int MonitorIndex(GameSettings.GraphicsSection g, IReadOnlyList<string> names)
        {
            bool valid = g.Monitor >= 0 && g.Monitor < names.Count;
            if (string.IsNullOrEmpty(g.MonitorName)) return valid ? g.Monitor : -1;
            if (valid && names[g.Monitor] == g.MonitorName) return g.Monitor;
            for (int i = 0; i < names.Count; i++)
                if (names[i] == g.MonitorName) return i;
            return -1;
        }

        public const float SilentDb = -80f;

        /// <summary>The screen's modes as one entry per width x height, smallest first; <paramref name="current"/> is
        /// added if the list lacks it (a window dragged to an odd size).</summary>
        public static List<ScreenSize> Resolutions(IEnumerable<ScreenSize> modes, ScreenSize current)
        {
            var set = new HashSet<ScreenSize>();
            foreach (var m in modes) if (m.Width > 0 && m.Height > 0) set.Add(m);
            if (current.Width > 0 && current.Height > 0) set.Add(current);
            var list = new List<ScreenSize>(set);
            list.Sort((a, b) => a.Width != b.Width ? a.Width.CompareTo(b.Width) : a.Height.CompareTo(b.Height));
            return list;
        }

        /// <summary>The refresh rates offered at <paramref name="size"/>, rounded to 0.01 Hz, lowest first.</summary>
        public static List<double> RefreshRates(IEnumerable<(ScreenSize size, double hz)> modes, ScreenSize size)
        {
            var list = new List<double>();
            foreach (var (s, hz) in modes)
            {
                double r = Math.Round(hz, 2);
                if (s.Equals(size) && r > 0 && !list.Contains(r)) list.Add(r);
            }
            list.Sort();
            return list;
        }

        /// <summary>A volume slider's share (0..1) in decibels for a mixer: 20 log10, never below -80 (silence).</summary>
        public static float ToDecibels(float share)
        {
            if (!(share > 0f)) return SilentDb;
            return Math.Max(SilentDb, 20f * (float)Math.Log10(Math.Min(1f, share)));
        }

        /// <summary>Tech 5.18: mid-run difficulty may only be lowered, and never to or from Valhalla.</summary>
        public static bool CanChangeDifficulty(Difficulty from, Difficulty to) =>
            from == to || (from != Difficulty.Valhalla && to != Difficulty.Valhalla && to < from);

        /// <summary>The difficulties a new game may start on.</summary>
        public static bool CanStartOn(Difficulty d, bool valhallaUnlocked) => d != Difficulty.Valhalla || valhallaUnlocked;
    }
}
