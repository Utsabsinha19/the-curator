# Implementation Roadmap

## Planning assumptions

This roadmap assumes one developer or a small team with Unity experience. The estimates are indicative and should be revised after the first technical spike. Rendering/APV unfamiliarity can extend the schedule.

## Milestone 0 — Project validation

**Goal:** Prove the chosen Editor/package stack.

Tasks:
- Create clean Unity project.
- Lock Editor patch.
- Add URP and required packages.
- Enable Render Graph.
- Create one fullscreen Shader Graph test.
- Test Volume blend.
- Bake two APV scenarios.
- Test AudioMixer snapshots.
- Make Windows development build.

Exit criteria:
- No package resolution errors.
- Perception test runs in a player build.
- APV and audio transitions are reproducible.
- Exact package versions are committed.

## Milestone 1 — Graybox gameplay

Tasks:
- First-person movement and look.
- New Input System actions.
- Focus ray and interaction prompt.
- Three placeholder interactables.
- Locked door.
- Basic pause/settings.

Exit criteria:
- Player can explore and interact.
- No softlock.
- Interaction events are emitted correctly.

## Milestone 2 — Perception foundation

Tasks:
- PerceptionManager.
- Volume driver.
- Shader driver.
- Audio driver.
- APV driver.
- Force mode and input lock.
- Debug blend display.

Exit criteria:
- One blend value controls all adapters.
- Mid-transition retargeting is stable.
- Optional missing adapters fail gracefully.

## Milestone 3 — Behavioral telemetry

Tasks:
- Interaction hesitation.
- Attention targets.
- Repeat inspection.
- Perception exposure time.
- Advice acceptance.
- Behavior snapshot.
- Dependency score.

Exit criteria:
- Metrics are bounded.
- Pause/loading behavior is correct.
- Debug panel shows signal values.
- Tests cover edge cases.

## Milestone 4 — Narrative brain

Tasks:
- Narrative state machine.
- Rule conditions and cooldowns.
- Behavior profile evaluation.
- AI response selection.
- Safe trigger validation.

Exit criteria:
- Same input history reproduces the same rule selection.
- No random critical progression.
- Debug logs explain every intervention.

## Milestone 5 — World alteration and memory

Tasks:
- PerceivedObject.
- Transform/material/text variants.
- Look-away gating.
- Dialogue mutation audit.
- Save DTO and atomic persistence.
- Schema migration.

Exit criteria:
- Original presentation can be restored.
- Text never changes while being read.
- Save/load retains major decisions.
- Mutations are reproducible.

## Milestone 6 — Content and polish

Tasks:
- Apartment art pass.
- Lighting scenarios.
- Audio mix.
- UI Toolkit presentation.
- Diegetic text.
- Accessibility options.
- Final 10-minute pacing.

Exit criteria:
- A first-time player understands the core loop.
- AI feels helpful before unsettling.
- The final choice is legible.

## Milestone 7 — QA and performance

Tasks:
- Edit Mode tests.
- Play Mode tests.
- Full playthrough matrix.
- Save corruption/recovery.
- Minimum hardware profiling.
- Frame-time capture.
- Fix softlocks and readability issues.

Exit criteria:
- No blocker bugs.
- Agreed performance target met on test hardware.
- All endings reachable.
- Build can be handed to external playtesters.

## Critical path

Editor/package lock → rendering/lighting spike → graybox interaction → perception manager → telemetry → narrative director → object mutation → save/load → art/audio polish → QA.

Do not build Sentis integration or a custom temporal Render Graph system on the critical path.
