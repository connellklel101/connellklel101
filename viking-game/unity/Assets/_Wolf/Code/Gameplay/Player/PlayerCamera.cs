using Unity.Cinemachine;
using UnityEngine;

namespace Wolf.Player
{
    /// <summary>
    /// Feeds look input into the exploration rig's orbit (tech 5.2) and recentres it behind the player after 3 s
    /// without look input. The orbit must bind in world space (BindingMode.WorldSpace), so its horizontal value is a
    /// world yaw. The lock-on rig takes over by priority while a target is held.
    /// </summary>
    public sealed class PlayerCamera : MonoBehaviour
    {
        public PlayerInputReader Input;
        public CinemachineOrbitalFollow Orbit;
        public CinemachineCamera Explore, LockOn;
        public CinemachineTargetGroup LockGroup;
        public Transform Player;
        public float RecenterAfter = 3f, RecenterRate = 3f;
        public bool InvertY;

        float _idle;
        Transform _lock;

        public void SetLockTarget(Transform target)
        {
            if (ReferenceEquals(_lock, target)) return; // not ==: a destroyed lock reads as null and must still be cleared
            if (LockGroup != null)
            {
                if (!ReferenceEquals(_lock, null)) LockGroup.RemoveMember(_lock);
                if (target != null) LockGroup.AddMember(target, 0.7f, 1f);
            }
            _lock = target;
            if (LockOn != null) LockOn.Priority.Value = target != null ? 20 : 0;
        }

        void LateUpdate()
        {
            if (Orbit == null || Input == null) return;
            Vector2 look = Input.LookDegrees;
            if (look.sqrMagnitude > 0.0001f)
            {
                _idle = 0f;
                Orbit.HorizontalAxis.Value += look.x;
                Orbit.VerticalAxis.Value = Mathf.Clamp(Orbit.VerticalAxis.Value + (InvertY ? look.y : -look.y), Orbit.VerticalAxis.Range.x, Orbit.VerticalAxis.Range.y);
                return;
            }
            _idle += Time.deltaTime;
            if (_idle < RecenterAfter || Player == null) return;
            float behind = Player.eulerAngles.y;
            Orbit.HorizontalAxis.Value = Mathf.LerpAngle(Orbit.HorizontalAxis.Value, behind, 1f - Mathf.Exp(-RecenterRate * Time.deltaTime));
        }
    }
}
