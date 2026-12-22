using UnityEngine;
using Wolf.Combat;

namespace Wolf.Player
{
    /// <summary>
    /// The tunic skirt and fur mantle that are part of a body's own mesh (KirtleBake gives them their bones). Eight
    /// panels hang from the belt on springs: the legs lift them from below, the slit in front opens with the stride, and
    /// they trail, flare and settle. The mantle's lower edge lifts off the back with every jolt and falls to again.
    /// </summary>
    [DefaultExecutionOrder(900)]
    public sealed class Kirtle : MonoBehaviour
    {
        public const int Body = 21, Flaps = 2, Panels = 8;
        const int Hips = 0, Chest = 2, LeftThigh = 13, RightThigh = 17;
        const float Near = 19, Far = 21;

        // Where the cloth lies at rest: metres in the body's own space, x to the side, -y ahead, z up.
        public const float Belt = .95f, HemHeight = .69f, Middle = -.057f;
        public static Vector2 Ring(float angle, float wide, float deep) => new Vector2(wide * Mathf.Sin(angle), Middle - deep * Mathf.Cos(angle));
        /// <summary>A panel's bearing in radians, 0 straight ahead. Four on each side, so the slit falls between two.</summary>
        public static float Bearing(int panel) => (-157.5f + 45 * panel) * Mathf.Deg2Rad;
        /// <summary>The body bone whose rest pose a cloth bone shares, and which it follows when nobody is near.</summary>
        public static int Like(int cloth) => cloth < Flaps ? Chest : cloth < Flaps + Panels / 2 ? LeftThigh : RightThigh;

        struct Piece
        {
            public Transform Bone;
            public Vector3 Pivot, Rest; // in the hips' (or the chest's) space
            public Quaternion Turn;
            public Vector3 Out, Hang;
            public float Lean, Length;
            public Vector2 Room; // how near each thigh lies under it
            public Spring Fore, Side;
            public float Bound;
        }

        readonly Piece[] _pieces = new Piece[Flaps + Panels];
        readonly Transform[] _thigh = new Transform[2], _shin = new Transform[2], _foot = new Transform[2];
        SkinnedMeshRenderer _cloth, _fleece;
        Transform _body, _hips, _chest;
        Transform[] _plain, _hung;
        Spring _easeX, _easeY, _easeZ, _swirl;
        readonly Spring[] _jolt = new Spring[Flaps * 2];
        readonly Vector3[] _rim = new Vector3[Flaps], _rimWas = new Vector3[Flaps];
        WeaponSwing _gear;
        Vector3 _was;
        float _faced, _seed, _unseen;
        bool _fresh = true, _under;

        internal bool Hanging { get; private set; }
        /// <summary>How far a panel stands out from hanging straight, in degrees, and the least its legs allow.</summary>
        internal float Lean(int panel) => _pieces[Flaps + panel].Fore.X;
        internal float Least(int panel) => _pieces[Flaps + panel].Bound;
        internal float Lift(int flap) => _pieces[flap].Fore.X;

