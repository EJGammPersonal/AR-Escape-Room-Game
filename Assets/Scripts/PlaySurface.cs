using UnityEngine;

namespace PhysicsPlayground
{
    /// <summary>Marks a collider that objects can be carried across and put down on, like a detected plane.</summary>
    public sealed class PlaySurface : MonoBehaviour
    {
        [Tooltip("The Play Area can be placed on this surface.")]
        public bool floor;
    }
}
