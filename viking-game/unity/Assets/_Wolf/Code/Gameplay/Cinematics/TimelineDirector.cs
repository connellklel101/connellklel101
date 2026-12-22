using System;
using UnityEngine;
using UnityEngine.Playables;
using Wolf.Core;
using Wolf.Story.Unity;

namespace Wolf.Cinematics
{
    /// <summary>
    /// Plays a cutscene part (tech 5.8): pushes Cutscene mode, plays its Timeline (or the placeholder shot list),
    /// lets the player hold to skip for 1 s once the cutscene has been seen (or always, on a replay or after a death)
    /// and calls back when done. Effects live in the Saga around the cutscene, so a skip loses nothing.
    /// </summary>
    [RequireComponent(typeof(PlayableDirector))]
    public sealed class TimelineDirector : MonoBehaviour
    {
        public Transform PlaceholderCamera;
        public float SkipHold = 1f;

        internal DialogueRunner Dialogue;
        readonly DialogueVoice _voice = new DialogueVoice();
        bool _speakShot;
        PlayableDirector _director;
        ICaptionView _captions;
        CutsceneDef _def;
        Action _done;
        int _shot = -1;
        float _shotLeft, _held;
        bool _playing;

        public bool Playing => _playing;
        public string CutsceneId => _def != null ? _def.Id : null;
        public int ShotIndex => _shot;
        public float ShotElapsed { get; private set; }
        public float ShotDuration => ShotElapsed+_shotLeft;
        /// <summary>The skip button; the dialogue input reads it while Cutscene mode is on.</summary>
        public Func<bool> SkipHeld = () => false;

        void Awake() => _director = GetComponent<PlayableDirector>();

        public void SetCaptions(ICaptionView view) => _captions = view;

        public void Play(CutsceneDef def, string part, bool seenBefore, Action done)
        {
            if (_playing) Finish();
            _def = def;
            _done = done;
            _held = 0f;
            _playing = true;
            if (Services.TryGet<GameModeService>(out var modes)) modes.Push(GameMode.Cutscene);
            Services.Events.Raise(new CutsceneStarted(def.Id, part ?? ""));

            var p = def.PartNamed(part);
            if (p != null && p.Timeline != null)
            {
                _director.playableAsset = p.Timeline;
                _director.extrapolationMode = DirectorWrapMode.Hold;
                _director.time = 0;
                _director.Play();
                _shot = -1;
            }
            else
            {
                _shot = -1;
                NextShot();
            }
        }

        void OnDisable() => _voice.Stop();

        void Update()
        {
            if (!_playing || AudioListener.pause) return;
            // Resolve actors after the stage has placed this shot's cast and camera.
            if (_speakShot)
            {
                _speakShot = false;
                var shot = _def.Shots[_shot];
                var clip = _def.Id == "cs_pro_start_1" ? Resources.Load<AudioClip>($"Haldwick/opening{_shot:00}") :
                    _def.Id.StartsWith("cs_pro_") ? Resources.Load<AudioClip>($"Haldwick/{_def.Id}_{_shot}") : null;
                if (clip) _shotLeft = clip.length + .32f;
                _voice.Start(transform,shot.Speaker,shot.Caption,true,clip);
            }
            _voice.Tick();
            if(_voice.Speaking && Services.TryGet(out SettingsService cfg) && !cfg.Current.Accessibility.Subtitles)
                _captions?.HideCaption();
            float dt = Mathf.Min(Time.unscaledDeltaTime, .1f); // a stall while the level settles must not skip a shot
            if (_voice.Busy && _shotLeft <= dt) _shotLeft = dt + .001f;
            Advance(dt);
        }

        public void Advance(float dt)
        {
            if (!_playing || dt <= 0) return;

            _held = SkipHeld() ? _held + dt : 0f;
            _captions?.SetSkipProgress(_held > 0f ? Mathf.Clamp01(_held / SkipHold) : -1f);
            if (_held >= SkipHold) { Finish(); return; }

            if (_shot < 0)
            {
                if (_director.playableAsset != null && _director.time >= _director.duration - 1e-3) Finish();
                return;
            }

            var fade = _def.Shots[_shot].Fade;
            if (fade=="black" && ShotElapsed<.48f && ShotElapsed+dt>=.48f)
                _captions?.SetFade("");
            if (fade=="out" && _shotLeft>.6f && _shotLeft-dt<=.6f)
                _captions?.SetFade("out");
            ShotElapsed+=dt;
            _shotLeft -= dt;
            MoveCamera(dt);
            if (_shotLeft <= 0f) NextShot();
        }

        void NextShot()
        {
            _voice.Stop();
            _speakShot = false;
            ShotElapsed=0;
            _shot++;
            if (_def == null || _shot >= _def.Shots.Count) { Finish(); return; }
            var s = _def.Shots[_shot];
            _shotLeft = CutsceneDef.ShotSeconds(s);
            if (s.HasDialogue && Dialogue && Services.TryGet(out StoryService story)) story.State.RecordLine(s.Speaker,s.Caption);
            _speakShot = s.HasDialogue && Dialogue && Dialogue.Voiced;
            _captions?.SetFade(s.Fade=="out" ? "" : s.Fade);
            if (!s.HasDialogue) _captions?.HideCaption();
            else _captions?.ShowCaption(s.Caption);
        }

        void MoveCamera(float dt)
        {
            if (PlaceholderCamera == null) return;
            var s = _def.Shots[_shot];
            Vector3 dir;
            switch (s.Camera)
            {
                case "static": return;
                case "panLeft": dir = -PlaceholderCamera.right; break;
                case "panRight": dir = PlaceholderCamera.right; break;
                case "zoomIn": dir = PlaceholderCamera.forward; break;
                case "zoomOut": dir = -PlaceholderCamera.forward; break;
                default: dir = PlaceholderCamera.forward * 0.3f + PlaceholderCamera.right * 0.2f; break;
            }
            PlaceholderCamera.position += dir * (0.25f * dt); // slow and steady: no shake
        }

        void Finish()
        {
            if (!_playing) return;
            _playing = false;
            _speakShot = false;
            _voice.Stop();
            _director.Stop();
            _captions?.HideCaption();
            _captions?.SetFade("");
            _captions?.SetSkipProgress(-1f);
            if (Services.TryGet<GameModeService>(out var modes) && modes.Current == GameMode.Cutscene) modes.Pop(GameMode.Cutscene);
            Services.Events.Raise(new CutsceneEnded(_def != null ? _def.Id : "", _held >= SkipHold));
            var done = _done;
            _done = null;
            done?.Invoke();
        }
    }
}
