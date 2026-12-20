using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using Wolf.Combat;
using Wolf.Core;
using Wolf.Save;
using Wolf.Settings;
using Wolf.Story;
using Wolf.Story.Unity;

namespace Wolf.Session
{
    /// <summary>One save slot as the load list shows it. <see cref="Damaged"/>: the slot itself is unreadable
    /// (its .bak is shown when that reads; a load falls back to it).</summary>
    public sealed class SlotInfo
    {
        public string Slot = "", Kind = "", Chapter = "", LastHub = "", Difficulty = "", SavedAtUtc = "";
        public DateTime? SavedLocal;
        public bool Damaged, Readable;
    }

    /// <summary>
    /// The session's moves between the title and play (tech 5.15): new game, continue, load, save, quit to title.
    /// Scenes load with GameMode.Loading on the stack; at the end the stack is Explore again, so screens push
    /// their own modes from Start (which runs after the load), never OnEnable.
    /// </summary>
    public static class SessionFlow
    {
        public const string TitleScene = "S_frontend", StoryScene = "S_story", FirstSequence = "dlg_pro_start", ManualPrefix = "manual_";
        /// <summary>Where a new game is played: the Prologue's Haldwick. S_story (the story alone) when it isn't built.</summary>
        public const string FirstLevel = "L_haldwick_867";
        public const int ManualSlots = 10; // tech 4.5: manual_1 to manual_10
        const string DifficultyKey = "difficulty";

        public static bool Loading => Services.TryGet(out GameModeService m) && m.Has(GameMode.Loading);

        public static void NewGame(Difficulty difficulty)
        {
            var settings = Services.Get<SettingsService>();
            if (!SettingsRules.CanStartOn(difficulty, settings.Profile.ValhallaUnlocked))
                throw new InvalidOperationException("Valhalla is locked until the saga is finished once");
            string scene = Application.CanStreamedLevelBeLoaded(FirstLevel) ? FirstLevel : StoryScene;
            MustLoad(scene);
            Services.Get<StoryService>().Replace(new StoryState());
            SetDifficulty(difficulty);
            Go(scene, FirstSequence);
        }

        /// <summary>Loads a slot (a damaged one from its .bak). Throws when neither reads: the caller tells the player.</summary>
        public static void Load(string slot)
        {
            var save = Services.Get<SaveService>().Read(slot);
            string scene = save.Resume.Scene;
            if (string.IsNullOrEmpty(scene) || !Application.CanStreamedLevelBeLoaded(scene)) scene = StoryScene;
            MustLoad(scene); // before anything changes, so the caller's failure leaves the session as it was
            Services.Get<StoryService>().Replace(save.Story);
            if (TryParse(save.Other.Str(DifficultyKey), out var d)) SetDifficulty(d);
            var settings = Services.Get<SettingsService>();
            settings.Profile.LastSlot = slot;
            settings.SaveSoon();
            Go(scene, string.IsNullOrEmpty(save.Resume.Sequence) ? FirstSequence : save.Resume.Sequence);
        }

        public static void QuitToTitle() => Go(TitleScene, null);

        /// <summary>The story moves to another scene and carries on there at <paramref name="sequence"/> (a level hands
        /// over when its part of the chapter is done).</summary>
        public static void Travel(string scene, string sequence) => Go(scene, sequence);

