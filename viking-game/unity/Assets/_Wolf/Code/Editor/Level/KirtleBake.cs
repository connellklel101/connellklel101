using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Wolf.Player;

namespace Wolf.EditorTools
{
    /// <summary>
    /// Gives the skirt and the fur mantle that are modelled into the full bodies (the cast, raiders and fyrd) weights on
    /// bones of their own, which Kirtle hangs. Only weights and bind poses change: at rest nobody looks different.
    /// Safe to run again. Run it after anything that makes the bodies in HandBodies or the winter pelt anew.
    /// </summary>
    public static class KirtleBake
    {
        const string Bodies = "Assets/_Wolf/Resources/HandBodies/", Pelt = "Assets/_Wolf/Resources/WinterPelt.asset";
        const int Rings = 72, Heights = 46;

        [MenuItem("Wolf/Art/Hang the skirts")]
        public static void Batch()
        {
            int n = 0;
            Mesh like = null;
            foreach (string path in Directory.GetFiles(Bodies, "*.asset"))
            {
                var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
                if (mesh.vertexCount < 38000) continue; // the lighter bodies wear separate garments
                if (mesh.name == "Ulfr") like = mesh;
                if (mesh.bindposeCount != Kirtle.Body) continue;
                mesh.boneWeights = Weigh(mesh);
                Bind(mesh);
                n++;
            }
            var pelt = AssetDatabase.LoadAssetAtPath<Mesh>(Pelt);
            if (pelt.bindposeCount == Kirtle.Body)
            {
                Follow(pelt, like);
                Bind(pelt);
                n++;
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"[Kirtle] {n} meshes given skirt bones");
        }

        static void Bind(Mesh mesh)
        {
            var bind = mesh.bindposes.ToList();
            for (int i = 0; i < Kirtle.Flaps + Kirtle.Panels; i++) bind.Add(bind[Kirtle.Like(i)]);
            mesh.bindposes = bind.ToArray();
            EditorUtility.SetDirty(mesh);
        }

        static float Smooth(float from, float to, float x)
        {
            float t = Mathf.Clamp01((x - from) / (to - from));
            return t * t * (3 - 2 * t);
        }

        static BoneWeight[] Weigh(Mesh mesh)
        {
            var p = mesh.vertices.Select(v => v * 100).ToArray();
            var cloth = Cloth(mesh, p);
            var weights = mesh.boneWeights;
            var sum = new float[Kirtle.Body + Kirtle.Flaps + Kirtle.Panels];
            for (int i = 0; i < p.Length; i++)
            {
                float flap = Mantle(p[i]), skirt = cloth[i];
                if (flap <= 0 && skirt <= 0) continue;
                System.Array.Clear(sum, 0, sum.Length);
                var w = weights[i];
                float free = skirt * Smooth(Kirtle.Belt + .01f, .82f, p[i].z), keep = (1 - free) * (1 - flap);
                void Old(int bone, float weight)
                {
                    // The cloth at the belt goes with the pelvis, not with a thigh.
                    if (bone is >= 13 and <= 20) { sum[bone] += weight * keep * (1 - skirt); sum[0] += weight * keep * skirt; }
                    else sum[bone] += weight * keep;
                }
                Old(w.boneIndex0, w.weight0);
                Old(w.boneIndex1, w.weight1);
                Old(w.boneIndex2, w.weight2);
                Old(w.boneIndex3, w.weight3);
                if (free > 0)
                {
                    var (a, b, f) = Between(p[i]);
                    sum[Kirtle.Body + Kirtle.Flaps + a] += free * (1 - f);
                    sum[Kirtle.Body + Kirtle.Flaps + b] += free * f;
                }
                if (flap > 0)
                {
                    float right = Smooth(-.13f, .13f, p[i].x);
                    sum[Kirtle.Body] += flap * (1 - right);
                    sum[Kirtle.Body + 1] += flap * right;
                }
                weights[i] = Best(sum);
            }
            return weights;
        }

        static BoneWeight Best(float[] sum)
        {
            var most = Enumerable.Range(0, sum.Length).OrderByDescending(k => sum[k]).Take(4).ToArray();
            float all = most.Sum(k => sum[k]);
            return new BoneWeight
            {
                boneIndex0 = most[0], weight0 = sum[most[0]] / all, boneIndex1 = most[1], weight1 = sum[most[1]] / all,
                boneIndex2 = most[2], weight2 = sum[most[2]] / all, boneIndex3 = most[3], weight3 = sum[most[3]] / all
            };
        }

        /// <summary>The fur over the back, free toward its lower edge.</summary>
        static float Mantle(Vector3 p) => Mathf.Abs(p.x) > .27f ? 0 :
            .92f * Smooth(1.43f, 1.22f, p.z) * Smooth(1.15f, 1.185f, p.z) * Smooth(.09f, .17f, p.y) * Smooth(.27f, .19f, Mathf.Abs(p.x));

        /// <summary>The two panels a point hangs between. Below the join the slit parts them.</summary>
        static (int, int, float) Between(Vector3 p)
        {
            float bearing = Mathf.Atan2(p.x / .23f, -(p.y - Kirtle.Middle) / .178f) * Mathf.Rad2Deg;
            float u = Mathf.Repeat((bearing + 157.5f) / 45, Kirtle.Panels);
            int a = (int)u % Kirtle.Panels;
            float f = u - Mathf.Floor(u);
            if (a == 3) f = Mathf.Lerp(f, p.x < .016f ? 0 : 1, Smooth(.93f, .87f, p.z));
            return (a, (a + 1) % Kirtle.Panels, f);
        }

