using System;
using UnityEngine;
using UnityEngine.Playables;
using Wolf.Core;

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

        PlayableDirector _director;
        ICaptionView _captions;
        CutsceneDef _def;
        Action _done;
        int _shot = -1;
        float _shotLeft, _held;
        bool _canSkip, _playing;

        public bool Playing => _playing;
        /// <summary>The skip button; the dialogue input reads it while Cutscene mode is on.</summary>
        public Func<bool> SkipHeld = () => false;

        void Awake() => _director = GetComponent<PlayableDirector>();

        public void SetCaptions(ICaptionView view) => _captions = view;

        public void Play(CutsceneDef def, string part, bool seenBefore, Action done)
        {
            if (_playing) Finish();
            _def = def;
            _done = done;
            _canSkip = seenBefore;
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

        void Update()
        {
            if (!_playing) return;
            float dt = Time.unscaledDeltaTime;

            if (_canSkip)
            {
                _held = SkipHeld() ? _held + dt : 0f;
                _captions?.SetSkipProgress(_held > 0f ? Mathf.Clamp01(_held / SkipHold) : -1f);
                if (_held >= SkipHold) { Finish(); return; }
            }

            if (_shot < 0)
            {
                if (_director.playableAsset != null && _director.time >= _director.duration - 1e-3) Finish();
                return;
            }

            _shotLeft -= dt;
            MoveCamera(dt);
            if (_shotLeft <= 0f) NextShot();
        }

        void NextShot()
        {
            _shot++;
            if (_def == null || _shot >= _def.Shots.Count) { Finish(); return; }
            var s = _def.Shots[_shot];
            _shotLeft = CutsceneDef.ShotSeconds(s);
            _captions?.SetFade(s.Fade == "black" ? 1f : 0f);
            if (string.IsNullOrEmpty(s.Caption)) _captions?.HideCaption();
            else _captions?.ShowCaption(s.Caption);
        }

        void MoveCamera(float dt)
        {
            if (PlaceholderCamera == null) return;
            var s = _def.Shots[_shot];
            Vector3 dir;
            switch (s.Camera)
            {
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
            _director.Stop();
            _captions?.HideCaption();
            _captions?.SetFade(0f);
            _captions?.SetSkipProgress(-1f);
            if (Services.TryGet<GameModeService>(out var modes) && modes.Current == GameMode.Cutscene) modes.Pop(GameMode.Cutscene);
            Services.Events.Raise(new CutsceneEnded(_def != null ? _def.Id : "", _held >= SkipHold));
            var done = _done;
            _done = null;
            done?.Invoke();
        }
    }
}
