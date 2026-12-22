# Technical Stack & Engineering Standards

## 1. Baseline policy

The Editor version and package lockfile are production dependencies. The team must select one exact Unity patch before building the vertical slice.

**Candidate Editor baselines**
- Unity 6.7 release line (6000.7): preferred only after package and plugin compatibility validation.
- Unity 6.3 LTS (6000.3): conservative fallback when a required dependency has not been validated on the newer line.

Do not switch between these versions casually. Record the exact patch in `ProjectSettings/ProjectVersion.txt` and commit both package manifest and lockfile.

Official starting points:
- https://unity.com/releases/unity-6
- https://docs.unity.com/en-us/engine/6000.7/manual
- https://unity.com/blog/unity-6-3-lts-is-now-available

## 2. Required packages and systems

| Area | Technology | Policy |
|---|---|---|
| Rendering | Universal Render Pipeline | Required |
| Render pipeline extensions | Render Graph | Required for new custom passes |
| Fullscreen effect | Full Screen Pass Renderer Feature + Shader Graph | First implementation |
| Lighting | Adaptive Probe Volumes | Required for scenario experiment |
| Input | Input System | Required |
| Text | TextMeshPro | Required for diegetic text |
| HUD | UI Toolkit | Required for OS/HUD layer |
| Audio | AudioMixer / AudioMixerSnapshot | Required |
| Local inference | Unity AI Inference / Sentis | Optional, later |
| Persistence | JSON DTOs + `persistentDataPath` | Required |
| Testing | Unity Test Framework | Required |
| Source control | Git + Git LFS where appropriate | Required |

Use Package Manager to install packages compatible with the selected Editor. Do not manually copy package DLLs into Assets.

## 3. Rendering decisions

### URP
- Use a Universal Renderer configured for the intended Forward or Forward+ path.
- Enable Render Graph and keep Compatibility Mode disabled for new custom passes.
- Use one primary player camera for the vertical slice.
- Keep the perception pass count to one initially.

### Full Screen Pass
Use the built-in Full Screen Pass Renderer Feature for the first `_PerceptionBlend` effect. Select the injection point deliberately and test how the pass interacts with post-processing and UI. Request Color, Depth, Normal or Motion inputs only when the effect consumes them.

### Custom Render Graph
Only add a custom pass using the API supported by the exact installed URP package when a measured requirement exists: temporal history, depth-aware masking, or multiple intermediate resources. Do not retain frame-local graph handles outside their valid graph scope.

### Volumes
Two global Volumes can be driven with complementary weights, provided their priorities and override coverage are controlled. Test the actual Volume stack. If blending is unpredictable, use one profile and interpolate selected override parameters in code. Avoid two competing systems controlling the same parameter.

## 4. APV lighting

APV Lighting Scenarios blend baked indirect lighting. They do not automatically replace every direct light, reflection, sky or emissive.

Scenario requirements:
- Use consistent geometry and probe placement.
- Bake Raw scenario.
- Bake Curated scenario while retaining compatible probe placement.
- Enable Lighting Scenarios and Scenario Blending in the active render pipeline asset where supported.
- Use the documented runtime scenario blending API from the installed package.
- Validate in the Rendering Debugger and on a player build.

Separate drivers may control direct lights, sky/environment, reflections and emissives.

Official references:
- https://docs.unity.com/en-us/engine/6000.6/manual/lighting-overview/lighting/probevolumes/concept
- https://docs.unity.com/en-us/engine/6000.6/manual/lighting-overview/lighting/probevolumes/probe-volumes-change-lighting-at-runtime/bakedifferentlightingsetups

## 5. GPU optimization

GPU Resident Drawer and GPU occlusion are optimization options, not default requirements for a small apartment.

Enable only after:
1. The target renderer path and material compatibility are verified.
2. The scene is measured as CPU/draw-call bound or benefits from occlusion.
3. Visual stability is tested for moving, transparent and near-field objects.

Profile a built player. Do not infer performance from Editor Play Mode alone.

## 6. Audio

Use one AudioMixer with groups such as:
- Master
- Ambience
- RoomTone
- Foley
- Interactables
- AI
- UI

Snapshots:
- RawAmbient
- AICurated
- Optional TransitionNeutral

Use snapshot transitions when the target state changes. Use exposed parameters for continuous low-pass, gain or send changes. Do not restart a snapshot transition every frame.

## 7. Input

Use the New Input System and an `.inputactions` asset.

`Player` action map:
- Move (Vector2)
- Look (Vector2)
- Interact (Button)
- TogglePerception (Button)
- Pause (Button)

`UI` action map:
- Navigate
- Submit
- Cancel
- Point
- Click
- Scroll

Support rebinding and sensitivity settings.

## 8. Persistence

Save path: `Application.persistentDataPath`.

Requirements:
- Versioned DTO schema.
- JSON serialization.
- Atomic temp-file write and replace/move.
- Validation and numeric clamping.
- Backup/recovery behavior.
- Migration from older schema versions.
- No sensitive personal information.
- Encryption only when a threat model justifies it; local client encryption cannot hide an embedded key from a determined machine owner.

## 9. Sentis / local inference

Use only after deterministic scoring has been playtested. Confirm the package ID and version in Package Manager for the chosen Editor. Current Unity package naming uses `com.unity.ai.inference`; do not assume the older package identifier.

Potential future use:
- Classify bounded behavioral feature windows.
- Predict which authored response may be relevant.
- Never let an opaque model directly remove critical clues or soft-lock progression.

The model must have a deterministic fallback and a development debug output.

## 10. Code standards

- Namespaces by feature area.
- Private serialized fields.
- Explicit ownership of global state.
- C# events or ScriptableObject event channels for decoupling.
- No scene-wide object searches in Update.
- No LINQ or temporary allocations in per-frame hot paths.
- Cache component references.
- Use MaterialPropertyBlock instead of `Renderer.material` for runtime property changes.
- Separate save DTOs from scene components.
- Avoid hidden static singletons unless lifecycle and testability are clear.
- Add tests for state transitions and save migration.

## 11. Performance targets

60 FPS target means a 16.67 ms frame budget. Initial targets on the agreed recommended machine:
- Main-thread CPU generally below 8–10 ms.
- GPU generally below 12–14 ms.
- No sustained GC allocations in core Update loops after warm-up.
- No perceptible frame spike during perception transitions.
- Save operation must not freeze interaction for a noticeable duration.

These are targets to measure, not guarantees.

## 12. Official documentation index

- Unity releases: https://unity.com/releases/unity-6
- URP Render Graph: https://docs.unity.com/en-us/engine/6000.5/manual/render-pipelines/universal-render-pipeline/customizing-urp/render-graph/write-render-pass
- Full Screen Pass: https://docs.unity.com/en-us/engine/6000.6/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/renderer-feature-full-screen-pass
- APV: https://docs.unity.com/en-us/engine/6000.6/manual/lighting-overview/lighting/probevolumes/concept
- GPU Resident Drawer: https://docs.unity.com/en-us/engine/6000.5/manual/analysis/graphics-performance-profiling/in-urp/reduce-draw-calls-urp/reduce-rendering-work-on-cpu/gpu-resident-drawer
- GPU occlusion: https://docs.unity.com/en-us/engine/6000.6/manual/analysis/graphics-performance-profiling/in-urp/gpu-culling
- AI Inference package: https://docs.unity.com/en-us/engine/6000.6/manual/packages-list/packages-all/pack-safe/com-unity-ai-inference
