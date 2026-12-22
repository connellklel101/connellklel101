using UnityEngine;

namespace Wolf.Player
{
    // Weight, gait, planted boots, arms, conversation and falls. LateUpdate in UlfrPose.cs puts them together.
    public sealed partial class UlfrPose
    {
        const float Sole = .121f, ToeAhead = .13f, ToeHigh = .051f, HeelBehind = .06f;
        static readonly RaycastHit[] Ground = new RaycastHit[8];

        /// <summary>One boot. Places are in the deck's space while planted, and in the body's own while it swings.</summary>
        struct Foot
        {
            public Vector3 At, Normal, From, Local;
            public float Yaw, FromYaw, LocalYaw, Pitch, FromPitch, Lift, FromLift, U, Start, Land;
            public bool Swing;
        }

        readonly Foot[] _feet = new Foot[2];
        Transform _deck, _neck, _owner;
        readonly Transform[] _toes = new Transform[2], _collar = new Transform[2];
        readonly Quaternion[] _toeRest = new Quaternion[2], _collarRest = new Quaternion[2];
        Quaternion _hipRest, _neckRest, _spineFlat;
        bool _placed, _moving, _near, _upright3;
        float _heading, _turnRate, _unit = 1, _air01, _cadence, _seed;
        Vector3 _planeAt;
        Quaternion _planeTurn;
        Vector3 _velocity;

        Spring _pace, _slowX, _slowZ, _bank, _hipTurn, _level, _landing, _weight, _lookX, _lookY, _reel, _down, _rest01, _breathRate;
        Spring _give, _shockX, _shockZ, _strikeTurn, _strikeHips, _lungeSpring, _nodSpring, _ready;
        float _breathPhase, _nextShift, _side = 1, _lead = 1, _nextLook, _lookToX, _lookToY, _fallSpeed, _still;
        Vector3 _push = Vector3.back;

        float Chance => (float)_blinks.NextDouble();

        void Skeleton(Animator a)
        {
            _neck = a.GetBoneTransform(HumanBodyBones.Neck);
            if (_neck) _neckRest = _neck.localRotation;
            for (int i = 0; i < 2; i++)
            {
                _toes[i] = a.GetBoneTransform(i == 0 ? HumanBodyBones.LeftToes : HumanBodyBones.RightToes);
                _collar[i] = a.GetBoneTransform(i == 0 ? HumanBodyBones.LeftShoulder : HumanBodyBones.RightShoulder);
                if (_toes[i]) _toeRest[i] = _toes[i].localRotation;
                if (_collar[i]) _collarRest[i] = _collar[i].localRotation;
            }
            _hipRest = _hips.localRotation;
            _spineFlat = Quaternion.Inverse(transform.rotation) * _spine.rotation;
            FindDeck();
            // The same person in the same place always moves the same way; two raiders side by side do not.
            uint seed = unchecked((uint)(Mathf.RoundToInt(transform.position.x * 7) * 73856093 ^ Mathf.RoundToInt(transform.position.z * 7) * 19349663));
            foreach (char c in _owner.name) seed = unchecked(seed * 31 + c);
            _seed = seed % 997 / 997f;
            _side = _weight.X = seed % 2 == 0 ? 1 : -1;
            _lead = seed / 2 % 2 == 0 ? 1 : -1;
            _nextShift = 2 + 6 * _seed;
            _nextLook = 1 + 4 * _seed;
            _breathPhase = 6 * _seed;
        }

        void OnTransformParentChanged() => FindDeck();

        void FindDeck()
        {
            var body = GetComponentInParent<Wolf.Combat.Combatant>(true);
            _capsule = body ? body.GetComponent<CharacterController>() : null;
            _owner = body ? body.transform : transform.parent ? transform.parent : transform;
            // Boots stay on the boards of a moving ship.
            _deck = null;
            for (var p = _owner ? _owner.parent : null; p; p = p.parent)
                if (p.name.IndexOf("ship", System.StringComparison.OrdinalIgnoreCase) >= 0) { _deck = p; break; }
            _placed = false;
        }

        /// <summary>Every bone the pose turns goes back to its rest, so a staged pose starts clean.</summary>
        void Neutral()
        {
            _hips.localPosition = _rest;
            _hips.localRotation = _hipRest;
            _spine.localRotation = _upright;
            if (_neck) _neck.localRotation = _neckRest;
            _head.localRotation = _look;
            for (int i = 0; i < 2; i++)
            {
                if (_toes[i]) _toes[i].localRotation = _toeRest[i];
                if (_collar[i]) _collar[i].localRotation = _collarRest[i];
            }
        }

        static float Ease(float t) { t = Mathf.Clamp01(t); return t * t * (3 - 2 * t); }
        static float Lerp3(float walk, float jog, float sprint, float v) =>
            v < 3.5f ? Mathf.Lerp(walk, jog, Ease((v - 1.5f) / 2)) : Mathf.Lerp(jog, sprint, Ease((v - 3.5f) / 2.5f));

        // ---- Boots ----

        Vector3 World(Vector3 local) => _planeAt + _planeTurn * (local * _unit);
        Vector3 Local(Vector3 world) => Quaternion.Inverse(_planeTurn) * (world - _planeAt) / _unit;
        Vector3 FromDeck(Vector3 p) => _deck ? _deck.TransformPoint(p) : p;
        Vector3 ToDeck(Vector3 p) => _deck ? _deck.InverseTransformPoint(p) : p;

