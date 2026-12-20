using System;
using System.Collections.Generic;

namespace Wolf.Story
{
    /// <summary>
    /// Runs a <see cref="SagaProgram"/> against a <see cref="StoryState"/>, one event at a time (tech 5.7.1), with no
    /// Unity reference. The host calls <see cref="Next"/>; after a Choice it calls <see cref="Choose"/>, after an
    /// Encounter <see cref="Resolve"/>. goto replaces the current sequence, call/return use a stack. A fault or the
    /// step cap gives one Error event, then Finished.
    /// </summary>
    public sealed class SagaRunner
    {
        sealed class Frame
        {
            public List<SagaStatement> Block;
            public int Index;
            public string Sequence;
            public bool Root;   // a sequence's own body: return and goto unwind to here
        }

        readonly SagaProgram _program;
        readonly StoryState _state;
        readonly List<Frame> _stack = new List<Frame>();
        ChoiceStatement _choice;
        List<OfferedOption> _offered;
        EncounterStatement _encounter;
        string _choiceSequence, _fault;

        /// <summary>The Message of the Finished event a return with no caller gives (its Sequence is the one that returned).</summary>
        public const string ReturnedToHost = "returned to the host";

        /// <summary>Statements run since Start before the run is stopped as an endless loop.</summary>
        public int StepCap = 100000;
        public int Steps { get; private set; }
        public bool HitCap { get; private set; }

        /// <summary>Raised each time a sequence is entered (Start, goto, call), for coverage.</summary>
        public event Action<string> SequenceEntered;

        public SagaRunner(SagaProgram program, StoryState state)
        {
            _program = program ?? throw new ArgumentNullException(nameof(program));
            _state = state ?? throw new ArgumentNullException(nameof(state));
        }

        public StoryState State => _state;
        public bool WaitingForChoice => _choice != null;
        public bool WaitingForEncounter => _encounter != null;
        public bool Running => _stack.Count > 0 || _fault != null;

        /// <summary>The sequence whose body runs now (the innermost call), or null.</summary>
        public string CurrentSequence
        {
            get
            {
                for (int i = _stack.Count - 1; i >= 0; i--) if (_stack[i].Root) return _stack[i].Sequence;
                return null;
            }
        }

        /// <summary>Drops the run where it stands: a Next() in progress returns Finished without running another
        /// statement (a listener to SequenceEntered left the scene).</summary>
        public void Halt()
        {
            _stack.Clear();
            _choice = null;
            _encounter = null;
        }

        public void Start(string sequenceId)
        {
            _stack.Clear();
            _choice = null;
            _encounter = null;
            _fault = null;
            Steps = 0;
            HitCap = false;
            Enter(sequenceId);
        }

