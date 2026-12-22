using UnityEngine;

namespace Wolf.Combat
{
    /// <summary>The thin sheen behind a strong swing: a ribbon between the blade's two sockets, smoothed between frames. Three are shared by all.</summary>
    [DefaultExecutionOrder(1100)]
    public sealed class BladeTrail : MonoBehaviour
    {
        const int Most = 18, Fine = 4;
        const float Seconds = .13f;
        static readonly BladeTrail[] Pool = new BladeTrail[3];
        static int _next;

        readonly Vector3[] _tip = new Vector3[Most], _base = new Vector3[Most];
        readonly float[] _when = new float[Most];
        readonly Vector3[] _points = new Vector3[(Most * Fine + 1) * 2];
        readonly Color32[] _colours = new Color32[(Most * Fine + 1) * 2];
        Mesh _mesh;
        Combatant _who;
        HitDetector _blade;
        int _count;
        internal bool Showing => _count > 1;

        internal static BladeTrail Follow(Combatant who)
        {
            var blade = who.GetComponent<HitDetector>();
            if (!blade.Tip || !blade.Base) return null;
            _next = (_next + 1) % Pool.Length;
            var trail = Pool[_next] ? Pool[_next] : Pool[_next] = new GameObject("Blade trail").AddComponent<BladeTrail>();
            trail._who = who;
            trail._blade = blade;
            trail._count = 0;
            trail.enabled = true;
            return trail;
        }

        void Awake()
        {
            _mesh = new Mesh { name = "Blade trail" };
            _mesh.MarkDynamic();
            var faces = new int[Most * Fine * 6];
            for (int i = 0; i < Most * Fine; i++)
                (faces[i * 6], faces[i * 6 + 1], faces[i * 6 + 2], faces[i * 6 + 3], faces[i * 6 + 4], faces[i * 6 + 5]) = (i * 2, i * 2 + 1, i * 2 + 2, i * 2 + 2, i * 2 + 1, i * 2 + 3);
            var across = new Vector2[_points.Length];
            for (int i = 1; i < across.Length; i += 2) across[i] = Vector2.up;
            _mesh.vertices = _points;
            _mesh.uv = across;
            _mesh.triangles = faces;
            _mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 1e5f);
            gameObject.AddComponent<MeshFilter>().sharedMesh = _mesh;
            var r = gameObject.AddComponent<MeshRenderer>();
            r.sharedMaterial = Resources.Load<Material>("Fx/Ribbon");
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        void OnDestroy() => Destroy(_mesh);

        void LateUpdate()
        {
            float now = Time.time;
            if (_who && _who.State == ActionState.Active)
            {
                if (_count == Most) Drop();
                _tip[_count] = _blade.Tip.position;
                _base[_count] = Vector3.Lerp(_blade.Base.position, _blade.Tip.position, .45f);
                _when[_count++] = now;
            }
            else _who = null;
            while (_count > 0 && now - _when[0] > Seconds) Drop();
            if (_count == 0 && !_who) enabled = false;
            Draw(now);
        }

        void OnDisable() => GetComponent<MeshRenderer>().enabled = false;
        void OnEnable() => GetComponent<MeshRenderer>().enabled = true;

        void Drop()
        {
            _count--;
            for (int i = 0; i < _count; i++) { _tip[i] = _tip[i + 1]; _base[i] = _base[i + 1]; _when[i] = _when[i + 1]; }
        }

        void Draw(float now)
        {
            int n = 0, spans = Mathf.Max(0, _count - 1);
            for (int i = 0; i < spans; i++)
                for (int k = 0; k < Fine; k++) Rung(n++, i, k / (float)Fine, now);
            if (spans > 0) Rung(n++, spans - 1, 1, now);
            for (; n <= Most * Fine; n++)
            {
                int from = Mathf.Max(0, n - 1) * 2;
                _points[n * 2] = _points[from]; _points[n * 2 + 1] = _points[from + 1];
                _colours[n * 2] = _colours[n * 2 + 1] = default;
            }
            _mesh.vertices = _points;
            _mesh.colors32 = _colours;
        }

        void Rung(int n, int i, float t, float now)
        {
            _points[n * 2] = Along(_base, i, t);
            _points[n * 2 + 1] = Along(_tip, i, t);
            float fresh = 1 - Mathf.Clamp01((now - Mathf.Lerp(_when[i], _when[i + 1], t)) / Seconds);
            byte a = (byte)(105 * fresh * fresh);
            _colours[n * 2] = _colours[n * 2 + 1] = new Color32(225, 232, 240, a);
        }

        Vector3 Along(Vector3[] p, int i, float t)
        {
            Vector3 a = p[Mathf.Max(0, i - 1)], b = p[i], c = p[i + 1], d = p[Mathf.Min(_count - 1, i + 2)];
            return .5f * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t * t * t);
        }
    }
}
