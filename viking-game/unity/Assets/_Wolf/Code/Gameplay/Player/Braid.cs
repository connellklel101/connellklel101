using UnityEngine;

namespace Wolf.Player
{
    /// <summary>
    /// Braids. Eydis's long one is rooted at the head, lies over the shoulders and hangs down the back from there; the
    /// two short ones of hairBlonde hang from the head. Two springs each: they swing against starts, stops and turns,
    /// fall away when she leans back and never go in through her back.
    /// </summary>
    [DefaultExecutionOrder(900)]
    public sealed class Braid : MonoBehaviour
    {
        /// <summary>The joints in the hair model's own space, as BraidBake binds them.</summary>
        public static Vector3 Upper(bool shortOnes) => shortOnes ? new Vector3(0, 1.65f, -.165f) : new Vector3(0, 1.585f, -.215f);
        public static Vector3 Lower(bool shortOnes) => shortOnes ? new Vector3(0, 1.59f, -.21f) : new Vector3(0, 1.48f, -.26f);
        public static bool Short(string hair) => hair.StartsWith("hairBlonde");

        Transform _body, _back, _upper, _lower;
        Quaternion _rest;
        Spring _fore, _side, _endFore, _endSide, _easeX, _easeZ, _riseY;
        Vector3 _was;
        float _faced;
        bool _fresh = true;
        // How far the model's braids stand off from hanging straight, how near the neck they may come, and how much the ends turn.
        float _droop, _least, _ends = 1, _aside = 1;

        internal Vector2 Swing => new Vector2(_fore.X, _side.X);

        /// <summary>Swaps the braid of a head of hair for one that moves; anything else is left as it is.</summary>
        internal static void Loosen(MeshRenderer hair, string name, Transform body, Transform head, Transform back)
        {
            var cap = Resources.Load<Mesh>("Braids/" + name + "_cap");
            var tail = Resources.Load<Mesh>("Braids/" + name + "_braid");
            if (!cap || !tail) return;
            hair.GetComponent<MeshFilter>().sharedMesh = cap;
            var braid = body.GetComponent<Braid>();
            var at = hair.transform;
            // A copy of someone whose braid already hangs brings the old one along.
            var copied = at.Find(name + " braid");
            if (copied) Destroy(copied.gameObject);
            if (!braid || !braid._upper)
            {
                if (!braid) braid = body.gameObject.AddComponent<Braid>();
                braid._body = body;
                bool two = Short(name);
                if (two) { back = head; braid._droop = 27; braid._least = -30; braid._ends = .55f; braid._aside = .5f; }
                braid._back = Joint("Braid back", back, at, Vector3.zero);
                braid._upper = Joint("Braid", back, at, Upper(two));
                braid._lower = Joint("Braid end", braid._upper, at, Lower(two));
                braid._rest = Quaternion.Inverse(back.rotation) * at.rotation;
            }
            var made = new GameObject(name + " braid").AddComponent<SkinnedMeshRenderer>();
            made.transform.SetParent(at, false);
            made.sharedMesh = tail;
            made.sharedMaterial = hair.sharedMaterial;
            made.shadowCastingMode = hair.shadowCastingMode;
            made.bones = new[] { at, braid._back, braid._upper, braid._lower };
            made.rootBone = braid._upper;
            // Fine strands come and go with the rest of the head's.
            if (hair.TryGetComponent(out LODGroup detail)) detail.SetLODs(new[] { new LOD(.065f, new Renderer[] { hair, made }) });
            made.localBounds = new Bounds(new Vector3(0, -.08f, 0), new Vector3(.6f, .7f, .6f));
        }

        static Transform Joint(string name, Transform parent, Transform hair, Vector3 at)
        {
            var joint = new GameObject(name).transform;
            joint.SetParent(parent, false);
            joint.localScale = Vector3.one * (hair.lossyScale.y / Mathf.Max(1e-5f, parent.lossyScale.y));
            joint.SetPositionAndRotation(hair.TransformPoint(at), hair.rotation);
            return joint;
        }

        void LateUpdate()
        {
            if (!_upper) { Destroy(this); return; }
            if ((Voices.Eye - _body.position).sqrMagnitude > 400) { _fresh = true; return; }
            float dt = Mathf.Min(Time.deltaTime, .05f), unit = Mathf.Max(.01f, _body.lossyScale.y);
            if (dt <= 0) return;
            // Her back's own frame, upright at rest: +x right, +z ahead.
            var frame = _upper.parent.rotation * _rest;
            var into = Quaternion.Inverse(frame);
            var at = _upper.position;
            var travel = into * (at - _was) / unit;
            float faced = _body.eulerAngles.y, spin = Mathf.DeltaAngle(_faced, faced);
            _was = at;
            _faced = faced;
            if (travel.sqrMagnitude > .8f || Mathf.Abs(spin) > 60) _fresh = true;
            var speed = _fresh ? Vector3.zero : travel / dt;
            if (_fresh) _easeX = _easeZ = _riseY = default;
            float startX = Mathf.Clamp(speed.x - _easeX.To(speed.x, 7, dt), -3, 3), startZ = Mathf.Clamp(speed.z - _easeZ.To(speed.z, 7, dt), -3, 3);
            float bounce = Mathf.Clamp(speed.y - _riseY.To(speed.y, 9, dt), -1.5f, 1.5f);
            var down = into * Vector3.down;
            float hang = Mathf.Clamp(Mathf.Atan2(-down.z, Mathf.Max(.05f, -down.y)) * Mathf.Rad2Deg - _droop, _least, 70);
            float side = Mathf.Clamp(Mathf.Atan2(down.x, Mathf.Max(.05f, -down.y)) * Mathf.Rad2Deg, -40, 40);
            float time = Time.time + _body.position.x;
            float fore = hang + 9 * startZ + 2.2f * Mathf.Max(0, _easeZ.X) - 6 * bounce + .8f * Mathf.Sin(1.3f * time);
            float turned = _fresh ? 0 : Mathf.Clamp(spin / dt, -400, 400) * .05f;
            side += -8 * startX + turned + 1.1f * Mathf.Sin(.9f * time);
            if (_fresh)
            {
                _fore = _endFore = new Spring { X = fore };
                _side = _endSide = new Spring { X = side };
                _fresh = false;
            }
            // It strikes her back and stops there.
            if (_fore.To(fore, 8.5f, dt, .3f) < _least) _fore = new Spring { X = _least, V = -.25f * Mathf.Min(0, _fore.V) };
            _side.To(side, 7.5f, dt, .26f);
            _side.X = Mathf.Clamp(_side.X, -38, 38);
            if (_endFore.To(_fore.X, 11, dt, .32f) < _least) _endFore = new Spring { X = _least, V = -.25f * Mathf.Min(0, _endFore.V) };
            _endSide.To(_side.X, 10, dt, .3f);
            _upper.rotation = frame * Quaternion.Euler(_fore.X, 0, _side.X * _aside);
            _lower.rotation = frame * Quaternion.Euler(_endFore.X * _ends, 0, Mathf.Clamp(_endSide.X, -50, 50) * _aside);
        }
    }
}
