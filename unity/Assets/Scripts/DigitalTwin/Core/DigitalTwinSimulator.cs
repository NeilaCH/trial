using System;

namespace DigitalTwin.Core
{
    /// <summary>
    /// Runs the behavioral simulation for one child's digital twin: accumulates arousal
    /// from incoming stimuli (weighted by the child's sensory profile), decays it toward
    /// baseline over time, and classifies the resulting behavioral state. Has no
    /// dependency on UnityEngine so it can be unit tested and reused outside the editor.
    /// </summary>
    public class DigitalTwinSimulator
    {
        public ASDProfileData Profile { get; }
        public TwinState CurrentState { get; private set; }

        /// <summary>Raised every time the classified behavioral state changes (not every tick).</summary>
        public event Action<TwinState> OnBehavioralStateChanged;

        private float _elapsed;

        public DigitalTwinSimulator(ASDProfileData profile)
        {
            Profile = profile ?? throw new ArgumentNullException(nameof(profile));
            CurrentState = new TwinState
            {
                TimeSeconds = 0f,
                Arousal = profile.BaselineArousal,
                EngagementLevel = ComputeEngagement(profile.BaselineArousal),
                PredictedBehavior = Classify(profile.BaselineArousal),
                LastStimulusDomain = null,
            };
        }

        /// <summary>Advances the simulation by dt seconds, decaying arousal toward baseline.</summary>
        public void Tick(float dt)
        {
            if (dt <= 0f) return;

            _elapsed += dt;
            float decayFactor = Math.Min(1f, Profile.RecoveryRate * dt);
            float arousal = CurrentState.Arousal + (Profile.BaselineArousal - CurrentState.Arousal) * decayFactor;

            SetState(arousal, CurrentState.LastStimulusDomain);
        }

        /// <summary>Applies an incoming stimulus, raising arousal in proportion to the
        /// child's sensitivity to that sensory domain.</summary>
        public void ReceiveStimulus(StimulusEvent stimulus)
        {
            float weight = Profile.GetSensitivity(stimulus.Domain);
            float delta = stimulus.Intensity * weight * Profile.StimulusGain;
            float arousal = Clamp01(CurrentState.Arousal + delta);

            SetState(arousal, stimulus.Domain);
        }

        /// <summary>Applies a calming/coping strategy, reducing arousal by the profile's configured relief amount.</summary>
        public void ApplyCopingStrategy()
        {
            float arousal = Clamp01(CurrentState.Arousal - Profile.CopingReliefAmount);
            SetState(arousal, CurrentState.LastStimulusDomain);
        }

        private void SetState(float arousal, SensoryDomain? lastDomain)
        {
            arousal = Clamp01(arousal);
            var previousBehavior = CurrentState.PredictedBehavior;
            var behavior = Classify(arousal);

            CurrentState = new TwinState
            {
                TimeSeconds = _elapsed,
                Arousal = arousal,
                EngagementLevel = ComputeEngagement(arousal),
                PredictedBehavior = behavior,
                LastStimulusDomain = lastDomain,
            };

            if (behavior != previousBehavior)
            {
                OnBehavioralStateChanged?.Invoke(CurrentState);
            }
        }

        private BehavioralState Classify(float arousal)
        {
            if (arousal >= Profile.ShutdownThreshold) return BehavioralState.Shutdown;
            if (arousal >= Profile.OverloadThreshold) return BehavioralState.Overloaded;
            if (arousal >= Profile.BaselineArousal + Profile.AnxiousMargin) return BehavioralState.Anxious;
            if (arousal >= Profile.BaselineArousal + Profile.AlertMargin) return BehavioralState.Alert;
            return BehavioralState.Regulated;
        }

        private float ComputeEngagement(float arousal)
        {
            float distance = Math.Abs(arousal - Profile.OptimalEngagementArousal);
            float falloff = Math.Max(0.0001f, Profile.EngagementFalloff);
            return Clamp01(1f - distance / falloff);
        }

        private static float Clamp01(float v) => v < 0f ? 0f : (v > 1f ? 1f : v);
    }
}
