using UnityEngine;

namespace Wolf.Stealth
{
    /// <summary>
    /// Light that matters to stealth (tech 5.6): a sphere round a torch, brazier or lantern with its level (torch 0.8,
    /// hearth 0.9, a burning building 1). Full within half its radius, fading to nothing at its edge. A route light
    /// (<see cref="Route"/>) is one the child stealth dims after three catches, with its lamp.
    /// </summary>
    public sealed class StealthLight : MonoBehaviour
    {
        [Range(0f, 1f)] public float Level = 0.8f;
        public float Radius = 5f;
        public bool Route = true;

        float _scale = 1f;
        Light[] _lamps;
        float[] _intensity;

        public float LevelAt(Vector3 point)
        {
            float d = Vector3.Distance(point, transform.position);
            if (d >= Radius) return 0f;
            float soft = d <= Radius * 0.5f ? 1f : 1f - (d - Radius * 0.5f) / (Radius * 0.5f);
            return Level * _scale * soft;
        }

        public void Dim(bool on)
        {
            _scale = on ? StealthRules.DimScale : 1f;
            if (_lamps == null)
            {
                _lamps = GetComponentsInChildren<Light>();
                _intensity = new float[_lamps.Length];
                for (int i = 0; i < _lamps.Length; i++) _intensity[i] = _lamps[i].intensity;
            }
            for (int i = 0; i < _lamps.Length; i++) _lamps[i].intensity = _intensity[i] * _scale;
        }

        void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.7f, 0.3f, 0.25f);
            Gizmos.DrawWireSphere(transform.position, Radius);
        }
    }
}
