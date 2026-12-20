using System;
using System.Numerics;
using Wolf.Combat;

namespace Wolf.Stealth
{
    public enum Alertness { Calm, Suspicious, Searching, Alert }

    /// <summary>How the player moves, as stealth hears and sees it.</summary>
    public enum StealthGait { Still, Crouch, Walk, Jog, Sprint }

    /// <summary>
    /// Stealth's numbers (tech 5.6; act1 3 and the pro_yard tuning). Plain numbers only, so the whole of detection is
    /// tested without a scene. Detection is 0-1 per guard: it fills while the guard sees the player
    /// (<see cref="Fill"/>) and fades when he doesn't (<see cref="Fade"/>); <see cref="Level"/> reads it.
    /// </summary>
    public static class StealthRules
    {
        public const float SuspiciousAt = 0.35f, SearchingAt = 0.7f, AlertAt = 1f;
        /// <summary>Detection a second for a fully visible player right in front of a guard.</summary>
        public const float BaseRate = 0.9f;
        /// <summary>Detection lost a second while the guard sees nothing.</summary>
        public const float Decay = 0.3f;
        /// <summary>A light level this bright is torchlight: night no longer halves the guard's sight.</summary>
        public const float LitAt = 0.5f;
        /// <summary>In the moon's shadow the night's light is scaled by this (tech 5.6).</summary>
        public const float ShadowScale = 0.35f;
        /// <summary>A noise a guard hears raises him to at least this (Suspicious: he turns to look).</summary>
        public const float HeardFloor = SuspiciousAt + 0.01f;
        /// <summary>Visibility below this can't be seen at all.</summary>
        public const float Unseen = 0.03f;
        /// <summary>Child stealth: after this many catches the route's lanterns dim (a silent assist).</summary>
        public const int CatchesBeforeDim = 3;
        public const float DimScale = 0.5f;
        /// <summary>The sight cone's whole angle (pro_yard: 70 degrees).</summary>
        public const float ConeDegrees = 70f;

        public static Alertness Level(float detection)
            => detection >= AlertAt ? Alertness.Alert
            : detection >= SearchingAt ? Alertness.Searching
            : detection >= SuspiciousAt ? Alertness.Suspicious
            : Alertness.Calm;

        /// <summary>Detection speed by difficulty (act1 2.5).</summary>
        public static float RateScale(Difficulty d)
            => d == Difficulty.Skald ? 0.6f : d == Difficulty.Berserker ? 1.25f : d == Difficulty.Valhalla ? 1.4f : 1f;

        /// <summary>A watchman's sight range: 12 m, 9 m on Skald.</summary>
        public static float SightRange(Difficulty d) => d == Difficulty.Skald ? 9f : 12f;

        /// <summary>How many watchmen walk the yard: 2, a third from Berserker up.</summary>
        public static int Watchmen(Difficulty d) => d >= Difficulty.Berserker ? 3 : 2;

        /// <summary>Valhalla shows no detection meter.</summary>
        public static bool ShowsMeter(Difficulty d) => d != Difficulty.Valhalla;

        /// <summary>At night a guard sees half as far, unless the player stands in torchlight.</summary>
        public static float EffectiveRange(float range, float light) => light >= LitAt ? range : range * 0.5f;

        /// <summary>The light on the player: the sky's (scaled down in shadow) or the strongest stealth light, whichever is more.</summary>
        public static float Light(float ambient, bool shadowed, float strongestLight)
            => Math.Max(ambient * (shadowed ? ShadowScale : 1f), strongestLight);

        /// <summary>How visible the player is, 0-1: the light, the stance and the pace. Hidden is 0.</summary>
        public static float Visibility(float light, StealthGait gait, bool hidden)
        {
            if (hidden) return 0f;
            float pace;
            switch (gait)
            {
                case StealthGait.Still: pace = 0.6f; break;
                case StealthGait.Crouch: pace = 0.5f; break;
                case StealthGait.Walk: pace = 0.85f; break;
                case StealthGait.Jog: pace = 1f; break;
                default: pace = 1.2f; break;
            }
            return Clamp01(light * pace);
        }

        /// <summary>Whether a point <paramref name="distance"/> away, <paramref name="angleDegrees"/> off the guard's
        /// facing, is in his cone of <paramref name="range"/> metres.</summary>
        public static bool InCone(float distance, float angleDegrees, float range)
            => distance <= range && Math.Abs(angleDegrees) <= ConeDegrees * 0.5f;