        /// <summary>Gives a body the bones its mesh asks for. Under a coat the skirt stays with the legs.</summary>
        internal static void Hang(Animator rig, SkinnedMeshRenderer body, bool under)
        {
            var mesh = body.sharedMesh;
            var bones = body.bones;
            if (mesh.bindposeCount != Body + Flaps + Panels || bones.Length != Body) return;
            var k = rig.gameObject.AddComponent<Kirtle>();
            k._cloth = body;
            k._under = under;
            k._body = rig.transform;
            k._hips = bones[Hips];
            k._chest = bones[Chest];
            k._plain = new Transform[mesh.bindposeCount];
            k._hung = new Transform[mesh.bindposeCount];
            bones.CopyTo(k._plain, 0);
            bones.CopyTo(k._hung, 0);
            for (int i = 0; i < 2; i++)
            {
                k._thigh[i] = bones[i == 0 ? LeftThigh : RightThigh];
                k._shin[i] = bones[i == 0 ? LeftThigh + 1 : RightThigh + 1];
                k._foot[i] = bones[i == 0 ? LeftThigh + 2 : RightThigh + 2];
            }
            var bind = mesh.bindposes;
            for (int i = 0; i < k._pieces.Length; i++)
            {
                int like = Like(i), root = i < Flaps ? Chest : Hips;
                var parent = bones[root];
                var into = bind[root]; // from the mesh's space to the parent's
                var rest = into * bind[like].inverse;
                Vector3 pivot, end, side;
                if (i < Flaps)
                {
                    float x = i == 0 ? -.13f : .13f;
                    pivot = new Vector3(x, .16f, 1.42f);
                    end = new Vector3(x, .19f, 1.18f);
                    side = Vector3.up;
                }
                else
                {
                    float at = Bearing(i - Flaps);
                    Vector2 top = Ring(at, .215f, .165f), low = Ring(at, .25f, .19f);
                    pivot = new Vector3(top.x, top.y, Belt);
                    end = new Vector3(low.x, low.y, HemHeight);
                    side = new Vector3(Mathf.Sin(at), -Mathf.Cos(at), 0);
                }
                ref var p = ref k._pieces[i];
                p.Pivot = into.MultiplyPoint3x4(pivot * .01f); // the mesh is made at a hundredth
                p.Rest = rest.GetPosition();
                p.Turn = rest.rotation;
                p.Out = into.MultiplyVector(side).normalized;
                p.Hang = into.MultiplyVector(end - pivot).normalized;
                p.Lean = Mathf.Atan2(Vector3.Dot(end - pivot, side), pivot.z - end.z) * Mathf.Rad2Deg;
                p.Length = (end - pivot).magnitude;
                var bone = new GameObject((i < Flaps ? "Mantle " : "Skirt ") + i).transform;
                bone.SetParent(parent, false);
                bone.localPosition = p.Rest;
                bone.localRotation = p.Turn;
                bone.localScale = rest.lossyScale;
                p.Bone = bone;
                k._plain[Body + i] = bones[like];
                k._hung[Body + i] = under && i >= Flaps ? bones[like] : bone;
                if (i < Flaps) k._rim[i] = into.MultiplyPoint3x4(end * .01f);
            }
            // The room under each panel at rest, from the same sum that lifts it later.
            for (int i = Flaps; i < k._pieces.Length; i++)
                for (int leg = 0; leg < 2; leg++)
                {
                    ref var p = ref k._pieces[i];
                    var bearing = Bearing(i - Flaps);
                    var top = Ring(bearing, .215f, .165f);
                    var joint = bind[leg == 0 ? LeftThigh : RightThigh].inverse.GetPosition() * 100;
                    var knee = bind[(leg == 0 ? LeftThigh : RightThigh) + 1].inverse.GetPosition() * 100 - joint;
                    var side = new Vector3(Mathf.Sin(bearing), -Mathf.Cos(bearing), 0);
                    float phi = Mathf.Atan2(Vector3.Dot(knee, side), -knee.z);
                    var from = new Vector3(top.x, top.y, Belt) - joint;
                    float clear = Vector3.Dot(from, side) * Mathf.Cos(phi) + from.z * Mathf.Sin(phi);
                    float length = new Vector2(Belt - HemHeight, .035f).magnitude;
                    float hem = clear + length * Mathf.Sin(p.Lean * Mathf.Deg2Rad - phi);
                    p.Room[leg] = Mathf.Min(.1f, hem);
                }
            body.bones = k._plain;
            k._seed = Mathf.Repeat(k._body.position.x * 3.7f + k._body.position.z * 5.3f, 20);
        }

        internal void Fleece(SkinnedMeshRenderer fur) => _fleece = fur;

