using DigitalTwin.Core;
using UnityEngine;

namespace DigitalTwin.Runtime
{
    /// <summary>
    /// Base class for scene objects that emit a stimulus to the digital twin when the
    /// VR player enters their trigger volume (e.g. a speaker, a flashing sign, a crowd of
    /// NPCs). Attach to a GameObject with a Collider set to "Is Trigger".
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public abstract class StimulusTriggerBase : MonoBehaviour
    {
        [SerializeField] protected DigitalTwinComponent twin;
        [SerializeField, Range(0f, 1f)] protected float intensity = 0.5f;
        [SerializeField] protected string label;
        [SerializeField] protected string playerTag = "Player";

        protected abstract SensoryDomain Domain { get; }

        private void Reset()
        {
            var col = GetComponent<Collider>();
            if (col != null) col.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (twin == null || !other.CompareTag(playerTag)) return;

            twin.ReceiveStimulus(Domain, intensity, string.IsNullOrEmpty(label) ? name : label);
        }
    }
}
