# QA & Test Plan

## 1. Test objectives

- Validate perception transitions.
- Prevent progression softlocks.
- Ensure telemetry is bounded and meaningful.
- Ensure mutations are safe and reproducible.
- Validate persistence and migration.
- Maintain frame-time and memory budgets.
- Confirm intended emotional pacing.

## 2. Test levels

### Edit Mode
Pure calculations, score updates, schema validation, narrative rule eligibility and migration.

### Play Mode
Scene components, interaction flow, object presentation, audio state and perception transitions.

### Build validation
Windows player build, actual input, graphics, save path, frame time and audio.

### Narrative playtest
First-time player observation, trust development, discrepancy discovery and ending comprehension.

## 3. Functional test cases

| ID | Test | Expected result |
|---|---|---|
| PER-01 | Blend from 0 to 1 | Reaches target smoothly |
| PER-02 | Retarget during transition | No jump or stale coroutine |
| PER-03 | Force instant mode | Exact endpoint applied |
| PER-04 | Narrative lock | Player toggle rejected while locked |
| PER-05 | Unlock after sequence | Input restored |
| OBJ-01 | Curated object variant | Correct authored presentation applied |
| OBJ-02 | Return to Raw | Original state restored |
| OBJ-03 | Missing optional renderer | No crash; clear warning |
| OBJ-04 | Text is being read | Mutation is deferred |
| TEL-01 | Interaction hesitation | Correct start/stop interval |
| TEL-02 | Pause during hesitation | Pause time excluded according to policy |
| TEL-03 | Repeat inspection | Stable object ID counter increments |
| TEL-04 | Camera dwell | Only registered targets accrue dwell |
| TEL-05 | Score overflow | Score clamps to 0–100 |
| MEM-01 | Missing save | Safe defaults created |
| MEM-02 | Corrupt save | Backup/recovery path runs |
| MEM-03 | Old schema | Migration succeeds |
| MEM-04 | Invalid numeric value | Value validated/clamped |
| NAR-01 | Rule prerequisites missing | Rule is rejected |
| NAR-02 | Rule cooldown active | Rule is rejected |
| NAR-03 | Critical clue at risk | Intervention is blocked |
| AUD-01 | Snapshot transition | No volume spike |
| AUD-02 | Critical interaction sound | Remains audible in both modes |

## 4. Narrative test matrix

Test these player styles:
- Never toggles perception.
- Always uses Curated when available.
- Always uses Raw.
- Rapidly toggles between modes.
- Inspects every prop repeatedly.
- Ignores one or more props.
- Waits for long periods.
- Completes interactions quickly.
- Leaves the game and resumes from save.

For every style:
- The door remains solvable.
- Critical content remains reachable.
- No mutation occurs while text is actively read.
- The final choice is available.
- AI response does not become repetitive or punitive.

## 5. Performance checks

Capture:
- CPU main thread.
- Render thread.
- GPU time.
- GC allocations.
- Memory usage.
- Fullscreen pass cost.
- APV blend cost.
- Audio transition behavior.

Run on a built player. Record hardware, resolution, quality preset, Editor version and package lockfile hash.

## 6. Comfort checks

- No flashing.
- No aggressive chromatic aberration.
- No sudden volume spike.
- No forced rapid camera movement.
- Grain/bloom can be reduced.
- Subtitles communicate meaningful audio.
- Text remains readable.

## 7. Bug severity

- **Blocker:** Cannot complete slice, data loss, crash, severe comfort issue.
- **Critical:** Major feature broken, major clue inaccessible, repeated softlock.
- **Major:** Incorrect state transition or visible inconsistency.
- **Minor:** Cosmetic issue or non-blocking UI/audio defect.
- **Trivial:** Polish issue with no gameplay impact.

## 8. Release gate

Do not call the slice complete until all blocker/critical issues are closed, all three endings are reachable, save/load works, and the build has been tested outside the Editor.
