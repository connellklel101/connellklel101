namespace Wolf.Story
{
    /// <summary>A choice option as offered: hidden options (if false) must not be shown; locked ones show their reason.</summary>
    public sealed class OfferedOption
    {
        public readonly ChoiceOption Option;
        public readonly bool Visible, Locked;

        public OfferedOption(ChoiceOption option, bool visible, bool locked) { Option = option; Visible = visible; Locked = locked; }

        public string Text => Option.Text;
        public string LineId => Option.LineId;
        public string LockReason => Locked ? Option.LockReason : null;
        public bool IsDefault => Option.IsDefault;
        public bool CanChoose => Visible && !Locked;
    }
}
