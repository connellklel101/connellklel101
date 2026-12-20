using UnityEngine;

namespace Wolf.Shell
{
    /// <summary>Turns its object slowly about the world's up (the title backdrop's moving light).</summary>
    public sealed class SlowTurn : MonoBehaviour
    {
        public float DegreesPerSecond = 2f;

        void Update() => transform.Rotate(0f, DegreesPerSecond * Time.unscaledDeltaTime, 0f, Space.World);
    }
}
