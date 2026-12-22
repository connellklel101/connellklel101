using UnityEngine;

namespace Wolf.Cinematics
{
    /// <summary>
    /// Floats a hull on <see cref="OpenSea"/>. Twelve stations each carry a share of the weight and are lifted by the water
    /// they displace, so the ship heaves, pitches and rolls as the waves pass under it. Where a station drops into rising
    /// water faster than <see cref="SlamSpeed"/> it reports a blow, which the voyage turns into spray and sound.
    /// </summary>
    public sealed class ShipFloat
    {
        public const int Slices = 6;
        const float Step = 1f / 60f, G = 9.81f, Draught = .62f;
        public const float SlamSpeed = .55f;
        static readonly float[] Along = { -5f, -3f, -1f, 1f, 3.1f, 5f };
        const float Beam = 1.15f, PitchInertia = 7.4f, RollInertia = 1.35f;

        readonly OpenSea _sea;
        readonly float _line;
        readonly float[] _last = new float[Slices * 2];
        double _time;
        float _owed, _y, _vy, _pitch, _vPitch, _roll, _vRoll;

        public Vector3 Position => new Vector3(0, _y, 0);
        public Quaternion Rotation => Quaternion.Euler(_pitch * Mathf.Rad2Deg, 0, _roll * Mathf.Rad2Deg);
        public double Time => _time;
        /// <summary>How fast each station is dropping into the water, metres a second; port first, stern to bow.</summary>
        public readonly float[] Fall = new float[Slices * 2];
        public static float SliceAt(int i) => Along[i];

        /// <param name="line">Where the still waterline lies on the hull, in the ship's own height.</param>
        public ShipFloat(OpenSea sea, float line)
        {
            _sea = sea;
            _line = line;
            _y = -line;
            for (int i = 0; i < 600; i++) Tick(); // already riding the sea when the curtain opens
        }

        public void Advance(float dt)
        {
            _owed = Mathf.Min(_owed + dt, .1f); // a hitch slows the sea down; it never explodes the ship
            while (_owed >= Step) { Tick(); _owed -= Step; }
        }

        void Tick()
        {
            _time += Step;
            _sea.At(_time);
            float lift = 0, pitch = 0, roll = 0;
            for (int s = 0; s < 2; s++)
            for (int i = 0; i < Slices; i++)
            {
                int n = s * Slices + i;
                float x = s == 0 ? -Beam : Beam, z = Along[i];
                float water = _sea.Height(x, z);
                float rise = _time <= Step * 1.5 ? 0 : (water - _last[n]) / Step;
                _last[n] = water;
                float at = _y + _line - z * _pitch + x * _roll;
                float going = _vy - z * _vPitch + x * _vRoll;
                Fall[n] = rise - going;
                float depth = Mathf.Clamp(water - at + Draught, 0, Draught * 2.1f);
                // The bow flares, so it meets more water the deeper it digs.
                float flare = i == Slices - 1 ? 1 + .5f * Mathf.Max(0, depth / Draught - 1) : 1;
                float force = (G * flare * depth / Draught + 2.3f * Fall[n]) / (Slices * 2);
                lift += force;
                pitch -= force * z;
                roll += force * x;
            }
            _vy += (lift - G) * Step;
            _vPitch += pitch / PitchInertia * Step;
            _vRoll += (roll / RollInertia - 1.1f * _vRoll) * Step;
            _y += _vy * Step;
            _pitch = Mathf.Clamp(_pitch + _vPitch * Step, -.35f, .35f);
            _roll = Mathf.Clamp(_roll + _vRoll * Step, -.3f, .3f);
        }
    }
}
