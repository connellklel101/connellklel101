using System;
using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Wolf.Combat;
using Wolf.World;
using Object = UnityEngine.Object;

namespace Wolf.Tests
{
    /// <summary>What flies off a blow and a boot. Set WOLF_FX_REEL to a folder for stills of every effect.</summary>
    public sealed class FxTests
    {
        GameObject _root;
        Combatant _one, _two;

        [SetUp]
        public void SetUp()
        {
            Time.captureDeltaTime = PlayWait.Frame;
            Object.DestroyImmediate(Fx.One.gameObject);
            _root = new GameObject("Fx test");
            _root.transform.position = new Vector3(0, 300, 0);
            Ground("snow_02", Vector3.zero);
            _one = Fighter(new Vector3(0, 0, -.7f), Vector3.forward, Team.Player);
            _two = Fighter(new Vector3(0, 0, .7f), Vector3.back, Team.Enemy);
        }

        [TearDown]
        public void TearDown()
        {
            Object.Destroy(_root);
            Object.Destroy(Fx.One.gameObject);
            Time.captureDeltaTime = 0;
        }

        /// <summary>A sheet of the snow's own material from above: nothing is drawn of the half that lies under a roof.</summary>
        [UnityTest]
        public IEnumerator NoSnowFallsUnderARoof()
        {
            var sheet = new GameObject("Snow sheet");
            sheet.SetActive(false);
            sheet.transform.SetParent(_root.transform, false);
            // A grid of still flakes, 4 m by 4 m, 2 m up.
            var cloud = sheet.AddComponent<ParticleSystem>();
            var main = cloud.main;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            var none = cloud.emission;
            none.enabled = false;
            var flakes = new ParticleSystem.Particle[400];
            for (int i = 0; i < 400; i++) flakes[i] = new ParticleSystem.Particle { position = new Vector3(i % 20 * .2f - 1.9f, 2, i / 20 * .2f - 1.9f), startSize = .16f, startColor = Color.white, startLifetime = 99, remainingLifetime = 99 };
            sheet.GetComponent<Renderer>().sharedMaterial = Resources.Load<Material>("HitDroplet");
            var roofs = sheet.AddComponent<Roofs>();
            roofs.Ground = new[] { new Vector4(-2, 0, 2, 3) };   // over the half with x below 0
            roofs.Eaves = new[] { new Vector2(302.5f, .7f) };
            sheet.SetActive(true);
            cloud.SetParticles(flakes);
            var eye = new GameObject("Eye").AddComponent<Camera>();
            eye.transform.SetParent(_root.transform, false);
            eye.transform.SetLocalPositionAndRotation(new Vector3(0, 5, 0), Quaternion.LookRotation(Vector3.down, Vector3.forward));
            eye.orthographic = true;
            eye.orthographicSize = 2;
            eye.clearFlags = CameraClearFlags.SolidColor;
            eye.backgroundColor = Color.black;
            eye.enabled = false;
            foreach (var r in _root.GetComponentsInChildren<Renderer>()) r.enabled = r.gameObject == sheet;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            var picture = new RenderTexture(128, 128, 24);
            eye.targetTexture = picture;
            yield return null;
            (int under, int open) Count()
            {
                eye.Render();
                RenderTexture.active = picture;
                var pixels = new Texture2D(128, 128, TextureFormat.RGB24, false);
                pixels.ReadPixels(new Rect(0, 0, 128, 128), 0, 0);
                RenderTexture.active = null;
                int under = 0, open = 0;
                for (int i = 0; i < 128 * 128; i++) if (pixels.GetPixel(i % 128, i / 128).maxColorComponent > .02f) { if (i % 128 < 60) under++; else if (i % 128 > 68) open++; }
                Object.Destroy(pixels);
                return (under, open);
            }
            var (hidden, shown) = Count();
            Assert.Greater(shown, 200, "it snows outside");
            Assert.AreEqual(0, hidden, "and not indoors");
            sheet.transform.localPosition = Vector3.up * 2;
            yield return null;
            Assert.Greater(Count().under, 200, "above the roof it snows as well");
            picture.Release();
        }

