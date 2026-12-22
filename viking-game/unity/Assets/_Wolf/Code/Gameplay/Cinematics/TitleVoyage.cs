using UnityEngine;
using UnityEngine.Rendering;
using Wolf.Core;
using Wolf.Player;
using Wolf.Settings;

namespace Wolf.Cinematics
{
    /// <summary>
    /// The title screen's own scene: the Sea-Wolf under sail at dawn. The ship floats (<see cref="ShipFloat"/>), the water
    /// round it is solved on the GPU (SeaSim), and every blow of a wave on the hull throws spray and sounds where it lands.
    /// The menu asks for a <see cref="Shot"/>; the camera sails round to it.
    /// </summary>
    public sealed class TitleVoyage : MonoBehaviour
    {
        public enum Shot { Title, NewGame, Load, Settings, Credits, Hero }

        public Transform Ship;
        public Camera Lens;
        public Light Sun;
        public Color SunColor = new Color(1f, .68f, .42f);
        public Texture2D Clouds;
        public ComputeShader Water;
        public ParticleSystem Drops, Mist, Sheet;
        public Transform[] Oars;
        public UlfrPose[] Rowers;
        public UlfrPose Ulfr, Eydis, Helm;
        public Transform SteeringOar;
        [Tooltip("Half width and slope of the hull at the waterline, 33 slices from stern to stem.")] public Vector2[] Hull;
        [Tooltip("Half width at the rail, slice by slice.")] public float[] HullTop = new float[33];
        public float Stern = -6.7f, Stem = 6.7f, Waterline = -.05f, Speed = 3.1f, WaveScale = 1.35f;
        public AudioClip[] Crashes;
        public AudioClip SeaBed, Creak;

        const int Grid = 384;
        const float Side = 34f, WaterStep = 1f / 60f;
        static readonly int WakeId = Shader.PropertyToID("_SeaWake"), SpanId = Shader.PropertyToID("_SeaHullSpan"),
            ProfileId = Shader.PropertyToID("_SeaHullProfile"), ToShipId = Shader.PropertyToID("_SeaToShip"),
            SunId = Shader.PropertyToID("_SeaSun"), SunColorId = Shader.PropertyToID("_SeaSunColor"), CloudsId = Shader.PropertyToID("_SeaClouds"),
            FromId = Shader.PropertyToID("_From"), ToId = Shader.PropertyToID("_To"), PressId = Shader.PropertyToID("_Press"),
            OarId = Shader.PropertyToID("_Oar"), OarsId = Shader.PropertyToID("_Oars"), SeedId = Shader.PropertyToID("_Seed");

        OpenSea _sea;
        ShipFloat _float;
        RenderTexture _a, _b;
        readonly Vector4[] _press = new Vector4[2], _oar = new Vector4[6], _profile = new Vector4[17];
        readonly Vector4[] _top = new Vector4[17];
        static readonly int TopId = Shader.PropertyToID("_SeaHullTop");
        readonly float[] _rest = new float[ShipFloat.Slices * 2];
        readonly Vector3[] _tips = new Vector3[6];
        AudioSource _bed, _creak;
        AudioSource[] _hits;
        int _nextHit;
        float _owed, _time, _move = 1f, _took = 3.2f, _dwell, _shake, _shakeSpeed;
        const float Dwell = 15f; // on the title, seconds before the camera drifts in to Ulfr, or back out
        Shot _shot;
        Pose5 _from, _now;
        System.Random _dice;

        public ShipFloat Float => _float;
        public OpenSea Sea => _sea;
        public int Blows { get; private set; }

        struct Pose5
        {
            public float Angle, Distance, Height, Lens, Pan;
            public Vector3 Look;
            public static Pose5 Mix(in Pose5 a, in Pose5 b, float t) => new Pose5
            {
                Angle = Mathf.Lerp(a.Angle, b.Angle, t), Distance = Mathf.Lerp(a.Distance, b.Distance, t), Height = Mathf.Lerp(a.Height, b.Height, t),
                Lens = Mathf.Lerp(a.Lens, b.Lens, t), Pan = Mathf.Lerp(a.Pan, b.Pan, t), Look = Vector3.Lerp(a.Look, b.Look, t)
            };
        }

