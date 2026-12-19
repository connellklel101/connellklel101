using UnityEngine;

namespace Wolf.Player
{
    /// <summary>Speeds and feel numbers (tech 5.1, act1 2.1). Every tuning number lives in an asset, never in code.</summary>
    [CreateAssetMenu(menuName = "Wolf/Locomotion Def", fileName = "LocomotionDef")]
    public sealed class LocomotionDef : ScriptableObject
    {
        [Header("Speeds (m/s)")]
        public float Walk = 1.5f;
        public float Jog = 3.5f;
        public float Sprint = 6f;
        public float Crouch = 1f;

        [Header("Sprint")]
        public float SprintSeconds = 8f;
        public float SprintRecovery = 4f;
        public bool SprintLimited = true;

        [Header("Feel")]
        [Tooltip("Seconds to reach jog from standing.")] public float AccelerateTime = 0.15f;
        [Tooltip("Seconds to stop from jog.")] public float DecelerateTime = 0.1f;
        [Tooltip("Degrees a second; turn-in-place under 0.2 s.")] public float TurnSpeed = 900f;
        [Tooltip("Stick tilt below this walks.")] public float WalkTilt = 0.5f;
        public float CoyoteTime = 0.1f;

        [Header("Body")]
        public float Gravity = -20f;
        public float Height = 1.8f, CrouchHeight = 1.2f, Radius = 0.35f;

        /// <summary>Child Aldric in the Prologue: walk 1.2, crouch 0.9, run 4.0, no sprint limit, cannot fight.</summary>
        public static LocomotionDef Child()
        {
            var d = CreateInstance<LocomotionDef>();
            d.Walk = 1.2f; d.Jog = 4f; d.Sprint = 4f; d.Crouch = 0.9f; d.SprintLimited = false;
            d.Height = 1.3f; d.CrouchHeight = 0.9f; d.Radius = 0.25f;
            return d;
        }
    }
}
