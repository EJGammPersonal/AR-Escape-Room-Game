using UnityEngine;
using UnityEngine.XR.ARFoundation;

namespace PhysicsPlayground
{
    /// <summary>
    /// Carries one Grabbable at a time. While carried it hovers over the surface under your finger and
    /// is pushed there by setting its velocity, so it still collides with everything it meets. Letting go
    /// slowly drops it; letting go while moving keeps that speed, which rolls or throws it.
    /// </summary>
    public sealed class GrabInteractor : MonoBehaviour
    {
        public Camera view;
        [Tooltip("Furthest object you can pick up, in metres.")]
        public float reach = 4f;
        [Tooltip("How quickly a carried object catches up with your finger.")]
        public float followGain = 14f;
        [Tooltip("Top speed of a carried object, in metres per second.")]
        public float carrySpeed = 6f;
        [Tooltip("Below this finger speed, in metres per second, letting go drops the object instead of rolling it.")]
        public float dropSpeed = 0.35f;
        [Tooltip("Ring drawn on the surface under a carried object, so you can judge where it will land.")]
        public Transform landingMarker;

        Grabbable held;
        ActivateScript activatePressed;
        Vector3 target, lastTarget, fingerVelocity, grabOffset, landing;
        float holdDistance;
        bool hasLanding;

        public Grabbable Held => held;
        /// <summary>Smoothed speed of your finger across the surface, in metres per second.</summary>
        public float FingerSpeed => fingerVelocity.magnitude;

        void Awake()
        {
            if (landingMarker != null) landingMarker.gameObject.SetActive(false);
        }

        /// <summary>Picks up the Grabbable under a screen point, if one is within reach.</summary>
        public bool TryGrab(Vector2 screenPoint)
        {
            if (held != null || view == null) return false;
            var ray = view.ScreenPointToRay(screenPoint);
            if (!Physics.Raycast(ray, out var hit, reach, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) return false;
            var grabbable = hit.collider.GetComponentInParent<Grabbable>();
            if (grabbable == null || grabbable.Body.isKinematic) return false;

            held = grabbable;
            holdDistance = hit.distance;
            held.BeginHold();
            grabOffset = Vector3.zero;
            // Keep the object where it is relative to the finger, so it does not jump on the first frame.
            Vector3 offset = Vector3.ProjectOnPlane(held.Body.position - TargetFor(screenPoint), Vector3.up);
            grabOffset = Vector3.ClampMagnitude(offset, 0.3f);
            target = lastTarget = TargetFor(screenPoint) + grabOffset;
            fingerVelocity = Vector3.zero;
            return true;
        }

        public bool TryActivateToggle(Vector2 screenPoint)
        {
            if (held!=true) return false;
            var ray = view.ScreenPointToRay(screenPoint);
            if (!Physics.Raycast(ray, out var hit, reach, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) return false;
            var activateable = hit.collider.GetComponentInParent<ActivateScript>();
            if (activateable == null) return false;

            if (Time.time < activateable.activateDelay) return false;
            activatePressed = activateable;
            holdDistance = hit.distance;
            Debug.Log("TryActivate called");
            //activatePressed.ActivateToggle();
            Debug.Log("Activate button clicked");
            grabOffset = Vector3.zero;
            // Keep the object where it is relative to the finger, so it does not jump on the first frame.
            Vector3 offset = Vector3.ProjectOnPlane(activatePressed.transform.position - TargetFor(screenPoint), Vector3.up);
            grabOffset = Vector3.ClampMagnitude(offset, 0.3f);
            target = lastTarget = TargetFor(screenPoint) + grabOffset;
            fingerVelocity = Vector3.zero;
            return true;
            
        }

        /// <summary>Moves the carry point to the surface under a screen point. Call every frame while the finger is down.</summary>
        public void Drag(Vector2 screenPoint)
        {
            if (held != null) target = TargetFor(screenPoint) + grabOffset;
        }

        /// <summary>Lets go. Returns true when the object was rolled or thrown rather than dropped.</summary>
        public bool Release()
        {
            if (held == null) return false;
            bool thrown = fingerVelocity.magnitude >= dropSpeed;
            held.EndHold(thrown ? Vector3.ClampMagnitude(fingerVelocity, held.maxThrowSpeed) : Vector3.zero);
            held = null;
            if (landingMarker != null) landingMarker.gameObject.SetActive(false);
            return thrown;
        }

        /// <summary>Drops whatever is held without throwing it, for example when the Play Area moves.</summary>
        public void Cancel()
        {
            if (held == null) return;
            fingerVelocity = Vector3.zero;
            Release();
        }

        void Update()
        {
            if (held == null) return;
            if (!held.isActiveAndEnabled) { Cancel(); return; }
            float dt = Mathf.Max(Time.deltaTime, 0.0001f);
            // Smooth over a few frames: a single frame of finger movement is too jittery to throw with.
            fingerVelocity = Vector3.Lerp(fingerVelocity, (target - lastTarget) / dt, 1f - Mathf.Exp(-20f * dt));
            lastTarget = target;

            if (landingMarker == null) return;
            landingMarker.gameObject.SetActive(hasLanding);
            if (!hasLanding) return;
            landingMarker.position = landing + Vector3.up * 0.004f;
            landingMarker.localScale = Vector3.one * Mathf.Max(0.08f, held.Radius * 2.4f);
        }

        void FixedUpdate()
        {
            if (held == null) return;
            var body = held.Body;
            Vector3 toTarget = target - body.position;
            // Climb before moving across, so a carried object rises over a table edge instead of pushing into its side.
            float climb = toTarget.y - 0.02f;
            if (climb > 0f)
            {
                var across = Vector3.ProjectOnPlane(toTarget, Vector3.up);
                toTarget -= across * Mathf.Clamp01(climb / 0.15f);
            }
            body.linearVelocity = Vector3.ClampMagnitude(toTarget * followGain, carrySpeed);
            body.angularVelocity = Vector3.zero;
            if (held.keepUpright) body.MoveRotation(Quaternion.Slerp(body.rotation, held.UprightRotation, 0.25f));
        }

        Vector3 TargetFor(Vector2 screenPoint)
        {
            var ray = view.ScreenPointToRay(screenPoint);
            var hits = Physics.RaycastAll(ray, reach + 2f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            foreach (var hit in hits)
            {
                if (hit.rigidbody == held.Body || !IsSurface(hit.collider)) continue;
                if (Vector3.Dot(hit.normal, Vector3.up) > 0.6f)
                {
                    hasLanding = true; landing = hit.point;
                    return hit.point + Vector3.up * (held.BottomOffset + held.liftHeight);
                }
                // A wall or the side of a table: hold the object just in front of it.
                hasLanding = false;
                return hit.point + hit.normal * (held.Radius + 0.02f);
            }
            // Nothing under the finger: hold it in the air at the distance it was picked up from.
            hasLanding = false;
            return ray.GetPoint(holdDistance);
        }

        /// <summary>Detected AR planes and the Play Area floor count as surfaces. Grabbables do not.</summary>
        public static bool IsSurface(Collider collider) =>
            collider.GetComponentInParent<ARPlane>() != null || collider.GetComponentInParent<PlaySurface>() != null;
    }
}