        // Angle runs round the ship from the bow (0) to starboard (90). Pan slides the ship right of centre, clear of the menu.
        static Pose5 Framing(Shot shot) => shot switch
        {
            Shot.NewGame => new Pose5 { Angle = 34, Distance = 6.4f, Height = 1.85f, Lens = 36, Pan = .27f, Look = new Vector3(0, 1.3f, 3.3f) },
            Shot.Load => new Pose5 { Angle = 118, Distance = 10.5f, Height = 2.5f, Lens = 38, Pan = .26f, Look = new Vector3(0, 1.5f, -.6f) },
            Shot.Settings => new Pose5 { Angle = 78, Distance = 17f, Height = 3.4f, Lens = 36, Pan = .25f, Look = new Vector3(0, 2.4f, 0) },
            Shot.Hero => new Pose5 { Angle = 27, Distance = 7.6f, Height = 1.9f, Lens = 33, Pan = .3f, Look = new Vector3(0, 1.75f, 2.5f) },
            Shot.Credits => new Pose5 { Angle = 152, Distance = 21f, Height = 4.6f, Lens = 40, Pan = 0f, Look = new Vector3(0, 3f, 0) },
            _ => new Pose5 { Angle = 38, Distance = 19f, Height = 1.5f, Lens = 37, Pan = .325f, Look = new Vector3(0, 2.55f, 1.3f) }
        };

        public void Show(Shot shot)
        {
            if (shot == _shot && _move >= 1f) return;
            Go(shot, 3.2f);
        }

        void Go(Shot shot, float seconds)
        {
            _from = _now;
            _shot = shot;
            _move = _dwell = 0f;
            _took = seconds;
        }

        void Awake()
        {
            _dice = new System.Random(867);
            _sea = new OpenSea(Speed, WaveScale);
            _float = new ShipFloat(_sea, Waterline);
            _now = _from = Framing(Shot.Title);
            for (int i = 0; i < 33 && i < Hull.Length; i++)
            {
                var v = _profile[i >> 1];
                if ((i & 1) == 0) { v.x = Hull[i].x; v.y = Hull[i].y; } else { v.z = Hull[i].x; v.w = Hull[i].y; }
                _profile[i >> 1] = v;
                if ((i & 1) == 0) _top[i >> 1].x = HullTop[i]; else _top[i >> 1].z = HullTop[i];
            }
            if (SystemInfo.supportsComputeShaders && Water != null) { _a = Field(); _b = Field(); }
            _bed = Voice(SeaBed, true, 0f);
            _creak = Voice(Creak, true, .6f);
            _hits = new AudioSource[4];
            for (int i = 0; i < _hits.Length; i++) _hits[i] = Voice(null, false, .75f);
            Globals();
        }

        RenderTexture Field()
        {
            var t = new RenderTexture(Grid, Grid, 0, RenderTextureFormat.ARGBHalf) { name = "Sea round the hull", enableRandomWrite = true, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            t.Create();
            var old = RenderTexture.active;
            RenderTexture.active = t;
            GL.Clear(false, true, Color.clear);
            RenderTexture.active = old;
            return t;
        }

        AudioSource Voice(AudioClip clip, bool loop, float space)
        {
            var go = new GameObject("Sea sound");
            go.transform.SetParent(transform, false);
            var s = go.AddComponent<AudioSource>();
            s.clip = clip;
            s.loop = loop;
            s.playOnAwake = false;
            s.spatialBlend = space;
            s.minDistance = 7f;
            s.maxDistance = 60f;
            s.volume = 0f;
            if (loop && clip != null) s.Play();
            return s;
        }

        void OnDestroy()
        {
            if (_a != null) { _a.Release(); Destroy(_a); }
            if (_b != null) { _b.Release(); Destroy(_b); }
            Shader.SetGlobalVector(SpanId, Vector4.zero); // no ship floats in any other scene
        }

        static float Share(Bus bus) => Services.TryGet(out AudioVolumes mix) ? mix.Of(bus) : 1f;
        static bool Still => Services.TryGet(out SettingsService s) && s.Current.Accessibility.ReduceMenuMotion;

        void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, .1f);
            _time += dt;
            _float.Advance(dt);
            Ship.SetPositionAndRotation(_float.Position, _float.Rotation);
            Row();
            Strike(dt);
            Solve(dt);
            Globals();
            if (_bed != null) _bed.volume = .55f * Share(Bus.Ambience) * Mathf.Clamp01(_time * .5f);
            if (_creak != null) _creak.volume = Mathf.Clamp01(.10f + .5f * Mathf.Abs(_float.Fall[2])) * .5f * Share(Bus.Ambience);
        }

        void LateUpdate() => Film(Mathf.Min(Time.unscaledDeltaTime, .1f));

        void Row()
        {
            for (int i = 0; i < Oars.Length; i++)
            {
                var out3 = Oars[i].TransformPoint(3.22f, 0, 0);
                float surface = _sea.Height(out3.x, out3.z);
                var tip = Monastery.Stroke(Oars[i], Rowers[i], i, _time * .78f, surface);
                float dip = Mathf.Clamp01((surface - tip.y) * 5f);
                float pull = Time.unscaledDeltaTime > 0 ? (tip - _tips[i]).magnitude / Time.unscaledDeltaTime : 0;
                _oar[i] = new Vector4(tip.x, tip.z, dip * Mathf.Clamp(pull * .5f, 0, 1.4f), .24f);
                if (_tips[i].y < surface && tip.y >= surface && _time > .5f) Shake(tip, 9);
                _tips[i] = tip;
            }
            Shader.SetGlobalInt(OarsId, Oars.Length);
        }

