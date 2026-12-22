using System.Collections.Generic;
using UnityEngine;
using Curve = UnityEngine.ParticleSystem.MinMaxCurve;
using R = UnityEngine.Random;
using V = UnityEngine.Vector3;

namespace Wolf.World
{
    public enum Surface { None, Earth, Mud, Snow, Hard, Water }

    /// <summary>
    /// Everything that flies off a blow or a boot: sparks, splinters, blood and its stains, dust, snow and water. One
    /// set of particle systems per scene, made when first needed; each call only emits into them, so nothing runs
    /// or is allocated between blows.
    /// </summary>
    public sealed class Fx : MonoBehaviour
    {
        public const float StainSeconds = 20f;
        const int MostStains = 48;

        static Fx _one;
        internal static Fx One => _one ? _one : _one = new GameObject("Effects").AddComponent<Fx>();

        internal ParticleSystem Sparks, Chips, Blood, Stains, Puffs, Drops, Rings, Motes, Flakes;
        Light _flash;
        readonly Dictionary<Collider, Surface> _known = new();
        MeshRenderer[] _waters;
        ParticleSystem[] _snows;
        static readonly RaycastHit[] Hits = new RaycastHit[12];
        static readonly Color Gore = new(.17f, .006f, .008f);

        void Awake()
        {
            Sparks = Make("Sparks", "Fx/Spark", 160, 1.1f, 1, .25f, .1f);
            Stretch(Sparks, .022f, 1);
            Bounce(Sparks, .35f);
            Chips = Make("Splinters", "Fx/Chips", 96, 1.25f, 1, 1, .8f, 2);
            Spin(Chips, 9);
            Bounce(Chips, .25f);
            Blood = Make("Blood", "Fx/Splat", 160, 1, .5f, 1.25f, .7f, 2);
            Stretch(Blood, .022f, 1);
            Drops = Make("Drops", "HitDroplet", 160, 1, 1, .7f, .8f);
            Stretch(Drops, .02f, 1);
            Puffs = Make("Dust", "Fx/Puff", 200, -.012f, .28f, 1, 0, 2);
            Spin(Puffs, .5f);
            var drag = Puffs.limitVelocityOverLifetime;
            drag.enabled = true;
            drag.limit = 50;
            drag.drag = 2.6f;
            drag.multiplyDragByParticleSize = drag.multiplyDragByParticleVelocity = false;
            Motes = Make("Motes", "HitDroplet", 60, .001f, 1, 1, .5f);
            Fade(Motes, (0, 0), (.3f, 1), (.7f, 1), (1, 0));
            // Flakes near the lens: they come and go all through the air about it, so nobody outruns them.
            Flakes = Make("Flakes", "HitDroplet", 2600, 0, 1, 1, .7f);
            Fade(Flakes, (0, 0), (.2f, .9f), (.8f, .9f), (1, 0));
            var falling = Flakes.main;
            falling.startLifetime = new Curve(2.5f, 4);
            falling.startSpeed = 0;
            falling.startSize = new Curve(.014f, .034f);
            var air = Flakes.shape;
            air.enabled = true;
            air.shapeType = ParticleSystemShapeType.Box;
            air.scale = new V(15, 7, 15);
            var fall = Flakes.velocityOverLifetime;
            fall.enabled = true;
            fall.space = ParticleSystemSimulationSpace.World;
            fall.x = new Curve(.2f, .7f);
            fall.y = new Curve(-1.7f, -.9f);
            fall.z = new Curve(-.1f, .3f);
            var waver = Flakes.noise;
            waver.enabled = true;
            waver.strength = .4f;
            waver.frequency = .4f;
            waver.quality = ParticleSystemNoiseQuality.Low;
            Flakes.GetComponent<ParticleSystemRenderer>().minParticleSize = .0011f;
            var flow = Flakes.emission;
            flow.rateOverTime = 800;
            Stains = Flat("Stains", "Fx/Stain", MostStains, .55f, 1);
            Fade(Stains, (0, 0), (.012f, 0), (.02f, 1), (.6f, .9f), (1, 0));   // the drop is still falling at first
            Rings = Flat("Rings", "Fx/Rings", 40, .15f, 1);
            Fade(Rings, (0, .8f), (.3f, .5f), (1, 0));
            _flash = new GameObject("Flash").AddComponent<Light>();
            _flash.transform.SetParent(transform, false);
            _flash.color = new Color(1, .84f, .62f);
            _flash.range = 5;
            _flash.enabled = false;
            _waters = System.Array.FindAll(FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include), r => r.sharedMaterial && r.sharedMaterial.shader.name == "Wolf/Current");
            _snows = System.Array.FindAll(FindObjectsByType<ParticleSystem>(FindObjectsInactive.Include), p => p.name.EndsWith("lurries") || p.name.EndsWith(" snow"));
            enabled = false;
        }

