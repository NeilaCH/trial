using DigitalTwin.Core;
using UnityEngine;

namespace DigitalTwin.Runtime
{
    /// <summary>
    /// Zero-setup observer readout using OnGUI (no Canvas/UI wiring required) - shows the
    /// twin's live arousal, engagement, predicted behavior, emotion, and gaze target.
    /// For a proper in-scene monitor UI, use TwinStateHUD with a Canvas instead.
    /// </summary>
    [RequireComponent(typeof(DigitalTwinComponent))]
    public class TwinDebugOverlay : MonoBehaviour
    {
        private DigitalTwinComponent _twin;

        private void Awake()
        {
            _twin = GetComponent<DigitalTwinComponent>();
        }

        private void OnGUI()
        {
            TwinState state = _twin.CurrentState;
            GUI.Box(new Rect(10, 10, 320, 140), "Digital Twin");
            GUI.Label(new Rect(20, 35, 300, 20), $"Arousal: {state.Arousal:F2}");
            GUI.Label(new Rect(20, 55, 300, 20), $"Engagement: {state.EngagementLevel:F2}");
            GUI.Label(new Rect(20, 75, 300, 20), $"Behavior: {state.PredictedBehavior}");
            GUI.Label(new Rect(20, 95, 300, 20), $"Emotion: {state.Emotion}");
            GUI.Label(new Rect(20, 115, 300, 20), $"Gaze: {state.LastGazeTarget} (eye contact {state.EyeContactRatio:F2})");
        }
    }
}