        /// <summary>The least lean, in degrees, at which cloth of this length clears a leg leaning phi radians.</summary>
        internal static float Clear(float phi, float ahead, float above, float room, float length)
        {
            float clear = ahead * Mathf.Cos(phi) + above * Mathf.Sin(phi);
            return (phi + Mathf.Asin(Mathf.Clamp((room - clear) / length, -1, 1))) * Mathf.Rad2Deg;
        }

        static float Ease(float t) { t = Mathf.Clamp01(t); return t * t * (3 - 2 * t); }

        void LateUpdate()
        {
            if (_plain == null) { Destroy(this); return; } // a copy of someone already dressed: its own pose hangs a new one
            float dt = Mathf.Min(Time.deltaTime, .05f);
            _unseen = _cloth && !Voices.Unseen(_cloth) ? 0 : _unseen + dt;
            bool on = (Voices.Eye - _body.position).sqrMagnitude < (Hanging ? Far * Far : Near * Near) && _unseen < .5f;
            if (on != Hanging)
            {
                Hanging = on;
                if (_cloth) _cloth.bones = on ? _hung : _plain;
                if (_fleece) _fleece.bones = on ? _hung : _plain;
                _fresh = true;
                _gear = GetComponentInParent<WeaponSwing>();
            }
            if (on) Settle(dt);
        }