        // Water running off a blade as it lifts out.
        void Shake(Vector3 at, int count)
        {
            var p = new ParticleSystem.EmitParams();
            for (int i = 0; i < count; i++)
            {
                p.position = at + new Vector3(Dice(-.12f, .12f), Dice(-.02f, .1f), Dice(-.25f, .25f));
                p.velocity = new Vector3(Dice(-.4f, .4f), Dice(.1f, .9f), Dice(-1.6f, -.2f));
                p.startSize = Dice(.05f, .16f);
                p.startLifetime = Dice(.3f, .6f);
                p.rotation = Dice(0, 360);
                Drops.Emit(p, 1);
            }
        }

        float Dice(float a, float b) => a + (float)_dice.NextDouble() * (b - a);

        float HalfWidth(float z)
        {
            float s = Mathf.Clamp01((z - Stern) / (Stem - Stern)) * 32f;
            int i = Mathf.Min((int)s, 31);
            return Mathf.Lerp(Hull[i].x, Hull[i + 1].x, s - i);
        }

        void Strike(float dt)
        {
            for (int s = 0; s < 2; s++)
            {
                float At(int i) => Mathf.Max(0, _float.Fall[s * ShipFloat.Slices + i]);
                _press[s] = new Vector4(At(0), Mathf.Lerp(At(1), At(2), .5f), Mathf.Lerp(At(3), At(4), .5f), At(5)) * .9f;
                for (int i = 0; i < ShipFloat.Slices; i++)
                {
                    int n = s * ShipFloat.Slices + i;
                    _rest[n] -= dt;
                    float z = ShipFloat.SliceAt(i), x = (s == 0 ? -1 : 1) * HalfWidth(z);
                    var hull = Ship.TransformPoint(x, Waterline, z);
                    float water = _sea.Height(hull.x, hull.z);
                    float speed = _float.Fall[n] - ShipFloat.SlamSpeed + (i >= 4 ? .22f : 0);
                    if (_rest[n] > 0 || speed <= 0 || water < hull.y - .22f) continue;
                    // Only as the water climbs past the resting line: one blow a wave at each station.
                    float power = Mathf.Clamp(speed * (i >= 4 ? 2.4f : 1.15f), .08f, 1.9f);
                    _rest[n] = Dice(.7f, 1.15f);
                    Burst(s == 0 ? -1 : 1, z, water, power);
                }
            }
        }

        void Burst(int side, float z, float water, float power)
        {
            Blows++;
            float reach = Mathf.Lerp(.7f, 1.5f, power);
            var p = new ParticleSystem.EmitParams();
            float wind = -1.5f;
            void Throw(ParticleSystem system, int count, float slow, float high, float small, float big, float life, float alpha)
            {
                for (int k = 0; k < count; k++)
                {
                    float at = z + Dice(-reach, reach), e = Mathf.Sqrt(Mathf.Max(.02f, 1 - Mathf.Abs(at - z) / (reach * 1.15f)));
                    float x = side * (HalfWidth(at) + Dice(.02f, .16f));
                    var world = Ship.TransformPoint(x, 0, at);
                    world.y = water + Dice(-.06f, .16f);
                    float slope = (HalfWidth(at + .3f) - HalfWidth(at - .3f)) / .6f;
                    var away = new Vector3(side, 0, -slope).normalized;
                    float force = e * Mathf.Sqrt(power) * Dice(.35f, 1f);
                    p.position = world;
                    p.velocity = away * (slow * force * Dice(.6f, 1.25f)) + Vector3.up * (high * force) + new Vector3(0, 0, wind * Dice(.4f, 1f));
                    p.startSize = Dice(small, big) * (.7f + .5f * power);
                    p.startLifetime = life * Dice(.65f, 1.2f);
                    p.rotation = Dice(0, 360);
                    p.startColor = new Color(1, 1, 1, alpha * Dice(.6f, 1f));
                    system.Emit(p, 1);
                }
            }
            Throw(Sheet, (int)(30 * power), 2.3f, 4.7f, .26f, .72f, .95f, .8f);
            Throw(Drops, (int)(230 * power), 3.1f, 6.4f, .14f, .40f, 1.25f, .8f);
            Throw(Mist, (int)(7 * power), 1.2f, 2f, .6f, 1.3f, 1.5f, .2f);
            if (power > .35f)
            {
                _shakeSpeed += power * .035f;
                if (Crashes != null && Crashes.Length > 0)
                {
                    var hit = _hits[_nextHit++ % _hits.Length];
                    hit.transform.position = Ship.TransformPoint(side * 1.4f, 0, z);
                    hit.pitch = Dice(.86f, 1.12f);
                    hit.PlayOneShot(Crashes[_dice.Next(Crashes.Length)], Mathf.Clamp01(power * .62f) * Share(Bus.Effects));
                    hit.volume = 1f;
                }
            }
        }

