#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using Wolf.Player;
using Object = UnityEngine.Object;

namespace Wolf.Tests
{
    /// <summary>The body's motion: boots that stay where they are planted, hands outside the body, the same at any frame rate.</summary>
    public sealed class MotionTests
    {
        const HumanBodyBones LeftHand = HumanBodyBones.LeftHand, RightHand = HumanBodyBones.RightHand;
        GameObject _root;
        UlfrPose _pose;
        Animator _rig;
        float _clock;

        [SetUp]
        public void Enter()
        {
            _clock = Time.captureDeltaTime;
            var asleep = new GameObject("Asleep");
            asleep.SetActive(false);
            var whole = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Wolf/Content/Enemies/Fyrdman.prefab"), asleep.transform);
            var visual = whole.GetComponentInChildren<UlfrPose>(true).transform;
            _root = new GameObject("Walker");
            _root.transform.SetParent(asleep.transform, false);
            visual.SetParent(_root.transform, false);
            _pose = visual.GetComponent<UlfrPose>();
            _pose.Companion = true;
            Object.DestroyImmediate(whole);
            _root.transform.SetParent(null, false);
            _root.transform.position = new Vector3(300, 0, 300);
            Object.Destroy(asleep);
            _rig = visual.GetComponent<Animator>();
        }

        [TearDown]
        public void Leave()
        {
            Time.captureDeltaTime = _clock;
            Object.Destroy(_root);
        }

        Vector3 At(HumanBodyBones bone) => _rig.GetBoneTransform(bone).position;

        [UnityTest]
        public IEnumerator PlantedBootsDoNotSlide([Values(1.3f, 3.5f, 6f)] float speed)
        {
            Time.captureDeltaTime = 1f / 60;
            var toes = new[] { HumanBodyBones.LeftToes, HumanBodyBones.RightToes };
            var landed = new Vector3?[2];
            float worst = 0;
            int steps = 0;
            var hook = _root.AddComponent<AfterPose>();
            int frame = 0;
            hook.Late = () =>
            {
                if (frame++ < 40) return;
                for (int i = 0; i < 2; i++)
                {
                    var at = At(toes[i]);
                    if (at.y > .056f) { if (landed[i].HasValue) steps++; landed[i] = null; continue; } // the ball rests at .051
                    if (!landed[i].HasValue) { landed[i] = at; continue; }
                    var slide = at - landed[i].Value;
                    slide.y = 0;
                    worst = Mathf.Max(worst, slide.magnitude);
                }
            };
            for (int i = 0; i < 160; i++)
            {
                _root.transform.position += Vector3.forward * (speed / 60);
                yield return null;
            }
            Assert.Greater(steps, 3, "he walks");
            Assert.Less(worst, .035f, "a boot on the ground stays there");
        }

        [UnityTest]
        public IEnumerator SidestepsKeepTheHipsLevel([Values(1.2f, 2.2f)] float speed)
        {
            Time.captureDeltaTime = 1f / 60;
            float jolt = 0, widest = 0;
            float? last = null;
            var hook = _root.AddComponent<AfterPose>();
            hook.Late = () =>
            {
                float hips = At(HumanBodyBones.Hips).y;
                if (last.HasValue) jolt = Mathf.Max(jolt, Mathf.Abs(hips - last.Value));
                last = hips;
                widest = Mathf.Max(widest, Vector3.Distance(At(HumanBodyBones.LeftFoot), At(HumanBodyBones.RightFoot)));
            };
            yield return PlayWait.Frames(20);
            // Forward, then straight into a sidestep: the way a fighter circles.
            foreach (var way in new[] { Vector3.forward, Vector3.right, Vector3.left })
                for (int i = 0; i < 60; i++) { _root.transform.position += way * (speed / 60); yield return null; }
            Assert.Less(jolt, .025f, "the hips never drop or pop up in one frame");
            Assert.Less(widest, .95f, "and the boots stay under him");
        }

        [UnityTest]
        public IEnumerator TurningOnTheSpotLiftsTheFeet()
        {
            Time.captureDeltaTime = 1f / 60;
            yield return PlayWait.Frames(30);
            float highest = 0;
            var hook = _root.AddComponent<AfterPose>();
            hook.Late = () => highest = Mathf.Max(highest, At(HumanBodyBones.LeftFoot).y, At(HumanBodyBones.RightFoot).y);
            for (int i = 0; i < 45; i++) { _root.transform.Rotate(0, 3, 0); yield return null; }
            yield return PlayWait.Frames(50);
            Assert.Greater(highest, .14f, "he steps round instead of spinning");
            foreach (var foot in new[] { HumanBodyBones.LeftFoot, HumanBodyBones.RightFoot })
                Assert.AreEqual(.121f, At(foot).y, .02f, "and stands flat again");
            var gap = _root.transform.InverseTransformVector(At(HumanBodyBones.RightFoot) - At(HumanBodyBones.LeftFoot));
            Assert.Greater(gap.x, .12f, "with the right boot on the right");
        }