        /// <summary>The ground under a boot, as a height over the body's own plane.</summary>
        float Feel(Vector3 local, out Vector3 normal)
        {
            normal = Vector3.up;
            if (!_near || _deck) return 0;
            float under = Ray(World(new Vector3(local.x, 0, local.z)), out var slope);
            if (under < -9) return 0;
            // People without a capsule stand where the level put them: only the difference counts.
            if (!_capsule)
            {
                float centre = Ray(_planeAt, out _);
                if (centre < -9) return 0;
                under -= centre;
            }
            if (Mathf.Abs(under) > .4f * _unit) return 0;
            normal = slope;
            return under / _unit;
        }

        CharacterController _capsule;
        Spring _gap;
        Vector3 _feltAt = Vector3.positiveInfinity;
        float _felt, _feltFor;

        /// <summary>A capsule rides its skin's width over the floor: the body goes down to the floor itself.</summary>
        float Footing(float dt)
        {
            if (!_capsule) return 0;
            float to = 0;
            if (_near && !_deck && _capsule.enabled && (!_motor || _motor.Grounded))
            {
                // Standing still, the floor is only felt again now and then: something may have moved under him.
                if ((_feltFor -= dt) <= 0 || !((_planeAt - _feltAt).sqrMagnitude < .0001f))
                {
                    _felt = Ray(_planeAt, out _);
                    _feltAt = _planeAt;
                    _feltFor = .25f;
                }
                to = _felt;
                if (to < -.22f || to > .1f) to = _gap.X;
            }
            return _placed ? _gap.To(to, 16, dt) : _gap.X = to;
        }

        float Ray(Vector3 at, out Vector3 normal)
        {
            normal = Vector3.up;
            float best = -10;
            int n = Physics.RaycastNonAlloc(at + Vector3.up * .5f, Vector3.down, Ground, 1.05f, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var hit = Ground[i];
                float rise = .5f - hit.distance;
                if (rise <= best || hit.normal.y < .55f || hit.distance <= 0 || hit.collider is CharacterController || hit.rigidbody) continue;
                if (hit.transform.IsChildOf(_owner)) continue;
                best = rise;
                normal = hit.normal;
            }
            return best;
        }

        void Raise(ref Foot f, float start, Vector3 land)
        {
            if (!f.Swing) f.Local = Local(FromDeck(f.At));
            f.Swing = true;
            f.Start = Mathf.Min(start, .8f);
            f.U = f.Start;
            f.From = f.Local;
            f.FromYaw = f.LocalYaw;
            f.FromPitch = f.Pitch;
            f.FromLift = f.Lift;
            f.Land = Feel(land, out f.Normal) * _unit + _planeAt.y;
        }

        void Plant(ref Foot f, Vector3 local, float yaw)
        {
            local.y = Feel(local, out f.Normal);
            f.Swing = false;
            f.Lift = 0;
            f.Local = local;
            f.LocalYaw = yaw;
            f.At = ToDeck(World(local));
            f.Yaw = _heading + yaw;
        }

        float Heading()
        {
            var f = _deck ? _deck.InverseTransformDirection(transform.forward) : transform.forward;
            return Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg;
        }

        /// <summary>Where a boot rests: side by side, one leading in a fighting stance, staggered in a crouch.</summary>
        Vector3 Home(int i, float low, out float yaw)
        {
            float side = i * 2 - 1, ready = _ready.X;
            var at = new Vector3(side * .125f, 0, .035f * side * _lead);
            yaw = side * (side == _lead ? 4 : -4);
            at = Vector3.Lerp(at, new Vector3(side * .17f, 0, -.115f * side), ready);
            yaw = Mathf.Lerp(yaw, side > 0 ? 18 : -4, ready);
            if (_stepTo > 0) at.z += (side < 0 ? .24f : -.05f) * _stepTo;
            if (_brace > 0) at.z += side * .06f * _brace;
            at = Vector3.Lerp(at, new Vector3(side * .16f, 0, -.16f * side), low);
            yaw = Mathf.Lerp(yaw, side * 6, low);
            if (_reel.X > .3f) at += _push * (i == 0 ? .1f : .26f);
            return at;
        }

