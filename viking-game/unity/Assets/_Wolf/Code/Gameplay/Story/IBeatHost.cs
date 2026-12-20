using System;
using System.Collections.Generic;

namespace Wolf.Story.Unity
{
    /// <summary>
    /// Runs a Saga <c>beat</c> in the world (tech 5.7.6): the runner waits until <paramref name="done"/> is called, or
    /// until the host moves the story on with <see cref="DialogueRunner.Jump"/>. A beat no host handles passes straight
    /// through, so headless runs and the story bot are unchanged.
    /// </summary>
    public interface IBeatHost
    {
        bool Handles(string beatId);
        void Begin(string beatId, IReadOnlyDictionary<string, string> args, Action done);
    }
}
