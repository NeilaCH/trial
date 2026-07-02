using DigitalTwin.Core;
using UnityEngine;

namespace DigitalTwin.Runtime
{
    /// <summary>Tag a collider with this to classify it as a gaze target (an NPC's face,
    /// a product shelf, the exit, etc). GazeTracker reads this off whatever it raycasts against.</summary>
    public class GazeTargetMarker : MonoBehaviour
    {
        public GazeTarget target = GazeTarget.None;
    }
}
