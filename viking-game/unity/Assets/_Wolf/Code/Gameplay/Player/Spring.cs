using UnityEngine;

namespace Wolf.Player
{
    /// <summary>A damped spring solved exactly, so 30 and 240 frames a second follow the same curve.</summary>
    internal struct Spring
    {
        public float X, V;

        public float To(float target, float speed, float dt, float damping = 1)
        {
            if (dt <= 0) return X;
            float d = X - target, fade = Mathf.Exp(-damping * speed * dt);
            if (damping >= 1)
            {
                float k = V + speed * d;
                X = target + (d + k * dt) * fade;
                V = (V - speed * k * dt) * fade;
                return X;
            }
            float w = speed * Mathf.Sqrt(1 - damping * damping), b = (V + damping * speed * d) / w;
            float c = Mathf.Cos(w * dt), s = Mathf.Sin(w * dt);
            X = target + fade * (d * c + b * s);
            V = fade * ((b * w - damping * speed * d) * c - (d * w + damping * speed * b) * s);
            return X;
        }
    }

    /// <summary>One arm as joint angles in degrees: it can be blended without the hand cutting through the body.</summary>
    internal struct ArmPose
    {
        /// <summary>Upper arm forward, upper arm out, elbow bend, forearm turned in, palm turned up, fingers closed (0..1).</summary>
        public float Swing, Abduct, Flex, Inward, Palm, Curl;

        public ArmPose(float swing, float abduct, float flex, float inward, float palm, float curl)
        {
            Swing = swing; Abduct = abduct; Flex = flex; Inward = inward; Palm = palm; Curl = curl;
        }

        public static ArmPose Lerp(in ArmPose a, in ArmPose b, float t) => new ArmPose(
            a.Swing + (b.Swing - a.Swing) * t, a.Abduct + (b.Abduct - a.Abduct) * t, a.Flex + (b.Flex - a.Flex) * t,
            a.Inward + (b.Inward - a.Inward) * t, a.Palm + (b.Palm - a.Palm) * t, a.Curl + (b.Curl - a.Curl) * t);
    }

    /// <summary>Who spoke last, so people near them can turn and listen.</summary>
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    internal static partial class Voices
    {
        public static UlfrPose Now, Before;
        public static float At = -99;
        /// <summary>Everyone about, so those standing face to face can find each other.</summary>
        public static readonly System.Collections.Generic.List<UlfrPose> Folk = new();
        static readonly System.Collections.Generic.List<Light> _fires = new();
        static float _firesAt = -99;
        static int _frame = -1;
        static Vector3 _eye;

        /// <summary>The camera's place, looked up once a frame for every body.</summary>
        public static bool Watched { get; private set; }

        /// <summary>Nothing is ever drawn by itself in a batch run, so there everyone counts as seen.</summary>
        public static bool Unseen(Renderer body) => !body.isVisible && !Application.isBatchMode;

        public static Vector3 Eye
        {
            get
            {
                if (_frame == Time.frameCount) return _eye;
                _frame = Time.frameCount;
                var view = Camera.main;
                Watched = view;
                if (view) _eye = view.transform.position;
                return _eye;
            }
        }

        /// <summary>The hearths and torches lit about here, looked up every few seconds.</summary>
        public static System.Collections.Generic.List<Light> Fires()
        {
            if (Mathf.Abs(Time.time - _firesAt) < 6) return _fires;
            _firesAt = Time.time;
            _fires.Clear();
            foreach (var fire in Object.FindObjectsByType<Wolf.World.Firelight>(FindObjectsInactive.Exclude))
                if (fire.Fires != null) _fires.AddRange(fire.Fires);
            return _fires;
        }

        public static void Heard(UlfrPose speaker)
        {
            At = Time.time;
            if (Now == speaker) return;
            Before = Now;
            Now = speaker;
        }
    }
}