        void Settle(float dt)
        {
            float unit = Mathf.Max(.01f, _body.lossyScale.y);
            var turn = Quaternion.Euler(0, _body.eulerAngles.y, 0);
            var back = Quaternion.Inverse(turn);
            var at = _hips.position;
            var travel = back * (at - _was) / unit;
            float faced = _body.eulerAngles.y, spin = Mathf.DeltaAngle(_faced, faced);
            _was = at;
            _faced = faced;
            if (travel.sqrMagnitude > .8f || Mathf.Abs(spin) > 60) _fresh = true;
            if (_fresh || dt <= 0) { travel = default; spin = 0; }
            var speed = dt > 0 ? travel / dt : Vector3.zero;
            if (_fresh) _easeX = _easeY = _easeZ = _swirl = default;
            float lagX = _easeX.To(speed.x, 6, dt), lagY = _easeY.To(speed.y, 8, dt), lagZ = _easeZ.To(speed.z, 6, dt);
            var start = new Vector3(Mathf.Clamp(speed.x - lagX, -2.5f, 2.5f), Mathf.Clamp(speed.y - lagY, -2, 2), Mathf.Clamp(speed.z - lagZ, -2.5f, 2.5f));
            float swirl = _swirl.To(dt > 0 ? Mathf.Clamp(Mathf.Abs(spin) / dt * .035f, 0, 11) : 0, 6, dt);
            float time = Time.time + _seed, gust = .5f + .5f * Mathf.Sin(time * .43f) * Mathf.Sin(time * 1.7f);
            Mantle(dt, unit);
            if (_under) { _fresh = false; return; }

            // Lying down or seated the cloth rests on the legs themselves.
            var stand = _hips.rotation;
            float tilt = Vector3.Angle(stand * (_pieces[Flaps].Hang + _pieces[Flaps + 4].Hang + _pieces[Flaps + 3].Hang + _pieces[Flaps + 7].Hang), Vector3.down);
            float level = Mathf.Min(Vector3.Angle(_shin[0].position - _thigh[0].position, Vector3.down), Vector3.Angle(_shin[1].position - _thigh[1].position, Vector3.down));
            float sat = Mathf.Max(Ease((level - 50) / 20), Ease((tilt - 48) / 22));
            // On one knee too: a thigh raised, the other shin along the ground, and not in the middle of a stride.
            float still = 1 - Ease((new Vector2(lagX, lagZ).magnitude - .4f) / .8f);
            for (int leg = 0; leg < 2; leg++)
                sat = Mathf.Max(sat, still * Ease((Vector3.Angle(_shin[leg].position - _thigh[leg].position, Vector3.down) - 35) / 20) * Ease((Vector3.Angle(_foot[1 - leg].position - _shin[1 - leg].position, Vector3.down) - 50) / 15));

            // What the air and the start or stop do to all of it, as a lean across and ahead.
            var push = turn * new Vector3(-3.6f * start.x - 1.5f * lagX, 0, -3.6f * start.z - 1.9f * lagZ) + new Vector3(1.1f, 0, .8f) * gust;
            float flare = swirl - 5 * start.y;
            for (int i = Flaps; i < _pieces.Length; i++)
            {
                ref var p = ref _pieces[i];
                var out_ = stand * p.Out;
                out_.y = 0;
                out_ = out_.normalized;
                var along = new Vector3(-out_.z, 0, out_.x);
                var pivot = _hips.TransformPoint(p.Pivot);
                float bound = -70;
                for (int leg = 0; leg < 2; leg++)
                {
                    var joint = _thigh[leg].position;
                    var bone = _shin[leg].position - joint;
                    float toward = Vector3.Dot(bone, out_);
                    var from = pivot - joint;
                    float need = Clear(Mathf.Atan2(toward, Mathf.Max(-bone.y, -.2f * unit)), Vector3.Dot(from, out_), from.y, p.Room[leg] * unit, p.Length * unit);
                    // The further aside of the leg a panel hangs, the less the leg lifts it.
                    float over = 1 - .94f * Ease((Mathf.Abs(Vector3.Dot(from, along)) / unit - .07f) / .18f);
                    // Nor does a leg that points past it.
                    over *= Ease(1.6f * Mathf.Sqrt(toward * toward + bone.y * bone.y) / bone.magnitude - .3f);
                    bound = Mathf.Max(bound, need > p.Lean ? Mathf.Lerp(p.Lean, need, over) : need);
                }
                p.Bound = Mathf.Min(bound, 105);
            }
            for (int i = 0; i < Panels; i++)
            {
                ref var p = ref _pieces[Flaps + i];
                // Cloth lifted beside it takes it along, but not across the slit.
                float beside = -70;
                if (i != 3) beside = _pieces[Flaps + (i + 1) % Panels].Bound;
                if (i != 4) beside = Mathf.Max(beside, _pieces[Flaps + (i + Panels - 1) % Panels].Bound);
                float least = Mathf.Max(p.Bound, p.Lean + .3f * (beside - p.Lean));
                var out_ = stand * p.Out;
                out_.y = 0;
                out_ = out_.normalized;
                var along = new Vector3(-out_.z, 0, out_.x);
                float flutter = Mathf.Sin(time * 5.1f + i * 1.9f) * gust * .8f;
                float fore = p.Lean + Vector3.Dot(push, out_) + flare + flutter, side = Vector3.Dot(push, along);
                if (_fresh) { p.Fore = new Spring { X = Mathf.Max(fore, least) }; p.Side = new Spring { X = side }; }
                float before = p.Fore.X;
                p.Fore.To(fore, 11, dt, .36f);
                if (p.Fore.X < least)
                {
                    // Thrown up by the leg it runs on a little.
                    float thrown = dt > 0 ? (least - before) / dt : 0;
                    p.Fore = new Spring { X = least, V = Mathf.Clamp(thrown * .45f, 0, 160) };
                }
                p.Fore.X = Mathf.Min(p.Fore.X, Mathf.Max(least, p.Lean) + 34);
                p.Side.To(side, 10, dt, .36f);
                p.Side.X = Mathf.Clamp(p.Side.X, -24, 24);

                float lean = p.Fore.X * Mathf.Deg2Rad;
                var hang = (out_ * Mathf.Sin(lean) + Vector3.down * Mathf.Cos(lean) + along * Mathf.Tan(p.Side.X * Mathf.Deg2Rad)).normalized;
                var pivot = _hips.TransformPoint(p.Pivot);
                if (_gear) hang = Pressed(hang, pivot, p.Length * unit, at, unit);
                var delta = Quaternion.FromToRotation(stand * p.Hang, hang);
                var place = pivot + delta * (_hips.TransformPoint(p.Rest) - pivot);
                var rotation = delta * stand * p.Turn;
                if (sat > 0)
                {
                    var leg = _hung[Like(Flaps + i)];
                    place = Vector3.Lerp(place, leg.position, sat);
                    rotation = Quaternion.Slerp(rotation, leg.rotation, sat);
                }
                p.Bone.SetPositionAndRotation(place, rotation);
            }
            _fresh = false;
        }

