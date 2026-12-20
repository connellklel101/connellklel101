using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Wolf.Core;
using Wolf.World;

namespace Wolf.UI
{
    /// <summary>
    /// The in-play HUD (tech 5.15) for a level: the live objective, the prompt over the thing the player faces, a
    /// marker over where to go, and short notes (a clue found, a checkpoint saved). Shown only while the player is
    /// moving (Explore or Stealth). Labels change only when their text does.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class HudScreen : MonoBehaviour
    {
        public MissionDirector Director;
        public InteractionSystem Interaction;
        public InputActionAsset Actions;
        public float NoteSeconds = 3.5f, SavedSeconds = 2f;
        [Tooltip("The marker hides once the player is this close to it.")] public float MarkerNear = 3f;

        VisualElement _root, _objectiveBox, _marker, _prompt;
        Label _objective, _note, _promptKey, _promptText, _saved;
        IDisposable _noteSub, _savedSub;
        float _noteLeft, _savedLeft;
        string _keyKeyboard = "E", _keyPad = "";

        void OnEnable()
        {
            _root = GetComponent<UIDocument>().rootVisualElement;
            _objectiveBox = _root.Q("objective-box");
            _objective = _root.Q<Label>("objective");
            _note = _root.Q<Label>("note");
            _marker = _root.Q("marker");
            _prompt = _root.Q("prompt");
            _promptKey = _root.Q<Label>("prompt-key");
            _promptText = _root.Q<Label>("prompt-text");
            _saved = _root.Q<Label>("saved");
            _noteSub = Services.Events.Subscribe<ObjectiveNote>(OnNote);
            _savedSub = Services.Events.Subscribe<CheckpointSaved>(OnSaved);
            var interact = Actions != null ? Actions.FindAction("Gameplay/Interact") : null;
            if (interact != null)
            {
                _keyKeyboard = interact.GetBindingDisplayString(InputBinding.MaskByGroup("Keyboard&Mouse"));
                _keyPad = interact.GetBindingDisplayString(InputBinding.MaskByGroup("Gamepad"));
            }
        }

        void OnDisable()
        {
            _noteSub?.Dispose();
            _savedSub?.Dispose();
        }

        void OnNote(in ObjectiveNote e) { Set(_note, e.Text); _noteLeft = NoteSeconds; }
        void OnSaved(in CheckpointSaved e) => _savedLeft = SavedSeconds;

        void LateUpdate()
        {
            if (_root == null) return;
            float dt = Time.unscaledDeltaTime;
            _savedLeft -= dt;
            Show(_saved, _savedLeft > 0f); // a save is worth knowing about even in a cutscene

            bool playing = Services.TryGet(out GameModeService modes) && !modes.Has(GameMode.Loading)
                && (modes.Current == GameMode.Explore || modes.Current == GameMode.Stealth);
            var cam = Camera.main;
            var live = playing && Director != null ? Director.Current : null;
            if (playing) _noteLeft -= dt; // a note raised as the beat ends waits out the caption that follows

            if (live != null) Set(_objective, live.Objective);
            Show(_objective, live != null);
            Show(_objectiveBox, (live != null && !string.IsNullOrEmpty(live.Objective)) || (playing && _noteLeft > 0f));
            Show(_note, playing && _noteLeft > 0f);

            var focus = playing && Interaction != null ? Interaction.Focus : null;
            bool prompt = focus != null && cam != null && Place(_prompt, focus.PromptPoint, cam, false);
            Show(_prompt, prompt);
            if (prompt)
            {
                Set(_promptKey, UsingPad() && !string.IsNullOrEmpty(_keyPad) ? _keyPad : _keyKeyboard);
                Set(_promptText, focus.Prompt);
            }

            var target = live != null && Director != null ? Director.MarkerPoint : null;
            bool marker = target.HasValue && cam != null && focus == null
                && (Interaction == null || (target.Value - Interaction.transform.position).sqrMagnitude > MarkerNear * MarkerNear)
                && Place(_marker, target.Value + Vector3.up * 0.4f, cam, true);
            Show(_marker, marker);
        }

        /// <summary>Puts <paramref name="e"/> over a world point; <paramref name="clamp"/>: kept on screen when the point
        /// is off it or behind the camera, else hidden (false).</summary>
        bool Place(VisualElement e, Vector3 world, Camera cam, bool clamp)
        {
            var panel = _root.panel;
            if (panel == null) return false;
            Vector3 view = cam.WorldToViewportPoint(world);
            bool behind = view.z < 0f;
            if (!clamp && (behind || view.x < 0f || view.x > 1f || view.y < 0f || view.y > 1f)) return false;
            if (behind) { view.x = 1f - view.x; view.y = 0f; } // behind: point along the bottom edge, mirrored
            const float edge = 0.04f;
            view.x = Mathf.Clamp(view.x, edge, 1f - edge);
            view.y = Mathf.Clamp(view.y, edge, 1f - edge);
            Vector2 screen = new Vector2(view.x * Screen.width, (1f - view.y) * Screen.height);
            Vector2 p = RuntimePanelUtils.ScreenToPanel(panel, screen);
            e.style.left = p.x; // a camera-driven place, so a runtime style (tech 5.15)
            e.style.top = p.y;
            return true;
        }

        static bool UsingPad()
            => Gamepad.current != null && (Keyboard.current == null || Gamepad.current.lastUpdateTime > Keyboard.current.lastUpdateTime);

        static void Set(Label l, string text)
        {
            if (l != null && l.text != text) l.text = text;
        }

        static void Show(VisualElement e, bool on)
        {
            if (e != null && e.ClassListContains("wolf-hidden") == on) e.EnableInClassList("wolf-hidden", !on);
        }
    }
}
