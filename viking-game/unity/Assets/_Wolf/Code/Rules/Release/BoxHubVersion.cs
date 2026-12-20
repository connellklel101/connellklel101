using System;

namespace Wolf.Release
{
    /// <summary>
    /// The version line every build writes to version.txt beside the exe, in Box Hub's GameVersion form (tech 1.3.1):
    /// three whole numbers of at most six digits, <c>&lt;library id&gt;.&lt;build&gt;</c>. The library id says which game
    /// it is to Box Hub (0.1 and 0.2 are Hearthvale's, 1.0 Dust Devil Run, 2.0 Dead Air) and never changes.
    /// </summary>
    public static class BoxHubVersion
    {
        /// <summary>Proposed in tech 1.3.1; confirmed when Box Hub learns the Wolf.</summary>
        public const string LibraryId = "3.0";
        public const string FileName = "version.txt";
        /// <summary>Box Hub's sign that a folder holds the Wolf (as Dead Air's box-6.txt): in WolfOfTwoBloods_Data.</summary>
        public const string MarkerName = "box-wolf-1.txt";

        public static string Line(int build)
        {
            if (build < 0 || build > 999999) throw new ArgumentOutOfRangeException(nameof(build), build, "Box Hub takes 0-999999");
            return LibraryId + "." + build;
        }
    }
}
