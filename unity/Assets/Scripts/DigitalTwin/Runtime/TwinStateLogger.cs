using System;
using System.IO;
using System.Text;
using DigitalTwin.Core;
using UnityEngine;

namespace DigitalTwin.Runtime
{
    /// <summary>
    /// Records the twin's state timeline to a CSV file for post-session review by a
    /// clinician/researcher, or for later use in re-calibrating the profile. Subscribe this
    /// to a DigitalTwinComponent's onStateUpdated event in the inspector, or it will
    /// auto-wire to a sibling DigitalTwinComponent on Awake.
    /// </summary>
    [RequireComponent(typeof(DigitalTwinComponent))]
    public class TwinStateLogger : MonoBehaviour
    {
        [Tooltip("Minimum seconds between rows written, to avoid one row per frame.")]
        [SerializeField] private float minSecondsBetweenRows = 0.5f;

        private DigitalTwinComponent _twin;
        private StreamWriter _writer;
        private float _lastLoggedTime = float.NegativeInfinity;
        private string _filePath;

        private void Awake()
        {
            _twin = GetComponent<DigitalTwinComponent>();

            string sessionStamp = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");
            string dir = Path.Combine(Application.persistentDataPath, "DigitalTwinSessions");
            Directory.CreateDirectory(dir);
            _filePath = Path.Combine(dir, $"session_{sessionStamp}.csv");

            _writer = new StreamWriter(_filePath, append: false, Encoding.UTF8);
            _writer.WriteLine("time_seconds,arousal,engagement,behavior,last_stimulus_domain");
        }

        private void OnEnable()
        {
            _twin.onStateUpdated.AddListener(LogState);
        }

        private void OnDisable()
        {
            _twin.onStateUpdated.RemoveListener(LogState);
            _writer?.Flush();
        }

        private void LogState(TwinState state)
        {
            if (state.TimeSeconds - _lastLoggedTime < minSecondsBetweenRows) return;
            _lastLoggedTime = state.TimeSeconds;

            string domain = state.LastStimulusDomain.HasValue ? state.LastStimulusDomain.Value.ToString() : "";
            _writer.WriteLine($"{state.TimeSeconds:F2},{state.Arousal:F3},{state.EngagementLevel:F3},{state.PredictedBehavior},{domain}");
        }

        private void OnDestroy()
        {
            _writer?.Flush();
            _writer?.Dispose();
        }

        private void OnApplicationQuit()
        {
            _writer?.Flush();
        }
    }
}