        void Feet(Vector3 step, float speed, float dt, float low)
        {
            // A long skirt is walked in small quick steps, and jogged in long before it is run in.
            float free = speed / _unit, pace = free * (1 - .34f * _skirts), run = Mathf.Clamp01((pace - 1.7f) / 1.8f), back = Mathf.Max(0, -_direction.z);
            float across = Mathf.Abs(_direction.x);
            // The pelvis turns toward the way he is going, so sidesteps are half strides.
            float bearing = Mathf.Atan2(_direction.x, _direction.z) * Mathf.Rad2Deg;
            if (Mathf.Abs(bearing) > 100) bearing -= 180 * Mathf.Sign(bearing);
            bool was = _moving;
            _moving = pace > (was ? .14f : .3f);
            _hipTurn.To(_moving ? Mathf.Clamp(bearing * .55f, -48, 48) : 0, 11, dt);

            float length = .55f + .58f * pace - .05f * Mathf.Pow(Mathf.Max(0, pace - 3), 2);
            length = Mathf.Lerp(length, .46f + .52f * pace, low) * (1 - .4f * across - .16f * back); // legs open less sideways than they swing
            float duty = Mathf.Lerp(Lerp3(.62f, .37f, .27f, pace), .66f, low), air = 1 - duty;
            // Neither leg reaches further than it is long.
            length = Mathf.Min(length, 1.12f * _leftLeg.Length / _unit / duty);
            float ahead = duty * length * Mathf.Lerp(.5f, .4f, run), turn = _hipTurn.X;
            var along = _direction;
            along.y = 0;
            along = along.sqrMagnitude > .01f ? along.normalized : Vector3.forward;
            _cadence = air;

            if (_moving && !was)
            {
                // Lead with the boot that is already behind or already moving.
                int first = _feet[0].Swing ? 0 : _feet[1].Swing ? 1 :
                    Vector3.Dot(_feet[0].Local, along) < Vector3.Dot(_feet[1].Local, along) - .02f ? 0 : 1;
                float z = Vector3.Dot(_feet[1 - first].Local, along);
                float c = _feet[first].Swing ? _feet[first].U * air : Mathf.Clamp((ahead - z) / length + air - .5f, 0, air * .6f);
                _phase = Mathf.Repeat(c + (first == 0 ? .5f : 0), 1) * 2 * Mathf.PI;
            }
            if (_moving) _phase = Mathf.Repeat(_phase + Mathf.Min(.45f, step.magnitude / (length * _unit)) * 2 * Mathf.PI, 2 * Mathf.PI);

            float still = Mathf.Abs(_turnRate) > 120 || _ready.X > .5f || _reel.X > .2f ? .17f : .3f;
            for (int i = 0; i < 2; i++)
            {
                ref var f = ref _feet[i];
                float side = i * 2 - 1;
                Vector3 land;
                float landYaw, height, strike;
                float c = Mathf.Repeat(_phase / (2 * Mathf.PI) + (i == 0 ? .5f : 0), 1);
                if (_moving)
                {
                    float width = Mathf.Lerp(.095f, .07f, run) + .06f * across + .035f * low + .03f * _ready.X;
                    land = along * ahead + Quaternion.Euler(0, turn, 0) * new Vector3(side * width, 0, 0);
                    landYaw = turn - side * 6;
                    bool swing = c < air;
                    if (!f.Swing && swing) Raise(ref f, c / air, land + along * (_velocity.magnitude * (air - c) * length / Mathf.Max(.3f, free) / _unit));
                    else if (f.Swing && !swing) { Plant(ref f, land, landYaw); Trod(); }
                    if (f.Swing) f.U = c / air;
                    height = Mathf.Lerp(Lerp3(.05f, .15f, .27f, pace), .075f, low);
                    strike = Mathf.Lerp(Lerp3(-17, -9, -4, pace), 8, low) * (1 - 2 * back) * (1 - .7f * across);
                }
                else
                {
                    land = Home(i, low, out landYaw);
                    if (!f.Swing)
                    {
                        var gap = new Vector2(land.x - f.Local.x, land.z - f.Local.z).magnitude;
                        float error = Mathf.Max(gap / .055f, Mathf.Abs(Mathf.DeltaAngle(landYaw, f.LocalYaw)) / 16);
                        ref var other = ref _feet[1 - i];
                        if (error > 1 && (!other.Swing || other.U > .72f)) Raise(ref f, 0, land);
                    }
                    else if ((f.U += dt / still) >= 1) Plant(ref f, land, landYaw);
                    height = .035f + .09f * Mathf.Min(.5f, (land - f.From).magnitude);
                    strike = -5;
                }

                if (f.Swing)
                {
                    float w = Mathf.Clamp01((f.U - f.Start) / (1 - f.Start)), glide = Ease(w), arc = Mathf.Sin(Mathf.PI * Mathf.Pow(w, .8f));
                    float ground = (f.Land - _planeAt.y) / _unit;
                    if (_deck || !_near) ground = 0;
                    float rise = ground > f.From.y ? Ease(w * 1.7f) : Ease((w - .25f) / .75f);
                    f.Local = Vector3.Lerp(f.From, land, glide);
                    if (_moving) // leaves the ground at the ground's speed, and reaches past the landing before it comes down
                        f.Local -= along * (Mathf.Min(1, air * length) * w * (1 - w) * (1 - w) - .9f * run * w * w * (1 - w));
                    f.Local.y = Mathf.Lerp(f.From.y, ground, rise);
                    f.LocalYaw = Mathf.LerpAngle(f.FromYaw, landYaw, glide);
                    f.Lift = f.FromLift * (1 - glide) + (height + .4f * Mathf.Abs(ground - f.From.y)) * arc;
                    f.Pitch = Mathf.Lerp(f.FromPitch, strike, Ease(w * 1.15f)) + 34 * run * arc * (1 - w) * Mathf.Max(0, along.z);
                }
                else
                {
                    f.Local = Local(FromDeck(f.At));
                    f.LocalYaw = Mathf.DeltaAngle(_heading, f.Yaw);
                    f.Lift = 0;
                    float want = Mathf.Lerp(0, side > 0 ? 24 : 0, low), limit = .34f;
                    var ideal = _moving ? Vector3.zero : Home(i, low, out _);
                    if (_moving)
                    {
                        float s = (c - air) / duty;
                        ideal = land - along * (s * duty * length);
                        float roll = Lerp3(36, 46, 56, pace), from = Mathf.Lerp(.55f, .38f, run);
                        want = strike * (1 - Ease(s / .2f)) + Mathf.Lerp(roll, 30, low) * Mathf.Pow(Mathf.Clamp01((s - from) / (1 - from)), 1.5f) *
                            (Mathf.Max(0, along.z) + .25f * across);
                        f.Pitch = want;
                        limit = .15f;
                    }
                    else f.Pitch = Mathf.Lerp(f.Pitch, want, 1 - Mathf.Exp(-13 * dt));
                    var off = f.Local - ideal;
                    off.y = 0;
                    if (off.magnitude > limit) // a dragged boot: only when the body leaves faster than a step can follow
                    {
                        var kept = ideal + off.normalized * limit;
                        kept.y = f.Local.y;
                        f.Local = kept;
                        f.At = ToDeck(World(kept));
                    }
                    if (Mathf.Abs(f.LocalYaw - turn) > 52)
                    {
                        f.LocalYaw = turn + 52 * Mathf.Sign(f.LocalYaw - turn);
                        f.Yaw = _heading + f.LocalYaw;
                    }
                }
            }
        }