        /// <summary>1 on the skirt, 0 on the legs, and a soft change where the two are joined out of sight.</summary>
        static float[] Cloth(Mesh mesh, Vector3[] p)
        {
            // How far out the outline stands on each bearing, centimetre by centimetre.
            var outline = new float[Rings, Heights];
            var ring = new int[p.Length];
            var far = new float[p.Length];
            bool Zone(int i) => p[i].z > .55f && p[i].z < 1 && Mathf.Abs(p[i].x) < .33f;
            int Row(int i) => (int)((p[i].z - .55f) / .01f);
            for (int i = 0; i < p.Length; i++)
            {
                if (!Zone(i)) continue;
                far[i] = new Vector2(p[i].x, p[i].y + .02f).magnitude;
                ring[i] = (int)((Mathf.Atan2(p[i].x, -(p[i].y + .02f)) + Mathf.PI) / (2 * Mathf.PI) * Rings) % Rings;
                outline[ring[i], Row(i)] = Mathf.Max(outline[ring[i], Row(i)], far[i]);
            }
            var cloth = new float[p.Length];
            var held = new bool[p.Length];
            for (int i = 0; i < p.Length; i++)
            {
                if (!Zone(i)) { cloth[i] = p[i].z >= 1 && p[i].z < 1.1f && Mathf.Abs(p[i].x) < .33f ? 1 : 0; continue; }
                float most = 0;
                for (int r = -1; r < 2; r++)
                    for (int h = -1; h < 2; h++)
                        most = Mathf.Max(most, outline[(ring[i] + r + Rings) % Rings, Mathf.Clamp(Row(i) + h, 0, Heights - 1)]);
                float hem = .697f + .05f * p[i].y, gap = most - far[i];
                bool high = p[i].z > .8f && Mathf.Abs(p[i].x) > .09f;
                if (p[i].z > hem && (high || gap < (Mathf.Abs(p[i].x) > .17f ? .085f : .05f))) cloth[i] = 1;
                held[i] = cloth[i] > 0 && p[i].z > hem + .012f && (high || gap < .03f) || p[i].z < hem - .045f;
            }
            // Seams split the vertices, so spread it by place and not by index.
            var place = new Dictionary<Vector3Int, int>();
            var at = new int[p.Length];
            for (int i = 0; i < p.Length; i++)
            {
                var key = Vector3Int.RoundToInt(p[i] * 20000);
                if (!place.TryGetValue(key, out at[i])) place[key] = at[i] = place.Count;
            }
            var value = new float[place.Count];
            var fixedAt = new bool[place.Count];
            for (int i = 0; i < p.Length; i++) { value[at[i]] = Mathf.Max(value[at[i]], cloth[i]); fixedAt[at[i]] |= held[i] || !Zone(i); }
            var tris = mesh.triangles;
            for (int pass = -1; pass < 7; pass++)
            {
                var sum = new float[value.Length];
                var count = new int[value.Length];
                for (int t = 0; t < tris.Length; t += 3)
                    for (int k = 0; k < 3; k++)
                    {
                        int a = at[tris[t + k]], b = at[tris[t + (k + 1) % 3]];
                        sum[a] += value[b]; sum[b] += value[a];
                        count[a]++; count[b]++;
                    }
                // First of all no speck of the one is left alone in the other.
                if (pass < 0) for (int i = 0; i < value.Length; i++) { if (count[i] > 0 && Mathf.Abs(value[i] - sum[i] / count[i]) > .6f) { value[i] = 1 - value[i]; fixedAt[i] = false; } }
                else for (int i = 0; i < value.Length; i++) if (!fixedAt[i] && count[i] > 0) value[i] = Mathf.Lerp(value[i], sum[i] / count[i], .7f);
            }
            for (int i = 0; i < p.Length; i++) cloth[i] = value[at[i]];
            return cloth;
        }

        /// <summary>Each hair of the pelt moves with the piece of mantle it grows from.</summary>
        static void Follow(Mesh pelt, Mesh body)
        {
            var from = body.vertices;
            var own = body.boneWeights;
            var weights = pelt.boneWeights;
            var p = pelt.vertices;
            bool Loose(in BoneWeight w) => w.boneIndex0 is Kirtle.Body or Kirtle.Body + 1 || w.boneIndex1 is Kirtle.Body or Kirtle.Body + 1
                || w.boneIndex2 is Kirtle.Body or Kirtle.Body + 1 || w.boneIndex3 is Kirtle.Body or Kirtle.Body + 1;
            var near = Enumerable.Range(0, from.Length).Where(i => from[i].y > .0004f && from[i].z is > .0112f and < .0155f).ToArray();
            // Eight vertices to a tuft, the first of them at its root.
            for (int t = 0; t < p.Length; t += 8)
            {
                int best = -1;
                float least = float.MaxValue;
                foreach (int i in near)
                {
                    float d = (from[i] - p[t]).sqrMagnitude;
                    if (d < least) { least = d; best = i; }
                }
                if (Loose(own[best])) for (int k = 0; k < 8; k++) weights[t + k] = own[best];
            }
            pelt.boneWeights = weights;
        }
    }
}
