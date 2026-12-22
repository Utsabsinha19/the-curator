# Art, Lighting, UI & Audio Direction

## 1. Overall visual identity

The world should feel intimate, lived-in and plausible. The horror emerges from a familiar space being presented with increasing confidence and decreasing ambiguity.

Avoid generic sci-fi corridors, neon cyberpunk, constant holograms and heavy glitch overlays.

## 2. Raw Reality

Visual qualities:
- Cooler white balance.
- Muted saturation.
- Natural material variation.
- Slightly harsher but plausible shadow contrast.
- Subtle grain, optional and adjustable.
- Small signs of wear and age.
- Imperfect alignment and asymmetry.

Audio qualities:
- Low-level building ambience.
- Distant traffic or plumbing.
- Electrical hum.
- Small room reflections.
- Natural foley.

## 3. AI-Curated

Visual qualities:
- Warmer highlights.
- Cleaner midtones.
- Slightly increased clarity.
- Carefully balanced symmetry.
- Soft, restrained bloom.
- Reduced visual clutter.
- More legible labels and text.

Audio qualities:
- Reduced selected ambience.
- Clear AI voice.
- Fewer competing high-frequency details.
- Calm spatial presentation.
- No sudden silence unless authored as a meaningful beat.

## 4. Transition language

The transition should feel like a room being gently adjusted:
- White balance shifts gradually.
- Ambient sound becomes less prominent.
- The AI's voice remains stable.
- Small material or text differences become visible.
- The camera never snaps or shakes without a deliberate accessibility-tested reason.

## 5. Material direction

Use MaterialPropertyBlock for runtime variation where supported by the shader. Define explicit properties and test property IDs. Avoid creating material instances in Update.

Good candidates:
- Slight color tint.
- Smoothness/roughness adjustment.
- Emission intensity.
- A texture or decal swap through a controlled material variant where property-block texture support is appropriate.

Do not rely on changing every material property on every renderer each frame. Apply only when the state changes or when a transition value materially changes.

## 6. Object alteration scale

Preferred changes:
- 2–5 degree rotation.
- Small positional drift.
- Slightly changed text.
- A missing or softened label.
- A photograph with a subtly different crop or background detail.
- A clock/device displaying a plausible but conflicting record.

Avoid:
- Large teleportation.
- Sudden object disappearance in front of the player.
- Collider removal while the player is interacting.
- Random changes that cannot be reproduced.

## 7. UI direction

UI Toolkit is for:
- Minimal interaction prompt.
- Small AI status indicator.
- Pause/settings.
- Optional log interface.

TextMeshPro is for:
- Notes.
- Labels.
- Device displays.
- In-world messages.
- Physical signage.

Do not display a large dependency meter by default. The player should infer the system's interest through behavior and world response.

## 8. AudioMixer design

Groups:
- Master
- Ambience
- RoomTone
- Foley
- Interactables
- AI
- UI

Raw snapshot:
- Keep low-level room tone.
- Retain natural detail.
- Preserve interaction cues.

Curated snapshot:
- Reduce selected ambience buses.
- Keep important interaction sounds.
- Maintain AI speech clarity.
- Avoid an unnaturally dead mix unless intentionally authored.

Use exposed parameters for continuous filter/gain control and snapshots for state transitions.

## 9. Accessibility and comfort

- Grain can be reduced or disabled.
- Bloom can be reduced.
- Subtitles available for AI and meaningful audio cues.
- Text size adjustable.
- Dialogue/ambience volumes separate.
- No required color-only cues.
- Camera motion can be reduced.
- No high-frequency stingers or sudden extreme volume changes.

## 10. Visual QA checklist

- Can the player read all critical text at normal distance?
- Does the Raw/Curated contrast remain subtle but identifiable?
- Are changes noticeable without a UI announcement?
- Do materials remain plausible under both lighting scenarios?
- Does the transition preserve exposure and avoid flashing?
- Does the scene remain comfortable with effects reduced?
