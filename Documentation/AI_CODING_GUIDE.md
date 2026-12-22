# AI Coding Agent & Contributor Guide

## 1. Role

You are contributing to **The Quiet Curator**, a Unity 6 first-person psychological thriller. Follow the project's architecture and design documents. Do not invent a different game or replace the restrained tone with conventional horror tropes.

## 2. Before changing code

1. Read `README.md`.
2. Read the relevant requirements in `PRD.md` and `GDD.md`.
3. Read `TECH_STACK.md` and `SYSTEM_ARCHITECTURE.md`.
4. Inspect the existing project and package lockfile.
5. Confirm exact Editor/package APIs before using them.
6. Identify the system that owns the state being changed.

## 3. Technical rules

- Target the locked Unity 6 Editor version only.
- Use URP APIs, not Built-in Render Pipeline APIs.
- Use Render Graph-compatible APIs for new custom render passes.
- Prefer Full Screen Pass Renderer Feature for the initial fullscreen effect.
- Use the New Input System.
- Use TextMeshPro for diegetic text and UI Toolkit for the HUD.
- Use MaterialPropertyBlock for runtime material properties.
- Keep save DTOs separate from scene objects.
- Do not introduce Sentis unless specifically requested and package compatibility is verified.
- Do not add a custom history buffer without a measured requirement.

## 4. Architecture rules

- PerceptionManager owns BlendValue.
- Adapters consume BlendValue.
- AIInfluenceTracker measures; it does not make narrative decisions.
- NarrativeDirector selects interventions.
- PerceivedObject owns only its local presentation.
- RealityInteractable reports interaction results.
- GameMemoryManager owns persistence.
- DialogueLogMutator preserves original content and audits changes.

Do not bypass these ownership rules for convenience.

## 5. Code quality

- Use namespaces.
- Use private serialized fields.
- Keep MonoBehaviours focused.
- Cache references.
- Avoid per-frame allocations.
- Avoid scene-wide searches in Update.
- Add tests for state logic.
- Log missing required references clearly.
- Fail safely when optional presentation adapters are absent.

## 6. Narrative rules

- The AI is calm, attentive and precise.
- It must be useful before becoming unsettling.
- Do not add threats, taunts, loud glitch spam or arbitrary jumpscares.
- Do not equate hesitation with dependency.
- Never mutate critical text while it is being read.
- Never remove the only route to progression.
- Preserve canonical world state and original text.

## 7. Required output for a coding task

Before editing:
- Summarize the implementation plan.
- List files to create/change.
- Identify API/version assumptions.

After editing:
- List files changed.
- Explain the design.
- Give exact Unity setup steps.
- Give test steps.
- Report any unverified API assumptions.
- Do not claim compilation unless a Unity compile was actually performed.

## 8. Prohibited shortcuts

- Do not generate the entire game in one response.
- Do not create a giant God object.
- Do not add packages without explaining why.
- Do not hardcode long dialogue strings in gameplay scripts.
- Do not use `Renderer.material` repeatedly.
- Do not use legacy Built-in RP shader or rendering APIs.
- Do not claim performance without profiling.
- Do not invent inspector fields or package APIs.

## 9. First implementation task

Build only the technical spike:
1. Create/verify project baseline.
2. Configure URP and Render Graph.
3. Create one fullscreen `_PerceptionBlend` shader.
4. Drive it from a test component.
5. Add two Volume profiles and verify blend behavior.
6. Add two AudioMixer snapshots.
7. Test APV scenario blending in a small test scene.
8. Record exact Editor/package versions and any blockers.

Do not implement the narrative brain until this spike is stable.
