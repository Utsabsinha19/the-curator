# Product Backlog

Priority definitions:
- **P0:** Required for the vertical slice.
- **P1:** Important polish or reliability.
- **P2:** Later production enhancement.
- **P3:** Optional experiment.

## EPIC 1 — Project foundation

### P0
- [ ] Create Unity project with locked Editor patch.
- [ ] Configure URP and Render Graph.
- [ ] Commit package manifest and lockfile.
- [ ] Configure Git and `.gitignore`.
- [ ] Create project folder structure.
- [ ] Create Windows development build.

Acceptance: clean checkout opens and builds without package errors.

## EPIC 2 — Player foundation

### P0
- [ ] First-person movement.
- [ ] Mouse look.
- [ ] New Input System actions.
- [ ] Focus ray.
- [ ] Interaction prompt.
- [ ] Pause menu.
- [ ] Locked door interaction.

Acceptance: player can navigate apartment and interact with all three props.

## EPIC 3 — Perception

### P0
- [ ] PerceptionManager.
- [ ] Blend target and duration.
- [ ] Player toggle.
- [ ] Force mode.
- [ ] Input lock.
- [ ] Volume adapter.
- [ ] Audio adapter.
- [ ] Shader global parameter.
- [ ] APV scenario spike.

### P1
- [ ] Debug blend overlay.
- [ ] Retargeting edge-case tests.
- [ ] Quality fallback.

Acceptance: one normalized value drives all connected perception outputs.

## EPIC 4 — Interactions

### P0
- [ ] RealityInteractable.
- [ ] Three authored interaction definitions.
- [ ] Raw/Curated text variants.
- [ ] Inspection event.
- [ ] Interaction completion event.

Acceptance: all props return state-dependent content.

## EPIC 5 — Behavioral telemetry

### P0
- [ ] Interaction hesitation.
- [ ] AttentionTarget.
- [ ] Camera dwell.
- [ ] Repeat inspection.
- [ ] Perception exposure.
- [ ] Advice acceptance.
- [ ] Dependency score.
- [ ] Behavior snapshot.

### P1
- [ ] Confidence values.
- [ ] Rolling-window analysis.
- [ ] Telemetry debug panel.

Acceptance: profile signals are bounded, explainable and testable.

## EPIC 6 — Narrative brain

### P0
- [ ] Narrative state machine.
- [ ] Authored rule conditions.
- [ ] Rule cooldown.
- [ ] Trigger priority.
- [ ] Safety gate.
- [ ] AI response pools.

Acceptance: a recorded behavior history reproduces the same authored decision.

## EPIC 7 — World alteration

### P0
- [ ] PerceivedObject transform variants.
- [ ] MaterialPropertyBlock variants.
- [ ] Visibility variants.
- [ ] Collider safety policy.
- [ ] TMP rewrite.
- [ ] Look-away gating.

### P1
- [ ] Additional object-specific cues.
- [ ] Authoring validation tool.

Acceptance: object variants transition and restore without corrupting canonical state.

## EPIC 8 — Memory

### P0
- [ ] Save DTO.
- [ ] JSON persistence.
- [ ] Atomic write.
- [ ] Load validation.
- [ ] Playthrough count.
- [ ] Major decisions.
- [ ] Hesitation aggregate.
- [ ] Mutation audit.

### P1
- [ ] Backup file.
- [ ] Schema migration.
- [ ] Integrity checksum.

Acceptance: save/load survives normal exit, invalid values and a recoverable corrupt file.

## EPIC 9 — Art/audio/UI

### P0
- [ ] Apartment graybox.
- [ ] Raw lighting.
- [ ] Curated lighting.
- [ ] AudioMixer groups and snapshots.
- [ ] TMP diegetic content.
- [ ] UI Toolkit HUD.
- [ ] AI voice or text presentation.

### P1
- [ ] Accessibility settings.
- [ ] Material polish.
- [ ] Spatial audio pass.

Acceptance: two modes are distinguishable without relying on a loud glitch effect.

## EPIC 10 — QA/performance

### P0
- [ ] Edit Mode tests.
- [ ] Play Mode tests.
- [ ] Softlock pass.
- [ ] Save/load pass.
- [ ] Windows build validation.
- [ ] Performance capture.
- [ ] Three ending tests.

### P1
- [ ] External playtest.
- [ ] Bug triage.
- [ ] Performance regression baseline.

Acceptance: 10-minute slice can be completed reliably on target hardware.

## Deferred items

- [ ] Sentis behavioral classifier.
- [ ] Custom temporal Render Graph history.
- [ ] Multiple apartments.
- [ ] Full localization.
- [ ] Controller-specific UI polish.
- [ ] Cloud save.
- [ ] Generative AI dialogue.
