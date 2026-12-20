namespace Wolf.World
{
    /// <summary>
    /// What a live objective plays besides its goal (a stealth yard, a run through fire). The mission director begins
    /// it with the objective and ends it when the objective is done or dropped; the goal itself (reach, talk, find)
    /// stays the director's.
    /// </summary>
    public interface IObjectivePlay
    {
        void Begin(BeatObjective objective);
        void End();
    }
}
