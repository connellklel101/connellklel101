using UnityEngine;
using Wolf.Core;
using Wolf.Settings;

namespace Wolf.UI
{
    public enum UiSound { Hover, Move, Select, Back, Confirm, Tab, SliderTick, Error, StartGame }

    /// <summary>
    /// Menu sounds and the title music (tech 5.15, 5.17). Clicks play on the UI bus, the theme on Music, the wind bed
    /// on Ambience; all ignore AudioListener.pause, so they play over a paused game. Any clip may be null (silent).
    /// Registered in Services while enabled: every screen, the settings screen too, calls
    /// <c>Services.TryGet(out UiSounds s)</c> and <see cref="Play"/>.
    /// </summary>
    public sealed class UiSounds : MonoBehaviour
    {
        public AudioClip Hover, Move, Select, Back, Confirm, Tab, SliderTick, Error, StartGame;
        public AudioClip Music, Ambience;
        [Range(0f, 1f)] public float MusicLevel = 0.8f, AmbienceLevel = 0.5f;
        public bool MusicOnStart;
        public float FadeInSeconds = 3f;

        const float RepeatGap = 0.04f; // a held stick or a fast mouse must not machine-gun the same click

        AudioSource _ui, _music, _ambience;
        AudioVolumes _volumes;
        float _fade, _fadeTarget, _fadeRate = 1f;
        AudioClip _last;
        float _lastAt = -1f;

        void Awake()
        {
            _ui = Source(false);
            _music = Source(true);
            _ambience = Source(true);
        }

        AudioSource Source(bool loop)
        {
            var s = gameObject.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.loop = loop;
            s.spatialBlend = 0f;
            s.ignoreListenerPause = true;
            return s;
        }

        void OnEnable()
        {
            Services.TryGet(out _volumes);
            Services.Register(this);
            AudioSettings.OnAudioConfigurationChanged += Restart;
        }

        void OnDisable()
        {
            AudioSettings.OnAudioConfigurationChanged -= Restart;
            Services.Unregister(this);
        }

        // AudioSettings.Reset (Mono audio switched, a new output device) stops every source: start the loops again
        void Restart(bool deviceWasChanged)
        {
            if (_fadeTarget <= 0f) return;
            if (_music.clip != null && !_music.isPlaying) _music.Play();
            if (_ambience.clip != null && !_ambience.isPlaying) _ambience.Play();
        }

        void Start()
        {
            if (MusicOnStart) PlayMusic(FadeInSeconds);
        }

        public void Play(UiSound sound)
        {
            var clip = ClipOf(sound);
            if (clip == null) return;
            float now = Time.unscaledTime;
            if (clip == _last && now - _lastAt < RepeatGap) return;
            _last = clip;
            _lastAt = now;
            _ui.PlayOneShot(clip, Level(Bus.UI));
        }

        public void PlayMusic(float fadeSeconds)
        {
            if (Music != null && !_music.isPlaying) { _music.clip = Music; _music.Play(); }
            if (Ambience != null && !_ambience.isPlaying) { _ambience.clip = Ambience; _ambience.Play(); }
            FadeTo(1f, fadeSeconds);
        }

        public void StopMusic(float fadeSeconds) => FadeTo(0f, fadeSeconds);

        void FadeTo(float target, float seconds)
        {
            _fadeTarget = target;
            _fadeRate = seconds > 0f ? 1f / seconds : float.PositiveInfinity;
        }

        void Update()
        {
            _fade = Mathf.MoveTowards(_fade, _fadeTarget, _fadeRate * Time.unscaledDeltaTime);
            // Read every frame, so a volume slider moved in the settings screen is heard at once.
            _music.volume = _fade * MusicLevel * Level(Bus.Music);
            _ambience.volume = _fade * AmbienceLevel * Level(Bus.Ambience);
            if (_fade <= 0f && _fadeTarget <= 0f)
            {
                if (_music.isPlaying) _music.Stop();
                if (_ambience.isPlaying) _ambience.Stop();
            }
        }

        float Level(Bus bus) => _volumes != null ? _volumes.Of(bus) : 1f;

        AudioClip ClipOf(UiSound s)
        {
            switch (s)
            {
                case UiSound.Hover: return Hover;
                case UiSound.Move: return Move;
                case UiSound.Select: return Select;
                case UiSound.Back: return Back;
                case UiSound.Confirm: return Confirm;
                case UiSound.Tab: return Tab;
                case UiSound.SliderTick: return SliderTick;
                case UiSound.Error: return Error;
                case UiSound.StartGame: return StartGame;
                default: return null;
            }
        }
    }
}
