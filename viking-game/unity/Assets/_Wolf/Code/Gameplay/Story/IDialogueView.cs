using System;
using System.Collections.Generic;

namespace Wolf.Story.Unity
{
    /// <summary>A line as the screen shows it (tech 5.7.4): speaker name, text and its tongue.</summary>
    public readonly struct DialogueLine
    {
        public readonly string Speaker, Text, Lang;
        public readonly bool Thought;
        public DialogueLine(string speaker, string text, string lang, bool thought) { Speaker = speaker; Text = text; Lang = lang; Thought = thought; }
    }

    /// <summary>One option as shown: greyed with its reason when locked (tech 5.7.2).</summary>
    public readonly struct ChoiceView
    {
        public readonly string Text, LockReason, Hint;
        public readonly bool Locked;
        public ChoiceView(string text, bool locked, string lockReason, string hint) { Text = text; Locked = locked; LockReason = lockReason; Hint = hint; }
    }

    /// <summary>What the Saga host needs from the dialogue screen. Systems never touch visual elements (tech 5.15).</summary>
    public interface IDialogueView
    {
        void ShowLine(in DialogueLine line);
        void HideLine();
        void ShowChoices(string prompt, IReadOnlyList<ChoiceView> options, bool key, bool timed);
        /// <summary>Remaining share of a timed choice, 1 to 0.</summary>
        void SetTimer(float share);
        void HideChoices();
        /// <summary>Raised with the option's index in the list shown.</summary>
        event Action<int> Chosen;
        /// <summary>Moves keyboard/gamepad focus; +1 down, -1 up.</summary>
        void MoveFocus(int delta);
        /// <summary>Index of the focused option, -1 if none.</summary>
        int Focused { get; }
    }
}
