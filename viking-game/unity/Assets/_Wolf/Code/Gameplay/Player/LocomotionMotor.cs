using UnityEngine;

namespace Wolf.Player
{
    /// <summary>
    /// The only code that calls CharacterController.Move (tech 5.1): gravity, ground snapping and slope limit.
    /// Callers give the wanted horizontal velocity; the motor adds the vertical part.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class LocomotionMotor : MonoBehaviour
    {
        public float Gravity = -20f;
        public float SnapDistance = 0.3f;

        CharacterController _cc;
        float _vertical;
        float _sinceGrounded;

        public bool Grounded { get; private set; }
        public float SinceGrounded => _sinceGrounded;
        public Vector3 Velocity { get; private set; }
        public CharacterController Body => _cc != null ? _cc : (_cc = GetComponent<CharacterController>());

        void Awake() => _cc = GetComponent<CharacterController>();

        public void Move(Vector3 horizontal, float dt)
        {
            if (dt <= 0f) return;
            if (Grounded && _vertical < 0f) _vertical = -2f; // keeps the capsule pressed onto slopes and steps
            else _vertical += Gravity * dt;

            Vector3 step = (horizontal + Vector3.up * _vertical) * dt;
            var flags = Body.Move(step);
            Grounded = (flags & CollisionFlags.Below) != 0;

            if (!Grounded && _vertical <= 0f && _sinceGrounded < 0.2f && SnapDown()) Grounded = true;
            _sinceGrounded = Grounded ? 0f : _sinceGrounded + dt;
            Velocity = new Vector3(horizontal.x, _vertical, horizontal.z);
        }

        /// <summary>Moves the body straight to a place (spawns, checkpoints, cutscene ends).</summary>
        public void Teleport(Vector3 position, Quaternion rotation)
        {
            Body.enabled = false;
            transform.SetPositionAndRotation(position, rotation);
            Body.enabled = true;
            _vertical = 0f;
            Velocity = Vector3.zero;
        }

        public void Resize(float height, float radius)
        {
            Body.height = height;
            Body.radius = radius;
            Body.center = new Vector3(0f, height / 2f, 0f);
        }

        bool SnapDown()
        {
            var c = Body;
            Vector3 bottom = transform.position + c.center - Vector3.up * (c.height / 2f - c.radius);
            if (!Physics.SphereCast(bottom + Vector3.up * 0.05f, c.radius * 0.95f, Vector3.down, out var hit, SnapDistance + 0.05f, ~0, QueryTriggerInteraction.Ignore))
                return false;
            if (Vector3.Angle(hit.normal, Vector3.up) > c.slopeLimit) return false;
            c.Move(Vector3.down * Mathf.Max(0f, hit.distance - 0.05f));
            return true;
        }
    }
}
