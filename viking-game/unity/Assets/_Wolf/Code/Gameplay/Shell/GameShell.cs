using UnityEngine;
using UnityEngine.SceneManagement;
using Wolf.Session;

namespace Wolf.Shell
{
    /// <summary>
    /// The root of the persistent shell (Resources/WolfShell, spawned once by GameBootstrap.EnsureBooted): the settings applier,
    /// menu sounds, the pause menu, the settings screen and the FPS counter, so every scene gets them without its own
    /// builder. The pause menu is off on the title scene.
    /// </summary>
    public sealed class GameShell : MonoBehaviour
    {
        [Tooltip("On in play scenes only: the pause menu.")]
        public GameObject PlayOnly;

        void Awake() => SceneManager.sceneLoaded += OnLoaded;
        void OnDestroy() => SceneManager.sceneLoaded -= OnLoaded;
        void Start() => Gate(SceneManager.GetActiveScene()); // the first scene again: harmless if sceneLoaded already gated it

        void OnLoaded(Scene scene, LoadSceneMode mode)
        {
            if (mode == LoadSceneMode.Single) Gate(scene);
        }

        void Gate(Scene scene)
        {
            if (PlayOnly != null) PlayOnly.SetActive(scene.name != SessionFlow.TitleScene);
        }
    }
}
