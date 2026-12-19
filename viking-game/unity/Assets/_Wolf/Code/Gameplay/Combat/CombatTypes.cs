namespace Wolf.Combat
{
    public enum Team { Player, Ally, Enemy }

    /// <summary>The action states of tech 5.3. Idle, Moving, Winded, Blocking and Parrying leave the body free.</summary>
    public enum ActionState { Idle, Moving, Windup, Active, Recovery, Blocking, Parrying, Riposte, Dodging, Staggered, Winded, KnockedDown, Dead }

    public enum ActionRequest { None, Light, Heavy, Custom, Dodge, Kick, Bash }

    public enum AttackKind { Light, Heavy, Unblockable, Kick, Bash }

    /// <summary>Tech 5.3's telegraph table: what the wind-up shows (shape first, so it reads without colour).</summary>
    public enum TelegraphKind { Light, Heavy, Unblockable, Grab, Throw }
}
