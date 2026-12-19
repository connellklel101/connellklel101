using System;
using System.Collections.Generic;

namespace Wolf.Story.Unity
{
    /// <summary>
    /// Runs an encounter the Saga asks for (combat, holmgang, stealth ...) and reports a result label that the
    /// statement lists (win, lose, yield ...). Combat, stealth and shield-wall directors register one each by kind.
    /// </summary>
    public interface IEncounterHost
    {
        bool Handles(string kind);
        void Begin(string kind, string id, IReadOnlyDictionary<string, string> config, IReadOnlyList<string> results, Action<string> done);
    }
}
