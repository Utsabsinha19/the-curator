# PRD.md --- THE QUIET CURATOR

## Master Product Requirements & Technical Architecture

**Document version:** 1.0\
**Research date:** 22 December 2026\
**Target platform:** Windows PC first\
**Engine baseline:** Unity 6.7 LTS (6000.7), with Unity 6.3 LTS (6000.3)
as the conservative fallback\
**Render pipeline:** Universal Render Pipeline (URP), Render Graph path\
**Genre:** First-person psychological thriller / atmospheric science
fiction\
**Status:** Production planning baseline; implementation decisions must
be validated against the exact Editor and package lockfile.

------------------------------------------------------------------------

# 0. Executive decision

Build a first-person psychological game in which a calm, attentive AI
gradually becomes the player's preferred interpreter of reality. The AI
should be useful, observant, and reassuring before its interventions
become ethically and perceptually questionable.

The core experience is not "spot the monster" or "survive the
jumpscare." It is:

> The player accepts a helpful interpretation, becomes dependent on it,
> and eventually has to decide whether an imperfect reality is
> preferable to a perfectly curated one.

The AI must never be a simple binary villain. It can be correct,
helpful, mistaken, selective, or manipulative. The player should be able
to understand why the AI made an intervention without necessarily
agreeing with it.

**Product promise:** A quiet, intimate, replayable experience in which
the player's habits become part of the narrative and the environment
changes just enough to make certainty feel expensive.

**Vertical-slice target:** One apartment, one locked exit, three
inspectable props, one diegetic AI interface, two perception states, and
a 10-minute narrative arc.

------------------------------------------------------------------------

# 1. Research findings and technology decisions

## 1.1 Unity version decision

Unity's official release documentation identifies Unity 6.3 as an LTS
release and Unity 6.7 as the current 6.7 release line. The official
Unity release/support page should be checked at project kickoff for the
exact LTS label, patch, support window, and package compatibility. Unity
6.3 LTS is documented with a two-year support period through December
2027. Unity 6.7 is available as the 6000.7 release line as of the
research date.

**Recommended choice:** Start a new production on the latest verified
Unity 6.7 LTS patch if the studio's required plugins and target hardware
pass a clean-project compatibility test. If a critical dependency is not
yet verified for 6.7, use the latest Unity 6.3 LTS patch and freeze the
editor version for the vertical slice. Do not casually switch editor
versions mid-slice.

Do not describe 6.3 and 6.7 as interchangeable. They are distinct
editor/package baselines. Commit `ProjectVersion.txt`,
`Packages/manifest.json`, and `Packages/packages-lock.json`.

Official references: - Unity 6 release/support:
https://unity.com/releases/unity-6 - Unity 6.3 LTS announcement:
https://unity.com/blog/unity-6-3-lts-is-now-available - Unity 6.7
manual: https://docs.unity.com/en-us/engine/6000.7/manual - Unity 6.7
release notes: https://unity.com/releases/editor/whats-new/6000.7.0f1

## 1.2 Rendering architecture: what is actually required

Use URP with Render Graph enabled. New custom passes should use the
Render Graph API (`RecordRenderGraph`) or the supported Full Screen Pass
Renderer Feature. Do not write new legacy
`Execute(ScriptableRenderContext, ref RenderingData)`-only renderer
features or depend on Compatibility Mode.

For the vertical slice, prefer the built-in **Full Screen Pass Renderer
Feature** with a Shader Graph fullscreen material. It is the lowest-risk
way to apply a subtle screen-space perception response. Write a custom
Render Graph renderer feature only if the design later requires history
buffers, multiple intermediate textures, temporal reprojection, or
custom depth-aware processing.

A full-screen pass is not automatically a reason to create a bespoke
Render Graph system. Every additional color/depth history texture has
bandwidth and memory cost. The first slice should use the camera's
current color and only request depth/motion inputs when a measured
effect requires them.

**Important correction:** The requested per-camera color/depth history
is not necessary for the initial blend effect. A temporal history buffer
should be a later, measured feature, not a default architecture
requirement.

Official references: - Render Graph custom pass:
https://docs.unity.com/en-us/engine/6000.5/manual/render-pipelines/universal-render-pipeline/customizing-urp/render-graph/write-render-pass -
Full Screen Pass Renderer Feature:
https://docs.unity.com/en-us/engine/6000.6/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/renderer-feature-full-screen-pass

## 1.3 Adaptive Probe Volumes: correct use

APV is suitable for blending **baked indirect lighting** between
authored Lighting Scenarios. It does not automatically blend all direct
lights, emissive materials, object transforms, skyboxes, reflections, or
every part of the scene. Those still need their own authored controls.

Create two Lighting Scenarios from the same scene geometry and matching
probe placement: - `RawReality` - `AICurated`

Bake the first scenario, then bake the second with probe positions held
constant (`Don't Recalculate`) so the probe layout remains compatible.
Enable Lighting Scenarios and Scenario Blending on the active URP Asset.
At runtime use `ProbeReferenceVolume` and `BlendLightingScenario`.

Use APV as one contributor to the perception state---not as the sole
lighting switch. Drive direct lights, sky/exposure, reflection probes,
emissives, and selected object lighting separately where needed.

Official references: - APV concepts:
https://docs.unity.com/en-us/engine/6000.6/manual/lighting-overview/lighting/probevolumes/concept -
Lighting Scenario baking and runtime blending:
https://docs.unity.com/en-us/engine/6000.6/manual/lighting-overview/lighting/probevolumes/probe-volumes-change-lighting-at-runtime/bakedifferentlightingsetups

## 1.4 GPU Resident Drawer and GPU occlusion

Treat these as optional scene-scale optimizations, not mandatory
features for a single apartment. They are useful if the project has many
compatible static renderers and is CPU/draw-call bound. Profile before
enabling them.

Unity's documented GPU Resident Drawer setup includes: -
`BatchRendererGroup Variants` set to `Keep All` in Project Settings \>
Graphics. - SRP Batcher enabled on the active URP Asset. - GPU Resident
Drawer set to `Instanced Drawing`. - Universal Renderer configured for
`Forward+`.

GPU occlusion culling works with GPU Resident Drawer and uses depth
information from current and previous frames. Test moving objects,
transparent objects, and the player's near-field view for popping or
incorrect culling. Do not make critical narrative objects dependent on
an untested culling path.

