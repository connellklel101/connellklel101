using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Wolf.Core;
using Wolf.Player;

namespace Wolf.Settings.Unity
{
    /// <summary>
    /// The lens in cutscenes and talk: sharp on whoever the shot is about, softer behind them. It pulls focus as a camera
    /// operator would, and starts sharp on every cut. In play, and when nobody is near, everything is sharp.
    /// </summary>
    public sealed class FocusPuller
    {
        const float LensMm = 75, Blur = .62f, Reach = 9;

        UlfrPose[] _people = System.Array.Empty<UlfrPose>();
        float _looked, _at, _speed;
        Vector3 _eye;
        Quaternion _turn;

        /// <summary>How far away the lens is focused, in metres; 0 with everything sharp.</summary>
        public float Focus { get; private set; }

        static Vector3 _aim;
        static int _aimed = -9;

        /// <summary>What this frame's shot is pointed at, when the scene knows: a hound or a cup, not the man behind it.</summary>
        public static void Aim(Vector3 at) { _aim = at; _aimed = Time.frameCount; }

        public void Step(DepthOfField dof, bool wanted)
        {
            var lens = Camera.main;
            bool film = lens && Services.TryGet(out GameModeService modes) && modes.Current is GameMode.Cutscene or GameMode.Dialogue;
            float to = film ? Subject(lens) : 0;
            ClearTheView(lens, film, to);
            if (!wanted) to = 0;
            if (to <= 0)
            {
                if (Focus > 0) ReleaseTo(dof, wanted);
                Focus = 0;
                return;
            }
            var t = lens.transform;
            bool cut = Focus <= 0 || (t.position - _eye).sqrMagnitude > .5f || Quaternion.Angle(t.rotation, _turn) > 12;
            _eye = t.position; _turn = t.rotation;
            _at = cut ? to : Mathf.SmoothDamp(_at, to, ref _speed, .28f, 40, Time.unscaledDeltaTime);
            if (cut) _speed = 0;
            Focus = _at;
            dof.mode.Override(DepthOfFieldMode.Bokeh);
            dof.focusDistance.Override(_at);
            dof.focalLength.Override(LensMm);
            // Opened or stopped down for the same softness at infinity whether they stand near or far.
            dof.aperture.Override(Mathf.Clamp(LensMm * LensMm / 1000 / (_at - LensMm / 1000) / Blur, 1, 32));
            dof.bladeCount.Override(7);
        }

        static readonly int Subjects = Shader.PropertyToID("_WolfSubject");

        /// <summary>Whom the camera follows in play.</summary>
        public static Transform Hero;

        // Wolf/Tree dissolves leaves between the lens and this point.
        void ClearTheView(Camera lens, bool film, float depth)
        {
            Vector4 at = default;
            if (film && depth > 0)
            {
                at = Time.frameCount - _aimed <= 1 ? _aim : lens.transform.position + lens.transform.forward * depth;
                at.w = 1;
            }
            else if (!film && lens && Hero && (Hero.position - lens.transform.position).sqrMagnitude < 100)
            {
                at = Hero.position + Vector3.up * 1.15f;
                at.w = 1;
            }
            Shader.SetGlobalVector(Subjects, at);
        }

        static void ReleaseTo(DepthOfField dof, bool wanted)
        {
            dof.mode.Override(DepthOfFieldMode.Off);
            dof.mode.overrideState = !wanted;
        }

        float Subject(Camera lens)
        {
            if (Time.unscaledTime - _looked > .4f || _looked == 0)
            {
                _looked = Time.unscaledTime;
                _people = Object.FindObjectsByType<UlfrPose>();
            }
            float best = float.MaxValue, depth = 0;
            if (Time.frameCount - _aimed <= 1)
            {
                // A body near the aim gives the face's own depth; otherwise the thing aimed at is the subject.
                foreach (var p in _people)
                {
                    if (!p || !p.isActiveAndEnabled || !p.Head) continue;
                    float off = Vector3.Distance(p.Head.position, _aim);
                    var face = lens.WorldToViewportPoint(p.Head.position);
                    if (off > .9f || off >= best || face.z < .5f || face.y > 1 || face.x < 0 || face.x > 1) continue;
                    best = off; depth = face.z;
                }
                if (depth == 0) depth = lens.WorldToViewportPoint(_aim).z;
                return depth < .5f || depth > Reach ? 0 : depth;
            }
            foreach (var p in _people)
            {
                if (!p || !p.isActiveAndEnabled) continue;
                var at = lens.WorldToViewportPoint(p.Head ? p.Head.position : p.transform.position + Vector3.up * 1.6f);
                if (at.z < .5f || at.z > Reach || at.x < .08f || at.x > .92f || at.y < .2f || at.y > 1) continue;
                // Near the middle counts most; a shoulder in the foreground, or a turned back, is seldom the subject.
                float score = at.z * .5f + Mathf.Abs(at.x - .5f) * 7 + (at.z < 1.15f ? 3 : 0)
                    + (Vector3.Dot(p.transform.forward, lens.transform.forward) > .4f ? 2 : 0);
                if (score >= best) continue;
                best = score; depth = at.z;
            }
            return depth;
        }
    }
}
