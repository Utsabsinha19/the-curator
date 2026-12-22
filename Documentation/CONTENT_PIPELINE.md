# Content & Authoring Pipeline

## 1. Content principles

Content should be authored as data wherever designers need to tune it. Runtime scripts should interpret content, not contain long dialogue strings or room-specific narrative branches.

## 2. Stable IDs

Every interactable, attention target, dialogue entry, mutation, narrative rule and decision must have a stable ID.

Examples:
- `prop.note.desk`
- `prop.photo.table`
- `prop.clock.wall`
- `attention.exit_door`
- `dialogue.curator.first_welcome`
- `mutation.note.reassurance_01`
- `decision.filter_authority`

Do not use display names as save identifiers. Display names may be localized or rewritten.

## 3. ScriptableObject data assets

Suggested assets:
- `InteractableDefinition`
- `DialogueLineDefinition`
- `NarrativeRuleDefinition`
- `BehaviorProfileDefinition`
- `PerceivedObjectDefinition`
- `AudioCueDefinition`
- `PerceptionProfileDefinition`

Keep runtime state outside shared ScriptableObject assets unless the asset is explicitly a runtime-only clone. ScriptableObjects are shared assets and should not accidentally retain player-specific mutable state in the Editor.

## 4. Interactable authoring

Each interactable definition should include:
- Stable ID.
- Display name.
- Interaction range.
- Raw inspection text.
- Curated inspection text.
- Optional audio cue per mode.
- Repeat policy.
- One-shot flag.
- Required narrative flags.
- Events emitted on completion.

## 5. Perceived object authoring

Each perceived object should define:
- Raw transform offset.
- Curated transform offset.
- Visibility per state.
- Material property values per state.
- Optional TMP text per state.
- Minimum dependency threshold.
- Transition duration.
- Look-away requirement.
- Collider policy.
- Reset policy.

Do not serialize a live renderer or scene instance into a content definition. Use scene references on the component and data values in the asset.

## 6. Dialogue authoring

Each line requires:
- Stable ID.
- Text/localization key.
- Optional audio clip.
- Speaker.
- Eligibility conditions.
- Cooldown.
- Priority.
- Subtitle timing or clip association.
- Optional mutation relationship.

Avoid hardcoding dialogue in switch statements.

## 7. Mutation authoring

Each mutation contains:
- Mutation ID.
- Target log entry ID.
- Original text reference.
- Replacement text.
- Earliest eligibility state.
- Dependency/profile condition.
- Look-away duration.
- Cue style.
- One-time policy.
- Debug explanation.

Original content remains immutable.

## 8. Audio asset standards

- Name clips by function and context.
- Keep AI dialogue clean and consistent.
- Avoid excessive loudness differences.
- Use spatial audio only when source position contributes to the experience.
- Keep subtitles aligned with spoken content.
- Record source/license and edit version.

## 9. Localization readiness

- Use stable localization keys.
- Avoid concatenating sentences from fragments.
- Allow text expansion in UI layouts.
- Keep critical text separate from baked textures where possible.
- Keep subtitle timing independent of UI animation.

## 10. Review checklist

- Is the content readable?
- Is the difference between modes intentional?
- Does the change support the narrative theme?
- Is the change discoverable?
- Is there a safe fallback?
- Does it avoid accidental softlock?
- Is the content localized through keys?
- Does it have a stable ID?