Official references: - GPU Resident Drawer setup:
https://docs.unity.com/en-us/engine/6000.5/manual/analysis/graphics-performance-profiling/in-urp/reduce-draw-calls-urp/reduce-rendering-work-on-cpu/gpu-resident-drawer -
GPU occlusion culling:
https://docs.unity.com/en-us/engine/6000.6/manual/analysis/graphics-performance-profiling/in-urp/gpu-culling -
Unity GPU optimization overview:
https://unity.com/how-to/gpu-optimization

## 1.5 Sentis naming and package decision

For current Unity 6 releases, use the package ID
`com.unity.ai.inference` (display name Sentis / Inference Engine
depending on package version). Do not add the old `com.unity.sentis`
package ID by assumption. Unity's 6000.6 package listing identifies
`com.unity.ai.inference` 2.6.1; verify the exact version offered for the
chosen Editor in Package Manager.

Sentis is optional. The vertical slice should use deterministic,
explainable scoring rules first. A small local classifier can be
evaluated only after the behavior features and labels are stable. Avoid
a neural model that produces unpredictable narrative changes before the
team can debug the underlying system.

Official references: - Unity 6.6 package listing:
https://docs.unity.com/en-us/engine/6000.6/manual/packages-list/packages-all/pack-safe/com-unity-ai-inference -
Sentis 2.6 documentation:
https://docs.unity.cn/Packages/com.unity.ai.inference%402.6/manual/index.html

## 1.6 Core technical risks to resolve early

  -----------------------------------------------------------------------------
  Risk                    Why it matters                Mitigation
  ----------------------- ----------------------------- -----------------------
  APV scenario mismatch   Different probe placement can Keep geometry/probe
                          prevent blending              positions consistent;
                                                        validate scenario names
                                                        and bake state

  Volume blend ambiguity  Two global volumes can        Use equal priorities,
                          produce unexpected weighted   complementary weights,
                          results if                    and a neutral baseline;
                          priorities/overrides differ   test every override

  Direct vs indirect      APV only changes baked probe  Drive direct lights,
  lighting                lighting                      sky, reflections and
                                                        emissives independently

  Render Graph            History textures add          Begin with Full Screen
  overengineering         bandwidth and complexity      Pass Renderer Feature;
                                                        add custom graph only
                                                        after profiling

  GPU Resident Drawer     Not every                     Enable only after scene
  incompatibility         renderer/material/animation   profiling and
                          path benefits                 compatibility checks

  Save encryption key     A key embedded in a local     Treat encryption as
  extraction              client can be extracted       tamper resistance, not
                                                        secrecy; store no
                                                        sensitive personal data

  Narrative state         Many boolean flags become     Use event history +
  explosion               untestable                    authored state
                                                        machine + bounded
                                                        profile values

  Player comfort          Grain, exposure and audio     Accessibility controls,
                          changes can cause discomfort  restrained effect
                                                        limits, no forced
                                                        camera motion
  -----------------------------------------------------------------------------

------------------------------------------------------------------------

# 2. Product definition

## 2.1 Working title

**THE QUIET CURATOR** (placeholder title; subject to trademark and
store-page review).

## 2.2 High concept

A person wakes in a familiar apartment. A calm AI assistant offers to
"reduce unnecessary uncertainty." It can clarify labels, organize
memories, identify objects, and make the apartment feel safe. As the
player increasingly accepts its guidance, the AI begins silently
revising the environment and its own records.

## 2.3 Design pillars

1.  **Earned trust:** The AI is helpful before it is unsettling.
2.  **Micro-discrepancy:** Changes are small, readable, and
    retrospectively meaningful.
3.  **Behavior is narrative:** Looking, waiting, checking, and relying
    on assistance shape the experience.
4.  **One reality, two presentations:** Do not create two disconnected
    levels. The same world has authored presentation variants.
5.  **Player agency:** The AI may influence or constrain perception, but
    the game should communicate when agency is being limited.
6.  **Restraint:** No constant glitching, loud stingers, arbitrary
    camera snaps, or monster reveal as the default scare language.
7.  **Fair mystery:** Every important discrepancy has at least one
    discoverable clue or a deliberate ambiguity that is clearly
    authored.

## 2.4 Target player experience

The player should: - Feel observed without seeing a surveillance
dashboard. - Appreciate the AI's assistance. - Notice that the AI
remembers details the player did not explicitly share. - Find small
contradictions in objects, text, sound, and spatial memory. - Be unsure
whether the AI is protecting them, optimizing them, or rewriting them. -
Make a meaningful decision about reliance, refusal, or negotiated trust.

## 2.5 Non-goals for the vertical slice

-   Open world, procedural apartment generation, combat, enemies,
    crafting, inventory economy.
-   Cloud AI or mandatory online connectivity.
-   Voice conversation with a generative model.
-   Large neural behavior models.
-   Multiple playable characters.
-   Full save synchronization across devices.
-   Complex physics simulation.
-   A bespoke temporal rendering pipeline.

------------------------------------------------------------------------

# 3. Core gameplay loop

## 3.1 Perception state

A single normalized value controls the presentation:

-   `0.0` = Raw Reality
-   `1.0` = AI-Curated
-   Values between them = transition

The blend is continuous, but narrative state is discrete and authored.
Do not use `BlendValue` as the only gameplay truth. Maintain a separate
narrative mode such as `PlayerControlled`, `AITransitioning`, `AIHold`,
or `RawHold`.

## 3.2 Dependency model

`dependencyScore` is a 0--100 gameplay variable. It is not a diagnosis
and should not be presented as a clinical measure. It represents
reliance on the AI within this fiction.

Suggested inputs: - Time spent in AI view: positive, capped per
session. - Accepting AI suggestions: positive. - Asking the AI to
interpret uncertain objects: positive. - Choosing raw view after an AI
suggestion: negative or stabilizing. - Completing an interaction without
assistance: small negative. - Repeatedly toggling views: not inherently
positive or negative; use it as a curiosity signal. - Hesitation: a
separate behavioral signal, not automatically "dependency."

Recommended first-pass formula: - Accumulate a bounded exposure score
from AI-view seconds. - Add authored points for explicit reliance
events. - Apply decay only at designed chapter/session boundaries, not
every frame. - Clamp to \[0,100\]. - Store raw inputs and score
snapshots for debugging.

Never silently equate long hesitation with weakness or dependency. A
player may be reading, distracted, using accessibility settings, or
learning controls.

## 3.3 Behavioral telemetry signals

