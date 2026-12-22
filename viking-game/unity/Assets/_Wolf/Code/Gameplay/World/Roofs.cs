using UnityEngine;

namespace Wolf.World
{
    /// <summary>The roofs under a snow or rain cloud: Wolf/Drift draws no flake or drop beneath them. SolidRefit fills it in.</summary>
    [ExecuteAlways]
    public sealed class Roofs : MonoBehaviour
    {
        public const int Most = 16; // as in Drift.shader
        [Tooltip("Middle x and z, half width and half depth, in metres.")] public Vector4[] Ground = new Vector4[0];
        [Tooltip("Height of the eaves, and how much the roof rises per metre in from them.")] public Vector2[] Eaves = new Vector2[0];

        void OnEnable()
        {
            var ground = new Vector4[Most];
            var eaves = new Vector4[Most];
            int n = Mathf.Min(Ground.Length, Most);
            for (int i = 0; i < n; i++) { ground[i] = Ground[i]; eaves[i] = Eaves[i]; }
            var block = new MaterialPropertyBlock();
            var r = GetComponent<Renderer>();
            r.GetPropertyBlock(block);
            block.SetVectorArray("_Roof", ground);
            block.SetVectorArray("_Eaves", eaves);
            block.SetFloat("_Roofs", n);
            r.SetPropertyBlock(block);
        }
    }
}
