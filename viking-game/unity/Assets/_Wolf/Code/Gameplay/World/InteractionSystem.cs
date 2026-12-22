using UnityEngine;
using Wolf.Core;
using Wolf.Player;

namespace Wolf.World
{
    /// <summary>
    /// On the player (tech 5.12): each frame picks the best usable <see cref="Interactable"/> in the cone in front
    /// (<see cref="InteractionRules"/>) and uses it on Interact. The HUD shows <see cref="Focus"/>'s prompt.
    /// </summary>
    public sealed class InteractionSystem : MonoBehaviour
    {
        public PlayerInputReader Input;

        Interactable[] _all = new Interactable[0];
        float[] _scores = new float[0];

        public System.Collections.Generic.IReadOnlyList<Interactable> Nearby => _all;
        public Interactable Focus { get; private set; }

        void Start() => Refresh();

        /// <summary>Finds the level's interactables again (they are fixed in a level, so once at start).</summary>
        public void Refresh()
        {
            _all = FindObjectsByType<Interactable>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            _scores = new float[_all.Length];
            var player = GetComponentInChildren<UlfrPose>();
            foreach (var person in _all)
            {
                // Watching Osric and stealing a cake both depend on going unnoticed.
                if (person.Kind != InteractKind.Talk || person.Sequence is "dlg_pro_hall_osric" or "dlg_pro_hall_bishop") continue;
                var actor = person.GetComponentInChildren<UlfrPose>();
                if (actor && actor != player) actor.Listener = player;
            }
        }

        void Update()
        {
            Focus = Pick();
            if (Focus != null && Input != null && Input.Live && Input.InteractPressed) Use(Focus);
        }

        /// <summary>Uses <paramref name="it"/> if it is usable now (tests and bots call this directly).</summary>
        public bool Use(Interactable it)
        {
            if (it == null || !it.Usable(Story())) return false;
            it.Activate();
            Focus = null;
            return true;
        }

        Interactable Pick()
        {
            if (Input != null && !Input.Live) return null; // in dialogue, a cutscene or a menu
            var story = Story();
            Vector3 at = transform.position, forward = transform.forward;
            forward.y = 0f;
            forward.Normalize();
            for (int i = 0; i < _all.Length; i++)
            {
                var it = _all[i];
                _scores[i] = -1f;
                if (it == null || !it.Usable(story)) continue;
                Vector3 to = it.transform.position - at;
                to.y = 0f;
                float d = to.magnitude;
                float dot = d > 1e-3f ? Vector3.Dot(forward, to / d) : 1f;
                _scores[i] = InteractionRules.Score(d, dot, it.Reach);
            }
            int best = InteractionRules.Pick(_scores, _all.Length);
            return best >= 0 ? _all[best] : null;
        }

        static Wolf.Story.StoryState Story() => Services.TryGet(out StoryService s) ? s.State : null;
    }
}
