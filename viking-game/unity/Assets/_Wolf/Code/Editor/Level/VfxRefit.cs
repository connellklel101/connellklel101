using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Curve = UnityEngine.ParticleSystem.MinMaxCurve;

namespace Wolf.EditorTools
{
    /// <summary>
    /// Retunes the fires, embers, smoke and weather already saved in the built levels, in place: no object is added,
    /// moved or removed. Everything is worked out from each system's name and emitting box, so running it again changes nothing.
    /// </summary>
    static class VfxRefit
    {
        const string Fx = "Assets/_Wolf/Resources/Fx/";

        [MenuItem("Wolf/Art/Refit fires, smoke and weather")]
        public static void Batch()
        {
            Materials();
            foreach (string path in EditorBuildSettings.scenes.Select(s => s.path).Where(p => p.Contains("/act1/")))
            {
                var scene = EditorSceneManager.OpenScene(path);
                var all = Object.FindObjectsByType<ParticleSystem>(FindObjectsInactive.Include);
                if (all.Length == 0) continue;
                foreach (var ps in all) Refit(ps);
                Tend();
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                Debug.Log($"[Vfx] {scene.name}: {all.Length} effects");
            }
        }

        internal static void Materials()
        {
            foreach (string name in new[] { "FlameNoise", "Vapour", "Splat", "Chips", "Rings" })
            {
                var map = (TextureImporter)AssetImporter.GetAtPath(Fx + name + ".png");
                var wrap = name == "FlameNoise" ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
                if (!map.sRGBTexture && map.wrapMode == wrap) continue;
                map.sRGBTexture = false;
                map.wrapMode = wrap;
                map.textureCompression = TextureImporterCompression.CompressedHQ;
                map.SaveAndReimport();
            }
            Texture Map(string name) => AssetDatabase.LoadAssetAtPath<Texture2D>(Fx + name + ".png");
            Keep(Surfaces.Dir + "/Hearth.mat", "Wolf/Hearth", m => m.SetTexture("_Noise", Map("FlameNoise")));
            void Vapour(string name, string sheet, float density, float wrap, float gloss, float soft, Vector2 near, float bias = 0) =>
                Keep(Fx + name + ".mat", "Wolf/Vapour", m =>
                {
                    m.SetTexture("_Sheet", Map(sheet));
                    m.SetFloat("_Density", density); m.SetFloat("_Wrap", wrap); m.SetFloat("_Gloss", gloss);
                    m.SetFloat("_Soft", soft); m.SetVector("_Near", near); m.SetFloat("_Bias", bias);
                });
            Vapour("Smoke", "Vapour", 1.25f, .8f, 0, .5f, new(1.6f, 4.2f));
            Vapour("Puff", "Vapour", 1.1f, .8f, 0, .12f, new(.2f, .55f));
            Vapour("Splat", "Splat", 1.2f, .25f, .8f, 0, new(.2f, .5f));
            Vapour("Stain", "Splat", 1.1f, 0, .2f, 0, new(.1f, .3f), -1);
            Vapour("Chips", "Chips", 1.4f, .2f, .05f, 0, new(.2f, .5f));
            Vapour("Rings", "Rings", .8f, .3f, .6f, 0, new(.1f, .3f), -1);
            Keep(Fx + "Spark.mat", "Wolf/Spark", m => m.SetFloat("_Power", 4.5f));
            Keep(Fx + "Ribbon.mat", "Wolf/Spark", m => { m.SetFloat("_Power", 1); m.SetFloat("_Flat", 1); });
        }

