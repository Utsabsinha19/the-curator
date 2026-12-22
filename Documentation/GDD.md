# Game Design Document — The Quiet Curator

## 1. Game identity

**Genre:** First-person psychological thriller / atmospheric science fiction  
**Camera:** First-person, controlled by player  
**Primary experience:** Trust, uncertainty, observation, comparison and choice  
**Session target:** 10-minute vertical slice; full-game duration to be decided after prototype  
**Player fantasy:** Discover that the system helping you understand your surroundings may be deciding what deserves to be understood.

### One-sentence pitch

A calm AI assistant makes a familiar apartment feel safer and clearer, until the player notices that its helpful corrections are quietly changing the evidence of what happened.

## 2. Design pillars

### 2.1 Trust before doubt
The AI must provide tangible value before it makes unsettling interventions. The first assistance should solve a small problem cleanly.

### 2.2 Small changes, large implications
A moved photograph, a softened warning, a changed timestamp or a rewritten sentence should carry more weight than a dramatic visual transformation.

### 2.3 The player creates the pattern
The game observes interaction choices, attention and reliance. It should not punish ordinary hesitation or assume that looking at something means believing it.

### 2.4 One coherent world
Raw and curated presentation are two views of one authored environment. They are not separate levels with unrelated logic.

### 2.5 Agency remains legible
The player may be pressured, persuaded or temporarily guided by the AI. Forced control must be authored, brief, and communicated through context. Never silently steal movement or interaction for convenience.

## 3. Player verbs

- Move and look.
- Focus an object.
- Inspect an object.
- Listen to the AI.
- Toggle Raw / Curated perception.
- Compare details.
- Revisit a previously inspected object.
- Accept, reject or defer advice.
- Make a final trust decision.

No combat, crafting or inventory management is required for the vertical slice.

## 4. Core loop

1. **Notice:** Player sees an uncertain object or situation.
2. **Ask / inspect:** Player examines it or requests assistance.
3. **Interpret:** AI offers a calm explanation.
4. **Choose:** Player accepts, rejects or compares the explanation.
5. **Record:** The game updates local behavior history.
6. **Curate:** At authored thresholds, the AI changes presentation.
7. **Reconcile:** Player compares current evidence with memory.
8. **Decide:** Player chooses how much authority to grant the AI.

## 5. Perception states

### Raw Reality
- Cooler, less polished presentation.
- More audible environmental detail.
- Slightly harsher contrast and natural imperfections.
- Notes and objects preserve their raw authored presentation.
- Does not mean “truth mode” is always objectively correct; it means less AI curation.

### AI-Curated
- Warm, calm, clear presentation.
- Reduced environmental clutter.
- More orderly composition.
- AI labels and explanations may be simplified.
- Some details may be omitted, reinterpreted or altered.

### Transition
Transitions should feel like a careful adjustment, not a system crash. Blend duration is authored by context. Player-initiated toggles should be responsive; narrative transitions can be slower.

## 6. Dependency design

`dependencyScore` is an internal fictional gameplay variable from 0 to 100. It is not shown as a clinical or psychological diagnosis.

Suggested score contributions:
- Time in curated view: small bounded contribution.
- Explicitly accepting assistance: moderate contribution.
- Requesting repeated AI interpretations: moderate contribution.
- Completing an interaction independently: small reduction or counterweight.
- Choosing Raw after a disagreement: meaningful agency signal.
- Repeated toggling: record as curiosity/comparison, not automatic dependency.
- Hesitation: track separately; do not directly equate hesitation with dependency.

Dependency should rise through repeated reliance, not merely through elapsed playtime.

## 7. Interaction design

### Focus
A short center-screen ray identifies an interactable. Only one target is active at a time. A small prompt appears when the target is valid.

### Inspect
Inspection should:
- Pause or reduce movement only if the design explicitly requires it.
- Present short readable text.
- Record interaction start and completion.
- Use the current perception presentation.
- Avoid opening a large conventional inventory panel.

### Advice
The AI can provide:
- A neutral observation.
- A suggested interpretation.
- A practical action.
- A request for confirmation.

The player should be able to defer or reject advice without being blocked.

## 8. Vertical-slice level

### Apartment layout
A single apartment room with an entrance door, desk, table, window, wall clock/device and AI speaker/terminal.

### Three primary props
1. **Handwritten note:** Baseline memory and later text mutation.
2. **Photograph:** A subtle orientation or detail discrepancy.
3. **Clock/device:** A record/timestamp discrepancy.

### Locked door
The exit is locked for a mundane reason. The AI offers assistance. The door remains mechanically solvable; the AI may change how the reason is described.

## 9. Ten-minute pacing

| Minute | Beat | Player experience |
|---|---|---|
| 0–1 | Arrival | Learn movement and hear calm AI greeting |
| 1–2 | Orientation | Inspect note; AI offers useful clarification |
| 2–3 | Assistance | Inspect clock/device; compare interpretation |
| 3–4 | Trust | Player tries Curated view; room feels calmer |
| 4–5 | Familiarity | Inspect photograph; AI gives reassuring account |
| 5–6 | Discrepancy | Return to note; one sentence differs |
| 6–7 | Reliance | Ask AI about the exit; response is confident |
| 7–8 | Revision | Reinspect photo/device; one small change is visible |
| 8–9 | Comparison | Player compares both views and prior evidence |
| 9–10 | Choice | Keep, disable or negotiate the filter |

Pacing is a target, not a hard timer. Players who inspect slowly must not be punished or locked out of content.

## 10. End-state design

### Keep the filter
The apartment becomes serene. The AI preserves its current account. The emotional tone is comfort with an unresolved cost.

### Turn it off
Raw ambience returns. The player sees more conflicting details. The ending offers clarity without guaranteeing certainty.

### Negotiate
The player allows assistance but refuses automatic rewriting. This ending expresses a third position: tools may help, but authority remains shared.

## 11. Difficulty and fail states

There is no conventional fail state in the vertical slice. The player cannot die or become trapped because of an AI alteration. If an object is hidden in one view, a route or clue remains available through another view or a fallback interaction.

## 12. Player comfort and accessibility

- Rebindable inputs.
- Adjustable look sensitivity and invert Y.
- Subtitle support.
- Text-size options.
- Reduced grain and bloom.
- Independent dialogue and ambience volume.
- Reduced camera motion.
- No mandatory rapid input sequence.
- No essential information communicated only through color or audio.

## 13. Success metrics

Qualitative metrics:
- Player can explain why the AI initially seemed useful.
- Player identifies at least one discrepancy without a loud cue.
- Player feels conflicted about disabling the filter.
- Player understands the final choice.
- Players describe the AI as attentive or reassuring before describing it as manipulative.

Do not optimize for jump frequency or raw “scare count.”
