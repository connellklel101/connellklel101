using UnityEngine;

namespace Wolf.Cinematics
{
    /// <summary>
    /// The swell, worked out the same way here and in Wolf/Open Sea: nine deep-water waves, each running at the speed its
    /// length gives it. The ship stays at the origin and the sea streams aft past it at <see cref="Speed"/>.
    /// </summary>
    public sealed class OpenSea
    {
        public const int Count = 9;
        const float G = 9.81f;
        // Heading in degrees off the bow the wave runs toward (180: straight at the ship), length in metres, height.
        static readonly Vector3[] Swell =
        {
            new Vector3(202, 27f, .40f), new Vector3(163, 16.5f, .20f), new Vector3(232, 10.2f, .115f),
            new Vector3(182, 6.7f, .068f), new Vector3(128, 4.6f, .042f), new Vector3(216, 3.1f, .028f),
            new Vector3(151, 2.2f, .019f), new Vector3(258, 1.6f, .012f), new Vector3(190, 1.15f, .008f)
        };

        public readonly float Speed;
        readonly Vector4[] _waves = new Vector4[Count], _rates = new Vector4[Count];
        readonly float[] _omega = new float[Count];
        readonly float[] _start = new float[Count];
        static readonly int WavesId = Shader.PropertyToID("_SeaWaves"), RatesId = Shader.PropertyToID("_SeaRates"), DriftId = Shader.PropertyToID("_SeaDrift");

        public OpenSea(float speed, float scale = 1f)
        {
            Speed = speed;
            for (int i = 0; i < Count; i++)
            {
                float a = Swell[i].x * Mathf.Deg2Rad, k = 2f * Mathf.PI / Swell[i].y;
                _waves[i] = new Vector4(Mathf.Sin(a), Mathf.Cos(a), k, Swell[i].z * scale);
                _omega[i] = Mathf.Sqrt(G * k);
                _start[i] = i * 2.399f;
                // Crests sharpen until the sum would start to loop over itself.
                _rates[i].y = Mathf.Min(1f, .86f / (k * Mathf.Max(.0001f, _waves[i].w) * Count));
            }
            At(0f);
        }

        /// <summary>Moves the sea to <paramref name="time"/> seconds; safe for a menu left open all night.</summary>
        public void At(double time)
        {
            for (int i = 0; i < Count; i++)
            {
                double phase = _start[i] + ((double)_waves[i].z * _waves[i].y * Speed - _omega[i]) * time;
                _rates[i].x = (float)(phase % (2 * System.Math.PI));
            }
            _drift = new Vector4((float)(time * Speed % 64.0), 0, 0, 0);
        }
        Vector4 _drift;

        public void Push()
        {
            Shader.SetGlobalVectorArray(WavesId, _waves);
            Shader.SetGlobalVectorArray(RatesId, _rates);
            Shader.SetGlobalVector(DriftId, _drift);
        }

        /// <summary>The height of the surface above a point. The waves also push water sideways, so walk back to where it came from.</summary>
        public float Height(float x, float z)
        {
            float px = x, pz = z, y = 0;
            for (int pass = 0; pass < 3; pass++)
            {
                float ox = 0, oz = 0;
                y = 0;
                for (int i = 0; i < Count; i++)
                {
                    float phase = (_waves[i].x * px + _waves[i].y * pz) * _waves[i].z + _rates[i].x;
                    float side = _waves[i].w * _rates[i].y * Mathf.Cos(phase);
                    ox += _waves[i].x * side;
                    oz += _waves[i].y * side;
                    y += _waves[i].w * Mathf.Sin(phase);
                }
                px = x - ox;
                pz = z - oz;
            }
            return y;
        }
    }
}