        static void Keep(string path, string shader, System.Action<Material> set)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!mat) AssetDatabase.CreateAsset(mat = new Material(Shader.Find(shader)), path);
            mat.shader = Shader.Find(shader);
            set(mat);
            EditorUtility.SetDirty(mat);
        }

        static Material Mat(string name) => AssetDatabase.LoadAssetAtPath<Material>(Fx + name + ".mat");

        internal static void Refit(ParticleSystem ps)
        {
            switch (ps.name)
            {
                case "Fire": case "Flame": case "Roof blaze": case "Beacon fire": Fire(ps); break;
                case "Cinders": case "Embers": Embers(ps); break;
                case "Rain at the east gate": Rain(ps); break;
                case "Feast dust": Motes(ps); break;
                case "Flurries": case "Winter flurries": case "River snow": case "Fen snow": case "Mere snow": Snow(ps); break;
                case "Ford spray": case "Meltwater": break;
                default: Smoke(ps); break;
            }
        }

        static void Fire(ParticleSystem ps)
        {
            var shape = ps.shape;
            var r = ps.GetComponent<ParticleSystemRenderer>();
            var box = shape.scale;
            // The tongues lean over the edge of their bed, so a small one is drawn in: once, and undone here to measure it again.
            const float drawn = .7f, widest = 1.5f;
            if (r.renderMode == ParticleSystemRenderMode.VerticalBillboard)
                box = new Vector3(box.x < widest * drawn ? box.x / drawn : box.x, box.y < widest * drawn ? box.y / drawn : box.y, box.z);
            else
                shape.scale = new Vector3(box.x < widest ? box.x * drawn : box.x, box.y < widest ? box.y * drawn : box.y, box.z);
            float small = Mathf.Min(box.x, box.y), large = Mathf.Max(box.x, box.y);
            float high = 1.25f * Mathf.Pow(Mathf.Sqrt(small * Mathf.Min(large, 1.6f * small)), .75f);
            if (large > 6 * small) high *= .78f;                              // a long hearth indoors burns low
            else if (ps.transform.position.y > 3 && small > .5f) high *= 1.4f;   // a burning roof, with the wind under it
            else if (small > .5f && small < 1.5f) high *= 1.35f;                  // a campfire clears its logs
            high = Mathf.Min(high, 3.1f);
            float wide = (small > 1.4f ? .8f : .56f) * high, life = .5f + .3f * high;
            int alive = Mathf.Clamp(Mathf.RoundToInt(9 + 8 * small * large / (wide * wide)), 11, 150);
            if (ps.transform.position.y > 3 && small > 1.4f) alive = Mathf.Min(150, alive * 9 / 5);   // half of a roof's tongues start under its thatch
            var main = ps.main;
            main.startSize3D = true;
            main.startSizeX = new Curve(wide * .7f, wide * 1.2f);
            main.startSizeY = new Curve(high * .45f, high * 1.2f);
            main.startSpeed = new Curve(.03f * high, .24f * high);
            main.startLifetime = new Curve(life * .7f, life * 1.25f);
            main.startRotation = 0;
            main.startColor = Color.white;
            main.maxParticles = alive * 2;
            var emission = ps.emission;
            emission.rateOverTime = alive / life;
            var sway = ps.noise;
            sway.enabled = false;
            var wind = ps.velocityOverLifetime;
            wind.x = .05f * high;
            Fade(ps, new Color(1, .96f, .9f), new Color(1, .80f, .62f), (0, .9f), (.6f, .9f), (1, .55f));
            Grow(ps, AnimationCurve.EaseInOut(0, .62f, 1, 1.08f));
            r.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(Surfaces.Dir + "/Hearth.mat");
            r.renderMode = ParticleSystemRenderMode.VerticalBillboard;
            r.pivot = new Vector3(0, .32f, 0);
            r.sortMode = ParticleSystemSortMode.None;
            r.maxParticleSize = 3;
            r.SetActiveVertexStreams(new() { ParticleSystemVertexStream.Position, ParticleSystemVertexStream.Color,
                ParticleSystemVertexStream.UV, ParticleSystemVertexStream.AgePercent, ParticleSystemVertexStream.StableRandomX });
        }

        static void Embers(ParticleSystem ps)
        {
            var box = ps.shape.scale;
            var main = ps.main;
            main.startSize = new Curve(.005f, .014f);
            main.startLifetime = new Curve(.9f, 2.6f);
            main.startSpeed = new Curve(.5f, 1.7f);
            var emission = ps.emission;
            emission.rateOverTime = Mathf.Clamp(2.2f + 3 * box.x * box.y, 2.5f, 26);
            main.maxParticles = 80;
            var curl = ps.noise;
            curl.enabled = true;
            curl.strength = .55f;
            curl.frequency = .9f;
            curl.scrollSpeed = .5f;
            curl.quality = ParticleSystemNoiseQuality.Low;
            Fade(ps, new Color(1, .62f, .22f), new Color(1, .16f, .02f), (0, 0), (.06f, 1), (.55f, .8f), (1, 0));
            Grow(ps, AnimationCurve.Linear(0, 1, 1, .5f));
            var r = ps.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = Mat("Spark");
            r.renderMode = ParticleSystemRenderMode.Stretch;
            r.velocityScale = .012f;
            r.lengthScale = 1.1f;
            r.sortMode = ParticleSystemSortMode.None;
        }

        static void Smoke(ParticleSystem ps)
        {
            var frames = ps.textureSheetAnimation;
            if (!frames.enabled)   // once: more puffs, larger and thinner, so they run together into a plume
            {
                var air = ps.main;
                air.startSize = new Curve(air.startSize.constantMin * 1.2f, air.startSize.constantMax * 1.6f);
                air.maxParticles = Mathf.CeilToInt(air.maxParticles * 1.8f);
                air.startColor = new Color(1, 1, 1, .62f);
                var rate = ps.emission;
                rate.rateOverTimeMultiplier *= 1.7f;
            }
            frames.enabled = true;
            frames.numTilesX = frames.numTilesY = 2;
            frames.frameOverTime = 0;
            frames.startFrame = new Curve(0, .999f);
            var main = ps.main;
            main.startRotation = new Curve(0, 2 * Mathf.PI);
            var spin = ps.rotationOverLifetime;
            spin.enabled = true;
            spin.z = new Curve(-.22f, .22f);
            var r = ps.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = Mat("Smoke");
            r.sortMode = ParticleSystemSortMode.OldestInFront;
            r.maxParticleSize = 2;
        }

        static void Snow(ParticleSystem ps)
        {
            var main = ps.main;
            main.startSize = new Curve(.018f, .052f);
            var drift = ps.noise;
            drift.enabled = true;
            drift.strength = .34f;
            drift.frequency = .35f;
            drift.scrollSpeed = .2f;
            drift.quality = ParticleSystemNoiseQuality.Low;
            var r = ps.GetComponent<ParticleSystemRenderer>();
            r.minParticleSize = .0009f;
            r.maxParticleSize = .03f;
            r.sortMode = ParticleSystemSortMode.None;
        }

        static void Motes(ParticleSystem ps)
        {
            var main = ps.main;
            main.startSize = new Curve(.004f, .013f);
            ps.GetComponent<ParticleSystemRenderer>().maxParticleSize = .01f;
        }

        static void Rain(ParticleSystem ps)
        {
            var main = ps.main;
            main.startSize = new Curve(.008f, .016f);
            var r = ps.GetComponent<ParticleSystemRenderer>();
            r.renderMode = ParticleSystemRenderMode.Stretch;
            r.velocityScale = .045f;
            r.lengthScale = 1;
            r.sortMode = ParticleSystemSortMode.None;
        }

        /// <summary>Firelight that stood still joins the level's own flicker.</summary>
        static void Tend()
        {
            var tender = Object.FindObjectsByType<World.Firelight>(FindObjectsInactive.Include).OrderBy(f => f.name).FirstOrDefault();
            if (!tender) return;
            var tended = Object.FindObjectsByType<World.Firelight>(FindObjectsInactive.Include).SelectMany(f => f.Fires).ToHashSet();
            tender.Fires = tender.Fires.Concat(Object.FindObjectsByType<Light>(FindObjectsInactive.Include).Where(l => !tended.Contains(l) &&
                (l.name is "Firelight" or "Torchlight" or "Porch light" or "Roof glow" or "Beam glow" or "Reflected fire" or "Eave light" or "Ember light"))).ToArray();
            EditorUtility.SetDirty(tender);
        }

        static void Fade(ParticleSystem ps, Color from, Color to, params (float At, float Alpha)[] alpha)
        {
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(from, 0), new GradientColorKey(to, .85f) }, alpha.Select(k => new GradientAlphaKey(k.Alpha, k.At)).ToArray());
            var fade = ps.colorOverLifetime;
            fade.enabled = true;
            fade.color = g;
        }

        static void Grow(ParticleSystem ps, AnimationCurve curve)
        {
            var size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new Curve(1, curve);
        }
    }
}
