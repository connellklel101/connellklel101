using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Wolf.Core;
using Wolf.Combat;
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
    public sealed partial class HudScreen : MonoBehaviour
    {
        public MissionDirector Director;
        public InteractionSystem Interaction;
        public InputActionAsset Actions;
        public float NoteSeconds = 3.5f, SavedSeconds = 2f;
        [Tooltip("The marker hides once the player is this close to it.")] public float MarkerNear = 3f;

        VisualElement _root, _objectiveBox, _marker, _prompt, _stealth, _eye, _pupil, _stroke, _meter, _meterFill, _arrows, _fade;
        VisualElement _vitals, _health, _stamina, _healthFill, _staminaFill;
        VisualElement _objectiveTrack, _objectiveFill;
        VisualElement _bearing;
        Label _metres;
        int _lastMetres;
        Transform _tracked;
        Combatant _fighter;
        Wolf.Player.TraversalController _travel;
        VisualElement _defence, _timing;
        Label _cue;
        string _lastCue;
        bool _cuePad;
        Label _objective, _note, _promptKey, _promptText, _saved, _ask, _fadeText;
        readonly VisualElement[] _arrow = new VisualElement[4];
        IDisposable _noteSub, _savedSub, _fadeSub;
        float _noteLeft, _savedLeft, _fadeAt, _fadeTo, _fadeRate;
        string _keyKeyboard = "E", _keyPad = "";

        void OnEnable()
        {
            _root = GetComponent<UIDocument>().rootVisualElement;
            _defence = _root.Q("defence");
            _timing = _root.Q("defence-time");
            _cue = _root.Q<Label>("defence-label");
            _vitals = _root.Q("vitals");
            _health = _root.Q("health");
            _stamina = _root.Q("stamina");
            _healthFill = _root.Q("health-fill");
            _staminaFill = _root.Q("stamina-fill");
            _objectiveBox = _root.Q("objective-box");
            _objectiveTrack = _root.Q("objective-track");
            _objectiveFill = _root.Q("objective-fill");
            _objective = _root.Q<Label>("objective");
            _note = _root.Q<Label>("note");
            _marker = _root.Q("marker");
            _bearing = _root.Q("bearing");
            _metres = _root.Q<Label>("metres");
            _lastMetres = -1;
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
            if(listening)listening.Hit-=OnBlow;
            listening=null;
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
                && (modes.Current == GameMode.Explore || modes.Current == GameMode.Stealth || modes.Current == GameMode.Combat || modes.Current == GameMode.ShieldWall);
            Vitals(playing);
            Defence(playing);
            var cam = Camera.main;
            var live = playing && Director != null ? Director.Current : null;
            if (playing) _noteLeft -= dt; // a note raised as the beat ends waits out the caption that follows

            float progress=0;
            if(live!=null)
            {
                string text=live.Objective;
                progress=live.Progress;
                if(live.Play is HideAndRun run && run.Running && run.InPocket)
                {
                    progress=run.CoverProgress;
                    text=progress<1 ? "Stay hidden until the raiders pass." : "They’ve passed. Run for the hall!";
                }
                Set(_objective,text);
            }
            Show(_objective, live != null);
            Show(_objectiveTrack, progress>0);
            if (progress>0 && _objectiveFill!=null) Fill(_objectiveFill,progress,1);
            Show(_objectiveBox, (live != null && !string.IsNullOrEmpty(live.Objective)) || (playing && _noteLeft > 0f));
            var watch=playing && Services.TryGet(out StealthDirector s) && s.Running ? s : null;
            string hint=live?.Hint;
            if(watch && watch.ShowsMeter && !watch.CarryingBack)
                hint=watch.InSight?"In view • Break the line of sight":watch.Audible?"Footsteps heard • Slow down":
                    watch.Hidden?"Hidden in cover":watch.Peak>0?"Out of sight • Wait for the search to pass":"Unseen";
            if(_noteLeft<=0 && !string.IsNullOrEmpty(hint))Set(_note,hint);
            Show(_note, playing && (_noteLeft > 0f || !string.IsNullOrEmpty(hint)));

            var focus = playing && Interaction != null ? Interaction.Focus : null;
            bool prompt = focus != null && cam != null && Place(_prompt, focus.PromptPoint, cam, false);
            Show(_prompt, prompt);
            if (prompt)
            {
                Set(_promptKey, UsingPad() && !string.IsNullOrEmpty(_keyPad) ? _keyPad : _keyKeyboard);
                Set(_promptText, focus.Prompt);
            }

            var target = live != null && Director != null ? Director.MarkerPoint : null;
            bool marker = target.HasValue && cam != null && !prompt
                && (live.Goal == BeatGoal.FindAll || !Director.Player || (target.Value - Director.Player.position).sqrMagnitude > MarkerNear * MarkerNear)
                && Place(_marker, target.Value + Vector3.up * 0.4f, cam, true);
            Show(_marker, marker);

            _fadeAt = Mathf.MoveTowards(_fadeAt, _fadeTo, _fadeRate * dt);
            if (_fade != null) _fade.style.opacity = _fadeAt; // animated, so a runtime style
            Stealth(watch,cam);
            UpdateGuide(playing,cam,focus,target);
        }

        void Defence(bool playing)
        {
            if (_defence == null) return;
            string message = null, action = null;
            float time = 0;
            if (playing && _fighter && !_fighter.IsDead && _fighter.CanAct)
            {
                if (_fighter.CanCounter || _fighter.RiposteOpen)
                {
                    action = "Attack";
                    message = _fighter.CanCounter ? "PARRY & STRIKE" : "RIPOSTE";
                    time = _fighter.CanCounter ? _fighter.CounterShare : _fighter.RiposteLeft / CombatTables.RiposteSeconds;
                }
                else if (Services.TryGet(out CombatRoster roster))
                {
                    float soonest = float.MaxValue;
                    foreach (var foe in roster.All)
                    {
                        if (!foe || !foe.IsHostileTo(_fighter) || foe.TimeToActive<=0 || foe.TimeToActive>=soonest) continue;
                        var attack = foe.CurrentAttack;
                        if (!attack || (foe.AimAt && foe.AimAt!=_tracked)) continue;
                        var incoming = foe.transform.position-_tracked.position;
                        if (incoming.magnitude>attack.Reach+1.1f) continue;
                        soonest = foe.TimeToActive;
                        bool evade = attack.Unblockable || attack.Kind==AttackKind.Bash || _fighter.ShieldHooked ||
                            (!_fighter.ShieldUp && !CombatTables.Weapon(_fighter.Weapon).TwoHanded) ||
                            Vector3.Angle(_tracked.forward,incoming)>CombatTables.BlockArcDegrees*.5f;
                        action = evade ? "Dodge" : "Block";
                        time = soonest / Mathf.Max(.01f,foe.Machine.Duration);
                        if (_fighter.Stamina.Winded && _fighter.Stamina.Current<1) { message="MOVE CLEAR"; action=null; }
                        else if (evade) message = soonest<=.25f ? "DODGE NOW" : "GET READY TO DODGE";
                        else
                        {
                            float window=CombatTables.ParryWindow(_fighter.Difficulty)*CombatTables.Weapon(_fighter.Weapon).ParryBonus;
                            message=soonest<=window?"PARRY NOW":soonest<=.32f?"BLOCK NOW":"PREPARE TO BLOCK";
                        }
                    }
                }
            }
            Show(_defence,message!=null);
            bool pad=UsingPad();
            if (message!=_lastCue || pad!=_cuePad)
            {
                _lastCue=message;
                _cuePad=pad;
                var binding = action!=null && Actions ? Actions.FindAction("Gameplay/"+action) : null;
                string key = binding?.GetBindingDisplayString(InputBinding.MaskByGroup(pad?"Gamepad":"Keyboard&Mouse"));
                Set(_cue,string.IsNullOrEmpty(key) ? message : key+"    "+message);
                _defence.EnableInClassList("hud-defence--evade",action=="Dodge");
                _defence.EnableInClassList("hud-defence--counter",action=="Attack");
            }
            if (message!=null) Fill(_timing,time,1);
        }

        void Vitals(bool playing)
        {
            if (_vitals == null) return;
            var player = Director != null ? Director.Player : null;
            if (player != _tracked)
            {
                _tracked = player;
                _travel = player ? player.GetComponent<Wolf.Player.TraversalController>() : null;
                _fighter = player ? player.GetComponent<Combatant>() : null;
            }
            var options = Services.TryGet(out SettingsService settings) ? settings.Current.Gameplay : null;
            bool health = playing && player && (options?.ShowHealth ?? true);
            bool stamina = playing && player && (_fighter || _travel) && (options?.ShowStamina ?? true);
            Show(_vitals, health || stamina);
            Show(_health, health);
            Show(_stamina, stamina);
            if (!health && !stamina) return;
            _vitals.style.opacity = (options?.HudOpacity ?? 100) * .01f;
            if (health)
            {
                if (_fighter) Fill(_healthFill, _fighter.Health, CombatTables.MaxHealth);
                else
                {
                    var state = Services.Get<StoryService>().State;
                    Fill(_healthFill, state.Hp, state.MaxHp);
                }
            }
            if (stamina) Fill(_staminaFill, _fighter ? _fighter.Stamina.Share : _travel.SprintShare, 1);
        }

        static void Fill(VisualElement line, float current, float maximum)
        {
            float percent = maximum > 0 ? 100f * Mathf.Clamp01(current / maximum) : 0;
            if (line.style.width.keyword != StyleKeyword.Undefined || line.style.width.value.value != percent)
                line.style.width = Length.Percent(percent);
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
            if(clamp)
            {
                bool outside=behind || view.x<.05f || view.x>.95f || view.y<.10f || view.y>.90f;
                if(outside)
                {
                    // Viewport coordinates flip as a target crosses the camera plane.
                    var local=cam.transform.InverseTransformPoint(world);
                    var ray=behind?new Vector2(local.x,Mathf.Min(local.z,-.01f)):new Vector2(local.x,local.y);
                    if(ray.sqrMagnitude<.0001f)ray=Vector2.down;
                    var edge=new Vector2(ray.x/cam.aspect,ray.y);
                    edge/=Mathf.Max(Mathf.Abs(edge.x)/.45f,Mathf.Abs(edge.y)/.40f);
                    view.x=.5f+edge.x;
                    view.y=.5f+edge.y;
                    _bearing.style.rotate=new Rotate(45f+Mathf.Atan2(ray.x,ray.y)*Mathf.Rad2Deg);
                }
                else _bearing.style.rotate=new Rotate(45f);
                _bearing.EnableInClassList("hud-bearing--edge",outside);
                // WinterRoads already gives the remaining route length, including turns.
                bool distance=Director.Player && !(Director.Current.Play is WinterRoads);
                Show(_metres,distance);
                if(distance)
                {
                    Vector3 delta=world-Director.Player.position;
                    int metres=Mathf.RoundToInt(new Vector2(delta.x,delta.z).magnitude);
                    if(metres!=_lastMetres)
                    {
                        _metres.text=metres+" m";
                        _lastMetres=metres;
                    }
                }
                _metres.EnableInClassList("hud-metres--below",view.y>.7f);
            }
            const float margin = 0.04f;
            view.x = Mathf.Clamp(view.x, margin, 1f - margin);
            view.y = Mathf.Clamp(view.y, margin, 1f - margin);
            Vector2 screen = new Vector2(view.x * Screen.width, (1f - view.y) * Screen.height);
            Vector2 p = RuntimePanelUtils.ScreenToPanel(panel, screen);
            if(clamp)
            {
                if(p.x<_objectiveBox.worldBound.xMax+44 && p.y<_objectiveBox.worldBound.yMax+20)
                    p.y=_objectiveBox.worldBound.yMax+20;
                if(p.x<_vitals.worldBound.xMax+44 && p.y>_vitals.worldBound.yMin-20)
                    p.y=_vitals.worldBound.yMin-20;
            }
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
