#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Wolf.Combat;
using Wolf.Core;
using Wolf.Player;
using PressMode = Wolf.Settings.PressMode;
using Object = UnityEngine.Object;

namespace Wolf.Tests
{
    /// <summary>Runs a callback once every pose of the frame has been written.</summary>
    [DefaultExecutionOrder(1000)]
    public sealed class AfterPose : MonoBehaviour
    {
        public Action Late;
        void LateUpdate() => Late?.Invoke();
    }

    /// <summary>Sits or mounts someone where the game's scenes do it: after the body's own pose, before the cloth's.</summary>
    [DefaultExecutionOrder(500)]
    public sealed class StagedPose : MonoBehaviour
    {
        public Action Late;
        void LateUpdate() => Late?.Invoke();
    }

    /// <summary>
    /// Contact sheets of every body motion: a row from the side, one from the front quarter and one from where the player's
    /// camera follows, eight moments each.
    /// Set WOLF_POSE_REEL to a folder; WOLF_POSE_ONLY (comma separated) picks motions.
    /// </summary>
    public sealed class PoseReelTests
    {
        const int Cells = 8;
        static readonly int W = Environment.GetEnvironmentVariable("WOLF_POSE_LARGE") == null ? 230 : 460, H = W * 33 / 23;
        string _folder;
        Camera _camera;
        RenderTexture _rt;
        GameModeService _modes, _was;
        readonly List<string> _log = new List<string>();

        static GameObject Prefab(string name) =>
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Wolf/Content/Enemies/" + name + ".prefab");

        // A bystander: the prefab's body with none of its fighting parts.
        static UlfrPose Civilian(string prefab, Vector3 at, float yaw, string garment = null)
        {
            var asleep = new GameObject("Asleep");
            asleep.SetActive(false);
            var whole = Object.Instantiate(Prefab(prefab), asleep.transform);
            var visual = whole.GetComponentInChildren<UlfrPose>(true).transform;
            var stand = new GameObject(prefab + " stand").transform;
            stand.SetParent(asleep.transform, false);
            visual.SetParent(stand, false);
            visual.GetComponent<UlfrPose>().Companion = true;
            if (garment != null)
            {
                var body = visual.GetComponentInChildren<SkinnedMeshRenderer>(true);
                var coat = new GameObject(garment).AddComponent<SkinnedMeshRenderer>();
                coat.transform.SetParent(body.transform, false);
                coat.sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/_Wolf/Art/Folk/" + garment + ".asset");
                coat.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Wolf/Art/Folk/" + garment + "0.mat");
                coat.bones = body.bones;
                coat.rootBone = body.rootBone;
                coat.updateWhenOffscreen = true;
            }
            stand.SetPositionAndRotation(at, Quaternion.Euler(0, yaw, 0));
            Object.DestroyImmediate(whole);
            stand.SetParent(null, true);
            Object.Destroy(asleep);
            return visual.GetComponent<UlfrPose>();
        }

        IEnumerator Strip(string name, Transform subject, int warm, int every, Action<int> drive = null, float low = 0f, float size = 1.08f)
        {
            var only = Environment.GetEnvironmentVariable("WOLF_POSE_ONLY");
            if (!string.IsNullOrEmpty(only) && !only.Split(',').Any(name.StartsWith)) yield break;
            var sheet = new Texture2D(W * Cells, H * 3, TextureFormat.RGB24, false);
            int frame = 0, cell = 0;
            var hook = subject.gameObject.AddComponent<AfterPose>();
            hook.Late = () =>
            {
                drive?.Invoke(frame);
                if (frame >= warm && cell < Cells && (frame - warm) % every == 0)
                {
                    for (int row = 0; row < 3; row++)
                    {
                        var focus = subject.position + Vector3.up * (.93f + low + (row == 2 ? .1f : 0));
                        var from = Quaternion.Euler(row == 2 ? 13 : 4, subject.eulerAngles.y + (row == 0 ? 90 : row == 1 ? 148 : 12), 0) * Vector3.back;
                        _camera.orthographicSize = row == 2 ? size * .72f : size;
                        _camera.transform.SetPositionAndRotation(focus + from * 6, Quaternion.LookRotation(-from));
                        _camera.Render();
                        var old = RenderTexture.active;
                        RenderTexture.active = _rt;
                        sheet.ReadPixels(new Rect(0, 0, W, H), cell * W, (2 - row) * H, false);
                        RenderTexture.active = old;
                    }
                    cell++;
                }
                frame++;
            };
            while (cell < Cells) yield return null;
            sheet.Apply();
            File.WriteAllBytes(Path.Combine(_folder, name + ".png"), sheet.EncodeToPNG());
            hook.Late = null;
            Object.Destroy(hook);
            Object.Destroy(sheet);
        }

