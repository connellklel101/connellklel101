using UnityEngine;
using Wolf.World;

namespace Wolf.Stealth
{
    /// <summary>
    /// A place to hide (tech 5.6): behind barrels, under a cart, a shadow pocket. Inside it a guard's sight finds
    /// nothing. Child stealth asks for a crouch; a hide-and-run safe pocket (<see cref="RequireCrouch"/> off) only
    /// asks that the boy is in it.
    /// </summary>
    [RequireComponent(typeof(ReachZone))]
    public sealed class HideSpot : MonoBehaviour
    {
        public bool RequireCrouch = true;
        ReachZone _zone;

        public bool Hides(Vector3 feet, bool crouched)
        {
            if (_zone == null) _zone = GetComponent<ReachZone>();
            return (crouched || !RequireCrouch) && _zone.Contains(feet + Vector3.up * 0.3f);
        }
    }
}
