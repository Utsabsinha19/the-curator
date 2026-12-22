# Production Workflow & Team Standards

## 1. Workflow model

Use a small, reviewable, milestone-driven workflow. Build a playable version early. Avoid parallel development of systems whose interfaces are not yet defined.

## 2. Git strategy

Recommended branches:
- `main`: stable, buildable baseline.
- `develop`: integration branch if multiple contributors are active.
- `feature/<short-name>`: isolated feature work.
- `fix/<short-name>`: focused bug fixes.
- `release/<version>`: stabilization branch only when needed.

For a solo developer, `main` plus short-lived feature branches is sufficient.

## 3. Commit conventions

Use concise conventional-style commits:
- `feat(perception): add blend controller`
- `fix(save): recover from invalid json`
- `docs(architecture): clarify event ownership`
- `test(memory): cover schema migration`
- `perf(interaction): throttle attention sampling`

Each commit should represent one coherent change.

## 4. Pull request checklist

- [ ] Compiles in the locked Editor version.
- [ ] No new Console errors.
- [ ] Tests added or updated.
- [ ] No unrelated asset churn.
- [ ] No generated Library/Temp files committed.
- [ ] Performance impact considered.
- [ ] Narrative behavior is reproducible.
- [ ] Documentation updated if architecture changed.
- [ ] Save schema migration considered.

## 5. Unity project rules

- Commit `ProjectSettings`, `Packages/manifest.json`, and `Packages/packages-lock.json`.
- Use text serialization for Unity assets where practical.
- Use Visible Meta Files.
- Use Git LFS for large binary source assets where appropriate.
- Do not commit `Library`, `Temp`, `Obj`, `Logs`, or local build output.
- Keep third-party assets isolated and record license/attribution.
- Avoid renaming or moving assets outside Unity without preserving `.meta` files.

## 6. Scene workflow

- One owner per scene during active editing.
- Use prefabs for reusable interactables and systems.
- Keep lighting bake changes in dedicated commits.
- Do not commit accidental scene-wide serialization churn.
- Validate APV scenario bakes after geometry/probe changes.

## 7. Feature workflow

For each feature:
1. Read the relevant PRD/GDD/architecture requirement.
2. Define the interface and owner.
3. Write acceptance criteria.
4. Implement the smallest playable version.
5. Add tests.
6. Test in a player build when rendering/audio is involved.
7. Profile if it runs every frame.
8. Update docs and decision log.
9. Merge only when the feature has a clear fallback.

## 8. Coding workflow

- Keep MonoBehaviours thin.
- Put reusable calculations in plain C# classes or structs.
- Keep narrative data in ScriptableObjects.
- Avoid global static state where dependency injection or serialized references are simpler.
- Keep public APIs small.
- Use explicit initialization rather than relying on unrelated Awake order.
- Avoid allocations in hot paths.
- Log warnings once for missing optional references.

## 9. AI coding-agent workflow

Before asking an agent to implement a system:
- Provide this documentation pack.
- Provide exact Unity Editor version and package lockfile.
- Specify the one feature to implement.
- Ask it to inspect existing code before editing.
- Require a list of files changed.
- Require compile/test instructions.
- Require no invented Unity API calls.
- Ask it to identify assumptions and unresolved package-specific APIs.

Do not ask an agent to generate the whole game in one prompt.

## 10. Definition of ready

A task is ready when:
- Goal is clear.
- Dependencies are known.
- Owner is identified.
- Acceptance criteria are testable.
- Required assets/data are available.

## 11. Definition of done

A task is done when:
- It meets acceptance criteria.
- It compiles.
- Tests pass.
- No blocker bugs remain.
- It has been tested in its intended context.
- Docs are updated.
- It can be disabled or safely falls back if optional.

## 12. Weekly review

Review:
- Playable build status.
- Blockers.
- Performance measurements.
- Narrative readability.
- Bugs and regression risk.
- Next milestone exit criteria.
- Any decision that should be recorded.
