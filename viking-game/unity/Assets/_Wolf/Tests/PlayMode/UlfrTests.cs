using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Wolf.Player;
using Wolf.Combat;

namespace Wolf.Tests
{
    // A coroutine resumes between WeaponSwing.Update and UlfrPose.LateUpdate.
    // Sample both after the hands and visible blade have caught up to the combat pivot.
    [DefaultExecutionOrder(950)] // and after the skirt has settled (Kirtle, 900)
    public sealed class PoseSample : MonoBehaviour
    {
        public Matrix4x4 Blade, Shield, LocalBody;
        public Vector3 Hilt;
        public WeaponSwing Gear;
        public SkinnedMeshRenderer Skin;
        public Mesh Body;

        void LateUpdate()
        {
            Skin.BakeMesh(Body);
            // BakeMesh already returns metres. Applying the FBX scale again magnifies Ulfr 100 times.
            var world=Matrix4x4.TRS(Skin.transform.position,Skin.transform.rotation,Vector3.one);
            LocalBody=transform.worldToLocalMatrix*world;
            Hilt=transform.InverseTransformPoint(Gear.Pivot.Find("Grip").position);
            Blade=Gear.Blade.transform.worldToLocalMatrix*world;
            Shield=Matrix4x4.TRS(Gear.Shield.position,Gear.Shield.rotation,Vector3.one).inverse*world;
        }
    }

    public sealed class UlfrTests
    {
        [UnityTest]
        public IEnumerator UlfrBlinksAndReopensBothEyes()
        {
            yield return SceneManager.LoadSceneAsync("S_traversal", LoadSceneMode.Additive);
            float clock = Time.captureDeltaTime;
            try
            {
                Time.captureDeltaTime = 1f / 30;
                var pose = Object.FindAnyObjectByType<UlfrPose>();
                var head = pose.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Head);
                Assert.IsTrue(pose.Groom && pose.Groom.parent == head);
                var eyes = head.GetComponentInChildren<MeshRenderer>();
                var block = new MaterialPropertyBlock();
                bool closed = false;
                for (int i = 0; i < 140; i++)
                {
                    yield return null;
                    eyes.GetPropertyBlock(block);
                    var tile = block.GetVector("_BaseMap_ST");
                    Assert.AreEqual(.125f, tile.x);
                    Assert.AreEqual(.25f, tile.y);
                    if (tile.z == .875f) closed = true;
                    if (closed && tile.z == 0f) yield break;
                }
                Assert.Fail("Expected a full blink and return to the open iris.");
            }
            finally
            {
                Time.captureDeltaTime = clock;
                SceneManager.UnloadSceneAsync("S_traversal");
            }
        }

