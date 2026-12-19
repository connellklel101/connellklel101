namespace Wolf.Story.Bot
{
    /// <summary>The bot's dice, so a run can be replayed from its seed.</summary>
    public interface IRandom
    {
        /// <summary>A whole number in [0, maxExclusive).</summary>
        int Next(int maxExclusive);
    }
}
