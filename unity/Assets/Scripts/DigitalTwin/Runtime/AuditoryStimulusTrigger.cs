using DigitalTwin.Core;

namespace DigitalTwin.Runtime
{
    /// <summary>Attach to speakers, alarms, or other sound-emitting scene elements.</summary>
    public class AuditoryStimulusTrigger : StimulusTriggerBase
    {
        protected override SensoryDomain Domain => SensoryDomain.Auditory;
    }
}
