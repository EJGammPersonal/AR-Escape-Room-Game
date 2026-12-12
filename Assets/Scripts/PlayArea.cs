using UnityEngine;

namespace PhysicsPlayground
{
    /// <summary>
    /// Root of everything you place in the room. Its origin is the spot you tap on the floor and its
    /// +z axis points away from you. Children keep their local positions, so lay them out in metres.
    /// </summary>
    public sealed class PlayArea : MonoBehaviour
    {
        [TextArea(3, 8)]
        public string notes =
            "Add your ball and pin as children of this object.\n" +
            "Each needs a Rigidbody, a collider and a Grabbable component.\n" +
            "Ball start is at (0, 0, 0) and Pin spot is at (0, 0, 2.4). 1 unit = 1 metre.";
        [Tooltip("The spot the pins stand on. Used for the distance shown on screen.")]
        public Transform pinSpot;
        [Tooltip("Invisible floor that catches shadows. Its collider is a backup for patchy floor planes.")]
        public Renderer floorShadow;

        public Grabbable[] Objects => GetComponentsInChildren<Grabbable>(true);

        public void ResetObjects()
        {
            foreach (var grabbable in Objects) grabbable.ResetToStart();
            Physics.SyncTransforms();
        }
    }
}