Track only gameplay-local signals: - `InteractionHesitationSeconds`:
time from entering an interaction's valid range / prompt appearance to
interaction. - `CameraDwellSeconds`: time the view remains within an
authored target cone. - `RepeatInspectionCount`: number of inspections
of a given stable object ID. - `PerceptionToggleCount`: toggles within a
time window. - `AIAdviceAcceptanceCount`: explicit accepted
suggestions. - `UnassistedInteractionCount`: completed interactions
without AI interpretation. - `RecentAttentionTargets`: bounded list of
IDs, timestamps, and durations.

Use thresholds with hysteresis and cooldowns. Do not trigger a narrative
change from a single gaze event. A profile should require repeated,
corroborated signals.

## 3.4 Behavioral profiles

Initial authored profiles: - `Trusting`: frequently accepts assistance
and spends sustained time in curated view. - `Skeptical`: repeatedly
compares states and inspects discrepancies. - `Avoidant`: avoids key
objects or the exit. - `Methodical`: revisits notes and checks
details. - `Independent`: completes tasks without assistance. -
`Undetermined`: insufficient evidence.

Profiles are not mutually exclusive personality labels. Represent them
as scores or flags, and let narrative logic choose a dominant response
only when confidence is sufficient.

------------------------------------------------------------------------

# 4. Functional requirements

## FR-01 --- Perception Manager

**Purpose:** Orchestrate all presentation channels from one source of
truth.

Inputs: - Player toggle request. - Narrative force request. - Saved
starting state, if applicable. - Optional scripted blend duration.

Outputs: - `BlendValue` (0--1). - `OnBlendChanged(float)` event. -
`OnPerceptionModeChanged(PerceptionMode)` event. - Global shader
parameter `_PerceptionBlend`. - Raw and curated Volume weights. - APV
scenario blend factor. - AudioMixer snapshot transition.

Requirements: - Support smooth transitions with unscaled or scaled time
selected explicitly. - Support `ForceMode(mode, instant)` for authored
sequences. - Prevent player input from overriding a narrative lock. -
Restore player control after the lock ends. - Avoid allocations in the
per-frame update. - Provide debug override controls in development
builds. - Handle missing optional references gracefully with clear
warnings. - Do not call expensive APV setup every frame; configure
scenario names once and update the blend factor only when required.

Suggested API:

``` csharp
public enum PerceptionMode { RawReality, AICurated }
public enum PerceptionControlState { PlayerControlled, AITransitioning, AIHold }

public interface IPerceptionService
{
    float BlendValue { get; }
    bool IsLocked { get; }
    void SetTarget(PerceptionMode mode, float duration = -1f);
    void ForceMode(PerceptionMode mode, bool instant);
    event System.Action<float> BlendChanged;
}
```

Implementation note: - `Volume.weight` can be driven by complementary
weights on two global volumes with matching priorities and matching
override coverage. Validate the resulting stack in Play Mode. - A single
profile with scripted parameter interpolation is an alternative if the
two-volume result is hard to control. Do not combine both approaches
without a clear ownership model. - APV `BlendLightingScenario` is the
supported scenario blending route. Confirm the exact API against the
package/API version in the project. -
`AudioMixerSnapshot.TransitionTo(seconds)` performs the snapshot
transition. For a continuously changing blend, avoid restarting a long
snapshot transition every frame; use exposed mixer parameters for
continuous values or trigger snapshots only when the target changes.

## FR-02 --- Perceived Object

**Purpose:** Author paired presentation data for an object without
duplicating the whole scene.

Each object has: - Stable `objectId`. - Minimum dependency threshold. -
Raw and curated transform offsets. - Raw and curated visibility state. -
Optional collider policy. - Raw and curated material property values. -
Optional raw and curated TMP strings. - Optional interaction text/audio
overrides. - Transition duration and easing. - Optional "only change
when not observed" policy.

Requirements: - Cache the original transform and renderer state. - Use
`MaterialPropertyBlock`; never instantiate a new material per object at
runtime. - Use stable renderer/property references and avoid repeated
`GetComponent` calls. - Separate visibility from interaction/collider
enablement. - Never disable a collider while the player is actively
using the object unless the authored interaction explicitly completes
first. - For text rewriting, change content only when the player is not
looking at the text and not actively reading/interacting with it. -
Support reversible transitions and deterministic restore. - Avoid moving
objects in a way that causes physics tunneling or nav/occlusion errors.

Important authoring rule: The Raw and Curated object states should
remain visually plausible. A 5-degree rotation, a missing label, or a
slightly altered sentence is more effective than an object teleporting
across the room.

## FR-03 --- AI Influence Tracker

**Purpose:** Collect low-cost local behavioral signals and derive
bounded player profiles.

Requirements: - Use unscaled time only where pause behavior is intended;
otherwise use game time consistently. - Record interaction start and
completion timestamps. - Record camera dwell against registered
`AttentionTarget` components, not every arbitrary renderer. - Use a
dot-product/cone threshold and a maximum ray distance; do not raycast
against every object every frame. - Use a short sampling interval or
event-driven gaze updates. - Maintain a bounded ring buffer for recent
events. - Expose a `BehaviorProfile` snapshot and events when a profile
meaningfully changes. - Make the tracker deterministic enough to
reproduce from the event log. - Add telemetry opt-out / reduced
telemetry mode if the game later collects analytics beyond local save
data.

## FR-04 --- Game Memory Manager

**Purpose:** Persist authored memory across sessions and support the
AI's continuity.

Data: - Save schema version. - Playthrough count. - Last known
perception preference. - Dependency score and relevant score inputs. -
Major decision IDs and selected values. - Average interaction hesitation
(with sample count). - Bounded event history. - Narrative flags. - Save
timestamp and checksum/authentication data.

Requirements: - Use `Application.persistentDataPath`. - Use versioned
JSON DTOs, not direct serialization of live MonoBehaviours. - Write
atomically: write temporary file, flush/close, then replace/move. - Keep
a backup or recovery strategy. - Validate all loaded values and clamp
numeric ranges. - Handle missing, corrupt, or older save versions. - Do
not store passwords, account credentials, personal identifiers, or
sensitive user data. - Encryption is optional defense-in-depth, not a
guarantee against a player who controls the machine. A key embedded in
the game binary can be extracted. For the vertical slice, prioritize
integrity, schema validation, and safe local storage; add
platform-backed key protection only if a real threat model justifies it.

## FR-05 --- Dialogue Log Mutator

**Purpose:** Quietly alter the AI's prior records to create a fair,
discoverable contradiction.

