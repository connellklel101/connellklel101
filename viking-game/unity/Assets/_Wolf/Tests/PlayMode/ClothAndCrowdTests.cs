#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using Wolf.Combat;
using Wolf.Player;
using Object = UnityEngine.Object;

namespace Wolf.Tests
{
    /// <summary>Skirts that hang and settle, short steps in them, people carried by boats, the fallen, and cheap distant folk.</summary>
    public sealed class ClothAndCrowdTests
    {
        static readonly Vector3 Place = new Vector3(300, 0, 300);
        GameObject _root, _ground;
        float _clock;

        [SetUp]
        public void Enter()
        {
            _clock = Time.captureDeltaTime;
            Time.captureDeltaTime = 1f / 60;
            _ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _ground.transform.position = Place + Vector3.down * .5f;
            _ground.transform.localScale = new Vector3(60, 1, 60);
        }

        [TearDown]
        public void Leave()
        {
            Time.captureDeltaTime = _clock;
            Object.Destroy(_root);
            Object.Destroy(_ground);
        }

        UlfrPose Person(string garment = null, string groom = null)
        {
            var asleep = new GameObject("Asleep");
            asleep.SetActive(false);
            var whole = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Wolf/Content/Enemies/Fyrdman.prefab"), asleep.transform);
            var pose = whole.GetComponentInChildren<UlfrPose>(true);
            _root = new GameObject("Walker");
            _root.transform.SetParent(asleep.transform, false);
            pose.transform.SetParent(_root.transform, false);
            pose.Companion = true;
            Object.DestroyImmediate(whole);
            if (garment != null)
            {
                var body = pose.GetComponentInChildren<SkinnedMeshRenderer>(true);
                var coat = new GameObject(garment).AddComponent<SkinnedMeshRenderer>();
                coat.transform.SetParent(body.transform, false);
                coat.sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/_Wolf/Art/Folk/" + garment + ".asset");
                coat.sharedMaterial = body.sharedMaterial;
                coat.bones = body.bones;
                coat.rootBone = body.rootBone;
                coat.updateWhenOffscreen = true;
            }
            if (groom != null)
            {
                pose.Groom = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Wolf/Art/Cast/" + groom + ".obj"), pose.transform, false).transform;
                foreach (var locks in pose.Groom.GetComponentsInChildren<MeshRenderer>()) locks.name = groom;
            }
            _root.transform.SetParent(null, false);
            _root.transform.position = Place;
            Object.Destroy(asleep);
            return pose;
        }

        Camera Watch(float away)
        {
            var eye = new GameObject("Watcher") { tag = "MainCamera" }.AddComponent<Camera>();
            eye.transform.SetParent(_ground.transform, true);
            eye.transform.SetPositionAndRotation(Place + new Vector3(0, 1.2f, -away), Quaternion.identity);
            return eye;
        }

        [UnityTest]
        public IEnumerator ALongSkirtIsWalkedInShortSteps()
        {
            var widest = new float[2];
            for (int run = 0; run < 2; run++)
            {
                var rig = Person(run == 0 ? null : "Dress").GetComponent<Animator>();
                for (int i = 0; i < 150; i++)
                {
                    _root.transform.position += Vector3.forward * (1.5f / 60);
                    yield return null;
                    if (i > 60) widest[run] = Mathf.Max(widest[run], Vector3.Distance(
                        rig.GetBoneTransform(HumanBodyBones.LeftFoot).position, rig.GetBoneTransform(HumanBodyBones.RightFoot).position));
                }
                Object.Destroy(_root);
                yield return null;
            }
            Assert.Greater(widest[1], .3f, "still walks");
            Assert.Less(widest[1], widest[0] * .92f, "shorter steps in a skirt");
        }

        [UnityTest]
        public IEnumerator SkirtsSwingAndComeToRest()
        {
            var pose = Person("Dress");
            Watch(5);
            yield return PlayWait.Frames(20);
            var cloth = pose.GetComponent<Drape>();
            Assert.IsTrue(cloth.Hanging, "near the camera the cloth hangs by itself");
            float least = 99, most = -99, swing = 0, rest = 0;
            for (int i = 0; i < 260; i++)
            {
                if (i < 110) _root.transform.position += Vector3.right * (1.4f / 60);
                if (i == 0) _root.transform.rotation = Quaternion.Euler(0, 90, 0);
                yield return null;
                float hem = cloth.Hem(0).x;
                Assert.IsFalse(float.IsNaN(hem));
                if (i > 50 && i < 110) { least = Mathf.Min(least, hem); most = Mathf.Max(most, hem); }
                if (i > 110 && i < 160) swing = Mathf.Max(swing, hem, cloth.Hem(1).x);
                if (i > 240) rest = Mathf.Max(rest, Mathf.Abs(hem));
            }
            Assert.Greater(most - least, 4, "it swings with the walk");
            Assert.Greater(swing, 3, "it runs on when he stops");
            Assert.Less(rest, 12, "and hangs down again");
            Object.Destroy(Camera.main.gameObject);
            Watch(40);
            yield return PlayWait.Frames(3);
            Assert.IsFalse(cloth.Hanging, "far off it costs nothing");
        }

