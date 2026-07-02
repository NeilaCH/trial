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
        public SensoryDomain? LastStimulusDomain;

        public override string ToString()
        {
            return $"t={TimeSeconds:F1}s arousal={Arousal:F2} engagement={EngagementLevel:F2} state={PredictedBehavior}";
        }
    }
}
