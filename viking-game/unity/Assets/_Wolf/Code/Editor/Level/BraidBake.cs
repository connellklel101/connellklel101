using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Wolf.EditorTools
{
    /// <summary>
    /// Cuts the hanging braids off the hair models and weights them to the head, the back and two joints of their own,
    /// for Wolf.Player.Braid to swing. Run again when EydisHair or hairBlonde (or their Strands) changes.
    /// </summary>
    public static class BraidBake
    {
        const string Out = "Assets/_Wolf/Resources/Braids/";

        [MenuItem("Wolf/Art/Loosen the braids")]
        public static void Batch()
        {
            Directory.CreateDirectory(Out);
            // Where the braid leaves the head, where it goes over the shoulders, and half way down.
            var nape = new Vector3(0, 1.62f, -.1f);
            Cut("Assets/_Wolf/Art/Cast/EydisHair.obj", "EydisHair", nape);
            Cut("Assets/_Wolf/Resources/Strands/EydisHair.obj", "EydisHair_strands", nape);
            Cut("Assets/_Wolf/Art/Folk/hairBlonde.obj", "hairBlonde", default);
            Cut("Assets/_Wolf/Resources/Strands/hairBlonde.obj", "hairBlonde_strands", default);
            AssetDatabase.SaveAssets();
        }

        static float Ease(float from, float to, float x)
        {
            float t = Mathf.Clamp01((x - from) / (to - from));
            return t * t * (3 - 2 * t);
        }

        static void Cut(string path, string name, Vector3 nape)
        {
            var whole = AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponentInChildren<MeshFilter>().sharedMesh;
            using var data = MeshUtility.AcquireReadOnlyMeshData(whole);
            var from = data[0];
            int n = from.vertexCount;
            var at = new Unity.Collections.NativeArray<Vector3>(n, Unity.Collections.Allocator.Temp);
            var normals = new Unity.Collections.NativeArray<Vector3>(n, Unity.Collections.Allocator.Temp);
            var uv = new Unity.Collections.NativeArray<Vector2>(n, Unity.Collections.Allocator.Temp);
            from.GetVertices(at);
            from.GetNormals(normals);
            from.GetUVs(0, uv);
            var weights = new BoneWeight[n];
            bool two = Wolf.Player.Braid.Short(name);
            var free = new bool[n];
            for (int i = 0; i < n; i++)
            {
                var p = at[i];
                // The braid is all that lies below the nape and behind it.
                float head = p.y > nape.y + .03f ? 1 : p.z > nape.z + .03f ? 1 : 1 - Ease(.02f, .11f, nape.z + .03f - p.z);
                float hang = Ease(1.6f, 1.52f, p.y), tail = Ease(1.5f, 1.42f, p.y);
                if (two)
                {
                    float along = Vector3.Dot(p - Wolf.Player.Braid.Upper(true), new Vector3(0, -.8f, -.6f));
                    head = Mathf.Abs(p.x) < .03f ? 1 : 1 - Ease(.005f, .035f, along);
                    hang = 1;
                    tail = Ease(.055f, .095f, along);
                }
                free[i] = head < 1;
                float back = (1 - head) * (1 - hang), joint = (1 - head) * hang * (1 - tail), end = (1 - head) * hang * tail;
                weights[i] = new BoneWeight { boneIndex0 = 0, weight0 = head, boneIndex1 = 1, weight1 = back, boneIndex2 = 2, weight2 = joint, boneIndex3 = 3, weight3 = end };
            }
            List<int> cap = new(), braid = new();
            for (int s = 0; s < from.subMeshCount; s++)
            {
                var sub = new Unity.Collections.NativeArray<int>(from.GetSubMesh(s).indexCount, Unity.Collections.Allocator.Temp);
                from.GetIndices(sub, s);
                for (int i = 0; i < sub.Length; i += 3)
                {
                    var into = free[sub[i]] || free[sub[i + 1]] || free[sub[i + 2]] ? braid : cap;
                    into.Add(sub[i]); into.Add(sub[i + 1]); into.Add(sub[i + 2]);
                }
            }
            Save(cap, name + "_cap", false);
            Save(braid, name + "_braid", true);
            Debug.Log($"[Braids] {name}: {cap.Count / 3} on the head, {braid.Count / 3} in the braid");

            void Save(List<int> tris, string called, bool skinned)
            {
                var map = new Dictionary<int, int>();
                List<Vector3> v = new(), nn = new();
                List<Vector2> u = new();
                List<BoneWeight> w = new();
                for (int i = 0; i < tris.Count; i++)
                {
                    int old = tris[i];
                    if (!map.TryGetValue(old, out int now))
                    {
                        map[old] = now = v.Count;
                        v.Add(at[old]); nn.Add(normals[old]); u.Add(uv[old]); w.Add(weights[old]);
                    }
                    tris[i] = now;
                }
                var mesh = new Mesh { name = called, indexFormat = v.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
                mesh.SetVertices(v);
                mesh.SetNormals(nn);
                mesh.SetUVs(0, u);
                mesh.SetTriangles(tris, 0);
                mesh.RecalculateTangents();
                if (skinned)
                {
                    mesh.boneWeights = w.ToArray();
                    mesh.bindposes = new[]
                    {
                        Matrix4x4.identity, Matrix4x4.identity,
                        Matrix4x4.Translate(-Wolf.Player.Braid.Upper(two)), Matrix4x4.Translate(-Wolf.Player.Braid.Lower(two))
                    };
                }
                mesh.RecalculateBounds();
                var kept = AssetDatabase.LoadAssetAtPath<Mesh>(Out + called + ".asset");
                if (kept) { EditorUtility.CopySerialized(mesh, kept); Object.DestroyImmediate(mesh); }
                else AssetDatabase.CreateAsset(mesh, Out + called + ".asset");
            }
        }
    }
}