        void Solve(float dt)
        {
            if (_a == null) return;
            _owed = Mathf.Min(_owed + dt, .07f);
            while (_owed >= WaterStep)
            {
                _owed -= WaterStep;
                Water.SetFloat("_Size", Grid);
                Water.SetFloat("_Side", Side);
                Water.SetFloat("_Dt", WaterStep);
                Water.SetFloat("_Speed", Speed);
                Water.SetFloat(SeedId, _time);
                Water.SetVectorArray("_Hull", _profile);
                Water.SetVector("_HullSpan", new Vector4(Stern, 1f / (Stem - Stern), 0, 0));
                Water.SetVectorArray(PressId, _press);
                Water.SetVectorArray(OarId, _oar);
                Water.SetInt(OarsId, Oars.Length);
                Water.SetTexture(0, FromId, _a);
                Water.SetTexture(0, ToId, _b);
                Water.Dispatch(0, Grid / 8, Grid / 8, 1);
                (_a, _b) = (_b, _a);
            }
        }

        void Globals()
        {
            _sea.Push();
            Shader.SetGlobalTexture(CloudsId, Clouds);
            Shader.SetGlobalVector(SunId, -Sun.transform.forward);
            Shader.SetGlobalColor(SunColorId, SunColor);
            Shader.SetGlobalVectorArray(ProfileId, _profile);
            Shader.SetGlobalVectorArray(TopId, _top);
            Shader.SetGlobalVector(SpanId, new Vector4(Stern, 1f / (Stem - Stern), Side, 1));
            Shader.SetGlobalMatrix(ToShipId, Ship.worldToLocalMatrix);
            Shader.SetGlobalTexture(WakeId, _a != null ? _a : (Texture)Texture2D.blackTexture);
        }

        void Film(float dt)
        {
            bool still = Still;
            _move = still ? 1f : Mathf.Min(1f, _move + dt / _took);
            if (!still && _move >= 1f && _shot is Shot.Title or Shot.Hero && (_dwell += dt) > Dwell)
                Go(_shot == Shot.Title ? Shot.Hero : Shot.Title, 9f);
            float ease = _move * _move * _move * (_move * (_move * 6 - 15) + 10);
            _now = Pose5.Mix(_from, Framing(_shot), ease);
            float sway = still ? 0 : 1;
            float angle = _now.Angle + sway * (5.5f * Mathf.Sin(_time * .071f) + 1.2f * Mathf.Sin(_time * .23f));
            float far = _now.Distance * (1 + sway * .05f * Mathf.Sin(_time * .053f + 1));
            // The shake is a stiff spring: a blow kicks it once.
            _shakeSpeed += (-_shake * 190 - _shakeSpeed * 11) * dt;
            _shake += _shakeSpeed * dt;
            var round = Quaternion.Euler(0, angle, 0) * Vector3.forward;
            // Close in, the camera rides with the ship; from further off it lets her climb and fall in the frame.
            float ride = Mathf.Lerp(.92f, .3f, Mathf.InverseLerp(6f, 14f, far)), lift = (Ship.TransformPoint(_now.Look).y - _now.Look.y) * ride;
            var look = _now.Look + Vector3.up * lift;
            var at = new Vector3(round.x * far, 0, round.z * far);
            float swell = 0;
            for (int i = 0; i < 4; i++) swell = Mathf.Max(swell, _sea.Height(at.x + (i & 1) * .8f - .4f, at.z + (i >> 1) * .8f - .4f));
            float floatY = _sea.Height(at.x, at.z);
            at.y = Mathf.Max(_now.Height + Mathf.Lerp(.38f * floatY, lift, ride), swell + .42f);
            var facing = Quaternion.LookRotation(look - at);
            Lens.fieldOfView = _now.Lens;
            // Slide the frame rather than turn it, so the mast stays upright beside the menu.
            float half = Mathf.Tan(_now.Lens * .5f * Mathf.Deg2Rad) * Lens.aspect;
            var turn = Quaternion.Euler(0, -Mathf.Atan(half * _now.Pan) * Mathf.Rad2Deg, 0);
            Lens.transform.SetPositionAndRotation(at, facing * turn * Quaternion.Euler(sway * _shake * 14, 0, sway * (.7f * Mathf.Sin(_time * .41f) + _shake * 7)));
        }
    }
}
