using DigitalTwin.Core;
using UnityEngine;

namespace DigitalTwin.Runtime
{
    /// <summary>
    /// Samples where the child is looking and feeds it to a DigitalTwinComponent.
    /// The default implementation simulates gaze with the VR camera's forward ray
    /// (head-forward proxy), which works on any headset with no special hardware.
    /// To use real eye tracking (e.g. OpenXR Eye Gaze Interaction on Quest Pro / Vive
    /// Pro Eye), subclass this and override <see cref="TryGetGazeRay"/> to source the
    /// ray from the eye-tracking device instead - nothing else in the twin needs to change.
    /// </summary>
    public class GazeTracker : MonoBehaviour
    {
        [SerializeField] private DigitalTwinComponent twin;
        [SerializeField] private Transform gazeOrigin;
        [SerializeField] private float maxDistance = 20f;
        [SerializeField] private LayerMask raycastMask = ~0;
        [Tooltip("Seconds between gaze samples. Lower is more responsive but noisier/more expensive.")]
        [SerializeField] private float sampleInterval = 0.2f;

        private float _timeSinceLastSample;

        /// <summary>Assigns this tracker's wiring programmatically (e.g. from a scene-building script).</summary>
        public void Configure(DigitalTwinComponent twinComponent, Transform origin)
        {
            twin = twinComponent;
            gazeOrigin = origin;
        }

        private void Awake()
        {
            if (gazeOrigin == null && Camera.main != null)
            {
                gazeOrigin = Camera.main.transform;
            }
        }

        private void Update()
        {
            if (twin == null || gazeOrigin == null) return;

            _timeSinceLastSample += Time.deltaTime;
            if (_timeSinceLastSample < sampleInterval) return;
            _timeSinceLastSample = 0f;

            // Ignore triggers: stimulus trigger volumes (aisle/checkout boxes) often spatially
            // enclose the visible geometry (shelves, NPCs) we actually want the ray to resolve to.
            GazeTarget target = TryGetGazeRay(out Ray ray) &&
                Physics.Raycast(ray, out RaycastHit hit, maxDistance, raycastMask, QueryTriggerInteraction.Ignore)
                ? ResolveTarget(hit)
                : GazeTarget.None;

            twin.RecordGazeObservation(target);
        }

        /// <summary>Produces the ray to cast for this sample. Default: the gaze-origin transform's
        /// forward direction (head-forward proxy for gaze). Override for a real eye-tracking source.</summary>
        protected virtual bool TryGetGazeRay(out Ray ray)
        {
            ray = new Ray(gazeOrigin.position, gazeOrigin.forward);
            return true;
        }

        private static GazeTarget ResolveTarget(RaycastHit hit)
        {
            var marker = hit.collider.GetComponentInParent<GazeTargetMarker>();
            return marker != null ? marker.target : GazeTarget.None;
        }
    }
}
