using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Wolf.EditorTools
{
    /// <summary>
    /// The level builders carved reeds as flat spikes into the land's own mesh. This lifts them out of the built levels
    /// and grows bulrushes in the same places. Run again, it finds no spikes left and changes nothing.
    /// </summary>
    static class ReedRefit
    {
        const string Dir = "Assets/_Wolf/Art/Steading/";

        [MenuItem("Wolf/Art/Grow the reeds")]
        public static void Batch()
        {
            var stuff = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Wolf/Art/Field/Reeds.mat");
            if (!stuff) AssetDatabase.CreateAsset(stuff = new Material(Shader.Find("Wolf/Reeds")), "Assets/_Wolf/Art/Field/Reeds.mat");
            stuff.enableInstancing = true;
            var plants = Plants();
            var done = new Dictionary<Mesh, Vector4[]>();
            foreach (string path in EditorBuildSettings.scenes.Select(s => s.path))
            {
                var scene = EditorSceneManager.OpenScene(path);
                int beds = 0;
                foreach (var f in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include))
                {
                    var land = f.sharedMesh;
                    if (!land || !AssetDatabase.GetAssetPath(land).StartsWith(Dir)) continue;
                    if (!done.TryGetValue(land, out var grown)) done[land] = grown = Lift(land);
                    if (grown == null) continue;
                    var bed = f.transform.Find("Reeds") is { } old ? old.gameObject : new GameObject("Reeds");
                    bed.transform.SetParent(f.transform, false);
                    if (!bed.TryGetComponent(out World.ReedBed reeds)) reeds = bed.AddComponent<World.ReedBed>();
                    reeds.Plants = plants; reeds.Stuff = stuff; reeds.Roots = grown;
                    reeds.Dry = scene.name.Contains("cyneburh") ? .8f : scene.name.Contains("farmstead") ? .45f : scene.name.Contains("ashby") ? .25f : 0;
                    beds++;
                }
                if (beds == 0) continue;
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                Debug.Log($"[Reeds] {scene.name}: {beds} bed(s)");
            }
            AssetDatabase.SaveAssets();
        }

        // A spike is one triangle and its own back: a, b, tip then b, a, tip, on a foot 52 mm wide.
        static Vector4[] Lift(Mesh land)
        {
            var at = land.vertices;
            var kept = new List<int[]>();
            var roots = new Dictionary<Vector3Int, float>();   // to the millimetre: how tall
            for (int s = 0; s < land.subMeshCount; s++)
            {
                var tri = land.GetTriangles(s);
                var keep = new List<int>(tri.Length);
                for (int i = 0; i < tri.Length; i += 3)
                {
                    if (i + 5 < tri.Length && at[tri[i]] == at[tri[i + 4]] && at[tri[i + 1]] == at[tri[i + 3]] && at[tri[i + 2]] == at[tri[i + 5]]
                        && Abs(Vector3.Distance(at[tri[i]], at[tri[i + 1]]) - .052f) < .002f)
                    {
                        var foot = Vector3Int.RoundToInt((at[tri[i]] + at[tri[i + 1]]) * 500);
                        roots[foot] = Max(roots.GetValueOrDefault(foot), at[tri[i + 2]].y - at[tri[i]].y);
                        i += 3;
                    }
                    else { keep.Add(tri[i]); keep.Add(tri[i + 1]); keep.Add(tri[i + 2]); }
                }
                kept.Add(keep.ToArray());
            }
            if (roots.Count == 0) return null;
            // Their stalks and heads: 16 mm beams and 54 mm tubes standing within a hand of a foot.
            var near = new Dictionary<Vector2Int, List<(Vector3 at, float tall)>>();
            foreach (var (k, tall) in roots)
            {
                var foot = (Vector3)k / 1000;
                for (int x = -1; x < 2; x++) for (int z = -1; z < 2; z++)
                {
                    var cell = new Vector2Int(FloorToInt(foot.x * 2) + x, FloorToInt(foot.z * 2) + z);
                    if (!near.TryGetValue(cell, out var list)) near[cell] = list = new();
                    list.Add((foot, tall));
                }
            }
            var heads = new HashSet<Vector3Int>();
            bool Stalk(Vector3 a, Vector3 b, Vector3 c)
            {
                if (!near.TryGetValue(new Vector2Int(FloorToInt(a.x * 2), FloorToInt(a.z * 2)), out var list)) return false;
                float p = Vector3.Distance(a, b), q = Vector3.Distance(b, c), r = Vector3.Distance(c, a), thin = Min(p, Min(q, r));
                if (thin > .034f) return false;
                foreach (var (foot, tall) in list)
                    if (new[] { a, b, c }.All(v => v.y > foot.y - .03f && v.y < foot.y + tall * 1.9f + .3f && Abs(v.x - foot.x - .07f) < .13f && Abs(v.z - foot.z - .03f) < .10f))
                    {
                        if (thin > .018f) heads.Add(Vector3Int.RoundToInt(foot * 1000));
                        return true;
                    }
                return false;
            }
            for (int s = 0; s < kept.Count; s++)
            {
                var keep = new List<int>();
                for (int i = 0; i < kept[s].Length; i += 3)
                    if (!Stalk(at[kept[s][i]], at[kept[s][i + 1]], at[kept[s][i + 2]])) keep.AddRange(new[] { kept[s][i], kept[s][i + 1], kept[s][i + 2] });
                kept[s] = keep.ToArray();
            }
            for (int s = 0; s < kept.Count; s++) land.SetTriangles(kept[s], s);
            EditorUtility.SetDirty(land);

            Debug.Log($"[Reeds] {land.name}: {roots.Count} plants, {heads.Count} in head");
            return roots.Select(r => { var p = (Vector3)r.Key / 1000; return new Vector4(p.x, p.y, p.z, Max(r.Value, .5f) * (heads.Contains(r.Key) ? -1.28f : 1.28f)); }).ToArray();
        }

        // Eight plants a metre tall, two of them in head, and the same eight again with fewer cuts for far off.
        static Mesh[] Plants()
        {
            const string file = "Assets/_Wolf/Art/Field/Reeds.asset";
            AssetDatabase.DeleteAsset(file);
            var all = new Mesh[16];
            for (int i = 0; i < 16; i++)
            {
                all[i] = Grow(new System.Random(883 + i % 8), i % 8 < 2, i >= 8);
                all[i].name = (i >= 8 ? "Far " : "Near ") + i % 8;
                if (i == 0) AssetDatabase.CreateAsset(all[i], file); else AssetDatabase.AddObjectToAsset(all[i], file);
            }
            return all;
        }

        static Mesh Grow(System.Random dice, bool head, bool far)
        {
            var pos = new List<Vector3>(); var nor = new List<Vector3>(); var hue = new List<Color>(); var uv = new List<Vector2>(); var tri = new List<int>();
            float R(float a, float b) => Lerp(a, b, (float)dice.NextDouble());
            int steps = far ? 2 : 6, sides = far ? 3 : 7;
            for (int k = 0, n = dice.Next(6, 9); k < n; k++)
            {
                // A strap leaf: stiff below, its last third bowing over.
                float turn = R(0, 6.283f), lean = R(.04f, .20f), bow = R(.05f, .42f) * R(.3f, 1), high = R(.55f, 1.12f), wide = R(.0065f, .0115f) * (far ? 1.7f : 1);
                var way = new Vector3(Cos(turn), 0, Sin(turn));
                var side = Quaternion.Euler(0, R(-50, 50), 0) * new Vector3(-way.z, 0, way.x);
                var from = way * R(.01f, .09f) + Vector3.down * .04f;
                float shade = R(.84f, 1.14f);
                int first = pos.Count;
                for (int j = 0; j <= steps; j++)
                {
                    float t = j / (float)steps, over = t * t * t;
                    var p = from + way * high * (lean * t + bow * over) + Vector3.up * high * (t - .42f * bow * over);
                    var up = (way * (lean + 3 * bow * t * t) + Vector3.up * (1 - 1.26f * bow * t * t)).normalized;
                    float w = wide * (j == steps ? .12f : 1 - .35f * t);
                    var face = Vector3.Cross(up, side).normalized;
                    for (int e = -1; e < 2; e += 2) { pos.Add(p + side * e * w); nor.Add((face + side * e * .45f).normalized); hue.Add(new Color(shade, shade, shade, .75f)); uv.Add(new Vector2(t, 0)); }
                    if (j == 0) continue;
                    int b = first + j * 2;
                    tri.AddRange(new[] { b - 2, b - 1, b, b, b - 1, b + 1 });
                }
            }
            if (head)
            {
                float top = R(1.1f, 1.25f), tip = top * R(-.05f, .07f), across = top * R(-.05f, .07f);
                Vector3 Along(float t) => new(tip * t * t, top * t, across * t * t);
                void Rod(float t0, float t1, float r0, float r1, Color c, int rings, bool round)
                {
                    int first = pos.Count;
                    for (int j = 0; j <= rings; j++)
                    {
                        float x = j / (float)rings, t = Lerp(t0, t1, x);
                        float r = round ? r0 * Sqrt(Max(0, 1 - Pow(Abs(x * 2 - 1), 5))) + .002f : Lerp(r0, r1, x);
                        for (int e = 0; e < sides; e++)
                        {
                            var o = new Vector3(Cos(e * 6.2832f / sides), 0, Sin(e * 6.2832f / sides));
                            pos.Add(Along(t) + o * r); nor.Add(o); hue.Add(c); uv.Add(new Vector2(t, 0));
                            if (j == 0) continue;
                            int b = first + j * sides + e, d = first + j * sides + (e + 1) % sides;
                            tri.AddRange(new[] { b - sides, b, d - sides, d - sides, b, d });
                        }
                    }
                }
                Rod(0, 1, .0042f, .0014f, new Color(1, 1, 1, .5f), far ? 2 : 5, false);
                Rod(1 - .17f / top, 1 - .045f / top, .0125f, 0, new Color(.125f, .06f, .026f, 0), far ? 3 : 7, true);
            }
            var mesh = new Mesh();
            mesh.SetVertices(pos); mesh.SetNormals(nor); mesh.SetColors(hue); mesh.SetUVs(0, uv); mesh.SetTriangles(tri, 0);
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
