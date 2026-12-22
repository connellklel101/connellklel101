namespace Wolf.Cinematics
{
    /// <summary>What a placeholder cutscene needs from the UI: a caption line and a fade. The dialogue screen implements it.</summary>
    public interface ICaptionView
    {
        void ShowCaption(string text);
        void HideCaption();
        /// <summary>Shot transition, cleared when leaving the cutscene.</summary>
        void SetFade(string fade);
        /// <summary>The hold-to-skip ring, 0..1; negative hides it.</summary>
        void SetSkipProgress(float share);
    }
}