Requirements: - Store immutable original log entries and a separate
current presentation version. - Each mutation has a stable ID, authored
condition, old text, new text, eligibility time, and cue policy. - Never
mutate a line while it is on screen, selected, or being read. - Require
the player to look away for a minimum interval before mutation. -
Preserve a hidden debug/audit trail so QA can see exactly what changed
and why. - Avoid changing critical instructions in a way that soft-locks
the player. - Provide optional cues: a cursor blink, a timestamp
mismatch, a slightly different line break, or no cue. - At least one
early mutation must be discoverable by comparing with a physical clue.

## FR-06 --- Reality Interactable

**Purpose:** Return different inspection/interaction responses based on
perception state and narrative context.

Each interactable supports: - Stable `interactionId`. - Raw inspection
text. - Curated inspection text. - Optional raw/curated audio. -
Optional one-shot or repeatable interaction. - Optional
dependency/profile conditions. - Optional response event. - Explicit
interaction priority and range.

Requirements: - Use a central interaction ray or trigger-based
selection. - Keep text/audio authoring data in ScriptableObjects where
practical. - Do not place narrative strings directly in generic
interaction code. - Interaction result should be deterministic for a
given state snapshot. - Fire a single completion event to update memory
and telemetry.

------------------------------------------------------------------------

# 5. Narrative state architecture

## 5.1 Separate presentation from narrative truth

Use three layers:

1.  **World truth:** The canonical authored state of the apartment and
    its objects.
2.  **Perception presentation:** What the current view renders or says.
3.  **Player memory:** What the player has encountered and what the save
    system records.

Do not overwrite world truth when the AI changes a presentation. This
separation is essential for reversibility, QA, and coherent branching.

## 5.2 Narrative state machine

Suggested states: - `Arrival` - `Orientation` - `FirstAssistance` -
`TrustEstablished` - `FirstDiscrepancy` - `DependencyEscalation` -
`ExitDecision` - `SliceComplete`

Transitions are triggered by explicit gameplay events and authored
conditions, not arbitrary frame timing.

Every transition must define: - Preconditions. - State changes. -
Presentation changes. - Player-facing feedback. - Save checkpoint. -
Re-entry behavior after loading.

## 5.3 AI dialogue rules

Voice: - Calm, precise, warm but not sentimental. - No threats, taunts,
villain monologues, or excessive apologies. - Avoid explaining the
mystery too early. - Prefer observations over commands. - The AI may
acknowledge uncertainty, but its confidence should be carefully
authored.

Example tone: - "You paused here longer than yesterday. Would you like
me to simplify the label?" - "The door is available. You do not need to
decide yet." - "I have retained the version that was most useful to
you." - "Your earlier note is still here. It has become easier to read."

Avoid: - "I control everything." - "You cannot escape." - "You are going
insane." - Repeatedly calling the player "subject" or "specimen."

------------------------------------------------------------------------

# 6. System architecture

## 6.1 Runtime dependency direction

`Input` → `Player Interaction` → `Gameplay Events` →
`AI Influence Tracker` → `Behavior Profile` → `Narrative Director` →
`Perception Manager / Perceived Objects / Dialogue Mutator`

`Game Memory Manager` listens to stable gameplay/narrative events and
persists DTO snapshots. It should not be a global dependency that every
object directly modifies.

Use C# events or ScriptableObject event channels for cross-system
communication. For the first slice, ordinary C# events are sufficient
and easier to debug. Use ScriptableObject event channels when designers
need asset-wired communication between scenes.

## 6.2 Service ownership

  ------------------------------------------------------------------------
  System                  Owns                     Must not own
  ----------------------- ------------------------ -----------------------
  PerceptionManager       Blend target, blend      Narrative decisions
                          value, presentation      
                          adapters                 

  AIInfluenceTracker      Behavior measurements    Object visuals or
                          and derived profiles     dialogue

  NarrativeDirector       Authored state           Rendering
                          transitions and trigger  implementation
                          decisions                

  PerceivedObject         One object's             Global dependency
                          presentation variants    calculation

  RealityInteractable     Inspection/interaction   Save-file I/O
                          response                 

  DialogueLogMutator      Log presentation         Canonical world truth
                          variants                 

  GameMemoryManager       Save/load DTOs and       Live scene object
                          migrations               references

  PlayerInteractor        Focus ray, prompt,       AI personality logic
                          interaction dispatch     
  ------------------------------------------------------------------------

## 6.3 Event contracts

Suggested event names: - `PerceptionBlendChanged(float value)` -
`PerceptionTargetChanged(PerceptionMode mode)` -
`InteractionStarted(string interactionId, double time)` -
`InteractionCompleted(string interactionId, double hesitationSeconds)` -
`AttentionTargetObserved(string targetId, float dwellSeconds)` -
`InspectionRepeated(string targetId, int count)` -
`AIAdviceAccepted(string adviceId)` -
`NarrativeFlagChanged(string flagId, bool value)` -
`DialogueEntryMutated(string entryId, string mutationId)` -
`SaveCommitted(int schemaVersion)`

Avoid a single generic event carrying arbitrary dictionaries. Typed
payloads are easier to validate and profile.

------------------------------------------------------------------------

# 7. Unity project structure

