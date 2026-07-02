using DigitalTwin.Core;
using UnityEngine;
using UnityEngine.UI;

namespace DigitalTwin.Runtime
{
    /// <summary>
    /// Minimal observer-facing HUD (intended for a therapist/researcher monitor, not the
    /// child's headset view) showing the twin's live arousal, engagement, and predicted
    /// behavioral state. Wire the Slider/Text references to a Canvas in the scene.
    /// </summary>
    [RequireComponent(typeof(DigitalTwinComponent))]
    public class TwinStateHUD : MonoBehaviour
    {
        [SerializeField] private Slider arousalSlider;
        [SerializeField] private Slider engagementSlider;
        [SerializeField] private Text behaviorLabel;

        private DigitalTwinComponent _twin;

        private void Awake()
        {
            _twin = GetComponent<DigitalTwinComponent>();
        }

        private void OnEnable()
        {
            _twin.onStateUpdated.AddListener(Refresh);
        }

        private void OnDisable()
        {
            _twin.onStateUpdated.RemoveListener(Refresh);
        }

        private void Refresh(TwinState state)
        {
            if (arousalSlider != null) arousalSlider.value = state.Arousal;
            if (engagementSlider != null) engagementSlider.value = state.EngagementLevel;
            if (behaviorLabel != null) behaviorLabel.text = state.PredictedBehavior.ToString();
        }
    }
}