        /// <summary>How fast a follower goes with this much ground to make up: it eases in and out, never on and off.</summary>
        internal static float CatchUp(float behind, float most) => Mathf.Clamp(1.9f * behind, 0, most);

        void Trod()
        {
            if (!Companion && _motor && _motor.Grounded && _move && !_move.Locked && !_move.CombatLocked) Footfall();
        }

        /// <summary>Both boots straight home: a teleport, a new deck, lying down.</summary>
        void PlantHome(float low)
        {
            for (int i = 0; i < 2; i++)
            {
                var home = Home(i, low, out float yaw);
                Plant(ref _feet[i], home, yaw);
                _feet[i].Pitch = 0;
            }
        }

        /// <summary>The ball stays down as the heel lifts, and the heel as the toes do.</summary>
        static Vector3 Ankle(float pitch)
        {
            float a = pitch * Mathf.Deg2Rad, sin = Mathf.Sin(a), cos = Mathf.Cos(a);
            float along = pitch > 0 ? ToeAhead : -HeelBehind, high = pitch > 0 ? ToeHigh : 0;
            return new Vector3(0, high + along * sin + (Sole - high) * cos, along - along * cos + (Sole - high) * sin);
        }

        /// <summary>Solves one leg to its boot, rolling over the heel or the ball.</summary>
        void Step(Limb leg, int side)
        {
            int i = side < 0 ? 0 : 1;
            ref var f = ref _feet[i];
            var turn = Quaternion.Euler(0, f.LocalYaw, 0);
            float fall = Mathf.Clamp01(_down.X), pitch = f.Pitch * (1 - fall) + (side > 0 ? -16 * _extend : 0);
            var at = f.Local + turn * Ankle(pitch) + Vector3.up * f.Lift;
            if (side > 0 && _kick > 0) at = Vector3.Lerp(at, new Vector3(.19f, .49f, .29f), _kick) + new Vector3(0, .22f, .48f) * _extend;
            if (_air01 > 0) at = Vector3.Lerp(at, new Vector3(side * .13f, .15f, side * .1f), _air01);
            if (fall > 0) at = Vector3.Lerp(at, side > 0 ? new Vector3(.17f, .1f, .47f) : new Vector3(-.15f, .13f, .24f), fall);
            if (_limp > 0) at = Vector3.Lerp(at, _prone ? new Vector3(side * .16f, .12f, -.05f - .45f * _kneel)
                : new Vector3(side * .2f, side > 0 ? .19f : .13f, side > 0 ? .05f : -.03f), _prone ? _limp : _over);
            var slope = _upright3 && f.Normal.y > .5f ? Quaternion.FromToRotation(Vector3.up, f.Normal) : Quaternion.identity;
            var facing = _planeTurn * turn;
            leg.Reach(World(at), _planeTurn * (Quaternion.Euler(0, f.LocalYaw * .55f + side * 9, 0) * new Vector3(0, fall, 1 - .6f * fall)), true);
            leg.TurnFoot(Quaternion.Slerp(Quaternion.identity, slope, 1 - Mathf.Clamp01(f.Lift * 8)) * facing *
                Quaternion.Euler(pitch * (1 - _kick) + 26 * _air01 + (_prone ? 66 * _limp : 24 * _over) - (side > 0 ? 58 : 12) * fall, 0, 0));
            if (_toes[i])
            {
                _toes[i].localRotation = _toeRest[i];
                if (pitch > 0 && _kick <= 0) _toes[i].Rotate(facing * Vector3.right, -Mathf.Min(48, pitch) * (1 - .6f * Mathf.Clamp01(f.Lift * 9)), Space.World);
            }
        }

        /// <summary>Lowers the pelvis until both legs reach, so a step down never stretches a knee straight.</summary>
        float _sunk;

        float Settle()
        {
            float lower = 0;
            for (int i = 0; i < 2; i++)
            {
                ref var f = ref _feet[i];
                float side = i * 2 - 1, load = f.Swing ? Ease((f.U - .6f) / .4f) : 1;
                if (load <= 0) continue;
                var ankle = f.Local + Quaternion.Euler(0, f.LocalYaw, 0) * Ankle(f.Pitch);
                var leg = side < 0 ? _leftLeg : _rightLeg;
                var gap = Local(leg.Root) - ankle;
                float reach = leg.Length / _unit * .992f, flat = gap.x * gap.x + gap.z * gap.z;
                lower = Mathf.Max(lower, load * (gap.y - Mathf.Sqrt(Mathf.Max(.01f, reach * reach - flat))));
            }
            // Quickly down as far as the leg asks, and slower up once the boot has left the ground.
            lower = Mathf.Min(lower, .2f);
            return _sunk = Mathf.Lerp(_sunk, lower, 1 - Mathf.Exp(-(lower > _sunk ? 17 : 11) * _dt));
        }