        [UnityTest]
        public IEnumerator HandsStayOutsideTheBodyWhileTalkingAndWalking()
        {
            Time.captureDeltaTime = 1f / 30;
            float closest = 9, widest = 0;
            string where = "";
            bool walk = false;
            int frame = 0;
            var hook = _root.AddComponent<AfterPose>();
            hook.Late = () =>
            {
                frame++;
                _pose.Speak(walk ? 0 : PoseReelTests.Voice(frame / 30f));
                Vector3 low = At(HumanBodyBones.Hips) + Vector3.down * .1f, high = At(HumanBodyBones.Neck) + Vector3.down * .16f;
                foreach (var bone in new[] { LeftHand, RightHand })
                {
                    var hand = At(bone);
                    var core = low + (high - low) * Mathf.Clamp01(Vector3.Dot(hand - low, high - low) / (high - low).sqrMagnitude);
                    // The trunk is wider than it is deep.
                    var off = _root.transform.InverseTransformVector(hand - core);
                    float clear = new Vector3(off.x / .17f, off.y / .17f, off.z / .125f).magnitude;
                    if (clear < closest) { closest = clear; where = $"{bone} {off:F3} at {frame} {(walk ? "walking" : "talking")}"; }
                    if (!walk) widest = Mathf.Max(widest, hand.y);
                }
            };
            yield return PlayWait.Frames(900);
            walk = true;
            for (int i = 0; i < 240; i++) { _root.transform.position += _root.transform.forward * (Mathf.Min(6, i * .03f) / 30); yield return null; }
            Assert.Greater(closest, 1f, "a wrist went into the body: " + where);
            Assert.Greater(widest, 1.05f, "the hands take part in the talk");
        }

        [UnityTest]
        public IEnumerator MotionLooksTheSameAtAnyFrameRate()
        {
            var tracks = new List<Vector3[]>();
            foreach (int rate in new[] { 30, 60, 240 })
            {
                Leave();
                yield return null;
                Enter();
                Time.captureDeltaTime = 1f / rate;
                yield return null;
                var track = new List<Vector3>();
                int frame = 0;
                var hook = _root.AddComponent<AfterPose>();
                hook.Late = () =>
                {
                    if (++frame % (rate / 30) != 0) return;
                    foreach (var bone in new[] { HumanBodyBones.Hips, HumanBodyBones.Head, LeftHand, RightHand, HumanBodyBones.LeftFoot, HumanBodyBones.RightFoot })
                        track.Add(At(bone) - _root.transform.position);
                };
                for (int i = 0; i < rate * 2; i++)
                {
                    float speed = Mathf.Min(3.5f, 7f * i / rate);
                    _root.transform.position += Vector3.forward * (speed / rate);
                    yield return null;
                }
                hook.Late = null;
                tracks.Add(track.ToArray());
            }
            for (int other = 1; other < tracks.Count; other++)
            {
                int n = Mathf.Min(tracks[0].Length, tracks[other].Length);
                float sum = 0;
                for (int i = 0; i < n; i++) sum += Vector3.Distance(tracks[0][i], tracks[other][i]);
                Assert.Less(sum / n, .05f, "30 frames a second against run " + other);
            }
        }

        [UnityTest]
        public IEnumerator PosingAllocatesNothing()
        {
            yield return PlayWait.Frames(5);
            var tick = (Action)Delegate.CreateDelegate(typeof(Action), _pose, "LateUpdate");
            for (int i = 0; i < 300; i++) tick(); // the first touch of a collider makes its wrapper
            GC.GetAllocatedBytesForCurrentThread();
            string when = "";
            long total = 0;
            for (int i = 0; i < 400; i++)
            {
                long before = GC.GetAllocatedBytesForCurrentThread();
                tick();
                long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
                total += bytes;
                if (bytes > 0) when += $" {i}:{bytes}";
            }
            Assert.AreEqual(0, total, when);
        }

        [Test]
        public void SpringsDoNotDependOnTheStep([Values(1f, .5f)] float damping)
        {
            Spring slow = default, fast = default;
            for (int i = 0; i < 6; i++) slow.To(1, 12, 1 / 30f, damping);
            for (int i = 0; i < 48; i++) fast.To(1, 12, 1 / 240f, damping);
            Assert.AreEqual(slow.X, fast.X, .001f);
            Assert.AreEqual(slow.V, fast.V, .01f);
        }
    }
}
#endif
