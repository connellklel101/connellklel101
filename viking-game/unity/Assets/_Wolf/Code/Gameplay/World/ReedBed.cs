using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace Wolf.World
{
    /// <summary>Bulrushes along one level's water, drawn as copies of a few plants. ReedRefit places them.</summary>
    [ExecuteAlways]
    public sealed class ReedBed : MonoBehaviour
    {
        const float Cell = 12, Near = 22, Far = 120;

        [Tooltip("Half in full detail, then the same plants for far off; the first quarter of each half are in head")] public Mesh[] Plants;
        public Material Stuff;
        [Tooltip("Where each stands and how tall it is; negative if it carries a head")] public Vector4[] Roots;
        [Range(0, 1)] public float Dry;

        sealed class Patch { public Bounds Box; public Matrix4x4[][] Stand; }
        readonly List<Patch> _patches = new();
        static readonly Plane[] Sides = new Plane[6];
        MaterialPropertyBlock _set;

        public int Patches => _patches.Count;

        void OnEnable()
        {
            _patches.Clear();
            if (Plants == null || Plants.Length < 8 || Roots == null) return;
            _set = new MaterialPropertyBlock();
            _set.SetFloat("_Dry", Dry);
            int kinds = Plants.Length / 2, headed = kinds / 4;
            var to = transform.localToWorldMatrix;
            foreach (var group in Roots.GroupBy(r => new Vector2Int(Mathf.FloorToInt(r.x / Cell), Mathf.FloorToInt(r.z / Cell))))
            {
                var stand = new List<Matrix4x4>[kinds];
                var box = new Bounds(to.MultiplyPoint3x4(group.First()), Vector3.zero);
                foreach (var r in group)
                {
                    uint dice = (uint)(Mathf.RoundToInt(r.x * 1000) * 73856093 ^ Mathf.RoundToInt(r.z * 1000) * 19349663);
                    dice ^= dice >> 13; dice *= 0x5bd1e995; dice ^= dice >> 15;
                    int kind = r.w < 0 ? (int)(dice % headed) : headed + (int)(dice % (kinds - headed));
                    float tall = Mathf.Abs(r.w), wide = .55f + .5f * tall;
                    var at = to * Matrix4x4.TRS(r, Quaternion.Euler(0, dice / 256 % 360, 0), new Vector3(wide, tall, wide));
                    (stand[kind] ??= new()).Add(at);
                    box.Encapsulate(at.MultiplyPoint3x4(new Vector3(0, 1.4f, 0)));
                    box.Encapsulate(at.MultiplyPoint3x4(Vector3.zero));
                }
                box.Expand(1);
                _patches.Add(new Patch { Box = box, Stand = stand.Select(s => s?.ToArray()).ToArray() });
            }
            RenderPipelineManager.beginCameraRendering += Draw;
        }

        void OnDisable() => RenderPipelineManager.beginCameraRendering -= Draw;

        void Draw(ScriptableRenderContext context, Camera lens)
        {
            if (!Stuff || lens.cameraType == CameraType.Preview || (lens.cullingMask & 1 << gameObject.layer) == 0) return;
            GeometryUtility.CalculateFrustumPlanes(lens, Sides);
            var eye = lens.transform.position;
            int kinds = Plants.Length / 2;
            foreach (var patch in _patches)
            {
                float away = Mathf.Sqrt(patch.Box.SqrDistance(eye));
                if (away > Far || !GeometryUtility.TestPlanesAABB(Sides, patch.Box)) continue;
                bool near = away < Near;
                var how = new RenderParams(Stuff) { camera = lens, layer = gameObject.layer, worldBounds = patch.Box, matProps = _set, receiveShadows = true, shadowCastingMode = near ? ShadowCastingMode.On : ShadowCastingMode.Off };
                for (int k = 0; k < kinds; k++)
                    if (patch.Stand[k] is { } stand) Graphics.RenderMeshInstanced(how, Plants[near ? k : k + kinds], 0, stand, Mathf.Min(stand.Length, 1023));
            }
        }
    }
}