        [UnityTest]
        public IEnumerator OnOneKneeTheSkirtLiesAlongTheLegs()
        {
            var pose = Person();
            Watch(5);
            yield return PlayWait.Frames(30);
            var rig = pose.GetComponentInChildren<Animator>();
            pose.gameObject.AddComponent<StagedPose>().Late = () => pose.Kneel(0);
            yield return PlayWait.Frames(60);
            float knee = Mathf.Max(rig.GetBoneTransform(HumanBodyBones.LeftLowerLeg).position.y, rig.GetBoneTransform(HumanBodyBones.RightLowerLeg).position.y);
            for (int i = 0; i < Kirtle.Panels; i++)
            {
                var leg = rig.GetBoneTransform(i < Kirtle.Panels / 2 ? HumanBodyBones.LeftUpperLeg : HumanBodyBones.RightUpperLeg);
                var panel = rig.GetComponentsInChildren<Transform>().First(t => t.name == "Skirt " + (Kirtle.Flaps + i));
                Assert.Less(Quaternion.Angle(panel.rotation, leg.rotation), 8, "panel " + i + " lies on its leg, knee at " + knee);
            }
        }

        [UnityTest]
        public IEnumerator ATunicHangsClearOfTheLegsAndComesToRest()
        {
            var pose = Person();
            Watch(5);
            yield return PlayWait.Frames(30);
            var skirt = pose.GetComponent<Kirtle>();
            var body = pose.GetComponentInChildren<SkinnedMeshRenderer>();
            Assert.IsTrue(skirt && skirt.Hanging, "near the camera the skirt hangs by itself");
            Assert.AreEqual(body.sharedMesh.bindposeCount, body.bones.Length);
            var still = Enumerable.Range(0, Kirtle.Panels).Select(skirt.Lean).ToArray();
            float swing = 0, late = 0;
            for (int i = 0; i < 260; i++)
            {
                if (i < 110) _root.transform.position += Vector3.forward * (3.2f / 60);
                yield return null;
                for (int k = 0; k < Kirtle.Panels; k++)
                {
                    float lean = skirt.Lean(k);
                    Assert.GreaterOrEqual(lean, skirt.Least(k) - .01f, "never inside a thigh");
                    Assert.Less(lean, 140);
                    if (i < 110) swing = Mathf.Max(swing, Mathf.Abs(lean - still[k]));
                    if (i > 230) late = Mathf.Max(late, Mathf.Abs(lean - still[k]));
                }
            }
            Assert.Greater(swing, 12, "the stride lifts it");
            Assert.Less(late, 8, "and it hangs down again");
            Object.Destroy(Camera.main.gameObject);
            Watch(40);
            yield return PlayWait.Frames(3);
            Assert.IsFalse(skirt.Hanging, "far off it costs nothing");
            Assert.AreEqual(body.sharedMesh.bindposeCount, body.bones.Length);
        }

        [UnityTest]
        public IEnumerator EyesGoFirstAndTheHeadFollows()
        {
            var pose = Person();
            var eye = Watch(3);
            var walker = _root;
            var other = Person();
            _root.transform.SetParent(walker.transform.parent);
            _root.transform.position = walker.transform.position + walker.transform.forward * 1.6f;
            var friend = _root;
            _root = walker;
            pose.Listener = other;
            yield return PlayWait.Frames(120);
            friend.transform.position = walker.transform.position + new Vector3(1.1f, 0, 1.3f);
            float most = 0, after = 0, jump = 0;
            for (int i = 0; i < 150; i++)
            {
                yield return null;
                var gaze = pose.Gaze;
                Assert.LessOrEqual(Mathf.Abs(gaze.x), 12.01f, "never rolled into a corner");
                Assert.That(gaze.y, Is.InRange(-4.01f, 6.01f));
                if (i < 8) most = Mathf.Max(most, gaze.x);
                if (i > 110) { after += gaze.x / 39; jump = Mathf.Max(jump, Mathf.Abs(gaze.x)); }
            }
            Object.Destroy(friend);
            Assert.Greater(most, 9, "the eyes are there within an eighth of a second");
            Assert.Less(Mathf.Abs(after), 3, "and back in the middle once the head has come round");
            Assert.Less(jump, 7);
        }

