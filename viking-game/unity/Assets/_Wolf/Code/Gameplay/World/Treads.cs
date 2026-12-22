using System.Collections.Generic;
using UnityEngine;
using Wolf.Player;

namespace Wolf.World
{
    /// <summary>
    /// Watches the people near the camera: a boot coming down kicks up what it stands on, a hard landing more, breath
    /// clouds over snow, and dust hangs in the air of a hall. Spawns itself once per play session, as HitStopRunner does.
    /// </summary>
    [DefaultExecutionOrder(2000)]
    public sealed class Treads : MonoBehaviour
    {
        const float Near = 13, BreathNear = 8;

        sealed class Walker
        {
            public UlfrPose Who;
            public Transform Body, Head;
            public readonly Transform[] Feet = new Transform[2];
            public readonly Vector3[] Was = new Vector3[2];
            public readonly bool[] Swung = new bool[2];
            public Vector3 At, Go;
            public float Breath, Wisp, Fall, Effort;
            public bool Seen, Cold;
        }

        readonly Dictionary<UlfrPose, Walker> _all = new();
        readonly List<Walker> _near = new();
        float _look, _mote;
        bool _hall, _snows;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Spawn() => DontDestroyOnLoad(new GameObject("Treads").AddComponent<Treads>().gameObject);

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            var lens = Camera.main;
            if (dt <= 0 || !lens) return;
            var eye = lens.transform.position;
            if ((_look -= Time.unscaledDeltaTime) <= 0) { _look = .7f; Look(eye); }
            for (int i = _near.Count - 1; i >= 0; i--)
            {
                var w = _near[i];
                if (!w.Who || !w.Body.gameObject.activeInHierarchy) { _near.RemoveAt(i); w.Seen = false; continue; }
                Follow(w, dt);
                if (w.Cold && (w.At - eye).sqrMagnitude < BreathNear * BreathNear) Breathe(w, dt);
            }
            if (_snows) Fx.One.About(eye, lens.transform.forward);
            if (_hall && (_mote += dt * 9) > 1) { _mote = 0; Fx.Mote(eye + lens.transform.forward * 3); }
        }

        void Look(Vector3 eye)
        {
            bool roofed = Physics.Raycast(eye, Vector3.up, 20, ~0, QueryTriggerInteraction.Ignore);
            _snows = Fx.One.Snowfall(eye, roofed);
            _hall = roofed && Fx.Under(eye, 5, out _) == Surface.Hard;
            _near.Clear();
            foreach (var who in FindObjectsByType<UlfrPose>())
            {
                var at = who.transform.position;
                bool near = (at - eye).sqrMagnitude < Near * Near && who.Head && who.TryGetComponent(out Animator bones) && bones.isHuman;
                if (!_all.TryGetValue(who, out var w))
                {
                    if (!near) continue;
                    var a = who.GetComponent<Animator>();
                    _all[who] = w = new Walker { Who = who, Body = who.transform, Head = who.Head, Breath = Random.value * 3 };
                    w.Feet[0] = a.GetBoneTransform(HumanBodyBones.LeftFoot);
                    w.Feet[1] = a.GetBoneTransform(HumanBodyBones.RightFoot);
                }
                if (!near) { w.Seen = false; continue; }
                w.Cold = (at - eye).sqrMagnitude < BreathNear * BreathNear && (_snows || Fx.Under(at, .7f, out _) == Surface.Snow);
                _near.Add(w);
            }
            if (_all.Count > 300) _all.Clear();   // people of levels long left
        }

        void Follow(Walker w, float dt)
        {
            var at = w.Body.position;
            var go = (at - w.At) / dt;
            bool jumped = !w.Seen || go.sqrMagnitude > 900;
            w.At = at;
            w.Seen = true;
            if (jumped) { for (int i = 0; i < 2; i++) { w.Was[i] = w.Feet[i].position; w.Swung[i] = false; } w.Fall = 0; return; }

            if (go.y < -3) w.Fall = Mathf.Max(w.Fall, -go.y);
            else if (w.Fall > 0)
            {
                if (go.y > -.6f && w.Fall > 4.2f) Fx.Kick(at, Vector3.zero, Mathf.Clamp(w.Fall * .3f, 1.2f, 3));
                if (go.y > -.6f) w.Fall = 0;
            }
            go.y = 0;
            w.Go = go;
            float speed = go.magnitude;
            w.Effort = Mathf.MoveTowards(w.Effort, speed > 3 ? 1 : 0, dt * (speed > 3 ? .3f : .08f));
            for (int i = 0; i < 2; i++)
            {
                var foot = w.Feet[i].position;
                var step = (foot - w.Was[i]) / dt;
                step.y = 0;
                w.Was[i] = foot;
                float swing = step.magnitude;
                if (Planted(ref w.Swung[i], swing, speed)) Fx.Kick(foot + Vector3.down * .06f, go, Mathf.Clamp(speed * .2f, .22f, 1.1f));
            }
        }

        /// <summary>A foot that swung past the body and has now stopped on the ground: once a stride, never for a slide or a stand.</summary>
        internal static bool Planted(ref bool swung, float foot, float body)
        {
            if (foot > 1.25f * body && body > .6f) swung = true;
            else if (swung && foot < .45f * body + .1f) { swung = false; return true; }
            return false;
        }

        static void Breathe(Walker w, float dt)
        {
            float cycle = Mathf.Lerp(3.9f, 1.5f, w.Effort), length = Mathf.Lerp(1, .55f, w.Effort);
            if ((w.Breath += dt) > cycle) w.Breath = Random.Range(-.3f, .1f);
            if (w.Breath < 0 || w.Breath > length || (w.Wisp -= dt) > 0) return;
            w.Wisp = .035f;
            Fx.Breath(w.Head.position + w.Body.forward * .13f + w.Body.up * .035f, w.Body.forward, w.Go * .85f, Mathf.Sin(Mathf.PI * w.Breath / length) * (1 + .5f * w.Effort));
        }
    }
}
