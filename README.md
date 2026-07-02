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
    EmotionLabel.cs          enum: Withdrawn, Calm, Curious, Excited, Anxious, Overwhelmed
    GazeTarget.cs            enum: None, Shelf, Product, NPC, CashierFace, Exit, Floor
    ASDProfileData.cs        per-child calibration (sensitivities, thresholds, recovery rate)
    StimulusEvent.cs         a single sensory/social event (domain, intensity, label)
    TwinState.cs             output snapshot (arousal, engagement, behavior, emotion, gaze)
    DigitalTwinSimulator.cs  the simulation: accumulates arousal, decays it, classifies state

  Runtime/   DigitalTwin.Runtime.asmdef — Unity/VR integration layer
    ASDProfile.cs               ScriptableObject wrapper for authoring profiles in the Inspector
    DigitalTwinComponent.cs     MonoBehaviour that owns a simulator instance, ticks it, exposes UnityEvents
    StimulusTriggerBase.cs      base class for proximity-trigger scene objects (once on entry, or
                                 repeating via repeatInterval for sustained exposure e.g. a queue)
    VisualStimulusTrigger.cs    e.g. flashing lights
    AuditoryStimulusTrigger.cs  e.g. speakers/alarms
    SocialProximityTrigger.cs   e.g. NPC crowds
    PeriodicStimulusEmitter.cs  ambient, non-proximity stimuli on a randomized interval
                                 (PA announcements, flickering lights - store-wide, not player-triggered)
    GazeTracker.cs               samples gaze each interval (default: head-forward raycast proxy;
                                 override TryGetGazeRay for real eye-tracking hardware) and feeds
                                 the result to the twin's rolling eye-contact ratio
    GazeTargetMarker.cs          tag scene colliders with what they represent (NPC face, shelf, exit...)
    TwinStateLogger.cs          writes a CSV timeline per session (for clinician review)
    TwinStateHUD.cs             Canvas-based arousal/engagement readout for an observer monitor
    TwinDebugOverlay.cs          zero-setup OnGUI readout (arousal/engagement/behavior/emotion/gaze)

  unity/Assets/Editor/DigitalTwin.Editor.asmdef — editor-only tooling
    BuildSupermarketScene.cs    Tools > Digital Twin > Build Supermarket Scene: procedurally
                                 generates a placeholder ("blockout") supermarket scenario wired
                                 end-to-end to the twin (see below)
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

`EmotionLabel` is a separate, complementary read on the same state: `BehavioralState`
is a regulatory/safety classification driven by arousal alone (used to decide "is this
child at risk of shutdown"), while `EmotionLabel` places the state on a simplified
arousal/engagement plane (a stripped-down circumplex model) to distinguish, say, a
high-engagement Alert state (`Excited`) from a low-engagement one (`Withdrawn`) — two
very different affective reads that `BehavioralState` alone can't tell apart.

Gaze is tracked as a separate, non-arousal-affecting observation channel:
`RecordGazeObservation(GazeTarget)` updates a rolling `EyeContactRatio` (exponential
moving average of samples landing on a face — NPC or cashier) without itself changing
arousal, so the simulated internal state and the observed eye-contact behavior stay
independently inspectable in `TwinState`.

## The supermarket scenario

`Tools > Digital Twin > Build Supermarket Scene` (in the Unity Editor menu, after
opening the project) generates `Assets/Scenes/Supermarket.unity`: a placeholder-quality
blockout — primitives, not real supermarket assets — wired end-to-end to the twin:

- **Three aisles**: a narrow auditory-focused aisle (near a "speaker"), a crowded
  aisle with NPC shoppers and a `SocialProximityTrigger` that re-fires every 4s while
  the player stays inside (sustained exposure, not just a single startle), and a
  visually busy promo-display aisle.
- **Ambient store-wide stressors** (`PeriodicStimulusEmitter`, not tied to player
  position): a PA announcement every 15-30s and a flickering fluorescent light every
  6-12s.
- **A checkout queue**: scanner beeping and queue crowding both re-fire on an
  interval while waiting, plus a cashier capsule tagged `GazeTarget.CashierFace` —
  the classic face-to-face eye-contact demand of a checkout interaction.
- **Gaze targets everywhere**: shelves, NPCs, the cashier, the floor, and an exit
  door are all tagged with `GazeTargetMarker` so `GazeTracker`'s raycast (ignoring
  the invisible stimulus-trigger volumes) can classify what the child is looking at.
- **The player**: a placeholder capsule (swap for a real XR Origin rig when testing
  on headset) with `DigitalTwinComponent`, `GazeTracker`, `TwinStateLogger`, and
  `TwinDebugOverlay` already attached, plus an auto-created sample profile
  (auditory-hypersensitive) if none exists yet.

Press Play in the Editor and move the placeholder player through the aisles and
queue to see arousal/emotion/gaze update live in the on-screen debug overlay, and
check `Application.persistentDataPath/DigitalTwinSessions/` afterward for the CSV log.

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
3. Fastest path: `Tools > Digital Twin > Build Supermarket Scene` generates a
   ready-to-play scenario (see below) with everything wired up, including an
   auto-created sample profile. Press Play and walk the placeholder player through it.
4. To build your own scene from scratch instead: create a profile
   (`Assets/ScriptableObjects/SampleProfiles` → right-click →
   `Create > Digital Twin > ASD Profile`, see the README in that folder), add an XR
   Origin (from XR Interaction Toolkit samples) or a placeholder capsule tagged
   `Player`, a `DigitalTwinComponent` (assign your profile), optionally a
   `GazeTracker` + `GazeTargetMarker`s on things you want to be gaze-detectable, and
   trigger volumes (`AuditoryStimulusTrigger`, `VisualStimulusTrigger`,
   `SocialProximityTrigger`, `PeriodicStimulusEmitter`) around the scene. Add
   `TwinStateLogger` and `TwinDebugOverlay` (or `TwinStateHUD` with a Canvas) to
   observe the twin's state.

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
- Gaze/eye-contact data is especially sensitive for this population: eye-contact
  patterns are a diagnostic marker, so `EyeContactRatio` logs should be treated with
  at least the same care as clinical assessment data, not casual analytics.

## Roadmap / next steps

- [ ] Real eye-tracking hardware (OpenXR Eye Gaze Interaction on Quest Pro / Vive Pro
      Eye) — currently `GazeTracker` simulates gaze via a head-forward raycast, which
      works everywhere but isn't a true eye-contact-avoidance signal; the extension
      point (`TryGetGazeRay`) is already there, this couldn't be verified on real
      hardware in this sandbox.
- [ ] Real facial-expression/emotion detection (headset camera + ML) as a correction
      signal for `EmotionLabel`, which is currently derived purely from the simulated
      arousal/engagement plane, not measured affect.
- [ ] Broader sensor fusion (heart rate, EDA) to calibrate/correct simulated arousal
      against measured physiological signals instead of scripted triggers alone.
- [ ] Calibration UI for clinicians to build an `ASDProfile` from an intake session
      rather than hand-editing Inspector fields.
- [ ] A companion dashboard (outside the headset) for a therapist to watch
      `TwinStateHUD` live and intervene.
- [ ] Replace real supermarket-asset primitives (currently cubes/capsules from
      `BuildSupermarketScene`) with an actual asset pack for visual fidelity.
- [ ] Replace the heuristic arousal model with one fit to real longitudinal data,
      once available and ethically sourced.
