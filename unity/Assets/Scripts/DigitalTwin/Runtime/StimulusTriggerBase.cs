using DigitalTwin.Core;
using UnityEngine;

namespace DigitalTwin.Runtime
{
    /// <summary>
    /// Base class for scene objects that emit a stimulus to the digital twin when the
    /// VR player enters their trigger volume (e.g. a speaker, a flashing sign, a crowd of
    /// NPCs). Attach to a GameObject with a Collider set to "Is Trigger".
    ///
    /// By default fires once on entry (a startle-style event). Set <see cref="repeatInterval"/>
    /// above zero to also re-fire at that interval while the player stays inside - useful for
    /// sustained exposure like standing in a crowded, noisy checkout queue.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public abstract class StimulusTriggerBase : MonoBehaviour
    {
        [SerializeField] protected DigitalTwinComponent twin;
        [SerializeField, Range(0f, 1f)] protected float intensity = 0.5f;
        [SerializeField] protected string label;
        [SerializeField] protected string playerTag = "Player";

        [Tooltip("If > 0, re-fires this stimulus at this interval (seconds) while the player stays inside.")]
        [SerializeField] protected float repeatInterval = 0f;

        protected abstract SensoryDomain Domain { get; }

        private float _timeSinceLastFire;

        /// <summary>Assigns this trigger's wiring programmatically (e.g. from a scene-building script).</summary>
        public void Configure(DigitalTwinComponent twinComponent, float intensity, string label, float repeat = 0f)
        {
            twin = twinComponent;
            this.intensity = intensity;
            this.label = label;
            repeatInterval = repeat;
        }

        private void Reset()
        {
            var col = GetComponent<Collider>();
            if (col != null) col.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (twin == null || !other.CompareTag(playerTag)) return;

            _timeSinceLastFire = 0f;
            Fire();
        }

        private void OnTriggerStay(Collider other)
        {
            if (twin == null || repeatInterval <= 0f || !other.CompareTag(playerTag)) return;

            _timeSinceLastFire += Time.deltaTime;
            if (_timeSinceLastFire < repeatInterval) return;

            _timeSinceLastFire = 0f;
            Fire();
        }

        private void Fire()
        {
            twin.ReceiveStimulus(Domain, intensity, string.IsNullOrEmpty(label) ? name : label);
        }
    }
}
