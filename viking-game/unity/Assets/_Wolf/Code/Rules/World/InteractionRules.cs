namespace Wolf.World
{
    /// <summary>
    /// Which thing the player is about to use (tech 5.12): the best interactable inside a cone in front of them,
    /// scored by nearness and facing. Plain numbers, so the choice is tested without a scene.
    /// </summary>
    public static class InteractionRules
    {
        /// <summary>The cone's half-angle as a dot product (about 70 degrees either side of straight ahead).</summary>
        public const float ConeDot = 0.34f;

        /// <summary>Score for a thing <paramref name="distance"/> away, <paramref name="facingDot"/> being the dot of the
        /// player's forward and the flat direction to it; -1 when it is out of reach or outside the cone.
        /// A thing within half a metre counts whichever way the player faces.</summary>
        public static float Score(float distance, float facingDot, float reach)
        {
            if (reach <= 0f || distance > reach) return -1f;
            if (distance > 0.5f && facingDot < ConeDot) return -1f;
            float near = 1f - distance / reach;
            float facing = distance <= 0.5f ? 1f : (facingDot - ConeDot) / (1f - ConeDot);
            return near * facing;
        }

        /// <summary>The index of the best score that is not negative, or -1.</summary>
        public static int Pick(float[] scores, int count)
        {
            int best = -1;
            for (int i = 0; i < count; i++)
                if (scores[i] >= 0f && (best < 0 || scores[i] > scores[best])) best = i;
            return best;
        }
    }
}