        // ---- Arms ----

        /// <summary>Hangs an arm from its shoulder by joint angles.</summary>
        void Swing(Limb arm, in ArmPose p, float chest)
        {
            float side = arm.Side, d = Mathf.Deg2Rad;
            var frame = transform.rotation * Quaternion.Euler(0, chest, 0);
            Vector3 Along(float forward, float outward)
            {
                float c = Mathf.Cos(outward * d);
                return frame * new Vector3(side * Mathf.Sin(outward * d), -c * Mathf.Cos(forward * d), c * Mathf.Sin(forward * d));
            }
            var upper = Along(p.Swing, p.Abduct);
            float flex = Mathf.Max(7, p.Flex);
            var fore = Along(p.Swing + flex, p.Abduct - p.Inward);
            arm.Reach(arm.Root + upper * arm.Upper + fore * arm.Fore, upper * arm.Upper - fore * arm.Fore);
            arm.Ease(p.Palm, p.Curl, _planeTurn * Vector3.down);
        }

        /// <summary>Both arms swinging or resting, with whatever they are saying laid over them.</summary>
        void FreeArms(float beat, float low, float breath, float chest, float open, Transform hilt = null)
        {
            var right = Carry(1, beat, low, breath);
            var left = Carry(-1, beat, low, breath);
            // Now and then a thumb goes to the belt, or the hands are folded in front of it.
            float rest = _rest01.To(_still > .9f && _restNext == _restKind && _quiet > 1.2f && _restKind > 0 ? 1 : 0, 3.4f, _dt);
            if (rest < .03f) _restKind = _restNext;
            rest *= open;
            if (_restKind >= 4)
            {
                // Hands to the fire, turned over now and then; hands behind the back; a hand to the beard.
                float turned = 18 * Mathf.Sin(Time.time * .8f + 6 * _seed);
                if (_restKind == 4)
                {
                    right = ArmPose.Lerp(right, new ArmPose(33 + .2f * turned, 9, 57, 9, -62 + turned, .12f), rest);
                    left = ArmPose.Lerp(left, new ArmPose(30 - .2f * turned, 10, 60, 11, -58 - turned, .14f), rest);
                }
                else if (_restKind == 5)
                {
                    right = ArmPose.Lerp(right, new ArmPose(-29, 17, 44, 58, -24, .45f), rest);
                    left = ArmPose.Lerp(left, new ArmPose(-26, 17, 46, 56, -24, .45f), rest);
                }
                else
                {
                    right = ArmPose.Lerp(right, new ArmPose(33, 9, 124 + .12f * turned, 27, 20, .5f), rest);
                    left = ArmPose.Lerp(left, new ArmPose(9, 11, 84, 58, -12, .42f), rest);
                }
            }
            else if (_restKind == 3) { right = ArmPose.Lerp(right, FoldRight, rest); left = ArmPose.Lerp(left, FoldLeft, rest); }
            else if (_restKind == 2) right = ArmPose.Lerp(right, Says[5], rest);
            else if (_restKind == 1 && !hilt) left = ArmPose.Lerp(left, Says[5], rest);
            if (_sayRightWeight.X > .002f) right = ArmPose.Lerp(right, _sayRight, _sayRightWeight.X * open);
            if (_sayLeftWeight.X > .002f) left = ArmPose.Lerp(left, _sayLeft, _sayLeftWeight.X * open);
            Swing(_sword, right, chest);
            if (hilt) left.Abduct += 4 * open;
            Swing(_shield, left, chest);
            if (!hilt || _restKind != 1 || rest < .01f) return;
            // A sworded man rests his palm on the hilt.
            var over = hilt.position - hilt.forward * .055f + transform.up * .047f - transform.right * .035f - transform.forward * .07f;
            _shield.Reach(Vector3.Lerp(_shield.Wrist, over, rest), -transform.up - transform.right - transform.forward);
            _shield.Ease(-38 * rest, Mathf.Lerp(.4f, .58f, rest), _planeTurn * Vector3.down);
        }

        float _dt;
        int _restKind, _restNext;
        static readonly ArmPose FoldRight = new ArmPose(9, 13, 52, 60, -16, .42f), FoldLeft = new ArmPose(15, 14, 56, 58, -10, .4f);

        /// <summary>No knee, heel, hip or head goes into the ground he lies on.</summary>
        void Bear()
        {
            if (_dead > 1.6f) return;
            float need = 0;
            void Under(Vector3 joint, float flesh)
            {
                var off = joint - _owner.position;
                need = Mathf.Max(need, flesh * _unit + _grade * Mathf.Max(0, Vector3.Dot(off, _lying)) - off.y);
            }
            Under(_leftLeg.Knee, .065f); Under(_rightLeg.Knee, .065f);
            Under(_leftLeg.Wrist, .065f); Under(_rightLeg.Wrist, .065f);
            Under(_sword.Root, .09f); Under(_shield.Root, .09f);
            Under(_hips.position, .12f); Under(_head.position, .07f);
            _rise += need;
        }