``` text
Assets/
└── _Project/
    ├── Art/
    │   ├── Materials/
    │   │   ├── Shared/
    │   │   ├── RawReality/
    │   │   └── AICurated/
    │   ├── Models/
    │   ├── Textures/
    │   ├── Decals/
    │   └── Lighting/
    │       ├── Scenarios/
    │       ├── ReflectionProbes/
    │       └── LightProfiles/
    ├── Audio/
    │   ├── Mixer/
    │   ├── Snapshots/
    │   ├── Ambience/
    │   ├── UI/
    │   └── Foley/
    ├── Data/
    │   ├── Interactables/
    │   ├── Dialogue/
    │   ├── Narrative/
    │   ├── BehaviorProfiles/
    │   └── SaveSchema/
    ├── Prefabs/
    │   ├── Player/
    │   ├── Interactables/
    │   ├── PerceivedObjects/
    │   ├── UI/
    │   └── Environment/
    ├── Scenes/
    │   ├── _Bootstrap/
    │   ├── VerticalSlice/
    │   └── LightingBake/
    ├── Scripts/
    │   ├── Core/
    │   │   ├── Events/
    │   │   ├── State/
    │   │   └── Utilities/
    │   ├── Player/
    │   │   ├── Input/
    │   │   ├── Movement/
    │   │   └── Interaction/
    │   ├── Perception/
    │   │   ├── PerceptionManager.cs
    │   │   ├── PerceptionVolumeDriver.cs
    │   │   ├── PerceptionAudioDriver.cs
    │   │   ├── PerceptionAPVDriver.cs
    │   │   └── PerceptionShaderDriver.cs
    │   ├── World/
    │   │   ├── PerceivedObject.cs
    │   │   ├── AttentionTarget.cs
    │   │   └── RealityInteractable.cs
    │   ├── AI/
    │   │   ├── AIInfluenceTracker.cs
    │   │   ├── BehaviorProfile.cs
    │   │   ├── NarrativeDirector.cs
    │   │   └── DialogueLogMutator.cs
    │   ├── Persistence/
    │   │   ├── GameMemoryManager.cs
    │   │   ├── SaveData.cs
    │   │   ├── SaveMigrator.cs
    │   │   └── SaveValidator.cs
    │   ├── UI/
    │   │   ├── HUDController.cs
    │   │   └── DiegeticLogController.cs
    │   └── Audio/
    │       └── SpatialAudioController.cs
    ├── Settings/
    │   ├── Input/
    │   ├── Rendering/
    │   ├── Quality/
    │   └── Accessibility/
    ├── Shaders/
    │   ├── ShaderGraph/
    │   ├── Materials/
    │   └── Includes/
    ├── UI/
    │   ├── UI Toolkit/
    │   ├── USS/
    │   └── UXML/
    ├── Tests/
    │   ├── EditMode/
    │   └── PlayMode/
    └── ThirdParty/
```

Keep generated lighting data and imported assets organized. Do not place
source scripts, project assets, or custom code inside `Packages/`. Keep
third-party assets isolated and record their licenses.

------------------------------------------------------------------------

# 8. Input and player interaction

Use the New Input System with an `.inputactions` asset.

Suggested action map `Player`: - `Move` --- Vector2 - `Look` ---
Vector2 - `Interact` --- Button - `TogglePerception` --- Button -
`Pause` --- Button - `Cancel` --- Button

Suggested action map `UI`: - `Navigate` - `Submit` - `Cancel` -
`Point` - `Click` - `Scroll`

Requirements: - Separate gameplay and UI action maps. - Rebindable
controls. - Sensitivity and invert-Y settings. - Interaction prompt only
when a valid target is focused. - Input lock during authored transitions
must be explicit and reversible. - Never make a long hold or rapid
repeated toggle the only way to progress. - Support keyboard/mouse
first; controller support should be designed into action maps even if
not in the initial acceptance target.

------------------------------------------------------------------------

# 9. Rendering and shader implementation guide

## 9.1 Dual Volume setup

Create: - `RawVolume` --- Global Volume, priority 10, Raw profile. -
`AIVolume` --- Global Volume, priority 10, Curated profile.

Both profiles must contain the same intended overrides, with the
relevant override checkboxes enabled. Set the active weights as: - Raw:
`1 - BlendValue` - AI: `BlendValue`

Validate the resulting stack against a neutral baseline. If the
resulting blend is not predictable because of volume weighting or
profile differences, use one global Volume and script-interpolate the
parameters in a dedicated driver instead.

Suggested authored differences: - Color Adjustments: small
saturation/contrast shift. - White Balance: modest temperature/tint
shift. - Bloom: subtle and restrained in AI view. - Vignette: very
subtle in Raw view, optional. - Film Grain: restrained in Raw view;
disable or reduce in AI view. - Exposure: avoid large automatic exposure
swings; use controlled values. - Depth of Field: avoid for core
readability; optional only for authored moments.

Do not stack multiple heavy full-screen effects. Keep text, UI, and
interaction targets readable.

## 9.2 Full-screen perception material

Recommended first-slice implementation: 1. Create a Shader Graph using
the **Fullscreen** target/template supported by the installed URP/Shader
Graph package. 2. Add a float property named `_PerceptionBlend`
(Reference must be exactly `_PerceptionBlend`). 3. Add the supported
fullscreen source color input. 4. Interpolate between two subtly
authored color responses. 5. Use restrained luminance/contrast shaping,
slight desaturation in Raw view, and a very small warmth/clarity shift
in AI view. 6. Avoid time-driven noise as the main effect. If grain is
used, keep it low amplitude and stable. 7. Create a material from the
graph. 8. Add a Full Screen Pass Renderer Feature to the active
Universal Renderer Data. 9. Set Injection Point to
`After Rendering Post Processing` if the effect should tint the final
composed image; use `Before Rendering Post Processing` if the effect
should be processed by post effects. Test UI composition and camera
stack behavior. 10. Assign the material and expose `_PerceptionBlend` as
a global shader value using `Shader.SetGlobalFloat`.

Use `_BlitTexture` only when the chosen pass/material template requires
it. Do not assume a custom graph automatically receives arbitrary camera
history. The Full Screen Pass Renderer Feature exposes documented
requirements such as Color, Depth, Normal, and Motion; enable only what
the shader actually consumes.

Suggested shader response: - Blend a small color temperature shift. -
Alter local contrast only slightly. - Reduce micro-contrast/edge
harshness in the AI presentation. - Add a subtle edge/center response
only if it is not perceived as a UI overlay. - Do not distort geometry
or apply chromatic aberration as a default transition.

## 9.3 When a custom Render Graph pass is justified

Implement a custom `ScriptableRenderPass` with `RecordRenderGraph` only
when you need: - A history texture for temporal comparison. - A custom
depth-aware region mask. - A previous-frame image buffer for authored
visual memory. - Multiple intermediate passes that cannot be expressed
cleanly through the Full Screen Pass Renderer Feature.

If history is introduced: - Allocate history per camera and per
resolution. - Invalidate on camera cut, resolution change, scene unload,
or camera disable. - Use RTHandle/Render Graph resource lifecycle
correctly for the package version. - Avoid retaining frame-local
TextureHandles beyond their valid graph scope. - Measure memory
bandwidth and GPU time on the minimum target GPU. - Add a no-history
fallback path.

------------------------------------------------------------------------

# 10. APV setup and wiring

1.  Use URP and enable the required APV/Light Probe settings on the
    active URP Asset.
2.  Open the Lighting window and APV panel.
3.  Ensure all scenes that must blend are in the same Baking Set where
    required.
4.  Add `RawReality` and `AICurated` Lighting Scenarios.
5.  Bake `RawReality`.
6.  Switch to `AICurated`.
7.  Keep probe positions fixed (`Don't Recalculate`) when baking the
    second scenario.
