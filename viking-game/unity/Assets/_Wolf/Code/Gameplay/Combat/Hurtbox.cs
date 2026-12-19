using UnityEngine;

namespace Wolf.Combat
{
    /// <summary>A trigger capsule that takes blows for its <see cref="Combatant"/> in one zone (tech 5.3, sizes from the character, never the mesh).</summary>
    [RequireComponent(typeof(CapsuleCollider))]
    public sealed class Hurtbox : MonoBehaviour
    {
        public HitZone Zone;
        public Combatant Owner;

        void Awake()
        {
            GetComponent<CapsuleCollider>().isTrigger = true;
            if (Owner == null) Owner = GetComponentInParent<Combatant>();
        }

        /// <summary>Adds a hurtbox child: a vertical capsule centred <paramref name="centreY"/> above the owner's feet.</summary>
        public static Hurtbox Add(Combatant owner, HitZone zone, float centreY, float height, float radius)
        {
            var go = new GameObject("Hurtbox " + zone);
            go.layer = owner.gameObject.layer;
            go.transform.SetParent(owner.transform, false);
            go.transform.localPosition = new Vector3(0f, centreY, 0f);
            var c = go.AddComponent<CapsuleCollider>();
            c.isTrigger = true;
            c.radius = radius;
            c.height = Mathf.Max(height, radius * 2f);
            var h = go.AddComponent<Hurtbox>();
            h.Zone = zone;
            h.Owner = owner;
            return h;
        }
    }
}
