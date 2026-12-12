using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace PhysicsPlayground
{
    /// <summary>
    /// Tints detected planes: floors and tables teal, walls violet. Hiding them only fades the tint;
    /// the plane's MeshCollider stays, so objects still land on and bounce off real surfaces.
    /// </summary>
    [RequireComponent(typeof(ARPlane))]
    public sealed class PlaneVisual : MonoBehaviour
    {
        public static readonly Color Horizontal = new Color(0.2f, 0.95f, 0.8f, 0.22f);
        public static readonly Color Vertical = new Color(0.75f, 0.5f, 1f, 0.22f);
        public static bool Visible = true;

        ARPlane plane;
        MeshRenderer meshRenderer;
        MaterialPropertyBlock block;
        PlaneAlignment shownAlignment = (PlaneAlignment)(-1);
        bool shownVisible;

        void Awake() { plane = GetComponent<ARPlane>(); meshRenderer = GetComponent<MeshRenderer>(); block = new MaterialPropertyBlock(); }

        void Update()
        {
            if (meshRenderer == null || (plane.alignment == shownAlignment && Visible == shownVisible)) return;
            shownAlignment = plane.alignment; shownVisible = Visible;
            var colour = shownAlignment == PlaneAlignment.Vertical ? Vertical : Horizontal;
            if (!Visible) colour.a = 0f;
            block.SetColor("_Color", colour);
            meshRenderer.SetPropertyBlock(block);
        }
    }
}
