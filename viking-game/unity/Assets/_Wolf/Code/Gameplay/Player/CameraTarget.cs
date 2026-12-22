using UnityEngine;

namespace Wolf.Player
{
    /// <summary>
    /// The camera rigs follow this proxy, not the player (tech 5.2): it copies the player's position plus shoulder
    /// height exactly and eases its yaw toward the player's at about 8 a second, so a 180 degree turn never snaps
    /// the camera.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public sealed class CameraTarget : MonoBehaviour
    {
        public Transform Player;
        public float ShoulderHeight = 1.55f;
        public float YawRate = 8f;

        TraversalController _walk;
        float _lower;
        void LateUpdate()
        {
            if (Player == null) return;
            if (!_walk) _walk=Player.GetComponent<TraversalController>();
            _lower=Mathf.MoveTowards(_lower,_walk && _walk.Crouched ? .34f : 0, Time.deltaTime*1.7f);
            transform.position = Player.position + Vector3.up * (ShoulderHeight-_lower);
            float yaw = Mathf.LerpAngle(transform.eulerAngles.y, Player.eulerAngles.y, 1f - Mathf.Exp(-YawRate * Time.deltaTime));
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        }

        public void Snap()
        {
            if (Player == null) return;
            transform.SetPositionAndRotation(Player.position + Vector3.up * ShoulderHeight, Quaternion.Euler(0f, Player.eulerAngles.y, 0f));
        }
    }
}