        /// <summary>A dead man's weapon falls beside his open hand.</summary>
        void DropBlade()
        {
            if (!_gear || !_gear.enabled || !_gear.Pivot || !_gear.Pivot.gameObject.activeInHierarchy) return;
            float lie = Ease((_dead - .34f) / .42f), slack = Ease(_dead / .34f);
            var palm = _sword.Wrist + _sword.PalmOffset;
            if (slack < 1)
            {
                // The arm lets the weapon down before the fingers open.
                palm = Vector3.Lerp(_gear.Pivot.position, palm, slack);
                _sword.Reach(palm - _sword.PalmOffset, transform.right - transform.up - transform.forward);
                _sword.Hold(palm, _gear.Pivot.forward, .016f);
            }
            var ground = palm;
            ground.y = _planeAt.y + .05f;
            var flat = Vector3.ProjectOnPlane(transform.right - transform.up * .6f, Vector3.up);
            _gear.Pivot.SetPositionAndRotation(Vector3.Lerp(palm, ground, lie), Quaternion.Slerp(_gear.Pivot.rotation, Quaternion.LookRotation(flat, Vector3.up), lie));
        }

        ArmPose Carry(float side, float beat, float low, float breath)
        {
            float pace = _pace.X / _unit, go = Mathf.Clamp01(pace / 1.1f), jog = Ease((pace - 1.7f) / 1.8f), fast = Ease((pace - 3.7f) / 2);
            float own = beat * side, late = Mathf.Cos(_phase - .55f + .5f * jog) * go * side;
            float idle = 1 - go;
            var arm = new ArmPose(
                3 * idle + go * (1 - 5 * jog - 9 * fast) + own * (17 + 13 * jog + 13 * fast),
                12 + 1.5f * jog + 1.2f * breath * idle,
                15 + 5 * go + 42 * jog + 28 * fast + late * (7 + 9 * jog + 6 * fast),
                5 + 12 * jog + 7 * fast + 6 * Mathf.Max(0, own) * jog,
                -8 * jog,
                .4f + .24f * jog);
            if (side < 0 && _ready.X > 0)
            {
                // A free hand is held up in a fight, and thrown out against the swing.
                arm.Flex += 34 * _ready.X;
                arm.Swing += (9 - .8f * _strikeTurn.X) * _ready.X;
                arm.Abduct += (5 + .5f * Mathf.Abs(_strikeTurn.X)) * _ready.X;
            }
            if (low > 0) arm = ArmPose.Lerp(arm, new ArmPose(-6 + own * 9 + (side > 0 ? 5 : -3), 21, 82 + late * 7 + (side > 0 ? -8 : 6), 21, -28, .3f), low);
            if (_air01 > 0) arm = ArmPose.Lerp(arm, new ArmPose(12, 40, 52, 8, -20, .25f), _air01);
            float reel = Mathf.Clamp01(_reel.X);
            if (reel > 0) arm = ArmPose.Lerp(arm, new ArmPose(-_push.z * 30 + 6, 42 + side * 9, 58, 6, 5, .36f), reel);
            float fall = Mathf.Clamp01(_down.X);
            if (fall > 0) arm = ArmPose.Lerp(arm, new ArmPose(-22, 38, 30, -4, -40, .15f), fall);
            if (_limp > 0) arm = ArmPose.Lerp(arm, _prone
                ? side > 0 ? new ArmPose(12, 74, 52, -6, -30, .35f) : new ArmPose(5, 33, 38, 8, -40, .4f)
                : side > 0 ? new ArmPose(-9, 62, 34, 6, 55, .33f) : new ArmPose(4, 36, 58, 42, 20, .36f), _limp);
            return arm;
        }

        // ---- Conversation ----

        ArmPose _sayRight, _sayLeft;
        Spring _sayRightWeight, _sayLeftWeight;
        float _sayTime = 99, _sayLength, _sayLate, _quiet = 9, _voiced, _nextSay, _nod = 9;
        int _say, _saidLast = -1;
        bool _sayWithRight = true;

        static readonly ArmPose[] Says =
        {
            new ArmPose(13, 15, 70, -4, 66, .26f),   // offers a thought on an open hand
            new ArmPose(5, 13, 88, 17, 28, .44f),    // beats time in front of the belt
            new ArmPose(2, 30, 62, -20, 48, .27f),   // sweeps it aside
            new ArmPose(12, 23, 112, 44, 4, .34f),   // his own heart
            new ArmPose(34, 12, 40, 7, -34, .66f),   // toward the thing itself
            new ArmPose(-9, 22, 76, 43, -12, .5f),   // tucks the thumb by the belt
        };

