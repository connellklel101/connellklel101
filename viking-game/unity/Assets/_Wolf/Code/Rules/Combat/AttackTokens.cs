using System.Collections.Generic;

namespace Wolf.Combat
{
    /// <summary>
    /// Attacker tokens (act1 3, tech 5.3): only a holder may start an attack, at most 1/2/3/3 by difficulty; the rest
    /// circle. A token is handed back when the attack ends; the longest-waiting asker gets the next one.
    /// </summary>
    public sealed class AttackTokens
    {
        readonly List<int> _holders = new List<int>();
        readonly List<int> _waiting = new List<int>();
        public int Max;

        public AttackTokens(Difficulty d) { Max = CombatTables.MaxAttackers(d); }

        public bool Holds(int id) => _holders.Contains(id);
        public int HolderCount => _holders.Count;

        /// <summary>Asks for a token; true if this fighter holds one now. Askers queue in order.</summary>
        public bool Request(int id)
        {
            if (_holders.Contains(id)) return true;
            if (!_waiting.Contains(id)) _waiting.Add(id);
            if (_holders.Count >= Max || _waiting[0] != id) return false;
            _waiting.RemoveAt(0);
            _holders.Add(id);
            return true;
        }

        public void Release(int id)
        {
            _holders.Remove(id);
            _waiting.Remove(id);
        }
    }
}
