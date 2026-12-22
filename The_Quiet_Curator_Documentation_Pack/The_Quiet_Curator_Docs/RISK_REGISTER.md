# Risk Register

| ID | Risk | Probability | Impact | Mitigation | Owner |
|---|---|---:|---:|---|---|
| R-01 | Editor/package mismatch | Medium | High | Lock exact Editor and package versions before implementation | Tech lead |
| R-02 | APV scenarios fail to blend | Medium | High | Prove with a tiny test scene before apartment art | Rendering |
| R-03 | Volume stack gives unexpected blend | Medium | Medium | Equal priorities, matching overrides, test in player; fallback to parameter interpolation | Rendering |
| R-04 | Custom Render Graph pass overbuilt | Medium | Medium | Start with Full Screen Pass feature; custom pass only for measured need | Rendering |
| R-05 | GPU Resident Drawer has limited benefit | High | Low | Profile before enabling; keep optional | Performance |
| R-06 | Telemetry misreads player intent | High | High | Keep signals separate from interpretation; confidence and cooldowns | Design |
| R-07 | Narrative changes soft-lock progression | Medium | Critical | Safety gate, canonical state separation, fallback interactions | Gameplay |
| R-08 | Text mutates while being read | Medium | High | Look-away and interaction gating; test focus state | UI/Gameplay |
| R-09 | Save corruption loses progression | Medium | High | Atomic writes, backup, validation and migration | Systems |
| R-10 | Local encryption gives false security | Medium | Medium | Threat-model honestly; do not store sensitive data | Systems |
| R-11 | AI voice becomes repetitive | Medium | Medium | Authored response pools, cooldowns and context tags | Narrative |
| R-12 | Effects cause discomfort | Low/Medium | High | Accessibility controls, no flashing, volume limits and playtests | UX |
| R-13 | Performance regression from fullscreen pass | Medium | Medium | GPU profiling and low-end fallback | Rendering |
| R-14 | Scope creep into generative AI | High | High | Defer until core deterministic loop is proven | Producer |

## Risk review cadence

Review this table at every milestone gate. Update probability and impact after a prototype or test provides new evidence. Critical risks require a named owner and a concrete mitigation task.