        void Converse(float dt)
        {
            _voiced += dt;
            bool talking = _voiceEnergy > .07f || _murmur;
            _quiet = talking ? 0 : _quiet + dt;
            _sayTime += dt;
            _nextSay -= dt;
            _nod += dt;
            if (talking && _nextSay <= 0)
            {
                // One phrase, one gesture; some phrases go without.
                _nextSay = _murmur ? 1.4f : .5f;
                if (Chance < (_murmur ? .5f : .85f))
                {
                    int kind = (int)(Chance * 4.99f);
                    _say = kind == _saidLast ? (kind + 1) % 5 : kind;
                    _saidLast = _say;
                    _sayTime = 0;
                    _sayLength = 1.05f + .9f * Chance;
                    _sayWithRight = Chance < (_seed < .7f ? .8f : .25f);
                    _nextSay = _sayLength + .35f + 1.5f * Chance;
                    _sayLate = Chance < .35f ? .16f + .14f * Chance : -1; // the other hand now and then, later and lower
                }
            }
            if (_quiet > 2) _nextSay = Mathf.Min(_nextSay, .25f);
            bool hold = _sayTime < _sayLength && _quiet < .7f;
            var shape = Says[_say];
            float stress = 9 * (_accent - .35f);
            shape.Flex += stress;
            shape.Swing -= .3f * stress;
            var lesser = new ArmPose(shape.Swing * .4f + 4, 14, 26 + shape.Flex * .32f, 7, shape.Palm * .55f, .36f);
            float main = _sayWithRight ? _sayRightWeight.To(hold ? 1 : 0, hold ? 9.5f : 6, dt, .8f) : _sayLeftWeight.To(hold ? 1 : 0, hold ? 9.5f : 6, dt, .8f);
            bool both = hold && _sayLate >= 0 && _sayTime > _sayLate;
            if (_sayWithRight) _sayLeftWeight.To(both ? .75f : 0, 6.5f, dt, .85f);
            else _sayRightWeight.To(both ? .75f : 0, 6.5f, dt, .85f);
            float follow = 1 - Mathf.Exp(-11 * dt);
            _sayRight = ArmPose.Lerp(_sayRight, _sayWithRight ? shape : lesser, main < .04f ? 1 : follow);
            _sayLeft = ArmPose.Lerp(_sayLeft, _sayWithRight ? lesser : shape, main < .04f ? 1 : follow);
        }

        /// <summary>Turns toward whoever is speaking, or whom he is speaking to: a little chest, then neck and head.</summary>
        void Attend(float dt, bool calm)
        {
            UlfrPose other = Listener && Listener.isActiveAndEnabled ? Listener : _friend && _friend.isActiveAndEnabled ? _friend : null;
            float range = 3.5f;
            if (calm && _upright3 && TableSide == 0)
            {
                bool heard = Time.time - Voices.At < 1.6f;
                if (heard && Voices.Now && Voices.Now != this) { other = Voices.Now; range = 7; }
                else if (heard && Voices.Now == this && !other && Voices.Before && Voices.Before != this) { other = Voices.Before; range = 5; }
            }
            Vector2 target = Vector2.zero;
            float hold = 0;
            if (other && other._head && other.isActiveAndEnabled)
            {
                Vector3 to = transform.InverseTransformDirection(other._head.position - _head.position);
                if (to.z > .1f && to.sqrMagnitude < range * range)
                {
                    hold = Ease(range - to.magnitude);
                    target.x = Mathf.Clamp(Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, -44, 44) * hold;
                    target.y = Mathf.Clamp(-Mathf.Atan2(to.y, new Vector2(to.x, to.z).magnitude) * Mathf.Rad2Deg, -16, 21) * hold;
                }
                if (other == Voices.Now && hold > .3f && _nod > 3.4f && other._quiet > .16f && other._quiet < .3f && Chance < .1f) _nod = 0;
            }
            // Otherwise his eyes wander now and then, and come back.
            _nextLook -= dt;
            if (_nextLook <= 0)
            {
                _nextLook = 1.6f + 4.5f * Chance;
                bool ahead = Chance < .45f;
                _lookToX = ahead ? 0 : (Chance * 2 - 1) * 26;
                _lookToY = ahead ? 0 : (Chance * 2 - 1) * 6;
            }
            float wander = calm && Listener == null ? 1 - (_friend ? .6f : 1) * hold : .16f;
            target += new Vector2(_lookToX, _lookToY) * (wander * _still);
            _attention.x = _lookX.To(target.x, 6.5f, dt);
            _attention.y = _lookY.To(target.y, 6.5f, dt);
            Look(TableSide != 0 ? target : target - _attention, hold > .3f, dt);
        }

        // ---- Company ----

        UlfrPose _friend;
        bool _byFire, _murmur;
        float _nextMeet, _owed;
        int _held = -9, _turn;

        /// <summary>
        /// People who stand face to face pass the time in low talk, a few phrases each; those by a fire warm their hands.
        /// </summary>
        void Company(float dt)
        {
            _nextMeet -= dt;
            if (_nextMeet <= 0)
            {
                _nextMeet = 2.5f + Chance;
                Meet();
            }
            bool mine = false;
            if (_friend && _still > .8f && Time.time - Voices.At > 2.5f)
            {
                // One clock for the two of them, so they take turns and leave silences.
                float turn = Mathf.Repeat(Time.time + 23 * Mathf.Min(_seed, _friend._seed), 17);
                bool first = _seed < _friend._seed || _seed == _friend._seed && GetEntityId().GetHashCode() < _friend.GetEntityId().GetHashCode();
                mine = first ? turn < 5.5f : turn > 7.5f && turn < 12;
                if (!mine && (first ? turn > 11.6f && turn < 12 : turn > 5.1f && turn < 5.5f) && _nod > 4) _nod = 0;
            }
            if (mine != _murmur && !mine && _speech >= 0 && _voiceEnergy <= 0) _face.SetBlendShapeWeight(_speech, 0);
            _murmur = mine;
            if (mine && _speech >= 0 && _voiceEnergy <= 0)
            {
                float say = Mathf.Max(0, Mathf.Sin(Time.time * 9.3f + 7 * _seed) * Mathf.Sin(Time.time * 2.3f + 5 * _seed));
                _face.SetBlendShapeWeight(_speech, 24 * say);
            }
        }

