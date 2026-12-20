using Wolf.Story;

namespace Wolf.Core
{
    // Story and session events (tech 3.5). Small readonly structs: raising one allocates nothing.

    public readonly struct FlagChanged
    {
        public readonly string Id; public readonly Value Old, New;
        public FlagChanged(string id, Value old, Value now) { Id = id; Old = old; New = now; }
    }

    public readonly struct FactionChanged
    {
        public readonly Faction Faction; public readonly int Delta, Value; public readonly Tier OldTier, NewTier;
        public FactionChanged(Faction f, int delta, int value, Tier oldTier, Tier newTier) { Faction = f; Delta = delta; Value = value; OldTier = oldTier; NewTier = newTier; }
    }

    /// <summary>Name, Oath, silver, bonds, trust, memories, XP, HP, skill points: one event, keyed like the grammar.</summary>
    public readonly struct CounterChanged
    {
        public readonly string Key; public readonly int Delta, Value;
        public CounterChanged(string key, int delta, int value) { Key = key; Delta = delta; Value = value; }
    }

    public readonly struct ItemChanged
    {
        public readonly string Id; public readonly int Delta, Count;
        public ItemChanged(string id, int delta, int count) { Id = id; Delta = delta; Count = count; }
    }

    /// <summary>Codex, thoughts, wounds, skills, quests and player fields (name, age, weapon).</summary>
    public readonly struct JournalChanged
    {
        public readonly EffectKind Kind; public readonly string Id, Text;
        public JournalChanged(EffectKind kind, string id, string text) { Kind = kind; Id = id; Text = text; }
    }

    public readonly struct ChoiceMade
    {
        public readonly string Sequence, LineId; public readonly int Option; public readonly float DwellSeconds;
        public ChoiceMade(string sequence, string lineId, int option, float dwell) { Sequence = sequence; LineId = lineId; Option = option; DwellSeconds = dwell; }
    }

    public readonly struct SequenceStarted { public readonly string Id; public SequenceStarted(string id) { Id = id; } }
    public readonly struct SequenceEnded { public readonly string Id; public SequenceEnded(string id) { Id = id; } }
    public readonly struct ChapterStarted { public readonly string Id; public ChapterStarted(string id) { Id = id; } }
    public readonly struct CheckpointReached { public readonly string Id; public CheckpointReached(string id) { Id = id; } }
    /// <summary>A checkpoint's save was written to <see cref="Slot"/> (the HUD shows it was).</summary>
    public readonly struct CheckpointSaved { public readonly string Id, Slot; public CheckpointSaved(string id, string slot) { Id = id; Slot = slot; } }
    /// <summary>A sound something made at <see cref="At"/>, heard within <see cref="Radius"/> metres (tech 5.6).</summary>
    public readonly struct NoiseEmitted
    {
        public readonly UnityEngine.Vector3 At;
        public readonly float Radius;
        public NoiseEmitted(UnityEngine.Vector3 at, float radius) { At = at; Radius = radius; }
    }
    /// <summary>Fade the screen to black (<see cref="To"/> 1) or back (0) over <see cref="Seconds"/>, with an optional line on the black.</summary>
    public readonly struct ScreenFade
    {
        public readonly float To, Seconds;
        public readonly string Text;
        public ScreenFade(float to, float seconds, string text = null) { To = to; Seconds = seconds; Text = text; }
    }
    /// <summary>A short note for the HUD about the live objective ("Paw-prints in the flour").</summary>
    public readonly struct ObjectiveNote { public readonly string Text; public ObjectiveNote(string text) { Text = text; } }

    public readonly struct EncounterStarted
    {
        public readonly string Id, Kind;
        public EncounterStarted(string id, string kind) { Id = id; Kind = kind; }
    }

    public readonly struct EncounterEnded
    {
        public readonly string Id, Kind, Result;
        public EncounterEnded(string id, string kind, string result) { Id = id; Kind = kind; Result = result; }
    }

    public readonly struct PlayerDied
    {
        public readonly string Cause, Checkpoint;
        public PlayerDied(string cause, string checkpoint) { Cause = cause; Checkpoint = checkpoint; }
    }

    public readonly struct ModeChanged
    {
        public readonly GameMode Old, New;
        public ModeChanged(GameMode old, GameMode now) { Old = old; New = now; }
    }
}

namespace Wolf.Core
{
    public readonly struct CutsceneStarted
    {
        public readonly string Id, Part;
        public CutsceneStarted(string id, string part) { Id = id; Part = part; }
    }

    public readonly struct CutsceneEnded
    {
        public readonly string Id; public readonly bool Skipped;
        public CutsceneEnded(string id, bool skipped) { Id = id; Skipped = skipped; }
    }
}

namespace Wolf.Core
{
    /// <summary>A settings section was applied (a <c>Wolf.Settings.GameSettings</c> section key, e.g. "graphics").</summary>
    public readonly struct SettingsChanged
    {
        public readonly string Section;
        public SettingsChanged(string section) { Section = section; }
    }
}