        Transform Ground(string material, Vector3 at)
        {
            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube).transform;
            floor.SetParent(_root.transform, false);
            floor.localScale = new Vector3(8, 1, 8);
            floor.localPosition = at + Vector3.down * .5f;
            floor.GetComponent<Renderer>().sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = material };
            Physics.SyncTransforms();
            return floor;
        }

        Combatant Fighter(Vector3 at, Vector3 facing, Team team)
        {
            var go = new GameObject(team.ToString());
            go.SetActive(false);
            go.transform.SetParent(_root.transform, false);
            go.transform.localPosition = at;
            go.transform.localRotation = Quaternion.LookRotation(facing);
            var c = go.AddComponent<Combatant>();
            c.Team = team;
            c.WoundSeed = 5;
            go.SetActive(true);
            return c;
        }

        HitResult Blow() => _two.TakeHit(new AttackSnapshot { Weapon = WeaponKind.Sword, Zone = HitZone.Body, DamageScale = 1 }, _one);

        [UnityTest]
        public IEnumerator ABlockedBlowThrowsSparksAndSplintersButNoBlood()
        {
            _two.BlockDown(false);
            yield return PlayWait.Frames(3);
            Assert.AreEqual(HitOutcome.Blocked, Blow().Outcome);
            Assert.Greater(Fx.One.Sparks.particleCount, 0);
            Assert.Greater(Fx.One.Chips.particleCount, 0);
            Assert.AreEqual(0, Fx.One.Blood.particleCount + Fx.One.Stains.particleCount);
        }

        [UnityTest]
        public IEnumerator BloodLiesFadesAndMakesRoom()
        {
            yield return null;
            Assert.Greater(Blow().Damage, 0);
            Assert.Greater(Fx.One.Blood.particleCount, 0);
            Assert.AreEqual(0, Fx.One.Sparks.particleCount);
            var stains = Fx.One.Stains;
            Assert.Greater(stains.particleCount, 0);
            var marks = new ParticleSystem.Particle[64];
            stains.Simulate(5, false, false);
            stains.GetParticles(marks);
            Assert.Greater(marks[0].GetCurrentColor(stains).a, 150, "still dark after 5 s");
            Assert.AreEqual(300, marks[0].position.y, .02f, "on the ground");
            stains.Simulate(Fx.StainSeconds, false, false);
            stains.GetParticles(marks);
            Assert.AreEqual(0, marks[0].GetCurrentColor(stains).a, 2, "gone after 20 s");
            for (int i = 0; i < 30; i++) Fx.Bleed(_two.transform.position + Vector3.up, Vector3.back, true);
            Assert.AreEqual(stains.main.maxParticles, stains.particleCount, "the oldest marks are used again");
        }

        [Test]
        public void ABootKicksUpWhatItStandsOn()
        {
            Assert.AreEqual(Surface.Earth, Fx.Kind("grass_ground_FFFFFF_35"));
            Assert.AreEqual(Surface.Mud, Fx.Kind("HaldwickThaw"));
            Assert.AreEqual(Surface.Hard, Fx.Kind("dark_wooden_planks_FFFFFF_41"));
            Assert.AreEqual(Surface.Snow, Fx.Kick(_one.transform.position, Vector3.zero, 1));
            Assert.Greater(Fx.One.Puffs.particleCount, 0);
            Fx.One.Puffs.Clear();
            Ground("medieval_wood", new Vector3(20, 0, 0));
            Assert.AreEqual(Surface.Hard, Fx.Kick(_root.transform.position + Vector3.right * 20, Vector3.zero, 1));
            Assert.AreEqual(0, Fx.One.Puffs.particleCount, "a stride on boards raises nothing");
            Assert.AreEqual(Surface.None, Fx.Kick(_root.transform.position + Vector3.right * 90, Vector3.zero, 1));
        }

        ParticleSystem Snow()
        {
            var snow = new GameObject("Winter flurries").AddComponent<ParticleSystem>();
            snow.transform.SetParent(_root.transform, false);
            snow.transform.localPosition = Vector3.up * 8;
            snow.transform.localRotation = Quaternion.Euler(90, 0, 0);
            snow.GetComponent<ParticleSystemRenderer>().enabled = false;
            var shape = snow.shape;
            shape.scale = new Vector3(20, 20, 1);
            snow.Play();
            return snow;
        }

        [UnityTest]
        public IEnumerator SnowThickensOnlyUnderALevelsOwnSnowAndAnOpenSky()
        {
            var snow = Snow();
            snow.gameObject.SetActive(false);
            var roofs = snow.gameObject.AddComponent<Roofs>();
            roofs.Ground = new[] { new Vector4(3, 0, 2, 2) };
            roofs.Eaves = new[] { new Vector2(303, .7f) };
            snow.gameObject.SetActive(true);
            snow.Play();
            var here = _root.transform.position + Vector3.up;
            Assert.IsTrue(Fx.One.Snowfall(here, false));
            var known = new MaterialPropertyBlock();
            Fx.One.Flakes.GetComponent<Renderer>().GetPropertyBlock(known);
            Assert.AreEqual(1, known.GetFloat("_Roofs"), "the flakes by the lens keep out from under it too");
            yield return PlayWait.Frames(30);
            Assert.Greater(Fx.One.Flakes.particleCount, 100);
            Assert.IsTrue(Fx.One.Snowfall(here, true));
            Assert.IsFalse(Fx.One.Flakes.emission.enabled, "none under a roof");
            Assert.IsFalse(Fx.One.Snowfall(here + Vector3.right * 30, false));
            snow.gameObject.SetActive(false);
            Assert.IsFalse(Fx.One.Snowfall(here, false));
        }

        [Test]
        public void AFootLandsOnceAStride()
        {
            bool swung = false;
            int steps = 0;
            foreach (float foot in new[] { 0, 5, 8, 6, 3, .5f, 0, .3f, 5, 8, 1, 0f }) if (Treads.Planted(ref swung, foot, 4)) steps++;
            Assert.AreEqual(2, steps);
            for (int i = 0; i < 20; i++) Assert.IsFalse(Treads.Planted(ref swung, i % 2, 0), "standing");
        }

        [UnityTest]
        public IEnumerator AStrongSwingLeavesATrailThatGoesOut()
        {
            _one.gameObject.AddComponent<WeaponSwing>();
            yield return null;
            _two.gameObject.SetActive(false);   // a blow that lands stops the clock
            _one.RequestHeavy();
            bool Seen() { foreach (var t in Object.FindObjectsByType<BladeTrail>()) if (t.enabled && t.Showing) return true; return false; }
            yield return PlayWait.Until(Seen, 90);
            Assert.IsTrue(Seen());
            yield return PlayWait.Frames(60);
            Assert.IsFalse(Seen());
        }

