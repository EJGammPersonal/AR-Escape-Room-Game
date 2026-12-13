using UnityEngine;

namespace PhysicsPlayground
{
    /// <summary>
    /// Add to any object under the Play Area that has a Rigidbody and a collider, and it can be
    /// carried, dropped on a surface, rolled and thrown. The Rigidbody settings decide how it behaves.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class Grabbable : MonoBehaviour
    {
        [Tooltip("Height above the surface while carried, in metres. Let go slowly and it drops from here.")]
        public float liftHeight = 0.05f;
        [Tooltip("Turn back to the starting orientation while carried, so a pin can be stood up again.")]
        public bool keepUpright = true;
        [Tooltip("Fastest you can roll or throw it, in metres per second.")]
        public float maxThrowSpeed = 5f;

        /// <summary>Anything this far below the Play Area has fallen through the world and is put back.</summary>
        public const float FallLimit = 3f;

        Rigidbody body;
        Vector3 startPosition;
        Quaternion startRotation;
        bool startGravity, startKinematic;
        CollisionDetectionMode collisionMode;
        int stepsUntilRelease;

        public Rigidbody Body => body;
        public bool IsHeld { get; private set; }
        /// <summary>Distance from the pivot down to the lowest point of the colliders, when upright.</summary>
        public float BottomOffset { get; private set; }
        /// <summary>Largest horizontal half-size of the colliders, used to keep it off walls.</summary>
        public float Radius { get; private set; }

        void Awake()
        {
            body = GetComponent<Rigidbody>();
            startPosition = transform.localPosition;
            startRotation = transform.localRotation;
            startGravity = body.useGravity;
            startKinematic = body.isKinematic;
            Measure();
            if (GetComponentInChildren<Collider>() == null)
                Debug.LogWarning(name + " needs a collider before it can be picked up or land on anything.", this);
            if (startKinematic)
                Debug.LogWarning(name + " has Is Kinematic ticked, so physics will not move it.", this);
        }

        /// <summary>The orientation it started in, relative to the Play Area.</summary>
        public Quaternion UprightRotation => transform.parent != null ? transform.parent.rotation * startRotation : startRotation;

        public void BeginHold()
        {
            Debug.Log("BeginHold called");
            IsHeld = true;
            if (!keepUpright) Measure();
            body.useGravity = false;
            body.WakeUp();
           
        }

        public void EndHold(Vector3 velocity)
        {
            IsHeld = false;
            body.useGravity = startGravity;
            body.linearVelocity = velocity;
            body.angularVelocity = Vector3.zero;
    
        }

        /// <summary>Puts the object back where it was placed in the editor, at rest.</summary>
        public void ResetToStart()
        {
            // A manager may call this before an inactive object's Awake has initialized its Rigidbody.
            if (!gameObject.activeInHierarchy || body == null) return;

            IsHeld = false;
            body.useGravity = startGravity;
            if (!startKinematic && stepsUntilRelease == 0)
            {
                // Held still for one physics step while everything jumps back, so nothing collides on the way
                // and no pin is knocked by another one being put back. Kinematic bodies can't use Continuous Dynamic.
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
                collisionMode = body.collisionDetectionMode;
                body.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
                body.isKinematic = true;
            }
            if (!startKinematic) stepsUntilRelease = 2;
            transform.SetLocalPositionAndRotation(startPosition, startRotation);
            body.position = transform.position;
            body.rotation = transform.rotation;
        }
        void FixedUpdate()
        {
            if (stepsUntilRelease > 0 && --stepsUntilRelease == 0)
            {
                body.isKinematic = false;
                body.collisionDetectionMode = collisionMode;
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }
            float floor = transform.parent != null ? transform.parent.position.y : 0f;
            if (body.position.y < floor - FallLimit) ResetToStart();
        }

        void Measure()
        {
            // Collider bounds lag behind transform changes until physics next syncs them.
            Physics.SyncTransforms();
            bool found = false;
            var bounds = new Bounds(transform.position, Vector3.zero);
            foreach (var part in GetComponentsInChildren<Collider>())
            {
                if (part.isTrigger) continue;
                if (found) bounds.Encapsulate(part.bounds); else bounds = part.bounds;
                found = true;
            }
            if (!found)
            {
                var visual = GetComponentInChildren<Renderer>();
                if (visual != null) bounds = visual.bounds;
            }
            BottomOffset = Mathf.Max(0f, transform.position.y - bounds.min.y);
            Radius = Mathf.Max(bounds.extents.x, bounds.extents.z, 0.02f);
        }
    }
}
