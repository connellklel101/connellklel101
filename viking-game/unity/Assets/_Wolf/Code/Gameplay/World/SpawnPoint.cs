using UnityEngine;

namespace Wolf.World
{
    /// <summary>
    /// Where the player stands when <see cref="Sequence"/> starts. Always when the scene was loaded to resume at that
    /// sequence (a checkpoint, a save); when <see cref="OnEnter"/>, also whenever the story moves there (night falls,
    /// the raid starts).
    /// </summary>
    public sealed class SpawnPoint : MonoBehaviour
    {
        public string Sequence = "";
        public bool OnEnter;
    }
}
