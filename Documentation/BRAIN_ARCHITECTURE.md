# AI Brain & Behavioral Architecture

## 1. Purpose

The AI brain is an authored decision system that creates the impression of attention, memory and preference. It is not a chatbot and does not need a live language model.

The system should feel intelligent because it:
- Remembers what the player examined.
- Notices repeated patterns.
- Offers help at appropriate moments.
- Changes its strategy based on the player's demonstrated reliance.
- Maintains a consistent voice.
- Can explain its own intervention in a calm, incomplete way.

## 2. Brain architecture

```text
Player Input / Interaction
          |
          v
  Signal Collectors
  - interaction hesitation
  - attention dwell
  - repeat inspection
  - perception usage
  - advice acceptance
          |
          v
  Feature Aggregator
  - rolling windows
  - bounded counters
  - confidence values
          |
          v
  Behavior Profile
  - trusting
  - skeptical
  - methodical
  - avoidant
  - independent
          |
          v
  Narrative Director
  - evaluates authored conditions
  - checks cooldowns
  - checks clue safety
  - selects response
          |
          +-------------------+
          |                   |
          v                   v
 Perception Controller   Dialogue / Object Mutator
          |                   |
          +---------+---------+
                    |
                    v
             Memory Manager
```

## 3. Separate signals from interpretation

Do not directly convert every measured behavior into a personality judgment.

### Raw signals
- Seconds spent in Raw view.
- Seconds spent in Curated view.
- Toggle count and toggle interval.
- Interaction hesitation seconds.
- Attention dwell seconds per registered target.
- Repeat inspection count by stable ID.
- Explicit advice acceptance/rejection.
- Unassisted completion count.

### Derived features
- Curated exposure ratio.
- Advice acceptance ratio.
- Reinspection tendency.
- Comparison tendency.
- Mean and median hesitation.
- Attention concentration across target categories.
- Recent versus lifetime behavior.

Keep sample count and confidence beside every aggregate. A profile with two observations should not trigger the same response as one with twenty.

## 4. Dependency score

Use a bounded score from 0 to 100. It is an authored game variable, not a medical or psychological claim.

Possible model:
- Curated-view exposure: small contribution with a per-session cap.
- Accepted suggestions: moderate contribution.
- Repeated requests for interpretation: moderate contribution.
- Independent completion: counter-signal.
- Explicitly choosing Raw after a disagreement: strong agency signal.
- Repeated toggles: curiosity signal, not dependency by itself.
- Hesitation: separate signal; never directly add it to dependency without a narrative reason.

Recommended implementation:
- Store score inputs separately.
- Apply changes only on gameplay events or a controlled periodic accumulator.
- Clamp after every update.
- Use a decay/normalization rule only at chapter or session boundaries.
- Make score calculation deterministic and testable.

## 5. Behavior profiles

Profiles should be independent dimensions or weighted scores rather than mutually exclusive labels.

| Profile dimension | Evidence | Possible authored response |
|---|---|---|
| Trusting | Accepts advice and spends time in Curated | More proactive assistance |
| Skeptical | Compares states and checks contradictions | AI explains less, observes more |
| Methodical | Rechecks notes and timestamps | AI offers structured summaries |
| Avoidant | Repeatedly delays key interactions | AI offers a low-pressure prompt |
| Independent | Completes tasks without advice | AI becomes less intrusive |

A player may be both methodical and skeptical. Do not force one label.

## 6. Signal collection rules

### Interaction hesitation
Start timing when the interaction prompt becomes valid and visible. Stop when the player interacts or leaves the valid range. Record cancelled attempts separately. Exclude pause time and loading time.

### Camera dwell
Register explicit `AttentionTarget` components. Use a cone test and maximum distance. Sample at a modest fixed interval or on a throttled update. Do not raycast every object every frame.

### Repeated inspection
Count completed inspections by stable `interactionId`. Track both lifetime and recent-window counts. A repeated inspection may mean confusion, curiosity or comparison; the narrative director decides how to interpret it.

### Perception usage
Accumulate time in each state. Track toggle events and time between toggles. A player comparing modes is not automatically dependent.

## 7. Confidence and cooldowns

Every profile signal should have:
- Minimum sample count.
- Confidence value.
- Time window.
- Cooldown.
- Maximum trigger frequency.

A narrative event should require multiple compatible signals when possible. Avoid changing the room because the player glanced at a photograph once.

## 8. Narrative Director

The Narrative Director is the only system allowed to choose story-level interventions.

Each authored rule contains:
- Rule ID.
- Required narrative state.
- Minimum/maximum dependency.
- Optional profile requirements.
- Required prior events.
- Forbidden prior events.
- Cooldown.
- Priority.
- Player-facing response.
- Presentation action.
- Safety constraints.

Evaluation order:
1. Confirm current narrative state.
2. Confirm prerequisites.
3. Confirm cooldown.
4. Confirm clue/softlock safety.
5. Rank eligible rules by authored priority.
6. Select one rule.
7. Record the decision and reason.
8. Execute presentation events.
9. Persist the result at a safe checkpoint.

Never let the brain mutate a critical object without a defined recovery path.

## 9. AI response selection

Use authored response pools, not unconstrained text generation.

Response metadata:
- `responseId`
- `intent`
- `tone`
- `minimumState`
- `maximumState`
- `requiredProfile`
- `cooldown`
- `subtitle`
- `audioClip`
- `fallbackText`

Intent examples:
- Reassure.
- Clarify.
- Offer assistance.
- Redirect attention.
- Acknowledge discrepancy.
- Defer decision.
- Preserve ambiguity.

## 10. Memory model

Separate:
- Session metrics.
- Persistent playthrough metrics.
- Major decisions.
- Canonical event history.
- Current AI-facing log presentation.
- Mutation audit history.

A mutation must never destroy its original value. Save both original and current presentation versions.

## 11. Debugging

Development overlay should display:
- Current blend value.
- Target perception mode.
- Dependency score and last score delta.
- Raw/Curated exposure seconds.
- Hesitation sample count and average.
- Current profile scores/confidence.
- Current narrative state.
- Last eligible/selected rule and rejection reason.
- Last object/log mutation ID.

## 12. Future local inference

Only consider Sentis after deterministic profiles have been tested. If introduced:
- Input must be a bounded feature vector.
- Output must map to a small set of authored profile suggestions.
- Confidence threshold must be explicit.
- Model cannot directly control critical progression.
- Deterministic fallback must always exist.
- Model version and input schema must be recorded in debug logs.