        void Meet()
        {
            _friend = null;
            bool warm = _byFire;
            _byFire = false;
            if (!_near || !Companion || _gear || TableSide != 0 || RankSpear) return;
            foreach (var fire in Voices.Fires())
            {
                if (!fire || !fire.isActiveAndEnabled) continue;
                var to = Local(fire.transform.position);
                if (to.z > .5f && to.z < 2.8f && Mathf.Abs(to.x) < .6f * to.z && to.y < 1.3f) { _byFire = true; break; }
            }
            if (_byFire && !warm) _nextShift = Mathf.Min(_nextShift, .5f + Chance); // just come to it: the hands go out soon
            float best = 2.3f;
            foreach (var other in Voices.Folk)
            {
                if (!other || other == this || other._gear || other._still < .5f || !other._upright3 || other.RankSpear) continue;
                var to = Local(other.transform.position);
                var from = other.Local(transform.position);
                float gap = new Vector2(to.x, to.z).magnitude;
                if (gap >= best || gap < .5f || to.z < .7f * gap || from.z < .7f * gap || Mathf.Abs(to.y) > .5f) continue;
                best = gap;
                _friend = other;
            }
        }

        /// <summary>
        /// Someone a long way off or out of sight is posed every second or fourth frame. Fighters and the player never are,
        /// nor anyone a scene is posing on top of this.
        /// </summary>
        bool Spared()
        {
            if (!Companion || _gear || _body || !_placed || Time.frameCount - _held <= 4) return false;
            float far = (Voices.Eye - transform.position).sqrMagnitude;
            int every = Voices.Unseen(_face) || far > 3600 ? 4 : far > 1000 ? 2 : 1;
            return Voices.Watched && every > 1 && (Time.frameCount + _turn) % every != 0;
        }

        // ---- Falling ----

        float _dead, _limp, _buckle, _sat, _fold, _kneel, _over;
        float _rise, _grade;
        Vector3 _risen, _lying;
        bool _prone, _struck;
        Quaternion _alive, _fallen, _local;
        bool _wasDead;

        /// <summary>A killed man buckles and goes over, where the body's owner lays him flat in one frame.</summary>
        void Collapse(bool dead, float dt)
        {
            if (!dead)
            {
                if (_wasDead)
                {
                    transform.localRotation = _local;
                    transform.position -= _risen;
                    _risen = Vector3.zero;
                    _placed = false;
                }
                _local = transform.localRotation;
                _alive = Quaternion.Inverse(_owner.rotation) * transform.rotation;
                _wasDead = false;
                _dead = _limp = _buckle = _sat = _fold = _kneel = _over = 0;
                _prone = false;
                return;
            }
            if (!_wasDead)
            {
                _wasDead = true;
                _dead = 0;
                _fallen = Quaternion.Inverse(_owner.rotation) * transform.rotation;
                // The blow says which way: over backwards, spun round by a cut, or to the knees and on his face.
                float way = Chance;
                _prone = _push.z > .35f || _push.z > -.9f && way < .3f || way < .12f;
                if (_prone) _fallen = _alive * Quaternion.Euler(0, 34 * Chance - 17, 0) * Quaternion.Euler(81, 0, 0) * Quaternion.Euler(0, 16 * Chance - 8, 0);
                else
                {
                    float spin = Mathf.Abs(_push.x) > .3f ? -_push.x * (35 + 40 * Chance) : 30 * Chance - 15;
                    _fallen = _alive * Quaternion.Euler(0, spin, 0) * Quaternion.Euler(-80, 0, 0) * Quaternion.Euler(0, .28f * spin, 0);
                }
                // Lie along the slope, not through it.
                _rise = _grade = 0;
                var along = _owner.rotation * _fallen * Vector3.up;
                along.y = 0;
                float under = Ray(_owner.position + along.normalized * 1.25f * _unit, out _), here = Ray(_owner.position, out _);
                _lying = along.normalized;
                if (under > -9 && here > -9) _grade = (under - here) / (1.25f * _unit);
                if (_grade != 0)
                    _fallen = Quaternion.Inverse(_owner.rotation) * Quaternion.AngleAxis(-Mathf.Atan2(under - here, 1.25f * _unit) * Mathf.Rad2Deg, Vector3.Cross(Vector3.up, along)) * _owner.rotation * _fallen;
            }
            float down = _prone ? .4f : .16f, over = _prone ? .5f : .6f, end = down + over;
            if (_dead < end + .5f)
            {
                _dead += dt;
                float t = Mathf.Clamp01((_dead - down) / over), tilt = t * t * (1.25f - .25f * t);
                if (_dead > end) tilt = 1 - .03f * Mathf.Sin(Mathf.PI * Mathf.Clamp01((_dead - end) / .2f));
                transform.rotation = _owner.rotation * Quaternion.Slerp(_alive, _fallen, tilt);
                transform.position += Vector3.up * _rise - _risen;
                _risen = Vector3.up * _rise;
                // The knees go first; the body follows them down.
                _over = Mathf.Clamp01(tilt);
                _kneel = _prone ? Ease(_dead / .36f) * (1 - tilt * tilt * tilt) : 0;
                float fold = _prone ? 0 : Mathf.Sin(Mathf.PI * Mathf.Clamp01(_dead / (end + .06f)));
                _sat = .5f * fold;
                _buckle = .47f * _kneel + .34f * fold;
                _fold = 24 * _kneel + 27 * fold;
            }
            _limp = Ease(_dead / (_prone ? .36f : .7f));
        }
    }
}