        [UnityTest]
        public IEnumerator ABraidSwingsAndNeverGoesThroughTheBack()
        {
            var pose = Person(groom: "EydisHair");
            Watch(5);
            yield return PlayWait.Frames(30);
            var braid = pose.GetComponent<Braid>();
            Assert.IsTrue(braid, "the braid is loose");
            Assert.AreEqual(2, pose.GetComponentsInChildren<SkinnedMeshRenderer>().Count(r => r.name.EndsWith(" braid")), "locks and fine strands");
            float back = 9, aside = 0;
            for (int i = 0; i < 200; i++)
            {
                if (i < 60) _root.transform.position += _root.transform.forward * (3f / 60);
                if (i is >= 60 and < 90) _root.transform.Rotate(0, 5, 0);
                yield return null;
                Assert.IsFalse(float.IsNaN(braid.Swing.x + braid.Swing.y));
                back = Mathf.Min(back, braid.Swing.x);
                if (i is >= 60 and < 110) aside = Mathf.Max(aside, Mathf.Abs(braid.Swing.y));
            }
            Assert.GreaterOrEqual(back, 0, "it lies on her back, not in it");
            Assert.Greater(aside, 6, "a turn throws it to the side");
            Assert.Less(Mathf.Abs(braid.Swing.y), 5, "and it hangs again");
        }

        [UnityTest]
        public IEnumerator PeopleOnABoatStandStill()
        {
            var pose = Person();
            var foot = pose.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.LeftFoot);
            yield return PlayWait.Frames(30);
            var at = _root.transform.InverseTransformPoint(foot.position);
            for (int i = 0; i < 60; i++)
            {
                _root.transform.position += Vector3.forward * (4f / 60);
                pose.Carry();
                yield return null;
                Assert.Less(Vector3.Distance(at, _root.transform.InverseTransformPoint(foot.position)), .05f);
            }
        }

        [Test]
        public void FollowersEaseOffAsTheyCatchUp()
        {
            Assert.AreEqual(0, UlfrPose.CatchUp(-1, 5));
            Assert.Less(UlfrPose.CatchUp(.3f, 5), 1);
            Assert.AreEqual(5, UlfrPose.CatchUp(9, 5));
        }

        [UnityTest]
        public IEnumerator TheFallenLieOnTheGround([Values(0, 90, 180, 270)] float from)
        {
            var strikes = Raider(Place + Quaternion.Euler(0, from, 0) * Vector3.forward * 1.4f, from + 180);
            _root = Raider(Place, 0).gameObject;
            yield return PlayWait.Frames(5);
            var dying = _root.GetComponent<Combatant>();
            dying.TakeHit(new AttackSnapshot { Weapon = WeaponKind.Sword, DamageScale = 90, Unblockable = true }, strikes);
            Assert.IsTrue(dying.IsDead);
            var rig = _root.GetComponentInChildren<UlfrPose>().GetComponent<Animator>();
            for (float t = 0; t < 2.5f; t += Time.deltaTime) yield return null;
            Object.Destroy(strikes.gameObject);
            foreach (var bone in new[] { HumanBodyBones.Hips, HumanBodyBones.Head, HumanBodyBones.LeftLowerLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.LeftFoot, HumanBodyBones.RightFoot })
                Assert.That(rig.GetBoneTransform(bone).position.y, Is.InRange(.03f, .5f), bone.ToString());
        }

        [UnityTest]
        public IEnumerator AShieldGivesUnderABlow()
        {
            var strikes = Raider(Place + Vector3.forward * 1.4f, 180);
            _root = Raider(Place, 0).gameObject;
            var guards = _root.GetComponent<Combatant>();
            guards.BlockDown();
            yield return PlayWait.Frames(40);
            var shield = _root.GetComponentInChildren<WeaponSwing>().Shield;
            float held = 0, driven = 9;
            _root.AddComponent<AfterPose>().Late = () => driven = Mathf.Min(driven, held = _root.transform.InverseTransformPoint(shield.position).z);
            yield return null;
            float before = held;
            guards.TakeHit(new AttackSnapshot { Weapon = WeaponKind.Sword, DamageScale = 1 }, strikes);
            for (float t = 0; t < 1.2f; t += Time.deltaTime) yield return null;
            Object.Destroy(strikes.gameObject);
            Assert.Less(driven, before - .03f, "driven in");
            Assert.AreEqual(before, held, .03f, "and back");
        }

        static Combatant Raider(Vector3 at, float yaw)
        {
            var man = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Wolf/Content/Enemies/Raider_Fireguard.prefab"), at, Quaternion.Euler(0, yaw, 0));
            foreach (var b in man.GetComponents<MonoBehaviour>()) if (b.GetType().Name == "EnemyBrain") b.enabled = false;
            return man.GetComponent<Combatant>();
        }

        [UnityTest]
        public IEnumerator DistantPeopleArePosedLessOften([Values(4f, 45f, 70f)] float away)
        {
            var pose = Person();
            Watch(away);
            yield return PlayWait.Frames(20);
            var hips = pose.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Hips);
            int posed = 0, frames = 0;
            _root.AddComponent<AfterPose>().Late = () =>
            {
                if (hips.localPosition != Vector3.zero) posed++;
                hips.localPosition = Vector3.zero;
                frames++;
            };
            while (frames < 40) yield return null;
            Assert.AreEqual(away < 30 ? 40 : away < 60 ? 20 : 10, posed, 1);
        }
    }
}
#endif