        [UnityTest]
        public IEnumerator GearClearsTheMovingBody()
        {
            yield return SceneManager.LoadSceneAsync("S_traversal", LoadSceneMode.Additive);
            float clock=Time.captureDeltaTime;
            var mesh=new Mesh();
            PoseSample sample=null;
            var points=new System.Collections.Generic.List<Vector3>();
            try
            {
                Time.captureDeltaTime=1f/60;
                var pose=Object.FindAnyObjectByType<UlfrPose>();
                var gear=pose.GetComponentInParent<WeaponSwing>();
                var skin=pose.GetComponentInChildren<SkinnedMeshRenderer>();
                var move=gear.GetComponent<TraversalController>();
                var fighter=gear.Owner;
                gear.GetComponent<PlayerCombat>().enabled=false;
                var boot=pose.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.RightFoot);
                sample=pose.gameObject.AddComponent<PoseSample>();
                sample.Skin=skin;
                sample.Gear=gear;
                sample.Body=mesh;
                int frames=0;
                foreach(bool low in new[]{false,true})
                {
                    move.SetCrouch(low);
                    foreach(var attack in new[]{fighter.Light,fighter.Heavy,fighter.Kick,fighter.Bash})
                    {
                        fighter.Revive(1);
                        fighter.BlockDown();
                        bool active=false;
                        float reach=0;
                        for(int i=0;i<120;i++)
                        {
                            if(i==18) {fighter.BlockUp();fighter.RequestAttack(attack);}
                            yield return null;
                            active |= fighter.State==ActionState.Active;
                            reach=Mathf.Max(reach,pose.transform.InverseTransformPoint(boot.position).z);
                            mesh.GetVertices(points);
                            if(frames==0)
                            {
                                Assert.Greater(points.Count,1000);
                                float height=mesh.bounds.size.z; // The FBX is Z-up.
                                Assert.That(height,Is.InRange(1.35f,2.25f),"body scale");
                            }
                            foreach(var p in points)
                            {
                                Vector3 b=sample.Blade.MultiplyPoint3x4(p);
                                Vector3 s=sample.Shield.MultiplyPoint3x4(p);
                                if(Mathf.Abs(b.x)<.5f && Mathf.Abs(b.y)<.5f && Mathf.Abs(b.z)<.5f)
                                    Assert.Fail($"blade {attack.Kind} low={low} frame {i} blade coordinates {b:F3} at {sample.LocalBody.MultiplyPoint3x4(p):F3} hilt {sample.Hilt:F3}");
                                if(Mathf.Abs(s.y)<.018f && s.x*s.x+s.z*s.z<.34f*.34f)
                                    Assert.Fail($"shield {attack.Kind} low={low} frame {i} blade coordinates {b:F3} disc {s:F3} at {sample.LocalBody.MultiplyPoint3x4(p):F3}");
                            }
                            frames++;
                            if(active && fighter.CanAct) break;
                        }
                        Assert.IsTrue(active && fighter.CanAct,attack.Kind.ToString());
                        if(attack.Kind==AttackKind.Kick) Assert.Greater(reach,.59f);
                    }
                }
                Debug.Log($"[Motion] Checked {frames} frames against {points.Count} vertices");
            }
            finally
            {
                if(sample) sample.enabled=false;
                Time.captureDeltaTime=clock;
                Object.Destroy(mesh);
                SceneManager.UnloadSceneAsync("S_traversal");
            }
        }

        [UnityTest]
        public IEnumerator ShieldElbowStaysDownWhileHeStepsBehindIt()
        {
            yield return SceneManager.LoadSceneAsync("S_traversal", LoadSceneMode.Additive);
            float clock = Time.captureDeltaTime;
            AfterPose hook = null;
            try
            {
                Time.captureDeltaTime = 1f / 60;
                var pose = Object.FindAnyObjectByType<UlfrPose>();
                var fighter = pose.GetComponentInParent<WeaponSwing>().Owner;
                var input = fighter.GetComponent<PlayerInputReader>();
                var rig = pose.GetComponent<Animator>();
                Transform shoulder = rig.GetBoneTransform(HumanBodyBones.LeftUpperArm), elbow = rig.GetBoneTransform(HumanBodyBones.LeftLowerArm);
                float highest = -9, leap = 0;
                Vector3? last = null;
                hook = pose.gameObject.AddComponent<AfterPose>();
                hook.Late = () =>
                {
                    var arm = pose.transform.InverseTransformVector(elbow.position - shoulder.position);
                    highest = Mathf.Max(highest, arm.y);
                    if (last.HasValue) leap = Mathf.Max(leap, Vector3.Distance(arm, last.Value));
                    last = arm;
                };
                yield return PlayWait.Frames(30);
                fighter.BlockDown();
                yield return PlayWait.Frames(30);
                Assert.IsTrue(fighter.Guarding);
                highest = -9; // the raise itself is quick
                leap = 0;
                foreach (var way in new[] { new Vector2(0, .4f), new Vector2(.5f, 0), new Vector2(0, -.4f), new Vector2(-.5f, 0) })
                {
                    input.MoveOverride = way;
                    yield return PlayWait.Frames(45);
                }
                Assert.Less(highest, -.05f, "the elbow hangs below the shoulder");
                Assert.Less(leap, .06f, "and never snaps to the other side");
            }
            finally
            {
                if (hook) hook.Late = null;
                Time.captureDeltaTime = clock;
                SceneManager.UnloadSceneAsync("S_traversal");
            }
        }

        [UnityTest]
        public IEnumerator AdultPlayerBendsHisKneesWhenCrouching()
        {
            yield return SceneManager.LoadSceneAsync("S_traversal", LoadSceneMode.Additive);
            try
            {
                var pose = Object.FindAnyObjectByType<UlfrPose>();
                Assert.IsNotNull(pose);
                var a = pose.GetComponent<Animator>();
                Assert.IsTrue(a.isHuman && a.avatar.isValid);
                var head=a.GetBoneTransform(HumanBodyBones.Head);
                var eyes=head.GetComponentInChildren<MeshRenderer>();
                Assert.IsTrue(eyes && eyes.sharedMaterial.GetTexture("_BaseMap"));
                Assert.That(eyes.bounds.size.x,Is.InRange(.08f,.1f));
                var centre=head.InverseTransformPoint(eyes.bounds.center);
                var coat=pose.GetComponentInChildren<SkinnedMeshRenderer>().sharedMaterial.GetTexture("_BaseMap");
                Assert.AreEqual("Ulfr_Winter",coat.name);
                Assert.AreEqual(4096,coat.width);
                var knee = a.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
                var before = knee.localRotation;
                var gear = pose.GetComponentInParent<Wolf.Combat.WeaponSwing>();
                gear.Owner.Practice=true; // Exploration stows the blade. Check the grip with it drawn.
                yield return new WaitForSeconds(.4f);
                var right=a.GetBoneTransform(HumanBodyBones.RightHand).Find("RightPalm");
                var left=a.GetBoneTransform(HumanBodyBones.LeftHand).Find("LeftPalm");
                foreach(var palm in new[]{right,left})
                {
                    var rig=palm.GetComponent<SkinnedMeshRenderer>();
                    Assert.AreEqual(17,rig.bones.Length);
                    Assert.AreEqual(rig.sharedMesh.bindposeCount,rig.bones.Length);
                    foreach(string finger in new[]{"Index","Middle","Ring","Little","Thumb"})
                        Assert.IsTrue(palm.Find($"{finger}1/{finger}2/{finger}3"));
                }
                var socket=right.TransformPoint(0,.035f,.063f);
                Assert.Less(Vector3.Distance(socket,gear.Pivot.Find("Grip").position),.002f);
                var knuckle=right.Find("Index1");
                var narrow=knuckle.localRotation;
                pose.Hold(true,socket,gear.Pivot.forward,.03f);
                Assert.Greater(Quaternion.Angle(narrow,knuckle.localRotation),10);
                float sword = gear.Blade.transform.position.y;
                float shield = gear.Shield.position.y;
                pose.GetComponentInParent<TraversalController>().SetCrouch(true);
                yield return new WaitForSeconds(.55f);
                yield return null;
                Assert.Less(Vector3.Distance(head.TransformPoint(centre),eyes.bounds.center),.001f);
                Assert.Less(gear.Blade.transform.position.y, sword - .3f);
                Assert.Less(gear.Shield.position.y, shield - .3f);
                Assert.Greater(Quaternion.Angle(before, knee.localRotation), 20f);
                // On the floor itself: the capsule rides its skin's width above it.
                var boot = a.GetBoneTransform(HumanBodyBones.LeftFoot).position;
                float floor = float.NegativeInfinity;
                foreach (var hit in Physics.RaycastAll(boot + Vector3.up * .3f, Vector3.down, 1, ~0, QueryTriggerInteraction.Ignore))
                    if (!hit.transform.IsChildOf(gear.transform)) floor = Mathf.Max(floor, hit.point.y);
                Assert.That(boot.y - floor, Is.EqualTo(.121f).Within(.02f));
            }
            finally { SceneManager.UnloadSceneAsync("S_traversal"); }
        }
    }
}
