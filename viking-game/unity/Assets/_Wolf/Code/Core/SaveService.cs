using System;
using System.IO;
using Wolf.Save;

namespace Wolf.Core
{
    /// <summary>
    /// Save slots on disk (tech 4.5): <c>saves/&lt;slot&gt;.json</c> under the given folder (persistentDataPath in play).
    /// A write goes to a .tmp file first and then replaces the slot, keeping the old one as .bak, so a crash mid-write
    /// never leaves a broken slot. A damaged slot falls back to its .bak.
    /// </summary>
    public sealed class SaveService
    {
        public readonly string Folder;

        public SaveService(string root)
        {
            Folder = Path.Combine(root, "saves");
            Directory.CreateDirectory(Folder);
        }

        public string PathOf(string slot)
        {
            foreach (char c in slot)
                if (!(char.IsLetterOrDigit(c) || c == '_' || c == '-')) throw new ArgumentException("bad slot name: " + slot);
            return Path.Combine(Folder, slot + ".json");
        }

        public bool Exists(string slot) => File.Exists(PathOf(slot));

        public void Write(SaveGame save)
        {
            string path = PathOf(save.Slot);
            string tmp = path + ".tmp";
            if (string.IsNullOrEmpty(save.SavedAtUtc)) save.SavedAtUtc = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");
            File.WriteAllText(tmp, save.ToJson());
            if (File.Exists(path)) File.Replace(tmp, path, path + ".bak");
            else File.Move(tmp, path);
        }

        /// <summary>Reads a slot; a damaged one is set aside as .bad-&lt;time&gt; and its .bak read instead.</summary>
        public SaveGame Read(string slot)
        {
            string path = PathOf(slot);
            try
            {
                return SaveGame.FromJson(File.ReadAllText(path));
            }
            catch (Exception e) when (e is SaveException || e is FormatException)
            {
                string bak = path + ".bak";
                if (!File.Exists(bak)) throw;
                UnityEngine.Debug.LogWarning("[Save] slot " + slot + " is unreadable (" + e.Message + "); using its backup");
                File.Copy(path, path + ".bad-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss"), true);
                return SaveGame.FromJson(File.ReadAllText(bak));
            }
        }

        public void Delete(string slot)
        {
            string path = PathOf(slot);
            if (File.Exists(path)) File.Delete(path);
            if (File.Exists(path + ".bak")) File.Delete(path + ".bak");
        }
    }
}
