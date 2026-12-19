using System;
using System.Collections.Generic;

namespace Wolf.Story.Bot
{
    /// <summary>
    /// Plays a program from a start sequence with random allowed options and random encounter results (tech 8.4,
    /// random runs), up to a step cap, and adds what it saw to a <see cref="StoryBotReport"/>.
    /// </summary>
    public sealed class RandomWalker
    {
        readonly SagaProgram _program;
        readonly IRandom _rng;

        /// <summary>Events per run (and the runner's statement cap) before the run counts as capped.</summary>
        public int StepCap = 5000;

        public RandomWalker(SagaProgram program, IRandom rng)
        {
            _program = program ?? throw new ArgumentNullException(nameof(program));
            _rng = rng ?? throw new ArgumentNullException(nameof(rng));
        }

        /// <summary>One run from <paramref name="start"/> with a fresh <see cref="StoryState"/> (or the given one).</summary>
        public void Run(string start, StoryBotReport into, StoryState state = null)
        {
            state = state ?? new StoryState();
            var runner = new SagaRunner(_program, state) { StepCap = StepCap };
            runner.SequenceEntered += id => into.SequencesEntered.Add(id);
            runner.Start(start);
            into.Runs++;

            var allowed = new List<int>();
            for (int events = 0; ; events++)
            {
                if (events >= StepCap) { into.CappedRuns++; break; }
                var ev = runner.Next();
                if (ev.Kind == SagaEventKind.Finished && ev.Message == SagaRunner.ReturnedToHost)
                {
                    // A story walked from its start must reach a hub, an end or an external exit; a bare return just stops it.
                    StoryBotReport.Count(into.DeadEnds, "return with no caller in " + ev.Sequence + " (the story stops)");
                    break;
                }
                if (ev.Kind == SagaEventKind.Finished || ev.Kind == SagaEventKind.End || ev.Kind == SagaEventKind.Hub)
                {
                    into.CleanEnds++;
                    break;
                }
                if (ev.Kind == SagaEventKind.Exit)
                {
                    into.CleanEnds++;
                    StoryBotReport.Count(into.Exits, ev.Message);
                    break;
                }
                if (ev.Kind == SagaEventKind.Error)
                {
                    if (runner.HitCap) into.CappedRuns++;
                    else StoryBotReport.Count(into.DeadEnds, ev.Message);
                    break;
                }
                if (ev.Kind == SagaEventKind.Choice)
                {
                    allowed.Clear();
                    for (int i = 0; i < ev.Options.Count; i++) if (ev.Options[i].CanChoose) allowed.Add(i);
                    int pick = allowed[_rng.Next(allowed.Count)];
                    StoryBotReport.Count(into.OptionsTaken, ev.Options[pick].LineId);
                    runner.Choose(pick);
                }
                else if (ev.Kind == SagaEventKind.Encounter)
                {
                    var results = ev.Encounter.Results;
                    string label = results[_rng.Next(results.Count)].Label;
                    StoryBotReport.Count(into.ResultsTaken, ev.Encounter.Id + ":" + label);
                    runner.Resolve(label);
                }
            }

            foreach (var kv in state.Flags)
                if (kv.Value.Truthy) into.FlagsSet.Add(kv.Key);
        }

        /// <summary><paramref name="runs"/> random runs from <paramref name="start"/>, seeded, into one report.</summary>
        public static StoryBotReport RunMany(SagaProgram program, string start, int runs, ulong seed, int stepCap = 5000)
        {
            var report = new StoryBotReport();
            var walker = new RandomWalker(program, new XorShiftRandom(seed)) { StepCap = stepCap };
            for (int i = 0; i < runs; i++) walker.Run(start, report);
            return report;
        }
    }
}
