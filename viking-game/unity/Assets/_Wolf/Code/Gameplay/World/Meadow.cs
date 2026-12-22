using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace Wolf.World
{
    /// <summary>
    /// Grass over one stretch of turf. The shader makes every blade; this only picks which tiles the camera can see, in
    /// three rings of falling density, and says where people stand. The map of open ground is baked by MeadowBaker.
    /// </summary>
    [ExecuteAlways, RequireComponent(typeof(MeshRenderer))]
    public sealed class Meadow : MonoBehaviour
    {
        public Texture2D Ground;
        public Material Blades;
        [Tooltip("World x, z, width and depth the map covers")] public Vector4 Area;
        [Tooltip("Lowest ground, height range, dryness, flowers")] public Vector4 Level;
        [Tooltip("How far trodden earth is from the turf beside it, for Wolf/Earth; each stretch with a path across it has its own")] public Texture2D Earth;
        public Color Turf;

        /// <summary>1 as built; settings lower it for slower machines, and 0 grows none.</summary>
        public static float Density = 1f;

        struct Ring { public float Tile, In0, In1, Out0, Out1, Width; public int Count, Rungs; }
        static readonly Ring[] Rings = {
            new() { Tile = 2, In0 = -2, In1 = -1, Out0 = 7, Out1 = 13, Width = .0066f, Count = 1700, Rungs = 3 },
            new() { Tile = 4, In0 = 6, In1 = 12, Out0 = 19, Out1 = 31, Width = .0125f, Count = 2300, Rungs = 2 },
            new() { Tile = 8, In0 = 18, In1 = 29, Out0 = 48, Out1 = 74, Width = .027f, Count = 2200, Rungs = 1 } };
        static readonly GraphicsBuffer[] Weave = new GraphicsBuffer[3];
        static readonly Vector4[] Walkers = new Vector4[16];
        static readonly Plane[] Sides = new Plane[6];
        static float _looked;
        static Transform[] _people = System.Array.Empty<Transform>();
        static int _using;

        readonly Vector4[] _tiles = new Vector4[512];
        MaterialPropertyBlock[] _set;
        MeshRenderer _turf;

        void OnEnable()
        {
            _turf = GetComponent<MeshRenderer>();
            _set = Rings.Select(_ => new MaterialPropertyBlock()).ToArray();
            _using++;
            if (Earth) Tread();
            RenderPipelineManager.beginCameraRendering += Draw;
        }

        void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering -= Draw;
            if (Earth) Shader.SetGlobalVector("_EarthArea", Vector4.zero);
            if (--_using > 0) return;
            for (int i = 0; i < Weave.Length; i++) { Weave[i]?.Dispose(); Weave[i] = null; }
            _people = System.Array.Empty<Transform>();
            _looked = 0;
        }

        // The shader reads one map: the stretch the camera is in.
        void Tread()
        {
            Shader.SetGlobalTexture("_EarthMap", Earth);
            Shader.SetGlobalVector("_EarthArea", new Vector4(Area.x, Area.y, 1 / Area.z, 1 / Area.w));
            Shader.SetGlobalColor("_EarthTurf", Turf);
        }

        static GraphicsBuffer WeaveOf(int ring)
        {
            if (Weave[ring] != null && Weave[ring].IsValid()) return Weave[ring];
            int rungs = Rings[ring].Rungs, verts = rungs * 2 + 1, tris = rungs * 2 - 1, n = 0;
            var index = new int[Rings[ring].Count * tris * 3];
            for (int blade = 0; blade < Rings[ring].Count; blade++)
                for (int t = 0; t < tris; t++)
                {
                    int at = blade * verts + t;
                    index[n++] = at; index[n++] = at + 1; index[n++] = at + 2;
                }
            Weave[ring] = new GraphicsBuffer(GraphicsBuffer.Target.Index, index.Length, 4);
            Weave[ring].SetData(index);
            return Weave[ring];
        }

        static void FindPeople(Vector3 eye)
        {
            if (Application.isPlaying && (_looked == 0 || Time.unscaledTime - _looked > .5f))
            {
                _looked = Time.unscaledTime;
                _people = FindObjectsByType<Player.UlfrPose>().Select(p => p.transform)
                    .OrderBy(t => (t.position - eye).sqrMagnitude).Take(Walkers.Length).ToArray();
            }
            for (int i = 0; i < Walkers.Length; i++)
            {
                bool here = i < _people.Length && _people[i] && _people[i].gameObject.activeInHierarchy;
                Walkers[i] = here ? new Vector4(_people[i].position.x, _people[i].position.y, _people[i].position.z, 1) : Vector4.zero;
            }
        }

        void Draw(ScriptableRenderContext context, Camera lens)
        {
            var eye = lens.transform.position;
            float away = Mathf.Max(Mathf.Abs(eye.x - Area.x - Area.z / 2) - Area.z / 2, Mathf.Abs(eye.z - Area.y - Area.w / 2) - Area.w / 2);
            if (Earth && away < 30) Tread();
            if (Density <= 0 || !Ground || !Blades || !_turf.enabled || lens.cameraType == CameraType.Preview) return;
            if (lens.orthographic || (lens.cullingMask & 1 << gameObject.layer) == 0) return;
            if (away > Rings[2].Out1 || eye.y - Level.x > Rings[2].Out1) return;
            GeometryUtility.CalculateFrustumPlanes(lens, Sides);
            FindPeople(eye);
            for (int k = 0; k < Rings.Length; k++)
            {
                var ring = Rings[k];
                float s = ring.Tile, r = ring.Out1;
                int n = 0;
                for (float x = Mathf.Max(Mathf.Floor((eye.x - r) / s) * s, Mathf.Floor(Area.x / s) * s); x < Mathf.Min(eye.x + r, Area.x + Area.z); x += s)
                    for (float z = Mathf.Max(Mathf.Floor((eye.z - r) / s) * s, Mathf.Floor(Area.y / s) * s); z < Mathf.Min(eye.z + r, Area.y + Area.w); z += s)
                    {
                        float dx = Mathf.Max(Mathf.Abs(eye.x - x - s / 2) - s / 2, 0), dz = Mathf.Max(Mathf.Abs(eye.z - z - s / 2) - s / 2, 0);
                        float near = Mathf.Sqrt(dx * dx + dz * dz);
                        if (near > ring.Out1 || near + s * 1.5f + Mathf.Abs(eye.y - Level.x) < ring.In0 || n == _tiles.Length) continue;
                        if (!GeometryUtility.TestPlanesAABB(Sides, new Bounds(new Vector3(x + s / 2, Level.x + Level.y / 2 + .2f, z + s / 2), new Vector3(s + .6f, Level.y + .8f, s + .6f)))) continue;
                        _tiles[n++] = new Vector4(x, z, 0, 0);
                    }
                if (n == 0) continue;
                var set = _set[k];
                set.SetVectorArray("_Tiles", _tiles);
                set.SetVectorArray("_Walkers", Walkers);
                set.SetVector("_Eye", eye);
                set.SetVector("_Ring", new Vector4(ring.In0, ring.In1, ring.Out0, ring.Out1));
                set.SetVector("_Blade", new Vector4(ring.Rungs, s, ring.Width / Mathf.Sqrt(Mathf.Clamp(Density, .2f, 1)), .30f));
                set.SetVector("_Field", new Vector4(Area.x, Area.y, 1 / Area.z, 1 / Area.w));
                set.SetVector("_Level", Level);
                set.SetTexture("_Ground", Ground);
                var draw = new RenderParams(Blades) {
                    camera = lens, matProps = set, layer = gameObject.layer, receiveShadows = true, shadowCastingMode = ShadowCastingMode.Off,
                    worldBounds = new Bounds(new Vector3(eye.x, Level.x, eye.z), new Vector3(r * 2.4f, Level.y * 2 + 4, r * 2.4f)) };
                int each = (int)(ring.Count * Mathf.Clamp01(Density)) * (ring.Rungs * 2 - 1) * 3;
                Graphics.RenderPrimitivesIndexed(draw, MeshTopology.Triangles, WeaveOf(k), each, 0, n);
            }
        }
    }
}