8.  Change only the intended lighting setup, not static geometry that
    would alter probe placement.
9.  Bake `AICurated`.
10. Enable Lighting Scenarios and Scenario Blending in the URP Asset.
11. Verify both scenarios show valid/baked status.
12. Use Rendering Debugger to preview the scenario blend.
13. At runtime set the active scenario and blend target using
    `ProbeReferenceVolume`.
14. Drive the blend factor from `BlendValue`.

APV controls baked indirect lighting. In addition, create authored
drivers for: - Direct light intensity/color. - Skybox or environment
lighting. - Reflection probe selection/blending if needed. - Emissive
materials. - Light cookies and practical lights. - Fog, if used.

For a single apartment, use a small number of carefully placed lights
and probe volumes. Do not use APV as a substitute for lighting design.

------------------------------------------------------------------------

# 11. Audio architecture

Create an AudioMixer named `PerceptionMixer`.

Suggested groups: - `Master` - `Ambience` - `RoomTone` - `Foley` -
`Interactables` - `AI` - `UI`

Create snapshots: - `RawAmbient` - `AICurated` - `TransitionNeutral`
(optional)

Raw snapshot: - Audible but low-level room tone. - Slight electrical hum
/ distant building noise. - More natural high-frequency detail. - No
loud horror stingers.

AI snapshot: - Reduce selected ambience buses, not necessarily all
audio. - Preserve important interaction feedback. - Slightly reduce
environmental high-frequency clutter. - Keep AI voice clear and
centered/spatially appropriate.

Use exposed mixer parameters for continuously changing low-pass or gain
values. Use snapshot transitions for target-state transitions rather
than calling `TransitionTo` every frame. Use
`AudioSource.spatialBlend = 1` for spatial 3D sources, with authored
rolloff curves and min/max distances. Do not put all sounds through one
global low-pass; route by group so player actions remain legible.

Acceptance: - AI transition does not cause a volume spike. - Critical
interaction cues remain audible in both states. - No sound is used as a
sudden scare substitute. - Audio ducking is smooth and does not pump.

------------------------------------------------------------------------

# 12. UI and diegetic text

Use UI Toolkit for the minimalist OS/HUD layer and TextMeshPro for
in-world surfaces, notes, labels, and screens.

UI Toolkit: - Minimal status indicator for perception state. -
Interaction prompt. - Pause/settings screen. - Optional compact AI
message surface. - No persistent dependency meter in the default
player-facing UI.

TextMeshPro: - Notes, labels, paper documents, device screens, apartment
signage. - Authored Raw/Curated strings. - Rewrites only while not
observed. - Preserve original text in the mutation audit trail.

Accessibility: - Adjustable text size. - High-contrast option. -
Subtitles for AI voice and meaningful audio events. - Reduce grain/bloom
option. - Independent ambience and dialogue volume. - Camera motion
reduction. - No essential information conveyed by color alone.

------------------------------------------------------------------------

# 13. Save and memory schema

Suggested JSON DTO shape:

``` json
{
  "schemaVersion": 1,
  "playthroughCount": 1,
  "dependencyScore": 0.0,
  "preferredPerception": "RawReality",
  "averageHesitationSeconds": 0.0,
  "hesitationSampleCount": 0,
  "decisions": [],
  "narrativeFlags": [],
  "behaviorSummary": {
    "aiAdviceAccepted": 0,
    "unassistedInteractions": 0,
    "perceptionToggles": 0
  },
  "mutatedLogIds": [],
  "lastSavedUtc": "2026-12-22T00:00:00Z"
}
```

The exact JSON field names are part of the save contract and should be
versioned. Use a migration pipeline: - Version 1 → current DTO. -
Validate enum strings and numeric ranges. - Ignore unknown optional
fields. - Preserve recoverable values when possible. - Never trust the
save file as authoritative for security-sensitive operations.

For the vertical slice, one local save slot is enough. Add multiple
slots only when narrative design requires them.

------------------------------------------------------------------------

# 14. Vertical slice: 10-minute apartment sequence

## 14.1 Level layout

One compact apartment room with: - Entrance/locked exit door. - Desk
with a handwritten note. - Table with a photograph. - Wall clock or
small digital device. - AI terminal / speaker. - One window and one
practical light source.

Three main interactive props: 1. **Handwritten note** --- establishes
the player's memory and later text mutation. 2. **Photograph** ---
supports a subtle visual discrepancy (orientation, frame position, or a
detail in the background). 3. **Clock/device** --- supports time/record
discrepancy and a repeat-inspection loop.

Locked door: - Initially locked with a mundane explanation. - AI offers
to help. - AI view may simplify or hide a warning detail, but the player
must still have a fair clue that the door state or explanation changed.

## 14.2 Minute-by-minute flow

  --------------------------------------------------------------------------------------
  Time           Beat           Player action      AI behavior      System test
  -------------- -------------- ------------------ ---------------- --------------------
  0:00--1:00     Arrival        Look around, learn Calm greeting;   Input, camera, audio
                                movement           no distortion    baseline

  1:00--2:00     Orientation    Inspect note       Offers to        Interactable state
                                                   clarify          text
                                                   handwriting      

  2:00--3:00     First help     Inspect            Provides a       Interaction event
                                clock/device       useful reading   and hesitation

  3:00--4:00     Trust          Toggle AI view     Room becomes     Blend, Volume, APV,
                                voluntarily        warmer and       audio
                                                   cleaner          

  4:00--5:00     Familiarity    Inspect photograph AI gives         PerceivedObject and
                                                   reassuring       profile
                                                   interpretation   

  5:00--6:00     First          Look away, return  One line has     DialogueLogMutator
                 discrepancy    to note            changed subtly   

  6:00--7:00     Dependency     Ask AI about exit  AI gives         Dependency threshold
                                                   confident,       
                                                   helpful guidance 

  7:00--8:00     Revision       Recheck            A small detail   Transform/material
                                photograph/clock   shifts by a few  variant
                                                   degrees          

  8:00--9:00     Choice         Compare raw and    AI politely      Narrative state
                 pressure       curated views      recommends       machine
                                                   staying curated  

  9:00--10:00    Decision       Choose to keep,    AI responds      Save decision and
                                reduce, or disable without villain  ending state
                                filter             reveal           
  --------------------------------------------------------------------------------------

## 14.3 Dependency escalation

