using UnityEngine;
using Wolf.Settings;

namespace Wolf.Core
{
    /// <summary>
    /// Per-bus linear volumes (tech 5.17) that every sound reads: a source plays at its own volume times
    /// <see cref="Of"/>(its bus). Master goes to <c>AudioListener.volume</c> instead, so never multiply by it.
    /// shortcut: no AudioMixer asset yet (one can't be authored from script); move to a mixer with exposed
    /// params (SettingsRules.ToDecibels) once the audio pass makes one.
    /// </summary>
    public sealed class AudioVolumes
    {
        readonly float[] _share = { 1f, 1f, 1f, 1f, 1f, 1f };
        bool _muted;

        public float Of(Bus bus) => _share[(int)bus];

        public void Set(Bus bus, float share)
        {
            _share[(int)bus] = Mathf.Clamp01(share);
            if (bus == Bus.Master) Push();
        }

        public void SetAll(GameSettings.AudioSection audio)
        {
            for (int i = 0; i < _share.Length; i++) _share[i] = Mathf.Clamp01(audio.Volume((Bus)i) / 100f);
            Push();
        }

        /// <summary>Silences everything without losing the master level (the window lost focus).</summary>
        public bool Muted
        {
            get => _muted;
            set { _muted = value; Push(); }
        }

        void Push() => AudioListener.volume = _muted ? 0f : _share[(int)Bus.Master];
    }
}
