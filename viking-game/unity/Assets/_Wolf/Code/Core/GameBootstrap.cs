using UnityEngine;

namespace Wolf.Core
{
    /// <summary>
    /// Creates and registers the session services in a fixed order (tech 3.3-3.4). Lives in Boot.unity; when a
    /// designer presses Play in any other scene, <see cref="EnsureBooted"/> runs it first, so every scene plays.
    /// Level-scope and gameplay services are registered later by their own installers.
    /// </summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        void Awake()
        {
            Boot();
            DontDestroyOnLoad(gameObject);
        }

        public static void Boot()
        {
            if (Services.Has<StoryService>()) return;
            var bus = Services.Events;
            Services.Register(new GameModeService(bus));
            Services.Register(new StoryService(bus));
            Services.Register(new SaveService(Application.persistentDataPath));
            Services.Register(new HitStopService());
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void EnsureBooted()
        {
            Services.Clear(); // a fresh session each play, whatever the editor kept
            Boot();
        }
    }
}
