# Architecture Decision Log

Use this file to record decisions that affect architecture, content pipelines or production scope. New entries are appended; do not silently rewrite history.

## ADR-001 — One world, multiple presentations

**Status:** Accepted  
**Decision:** Raw Reality and AI-Curated are presentation variants over one canonical world state.  
**Reason:** Prevents duplicated levels and keeps narrative comparison coherent.  
**Consequences:** Object components must preserve canonical values and apply presentation offsets without overwriting source data.

## ADR-002 — Deterministic brain before local inference

**Status:** Accepted  
**Decision:** Build authored signal aggregation, profile scores and narrative rules before Sentis integration.  
**Reason:** Easier to debug, test, reproduce and tune.  
**Consequences:** AI behavior is initially rules-based. Local inference remains an optional future experiment.

## ADR-003 — Full Screen Pass before custom Render Graph

**Status:** Accepted  
**Decision:** Use URP Full Screen Pass Renderer Feature and Shader Graph for the first perception effect.  
**Reason:** Reduces implementation risk and avoids unnecessary history buffers.  
**Consequences:** Custom Render Graph work requires a demonstrated need and profiling evidence.

## ADR-004 — APV is one lighting contributor

**Status:** Accepted  
**Decision:** APV scenario blending controls baked indirect lighting; separate drivers control direct lights, sky, reflections and emissives.  
**Reason:** APV does not automatically replace the full lighting setup.  
**Consequences:** Lighting QA must test all contributors together.

## ADR-005 — Save data is versioned JSON DTO

**Status:** Accepted  
**Decision:** Persist plain data transfer objects with schema versioning and validation.  
**Reason:** Supports migration, recovery and testability.  
**Consequences:** Do not serialize live MonoBehaviour graphs.

## ADR-006 — Exact Unity patch must be locked

**Status:** Pending project kickoff  
**Decision:** Choose Unity 6.7 only after package/plugin validation; otherwise use a verified Unity 6.3 LTS patch.  
**Reason:** Package compatibility matters more than assuming release lines are interchangeable.  
**Consequences:** Commit ProjectVersion and package lockfile before implementation.

## ADR template

### ADR-XXX — Title
- **Status:** Proposed / Accepted / Rejected / Superseded
- **Date:**
- **Context:**
- **Decision:**
- **Alternatives considered:**
- **Consequences:**
- **Validation required:**