        /// <summary>Detection after <paramref name="dt"/> seconds of seeing the player: faster when visible and near.</summary>
        public static float Fill(float detection, float dt, float visibility, float distance, float range, float rateScale)
        {
            if (visibility < Unseen) return Fade(detection, dt);
            float near = 1f - 0.6f * Clamp01(range > 0f ? distance / range : 1f);
            return Math.Min(1f, detection + BaseRate * visibility * near * rateScale * dt);
        }

        public static float Fade(float detection, float dt) => Math.Max(0f, detection - Decay * dt);

        /// <summary>How far a step is heard, in metres (tech 5.6's noise table).</summary>
        public static float NoiseRadius(StealthGait gait, ArmourKind armour)
        {
            int col = armour == ArmourKind.Wool ? 0 : armour == ArmourKind.Gambeson ? 1 : 2;
            switch (gait)
            {
                case StealthGait.Crouch: return new[] { 0f, 0.5f, 2f }[col];
                case StealthGait.Walk: return new[] { 1f, 2f, 5f }[col];
                case StealthGait.Jog: return new[] { 4f, 5f, 9f }[col];
                case StealthGait.Sprint: return new[] { 8f, 9f, 14f }[col];
                default: return 0f;
            }
        }

        static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;
    }

    /// <summary>The Prologue's run back to the hall (act1 3, beat 7): raiders behind, safe pockets ahead.</summary>
    public static class HideAndRunRules
    {
        public const float SpawnBehindMin = 10f, SpawnBehindMax = 15f;
        /// <summary>A raider this close lays hands on the boy.</summary>
        public const float CatchDistance = 1.1f;
        /// <summary>Raiders further behind than this are put away (and can come again).</summary>
        public const float ForgetBehind = 30f;
        public const int MostRaiders = 6;
        /// <summary>Raiders sent each time the boy leaves a safe pocket (and at the start).</summary>
        public const int PerWave = 2;

        /// <summary>A raider's run: slower than the boy's jog (4 m/s), slower still on Skald.</summary>
        public static float RaiderSpeed(Difficulty d) => d == Difficulty.Skald ? 2.6f : d >= Difficulty.Berserker ? 3.5f : 3.1f;

        /// <summary>Falling beams on the way: 2, one more from Berserker up.</summary>
        public static int Beams(Difficulty d) => d >= Difficulty.Berserker ? 3 : 2;

        /// <summary>Where along the route (in metres from its start) a raider comes in, <paramref name="roll"/> 0-1.</summary>
        public static float SpawnAt(float progress, float roll)
            => Math.Max(0f, progress - (SpawnBehindMin + (SpawnBehindMax - SpawnBehindMin) * roll));
    }

    /// <summary>A route on the ground as a polyline of (x, z) points: how far along it a point is, and the point that far along.</summary>
    public static class RouteMath
    {
        public static float Length(Vector2[] route)
        {
            float l = 0f;
            for (int i = 1; i < route.Length; i++) l += Vector2.Distance(route[i - 1], route[i]);
            return l;
        }

        /// <summary>Metres along the route to the point on it nearest <paramref name="p"/>.</summary>
        public static float Progress(Vector2[] route, Vector2 p)
        {
            float best = float.MaxValue, at = 0f, walked = 0f;
            for (int i = 1; i < route.Length; i++)
            {
                Vector2 a = route[i - 1], ab = route[i] - a;
                float len = ab.Length();
                float t = len > 1e-5f ? Math.Clamp(Vector2.Dot(p - a, ab) / (len * len), 0f, 1f) : 0f;
                float d = Vector2.DistanceSquared(p, a + ab * t);
                if (d < best) { best = d; at = walked + len * t; }
                walked += len;
            }
            return at;
        }

        public static Vector2 PointAt(Vector2[] route, float metres)
        {
            if (route.Length == 0) return Vector2.Zero;
            for (int i = 1; i < route.Length; i++)
            {
                float len = Vector2.Distance(route[i - 1], route[i]);
                if (metres <= len) return Vector2.Lerp(route[i - 1], route[i], len > 1e-5f ? Math.Max(0f, metres) / len : 0f);
                metres -= len;
            }
            return route[route.Length - 1];
        }
    }
}
