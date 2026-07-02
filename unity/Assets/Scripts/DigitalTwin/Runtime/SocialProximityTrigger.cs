using DigitalTwin.Core;

namespace DigitalTwin.Runtime
{
    /// <summary>Attach to NPCs or crowd volumes to simulate the demand of a social interaction.</summary>
    public class SocialProximityTrigger : StimulusTriggerBase
    {
        protected override SensoryDomain Domain => SensoryDomain.Social;
    }
}
