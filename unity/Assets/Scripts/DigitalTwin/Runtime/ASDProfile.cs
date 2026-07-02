using System.Collections.Generic;
using DigitalTwin.Core;
using UnityEngine;

namespace DigitalTwin.Runtime
{
    /// <summary>
    /// Inspector-editable, asset-serializable wrapper around ASDProfileData so a child's
    /// calibration (from an intake questionnaire / clinician input) can be authored and
    /// reused as a Unity asset, then converted to the plain-C# core type the simulator uses.
    /// </summary>
    [CreateAssetMenu(fileName = "New ASD Profile", menuName = "Digital Twin/ASD Profile")]
    public class ASDProfile : ScriptableObject
    {
        public string childId;
        public string displayName = "Unnamed Profile";

        [Header("Sensory Sensitivity (1 = typical, >1 = hyper-sensitive, <1 = hypo-sensitive)")]
        public float visualSensitivity = 1f;
        public float auditorySensitivity = 1f;
        public float tactileSensitivity = 1f;
        public float vestibularSensitivity = 1f;
        public float socialSensitivity = 1f;
        public float olfactorySensitivity = 1f;

        [Header("Arousal Dynamics")]
        [Range(0f, 1f)] public float baselineArousal = 0.2f;
        public float recoveryRate = 0.15f;
        public float stimulusGain = 0.5f;
        [Range(0f, 1f)] public float overloadThreshold = 0.7f;
        [Range(0f, 1f)] public float shutdownThreshold = 0.9f;
        [Range(0f, 1f)] public float copingReliefAmount = 0.25f;
        public float alertMargin = 0.1f;
        public float anxiousMargin = 0.25f;

        [Header("Engagement")]
        [Range(0f, 1f)] public float optimalEngagementArousal = 0.35f;
        public float engagementFalloff = 0.5f;

        [Header("Gaze")]
        [Tooltip("Smoothing for the rolling eye-contact ratio; higher reacts faster to new gaze samples.")]
        [Range(0f, 1f)] public float gazeSmoothing = 0.15f;

        [Header("Clinical Notes")]
        public List<string> knownTriggers = new List<string>();
        public List<string> preferredCopingStrategies = new List<string>();

        /// <summary>Builds the plain-C# data object the simulator core consumes.</summary>
        public ASDProfileData ToData()
        {
            var data = new ASDProfileData
            {
                ChildId = string.IsNullOrEmpty(childId) ? System.Guid.NewGuid().ToString() : childId,
                DisplayName = displayName,
                BaselineArousal = baselineArousal,
                RecoveryRate = recoveryRate,
                StimulusGain = stimulusGain,
                OverloadThreshold = overloadThreshold,
                ShutdownThreshold = shutdownThreshold,
                CopingReliefAmount = copingReliefAmount,
                AlertMargin = alertMargin,
                AnxiousMargin = anxiousMargin,
                OptimalEngagementArousal = optimalEngagementArousal,
                EngagementFalloff = engagementFalloff,
                GazeSmoothing = gazeSmoothing,
                KnownTriggers = new List<string>(knownTriggers),
                PreferredCopingStrategies = new List<string>(preferredCopingStrategies),
            };

            data.SensitivityWeights[SensoryDomain.Visual] = visualSensitivity;
            data.SensitivityWeights[SensoryDomain.Auditory] = auditorySensitivity;
            data.SensitivityWeights[SensoryDomain.Tactile] = tactileSensitivity;
            data.SensitivityWeights[SensoryDomain.Vestibular] = vestibularSensitivity;
            data.SensitivityWeights[SensoryDomain.Social] = socialSensitivity;
            data.SensitivityWeights[SensoryDomain.Olfactory] = olfactorySensitivity;

            return data;
        }
    }
}
