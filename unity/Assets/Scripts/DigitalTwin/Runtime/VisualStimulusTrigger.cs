using DigitalTwin.Core;

namespace DigitalTwin.Runtime
{
    /// <summary>Attach to flashing lights, bright screens, or visually busy scene elements.</summary>
    public class VisualStimulusTrigger : StimulusTriggerBase
    {
        protected override SensoryDomain Domain => SensoryDomain.Visual;
    }
}