        /// <summary>A shield or a blade beside him keeps the cloth on its near side. The folds stand 3 cm outside the line a panel turns on.</summary>
        Vector3 Pressed(Vector3 hang, Vector3 pivot, float length, Vector3 hips, float unit)
        {
            var shield = _gear.Shield;
            if (shield && shield.gameObject.activeInHierarchy)
                hang = Press(hang, pivot, length, shield.position, shield.up, hips, .33f * unit, .055f * unit);
            var blade = _gear.Blade ? _gear.Blade.transform : null;
            if (blade && blade.gameObject.activeInHierarchy)
            {
                var axis = blade.forward;
                float half = blade.lossyScale.z * .5f;
                var near = blade.position + axis * Mathf.Clamp(Vector3.Dot(pivot + hang * length * .6f - blade.position, axis), -half, half);
                hang = Press(hang, pivot, length, near, Vector3.ProjectOnPlane(hips - near, axis).normalized, hips, .1f * unit, .07f * unit);
            }
            return hang;
        }

        /// <summary>Turns a panel so that it lies this far to the hips' side of a flat thing, where it hangs within its reach.</summary>
        internal static Vector3 Press(Vector3 hang, Vector3 pivot, float length, Vector3 at, Vector3 normal, Vector3 hips, float reach, float gap)
        {
            if (Vector3.Dot(hips - at, normal) < 0) normal = -normal;
            for (int step = 1; step <= 3; step++)
            {
                float down = length * step / 3;
                var from = pivot + hang * down - at;
                float off = Vector3.Dot(from, normal), aside = (from - normal * off).magnitude;
                // Deep behind it, or past its edge, the two do not meet.
                float push = (gap - off) * Ease((reach * 1.3f - aside) / (reach * .3f)) * Ease((off + gap * 4) / gap);
                if (push > 0) hang = (hang * down + normal * push).normalized;
            }
            return hang;
        }

        void Mantle(float dt, float unit)
        {
            var stand = _chest.rotation;
            for (int i = 0; i < Flaps; i++)
            {
                ref var p = ref _pieces[i];
                var rim = _chest.TransformPoint(_rim[i]);
                var speed = _fresh || dt <= 0 ? Vector3.zero : (rim - _rimWas[i]) / (dt * unit);
                _rimWas[i] = rim;
                var out_ = stand * p.Out;
                float astern = Vector3.Dot(speed, out_), rise = speed.y;
                ref var a = ref _jolt[i * 2];
                ref var b = ref _jolt[i * 2 + 1];
                if (_fresh) a = b = default;
                astern = Mathf.Clamp(astern - a.To(astern, 7, dt), -3, 3);
                rise = Mathf.Clamp(rise - b.To(rise, 8, dt), -2.5f, 2.5f);
                float fore = -3.4f * astern - 9 * rise;
                if (_fresh) p.Fore = p.Side = default;
                // It lies on his back: it can only come off it.
                if (p.Fore.To(fore, 12, dt, .34f) < 0) p.Fore = new Spring { V = -.2f * Mathf.Min(0, p.Fore.V) };
                p.Fore.X = Mathf.Min(p.Fore.X, 17);
                var delta = Quaternion.AngleAxis(p.Fore.X, Vector3.Cross(stand * p.Hang, out_));
                var pivot = _chest.TransformPoint(p.Pivot);
                p.Bone.SetPositionAndRotation(pivot + delta * (_chest.TransformPoint(p.Rest) - pivot), delta * stand * p.Turn);
            }
        }
    }
}
