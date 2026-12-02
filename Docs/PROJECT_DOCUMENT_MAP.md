# Project Document Map

## Purpose

This file is the navigation layer for the standalone systemic RPG design corpus. It tells humans and coding agents **where a subject is owned, what it depends on, and what it feeds**.

The corpus is intentionally modular. Files may grow naturally as systems are proven. Avoid creating a new document merely because a topic can be separated; create one when the topic has enough independent rules, invariants, tests, or implementation decisions to deserve an owner.

## Authority Order

When two documents appear to conflict, use this order:

1. `DESIGN_CONSTITUTION.md` — hard product and architecture laws.
2. Dedicated subsystem contract — canonical implementation-facing definition for that subject.
3. `IMPLEMENTATION_ROADMAP.md` — technical milestones and evidence gates. The agentic roadmap owns executable dependencies and status.
4. `THESIS_PROTOTYPE.md` — integrated prototype scope and acceptance criteria.
5. `Standalone_Systemic_RPG_Draft_Design_Bible.md` — broad synthesis and rationale.
6. `REPLAYABILITY_LONGEVITY_DESIGN_AUDIT.md` and research strategy files — findings/rationale that may be promoted into canonical subsystem docs.
7. `standalone_rpg_design_thread_transcript.md` — archival rationale only.

A later dedicated subsystem document may refine the Design Bible without being a contradiction. A subsystem document may **not** violate the Constitution without an explicit design revision.

## Foundational Dependency Spine

```text
DESIGN_CONSTITUTION
        ↓
SIMULATION_ONTOLOGY
        ↓
Determinism + IDs + time + events + serialization
        ↓
ACTION_SYSTEM ←→ COMBAT_AND_TIME_MODEL
        ↓
EPISTEMIC_MODEL
        ↓
SIMULATION_LOD
        ↓
Actors / relationships / goals / institutions
        ↓
ECONOMY_AND_RESOURCE_CIRCULATION
        ↓
World continuity / ecology / history / procedural variance
        ↓
Situations / salience / dialogue / KNOWLEDGE_UI
        ↓
THESIS_PROTOTYPE
        ↓
Character divergence + longitudinal validation
        ↓
Content multiplication + long-term progression
```

The [agentic roadmap](roadmap/README.md) owns the executable task sequence and work status.

## Subject Ownership Matrix

| Subject | Canonical owner | Important dependencies | Primary consumers |
| --- | --- | --- | --- |
| Product thesis / hard laws | `DESIGN_CONSTITUTION.md` | validated design decisions | all files |
| Whole-game overview | `Standalone_Systemic_RPG_Draft_Design_Bible.md` | all accepted design | humans, onboarding |
| Entity vocabulary / identity | `SIMULATION_ONTOLOGY.md` | Constitution | all simulation |
| Actions / effects / observability | `ACTION_SYSTEM.md` | Ontology | combat, economy, AI, crime |
| Continuous time / ATB / scheduling | `COMBAT_AND_TIME_MODEL.md` | Actions, Ontology | embodied play, scheduler |
| Truth / beliefs / claims / evidence | `EPISTEMIC_MODEL.md` | Ontology, Actions | AI, crime, economy, dialogue |
| Importance / coarse-fine equivalence | `SIMULATION_LOD.md` | Ontology, Actions | actors, economy, ecology, history |
| Material economy / trade / prices | `ECONOMY_AND_RESOURCE_CIRCULATION.md` | LOD, Actions, Ontology, institutions | settlements, crafting, situations |
| Replayability / character divergence | `CHARACTER_TRAJECTORY_AND_REPLAYABILITY.md` | progression, variance, world | generation, archetypes, builds |
| Long-term power / mythic horizons | `LONG_TERM_PROGRESSION_AND_ENDGAME.md` | trajectory, institutions, metaphysics | character progression |
| Succession / retirement / historical continuity | `WORLD_CONTINUITY_AND_SUCCESSION.md` | LOD, epistemics, economy | long runs, continuing worlds |
| World-to-world optimization variance | `PROCEDURAL_VARIANCE_CONTRACT.md` | economy, ecology, culture, history | world generation, replayability |
| Places / settlement morphology / topology | `PROCEDURAL_PLACES_AND_SETTLEMENTS.md` | variance, economy, history | world generation |
| Regional and local world realization | [World realization](WORLD_REALIZATION.md) | procedural places, actions, persistence | region, town and dungeon generation |
| Playable mechanics and Godot integration | [Gameplay foundation](GAMEPLAY_FOUNDATION.md) | time, actions, knowledge, resolution | player intents, NPC relevance, UI |
| Save slots and data lifecycle | [Persistence and data](PERSISTENCE_AND_DATA.md) | ontology, generation, resolution | Core snapshots, storage, scaling |
| Content definitions and crafting execution | [Content and crafting](CONTENT_AND_CRAFTING.md) | items, materials, economy, actions | item catalog, recipe tools, inventory |
| Player knowledge / situation graph UI | `KNOWLEDGE_UI.md` | epistemics | UI, dialogue, investigation |
| Playable thesis proof | `THESIS_PROTOTYPE.md` | core simulation + narrative | Gate A |
| Simulation MVP gates and scope | `IMPLEMENTATION_ROADMAP.md` | all core contracts | coding agents |
| Full-game production scope and gates | [Full-game roadmap](roadmap/FULL_GAME.md) | design contracts and evidence gates | reviewers and coding agents |
| Executable work, dependencies and status | [Agentic roadmap](roadmap/README.md) | design contracts and gates | coding agents |
| Long-run validation | `LONGITUDINAL_SIMULATION_TESTS.md` | all simulated systems | SimLab / CI |
| BQ empirical evidence | `BQ_TO_STANDALONE_LESSONS.md` | BQ runtime | design revisions |
| Replayability audit rationale | `REPLAYABILITY_LONGEVITY_DESIGN_AUDIT.md` | prior corpus | promoted subsystem docs |
| Dependency overview | `PROJECT_FLOWCHART.md` | project map + roadmap | planning |
| Agent execution procedure | `AGENT_WORKFLOW.md` | Constitution, map, roadmap | coding agents |
| Historical conversation rationale | `standalone_rpg_design_thread_transcript.md` | conversation | archival reference |

