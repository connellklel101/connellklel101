namespace Wolf.Cinematics
{
    /// <summary>What a placeholder cutscene needs from the UI: a caption line and a fade. The dialogue screen implements it.</summary>
    public interface ICaptionView
    {
        void ShowCaption(string text);
        void HideCaption();
        /// <summary>0 clear, 1 black.</summary>
        void SetFade(float black);
        /// <summary>The hold-to-skip ring, 0..1; negative hides it.</summary>
        void SetSkipProgress(float share);
    }
}
