using DigitalTwin.Core;
using UnityEngine;

namespace DigitalTwin.Runtime
{
    /// <summary>
    /// Emits a stimulus on a randomized interval regardless of player position - for ambient,
    /// store-wide events like a PA announcement over the intercom or a flickering overhead
    /// light, as opposed to StimulusTriggerBase's proximity-based triggers.
    /// </summary>
    public class PeriodicStimulusEmitter : MonoBehaviour
    {
        [SerializeField] private DigitalTwinComponent twin;
        [SerializeField] private SensoryDomain domain = SensoryDomain.Auditory;
        [SerializeField, Range(0f, 1f)] private float intensity = 0.4f;
        [SerializeField] private string label = "PA announcement";
        [SerializeField] private float minInterval = 15f;
        [SerializeField] private float maxInterval = 30f;

        private float _nextFireTime;

        /// <summary>Assigns this emitter's wiring programmatically (e.g. from a scene-building script).</summary>
        public void Configure(DigitalTwinComponent twinComponent, SensoryDomain stimulusDomain, float stimulusIntensity,
            string stimulusLabel, float minSeconds, float maxSeconds)
        {
            twin = twinComponent;
            domain = stimulusDomain;
            intensity = stimulusIntensity;
            label = stimulusLabel;
            minInterval = minSeconds;
            maxInterval = maxSeconds;
        }

        private void OnEnable()
        {
            ScheduleNext();
        }

        private void Update()
        {
            if (twin == null) return;

            _nextFireTime -= Time.deltaTime;
            if (_nextFireTime > 0f) return;

            twin.ReceiveStimulus(domain, intensity, label);
            ScheduleNext();
        }

        private void ScheduleNext()
        {
            _nextFireTime = Random.Range(minInterval, maxInterval);
        }
    }
}
