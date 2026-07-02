# Sample Profiles

Unity `.asset` files embed a GUID reference to their script, which only resolves
correctly once Unity has generated `.meta` files for the scripts in this project
(hand-authoring that reference is fragile and easy to break across Unity versions).

To create a sample profile once the project is open in the Editor:

1. Right-click in this folder → `Create > Digital Twin > ASD Profile`.
2. Name it (e.g. `SampleChild_AuditoryHypersensitive`).
3. Set `auditorySensitivity` to `1.8`, leave other sensitivities at `1.0`, and leave the
   default arousal dynamics — this reproduces the "loud noise triggers overload"
   scenario used in `tests/DigitalTwinCore.Tests`.
4. Assign it to a `DigitalTwinComponent` in a scene.
