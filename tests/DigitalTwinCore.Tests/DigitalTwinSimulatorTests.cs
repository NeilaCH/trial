using System.Collections.Generic;
using DigitalTwin.Core;
using Xunit;

namespace DigitalTwinCore.Tests
{
    public class DigitalTwinSimulatorTests
    {
        private static ASDProfileData MakeProfile(float auditorySensitivity = 1.8f)
        {
            var profile = new ASDProfileData
            {
                BaselineArousal = 0.2f,
                RecoveryRate = 0.15f,
                StimulusGain = 0.5f,
                OverloadThreshold = 0.7f,
                ShutdownThreshold = 0.9f,
                CopingReliefAmount = 0.25f,
            };
            profile.SensitivityWeights[SensoryDomain.Auditory] = auditorySensitivity;
            return profile;
        }

        [Fact]
        public void InitialState_MatchesBaselineAndIsRegulated()
        {
            var sim = new DigitalTwinSimulator(MakeProfile());

            Assert.Equal(0.2f, sim.CurrentState.Arousal, 3);
            Assert.Equal(BehavioralState.Regulated, sim.CurrentState.PredictedBehavior);
        }

        [Fact]
        public void ReceiveStimulus_ScalesByDomainSensitivity()
        {
            var sensitive = new DigitalTwinSimulator(MakeProfile(auditorySensitivity: 2.0f));
            var typical = new DigitalTwinSimulator(MakeProfile(auditorySensitivity: 1.0f));
            var stim = new StimulusEvent(SensoryDomain.Auditory, 0.4f, "loud noise");

            sensitive.ReceiveStimulus(stim);
            typical.ReceiveStimulus(stim);

            Assert.True(sensitive.CurrentState.Arousal > typical.CurrentState.Arousal);
        }

        [Fact]
        public void ReceiveStimulus_LoudNoise_PushesHypersensitiveChildToOverloaded()
        {
            var sim = new DigitalTwinSimulator(MakeProfile(auditorySensitivity: 1.8f));

            sim.ReceiveStimulus(new StimulusEvent(SensoryDomain.Auditory, 0.6f, "loud noise"));

            // baseline 0.2 + 0.6 * 1.8 * 0.5 = 0.74 -> Overloaded (>= 0.7)
            Assert.Equal(0.74f, sim.CurrentState.Arousal, 2);
            Assert.Equal(BehavioralState.Overloaded, sim.CurrentState.PredictedBehavior);
        }

        [Fact]
        public void Tick_DecaysArousalTowardBaselineOverTime()
        {
            var sim = new DigitalTwinSimulator(MakeProfile());
            sim.ReceiveStimulus(new StimulusEvent(SensoryDomain.Auditory, 0.6f, "loud noise"));
            float afterStimulus = sim.CurrentState.Arousal;

            for (int i = 0; i < 5; i++) sim.Tick(1f);

            Assert.True(sim.CurrentState.Arousal < afterStimulus);
            Assert.True(sim.CurrentState.Arousal > sim.Profile.BaselineArousal);
        }

        [Fact]
        public void Tick_LongEnough_ReturnsToRegulated()
        {
            var sim = new DigitalTwinSimulator(MakeProfile());
            sim.ReceiveStimulus(new StimulusEvent(SensoryDomain.Auditory, 0.6f, "loud noise"));

            for (int i = 0; i < 60; i++) sim.Tick(1f);

            Assert.Equal(sim.Profile.BaselineArousal, sim.CurrentState.Arousal, 2);
            Assert.Equal(BehavioralState.Regulated, sim.CurrentState.PredictedBehavior);
        }

        [Fact]
        public void StackedStimuli_ClampAtOne_AndReachShutdown()
        {
            var sim = new DigitalTwinSimulator(MakeProfile());

            for (int i = 0; i < 5; i++)
            {
                sim.ReceiveStimulus(new StimulusEvent(SensoryDomain.Social, 0.5f, "crowd"));
                sim.ReceiveStimulus(new StimulusEvent(SensoryDomain.Auditory, 0.4f, "chatter"));
            }

            Assert.Equal(1.0f, sim.CurrentState.Arousal, 3);
            Assert.Equal(BehavioralState.Shutdown, sim.CurrentState.PredictedBehavior);
        }

        [Fact]
        public void ApplyCopingStrategy_ReducesArousal_AndDoesNotGoBelowZero()
        {
            var sim = new DigitalTwinSimulator(MakeProfile());
            sim.ReceiveStimulus(new StimulusEvent(SensoryDomain.Auditory, 0.6f, "loud noise"));
            float before = sim.CurrentState.Arousal;

            sim.ApplyCopingStrategy();
            Assert.Equal(before - 0.25f, sim.CurrentState.Arousal, 2);

            for (int i = 0; i < 10; i++) sim.ApplyCopingStrategy();
            Assert.Equal(0f, sim.CurrentState.Arousal, 3);
        }

        [Fact]
        public void OnBehavioralStateChanged_FiresOnlyOnCategoryTransitions()
        {
            var sim = new DigitalTwinSimulator(MakeProfile());
            var transitions = new List<BehavioralState>();
            sim.OnBehavioralStateChanged += state => transitions.Add(state.PredictedBehavior);

            // Small nudge that stays within the same "Regulated" band should not fire.
            sim.ReceiveStimulus(new StimulusEvent(SensoryDomain.Auditory, 0.01f, "tick"));
            Assert.Empty(transitions);

            // Large stimulus crosses Alert -> Anxious -> Overloaded in one jump; only the
            // final resulting state is recorded since classification happens post-update.
            sim.ReceiveStimulus(new StimulusEvent(SensoryDomain.Auditory, 0.6f, "loud noise"));
            Assert.Single(transitions);
            Assert.Equal(BehavioralState.Overloaded, transitions[0]);
        }

        [Fact]
        public void EngagementLevel_PeaksNearOptimalArousal_AndDropsAtExtremes()
        {
            var profile = MakeProfile();
            profile.OptimalEngagementArousal = 0.35f;
            profile.EngagementFalloff = 0.5f;
            var sim = new DigitalTwinSimulator(profile);

            // Baseline (0.2) is fairly close to optimal (0.35) so engagement should be reasonably high.
            float engagementAtBaseline = sim.CurrentState.EngagementLevel;
            Assert.True(engagementAtBaseline > 0.5f);

            // Push arousal to shutdown territory; engagement should be lower than at baseline.
            sim.ReceiveStimulus(new StimulusEvent(SensoryDomain.Auditory, 1f, "extreme"));
            Assert.True(sim.CurrentState.EngagementLevel < engagementAtBaseline);
        }
    }
}
