using UnityEngine;

namespace Wolf.Player
{
    /// <summary>
    /// Coats, skirts and habits. The garment's thigh and shin bones are swapped for its own, hung from the pelvis on
    /// springs: the cloth follows the legs late, spans the stride between them, trails, swirls and settles.
    /// Runs after every staged pose, so sitting, kneeling and riding people are dressed too.
    /// </summary>
    [DefaultExecutionOrder(900)]
    public sealed class Drape : MonoBehaviour
    {
        const float Near = 19, Far = 21;
        static readonly RaycastHit[] Walls = new RaycastHit[1];

        SkinnedMeshRenderer _coat;
        Transform _hips, _body;
        Transform[] _plain, _hung;
        readonly Transform[] _thigh = new Transform[2], _shin = new Transform[2], _foot = new Transform[2];
        readonly Transform[] _upper = new Transform[2], _lower = new Transform[2];
        readonly Quaternion[] _thighRest = new Quaternion[2], _shinRest = new Quaternion[2];
        readonly Vector3[] _knee = new Vector3[2], _heel = new Vector3[2];
        readonly Vector2[] _skirt = new Vector2[2], _hem = new Vector2[2];
        readonly Spring[] _fore = new Spring[2], _out = new Spring[2], _hemFore = new Spring[2], _hemOut = new Spring[2];
        Spring _easeX, _easeZ, _swirl;
        Vector3 _was, _wallsAt = Vector3.positiveInfinity;
        float _faced, _open = 1, _seed;
        bool _long, _fresh = true;

        /// <summary>The skirt's lean under a hip and the hem's, forward and outward in degrees (0 left, 1 right).</summary>
        internal Vector2 Skirt(int side) => _skirt[side];
        internal Vector2 Hem(int side) => _hem[side];
        internal bool Hanging { get; private set; }
        float _unseen;

        internal static Drape Hang(Animator body, SkinnedMeshRenderer coat, bool ankle)
        {
            var d = body.gameObject.AddComponent<Drape>();
            d._coat = coat;
            d._long = ankle;
            d._body = body.transform;
            d._hips = body.GetBoneTransform(HumanBodyBones.Hips);
            d._plain = coat.bones;
            d._hung = (Transform[])d._plain.Clone();
            for (int i = 0; i < 2; i++)
            {
                var thigh = d._thigh[i] = body.GetBoneTransform(i == 0 ? HumanBodyBones.LeftUpperLeg : HumanBodyBones.RightUpperLeg);
                var shin = d._shin[i] = body.GetBoneTransform(i == 0 ? HumanBodyBones.LeftLowerLeg : HumanBodyBones.RightLowerLeg);
                d._foot[i] = body.GetBoneTransform(i == 0 ? HumanBodyBones.LeftFoot : HumanBodyBones.RightFoot);
                d._thighRest[i] = Quaternion.Inverse(d._hips.rotation) * thigh.rotation;
                d._shinRest[i] = Quaternion.Inverse(thigh.rotation) * shin.rotation;
                d._knee[i] = thigh.InverseTransformPoint(shin.position);
                d._heel[i] = shin.InverseTransformPoint(d._foot[i].position);
                d._upper[i] = Bone(thigh, d._hips);
                d._lower[i] = Bone(shin, d._upper[i]);
                for (int b = 0; b < d._hung.Length; b++)
                    if (d._hung[b] == thigh) d._hung[b] = d._upper[i];
                    else if (d._hung[b] == shin) d._hung[b] = d._lower[i];
            }
            d._seed = Mathf.Repeat(d._body.position.x * 3.7f + d._body.position.z * 5.3f, 20);
            return d;
        }

        static Transform Bone(Transform like, Transform parent)
        {
            var bone = new GameObject(like.name + " cloth").transform;
            bone.SetParent(parent, false);
            bone.localScale = like.localScale;
            bone.SetPositionAndRotation(like.position, like.rotation);
            return bone;
        }

        static Vector2 Lean(Vector3 along)
        {
            float down = Mathf.Max(.02f, -along.y);
            return new Vector2(Mathf.Atan2(along.z, down), Mathf.Atan2(along.x, down)) * Mathf.Rad2Deg;
        }

        static Vector3 Along(Vector2 lean)
        {
            float x = Mathf.Tan(Mathf.Clamp(lean.y, -80, 80) * Mathf.Deg2Rad), z = Mathf.Tan(Mathf.Clamp(lean.x, -80, 80) * Mathf.Deg2Rad);
            return new Vector3(x, -1, z).normalized;
        }

        static float Ease(float t) { t = Mathf.Clamp01(t); return t * t * (3 - 2 * t); }

        void LateUpdate()
        {
            if (_plain == null) { Destroy(this); return; } // a copy of someone already dressed: its own pose hangs a new one
            float away = (Voices.Eye - _body.position).sqrMagnitude, dt = Mathf.Min(Time.deltaTime, .05f);
            _unseen = _coat && !Voices.Unseen(_coat) ? 0 : _unseen + dt;
            bool on = away < (Hanging ? Far * Far : Near * Near) && _unseen < .5f;
            if (on != Hanging)
            {
                // Out of sight or far off the cloth simply follows the legs, at no cost.
                Hanging = on;
                if (_coat) _coat.bones = on ? _hung : _plain;
                _fresh = true;
            }
            if (!on) return;
            Settle(dt);
        }

