using UnityEngine;

namespace Wolf.World
{
    /// <summary>A box the player walks into to finish a reach beat. Checked by position, not physics, so a teleport
    /// or a bot's step counts the same as a walk.</summary>
    public sealed class ReachZone : MonoBehaviour
    {
        public Vector3 Size = new Vector3(3f, 3f, 3f);

        public bool Contains(Vector3 point)
        {
            Vector3 local = transform.InverseTransformPoint(point);
            return Mathf.Abs(local.x) <= Size.x * 0.5f && Mathf.Abs(local.y) <= Size.y * 0.5f && Mathf.Abs(local.z) <= Size.z * 0.5f;
        }

        void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.95f, 0.75f, 0.2f, 0.35f);
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawCube(Vector3.zero, Size);
        }
    }
}
