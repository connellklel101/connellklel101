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
            // WOLF_DATA keeps an automated run's saves and profile.json out of the player's own folder.
            string data = System.Environment.GetEnvironmentVariable("WOLF_DATA");
            if (string.IsNullOrEmpty(data)) data = Application.persistentDataPath;
            Services.Register(new GameModeService(bus));
            Services.Register(new StoryService(bus));
            Services.Register(new SaveService(data));
            Services.Register(new HitStopService());
            var settings = new SettingsService(bus, data);
            Services.Register(settings);
            var audio = new AudioVolumes();
            audio.SetAll(settings.Current.Audio); // before the first sound, ahead of SettingsApplier
            Services.Register(audio);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void EnsureBooted()
        {
            Services.Clear(); // a fresh session each play, whatever the editor kept
            Boot();
            SpawnShell();
        }

        /// <summary>The Resources prefab (FrontendBuilder makes it) holding what every scene shares: the settings
        /// applier, menu sounds, pause menu, settings screen and FPS counter.</summary>
        public const string ShellResource = "WolfShell";

        static void SpawnShell()
        {
            var prefab = Resources.Load<GameObject>(ShellResource);
            if (prefab == null) { Debug.LogWarning("[Boot] no Resources/" + ShellResource + ": run Wolf/Frontend/Build. No pause or settings this run."); return; }
            var shell = Instantiate(prefab);
            shell.name = ShellResource;
            DontDestroyOnLoad(shell);
        }
    }
}
