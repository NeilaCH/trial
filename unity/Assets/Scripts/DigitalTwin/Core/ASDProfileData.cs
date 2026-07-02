using System;
using System.Collections.Generic;

namespace DigitalTwin.Core
{
    /// <summary>
    /// Calibration parameters for one child's digital twin. Populated from intake
    /// questionnaires / clinician observation, not inferred automatically.
    /// </summary>
    [Serializable]
    public class ASDProfileData
    {
        public string ChildId = Guid.NewGuid().ToString();
        public string DisplayName = "Unnamed Profile";

        /// <summary>Per-domain multiplier applied to incoming stimulus intensity.
        /// 1.0 = typical response, &gt;1 = hyper-sensitive, &lt;1 = hypo-sensitive.</summary>
        public Dictionary<SensoryDomain, float> SensitivityWeights = new Dictionary<SensoryDomain, float>
        {
            { SensoryDomain.Visual, 1f },
            { SensoryDomain.Auditory, 1f },
            { SensoryDomain.Tactile, 1f },
            { SensoryDomain.Vestibular, 1f },
            { SensoryDomain.Social, 1f },
            { SensoryDomain.Olfactory, 1f },
        };

        /// <summary>Resting arousal level the twin decays toward over time, in [0,1].</summary>
        public float BaselineArousal = 0.2f;

        /// <summary>Fraction of the gap to baseline recovered per second (exponential decay rate).</summary>
        public float RecoveryRate = 0.15f;

        /// <summary>Scales how strongly a unit-intensity stimulus raises arousal.</summary>
        public float StimulusGain = 0.5f;

        /// <summary>Arousal at/above this is classified Overloaded.</summary>
        public float OverloadThreshold = 0.7f;

        /// <summary>Arousal at/above this is classified Shutdown (highest severity).</summary>
        public float ShutdownThreshold = 0.9f;

        /// <summary>How much a single application of a coping strategy reduces arousal.</summary>
        public float CopingReliefAmount = 0.25f;

        /// <summary>Arousal within [Baseline, Baseline+AlertMargin) is classified Regulated.</summary>
        public float AlertMargin = 0.1f;

        /// <summary>Arousal within [Baseline+AlertMargin, Baseline+AnxiousMargin) is classified Alert,
        /// and [Baseline+AnxiousMargin, OverloadThreshold) is classified Anxious.</summary>
        public float AnxiousMargin = 0.25f;

        /// <summary>Arousal level at which engagement peaks (inverted-U / Yerkes-Dodson curve:
        /// too little arousal under-engages, too much overwhelms).</summary>
        public float OptimalEngagementArousal = 0.35f;

        /// <summary>How quickly engagement falls off as arousal moves away from the optimum.</summary>
        public float EngagementFalloff = 0.5f;

        /// <summary>Smoothing factor (0-1) for the rolling eye-contact ratio; higher reacts faster
        /// to new gaze samples, lower is steadier against momentary glances.</summary>
        public float GazeSmoothing = 0.15f;

        public List<string> KnownTriggers = new List<string>();
        public List<string> PreferredCopingStrategies = new List<string>();

        public float GetSensitivity(SensoryDomain domain)
        {
            return SensitivityWeights.TryGetValue(domain, out var w) ? w : 1f;
        }
    }
}
