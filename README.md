# Digital Twin for ASD Children in VR — Prototype

Early-stage prototype of a **behavioral digital twin**: a per-child simulation model
that predicts sensory/arousal responses to stimuli (sound, light, social demand, etc.)
so that a VR environment can personalize pacing, trigger calming interventions, and
give clinicians/researchers a data trail — instead of the VR scene itself being
the "twin."

## Architecture

```
unity/Assets/Scripts/DigitalTwin/
  Core/      DigitalTwin.Core.asmdef   — pure C#, no UnityEngine dependency
    SensoryDomain.cs         enum: Visual, Auditory, Tactile, Vestibular, Social, Olfactory
    BehavioralState.cs       enum: Regulated, Alert, Anxious, Overloaded, Shutdown
    ASDProfileData.cs        per-child calibration (sensitivities, thresholds, recovery rate)
    StimulusEvent.cs         a single sensory/social event (domain, intensity, label)
    TwinState.cs             output snapshot (arousal, engagement, predicted behavior)
    DigitalTwinSimulator.cs  the simulation: accumulates arousal, decays it, classifies state

  Runtime/   DigitalTwin.Runtime.asmdef — Unity/VR integration layer
    ASDProfile.cs               ScriptableObject wrapper for authoring profiles in the Inspector
    DigitalTwinComponent.cs     MonoBehaviour that owns a simulator instance, ticks it, exposes UnityEvents
    StimulusTriggerBase.cs      base class for scene objects (attach to trigger colliders)
    VisualStimulusTrigger.cs    e.g. flashing lights
    AuditoryStimulusTrigger.cs  e.g. speakers/alarms
    SocialProximityTrigger.cs   e.g. NPC crowds
    TwinStateLogger.cs          writes a CSV timeline per session (for clinician review)
    TwinStateHUD.cs             live arousal/engagement readout for an observer-facing monitor
```

The **Core** layer has zero Unity dependencies on purpose, so the simulation logic is
portable and can be unit tested outside the Editor:

```
tests/DigitalTwinCore.Tests/
  DigitalTwinCore.Tests.csproj   compiles the *actual* Core/*.cs files directly (no duplication)
  DigitalTwinSimulatorTests.cs   decay, sensitization, threshold transitions, coping, engagement curve
```

### How the simulation works

Each child has an `ASDProfileData`: per-domain sensitivity weights, a baseline arousal
level, a recovery rate, and overload/shutdown thresholds. Each `StimulusEvent` raises
arousal by `intensity × domain_sensitivity × stimulus_gain`; every `Tick(dt)` decays
arousal back toward baseline. The resulting arousal is classified into a
`BehavioralState`, and `EngagementLevel` follows an inverted-U (Yerkes-Dodson-style)
curve around a configurable optimal arousal point — too little stimulation
under-engages, too much overwhelms.

This was sanity-checked against a scenario before implementation: a child with
auditory hypersensitivity (1.8×) hearing a loud noise crosses into `Overloaded`
immediately, stacking noise + a crowd pushes them to `Shutdown`, and arousal decays
back to `Regulated` over the following seconds once stimuli stop.

## Getting started

**Run the core logic tests** (requires the .NET 8 SDK, not installed in this sandbox —
verify locally before relying on this code):
```
cd tests/DigitalTwinCore.Tests
dotnet test
```

**Open the VR project:**
1. Open `unity/` in Unity Hub (tested against 2022.3 LTS; update
   `unity/ProjectSettings/ProjectVersion.txt` if you use a different version).
2. Let Unity restore packages from `Packages/manifest.json` (XR Interaction Toolkit,
   XR Management, Input System, TextMeshPro).
3. Create a sample profile: `Assets/ScriptableObjects/SampleProfiles` →
   right-click → `Create > Digital Twin > ASD Profile` (see the README in that folder).
4. Build a scene: add an XR Origin (from XR Interaction Toolkit samples), an empty
   GameObject with `DigitalTwinComponent` (assign your profile), and a few trigger
   volumes (`AuditoryStimulusTrigger`, `VisualStimulusTrigger`,
   `SocialProximityTrigger`) tagged so the player collider (`Player` tag by default)
   walking through them feeds stimuli to the twin. Optionally add `TwinStateLogger`
   and `TwinStateHUD` on the same object as `DigitalTwinComponent`.

## Ethical & clinical considerations (read before going further)

This is a research/engineering scaffold, **not a validated clinical tool**:

- The arousal model is a simple, hand-tuned heuristic — it has not been validated
  against real physiological or behavioral data. Do not use it to make real-time
  decisions about a real child without clinician oversight and proper validation.
- Any real deployment involving children, especially a clinical/disability population,
  needs informed consent/assent, IRB or equivalent ethics review, and compliance with
  applicable health-data regulations (e.g. HIPAA/COPPA in the US, GDPR in the EU).
- Session logs (`TwinStateLogger`) contain sensitive behavioral data about a child —
  treat storage, transmission, and retention accordingly (encryption at rest,
  access control, a defined retention/deletion policy).
- Avoid framing this as predicting or labeling a child's "true" internal state — it's
  a tool to support clinician judgment, not replace it.

## Roadmap / next steps

- [ ] Real sensor fusion (eye tracking, heart rate, EDA) to calibrate/correct the
      simulated arousal against measured signals instead of scripted triggers alone.
- [ ] Calibration UI for clinicians to build an `ASDProfile` from an intake session
      rather than hand-editing Inspector fields.
- [ ] A companion dashboard (outside the headset) for a therapist to watch
      `TwinStateHUD` live and intervene.
- [ ] Sample VR scene(s) demonstrating a social-skills or sensory-desensitization
      exercise wired up to the twin.
- [ ] Replace the heuristic arousal model with one fit to real longitudinal data,
      once available and ethically sourced.