        /// <summary>True where the level's own snow falls. Its wide fields are thin; about an eye under open sky they are thickened.</summary>
        internal bool Snowfall(V eye, bool roofed)
        {
            bool snows = false;
            foreach (var snow in _snows)
            {
                if (!snow || !snow.isPlaying) continue;
                V at = snow.transform.InverseTransformPoint(eye), half = snow.shape.scale / 2;
                if (!(snows = Mathf.Abs(at.x) < half.x && Mathf.Abs(at.y) < half.y)) continue;
                // Under the same roofs as the snow they thicken (World.Roofs).
                var roofs = new MaterialPropertyBlock();
                snow.GetComponent<Renderer>().GetPropertyBlock(roofs);
                Flakes.GetComponent<Renderer>().SetPropertyBlock(roofs);
                break;
            }
            var flow = Flakes.emission;
            flow.enabled = snows && !roofed;
            if (flow.enabled && !Flakes.isEmitting) Flakes.Play();
            return snows;
        }

        internal void About(V eye, V ahead) => Flakes.transform.position = eye + V.ProjectOnPlane(ahead, V.up).normalized * 5 + V.up;

        ParticleSystem Make(string name, string material, int most, float gravity, float from, float to, float hold, int tiles = 1)
        {
            var ps = new GameObject(name).AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ps.transform.SetParent(transform, false);
            var main = ps.main;
            main.playOnAwake = false;
            main.maxParticles = most;
            main.gravityModifier = gravity;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = ps.emission; emission.enabled = false;
            var shape = ps.shape; shape.enabled = false;
            var size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new Curve(1, new AnimationCurve(new Keyframe(0, from, 0, (to - from) * 2.4f), new Keyframe(1, to, 0, 0)));
            Fade(ps, (0, 1), (Mathf.Max(.02f, hold), 1), (1, 0));
            if (tiles > 1)
            {
                var frames = ps.textureSheetAnimation;
                frames.enabled = true;
                frames.numTilesX = frames.numTilesY = tiles;
                frames.frameOverTime = 0;
                frames.startFrame = new Curve(0, .999f);
            }
            var r = ps.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = Resources.Load<Material>(material);
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.maxParticleSize = 1;
            return ps;
        }

        /// <summary>Marks that lie on whatever they fell on; the oldest makes room for the newest.</summary>
        ParticleSystem Flat(string name, string material, int most, float from, float to)
        {
            var ps = Make(name, material, most, 0, from, to, 1, 2);
            var main = ps.main;
            main.startRotation3D = true;
            main.ringBufferMode = ParticleSystemRingBufferMode.PauseUntilReplaced;
            ps.GetComponent<ParticleSystemRenderer>().alignment = ParticleSystemRenderSpace.World;
            return ps;
        }