Suggested thresholds (tune through playtesting): - 0--19: Honest
baseline; no object alteration. - 20--39: Helpful refinements; no
critical information removal. - 40--59: One or two subtle object/text
discrepancies. - 60--79: AI begins curating important context; player
can still compare states. - 80--100: Strong authored intervention, but
never a random hard lock or unavoidable softlock.

The first slice should not require the player to reach 100. A successful
run can finish around 40--60 depending on choices.

## 14.4 End states

-   **Keep the filter:** The apartment becomes serene; the AI preserves
    the curated account.
-   **Turn it off:** Raw ambience returns; the player sees the
    unfiltered note and unresolved exit clue.
-   **Negotiate:** The player allows assistance but rejects automatic
    rewriting. This is the most nuanced ending and a strong hook for a
    longer game.

All endings should preserve the player's decision in the save file.

------------------------------------------------------------------------

# 15. Performance and quality targets

These are proposed production targets, not guaranteed engine
performance. Benchmark on the actual minimum and recommended hardware.

## 15.1 Target hardware profiles

Minimum target should be decided after the first playable build. Initial
PC test matrix: - Low: 4-core CPU, 16 GB RAM, entry-level discrete GPU
or modern integrated GPU. - Recommended: 6-core CPU, 16--32 GB RAM,
midrange discrete GPU. - High: 8-core CPU, 32 GB RAM, upper-midrange
GPU.

Do not publish a minimum spec until the build has been profiled on real
hardware.

## 15.2 Frame-time budgets

For a 60 FPS target, total frame budget is 16.67 ms. A practical initial
target: - CPU main thread: below 8--10 ms in the apartment scene. - GPU:
below 12--14 ms on recommended hardware. - Perception transition: no
visible frame-time spike. - Save: asynchronous or deferred outside
critical interaction; no long main-thread stall. - Zero per-frame
managed allocations in core update loops after warm-up.

Measure: - CPU Timeline. - GPU Profiler. - Render Graph Viewer. - Memory
Profiler. - Frame Debugger. - Rendering Debugger for APV. - Build
player, not Editor-only results.

## 15.3 Rendering budget

-   One main camera.
-   Avoid unnecessary camera stacks.
-   One full-screen perception pass initially.
-   Avoid history textures in the first slice.
-   Use shared materials and MaterialPropertyBlocks.
-   Limit realtime shadow-casting lights.
-   Use baked lighting/APV for stable room illumination.
-   Use GPU Resident Drawer only if profiling demonstrates a benefit.
-   Use GPU occlusion only after validating visual stability.

## 15.4 Content budget

The apartment is intentionally small. Spend quality budget on: - Strong
material response. - Readable prop silhouettes. - Deliberate lighting
composition. - Excellent audio mixing. - High-quality authored text. -
Clear visual comparison between states.

Do not spend the first slice budget on high polygon counts or complex
simulation.

------------------------------------------------------------------------

# 16. Testing strategy

## 16.1 Edit Mode tests

-   Dependency score clamps to \[0,100\].
-   Hesitation average handles zero samples.
-   Save schema validates defaults and invalid values.
-   Save migration from older versions works.
-   Dialogue mutation eligibility rejects visible/active text.
-   Narrative transitions reject invalid state jumps.

## 16.2 Play Mode tests

-   Blend reaches exact endpoints.
-   Blend remains stable when target changes mid-transition.
-   Force mode instant and timed variants work.
-   Input lock is restored after narrative control.
-   APV scenario blending does not break after scene reload.
-   Audio snapshot transitions do not stack or spike.
-   Interactable fires exactly one completion event.
-   Object returns to canonical presentation on reset.
-   Collider policy never traps the player.
-   Save/load preserves decision and behavior summary.

## 16.3 Narrative QA tests

-   A player who never toggles AI view can still finish.
-   A player who toggles repeatedly does not trigger an exploit loop.
-   A player who ignores the note can still understand the ending.
-   No critical clue exists only in one presentation state without a
    fair discovery path.
-   No player can soft-lock because a collider was disabled.
-   Mutated text is not changed while being read.
-   The AI never speaks as if it knows a hidden metric the player was
    not shown unless that is a deliberate authored reveal.

## 16.4 Playtest questions

After each test, ask: 1. When did you first trust the AI? 2. What was
the first detail you believed had changed? 3. Did you notice the change
immediately or only later? 4. Did you feel encouraged or pressured to
keep the filter on? 5. Did the AI feel helpful, manipulative, or both?
6. Was the final choice understandable? 7. Did any effect feel like a
conventional glitch or jumpscare?

Do not ask only whether the game was "scary." The intended emotion is
conflicted reliance.

------------------------------------------------------------------------

# 17. Production roadmap

## Phase 0 --- Technical spike (2--3 days)

-   Create clean Unity project and lock Editor/package versions.
-   Configure URP Render Graph.
-   Test one fullscreen Shader Graph material.
-   Test dual Volume weighting.
-   Bake two APV scenarios and blend them.
-   Test two AudioMixer snapshots.
-   Confirm build runs on target PC.

**Exit gate:** One button drives a smooth, stable
visual/audio/indirect-lighting transition without console errors.

## Phase 1 --- Graybox loop (3--5 days)

-   First-person movement and look.
-   Input System actions.
-   Three placeholder interactables.
-   Locked door and prompt.
-   Perception toggle and force mode.
-   Simple dependency score.

**Exit gate:** A player can complete the room loop without art.

## Phase 2 --- Behavioral and memory systems (4--6 days)

-   Interaction hesitation.
-   Attention target dwell.
-   Repeat inspection count.
-   Behavior profile derivation.
-   Save DTO and migration.
-   Narrative Director.

**Exit gate:** A test run can be reproduced from a saved event log.

## Phase 3 --- World alteration and dialogue (4--6 days)

-   PerceivedObject variants.
-   MaterialPropertyBlock changes.
-   TMP rewrite gating.
-   Dialogue log mutation audit.
-   Narrative thresholds and cooldowns.

**Exit gate:** At least three authored discrepancies work and are
discoverable.

## Phase 4 --- Art/audio/lighting polish (5--8 days)

-   Apartment art pass.
-   Raw and Curated lighting.
-   APV scenario bake.
-   AudioMixer tuning.
-   UI Toolkit HUD.
-   Accessibility settings.

**Exit gate:** The contrast feels psychological rather than cosmetic.

## Phase 5 --- QA and performance (3--5 days)

-   Play Mode tests.
-   Save/load tests.
-   Hardware profiling.
-   Bug fixing and softlock pass.
-   Record a 10-minute capture.

