using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using Wolf.Core;
using Wolf.Save;
using Wolf.Story.Unity;

namespace Wolf.Session
{
    /// <summary>
    /// Writes a checkpoint save each time the story passes a <c>checkpoint</c> (tech 4.5): the story state as it is
    /// at the top of the sequence it resumes (its own, or the goto's after it: the validator allows only those), so a reload resumes there, in
    /// this scene. Saves rotate through <see cref="Prefix"/>1 to <see cref="Slots"/>, oldest overwritten.
    /// </summary>
    public sealed class CheckpointService : MonoBehaviour
    {
        public const string Prefix = "auto_";
        public const int Slots = 3;

        public DialogueRunner Runner;
        IDisposable _sub;
        string _lastId, _lastSlot; // a checkpoint passed again (the hall after each talk) refreshes its own slot

        void Awake()
        {
            if (Runner == null) Runner = GetComponent<DialogueRunner>();
            _sub = Services.Events.Subscribe<CheckpointReached>(OnCheckpoint);
        }

        void OnDestroy() => _sub?.Dispose();

        void OnCheckpoint(in CheckpointReached e)
        {
            string sequence = Runner != null ? Runner.CheckpointSequence ?? Runner.CurrentSequence : null;
            if (string.IsNullOrEmpty(sequence) || !Services.TryGet(out SaveService saves) || !Services.TryGet(out StoryService story)) return;
            try
            {
                bool again = e.Id == _lastId && _lastSlot != null;
                string slot = again ? _lastSlot : NextSlot(saves);
                var save = new SaveGame
                {
                    Slot = slot, Kind = "checkpoint", Build = Application.version, Unity = Application.unityVersion,
                    Story = story.State, Chapter = ChapterOf(sequence),
                };
                save.Resume.Kind = "checkpoint";
                save.Resume.Id = e.Id;
                save.Resume.Sequence = sequence;
                save.Resume.Scene = SceneManager.GetActiveScene().name;
                if (story.State.Context.TryGetValue("difficulty", out var d)) save.Other["difficulty"] = d;
                saves.Write(save);
                _lastId = e.Id;
                _lastSlot = slot;
                if (!again) Services.Events.Raise(new CheckpointSaved(e.Id, slot));
            }
            catch (Exception ex) when (ex is System.IO.IOException || ex is UnauthorizedAccessException)
            {
                Debug.LogWarning("[Checkpoint] " + e.Id + " not saved: " + ex.Message); // play goes on; the next one tries again
            }
        }

        /// <summary>The first free auto slot, else the one written longest ago.</summary>
        static string NextSlot(SaveService saves)
        {
            string oldest = Prefix + 1;
            DateTime oldestAt = DateTime.MaxValue;
            for (int n = 1; n <= Slots; n++)
            {
                string slot = Prefix + n;
                if (!saves.Exists(slot)) return slot;
                var at = System.IO.File.GetLastWriteTimeUtc(saves.PathOf(slot));
                if (at < oldestAt) { oldestAt = at; oldest = slot; }
            }
            return oldest;
        }

        /// <summary>"dlg_pro_night" is in "pro", "dlg_ch01_hall" in "ch01".
        /// shortcut: read from the sequence id until StoryState keeps the chapter it is in.</summary>
        public static string ChapterOf(string sequence)
        {
            var parts = sequence.Split('_');
            return parts.Length >= 2 ? parts[1] : "";
        }
    }
}