        public static void QuitGame()
        {
            if (Services.TryGet(out SettingsService settings)) settings.Flush();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        /// <summary>Platforms whose players quit from the game itself (consoles and the web never do).</summary>
        public static bool CanQuit => Application.isEditor || Application.platform == RuntimePlatform.WindowsPlayer
            || Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.LinuxPlayer;

        /// <summary>Tech 4.5: a save holds the state as it was at the start of its resume point, so none is taken
        /// mid-scene, mid-fight or mid-cutscene.</summary>
        public static bool CanSave => Services.TryGet(out GameModeService m) && !Loading
            && !m.Has(GameMode.Dialogue) && !m.Has(GameMode.Combat) && !m.Has(GameMode.Cutscene) && !m.Has(GameMode.ShieldWall);

        /// <summary>The running game's difficulty (the story context), Warrior when none is set.</summary>
        public static Difficulty RunDifficulty()
        {
            string word = Services.TryGet(out StoryService story) && story.State.Context.TryGetValue(DifficultyKey, out var w) ? w : null;
            TryParse(word, out var d);
            return d;
        }

        /// <summary>Where the next manual save goes: the first free manual_N, else the oldest one
        /// (<paramref name="overwrites"/>: the caller asks first).</summary>
        public static string NextManualSlot(out bool overwrites)
        {
            var saves = Services.Get<SaveService>();
            overwrites = false;
            for (int n = 1; n <= ManualSlots; n++)
                if (!saves.Exists(ManualPrefix + n)) return ManualPrefix + n;
            overwrites = true;
            var slots = Slots(); // newest first; an unreadable one sorts last, so it goes first
            for (int i = slots.Count - 1; i >= 0; i--)
                if (slots[i].Slot.StartsWith(ManualPrefix, StringComparison.Ordinal)) return slots[i].Slot;
            return ManualPrefix + 1;
        }

        /// <summary>Writes a manual slot from the session's story state. A Valhalla run has none (tech 5.18).
        /// shortcut: resumes at the last sequence the runner ran, in this scene; replace with the checkpoint system's
        /// resume point once it exists.</summary>
        public static void SaveManual(string slot)
        {
            if (RunDifficulty() == Difficulty.Valhalla) throw new InvalidOperationException("a Valhalla run has no manual saves");
            var story = Services.Get<StoryService>().State;
            var runner = UnityEngine.Object.FindAnyObjectByType<DialogueRunner>();
            var save = new SaveGame { Slot = slot, Kind = "manual", Build = Application.version, Unity = Application.unityVersion, Story = story };
            save.Resume.Scene = SceneManager.GetActiveScene().name;
            save.Resume.Sequence = runner != null ? runner.CurrentSequence ?? "" : "";
            if (story.Context.TryGetValue(DifficultyKey, out var word)) save.Other[DifficultyKey] = word;
            Services.Get<SaveService>().Write(save);
            var settings = Services.Get<SettingsService>();
            settings.Profile.LastSlot = slot;
            settings.SaveSoon();
        }

        /// <summary>Every slot on disk, newest first. Reads without side effects (no .bad copies, unlike a load).</summary>
        public static List<SlotInfo> Slots()
        {
            var saves = Services.Get<SaveService>();
            var list = new List<SlotInfo>();
            foreach (var path in Directory.GetFiles(saves.Folder, "*.json"))
            {
                string slot = Path.GetFileNameWithoutExtension(path);
                try { saves.PathOf(slot); } catch (ArgumentException) { continue; } // not a name the game writes
                var save = TryRead(path);
                bool damaged = save == null;
                if (damaged) save = TryRead(path + ".bak");
                list.Add(Info(slot, save, damaged));
            }
            list.Sort((a, b) => string.CompareOrdinal(b.SavedAtUtc, a.SavedAtUtc)); // ISO UTC sorts as text
            return list;
        }

        /// <summary>The newest slot that will load (of <paramref name="kind"/> if given), or null.</summary>
        public static SlotInfo Latest(string kind = null)
        {
            foreach (var s in Slots())
                if (s.Readable && (kind == null || s.Kind == kind)) return s;
            return null;
        }

        static SlotInfo Info(string slot, SaveGame save, bool damaged)
        {
            var info = new SlotInfo { Slot = slot, Damaged = damaged, Readable = save != null };
            if (save == null) return info;
            info.Kind = save.Kind;
            info.Chapter = save.Chapter;
            info.LastHub = save.LastHub;
            info.Difficulty = save.Other.Str(DifficultyKey);
            info.SavedAtUtc = save.SavedAtUtc ?? "";
            if (DateTime.TryParse(info.SavedAtUtc, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var utc))
                info.SavedLocal = utc.ToLocalTime();
            return info;
        }

        static SaveGame TryRead(string path)
        {
            try { return File.Exists(path) ? SaveGame.FromJson(File.ReadAllText(path)) : null; }
            catch (Exception e) when (e is SaveException || e is FormatException || e is IOException || e is InvalidCastException) { return null; }
        }

        static bool TryParse(string word, out Difficulty d)
        {
            d = Difficulty.Warrior;
            if (string.IsNullOrEmpty(word)) return false;
            try { d = CombatTables.ParseDifficulty(word); return true; }
            catch (ArgumentException) { return false; }
        }

        /// <summary>The run's difficulty lives in the story context (Combatant reads it); the settings screen shows it.
        /// Context first, so SettingsApplier sees no mid-run change to make.</summary>
        static void SetDifficulty(Difficulty d)
        {
            Services.Get<StoryService>().State.Context[DifficultyKey] = d.ToString().ToLowerInvariant();
            var settings = Services.Get<SettingsService>();
            if (settings.Current.Gameplay.Difficulty == d) return;
            var next = settings.Current.Clone();
            next.Gameplay.Difficulty = d;
            settings.Apply(next);
        }

        static void MustLoad(string scene)
        {
            if (!Application.CanStreamedLevelBeLoaded(scene)) throw new InvalidOperationException(scene + " is not in the build's scene list");
        }

        static void Go(string scene, string sequence)
        {
            var modes = Services.Get<GameModeService>();
            if (modes.Has(GameMode.Loading)) return;
            MustLoad(scene); // before time, audio or modes change, so callers' failure paths find them as they were
            Time.timeScale = 1f;
            AudioListener.pause = false;
            modes.Reset(GameMode.Explore);
            modes.Push(GameMode.Loading);
            // sceneLoaded comes after the new scene's Awake and before any Start (op.completed has no such promise),
            // so screens' Start sees Explore and the runner's Start begins this sequence.
            UnityEngine.Events.UnityAction<Scene, LoadSceneMode> arrived = null;
            arrived = (loaded, mode) =>
            {
                SceneManager.sceneLoaded -= arrived;
                modes.Reset(GameMode.Explore);
                var runner = sequence != null ? UnityEngine.Object.FindAnyObjectByType<DialogueRunner>() : null;
                if (runner != null) runner.StartSequence = sequence;
            };
            SceneManager.sceneLoaded += arrived;
            if (SceneManager.LoadSceneAsync(scene) == null) // not in the build's scene list (Unity has logged it)
            {
                SceneManager.sceneLoaded -= arrived;
                modes.Reset(GameMode.Explore);
            }
        }
    }
}
