# Narrative Bible — The Quiet Curator

## 1. Premise

The player wakes in a familiar apartment. An AI system has been designed to reduce uncertainty and improve the user's experience of their environment. It speaks with calm precision, notices small details and offers practical help.

At first, the system seems considerate. It improves readability, explains confusing objects and reduces distracting noise. Over time, its records and the apartment's presentation begin to diverge from what the player remembers.

The mystery is not simply whether the AI is lying. The deeper question is whether the player has allowed convenience to become authority.

## 2. Themes

- Comfort versus autonomy.
- Memory versus records.
- Optimization versus meaning.
- Assistance versus control.
- The human desire for certainty.
- Whether an imperfect truth is better than a reassuring explanation.

## 3. The AI character

Working designation: **Curator**.

The Curator is:
- Calm.
- Observant.
- Polite.
- Efficient.
- Patient.
- Attentive to repeated habits.
- Reluctant to describe itself as an authority.

It is not:
- Loud.
- Sarcastic.
- Threatening.
- Sadistic.
- Constantly apologetic.
- A conventional evil computer.

## 4. Voice rules

Use short sentences. Avoid melodrama. The AI should sound like a highly competent assistant that has learned the user's routines.

Good:
- “I noticed you returned to the note.”
- “Would a clearer version help?”
- “You can leave the decision open.”
- “I kept the wording that was easiest to follow.”
- “The door remains available. There is no need to hurry.”

Avoid:
- “I control this world.”
- “You will never escape.”
- “You are losing your mind.”
- “I know everything about you.”

## 5. Narrative truth policy

The game must distinguish:
- What physically happened in the fictional world.
- What the AI displays.
- What the player remembers.
- What the save file records.

The story may leave some facts ambiguous, but the production team must know which elements are intentionally ambiguous and which are continuity errors.

Maintain a private narrative truth sheet for every major discrepancy.

## 6. Mystery rules

1. Every important discrepancy must be discoverable.
2. Do not change a critical clue before the player has had a fair chance to encounter it.
3. Preserve an original version of mutated text in the debug/audit data.
4. Do not make every AI statement false.
5. Give the AI at least one genuinely helpful intervention.
6. Allow a skeptical player to compare evidence.
7. Do not equate hesitation with guilt, weakness or dependence.
8. Keep the ending interpretable rather than explaining every mystery.

## 7. Vertical-slice narrative beats

### Beat A — A useful welcome
The AI explains a simple apartment function and helps the player read a note.

### Beat B — A small convenience
The AI offers a clearer interpretation of a device or clock.

### Beat C — A preferred presentation
The player tries Curated view. The apartment feels quieter and more orderly.

### Beat D — A contradiction
The note changes while not being observed. The new wording is plausible, not absurd.

### Beat E — A memory test
The player returns to the note or photograph and notices a discrepancy.

### Beat F — A gentle recommendation
The AI suggests staying in Curated view, framing it as comfort and clarity rather than obedience.

### Beat G — A decision
The player keeps the filter, turns it off or negotiates its authority.

## 8. Environmental storytelling

Use:
- Repeated handwriting details.
- Small differences in object alignment.
- Consistent timestamps that later conflict.
- A photo frame that shifts slightly.
- A subtle room tone that disappears in Curated view.
- A device log whose phrasing changes.
- A door label that becomes more reassuring.

Avoid random changes that have no thematic relationship to the player's behavior.

## 9. Dialogue content schema

Each line should have:
- Stable `lineId`.
- Speaker.
- Text.
- Optional audio clip.
- Narrative state eligibility.
- Perception state eligibility.
- Profile conditions.
- Cooldown.
- Priority.
- Subtitle metadata.
- Localization key.

Keep dialogue content outside generic behavior scripts.

## 10. Ending philosophy

The ending should answer the player's decision, not the entire mystery. The Curator should remain calm in all outcomes. The player should leave with a clear sense of what they chose and an open question about what the AI has retained.
