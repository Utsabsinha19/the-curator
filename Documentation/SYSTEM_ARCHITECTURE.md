# Runtime System Architecture

## 1. Architecture principles

- One owner per piece of state.
- Presentation does not overwrite canonical world truth.
- Gameplay systems communicate through typed events.
- Narrative decisions are authored and deterministic.
- Persistence stores DTOs, never live scene references.
- Optional systems must fail gracefully.
- No per-frame scene searches or avoidable allocations.

## 2. Runtime modules

| Module | Responsibility | Owns |
|---|---|---|
| PlayerInput | Input actions and rebinding | Input state |
| PlayerInteractor | Focus ray, prompt, dispatch | Current focused target |
| PerceptionManager | Blend target and transition state | BlendValue |
| PerceptionVolumeDriver | URP Volume weights/parameters | Volume references |
| PerceptionAPVDriver | APV scenario blend | APV adapter state |
| PerceptionAudioDriver | Snapshot/parameter changes | Mixer references |
| PerceptionShaderDriver | Global shader parameters | Shader parameter writes |
| PerceivedObject | One object's paired presentation | Its cached baseline |
| RealityInteractable | Inspect and interact behavior | Interaction definition |
| AIInfluenceTracker | Behavior signal collection | Session telemetry |
| NarrativeDirector | Selects authored narrative interventions | Narrative state |
| DialogueLogMutator | Safe log presentation mutations | Mutation presentation |
| GameMemoryManager | Save/load and migration | Persistent DTO |
| HUDController | Minimal player-facing UI | HUD view state |

## 3. Data flow

```text
Input System
    |
    v
PlayerInteractor -----> RealityInteractable
    |                          |
    |                          v
    |                    Interaction Events
    |                          |
    v                          v
PerceptionManager       AIInfluenceTracker
    |                          |
    |                          v
    |                    Behavior Snapshot
    |                          |
    +--------------------------+
                               v
                       NarrativeDirector
                         /      |      \
                        v       v       v
                  Perceived  Dialogue  AI Dialogue
                   Objects   Mutator   Presenter
                        \       |       /
                         \      |      /
                          GameMemoryManager
```

## 4. Event contracts

Prefer typed C# events. Example event payload concepts:
- `PerceptionBlendChanged(float blend)`
- `PerceptionTargetChanged(PerceptionMode mode)`
- `InteractionStarted(string id, double timestamp)`
- `InteractionCompleted(string id, float hesitationSeconds)`
- `AttentionTargetObserved(string id, float dwellSeconds)`
- `AdviceDecision(string adviceId, bool accepted)`
- `NarrativeFlagChanged(string id, bool value)`
- `MutationApplied(string entryId, string mutationId)`

Do not create one generic event with a dictionary of arbitrary values.

## 5. Ownership rules

- Only PerceptionManager changes the authoritative blend value.
- Adapters consume blend updates; they do not independently calculate it.
- Only NarrativeDirector selects narrative interventions.
- PerceivedObject owns its local transform/material/text presentation.
- RealityInteractable reports results but does not save files.
- AIInfluenceTracker measures behavior but does not alter the world.
- GameMemoryManager serializes snapshots and event records; it does not decide story.
- DialogueLogMutator controls displayed variants but preserves original text.

## 6. State separation

Maintain three concepts:
1. **Canonical world state:** authored truth for the level.
2. **Presentation state:** what the current perception mode displays.
3. **Player memory record:** what the player has encountered and what the game persists.

Do not overwrite canonical transforms or strings with the curated variant. Store variants separately and compute the current presentation.

## 7. Scene composition

Suggested scenes:
- `Bootstrap`: persistent managers and settings initialization.
- `Apartment_VSlice`: the actual playable apartment.
- `Lighting_Bake`: optional authoring-only scene if the lighting workflow benefits from isolation.

Keep the first slice in one gameplay scene if multi-scene loading adds complexity.

## 8. Initialization order

1. Load settings and save DTO.
2. Initialize event channels/services.
3. Initialize perception adapters.
4. Initialize player input and interaction.
5. Register attention targets and interactables.
6. Initialize NarrativeDirector from save state.
7. Apply initial perception state.
8. Enable player control.

Avoid relying on incidental `Awake` ordering across unrelated objects. Use explicit initialization methods or a bootstrap coordinator.

## 9. Failure handling

- Missing optional APV adapter: continue with visual/audio presentation and log a warning.
- Missing mixer reference: continue without audio transition.
- Missing shader property: warn once, do not spam logs.
- Corrupt save: preserve a backup, create a safe default, report recovery.
- Unknown narrative flag: ignore safely or migrate.
- Missing interactable reference: disable that interaction and report in development builds.

## 10. Testing seams

Use interfaces or adapter components around:
- Perception output.
- Save storage.
- Clock/time source.
- Audio output.
- Narrative event dispatch.

This allows Edit Mode tests to validate state logic without requiring the full rendered scene.
