using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Wolf.Cinematics;
using Wolf.Player;
using Wolf.Session;

namespace Wolf.EditorTools
{
    /// <summary>The title's live scene: the Sea-Wolf, crewed and rigged as in the monastery voyage, on Wolf/Open Sea at dawn.</summary>
    static partial class TitleSea
    {
        const string Folder = "Assets/_Wolf/Art/Title/";

        static T Load<T>(string path) where T : UnityEngine.Object
            => AssetDatabase.LoadAssetAtPath<T>(path) ?? throw new FileNotFoundException(path);

        public static TitleVoyage Build(UnityEngine.SceneManagement.Scene title)
        {
            var clouds = CloudMap();
            var stage = new GameObject("Title voyage").AddComponent<TitleVoyage>();
            Borrow(title, stage);

            var sun = new GameObject("Dawn sun", typeof(Light)).GetComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, .75f, .52f);
            sun.intensity = 3.6f;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.LookRotation(-Bearing(150, 12f));
            sun.GetUniversalAdditionalLightData();
            // The far half of the sky, warmer below where the sea throws light back up.
            var fill = new GameObject("Sky light", typeof(Light)).GetComponent<Light>();
            fill.type = LightType.Directional;
            fill.color = new Color(.56f, .70f, .92f);
            fill.intensity = .75f;
            fill.shadows = LightShadows.None;
            fill.transform.rotation = Quaternion.LookRotation(-Bearing(20, 38));

            RenderSettings.sun = sun;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = .0016f;
            RenderSettings.fogColor = new Color(.62f, .52f, .47f);
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(.44f, .54f, .68f);
            RenderSettings.ambientEquatorColor = new Color(.46f, .40f, .38f);
            RenderSettings.ambientGroundColor = new Color(.13f, .20f, .22f);
            RenderSettings.skybox = Keep("DawnSky", "Wolf/Dawn Sky", _ => { });