        static AttackSnapshot Blow(float scale) =>
            new AttackSnapshot { Weapon = WeaponKind.Sword, Zone = HitZone.Body, DamageScale = scale, Unblockable = true };

        // Speech-like loudness: syllables inside phrases with pauses between them.
        internal static float Voice(float t)
        {
            float phrase = Mathf.Repeat(t, 3.1f);
            return phrase > 2.3f ? 0 : Mathf.Clamp01(.45f + .5f * Mathf.Sin(t * 23f) * Mathf.Sin(t * 5.3f));
        }

        /// <summary>Close-ups of the main faces while someone walks past them: ahead, from the quarter, and the eyes. Set WOLF_FACE_REEL to a folder.</summary>
        [UnityTest, Timeout(900000)]
        public IEnumerator Faces()
        {
            _folder = Environment.GetEnvironmentVariable("WOLF_FACE_REEL");
            if (string.IsNullOrEmpty(_folder)) Assert.Ignore("Set WOLF_FACE_REEL to a folder.");
            Directory.CreateDirectory(_folder);
            Services.TryGet(out _was);
            yield return SceneManager.LoadSceneAsync("S_traversal", LoadSceneMode.Additive);
            float clock = Time.captureDeltaTime;
            Time.captureDeltaTime = 1f / 60;
            _modes = new GameModeService(new EventBus());
            Services.Register(_modes);
            const int size = 512;
            _rt = new RenderTexture(size, size, 24) { antiAliasing = 4 };
            _camera = new GameObject("Face camera").AddComponent<Camera>();
            _camera.nearClipPlane = .05f;
            _camera.targetTexture = _rt;
            _camera.enabled = false;
            var made = new List<GameObject>();
            try
            {
                var player = Object.FindAnyObjectByType<UlfrPose>();
                player.GetComponentInParent<PlayerCombat>().enabled = false;
                player.GetComponentInParent<LocomotionMotor>().Teleport(new Vector3(0, 0, -4), Quaternion.Euler(0, 150, 0));
                var passer = Civilian("Fyrdman", new Vector3(0, 0, -20), 0);
                made.Add(passer.transform.parent.gameObject);
                foreach (string name in new[] { "Ulfr", "Eydis", "Bjarki", "Grim", "Waldric" })
                {
                    var who = name == "Ulfr" ? player : Civilian(name, new Vector3(0, 0, -4), 150);
                    if (who != player)
                    {
                        player.GetComponentInParent<LocomotionMotor>().Teleport(new Vector3(-9, 0, 9), Quaternion.identity);
                        made.Add(who.transform.parent.gameObject);
                    }
                    who.Listener = passer;
                    var head = who.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Head);
                    var sheet = new Texture2D(size * 6, size * 3, TextureFormat.RGB24, false);
                    int frame = 0, cell = 0;
                    var hook = who.gameObject.AddComponent<AfterPose>();
                    hook.Late = () =>
                    {
                        // Two steps to one side, a stand, and across to the other.
                        float along = frame < 70 ? 0 : Mathf.Clamp01((frame - 70) / 20f) * 1.1f - Mathf.Clamp01((frame - 130) / 26f) * 2.2f;
                        passer.transform.parent.position = who.transform.position + who.transform.forward * 1.9f + who.transform.right * along;
                        if (frame >= 62 && (frame - 62) % 20 == 0 && cell < 6)
                        {
                            for (int row = 0; row < 3; row++)
                            {
                                var focus = head.position + who.transform.up * (row == 2 ? .075f : .09f) + who.transform.forward * .06f;
                                var from = Quaternion.Euler(row == 1 ? 14 : 2, who.transform.eulerAngles.y + (row == 1 ? 142 : 180), 0) * Vector3.back;
                                _camera.fieldOfView = row == 2 ? 9 : 24;
                                _camera.transform.SetPositionAndRotation(focus + from * .85f, Quaternion.LookRotation(-from));
                                _camera.Render();
                                var old = RenderTexture.active;
                                RenderTexture.active = _rt;
                                sheet.ReadPixels(new Rect(0, 0, size, size), cell * size, (2 - row) * size, false);
                                RenderTexture.active = old;
                            }
                            cell++;
                        }
                        frame++;
                    };
                    while (cell < 6) yield return null;
                    sheet.Apply();
                    File.WriteAllBytes(Path.Combine(_folder, name + ".png"), sheet.EncodeToPNG());
                    Object.Destroy(hook);
                    Object.Destroy(sheet);
                    if (who != player) who.transform.parent.gameObject.SetActive(false);
                }
            }
            finally
            {
                Time.captureDeltaTime = clock;
                Services.Unregister(_modes);
                if (_was != null) Services.Register(_was);
                foreach (var g in made) if (g) Object.Destroy(g);
                Object.Destroy(_camera.gameObject);
                _rt.Release();
                SceneManager.UnloadSceneAsync("S_traversal");
            }
        }

