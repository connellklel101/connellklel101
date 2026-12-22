using UnityEngine;

namespace Wolf.Cinematics
{
    /// <summary>
    /// Lets the wind into the sail. Every vertex moves by where it hangs, so seams, reef points and bolt ropes go
    /// with the cloth; the yard and the two sheeted corners hold still. The ship's own roll spills and fills it.
    /// </summary>
    [RequireComponent(typeof(MeshFilter))]
    public sealed class SailCloth : MonoBehaviour
    {
        /// <summary>The cloth between yard and foot, in the mesh's own space: x across, y up.</summary>
        public Rect Cloth = new(-3f, 2.55f, 6f, 3.05f);
        public float Belly = .17f, Luff = .045f;

        Mesh _mesh;
        Vector3[] _rest, _normal, _at, _facing;
        float[] _u, _v, _hold;
        float _time, _fill = 1f;
        MeshRenderer _seen;

        void Awake()
        {
            var f = GetComponent<MeshFilter>();
            _seen = GetComponent<MeshRenderer>();
            if (!f.sharedMesh.isReadable) { enabled = false; return; }
            _mesh = f.mesh;
            _mesh.MarkDynamic();
            _rest = _mesh.vertices;
            _normal = _mesh.normals;
            _at = new Vector3[_rest.Length];
            _facing = new Vector3[_rest.Length];
            _u = new float[_rest.Length];
            _v = new float[_rest.Length];
            _hold = new float[_rest.Length];
            for (int i = 0; i < _rest.Length; i++)
            {
                float u = _u[i] = Mathf.InverseLerp(Cloth.xMin, Cloth.xMax, _rest[i].x), v = _v[i] = Mathf.InverseLerp(Cloth.yMax, Cloth.yMin, _rest[i].y);
                // Below the foot the sheets run down to the hull: their free length must not swing with the cloth.
                float below = Mathf.Clamp01(1f - (Cloth.yMin - _rest[i].y) * 3f);
                _hold[i] = Mathf.Pow(Mathf.Sin(Mathf.PI * u), .8f) * Mathf.Sin(Mathf.PI * .62f * v) * below;
            }
            var b = _mesh.bounds;
            b.Expand(1f);
            _mesh.bounds = b;
        }

        void OnDestroy() { if (_mesh) Destroy(_mesh); }

        void LateUpdate()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, .1f);
            _time += dt;
            if (!_seen.isVisible) return;
            // Gusts, and the masthead swinging into or away from the wind as she pitches.
            float gust = .55f * Mathf.PerlinNoise(_time * .23f, 3.1f) + .45f * Mathf.PerlinNoise(_time * .71f, 8.7f);
            float want = Mathf.Lerp(-.5f, 1.15f, gust) + transform.up.z * 2.2f;
            _fill = Mathf.Lerp(_fill, want, 1f - Mathf.Exp(-dt * 2.4f));
            float slack = Mathf.Clamp01(1f - _fill) * .9f + .25f, fill = _fill * Belly, w = 1f / Cloth.width, h = 1f / Cloth.height;
            for (int i = 0; i < _rest.Length; i++)
            {
                float hold = _hold[i];
                if (hold <= .001f) { _at[i] = _rest[i]; _facing[i] = _normal[i]; continue; }
                float u = _u[i], v = _v[i];
                // Two trains of ripples run in from the luff and down the cloth, larger when the sail is slack.
                float a = 9f * u + 3f * v - _time * 5.1f, b = 15f * u - 6f * v - _time * 7.9f, amp = Luff * slack * (.35f + v);
                float ripple = amp * (Mathf.Sin(a) + .5f * Mathf.Sin(b));
                float du = amp * (9f * Mathf.Cos(a) + 7.5f * Mathf.Cos(b)) * w * hold, dv = -amp * (3f * Mathf.Cos(a) - 3f * Mathf.Cos(b)) * h * hold;
                du += fill * Mathf.PI * Mathf.Cos(Mathf.PI * u) * Mathf.Sin(Mathf.PI * .62f * v) * w;
                dv -= fill * Mathf.PI * .62f * Mathf.Cos(Mathf.PI * .62f * v) * Mathf.Sin(Mathf.PI * u) * h;
                var p = _rest[i];
                p.z += hold * (fill + ripple);
                p.y += hold * fill * .22f; // a filling sail lifts its foot
                _at[i] = p;
                var n = _normal[i];
                n.x -= n.z * du;
                n.y -= n.z * dv;
                _facing[i] = n.normalized;
            }
            _mesh.SetVertices(_at);
            _mesh.SetNormals(_facing);
        }
    }
}
