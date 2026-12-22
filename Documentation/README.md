# THE QUIET CURATOR — Project Documentation Hub

**Project:** The Quiet Curator (working title)  
**Document set:** Production planning pack  
**Engine target:** Unity 6, URP, Render Graph  
**Primary platform:** Windows PC  
**Status:** Pre-production / vertical-slice planning

## Document index

| File | Purpose |
|---|---|
| `PRD.md` | Product requirements, scope, acceptance criteria and vertical slice |
| `GDD.md` | Game design, player loop, mechanics, pacing and endings |
| `TECH_STACK.md` | Engine, packages, rendering, lighting, audio, input and platform decisions |
| `BRAIN_ARCHITECTURE.md` | AI behavior model, dependency, telemetry, narrative decision logic |
| `SYSTEM_ARCHITECTURE.md` | Runtime modules, ownership, interfaces, event contracts and data flow |
| `NARRATIVE_BIBLE.md` | Story premise, themes, characters, tone, dialogue rules and environmental storytelling |
| `ART_AUDIO_DIRECTION.md` | Visual language, lighting, materials, soundscape and accessibility direction |
| `WORKFLOW.md` | Team workflow, Git, Unity project workflow, coding and review standards |
| `IMPLEMENTATION_ROADMAP.md` | Milestones, dependencies, deliverables and exit gates |
| `QA_TEST_PLAN.md` | Functional, performance, narrative and save/load test plans |
| `CONTENT_PIPELINE.md` | Scene, prefab, ScriptableObject, text and audio authoring standards |
| `BACKLOG.md` | Prioritized epics, user stories and acceptance criteria |
| `RISK_REGISTER.md` | Technical, production, narrative and player-comfort risks |
| `DECISION_LOG.md` | Architecture decision records and unresolved decisions |
| `AI_CODING_GUIDE.md` | Instructions for coding agents and human contributors |

## Source of truth

1. `DECISION_LOG.md` records decisions that supersede older assumptions.
2. `TECH_STACK.md` defines the locked Editor/package baseline.
3. `SYSTEM_ARCHITECTURE.md` defines runtime ownership and dependencies.
4. `PRD.md` defines product scope and acceptance.
5. Other documents explain how those decisions are implemented or authored.

When a decision changes, update the decision log and the affected documents in the same pull request.

## Important production note

This pack is a detailed design and implementation specification. It is not a claim that all proposed APIs have already been compiled in a Unity project. Before implementation, lock the exact Unity Editor patch and package versions, then validate package-specific APIs against that installation. Do not invent or copy API signatures from a different Unity release.

## Suggested repository layout

```text
TheQuietCurator/
├── Assets/
│   └── _Project/
├── Packages/
├── ProjectSettings/
├── Documentation/
│   ├── README.md
│   ├── PRD.md
│   ├── GDD.md
│   ├── TECH_STACK.md
│   ├── BRAIN_ARCHITECTURE.md
│   ├── SYSTEM_ARCHITECTURE.md
│   ├── NARRATIVE_BIBLE.md
│   ├── ART_AUDIO_DIRECTION.md
│   ├── WORKFLOW.md
│   ├── IMPLEMENTATION_ROADMAP.md
│   ├── QA_TEST_PLAN.md
│   ├── CONTENT_PIPELINE.md
│   ├── BACKLOG.md
│   ├── RISK_REGISTER.md
│   ├── DECISION_LOG.md
│   └── AI_CODING_GUIDE.md
├── .gitignore
└── README.md
```
