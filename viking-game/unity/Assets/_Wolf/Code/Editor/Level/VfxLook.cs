using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using V = UnityEngine.Vector3;

namespace Wolf.EditorTools
{
    /// <summary>Stills of the fires, smoke and weather in the built levels, by day and by night: Logs/VfxLook.</summary>
    static class VfxLook
    {
        static string Folder => "Logs/VfxLook" + Argument("-look");
        static string Argument(string name)
        {
            var all = System.Environment.GetCommandLineArgs();
            int i = System.Array.IndexOf(all, name);
            return i < 0 ? "" : all[i + 1];
        }

        /// <summary>Two or three fires of each level (-only name,name), each from three distances.</summary>
        public static void Fires()
        {
            Directory.CreateDirectory(Folder);
            string only = Argument("-only");
            foreach (string path in EditorBuildSettings.scenes.Select(s => s.path).Where(p => p.Contains("/act1/") && (only == "" || only.Split(',').Any(p.Contains))))
            {
                EditorSceneManager.OpenScene(path);
                var lens = Lens();
                var sun = Object.FindObjectsByType<Light>().First(l => l.type == LightType.Directional);
                var day = (sun.color, sun.intensity, sun.transform.rotation, RenderSettings.fogColor, RenderSettings.ambientLight, RenderSettings.ambientIntensity);
                var all = Object.FindObjectsByType<ParticleSystem>(FindObjectsInactive.Include);
                // One of each size of fire, smallest first; then the thickest smoke.
                var fires = all.Where(p => p.name is "Fire" or "Flame" or "Roof blaze" or "Beacon fire")
                    .GroupBy(p => Mathf.RoundToInt(3 * Mathf.Log(p.shape.scale.x * p.shape.scale.y, 2))).OrderBy(g => g.Key).Select(g => g.First()).ToList();
                if (fires.Count > 4) fires = new[] { 0, fires.Count / 3, fires.Count * 2 / 3, fires.Count - 1 }.Select(i => fires[i]).ToList();
                int n = 0;
                foreach (var fire in fires)
                {
                    for (var t = fire.transform; t; t = t.parent) t.gameObject.SetActive(true);
                    Settle(fire.transform.position);
                    float size = Mathf.Clamp(Mathf.Sqrt(fire.shape.scale.x * fire.shape.scale.y), .3f, 2.5f);
                    foreach (bool night in new[] { false, true })
                    {
                        if (night) { sun.color = new Color(.49f, .61f, 1); sun.intensity = .21f; RenderSettings.fogColor = new Color(.05f, .09f, .16f); RenderSettings.ambientIntensity = day.ambientIntensity * .3f; }
                        for (int k = 0; k < 2; k++)
                        {
                            Stand(lens, fire.transform.position + V.up * (.25f + .3f * size), k == 0 ? 1f + size : 3.4f + 1.6f * size);
                            lens.Render();
                            Take(lens, $"{Folder}/{Path.GetFileNameWithoutExtension(path)}_{n}_{(night ? "night" : "day")}_{k}.png");
                        }
                    }
                    (sun.color, sun.intensity, sun.transform.rotation, RenderSettings.fogColor, RenderSettings.ambientLight, RenderSettings.ambientIntensity) = day;
                    n++;
                }
            }
        }

        /// <summary>Falling snow, rain and hall dust beside whoever stands nearest the middle of it.</summary>
        public static void Air()
        {
            Directory.CreateDirectory(Folder);
            foreach (string path in EditorBuildSettings.scenes.Select(s => s.path).Where(p => p.Contains("/act1/")))
            {
                EditorSceneManager.OpenScene(path);
                var lens = Lens();
                foreach (var air in Object.FindObjectsByType<ParticleSystem>(FindObjectsInactive.Include).Where(p => p.name.EndsWith("lurries") || p.name.EndsWith(" snow") || p.name is "Rain at the east gate" or "Feast dust").GroupBy(p => p.name).Select(g => g.First()))
                {
                    for (var t = air.transform; t; t = t.parent) t.gameObject.SetActive(true);
                    var who = Object.FindObjectsByType<Player.UlfrPose>().OrderBy(p => V.ProjectOnPlane(p.transform.position - air.transform.position, V.up).sqrMagnitude).First();
                    air.Simulate(air.main.startLifetime.constantMax * 1.2f, true, true);
                    V at = who.transform.position, off = air.transform.InverseTransformPoint(at), half = air.shape.scale / 2;
                    if (Mathf.Abs(off.x) > half.x || Mathf.Abs(off.y) > half.y)
                        at = Physics.Raycast(air.transform.position, V.down, out var ground, 40, ~0, QueryTriggerInteraction.Ignore) ? ground.point : air.transform.position + V.down * 5;
                    Stand(lens, at + V.up * 1.45f, 3.2f);
                    lens.Render();
                    Take(lens, $"{Folder}/{Path.GetFileNameWithoutExtension(path)}_{air.name}.png");
                }
            }
        }

