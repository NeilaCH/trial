using System;

namespace DigitalTwin.Core
{
    /// <summary>A single sensory/social event delivered to the twin, typically raised
    /// by a VR scene object (a loud sound, a crowd of NPCs, a flashing light, etc).</summary>
    [Serializable]
    public struct StimulusEvent
    {
        public SensoryDomain Domain;

        /// <summary>Raw intensity in [0,1], before the profile's sensitivity weighting is applied.</summary>
        public float Intensity;

        public string Label;

        public StimulusEvent(SensoryDomain domain, float intensity, string label = "")
        {
            Domain = domain;
            Intensity = intensity;
            Label = label;
        }
    }
}
