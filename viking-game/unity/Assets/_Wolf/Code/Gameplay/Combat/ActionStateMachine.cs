namespace Wolf.Combat
{
    /// <summary>
    /// One combatant's action state (tech 5.3): one action at a time, timed states, and a 0.25 s input buffer so a
    /// press during recovery still comes out. Unity-free; <see cref="Combatant"/> decides what follows a timed state.
    /// </summary>
    public sealed class ActionStateMachine
    {
        public const float BufferSeconds = 0.25f;

        public ActionState State { get; private set; } = ActionState.Idle;
        public float Elapsed { get; private set; }
        /// <summary>Length of a timed state; 0 for the free states and Dead.</summary>
        public float Duration { get; private set; }
        public float Progress => Duration > 0f ? (Elapsed >= Duration ? 1f : Elapsed / Duration) : 0f;
        public float Remaining => Duration > 0f && Elapsed < Duration ? Duration - Elapsed : 0f;

        public ActionRequest Buffered { get; private set; }
        float _bufferAge;

        public static bool IsFree(ActionState s) =>
            s == ActionState.Idle || s == ActionState.Moving || s == ActionState.Winded || s == ActionState.Blocking || s == ActionState.Parrying;

        public bool Free => IsFree(State);
        /// <summary>An action owns the body: movement input is off (TraversalController.CombatLocked).</summary>
        public bool OwnsBody => !Free;
        public bool Attacking => State == ActionState.Windup || State == ActionState.Riposte || State == ActionState.Active || State == ActionState.Recovery;
        public bool Guarding => State == ActionState.Blocking || State == ActionState.Parrying;

        public void Buffer(ActionRequest r)
        {
            if (State == ActionState.Dead) return;
            Buffered = r;
            _bufferAge = 0f;
        }

        /// <summary>The buffered request, if the body is free to act on it now (it is used up).</summary>
        public ActionRequest TakeBuffered()
        {
            if (!Free || Buffered == ActionRequest.None) return ActionRequest.None;
            var r = Buffered;
            Buffered = ActionRequest.None;
            return r;
        }

        public void ClearBuffer() => Buffered = ActionRequest.None;

        public void Enter(ActionState s, float duration = 0f)
        {
            if (State == ActionState.Dead && s != ActionState.Dead) return; // nothing leaves Dead but Revive
            State = s;
            Elapsed = 0f;
            Duration = duration;
        }

        /// <summary>Moves between free states without restarting the clock when nothing changes.</summary>
        public void SetFree(ActionState s)
        {
            if (State != s) Enter(s);
        }

        public void Revive()
        {
            State = ActionState.Idle;
            Elapsed = Duration = 0f;
            Buffered = ActionRequest.None;
        }

        /// <summary>Advances time; true when a timed state ran out this tick.</summary>
        public bool Tick(float dt)
        {
            if (Buffered != ActionRequest.None && (_bufferAge += dt) > BufferSeconds) Buffered = ActionRequest.None;
            if (State == ActionState.Dead) return false;
            Elapsed += dt;
            return Duration > 0f && Elapsed >= Duration;
        }
    }
}
