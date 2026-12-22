using UnityEngine;

namespace Wolf.World
{
    public enum BeatGoal
    {
        /// <summary>Walk into <see cref="BeatObjective.Zone"/>.</summary>
        Reach,
        /// <summary>Use one of the targets; a target with a Sequence moves the story there.</summary>
        Talk,
        /// <summary>Examine <see cref="BeatObjective.Count"/> of the targets (all when 0), in any order.</summary>
        FindAll,
    }

    /// <summary>
    /// What a Saga beat (or an encounter the level runs) asks of the player in this level (tech 5.7.6): its id is the
    /// beat's or the encounter's id. The HUD shows <see cref="Objective"/> and points at <see cref="Marker"/>.
    /// </summary>
    public sealed class BeatObjective : MonoBehaviour
    {
        public string BeatId = "";
        public BeatGoal Goal = BeatGoal.Reach;
        public string Objective = "";
        public string Hint { get; set; }
        public float Progress { get; set; }
        public ReachZone Zone;
        public Interactable[] Targets = new Interactable[0];
        public int Count;
        [Tooltip("Where the HUD points; the zone when empty. A Talk or FindAll beat points at its next target instead.")]
        public Transform Marker;
        [Tooltip("An IObjectivePlay run while this is live (StealthDirector, HideAndRun); optional.")]
        public MonoBehaviour Play;
    }
}