## Cross-System Connection Index

### Actors

`SIMULATION_ONTOLOGY.md` defines Actor identity. `ACTION_SYSTEM.md` defines what actors can do. `EPISTEMIC_MODEL.md` constrains what they know. `SIMULATION_LOD.md` controls fidelity. `CHARACTER_TRAJECTORY_AND_REPLAYABILITY.md` governs how repeated development becomes identity. `WORLD_CONTINUITY_AND_SUCCESSION.md` governs aging, death, retirement, and handoff.

### Towns and Settlements

Settlement identity begins in `SIMULATION_ONTOLOGY.md`. Material viability and trade are owned by `ECONOMY_AND_RESOURCE_CIRCULATION.md`. World-to-world asymmetry is owned by `PROCEDURAL_VARIANCE_CONTRACT.md`. Physical morphology is owned by `PROCEDURAL_PLACES_AND_SETTLEMENTS.md`. Historical persistence and structural change are owned by `WORLD_CONTINUITY_AND_SUCCESSION.md`.

### Economy

Economic quantities are authoritative world state. Actor/cohort resolution follows `SIMULATION_LOD.md`; work/trade/transfer are actions under `ACTION_SYSTEM.md`; economic information is subject to `EPISTEMIC_MODEL.md`; geographic resource access and settlement realization connect to `PROCEDURAL_PLACES_AND_SETTLEMENTS.md`; world-to-world scarcity and meaningful absence feed `PROCEDURAL_VARIANCE_CONTRACT.md`.

### Narrative

World events are not quests by themselves. Events create observations and beliefs through `EPISTEMIC_MODEL.md`; persistent pressures/situations are recognized from authoritative state; `KNOWLEDGE_UI.md` projects the character's known situation graph. Narrative systems may increase the chance that an already-valid carrier brings important information to the player, but may not teleport facts or make the player causally central.

### Replayability

`PROCEDURAL_VARIANCE_CONTRACT.md` varies the world's possibility ecology. `CHARACTER_TRAJECTORY_AND_REPLAYABILITY.md` creates path dependence. `LONG_TERM_PROGRESSION_AND_ENDGAME.md` prevents late play from becoming mere number inflation. `WORLD_CONTINUITY_AND_SUCCESSION.md` preserves consequences. `LONGITUDINAL_SIMULATION_TESTS.md` checks that these systems resist convergence over time.

### Procedural Places

Generation order is semantic causality → gameplay topology → spatial realization. Economy, history, institutions, ecology, and absences supply reasons a place exists. The spatial system is not allowed to independently invent contradictory social/economic history.

## Growth Rules

1. **One owner per rule.** Other files summarize and link.
2. **Append before splitting.** Let a document grow until it has a coherent independent contract worth extracting.
3. **Promote proven ideas.** Research/audit ideas become canonical only when moved into an owning subsystem document.
4. **Mark provisional policy.** Do not present unresolved tuning/design choices as implementation law.
5. **Preserve rationale.** When replacing a design, retain a short supersession note if the old idea explains why the new rule exists.
6. **Do not preserve known-bad mechanics as active requirements.** Rejected ideas belong only in rationale/research history.
7. **Update backlinks when ownership changes.** At minimum update this map, the old owner, the new owner, and `AGENT_WORKFLOW.md` if navigation changes.

## Agent Navigation

For a coding task:

```text
AGENT_WORKFLOW.md
→ DESIGN_CONSTITUTION.md
→ roadmap/README.md and selected task card
→ canonical subsystem owner from this map
→ only directly connected dependencies required by the change
→ relevant tests / fixtures
```

Do not begin by loading the Design Bible, transcript, audit, and every subsystem. Broad context is for design/audit work; implementation should use the smallest authoritative context set.
