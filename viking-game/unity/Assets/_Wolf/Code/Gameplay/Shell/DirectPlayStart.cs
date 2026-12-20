using UnityEngine;
using Wolf.Session;
using Wolf.Story.Unity;

namespace Wolf.Shell
{
    /// <summary>Starts the scene's dialogue on <see cref="Sequence"/> when the scene is played directly (Play in the
    /// editor). A scene SessionFlow loads gets its sequence from SessionFlow instead.</summary>
    [RequireComponent(typeof(DialogueRunner))]
    public sealed class DirectPlayStart : MonoBehaviour
    {
        public string Sequence = SessionFlow.FirstSequence;

        void Awake()
        {
            if (!SessionFlow.Loading) GetComponent<DialogueRunner>().StartSequence = Sequence;
        }
    }
}
