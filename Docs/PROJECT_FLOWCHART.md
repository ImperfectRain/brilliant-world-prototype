# Standalone Systemic RPG — Complete Project Flowchart

## Purpose

## Document Role and Connections

**Status:** Canonical unless marked provisional.  
**Role:** Human-readable dependency spine and build-order overview.

**Owns:** major causal dependencies, validation gates, phase ordering.

**Depends on:** `PROJECT_DOCUMENT_MAP.md`, subsystem contracts, `IMPLEMENTATION_ROADMAP.md`.

**Feeds:** planning and agent navigation; it does not replace subsystem specifications.

**Navigation rule:** This file owns the subjects above. Other documents may summarize them, but implementation details should link back here rather than fork a second definition. See `PROJECT_DOCUMENT_MAP.md` for the full dependency graph.


This is the implementation-facing dependency map for the current design corpus. The accompanying SVG is the canonical visual map; this document explains the same dependency structure in a form that can live in the design repository.

**Arrow meaning:** `A → B` means B depends on, consumes, constrains, or is enabled by A. It does not always mean A must be feature-complete before B can be prototyped.

## Master dependency spine

```mermaid
flowchart TD
 A[Product Thesis + Constitution] --> B[Deterministic Core + Simulation Lab]
 B --> C[Ontology + Stable IDs + Tags + Provenance]
 C --> D[Universal Actions + Physical World + Relative Checks]
 D --> E[Attributes Skills Crafting Basic Combat]
 E --> F[Epistemic Pipeline]
 F --> G[Relationships Goals NPC Autonomy]
 G --> H[Importance + Simulation LOD]
 H --> I[Situations Storylets Salience Dialogue Knowledge UI]
 I --> J[Prototype A: Thesis Gate]
 J --> K[Economy Ecology Institutions Culture History Calamity]
 K --> L[Procedural Variance + Purpose-First Spatial Generation]
 L --> M[Trajectory Divergence + Pressure Arcs + Succession]
 M --> N[Prototype B: Character Divergence]
 N --> O[Prototype C: Longitudinal World]
 O --> P[Content Multiplication]
 P --> Q[Mythic / Continuing-World Play]
```

## Runtime causal spine

```mermaid
flowchart LR
 W[World State] --> A[Affordances / Pressures]
 A --> G[Actor Goals]
 G --> X[Actions]
 X --> E[Authoritative Events]
 E --> O[Observations]
 O --> B[Beliefs / Claims]
 B --> G
 E --> S[Situations]
 S --> P[Pressure Arcs]
 P --> H[Historical Consequences]
 H --> W
```

## Epistemic spine

```mermaid
flowchart LR
 T[World Truth / Event] --> O[Observation]
 O --> M[Memory / Interpretation]
 M --> C[Claim]
 C --> B[Recipient Belief]
 T --> E[Evidence]
 E --> B
 B --> A[Action]
 A --> T2[New World Event]
```

## Character progression spine

```mermaid
flowchart TD
 A[Attributes] --> C[Relative Affordances]
 B[Skills] --> C
 C --> D[Meaningful Use]
 D --> E[Growth]
 E --> F[Emergent Archetype]
 F --> G[World Recognition / Feedback]
 G --> H[Teachers Institutions Techniques Risks]
 H --> D
 E --> I[Calculated Level]
 J[Fame] --> I
 O[Origin Asymmetry] --> T[Trajectory Divergence]
 W[World Asymmetry] --> T
 E --> T
 T --> F
```

## Procedural world spine

```mermaid
flowchart TD
 V[Variance Contract] --> H[World History / Geography / Resources]
 H --> P[Place Purpose / Pressure]
 P --> S[Semantic + Functional Graph]
 S --> G[Gameplay Topology]
 G --> A[Authored Spatial Pieces]
 A --> C[Generate Several Candidates]
 C --> Q[Validate / Score]
 Q -->|repair| R[Local Repair]
 R --> Q
 Q -->|best valid| Z[Persistent Site]
 Z --> M[Additive Structural Mutation]
 M --> N[New Affordances / Pressures]
 N --> P
```

## Narrative interpretation spine

```mermaid
flowchart TD
 E[Events] --> S[Situation Recognition]
 B[Beliefs / Claims] --> S
 V[Evidence] --> S
 R[Relationships] --> L[Storylets]
 S --> L
 L --> A[Valid Actions / State Changes]
 S --> P[Pressure Arcs]
 P --> N[Salience / Conservation]
 N --> M[Missed-Event Transformation]
 M --> H[History / Aftermath]
 S --> K[Knowledge UI]
 B --> K
 V --> K
```

This flowchart describes capability phases and design gates. The [agentic roadmap](roadmap/README.md) owns executable prerequisites and work status. The [full-game roadmap](roadmap/FULL_GAME.md) connects those capabilities to production, beta and launch gates.

## Core experiential loops

**Adventure:**  
`Town → notice possibilities → prepare → venture → become distracted → discover → act → return with materials / knowledge / relationships / problems → world reacts`

**Ordinary life:**  
`adventure → return → repair → socialize → experiment → decorate → hear news → prepare → leave`

The second loop is not side content. It provides attachment, pacing, preparation, home identity, economic participation, relationships, and contrast that makes later disruption meaningful.

# Build phases

## P0 — Preproduction
Maintain the Constitution, ontology, architecture, Simulation Lab contract, BQ research ledger, and unresolved system specifications. The most important still-open Phase-1 document is the exact `COMBAT_AND_TIME_MODEL.md`.

## P1 — Systemic Character Sandbox
Build deterministic core, local world, movement, objects, universal actions, attributes, skills, relative checks, inventory/equipment, semantic tags/materials, component crafting, and basic combat.

