using System;
using System.Collections;
using UnityEngine;

namespace Wolf.Tests
{
    /// <summary>Frame helpers for the PlayMode tests (Time.captureDeltaTime fixes each frame at 1/60 s).</summary>
    public static class PlayWait
    {
        public const float Frame = 1f / 60f;

        /// <summary>Yields frames until <paramref name="done"/> or <paramref name="frames"/> have passed.</summary>
        public static IEnumerator Until(Func<bool> done, int frames)
        {
            for (int i = 0; i < frames && !done(); i++) yield return null;
        }

        public static IEnumerator Frames(int frames)
        {
            for (int i = 0; i < frames; i++) yield return null;
        }

        public static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