        static void Fade(ParticleSystem ps, params (float At, float Alpha)[] keys)
        {
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0) }, System.Array.ConvertAll(keys, k => new GradientAlphaKey(k.Alpha, k.At)));
            var fade = ps.colorOverLifetime;
            fade.enabled = true;
            fade.color = g;
        }

        static void Stretch(ParticleSystem ps, float speed, float length)
        {
            var r = ps.GetComponent<ParticleSystemRenderer>();
            r.renderMode = ParticleSystemRenderMode.Stretch;
            r.velocityScale = speed;
            r.lengthScale = length;
        }

        static void Spin(ParticleSystem ps, float speed)
        {
            var spin = ps.rotationOverLifetime;
            spin.enabled = true;
            spin.z = new Curve(-speed, speed);
        }

        static void Bounce(ParticleSystem ps, float bounce)
        {
            var hit = ps.collision;
            hit.enabled = true;
            hit.type = ParticleSystemCollisionType.World;
            hit.mode = ParticleSystemCollisionMode.Collision3D;
            hit.quality = ParticleSystemCollisionQuality.Low;
            hit.enableDynamicColliders = false;
            hit.maxCollisionShapes = 32;
            hit.bounce = bounce;
            hit.dampen = .35f;
            hit.radiusScale = .3f;
        }

        static void Emit(ParticleSystem ps, V at, V go, float size, float life, Color colour, float roll = 0) =>
            ps.Emit(new ParticleSystem.EmitParams { position = at, velocity = go, startSize = size, startLifetime = life, startColor = colour, rotation = roll }, 1);

        // ---- blows ----

        /// <summary>Steel on steel, thrown along the blow; strength 1 is a parry.</summary>
        public static void Clash(V at, V along, float strength)
        {
            var fx = One;
            for (int i = (int)(30 * strength); i > 0; i--)
            {
                float hot = R.value;
                Emit(fx.Sparks, at + R.insideUnitSphere * .03f, along * R.Range(-.8f, 2.4f) + R.onUnitSphere * R.Range(.7f, 4.6f) + V.up * .8f,
                    R.Range(.006f, .015f), R.Range(.12f, .55f), new Color(1, Mathf.Lerp(.45f, .86f, hot), Mathf.Lerp(.12f, .56f, hot)));
            }
            if (Firelight.Calm) return;
            Emit(fx.Sparks, at, V.zero, .26f * strength, .07f, new Color(1, .80f, .52f, .55f));
            fx._flash.transform.position = at + along * .25f + V.up * .1f;
            fx._flash.intensity = .9f * strength;
            fx._flash.enabled = fx.enabled = true;
        }

        void Update()
        {
            _flash.intensity -= Time.unscaledDeltaTime * 11;
            if (_flash.intensity <= .05f) _flash.enabled = enabled = false;
        }

        /// <summary>Splinters off a shield; strength 1 is a sound block, 3 a shattered board.</summary>
        public static void Splinter(V at, V along, float strength)
        {
            var fx = One;
            for (int i = (int)(8 * strength); i > 0; i--)
            {
                float pale = R.Range(.55f, 1);
                Emit(fx.Chips, at + R.insideUnitSphere * .10f * strength, along * R.Range(.2f, 1.5f) + R.onUnitSphere * R.Range(.5f, 2.2f) + V.up * R.Range(.3f, 1.4f),
                    R.Range(.035f, .075f) * (1 + .5f * (strength - 1) * R.value), R.Range(.5f, 1.3f), new Color(.62f * pale, .44f * pale, .27f * pale), R.Range(0, 360f));
            }
            for (int i = 0; i < 2 + strength; i++)
                Emit(fx.Puffs, at + R.insideUnitSphere * .08f, along * .5f + R.insideUnitSphere * .5f, R.Range(.22f, .4f), R.Range(.4f, .8f), new Color(.55f, .45f, .34f, .3f), R.Range(0, 360f));
        }

        /// <summary>A cut: a short spray out of the wound, and a few heavy drops that mark the ground.</summary>
        public static void Bleed(V at, V along, bool lethal)
        {
            var fx = One;
            var side = V.Cross(V.up, along);
            float force = lethal ? 1.5f : 1;
            for (int i = lethal ? 44 : 22; i > 0; i--)
                Emit(fx.Blood, at + R.insideUnitSphere * .03f, (along * R.Range(.3f, 2f) + side * R.Range(-1.1f, 1.1f) + V.up * R.Range(-.1f, 1.4f)) * force,
                    R.Range(.016f, .062f), R.Range(.22f, .55f), Gore * R.Range(.7f, 1.4f) + Color.black);
            for (int i = 0; i < 3; i++)   // the finest of it hangs as a mist
                Emit(fx.Blood, at, along * R.Range(.3f, .9f) + R.insideUnitSphere * .4f, R.Range(.24f, .40f), R.Range(.16f, .28f), new Color(.20f, .008f, .010f, .5f));
            for (int i = lethal ? 7 : 3; i > 0; i--)
            {
                var land = at + (along * R.Range(.05f, .75f) + side * R.Range(-.45f, .45f)) * force;
                if (Under(land, 2.6f, out var hit) == Surface.None) continue;
                fx.Lay(fx.Stains, hit.point + hit.normal * .006f, hit.normal, R.Range(.09f, .21f) * force, StainSeconds, Gore * .8f + Color.black * .92f);
            }
        }

        void Lay(ParticleSystem ps, V at, V up, float size, float life, Color colour)
        {
            // A particle's face looks back along its z.
            var turn = Quaternion.LookRotation(-up, Quaternion.AngleAxis(R.Range(0, 360), up) * V.Cross(up, V.right + V.forward * .3f));
            ps.Emit(new ParticleSystem.EmitParams { position = at, velocity = V.zero, startSize = size, startLifetime = life, startColor = colour, rotation3D = turn.eulerAngles }, 1);
        }

        // ---- ground ----

        /// <summary>What lies under a point: the level's ground, told by the material its collider wears.</summary>
        internal static Surface Under(V at, float reach, out RaycastHit ground)
        {
            ground = default;
            int n = Physics.RaycastNonAlloc(at + V.up * .4f, V.down, Hits, reach + .4f, ~0, QueryTriggerInteraction.Ignore);
            float best = float.MaxValue;
            for (int i = 0; i < n; i++)
            {
                var hit = Hits[i];
                if (hit.distance >= best || hit.distance <= 0 || hit.normal.y < .5f || hit.collider is CharacterController || hit.rigidbody) continue;
                best = hit.distance;
                ground = hit;
            }
            if (best == float.MaxValue) return Surface.None;
            foreach (var water in One._waters)
            {
                if (!water || !water.gameObject.activeInHierarchy) continue;
                var box = water.bounds;
                float deep = box.max.y - ground.point.y;
                if (deep < .015f || deep > .8f || Mathf.Abs(at.x - box.center.x) > box.extents.x || Mathf.Abs(at.z - box.center.z) > box.extents.z) continue;
                ground.point = new V(at.x, box.max.y, at.z);
                ground.normal = V.up;
                return Surface.Water;
            }
            if (!One._known.TryGetValue(ground.collider, out var kind)) One._known[ground.collider] = kind = KindOf(ground.collider);
            return kind;
        }

        static Surface KindOf(Collider ground)
        {
            var r = ground.GetComponent<Renderer>();
            return !r || !r.sharedMaterial ? Surface.Hard : Kind(r.sharedMaterial.name + (ground.name.Contains("Frozen") ? "snow" : ""));
        }

        /// <summary>A ground material's kind, by its name.</summary>
        internal static Surface Kind(string material)
        {
            bool Is(string word) => material.IndexOf(word, System.StringComparison.OrdinalIgnoreCase) >= 0;
            return Is("snow") ? Surface.Snow : Is("mud") || Is("thaw") ? Surface.Mud : Is("grass") || Is("soil") || Is("land") || Is("dirt") ? Surface.Earth : Surface.Hard;
        }

        /// <summary>Kicks up whatever the ground is made of. Force 1 is a running stride, 3 a man falling flat.</summary>
        public static Surface Kick(V foot, V going, float force)
        {
            var kind = Under(foot, .7f, out var hit);
            if (kind is Surface.None or Surface.Hard && force < 2) return kind;
            var fx = One;
            var at = hit.point + V.up * .03f;
            float wide = force > 2 ? .5f : .07f * force;
            V Around() { var p = R.insideUnitCircle; return new V(p.x, 0, p.y); }
            void Puff(int count, Color colour, float size, float life)
            {
                for (int i = 0; i < count; i++)
                    Emit(fx.Puffs, at + Around() * wide, Around() * .55f * force - going * .10f + V.up * R.Range(.12f, .5f) * Mathf.Sqrt(force), size * R.Range(.7f, 1.3f), life * R.Range(.7f, 1.2f), colour, R.Range(0, 360f));
            }
            void Fling(ParticleSystem ps, int count, Color colour, float size, float speed)
            {
                for (int i = 0; i < count; i++)
                    Emit(ps, at + Around() * wide, Around() * speed + going * R.Range(0, .22f) + V.up * R.Range(.5f, 1.5f) * speed, size * R.Range(.5f, 1.4f), R.Range(.25f, .5f), colour);
            }
            float some = Mathf.Sqrt(force);
            switch (kind)
            {
                case Surface.Earth: Puff(Mathf.CeilToInt((force > 2 ? 4 : 1.6f) * force), new Color(.50f, .42f, .31f, .34f * some), .55f * some, 1f); break;
                case Surface.Hard: Puff(3, new Color(.46f, .42f, .38f, .26f), .7f, .9f); break;
                case Surface.Mud:
                    Fling(fx.Drops, Mathf.CeilToInt(4 * force), new Color(.10f, .075f, .05f, .95f), .030f, .9f * some);
                    if (force > 2) Puff(6, new Color(.32f, .26f, .20f, .3f), .6f, .8f);
                    break;
                case Surface.Snow:
                    Puff(Mathf.CeilToInt((force > 2 ? 4 : 2) * force), new Color(.90f, .93f, .98f, .7f * some), .5f * some, 1f);
                    Fling(fx.Drops, Mathf.CeilToInt(6 * force), new Color(.92f, .95f, 1, .95f), .028f, .8f * some);
                    break;
                case Surface.Water:
                    Fling(fx.Drops, Mathf.CeilToInt(11 * force), new Color(.80f, .88f, .93f, .8f), .026f, 1.2f * some);
                    Puff(Mathf.CeilToInt(force), new Color(.85f, .90f, .94f, .34f), .3f * some, .45f);
                    fx.Lay(fx.Rings, hit.point + V.up * .012f, V.up, R.Range(.7f, 1f) * some, 1.3f, new Color(.62f, .70f, .75f, .5f));
                    break;
            }
            return kind;
        }

        /// <summary>One wisp of a warm breath in cold air.</summary>
        public static void Breath(V mouth, V facing, V going, float strong) =>
            Emit(One.Puffs, mouth + R.insideUnitSphere * .008f, going + facing * R.Range(.45f, .8f) + V.down * .05f + R.insideUnitSphere * .05f, R.Range(.20f, .40f), R.Range(.7f, 1.3f), new Color(.93f, .95f, .98f, .07f * strong), R.Range(0, 360f));

        /// <summary>A speck of dust hanging in a room; the light that falls on it decides whether it shows.</summary>
        internal static void Mote(V about) =>
            Emit(One.Motes, about + V.Scale(R.insideUnitSphere, new V(5, 2, 5)), R.insideUnitSphere * .05f, R.Range(.004f, .010f), R.Range(4, 8), new Color(1, .93f, .80f, .75f));
    }
}
