using System;

namespace DigitalTwin.Core
{
    /// <summary>Immutable snapshot of the twin's simulated internal state at a point in time.</summary>
    [Serializable]
    public struct TwinState
    {
        public float TimeSeconds;
        public float Arousal;
        public float EngagementLevel;
        public BehavioralState PredictedBehavior;
        public EmotionLabel Emotion;
        public SensoryDomain? LastStimulusDomain;

        /// <summary>What the child was last observed looking at.</summary>
        public GazeTarget LastGazeTarget;

        /// <summary>Rolling proportion of gaze samples that landed on a face (NPC or cashier),
        /// a common proxy for eye-contact engagement/avoidance.</summary>
        public float EyeContactRatio;

        public override string ToString()
        {
            return $"t={TimeSeconds:F1}s arousal={Arousal:F2} engagement={EngagementLevel:F2} " +
                   $"state={PredictedBehavior} emotion={Emotion} gaze={LastGazeTarget} eyeContact={EyeContactRatio:F2}";
        }
    }
}
