using System;
using System.IO;
using Wolf.Settings;

namespace Wolf.Core
{
    /// <summary>
    /// The player's profile.json (tech 4.5, 5.17): loaded once at boot, written safely like a save slot (.tmp, then
    /// replace, the old file kept as .bak). A damaged file is moved aside as .bad-&lt;time&gt; and its .bak read
    /// instead, else defaults. Screens edit a <see cref="GameSettings.Clone"/> and hand it to <see cref="Apply"/>.
    /// </summary>
    public sealed class SettingsService
    {
        public readonly string FilePath;
        readonly EventBus _bus;
        bool _dirty;

        public Profile Profile { get; private set; }
        public GameSettings Current => Profile.Settings;

        public SettingsService(EventBus bus, string root)
        {
            _bus = bus;
            Directory.CreateDirectory(root);
            FilePath = Path.Combine(root, "profile.json");
            Profile = Load(FilePath);
        }

        /// <summary>Clamps and keeps <paramref name="next"/> (a copy), saves, then raises SettingsChanged once per changed section.</summary>
        public void Apply(GameSettings next)
        {
            var clean = next.Clone().Clamp();
            var changed = Current.ChangedSections(clean);
            Profile.Settings = clean;
            Save();
            foreach (var section in changed) _bus.Raise(new SettingsChanged(section));
        }

        /// <summary>For small profile changes (a tutorial seen, the last slot): written at the next <see cref="Flush"/>.</summary>
        public void SaveSoon() => _dirty = true;

        public void Flush()
        {
            if (_dirty) Save();
        }

        public void Save()
        {
            _dirty = false;
            string tmp = FilePath + ".tmp";
            try
            {
                File.WriteAllText(tmp, Profile.ToJson());
                if (File.Exists(FilePath)) File.Replace(tmp, FilePath, FilePath + ".bak");
                else File.Move(tmp, FilePath);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                _dirty = true; // try again at the next flush; the old file is untouched
                UnityEngine.Debug.LogWarning("[Settings] could not write " + FilePath + ": " + e.Message);
            }
        }

        static Profile Load(string path)
        {
            string bak = path + ".bak";
            if (!File.Exists(path)) return File.Exists(bak) ? TryRead(bak) ?? new Profile() : new Profile();
            var p = TryRead(path);
            if (p != null) return p;
            UnityEngine.Debug.LogWarning("[Settings] " + path + " is unreadable; kept as .bad, using its backup or the defaults");
            try { File.Move(path, path + ".bad-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss")); }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                UnityEngine.Debug.LogWarning("[Settings] could not set " + path + " aside: " + e.Message);
            }
            return (File.Exists(bak) ? TryRead(bak) : null) ?? new Profile();
        }

        static Profile TryRead(string path)
        {
            try { return Profile.FromJson(File.ReadAllText(path)); }
            // a locked or forbidden file reads as damaged: the boot must go on with the defaults
            catch (Exception e) when (e is FormatException || e is IOException || e is UnauthorizedAccessException) { return null; }
        }
    }
}