## P2 — Epistemic Sandbox
Build events, observations, memories, claims, beliefs, evidence, provenance, information transfer, lying/distortion, and causal epistemic debugging.

## P3 — Agent Sandbox
Build relationships/preferences, goals, bounded planning, NPC autonomy, Importance, LOD, coarse actions, and fine/coarse equivalence tests.

## P4 — Narrative Sandbox
Build situation recognition, storylets, salience, dialogue semantics, topic interaction, diegetic information carriers, and Knowledge UI.

## P5 — Thesis Vertical Slice
Integrate Prototype A. Do not broaden the game until the first thesis gate passes.

## P6 — World Sandbox
Build economy/resource circulation, ecology, institutions, culture, travel, history, calamities, and purpose-first procedural sites.

## P7 — Replayability / Longevity
Formalize and implement the Procedural Variance Contract, trajectory divergence, archetype feedback, pressure arcs, missed-event transformation, structural settlement history, succession/continuity, and companion doctrine. Run Prototype B and Prototype C.

## P8 — Content Multiplication
Only after the core, divergence, and longitudinal gates succeed: expand weapon disciplines, skills, creatures, materials, recipes, cultures, peoples, biomes, settlements, dungeons, and storylets.

## P9 — Mythic / Continuing World
Add structural late-game problems, exceptional teaching/founding, campaign artifacts, post-mortal progression, calamity/concept manipulation, divine systems, retirement into simulation, and same-world successor characters.

# Validation gates

## Gate A — Thesis Prototype
Prove that one tiny world can create a causally valid, understandable, variable, reproducible story that feels authored despite its exact sequence being unplanned.

## Gate B — Character Divergence
Prove that different competent characters in the same world reach materially different hour-20 builds, relationships, opportunities, and solutions rather than converging on one dominant route.

## Gate C — Longitudinal World
Prove that long simulation does not collapse into economic inflation, ecological failure, rumor saturation, universal knowledge, settlement homogenization, omnicompetent actors, or one dominant strategy.

# Missing specifications that should exist before broad content expansion

1. `COMBAT_AND_TIME_MODEL.md`
2. `CHARACTER_TRAJECTORY_AND_REPLAYABILITY.md`
3. `LONG_TERM_PROGRESSION_AND_ENDGAME.md`
4. `ECONOMY_AND_RESOURCE_CIRCULATION.md`
5. `WORLD_CONTINUITY_AND_SUCCESSION.md`
6. `PROCEDURAL_VARIANCE_CONTRACT.md`
7. `LONGITUDINAL_SIMULATION_TESTS.md`

# Source traceability

This flowchart synthesizes rather than replaces:

- `Standalone_Systemic_RPG_Draft_Design_Bible.md`
- `DESIGN_CONSTITUTION.md`
- `THESIS_PROTOTYPE.md`
- `SIMULATION_ONTOLOGY.md`
- `ACTION_SYSTEM.md`
- `EPISTEMIC_MODEL.md`
- `SIMULATION_LOD.md`
- `KNOWLEDGE_UI.md`
- `BQ_TO_STANDALONE_LESSONS.md`
- `PROCEDURAL_PLACES_AND_SETTLEMENTS.md`
- `REPLAYABILITY_LONGEVITY_DESIGN_AUDIT.md`

The design Bible's original six-generation plan remains the backbone, but the audit adds mandatory replayability/longevity work and two later validation programs before content multiplication. The spatial research adds a hard semantic-causality → gameplay-topology → physical-realization dependency. BQ remains an empirical research input, not the standalone codebase.

# Canonical ordering rule

When implementation order is ambiguous, prefer:

1. doctrine and invariants;
2. stable ontology and deterministic substrate;
3. universal actions and physical embodiment;
4. epistemic causality;
5. agents and LOD;
6. narrative interpretation and player legibility;
7. integrated thesis proof;
8. world-scale causal systems;
9. replayability/longevity validation;
10. content multiplication;
11. mythic and continuing-world systems.

The project should grow through **integrated proofs**, not by independently completing every envisioned subsystem.

## Added Core Simulation Spine — 2026-09-01

Before the playable phase sequence, implementation should prove a headless world simulation foundation:

```text
S00 Deterministic Kernel
 → S01 Ontology / Serialization
 → S02 Geography / Travel Graph
 → S03 Resource Extraction
 → S04 Settlement Stocks
 → S05 Economic Cohorts
 → S06 Production + Consumption
 → S07 Economic LOD / Conservation
 → S08 Trade / Shipments
 → S09 Ownership / Institutions
 → S10 Actors + Partial Knowledge
 → S11 Bounded Goals + Shared Actions
 → S12 Transport Concretization
 → S13 Minimal Ecology
 → S14 Historical Anchors
 → S15 Situation / Pressure Recognition
 → S16 SimLab
 → S17 Monte Carlo
 → S18 Succession
 → S19 PlayerProxy
 → S20 Gameplay Replay
```

See `IMPLEMENTATION_ROADMAP.md` for milestone contracts.

### Economy causal spine

```text
WORLD RESOURCES
→ Resource Access
→ Production Capacity
→ Commodity Stocks
↔ Consumption / Demand
↔ Trade Network
→ Availability / Delivered Cost / Price
→ Actor + Institution Decisions
→ Production / Consumption / Trade Events
→ Depletion / Infrastructure / Relationships / History
→ WORLD RESOURCES
```

Resolution overlays this spine:

```text
Importance / relevance
→ E0 Region ↔ E1 Settlement ↔ E2 Cohort ↔ E3 Actor ↔ E4 Embodied
```

### Replayability causal spine

```text
World parameters
→ possibility ecology
→ meaningful presences + absences
→ institutions / knowledge / trade / teachers
→ opportunity asymmetry
→ character trajectory
→ world recognition + consequences
→ historical possibility space changes
```
