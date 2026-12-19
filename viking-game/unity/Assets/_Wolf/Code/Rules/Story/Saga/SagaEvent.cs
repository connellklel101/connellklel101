using System.Collections.Generic;

namespace Wolf.Story
{
    public enum SagaEventKind
    {
        Line, Think, Stage, EffectsApplied, Choice, Encounter, Cutscene, Beat, Chapter, Checkpoint, Hub, Quest, End,
        /// <summary>The runner stopped on a fault (missing target, fall-off, no choosable option, step cap): see Message.</summary>
        Error,
        /// <summary>Nothing is left to run. After a return with no caller, Sequence is the one that returned and Message is <see cref="SagaRunner.ReturnedToHost"/>.</summary>
        Finished,
        /// <summary>A goto or call to a <see cref="SagaProgram.External"/> sequence: the run leaves this program (Message is the target).</summary>
        Exit,
    }

    /// <summary>
    /// One thing the host must show or do, from <see cref="SagaRunner.Next"/>. <see cref="Statement"/> holds the
    /// parsed fields: cast it to <see cref="LineStatement"/>, <see cref="ThinkStatement"/>, <see cref="StageStatement"/>,
    /// <see cref="ChoiceStatement"/>, <see cref="EncounterStatement"/> or <see cref="CommandStatement"/> (cutscene,
    /// beat, chapter, checkpoint, hub, quest, end), or use the typed shortcuts below.
    /// </summary>
    public sealed class SagaEvent
    {
        public readonly SagaEventKind Kind;
        public readonly SagaStatement Statement;
        public readonly string Sequence;
        /// <summary>EffectsApplied and Quest: what changed.</summary>
        public readonly List<EffectResult> Results;
        /// <summary>Choice: every authored option with its state now, in authored order (Choose takes this index).</summary>
        public readonly List<OfferedOption> Options;
        /// <summary>Error and Finished: why.</summary>
        public readonly string Message;

        public SagaEvent(SagaEventKind kind, SagaStatement statement, string sequence,
            List<EffectResult> results = null, List<OfferedOption> options = null, string message = null)
        {
            Kind = kind; Statement = statement; Sequence = sequence; Results = results; Options = options; Message = message;
        }

        public LineStatement Line => Statement as LineStatement;
        public ThinkStatement Think => Statement as ThinkStatement;
        public StageStatement Stage => Statement as StageStatement;
        public ChoiceStatement Choice => Statement as ChoiceStatement;
        public EncounterStatement Encounter => Statement as EncounterStatement;
        public CommandStatement Command => Statement as CommandStatement;

        public override string ToString() => Kind + (Message != null ? ": " + Message : "") + (Sequence != null ? " in " + Sequence : "");
    }
}