        /// <summary>What all the particles cost to draw at 1440p, close to each level's largest fire: Logs/VfxCost.txt.</summary>
        public static void Cost()
        {
            var lines = new List<string>();
            foreach (string path in EditorBuildSettings.scenes.Select(s => s.path).Where(p => p.Contains("/act1/")))
            {
                EditorSceneManager.OpenScene(path);
                var fire = Object.FindObjectsByType<ParticleSystem>().Where(p => p.name is "Fire" or "Flame" or "Roof blaze" or "Beacon fire").OrderByDescending(p => p.shape.scale.x * p.shape.scale.y).FirstOrDefault();
                if (!fire) continue;
                var lens = Lens();
                Settle(fire.transform.position);
                Stand(lens, fire.transform.position + V.up * .5f, 3);
                var rt = new RenderTexture(2560, 1440, 24, RenderTextureFormat.DefaultHDR);
                var dot = new Texture2D(1, 1, TextureFormat.RGBAFloat, false);
                lens.targetTexture = rt;
                var all = Object.FindObjectsByType<ParticleSystemRenderer>();
                double Time(bool on)
                {
                    foreach (var r in all) r.enabled = on;
                    var times = new List<double>();
                    for (int i = 0; i < 40; i++)
                    {
                        var watch = System.Diagnostics.Stopwatch.StartNew();
                        lens.Render();
                        RenderTexture.active = rt;
                        dot.ReadPixels(new Rect(0, 0, 1, 1), 0, 0);
                        times.Add(watch.Elapsed.TotalMilliseconds);
                    }
                    return times.OrderBy(t => t).ElementAt(20);
                }
                Time(true);
                double bare = Time(false), full = Time(true), again = Time(false);
                lines.Add($"{Path.GetFileNameWithoutExtension(path)}: {full:0.00} ms with, {bare:0.00} and {again:0.00} without");
                lens.targetTexture = null;
            }
            File.WriteAllLines("Logs/VfxCost.txt", lines);
        }

        /// <summary>What the ground is made of under each person, and which lights beside a fire do not flicker.</summary>
        public static void Survey()
        {
            var lines = new List<string>();
            foreach (string path in EditorBuildSettings.scenes.Select(s => s.path).Where(p => p.Contains("/act1/")))
            {
                EditorSceneManager.OpenScene(path);
                Physics.SyncTransforms();
                lines.Add("== " + path);
                var ground = new Dictionary<string, int>();
                foreach (var p in Object.FindObjectsByType<Player.UlfrPose>(FindObjectsInactive.Include))
                for (int i = 0; i < 4; i++)
                {
                    var at = p.transform.position + Quaternion.Euler(0, i * 90, 0) * V.forward * 2f + V.up;
                    string key = "nothing";
                    if (Physics.Raycast(at, V.down, out var hit, 4, ~0, QueryTriggerInteraction.Ignore))
                    {
                        var r = hit.collider.GetComponent<Renderer>();
                        key = hit.collider.name + " <" + hit.collider.GetType().Name + "> " + (r ? (r.enabled ? "" : "(hidden) ") + string.Join("+", r.sharedMaterials.Where(m => m).Select(m => m.name).Take(5)) : "no renderer");
                    }
                    ground[key] = ground.GetValueOrDefault(key) + 1;
                }
                lines.AddRange(ground.OrderByDescending(g => g.Value).Take(22).Select(g => $"  {g.Value} {g.Key}"));
                var tended = new HashSet<Light>(Object.FindObjectsByType<World.Firelight>(FindObjectsInactive.Include).SelectMany(f => f.Fires));
                tended.UnionWith(Object.FindObjectsByType<Stealth.Hazard>(FindObjectsInactive.Include).Select(h => h.Glow));
                var lamps = Object.FindObjectsByType<Light>(FindObjectsInactive.Include).Where(l => l.type != LightType.Directional).ToArray();
                lines.Add($"  lights {lamps.Length}, flickering {lamps.Count(tended.Contains)}, still: " + string.Join(", ", lamps.Where(l => !tended.Contains(l)).GroupBy(l => l.name).Select(g => g.Key + " x" + g.Count())));
                lines.Add("  water: " + string.Join(", ", Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include).Where(r => r.sharedMaterial && r.sharedMaterial.shader.name == "Wolf/Current").Select(r => r.name + r.bounds)));
            }
            File.WriteAllLines("Logs/VfxSurvey.txt", lines);
        }

        internal static Camera Lens()
        {
            var lens = new GameObject("Look", typeof(Camera)).GetComponent<Camera>();
            lens.fieldOfView = 50; lens.nearClipPlane = .1f;
            lens.Render();
            return lens;
        }

        internal static void Settle(V near)
        {
            foreach (var ps in Object.FindObjectsByType<ParticleSystem>().Where(p => (p.transform.position - near).sqrMagnitude < 2500))
                ps.Simulate(Mathf.Min(8, ps.main.startLifetime.constantMax * 1.5f), false, true);
        }

        /// <summary>Beside a thing at this distance, wherever nothing stands between.</summary>
        internal static void Stand(Camera lens, V at, float far)
        {
            Physics.SyncTransforms();
            float best = -1;
            for (int i = 0; i < 12; i++)
            {
                var way = Quaternion.Euler(-14, i * 30 + 20, 0) * V.back;
                float clear = Physics.SphereCast(at + way * .45f, .12f, way, out var hit, far, ~0, QueryTriggerInteraction.Ignore) ? hit.distance : far;
                if (clear <= best + .01f) continue;
                best = clear;
                lens.transform.position = at + way * Mathf.Max(.8f, Mathf.Min(far, clear + .3f));
            }
            lens.transform.LookAt(at);
        }

        internal static void Take(Camera lens, string file)
        {
            var rt = new RenderTexture(1280, 720, 24);
            lens.targetTexture = rt;
            lens.Render();
            RenderTexture.active = rt;
            var shot = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            shot.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            File.WriteAllBytes(file, shot.EncodeToPNG());
            RenderTexture.active = null;
            lens.targetTexture = null;
            Object.DestroyImmediate(shot);
            rt.Release();
        }
    }
}
