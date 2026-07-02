namespace DigitalTwin.Core
{
    /// <summary>Affective label derived from the arousal/engagement plane (a simplified
    /// circumplex model), distinct from BehavioralState which is a regulatory/safety
    /// classification based on arousal alone.</summary>
    public enum EmotionLabel
    {
        Withdrawn,
        Calm,
        Curious,
        Excited,
        Anxious,
        Overwhelmed
    }
}
