using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Wolf.Core;
using Wolf.Stealth;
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

        VisualElement _root, _objectiveBox, _marker, _prompt, _stealth, _eye, _pupil, _stroke, _meter, _meterFill, _arrows, _fade;
        Label _objective, _note, _promptKey, _promptText, _saved, _ask, _fadeText;
        readonly VisualElement[] _arrow = new VisualElement[4];
        IDisposable _noteSub, _savedSub, _fadeSub;
        float _noteLeft, _savedLeft, _fadeAt, _fadeTo, _fadeRate;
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
            _stealth = _root.Q("stealth");
            _eye = _root.Q("eye");
            _pupil = _root.Q("pupil");
            _stroke = _root.Q("eye-stroke");
            _ask = _root.Q<Label>("eye-ask");
            _meter = _root.Q("meter");
            _meterFill = _root.Q("meter-fill");
            _arrows = _root.Q("arrows");
            _fade = _root.Q("fade");
            _fadeText = _root.Q<Label>("fade-text");
            for (int i = 0; i < _arrow.Length; i++)
            {
                if (_arrow[i] != null) continue;
                _arrow[i] = new VisualElement { pickingMode = PickingMode.Ignore };
                _arrow[i].AddToClassList("hud-arrow");
                _arrows?.Add(_arrow[i]);
            }
            _noteSub = Services.Events.Subscribe<ObjectiveNote>(OnNote);
            _fadeSub = Services.Events.Subscribe<ScreenFade>(OnFade);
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
            _fadeSub?.Dispose();
        }

        void OnFade(in ScreenFade e)
        {
            _fadeTo = Mathf.Clamp01(e.To);
            _fadeRate = e.Seconds > 0f ? 1f / e.Seconds : 1000f;
            if (e.To > 0f) Set(_fadeText, e.Text ?? "");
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

            _fadeAt = Mathf.MoveTowards(_fadeAt, _fadeTo, _fadeRate * dt);
            if (_fade != null) _fade.style.opacity = _fadeAt; // animated, so a runtime style
            Stealth(playing && Services.TryGet(out StealthDirector s) && s.Running ? s : null, cam);
        }

        void Stealth(StealthDirector s, Camera cam)
        {
            Show(_stealth, s != null);
            if (s == null || _eye == null)
            {
                foreach (var a in _arrow) Show(a, false);
                return;
            }
            var level = StealthRules.Level(s.Peak);
            _eye.EnableInClassList("hud-eye--suspicious", level == Alertness.Suspicious);
            _eye.EnableInClassList("hud-eye--searching", level == Alertness.Searching);
            _eye.EnableInClassList("hud-eye--alert", level == Alertness.Alert);
            _eye.EnableInClassList("hud-eye--hidden", s.Hidden && level == Alertness.Calm);
            Show(_pupil, level != Alertness.Calm);
            Show(_stroke, level == Alertness.Alert);
            Show(_ask, level == Alertness.Searching);
            Show(_meter, s.ShowsMeter);
            if (_meterFill != null) _meterFill.style.width = Length.Percent(s.Peak * 100f);

            // A chevron on a ring round the middle of the screen toward each watchman who has noticed something.
            int n = 0;
            if (cam != null && s.ShowsMeter)
            {
                Vector3 fwd = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up);
                var panel = _root.panel;
                Vector2 mid = panel != null ? RuntimePanelUtils.ScreenToPanel(panel, new Vector2(Screen.width * 0.5f, Screen.height * 0.5f)) : Vector2.zero;
                float ring = mid.y * 0.55f;
                foreach (var w in s.Live)
                {
                    if (n >= _arrow.Length || w == null || w.Level == Alertness.Calm) continue;
                    Vector3 to = Vector3.ProjectOnPlane(w.transform.position - cam.transform.position, Vector3.up);
                    float a = Vector3.SignedAngle(fwd, to, Vector3.up);
                    var e = _arrow[n++];
                    e.style.left = mid.x + Mathf.Sin(a * Mathf.Deg2Rad) * ring;
                    e.style.top = mid.y - Mathf.Cos(a * Mathf.Deg2Rad) * ring;
                    e.style.rotate = new Rotate(a + 45f);
                    e.style.borderTopColor = e.style.borderLeftColor = w.Level == Alertness.Alert ? new Color(0.78f, 0.25f, 0.18f)
                        : w.Level == Alertness.Searching ? new Color(0.88f, 0.54f, 0.18f) : new Color(0.89f, 0.75f, 0.29f);
                    Show(e, true);
                }
            }
            for (int i = n; i < _arrow.Length; i++) Show(_arrow[i], false);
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
