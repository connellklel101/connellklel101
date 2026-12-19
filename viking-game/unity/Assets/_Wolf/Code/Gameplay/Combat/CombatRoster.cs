using System.Collections.Generic;
using Wolf.Core;

namespace Wolf.Combat
{
    /// <summary>Every enabled <see cref="Combatant"/> (the dead too, until disabled), for lock-on and the AI. Lives in Services.</summary>
    public sealed class CombatRoster
    {
        public readonly List<Combatant> All = new List<Combatant>(32);

        public static CombatRoster Get()
        {
            if (!Services.TryGet(out CombatRoster r)) Services.Register(r = new CombatRoster());
            return r;
        }
    }
}