        [UnityTest, Timeout(900000)]
        public IEnumerator Reel()
        {
            _folder = Environment.GetEnvironmentVariable("WOLF_POSE_REEL");
            if (string.IsNullOrEmpty(_folder)) Assert.Ignore("Set WOLF_POSE_REEL to a folder.");
            Directory.CreateDirectory(_folder);
            Services.TryGet(out _was);
            yield return SceneManager.LoadSceneAsync("S_traversal", LoadSceneMode.Additive);
            float clock = Time.captureDeltaTime;
            Time.captureDeltaTime = 1f / 60;
            _modes = new GameModeService(new EventBus());
            Services.Register(_modes);
            _rt = new RenderTexture(W, H, 24) { antiAliasing = 4 };
            _camera = new GameObject("Reel camera").AddComponent<Camera>();
            _camera.orthographic = true;
            _camera.nearClipPlane = .1f;
            _camera.farClipPlane = 40;
            _camera.clearFlags = CameraClearFlags.SolidColor;
            _camera.backgroundColor = new Color(.56f, .6f, .63f);
            _camera.targetTexture = _rt;
            _camera.enabled = false;
            var made = new List<GameObject>();
            try
            {
                var pose = Object.FindAnyObjectByType<UlfrPose>();
                var body = pose.transform;
                var player = pose.GetComponentInParent<TraversalController>();
                var fighter = player.GetComponent<Combatant>();
                var input = player.GetComponent<PlayerInputReader>();
                player.GetComponent<PlayerCombat>().enabled = false;
                var motor = player.GetComponent<LocomotionMotor>();
                var view = new GameObject("Reel view").transform;
                made.Add(view.gameObject);
                player.CameraView = view;
                void Place(Vector3 at, float yaw = 0)
                {
                    input.MoveOverride = Vector2.zero;
                    player.Halt();
                    motor.Teleport(at, Quaternion.Euler(0, yaw, 0));
                }
                // Sprint is a held key; press it through the reader's own switch.
                var sprint = typeof(PlayerInputReader).GetField("_sprintOn", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                var bones = body.GetComponent<Animator>();
                _log.Add(string.Join(", ", Enumerable.Range(0, (int)HumanBodyBones.LastBone).Select(b => (HumanBodyBones)b).Where(b => bones.GetBoneTransform(b))
                    .Select(b => $"{b} {body.InverseTransformPoint(bones.GetBoneTransform(b).position):F3}")));

                Place(new Vector3(0, 0, -4));
                yield return Strip("01_idle", body, 90, 30);
                yield return Strip("02_idle_long", body, 0, 150);
                yield return Strip("02b_idle_hands", body, 0, 90, null, 0, .42f);
                Place(new Vector3(0, 0, -4));
                input.MoveOverride = new Vector2(0, .3f);
                yield return Strip("03_walk", body, 60, 7);
                Place(new Vector3(0, 0, -4));
                input.MoveOverride = Vector2.up;
                yield return Strip("04_jog", body, 60, 5);
                Place(new Vector3(0, 0, -4));
                input.Sprint = PressMode.Toggle;
                sprint.SetValue(input, true);
                input.MoveOverride = Vector2.up;
                yield return Strip("05_sprint", body, 60, 4);
                input.Sprint = PressMode.Hold;
                Place(new Vector3(0, 0, -4));
                yield return PlayWait.Frames(30);
                yield return Strip("06_start", body, 0, 4, f => { if (f == 2) input.MoveOverride = Vector2.up; });
                yield return Strip("07_stop", body, 0, 4, f => { if (f == 2) input.MoveOverride = Vector2.zero; });
                yield return Strip("08_turn", body, 0, 4, f => { if (f == 2) input.MoveOverride = new Vector2(0, -.3f); });
                Place(new Vector3(0, 0, 10));
                var target = new GameObject("Reel target").transform;
                made.Add(target.gameObject);
                target.position = new Vector3(0, 0, 16);
                player.Facing = target;
                input.MoveOverride = new Vector2(.45f, 0);
                yield return Strip("09_strafe", body, 40, 7);
                Place(new Vector3(0, 0, 10));
                input.MoveOverride = new Vector2(0, -.45f);
                yield return Strip("10_backstep", body, 40, 7);
                player.Facing = null;
                Place(new Vector3(-8, .05f, .6f));
                input.MoveOverride = new Vector2(0, .3f);
                yield return Strip("11_slope", body, 110, 7);
                Place(new Vector3(-13.4f, 2, 6));
                yield return Strip("12_slope_stand", body, 60, 20);
                Place(new Vector3(8, .05f, .5f));
                input.MoveOverride = new Vector2(0, .3f);
                yield return Strip("13_steps", body, 50, 14);
                Place(new Vector3(0, 0, -4));
                player.SetCrouch(true);
                yield return Strip("14_crouch_idle", body, 60, 30);
                input.MoveOverride = Vector2.up;
                yield return Strip("15_crouch_walk", body, 50, 9);
                player.SetCrouch(false);
                Place(new Vector3(0, 2.6f, -4));
                yield return Strip("16_land", body, 36, 5);

                // Armed, away from exploration.
                _modes.Push(GameMode.Combat);
                Place(new Vector3(0, 0, -4));
                yield return Strip("20_guard_idle", body, 60, 30);
                input.MoveOverride = new Vector2(0, 1);
                yield return Strip("21_armed_jog", body, 60, 5);
                Place(new Vector3(0, 0, -4));
                yield return PlayWait.Frames(40);
                float span = fighter.Light.Windup + fighter.Light.Active + fighter.Light.Recovery;
                yield return Strip("22_light", body, 0, Mathf.CeilToInt(span * 60 / 7), f => { if (f == 0) fighter.RequestLight(); });
                yield return PlayWait.Frames(40);
                span = fighter.Heavy.Windup + fighter.Heavy.Active + fighter.Heavy.Recovery;
                yield return Strip("23_heavy", body, 0, Mathf.CeilToInt(span * 60 / 7), f => { if (f == 0) fighter.RequestHeavy(); });
                yield return PlayWait.Frames(40);
                yield return Strip("24_kick", body, 0, 6, f => { if (f == 0) fighter.RequestKick(); });
                yield return PlayWait.Frames(60);
                yield return Strip("25_block", body, 0, 5, f => { if (f == 0) fighter.BlockDown(); });
                yield return Strip("26_guard_step", body, 30, 7, f => { if (f == 0) input.MoveOverride = new Vector2(0, .4f); });
                input.MoveOverride = Vector2.zero;
                fighter.BlockUp();
                yield return PlayWait.Frames(60);
                yield return Strip("27_dodge", body, 0, 4, f => { if (f == 0) fighter.RequestDodge(body.right); });
                yield return PlayWait.Frames(60);

                var foe = Object.Instantiate(Prefab("Raider_Fireguard"), new Vector3(1.2f, 0, -2.6f), Quaternion.Euler(0, 200, 0));
                made.Add(foe);
                foreach (var b in foe.GetComponents<MonoBehaviour>()) if (b.GetType().Name == "EnemyBrain") b.enabled = false;
                yield return PlayWait.Frames(10);
                var other = foe.GetComponent<Combatant>();
                var foeBody = foe.GetComponentInChildren<UlfrPose>().transform;
                other.HasShield = false;
                Place(new Vector3(0, 0, -4));
                yield return PlayWait.Frames(20);
                yield return Strip("30_foe_idle", foeBody, 0, 20);
                yield return Strip("31_hit", foeBody, 0, 4, f => { if (f == 2) other.TakeHit(Blow(1), fighter); });
                yield return PlayWait.Frames(40);
                yield return Strip("32_stagger", foeBody, 0, 7, f => { if (f == 2) other.Stagger(.8f); });
                yield return PlayWait.Frames(60);
                yield return Strip("34_floored", foeBody, 0, 11, f => { if (f == 2) other.Machine.Enter(ActionState.KnockedDown, 1.1f); }, -.2f, 1.35f);
                yield return PlayWait.Frames(30);
                span = other.Light.Windup + other.Light.Active + other.Light.Recovery;
                yield return Strip("35_foe_light", foeBody, 0, Mathf.CeilToInt(span * 60 / 7), f => { if (f == 0) other.RequestLight(); });
                yield return PlayWait.Frames(40);
                span = other.Heavy.Windup + other.Heavy.Active + other.Heavy.Recovery;
                yield return Strip("36_foe_heavy", foeBody, 0, Mathf.CeilToInt(span * 60 / 7), f => { if (f == 0) other.RequestHeavy(); });
                yield return PlayWait.Frames(40);
                // The player's guard takes a blow, from the front.
                fighter.BlockDown();
                yield return PlayWait.Frames(60);
                yield return Strip("25b_block_struck", body, 0, 4, f => { if (f == 2) fighter.TakeHit(Blow(1), other); });
                fighter.BlockUp();
                foreach (var (where, called) in new[] { (new Vector3(0, 0, -2.6f), "33b_death_behind"), (new Vector3(2.8f, 0, -4), "33c_death_side"), (new Vector3(1.2f, 0, -5.6f), "33d_death_front") })
                {
                    var victim = Object.Instantiate(Prefab("Raider_Fireguard"), new Vector3(1.2f, 0, -4), Quaternion.Euler(0, 180, 0));
                    made.Add(victim);
                    foe.SetActive(false);
                    foreach (var b in victim.GetComponents<MonoBehaviour>()) if (b.GetType().Name == "EnemyBrain") b.enabled = false;
                    Place(where);
                    yield return PlayWait.Frames(30);
                    var dying = victim.GetComponent<Combatant>();
                    yield return Strip(called, victim.transform, 0, 14, f => { if (f == 2) dying.TakeHit(Blow(60), fighter); }, -.5f, 1.8f);
                    Object.Destroy(victim);
                }
                foe.SetActive(true);
                Place(new Vector3(0, 0, -4));
                foreach (var b in foe.GetComponents<MonoBehaviour>()) if (b.GetType().Name == "EnemyBrain") b.enabled = true;
                yield return Strip("33_death", foe.transform, 0, 16, f =>
                {
                    if (f == 2) other.TakeHit(Blow(60), fighter);
                }, -.2f, 1.35f);
                Object.Destroy(foe);
                _modes.Pop(GameMode.Combat);

                // People.
                var speaker = Civilian("Eydis", new Vector3(4, 0, -6), 180);
                var man = Civilian("Fyrdman", new Vector3(6.5f, 0, -7.6f), 0);
                made.Add(speaker.transform.parent.gameObject);
                made.Add(man.transform.parent.gameObject);
                speaker.Listener = man;
                man.Listener = speaker;
                speaker.transform.parent.position = new Vector3(6.5f, 0, -5.6f);
                speaker.transform.parent.rotation = Quaternion.Euler(0, 180, 0);
                Place(new Vector3(0, 0, -4));
                yield return Strip("40_talk_woman", speaker.transform, 30, 22, f => speaker.Speak(Voice(f / 60f)));
                yield return Strip("40b_talk_hands", speaker.transform, 30, 22, f => speaker.Speak(Voice(f / 60f)), .18f, .5f);
                yield return Strip("41_talk_woman_later", speaker.transform, 200, 26, f => speaker.Speak(Voice(f / 60f + 5)));
                yield return Strip("42_listen_man", man.transform, 0, 60, f => speaker.Speak(Voice(f / 60f)));
                speaker.Speak(0);
                yield return Strip("43_talk_man", man.transform, 30, 24, f => man.Speak(Voice(f / 60f)));
                man.Speak(0);
                speaker.transform.parent.position = new Vector3(20, 0, -24);
                man.Listener = null;
                yield return Strip("44_folk_idle", man.transform, 90, 110);
                yield return Strip("44b_folk_hands", man.transform, 0, 110, null, .02f, .42f);
                var walker = man.transform.parent;
                yield return Strip("45_folk_walk", man.transform, 70, 7, f => walker.position += walker.forward * (1.25f / 60));
                walker.SetPositionAndRotation(new Vector3(6.5f, 0, -7.6f), Quaternion.identity);
                yield return Strip("46_folk_turn", man.transform, 30, 6, f => { if (f >= 30 && f < 66) walker.Rotate(0, 90f / 36, 0); });
                var staged = man.gameObject.AddComponent<StagedPose>();
                staged.Late = () => man.Sit(.3f, man.transform.TransformPoint(-.2f, .72f, .42f), man.transform.TransformPoint(.2f, .72f, .42f));
                yield return Strip("47_sit", man.transform, 10, 20);
                var horse = new GameObject("Reel horse").transform;
                horse.SetParent(walker, false);
                horse.localPosition = new Vector3(0, -.8f, 0);
                walker.position += Vector3.up * .8f;
                staged.Late = () => man.Ride(horse, 0);
                yield return Strip("49_ride", man.transform, 10, 9, f => walker.position += walker.forward * (4f / 60) + Vector3.up * (.012f * Mathf.Sin(f * .25f)));
                walker.position -= Vector3.up * .8f;
                Object.Destroy(staged);
                yield return Strip("48_reach", man.transform, 10, 12, f => man.CatchWrist(man.transform.TransformPoint(.2f, 1.15f, .55f)));

                foreach (string garment in new[] { "Tunic", "Noble", "Cloak", "Habit" })
                {
                    var worn = Civilian("Fyrdman", new Vector3(0, 0, -20), 0, garment);
                    made.Add(worn.transform.parent.gameObject);
                    var on = worn.transform.parent;
                    // A walk, a stop at frame 100 and a turn on the spot.
                    yield return Strip("50_" + garment, worn.transform, 72, 9, f =>
                    {
                        if (f < 100) on.position += on.forward * (1.5f / 60);
                        else if (f < 124) on.Rotate(0, 90f / 24, 0);
                    });
                    on.gameObject.SetActive(false);
                }

                // What one body costs.
                foreach (var actor in new MonoBehaviour[] { pose, speaker, pose.GetComponent<Kirtle>() })
                {
                    var tick = (Action)Delegate.CreateDelegate(typeof(Action), actor, "LateUpdate");
                    for (int i = 0; i < 300; i++) tick(); // warm: the first touch of a collider makes its wrapper
                    long before = GC.GetAllocatedBytesForCurrentThread();
                    double best = double.MaxValue; // the quietest batch: the machine is shared
                    for (int batch = 0; batch < 40; batch++)
                    {
                        long from = System.Diagnostics.Stopwatch.GetTimestamp();
                        for (int i = 0; i < 100; i++) tick();
                        best = Math.Min(best, (System.Diagnostics.Stopwatch.GetTimestamp() - from) * 1e6 / System.Diagnostics.Stopwatch.Frequency / 100);
                    }
                    long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
                    _log.Add($"{actor.name} {actor.GetType().Name}: {best:F2} us a pose, {bytes} B in 4000 poses");
                }
                File.WriteAllLines(Path.Combine(_folder, "reel.txt"), _log);
            }
            finally
            {
                Time.captureDeltaTime = clock;
                Services.Unregister(_modes);
                if (_was != null) Services.Register(_was);
                foreach (var g in made) if (g) Object.Destroy(g);
                Object.Destroy(_camera.gameObject);
                _rt.Release();
                SceneManager.UnloadSceneAsync("S_traversal");
            }
        }
    }
}
#endif