#if UNITY_EDITOR
        [UnityTest, Timeout(600000)]
        public IEnumerator Reel()
        {
            var folder = Environment.GetEnvironmentVariable("WOLF_FX_REEL");
            if (string.IsNullOrEmpty(folder)) Assert.Ignore("Set WOLF_FX_REEL to a folder.");
            Directory.CreateDirectory(folder);
            _one.gameObject.SetActive(false);
            _two.gameObject.SetActive(false);
            yield return SceneManager.LoadSceneAsync("S_traversal", LoadSceneMode.Additive);
            foreach (var c in Object.FindObjectsByType<Camera>()) c.gameObject.SetActive(false);
            T Load<T>(string path) where T : Object => UnityEditor.AssetDatabase.LoadAssetAtPath<T>("Assets/_Wolf/" + path);
            var floor = _root.transform.GetChild(0);
            var lens = new GameObject("Lens", typeof(Camera)).GetComponent<Camera>();
            lens.tag = "MainCamera";
            lens.fieldOfView = 40;
            lens.nearClipPlane = .1f;
            var rt = new RenderTexture(960, 540, 24) { antiAliasing = 4 };
            lens.targetTexture = rt;
            var shot = new Texture2D(960, 540, TextureFormat.RGB24, false);
            void Take(string name)
            {
                lens.Render();
                RenderTexture.active = rt;
                shot.ReadPixels(new Rect(0, 0, 960, 540), 0, 0);
                RenderTexture.active = null;
                File.WriteAllBytes(Path.Combine(folder, name + ".png"), shot.EncodeToPNG());
            }
            void Look(Vector3 from, Vector3 to)
            {
                lens.transform.position = _root.transform.TransformPoint(from);
                lens.transform.LookAt(_root.transform.TransformPoint(to));
            }
            void Floor(string path)
            {
                floor.GetComponent<Renderer>().sharedMaterial = Load<Material>(path);
                Object.DestroyImmediate(Fx.One.gameObject);
            }
            Combatant Man(Vector3 at, Vector3 facing, Team team)
            {
                var c = Object.Instantiate(Load<GameObject>("Content/Enemies/" + Environment.GetEnvironmentVariable("WOLF_FX_MAN") + ".prefab"), _root.transform);
                c.transform.localPosition = at;
                c.transform.localRotation = Quaternion.LookRotation(facing);
                foreach (var b in c.GetComponentsInChildren<MonoBehaviour>()) if (b.GetType().Name == "EnemyBrain") b.enabled = false;
                var agent = c.GetComponent<UnityEngine.AI.NavMeshAgent>();
                if (agent) agent.enabled = false;
                var man = c.GetComponent<Combatant>();
                man.Team = team;
                return man;
            }
            floor.localScale = new Vector3(60, 1, 60);
            Floor("Art/Field/grass_ground_FFFFFF_35.mat");
            var a = Man(new Vector3(0, 0, -.75f), Vector3.forward, Team.Player);
            var b = Man(new Vector3(0, 0, .75f), Vector3.back, Team.Enemy);
            b.HasShield = true;
            yield return PlayWait.Frames(20);
            Look(new Vector3(2.7f, 1.6f, -.8f), new Vector3(0, 1.1f, .2f));
            IEnumerator Watch(string name, params int[] at)
            {
                int frame = 0;
                foreach (int f in at)
                {
                    for (; frame < f; frame++) yield return null;
                    Take(name + "_" + f.ToString("00"));
                }
                yield return PlayWait.Frames(80);
            }
            AttackSnapshot Cut(float scale) => new() { Weapon = WeaponKind.Sword, Zone = HitZone.Body, DamageScale = scale };
            b.BlockDown(false);
            yield return PlayWait.Frames(30);
            b.TakeHit(Cut(.3f), a);
            yield return Watch("a_block", 1, 5, 14);
            b.BlockUp();
            yield return PlayWait.Frames(30);
            b.BlockDown();
            yield return PlayWait.Frames(3);
            b.TakeHit(Cut(.3f), a);
            yield return Watch("b_parry", 1, 5, 14);
            b.BlockUp();
            yield return PlayWait.Frames(60);
            Fx.Splinter(b.LockPoint.position + Vector3.back * .4f, Vector3.back, 3);
            yield return Watch("c_shatter", 2, 9, 20);
            b.HasShield = false;
            b.TakeHit(Cut(1), a);
            yield return Watch("d_cut", 1, 8, 14, 20, 28);
            a.RequestHeavy();
            yield return PlayWait.Until(() => a.State == ActionState.Active, 90);
            yield return Watch("e_swing", 3, 6, 9);
            b.TakeHit(Cut(9), a);
            yield return Watch("f_kill", 3, 14, 24, 32, 40, 60);
            Look(new Vector3(1.4f, 1.3f, .1f), new Vector3(0, 0, .3f));
            Take("g_stains");
            foreach (var (name, path) in new[] { ("grass", "Art/Field/grass_ground_FFFFFF_35.mat"), ("snow", "Art/Field/snow_02_FFFFFF_39.mat"), ("mud", "Art/Field/mud_forest_FFFFFF_93.mat") })
            {
                Floor(path);
                Object.Destroy(b.gameObject);
                b = Man(new Vector3(0, 0, .75f), Vector3.back, Team.Enemy);
                yield return PlayWait.Frames(30);
                Look(new Vector3(2.6f, 1.2f, -.4f), new Vector3(0, .6f, .9f));
                Fx.Kick(b.transform.position, Vector3.zero, 1.3f);
                yield return Watch("h_dodge_" + name, 4, 14);
                Fx.Kick(b.transform.position, Vector3.zero, 2.6f);
                yield return Watch("i_fall_" + name, 4, 14, 30);
                Fx.Kick(b.transform.position, Vector3.zero, 1);
                yield return Watch("j_step_" + name, 4, 12);
            }
            Floor("Art/Field/snow_02_FFFFFF_39.mat");
            Look(new Vector3(.75f, 1.65f, -.35f), new Vector3(0, 1.62f, .6f));
            Snow();
            Object.DestroyImmediate(Fx.One.gameObject);
            for (int i = 0; i < 8; i++) { yield return PlayWait.Frames(37); Take("k_breath_" + i); }
            Look(new Vector3(1.4f, 1.9f, -4.2f), new Vector3(0, 1.3f, 0));
            yield return PlayWait.Frames(240);
            Take("k_snow_back");
            Object.DestroyImmediate(_root.transform.Find("Winter flurries").gameObject);
            a.gameObject.SetActive(false);
            foreach (var (name, path) in new[] { ("grass", "Art/Field/grass_ground_FFFFFF_35.mat"), ("snow", "Art/Field/snow_02_FFFFFF_39.mat"), ("mud", "Art/Field/mud_forest_FFFFFF_93.mat") })
            {
                Floor(path);
                b.transform.localPosition = new Vector3(0, 0, 12);
                for (int i = 0; i < 150; i++)
                {
                    b.transform.localPosition += Vector3.back * (4.2f / 60);
                    Look(b.transform.localPosition + new Vector3(2.2f, 1.1f, 2.4f), b.transform.localPosition + new Vector3(0, .8f, .4f));
                    yield return null;
                    if (i > 60 && i % 9 < 1) Take("m_run_" + name + "_" + i.ToString("000"));
                }
            }
            var water = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.Destroy(water.GetComponent<Collider>());
            water.transform.SetParent(_root.transform, false);
            water.transform.localPosition = new Vector3(0, .06f, 0);
            water.transform.localScale = new Vector3(40, .12f, 30);
            water.GetComponent<Renderer>().sharedMaterial = Load<Material>(Environment.GetEnvironmentVariable("WOLF_FX_WATER"));
            Floor("Art/Field/mud_forest_FFFFFF_93.mat");
            Look(new Vector3(2.2f, 1.2f, -.4f), new Vector3(0, .3f, .75f));
            Fx.Kick(b.transform.position, Vector3.zero, 1);
            yield return Watch("l_water", 4, 12, 30);
            yield return SceneManager.UnloadSceneAsync("S_traversal");
            Object.Destroy(lens.gameObject);
        }
#endif
    }
}
