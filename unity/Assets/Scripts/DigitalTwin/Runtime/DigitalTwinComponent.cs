using System;
using DigitalTwin.Core;
using UnityEngine;
using UnityEngine.Events;

namespace DigitalTwin.Runtime
{
    [Serializable]
    public class TwinStateUnityEvent : UnityEvent<TwinState> { }

    /// <summary>
    /// Drives a DigitalTwinSimulator for one child inside a VR scene: ticks it every frame
    /// and exposes hooks (UnityEvents) that scene content can use to react to the twin's
    /// predicted behavioral state (e.g. trigger a calming intervention on Overloaded).
    /// </summary>
    public class DigitalTwinComponent : MonoBehaviour
    {
        [SerializeField] private ASDProfile profile;

        [Tooltip("Fires on every simulation tick / stimulus with the latest state.")]
        public TwinStateUnityEvent onStateUpdated;

        [Tooltip("Fires only when the classified behavioral state category changes.")]
        public TwinStateUnityEvent onBehavioralStateChanged;

        private DigitalTwinSimulator _simulator;

        public TwinState CurrentState => _simulator.CurrentState;

        private void Awake()
        {
            if (profile == null)
            {
                Debug.LogError($"{nameof(DigitalTwinComponent)} on '{name}' has no ASDProfile assigned.", this);
                enabled = false;
                return;
            }

            _simulator = new DigitalTwinSimulator(profile.ToData());
            _simulator.OnBehavioralStateChanged += state => onBehavioralStateChanged?.Invoke(state);
        }

        private void Update()
        {
            _simulator.Tick(Time.deltaTime);
            onStateUpdated?.Invoke(_simulator.CurrentState);
        }

        /// <summary>Call from a stimulus trigger to feed a sensory/social event into the twin.</summary>
        public void ReceiveStimulus(SensoryDomain domain, float intensity, string label = "")
        {
            _simulator.ReceiveStimulus(new StimulusEvent(domain, intensity, label));
            onStateUpdated?.Invoke(_simulator.CurrentState);
        }

        /// <summary>Call when the child (or a therapist-controlled cue) applies a coping strategy.</summary>
        public void ApplyCopingStrategy()
        {
            _simulator.ApplyCopingStrategy();
            onStateUpdated?.Invoke(_simulator.CurrentState);
        }
    }
}