            var cam = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)) { tag = "MainCamera" }.GetComponent<Camera>();
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.nearClipPlane = .12f;
            cam.farClipPlane = 3000f;
            var data = cam.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;
            data.requiresDepthTexture = data.requiresColorTexture = true;

            Sea();
            Look();
            stage.Lens = cam;
            stage.Sun = sun;
            stage.Clouds = clouds;
            stage.Water = Load<ComputeShader>(Folder + "SeaSim.compute");
            var spray = new GameObject("Spray").transform;
            stage.Drops = Spray("Drops", spray, DropMap(), 9000, 9.81f, 1.25f, .2f, .06f, false);
            stage.Sheet = Spray("Sheets", spray, SheetMap(), 1400, 8.6f, 1.15f, .45f, 1.35f, false);
            stage.Mist = Spray("Mist", spray, MistMap(), 700, 1.1f, .7f, .8f, 2.1f, true);
            stage.Crashes = Enumerable.Range(1, 4).Select(i => Load<AudioClip>("Assets/_Wolf/Audio/Sea/sea_crash_" + i + ".wav")).ToArray();
            stage.SeaBed = Load<AudioClip>("Assets/_Wolf/Audio/Ambience/sea_bed.wav");
            stage.Creak = Load<AudioClip>("Assets/_Wolf/Audio/Ambience/ship_creak.wav");
            return stage;
        }

        static Vector3 Bearing(float degrees, float height) => Quaternion.Euler(-height, degrees, 0) * Vector3.forward;

        // The voyage scene already has the ship rigged, seated and fitted: carry a copy over rather than build a second one.
        static void Borrow(UnityEngine.SceneManagement.Scene title, TitleVoyage stage)
        {
            var from = EditorSceneManager.OpenScene("Assets/_Wolf/Scenes/Levels/act1/" + SessionFlow.MonasteryLevel + ".unity", OpenSceneMode.Additive);
            try
            {
                var abbey = from.GetRootGameObjects().Select(g => g.GetComponentInChildren<Monastery>(true)).First(m => m != null);
                Transform Copy(Transform t)
                {
                    var c = UnityEngine.Object.Instantiate(t.gameObject);
                    c.name = t.name;
                    UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(c, title);
                    c.SetActive(true);
                    return c.transform;
                }
                var ship = Copy(abbey.Ship);
                Transform Same(Transform t) => ship.Find(AnimationUtility.CalculateTransformPath(t, abbey.Ship)) ?? throw new Exception(t.name);
                // Oars and oarsmen share names, so match them by their place among the ship's children.
                Transform Child(Transform t) { while (t.parent != abbey.Ship) t = t.parent; return ship.GetChild(t.GetSiblingIndex()); }
                stage.Ship = ship;
                stage.Oars = abbey.Oars.Select(Child).ToArray();
                stage.Rowers = abbey.Rowers.Select(r => Child(r.transform).GetComponentInChildren<UlfrPose>(true)).ToArray();
                foreach (var r in stage.Rowers) r.enabled = false;
                var hero = Child(abbey.Crew);
                hero.gameObject.SetActive(true);
                hero.localPosition = new Vector3(-.12f, .02f, 2.95f);
                hero.localRotation = Quaternion.Euler(0, 9, 0);
                stage.Ulfr = hero.GetComponentInChildren<UlfrPose>(true);
                var eydis = Copy(abbey.Eydis);
                eydis.SetParent(ship, false);
                eydis.localPosition = new Vector3(.62f, .01f, .75f);
                eydis.localRotation = Quaternion.Euler(0, 24, 0);
                stage.Eydis = eydis.GetComponentInChildren<UlfrPose>(true);
                foreach (var c in ship.GetComponentsInChildren<Collider>(true)) UnityEngine.Object.DestroyImmediate(c);
                stage.Hull = Profile(ship, stage);
                foreach (var f in ship.GetComponentsInChildren<MeshFilter>())
                    if (f.name == "Passage") Billow(f);
            }
            finally { EditorSceneManager.CloseScene(from, true); }
            UnityEngine.SceneManagement.SceneManager.SetActiveScene(title);
        }

        internal static void Billow(MeshFilter sail)
        {
            var im = (ModelImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(sail.sharedMesh));
            if (!im.isReadable) { im.isReadable = true; im.SaveAndReimport(); }
            if (!sail.GetComponent<SailCloth>()) sail.gameObject.AddComponent<SailCloth>();
        }

        /// <summary>Half the hull's width at the waterline in 33 slices, with its slope, and at the rail, read from the planking itself.</summary>
        static Vector2[] Profile(Transform ship, TitleVoyage stage)
        {
            var planks = ship.GetComponentsInChildren<MeshFilter>().First(f => f.name == "Clinker");
            var v = planks.sharedMesh.vertices; // she hangs at the ship's own origin
            var t = planks.sharedMesh.triangles;
            float[] Widths(params float[] heights)
            {
                var half = new float[33];
                foreach (float height in heights)
                for (int k = 0; k < t.Length; k++)
                {
                    float y = stage.Waterline + height;
                    Vector3 a = v[t[k]], b = v[t[k % 3 == 2 ? k - 2 : k + 1]];
                    if ((a.y - y) * (b.y - y) > 0 || Mathf.Approximately(a.y, b.y)) continue;
                    var p = Vector3.Lerp(a, b, (y - a.y) / (b.y - a.y));
                    int i = Mathf.RoundToInt(Mathf.InverseLerp(stage.Stern, stage.Stem, p.z) * 32);
                    half[i] = Mathf.Max(half[i], Mathf.Abs(p.x));
                }
                if (half.Max() < 1f || half.Max() > 2.4f) throw new Exception("No waterline on the hull: " + half.Max());
                // A hull only bulges: raise any slice no plank edge crossed to the line between its neighbours.
                half[0] = half[32] = 0;
                for (int i = 1; i < 32; i++)
                for (int l = 0; l < i; l++)
                for (int r = i + 1; r < 33; r++)
                    half[i] = Mathf.Max(half[i], Mathf.Lerp(half[l], half[r], (i - l) / (float)(r - l)));
                return half;
            }
            stage.HullTop = Widths(.48f, .56f, .64f);
            var line = Widths(0f, .06f);
            float cell = (stage.Stem - stage.Stern) / 32;
            Debug.Log("[Title] waterline " + string.Join(" ", line.Select(h => h.ToString("0.00"))) + "\n[Title] rail " + string.Join(" ", stage.HullTop.Select(h => h.ToString("0.00"))));
            return line.Select((h, i) => new Vector2(h, (line[Mathf.Min(32, i + 1)] - line[Mathf.Max(0, i - 1)]) / (2 * cell))).ToArray();
        }

        static Material Keep(string name, string shader, Action<Material> set)
        {
            string path = Folder + name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            var s = Shader.Find(shader) ?? throw new Exception(shader);
            if (!m) { m = new Material(s); AssetDatabase.CreateAsset(m, path); }
            m.shader = s;
            set(m);
            EditorUtility.SetDirty(m);
            return m;
        }

        // Rings that widen with distance: fine water by the hull, one sheet to the horizon.
        static void Sea()
        {
            const string path = Folder + "OpenSea.asset";
            const int spokes = 288;
            var radii = new List<float> { 0 };
            for (float r = .12f; r < 2400; r += Mathf.Max(.115f, r * .0212f)) radii.Add(r);
            var points = new List<Vector3>();
            var faces = new List<int>();
            for (int i = 0; i < radii.Count; i++)
            for (int j = 0; j < spokes; j++)
            {
                float a = (j + (i & 1) * .5f) * 2 * Mathf.PI / spokes;
                points.Add(new Vector3(Mathf.Sin(a) * radii[i], 0, Mathf.Cos(a) * radii[i]));
                if (i == 0) continue;
                int n = (j + 1) % spokes, p = (i - 1) * spokes, q = i * spokes;
                if ((i & 1) == 1) faces.AddRange(new[] { p + j, q + j, p + n, p + n, q + j, q + n });
                else faces.AddRange(new[] { p + j, q + j, q + n, p + j, q + n, p + n });
            }
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            bool made = !mesh;
            if (made) mesh = new Mesh { name = "OpenSea" };
            mesh.Clear();
            mesh.indexFormat = IndexFormat.UInt32;
            mesh.SetVertices(points);
            mesh.SetTriangles(faces, 0);
            mesh.bounds = new Bounds(Vector3.zero, new Vector3(4800, 6, 4800));
            if (made) AssetDatabase.CreateAsset(mesh, path);
            EditorUtility.SetDirty(mesh);
            var go = new GameObject("Open sea", typeof(MeshFilter), typeof(MeshRenderer));
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            var r2 = go.GetComponent<MeshRenderer>();
            r2.sharedMaterial = Keep("OpenSea", "Wolf/Open Sea", m => { m.SetTexture("_Ripples", RippleMap()); m.SetTexture("_Foam", FoamMap()); });
            r2.shadowCastingMode = ShadowCastingMode.Off;
        }

        static ParticleSystem Spray(string name, Transform parent, Texture2D sheet, int most, float gravity, float density, float soft, float grow, bool drift)
        {
            var go = new GameObject(name, typeof(ParticleSystem));
            go.transform.SetParent(parent, false);
            var ps = go.GetComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.loop = true;
            main.playOnAwake = true;
            main.maxParticles = most;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = gravity / 9.81f;
            main.startSpeed = 0;
            main.useUnscaledTime = true;
            main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
            var emission = ps.emission; emission.enabled = false;
            var shape = ps.shape; shape.enabled = false;
            var frames = ps.textureSheetAnimation;
            frames.enabled = true;
            frames.numTilesX = frames.numTilesY = 2;
            frames.frameOverTime = 0;
            frames.startFrame = new ParticleSystem.MinMaxCurve(0, .999f);
            var size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.EaseInOut(0, .45f, 1, 1 + grow));
            var fade = ps.colorOverLifetime;
            fade.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                new[] { new GradientAlphaKey(drift ? 0 : .8f, 0), new GradientAlphaKey(1, drift ? .22f : .08f), new GradientAlphaKey(.75f, .5f), new GradientAlphaKey(0, 1) });
            fade.color = g;
            var drag = ps.limitVelocityOverLifetime;
            drag.enabled = true;
            drag.limit = 50;
            drag.dampen = 0;
            drag.drag = drift ? 1.5f : .55f;
            var spin = ps.rotationOverLifetime;
            spin.enabled = true;
            spin.z = new ParticleSystem.MinMaxCurve(-.7f, .7f);
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = Keep(name, "Wolf/Spray", m => { m.SetTexture("_Sheet", sheet); m.SetFloat("_Density", density); m.SetFloat("_Soft", soft); });
            r.sortMode = ParticleSystemSortMode.None;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.maxParticleSize = 2f;
            if (name == "Drops") { r.renderMode = ParticleSystemRenderMode.Stretch; r.velocityScale = .05f; r.lengthScale = 1f; }
            return ps;
        }

        static void Look()
        {
            const string path = Folder + "TitleLook.asset";
            var p = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (!p) { p = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(p, path); }
            T Get<T>() where T : VolumeComponent
            {
                if (p.TryGet(out T c)) return c;
                c = p.Add<T>();
                AssetDatabase.AddObjectToAsset(c, p);
                return c;
            }
            var tone = Get<Tonemapping>(); tone.mode.Override(TonemappingMode.ACES);
            var grade = Get<ColorAdjustments>(); grade.postExposure.Override(.52f); grade.contrast.Override(10f); grade.saturation.Override(9f);
            var balance = Get<WhiteBalance>(); balance.temperature.Override(5f);
            EditorUtility.SetDirty(p);
            var v = new GameObject("Title look", typeof(Volume)).GetComponent<Volume>();
            v.isGlobal = true;
            v.priority = 1;
            v.sharedProfile = p;
        }
    }
}