        void Settle(float dt)
        {
            var turn = _body.rotation;
            var back = Quaternion.Inverse(turn);
            float unit = Mathf.Max(.01f, _body.lossyScale.y);
            var at = _body.position;
            var travel = back * (at - _was) / unit;
            float faced = _body.eulerAngles.y, spin = Mathf.DeltaAngle(_faced, faced);
            _was = at;
            _faced = faced;
            if (travel.sqrMagnitude > .8f || Mathf.Abs(spin) > 60) _fresh = true;
            var speed = _fresh || dt <= 0 ? Vector3.zero : travel / dt;
            if (_fresh) { _easeX = _easeZ = _swirl = default; }
            float lagX = _easeX.To(speed.x, 6, dt), lagZ = _easeZ.To(speed.z, 6, dt);
            // What the cloth feels: the start and the stop, the air it is drawn through, and the turn.
            float startX = Mathf.Clamp(speed.x - lagX, -2.5f, 2.5f), startZ = Mathf.Clamp(speed.z - lagZ, -2.5f, 2.5f);
            float swirl = _swirl.To(_fresh || dt <= 0 ? 0 : Mathf.Clamp(Mathf.Abs(spin) / dt * .022f, 0, 6), 5, dt);

            if ((at - _wallsAt).sqrMagnitude > 9)
            {
                _wallsAt = at;
                int walls = 0;
                for (int i = 0; i < 4; i++)
                    if (Physics.RaycastNonAlloc(at + Vector3.up * 2.4f, Quaternion.Euler(0, 90 * i, 0) * Vector3.forward, Walls, 11, ~0, QueryTriggerInteraction.Ignore) > 0) walls++;
                // shortcut: three walls near by count as a house; give the levels wind zones if this ever misjudges a yard.
                _open = walls >= 3 ? .12f : 1;
            }
            float time = Time.time + _seed, gust = _open * (.55f + .45f * Mathf.Sin(time * .43f)) * (.6f + .4f * Mathf.Sin(time * 2.1f + Mathf.Sin(time * .9f)));
            var wind = back * new Vector3(.8f, 0, .6f) * gust;

            var legs0 = Lean(back * (_shin[0].position - _thigh[0].position));
            var legs1 = Lean(back * (_shin[1].position - _thigh[1].position));
            // A thigh that lies level is sat upon: there the cloth is on the leg.
            float level = Mathf.Max(Vector3.Angle(back * (_shin[0].position - _thigh[0].position), Vector3.down),
                Vector3.Angle(back * (_shin[1].position - _thigh[1].position), Vector3.down));
            float sat = Mathf.Max(Ease((level - 42) / 22), (turn * Vector3.up).y > .8f ? 0 : 1);
            float middle = (legs0.x + legs1.x) * .5f;
            float follow = _long ? .58f : .84f, slack = _long ? 9 : 4.5f, cling = _long ? 20 : 12;

            for (int i = 0; i < 2; i++)
            {
                float side = i * 2 - 1;
                var leg = i == 0 ? legs0 : legs1;
                var shin = Lean(back * (_foot[i].position - _shin[i].position));
                float flutter = Mathf.Sin(time * 5.3f + i * 1.7f) * gust;
                float fore = middle + follow * (leg.x - middle) - 1.1f * lagZ - 3.2f * startZ + 1.6f * wind.z;
                float wide = leg.y * .8f + side * (swirl + (_long ? 1 : .6f)) - 3.2f * startX - .8f * lagX + 1.6f * wind.x;
                float hemFore, hemWide;
                if (_fresh)
                {
                    _fore[i] = new Spring { X = fore };
                    _out[i] = new Spring { X = wide };
                }
                fore = _fore[i].To(fore, 17, dt, .55f);
                wide = _out[i].To(wide, 14, dt, .5f);
                // Never through the leg it hangs over.
                fore = _fore[i].X = Mathf.Clamp(fore, leg.x - slack, leg.x + slack);
                wide = _out[i].X = Mathf.Clamp(wide, leg.y - slack, leg.y + slack);
                hemFore = .55f * fore - 3.2f * lagZ - 10 * startZ + (4 * wind.z + 1.5f * flutter);
                hemWide = .7f * wide + side * 1.7f * swirl - 10 * startX - 2.4f * lagX + 4 * wind.x + flutter;
                if (_fresh)
                {
                    _hemFore[i] = new Spring { X = hemFore };
                    _hemOut[i] = new Spring { X = hemWide };
                }
                hemFore = _hemFore[i].To(hemFore, 9.5f, dt, .42f);
                hemWide = _hemOut[i].To(hemWide, 8.5f, dt, .42f);
                hemFore = _hemFore[i].X = Mathf.Clamp(hemFore, shin.x - cling, shin.x + cling);
                hemWide = _hemOut[i].X = Mathf.Clamp(hemWide, shin.y - cling * .6f, shin.y + cling * .6f);
                _skirt[i] = new Vector2(fore, wide);
                _hem[i] = new Vector2(hemFore, hemWide);

                var hang = _hips.rotation * _thighRest[i];
                var rotation = Quaternion.FromToRotation(hang * _knee[i], turn * Along(_skirt[i])) * hang;
                rotation = Quaternion.Slerp(rotation, _thigh[i].rotation, sat);
                _upper[i].SetPositionAndRotation(_thigh[i].position, rotation);
                var fall = rotation * _shinRest[i];
                var lower = Quaternion.FromToRotation(fall * _heel[i], turn * Along(_hem[i])) * fall;
                _lower[i].rotation = Quaternion.Slerp(lower, _shin[i].rotation, sat);
            }
            _fresh = false;
        }
    }
}