        public SagaEvent Next()
        {
            if (_choice != null) throw new InvalidOperationException("waiting for Choose()");
            if (_encounter != null) throw new InvalidOperationException("waiting for Resolve()");
            if (_fault != null)
            {
                var e = new SagaEvent(SagaEventKind.Error, null, null, message: _fault);
                _fault = null;
                return e;
            }

            while (true)
            {
                if (_stack.Count == 0) return new SagaEvent(SagaEventKind.Finished, null, null);
                if (++Steps > StepCap)
                {
                    HitCap = true;
                    return Stop("step cap of " + StepCap + " reached in " + CurrentSequence + " (an endless loop?)");
                }

                var f = _stack[_stack.Count - 1];
                if (f.Index >= f.Block.Count)
                {
                    if (f.Root) return Stop("sequence " + f.Sequence + " falls off its end");
                    _stack.RemoveAt(_stack.Count - 1);
                    continue;
                }

                var st = f.Block[f.Index++];
                string seq = CurrentSequence;
                switch (st)
                {
                    case LineStatement _: return new SagaEvent(SagaEventKind.Line, st, seq);
                    case ThinkStatement _: return new SagaEvent(SagaEventKind.Think, st, seq);
                    case StageStatement _: return new SagaEvent(SagaEventKind.Stage, st, seq);
                    case EffectsStatement fx: return new SagaEvent(SagaEventKind.EffectsApplied, st, seq, fx.Effects.Apply(_state));

                    case IfStatement i:
                        foreach (var b in i.Branches)
                            if (b.Condition == null || b.Condition.Test(_state))
                            {
                                Push(b.Body);
                                break;
                            }
                        continue;

                    case ChoiceStatement c:
                    {
                        var offered = new List<OfferedOption>(c.Options.Count);
                        bool any = false;
                        foreach (var o in c.Options)
                        {
                            bool visible = o.If == null || o.If.Test(_state);
                            bool locked = visible && o.Requires != null && !o.Requires.Test(_state);
                            offered.Add(new OfferedOption(o, visible, locked));
                            any |= visible && !locked;
                        }
                        if (!any) return Stop("no option of the choice at " + seq + " line " + c.Line + " can be chosen");
                        _choice = c;
                        _offered = offered;
                        _choiceSequence = seq;
                        return new SagaEvent(SagaEventKind.Choice, st, seq, options: offered);
                    }

                    case EncounterStatement e:
                        if (e.Results.Count == 0) return Stop("encounter " + e.Id + " has no results");
                        _encounter = e;
                        return new SagaEvent(SagaEventKind.Encounter, st, seq);

                    case JumpStatement j:
                        if (j.Kind == JumpKind.Return)
                        {
                            if (Callers() == 0)
                            {
                                // A return with no call to go back to hands control back to the host (a host-started sequence, a bark).
                                _stack.Clear();
                                return new SagaEvent(SagaEventKind.Finished, st, seq, message: ReturnedToHost);
                            }
                            Unwind();
                            continue;
                        }
                        if (_program.IsExternal(j.Target))
                        {
                            _stack.Clear();
                            return new SagaEvent(SagaEventKind.Exit, st, seq, message: j.Target);
                        }
                        if (_program.Find(j.Target) == null) return Stop(j.Kind.ToString().ToLowerInvariant() + " to unknown sequence " + j.Target + " in " + seq);
                        if (j.Kind == JumpKind.Goto) Unwind();
                        Enter(j.Target);
                        continue;

                    case CommandStatement cmd:
                        switch (cmd.Word)
                        {
                            case "cutscene": return new SagaEvent(SagaEventKind.Cutscene, st, seq);
                            case "beat": return new SagaEvent(SagaEventKind.Beat, st, seq);
                            case "chapter": return new SagaEvent(SagaEventKind.Chapter, st, seq);
                            case "checkpoint": return new SagaEvent(SagaEventKind.Checkpoint, st, seq);
                            case "quest": return new SagaEvent(SagaEventKind.Quest, st, seq, cmd.Effects.Apply(_state));
                            case "hub":
                                _stack.Clear(); // the hub has control until the host starts the next sequence
                                return new SagaEvent(SagaEventKind.Hub, st, seq);
                            default:
                                _stack.Clear();
                                return new SagaEvent(SagaEventKind.End, st, seq);
                        }
                }
                return Stop("cannot run " + st.GetType().Name);
            }
        }

        /// <summary>
        /// Picks option <paramref name="index"/> of the pending choice (its index in the event's Options, which is the
        /// authored order): applies its effects, logs it in <see cref="StoryState.ChoicesLog"/> and runs its block.
        /// </summary>
        public List<EffectResult> Choose(int index)
        {
            if (_choice == null) throw new InvalidOperationException("no choice is waiting");
            if (index < 0 || index >= _offered.Count) throw new ArgumentOutOfRangeException(nameof(index));
            var o = _offered[index];
            if (!o.CanChoose) throw new InvalidOperationException("option " + index + " is " + (o.Visible ? "locked" : "hidden"));
            var results = o.Option.Effects != null ? o.Option.Effects.Apply(_state) : new List<EffectResult>();
            _state.ChoicesLog.Add(new ChoiceRecord(_choiceSequence, o.Option.LineId, index));
            _choice = null;
            _offered = null;
            Push(o.Option.Body);
            return results;
        }

        /// <summary>Continues the pending encounter with its result block <paramref name="label"/> (win, lose …).</summary>
        public void Resolve(string label)
        {
            if (_encounter == null) throw new InvalidOperationException("no encounter is waiting");
            foreach (var r in _encounter.Results)
                if (r.Label == label)
                {
                    _encounter = null;
                    Push(r.Body);
                    return;
                }
            throw new ArgumentException("encounter " + _encounter.Id + " has no result '" + label + "'");
        }

        void Push(List<SagaStatement> block)
        {
            if (block.Count > 0) _stack.Add(new Frame { Block = block, Sequence = CurrentSequence });
        }

        void Enter(string id)
        {
            var seq = _program.Find(id);
            if (seq == null)
            {
                _fault = "no sequence " + id;
                return;
            }
            _stack.Add(new Frame { Block = seq.Body, Sequence = id, Root = true });
            SequenceEntered?.Invoke(id);
        }

        /// <summary>Sequence frames below the innermost one: the calls a return can go back to.</summary>
        int Callers()
        {
            int roots = 0;
            foreach (var f in _stack) if (f.Root) roots++;
            return roots - 1;
        }

        /// <summary>Pops frames up to and including the innermost sequence's own frame.</summary>
        void Unwind()
        {
            while (_stack.Count > 0)
            {
                bool root = _stack[_stack.Count - 1].Root;
                _stack.RemoveAt(_stack.Count - 1);
                if (root) return;
            }
        }

        SagaEvent Stop(string message)
        {
            string seq = CurrentSequence;
            _stack.Clear();
            return new SagaEvent(SagaEventKind.Error, null, seq, message: message);
        }
    }
}