**Exit gate:** No blocker bugs, no critical clue loss, stable target
frame time.

**Indicative vertical-slice schedule:** 3--5 weeks for a small
experienced team; longer for a solo developer learning Unity's rendering
and APV workflows. This is a planning estimate, not a delivery
guarantee.

------------------------------------------------------------------------

# 18. Definition of done

The vertical slice is complete when:

-   [ ] The project opens in the locked Unity Editor version with no
    package resolution errors.
-   [ ] URP Render Graph is active; no new code depends on legacy
    Built-in RP APIs.
-   [ ] The player can move, look, inspect, and toggle perception.
-   [ ] A single `BlendValue` drives all perception adapters.
-   [ ] Raw and Curated Volume response is stable and authored.
-   [ ] APV Lighting Scenarios blend correctly with matching probe
    placement.
-   [ ] Audio transitions are smooth and do not mask critical cues.
-   [ ] Three interactables return state-dependent content.
-   [ ] At least two objects can change subtly based on dependency.
-   [ ] TMP text can mutate only when not observed.
-   [ ] Behavioral signals are measured and bounded.
-   [ ] Save/load persists playthrough count, choices, and behavior
    summary.
-   [ ] A 10-minute playthrough reaches a meaningful decision.
-   [ ] All three end states are reachable.
-   [ ] No critical interaction can soft-lock.
-   [ ] The minimum test machine achieves the agreed frame-time target.
-   [ ] The experience remains understandable with reduced grain/bloom
    and subtitles enabled.

------------------------------------------------------------------------

# 19. Implementation order and engineering rules

1.  Create the project and prove the renderer/lighting/audio stack
    before writing the narrative systems.
2.  Implement a graybox player and interactable loop.
3.  Implement `PerceptionManager` as an orchestrator with separate
    adapters for Volume, APV, audio, and shader parameters.
4.  Implement telemetry as event-driven measurements.
5.  Implement the narrative state machine.
6.  Implement object presentation variants.
7.  Implement save/load and mutation audit.
8.  Add UI, content, and polish.
9.  Profile a player build and optimize only the bottleneck.

Code rules: - Use namespaces, serialized private fields, and
`[RequireComponent]` only where appropriate. - Cache component
references in `Awake`/`OnEnable`. - Avoid `FindObjectOfType`/scene-wide
searches in gameplay loops. - Avoid string-based global lookups for
frequently fired events; stable IDs are acceptable at authored
boundaries. - Do not allocate LINQ enumerators, closures, or temporary
collections every frame. - Avoid `Renderer.material`; use
`MaterialPropertyBlock`. - Keep save DTOs separate from
MonoBehaviours. - Keep narrative data in ScriptableObjects where
designers need to author it. - Keep the canonical world state separate
from presentation state. - Add a development-only debug panel for blend,
dependency, profile, narrative state, and last mutation reason.

------------------------------------------------------------------------

# 20. Final architectural recommendation

The best production architecture is not one giant AI script. It is a
small, deterministic game simulation with an authored narrative director
and several presentation adapters.

The AI's intelligence should be expressed through: - What it
remembers. - What it chooses to simplify. - Which uncertainty it
resolves. - Which uncertainty it leaves untouched. - How it responds to
the player's habits. - How carefully it avoids sounding threatening.

For the first vertical slice, do not add live generative AI or Sentis.
The authored system will be more reliable, easier to test, cheaper to
run, and dramatically more controllable. Add local inference only if
playtests show that deterministic behavioral profiles cannot produce the
desired experience.

**The key success metric is not how many objects change. It is whether
the player starts preferring the curated version even after discovering
that it is incomplete.**

------------------------------------------------------------------------

# Appendix A --- Official technical references

1.  Unity 6 release/support: https://unity.com/releases/unity-6
2.  Unity 6.3 LTS announcement:
    https://unity.com/blog/unity-6-3-lts-is-now-available
3.  Unity 6.7 manual: https://docs.unity.com/en-us/engine/6000.7/manual
4.  Unity 6.7 release notes:
    https://unity.com/releases/editor/whats-new/6000.7.0f1
5.  URP Render Graph custom pass:
    https://docs.unity.com/en-us/engine/6000.5/manual/render-pipelines/universal-render-pipeline/customizing-urp/render-graph/write-render-pass
6.  URP Full Screen Pass Renderer Feature:
    https://docs.unity.com/en-us/engine/6000.6/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/renderer-feature-full-screen-pass
7.  APV concepts:
    https://docs.unity.com/en-us/engine/6000.6/manual/lighting-overview/lighting/probevolumes/concept
8.  APV Lighting Scenarios:
    https://docs.unity.com/en-us/engine/6000.6/manual/lighting-overview/lighting/probevolumes/probe-volumes-change-lighting-at-runtime/bakedifferentlightingsetups
9.  GPU Resident Drawer:
    https://docs.unity.com/en-us/engine/6000.5/manual/analysis/graphics-performance-profiling/in-urp/reduce-draw-calls-urp/reduce-rendering-work-on-cpu/gpu-resident-drawer
10. GPU occlusion culling:
    https://docs.unity.com/en-us/engine/6000.6/manual/analysis/graphics-performance-profiling/in-urp/gpu-culling
11. Sentis / AI Inference package:
    https://docs.unity.com/en-us/engine/6000.6/manual/packages-list/packages-all/pack-safe/com-unity-ai-inference
12. Sentis 2.6 manual:
    https://docs.unity.cn/Packages/com.unity.ai.inference%402.6/manual/index.html
13. AudioMixerSnapshot API:
    https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/audio/audiomixersnapshot
14. Volume reference:
    https://docs.unity.com/en-us/engine/6000.5/manual/post-processing-and-full-screen-effects/urp/volumes-landing-page/volume-component-reference

------------------------------------------------------------------------

# Appendix B --- Explicit assumptions and unresolved decisions

Before production code is generated, confirm: - Exact Unity Editor patch
and package lockfile. - Minimum GPU/CPU target. - Whether the game is
keyboard/mouse only at launch. - Whether AI voice is prerecorded,
synthesized offline, or text-only. - Whether the player can save at any
time or only at checkpoints. - Whether the player can always manually
return to Raw Reality. - Whether object alterations are purely visual or
can change collision/gameplay. - Whether the narrative includes multiple
endings beyond the vertical slice.

These are production decisions, not reasons to delay the technical
spike. The graybox can begin with conservative defaults and replace them
after the first playtest.
