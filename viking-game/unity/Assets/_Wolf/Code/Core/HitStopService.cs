using System;

namespace Wolf.Core
{
    /// <summary>
    /// Hit-stop (tech 5.3): the only code that decides a drop of <c>Time.timeScale</c> for impacts. Plain and testable;
    /// Gameplay's <c>HitStopRunner</c> ticks it on unscaled time and applies <see cref="StopScale"/> while
    /// <see cref="Stopped"/>. Requests made in the same frame (before one <see cref="Tick"/>) merge: the longest wins.
    /// </summary>
    public sealed class HitStopService
    {
        /// <summary>Strength from which the whole game slows (heavy hits, shield breaks, parries, kills).</summary>
        public const float GlobalFrom = 0.7f;
        public const float StopScale = 0.05f;
        public const float LocalMin = 0.04f, LocalMax = 0.09f, GlobalMin = 0.05f, GlobalMax = 0.08f;

        /// <summary>The accessibility camera-shake slider (0..1, tech 5.17); impulse sources scale by it.</summary>
        public float ShakeScale = 1f;

        float _pending, _left, _impact;
        // Hold the accent through contact and let it settle over the next 140 ms.
        public float Impact
        {
            get
            {
                float t = Math.Max(_impact, _pending / GlobalMax);
                return t * t * (3f - 2f * t);
            }
        }

        public bool Stopped => _left > 0f;
        public float SecondsLeft => _left;

        /// <summary>Asks for an impact pause of strength 0..1. Returns the local stop (seconds the two fighters
        /// freeze themselves, 40-90 ms); from <see cref="GlobalFrom"/> also queues a global stop of 50-80 ms.</summary>
        public float Request(float strength)
        {
            float s = Math.Max(0f, Math.Min(1f, strength));
            float global = GlobalSeconds(s);
            if (global > _pending) _pending = global;
            return LocalSeconds(s);
        }

        public static float LocalSeconds(float strength) => LocalMin + (LocalMax - LocalMin) * Math.Max(0f, Math.Min(1f, strength));

        public static float GlobalSeconds(float strength) =>
            strength < GlobalFrom ? 0f : GlobalMin + (GlobalMax - GlobalMin) * Math.Min(1f, (strength - GlobalFrom) / (1f - GlobalFrom));

        /// <summary>Once a frame, with the unscaled frame time: runs the current stop down, then starts this frame's merged request.</summary>
        public void Tick(float unscaledDt)
        {
            if (_left > 0f) _left = Math.Max(0f, _left - unscaledDt);
            if (_left <= 0f) _impact = Math.Max(0f, _impact - unscaledDt / .14f);
            if (_pending > 0f)
            {
                if (_pending > _left) _left = _pending;
                _impact = Math.Max(_impact, _pending / GlobalMax);
                _pending = 0f;
            }
        }

        public void Cancel() => _impact = _left = _pending = 0f;
    }
}
