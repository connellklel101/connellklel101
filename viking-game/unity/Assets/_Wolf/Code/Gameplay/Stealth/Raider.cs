using UnityEngine;

namespace Wolf.Stealth
{
    /// <summary>
    /// A raider in the hide-and-run (act1 3, beat 7): a dark shape that cannot be fought. The <see cref="HideAndRun"/>
    /// sends it in behind the boy and tells it where to run; it only runs there.
    /// </summary>
    public sealed class Raider : MonoBehaviour
    {
        public float Speed = 3.1f, TurnSpeed = 360f;
        public Vector3 Target { get; set; }
        /// <summary>Seconds since it last had the boy in view (the director puts it away after a while).</summary>
        public float Lost { get; set; }

        public void Come(Vector3 at, Vector3 target, float speed)
        {
            transform.position = at;
            Target = target;
            Speed = speed;
            Lost = 0f;
            gameObject.SetActive(true);
        }

        void Update()
        {
            Vector3 d = Target - transform.position;
            d.y = 0f;
            if (d.sqrMagnitude < 0.01f) return;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(d), TurnSpeed * Time.deltaTime);
            transform.position += d.normalized * Mathf.Min(d.magnitude, Speed * Time.deltaTime);
        }
    }
}
