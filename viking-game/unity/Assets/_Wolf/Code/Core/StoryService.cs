using System.Collections.Generic;
using Wolf.Story;

namespace Wolf.Core
{
    /// <summary>
    /// The session's story state (tech 3.4 IStoryState): applies effects through the shared grammar and raises one
    /// event per change, so toasts, journal, HUD and telemetry never poll.
    /// </summary>
    public sealed class StoryService
    {
        readonly EventBus _bus;
        public StoryState State { get; private set; }

        public StoryService(EventBus bus, StoryState state = null)
        {
            _bus = bus;
            State = state ?? new StoryState();
        }

        /// <summary>A new game or a loaded save: swaps the whole state. No change events (nothing changed in play).</summary>
        public void Replace(StoryState state) => State = state ?? new StoryState();

        public bool Test(Condition c) => c == null || c.Test(State);

        public List<EffectResult> Apply(Effects effects)
        {
            var before = new Dictionary<string, Value>();
            foreach (var id in effects.FlagsWritten())
                if (!before.ContainsKey(id)) before[id] = State.Flag(id);
            int[] tiers = new int[Factions.Count];
            for (int i = 0; i < tiers.Length; i++) tiers[i] = (int)State.TierOf((Faction)i);

            var results = effects.Apply(State);
            Publish(results, before, tiers);
            return results;
        }

        /// <summary>Raises the events for results the Saga runner already applied (its choices apply their own effects).</summary>
        public void Publish(List<EffectResult> results) => Publish(results, null, null);

        void Publish(List<EffectResult> results, Dictionary<string, Value> flagsBefore, int[] tiersBefore)
        {
            foreach (var r in results)
            {
                switch (r.Kind)
                {
                    case EffectKind.Counter:
                        if (r.Delta == 0) break;
                        if (Factions.TryParse(r.Key, out var f))
                        {
                            var oldTier = tiersBefore != null ? (Tier)tiersBefore[(int)f] : Factions.TierOf(r.Now - r.Delta);
                            _bus.Raise(new FactionChanged(f, r.Delta, r.Now, oldTier, Factions.TierOf(r.Now)));
                        }
                        else _bus.Raise(new CounterChanged(r.Key, r.Delta, r.Now));
                        break;
                    case EffectKind.Flag:
                        var old = flagsBefore != null && flagsBefore.TryGetValue(r.Key, out var v) ? v : Value.False;
                        _bus.Raise(new FlagChanged(r.Key, old, State.Flag(r.Key)));
                        break;
                    case EffectKind.Item:
                        if (r.Delta != 0) _bus.Raise(new ItemChanged(r.Key, r.Delta, r.Now));
                        break;
                    default:
                        _bus.Raise(new JournalChanged(r.Kind, r.Key, r.Text));
                        break;
                }
            }
        }
    }
}
