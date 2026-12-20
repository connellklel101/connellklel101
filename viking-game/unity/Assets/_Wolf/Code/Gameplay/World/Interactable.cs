using System;
using UnityEngine;
using Wolf.Story;

namespace Wolf.World
{
    public enum InteractKind { Talk, Examine }

    /// <summary>
    /// Something the player can use with Interact (tech 5.12): a person to talk to or a thing to examine. It is only
    /// usable while the mission director has it live for the current beat, and never once <see cref="HideIfFlag"/> is
    /// set in the story (a talk already had). <see cref="Sequence"/> is the Saga sequence a talk starts.
    /// </summary>
    public sealed class Interactable : MonoBehaviour
    {
        public InteractKind Kind = InteractKind.Talk;
        [Tooltip("What the prompt says: \"Talk to Cenwulf\", \"Look at the flour\".")] public string Prompt = "";
        [Tooltip("The Saga sequence a talk starts; empty: using it only counts toward the beat.")] public string Sequence = "";
        [Tooltip("A story flag that, once set, hides this for good (the talk was had).")] public string HideIfFlag = "";
        [Tooltip("What the HUD says once it is examined.")] public string FoundNote = "";
        public float Reach = 2.2f;
        [Tooltip("Where the prompt and the objective marker sit; this transform when empty.")] public Transform PromptAt;

        /// <summary>Set by the mission director: usable for the current beat.</summary>
        [NonSerialized] public bool Live;
        [NonSerialized] public bool Used;

        public event Action<Interactable> Activated;

        public Vector3 PromptPoint => PromptAt != null ? PromptAt.position : transform.position + Vector3.up * 1.6f;

        public bool Usable(StoryState story)
            => Live && !Used && isActiveAndEnabled && (string.IsNullOrEmpty(HideIfFlag) || story == null || !story.Flag(HideIfFlag).Truthy);

        public void Activate() => Activated?.Invoke(this);
    }
}
