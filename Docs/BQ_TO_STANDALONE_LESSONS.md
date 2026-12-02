# Brilliant Questing → Standalone RPG Research Ledger

## Purpose

## Document Role and Connections

**Status:** Canonical unless marked provisional.  
**Role:** Evidence ledger separating transferable BQ findings from Elin-specific constraints.

**Owns:** empirical BQ findings, confidence, rejected assumptions, evidence gates.

**Depends on:** BQ repository/runtime evidence and `DESIGN_CONSTITUTION.md`.

**Feeds:** all standalone subsystem documents when a BQ finding is promoted into a first-class requirement.

**Navigation rule:** This file owns the subjects above. Other documents may summarize them, but implementation details should link back here rather than fork a second definition. See `PROJECT_DOCUMENT_MAP.md` for the full dependency graph.


Brilliant Questing (BQ) is a live experimental environment for
validating high-risk ideas that the standalone RPG may later implement
natively.

BQ is **not** the standalone game's codebase.

For every lesson, separate: - fundamental design principle; -
Elin-specific workaround; - missing host capability; - failed
hypothesis; - player-legibility finding.

## Current Transferable Findings

### 1. World-State Situations

**BQ evidence:** situations can be generated from typed local
affordances and world state rather than only accepted quests.

**Standalone implication:** Situation recognition should be first-class
and independent from quest acceptance.

**Do not inherit:** Elin attach/bootstrap triggers as the final
evaluation model.

### 2. Content Classes

BQ distinguishes Request, Situation, Opportunity, and Event, with only
Requests necessarily board-facing.

**Standalone implication:** player-facing narrative forms should be
projections of causal state, not one universal Quest type.

### 3. False Accusation

BQ-044 demonstrates the value of: - true event/fact surviving; - false
claim existing separately; - authorities acting on documentary/provable
evidence rather than hidden truth; - innocent, thief, victim, guard, and
item being distinct roles.

**Standalone implication:** this is an excellent thesis-prototype
archetype for the epistemic model.

### 4. Interaction Projection

BQ work on contextual interaction intents and action purpose supports
separating: - authoritative action semantics; - player-facing contextual
projection.

**Standalone implication:** build a universal Action system and project
relevant intents into UI rather than scripting dialogue/action menus
independently.

### 5. Witness Relevance

BQ gates witness reactions by social relevance.

**Standalone implication:** observation alone should not force every
actor to care. Interpretation, relationship, norm, and goal relevance
determine reaction.

### 6. Procedural Places

BQ research supports: \> purpose/history → semantic graph → spatial
graph → authored pieces → validation/repair

**Standalone implication:** native worldgen should make this hierarchy
first-class rather than beginning from tile noise.

### 7. Procedural Dungeons

BQ research favors scenario graphs and reusable spatial problems: -
alternate routes; - thresholds; - bypasses; - shortcuts; - hazards; -
observation before encounter.

**Standalone implication:** first procedural spatial prototype should be
a small dungeon/site before a fully generated town.

### 8. Native Journal Need

BQ work toward a native journal confirms that simulation complexity
requires a dedicated player-facing information surface.

**Standalone implication:** Knowledge UI is infrastructure, not polish.

### 9. Autonomy Dependency

BQ's autonomy roadmap correctly depends on shared action machinery and
world knowledge.

**Standalone implication:** do not begin NPC AI before actions and
epistemic state exist.

## Known BQ Constraints That Should NOT Become Standalone Assumptions

### Elin Owns Embodiment

BQ often relies on vanilla NPC embodiment, movement, schedules, zones,
and object systems.

Standalone requirement: - Actor lifecycle; - movement; - action
timing; - travel; - schedules/goals; - item ownership; must be native
first-class systems.

### Residency Ambiguity

BQ currently has evidence that actor class/reach is not equivalent to
settlement residency.

Standalone requirement: - locality/residency must be a distinct semantic
axis.

### Bootstrap Situation Generation

BQ world-state generation remains partly bootstrap/attach-triggered.

Standalone requirement: - explicit event-driven and periodic situation
evaluation with deterministic guards.

### Spatial Runtime Constraints

BQ must probe `.mp`, map pieces, persistence, and Elin-specific map
mutation.

Standalone requirement: - own authored spatial-piece format and stable
persistence contract.

## Research Questions BQ Can Still Answer

1.  How much epistemic detail produces fun before becoming UI noise?
2.  How many storylet/archetype variants are needed before repetition
    becomes obvious?
3.  Which social consequences are legible without explicit exposition?
4.  Can false claims remain understandable over long causal chains?
5.  How aggressively must salience conserve interesting situations?
6.  Which interaction intents players actually use?
7.  How much journal automation is helpful?
8.  Can procedural locations communicate history through spatial form?
9.  What kinds of autonomous NPC behavior feel purposeful rather than
    random?
10. Which generated situations survive player indifference gracefully?

## Evidence Entry Template

``` text
# YYYY-MM-DD — Finding

BQ step/commit:
System:

Observation:
What happened in implementation/play?

Evidence:
Test/log/save/player behavior.

Classification:
[ ] Fundamental principle
[ ] Elin-specific workaround
[ ] Missing host capability
[ ] Failed hypothesis
[ ] Player-legibility issue

Standalone implication:
What should be native?

Confidence:
Low / Medium / High

Follow-up:
What experiment would increase confidence?
```

## Transfer Gate Before Standalone Implementation

Before freezing the first standalone architecture, BQ should ideally
provide evidence for:

-   epistemic state producing understandable play;
-   world-state situations producing useful narrative;
-   interaction intents mapping cleanly to authoritative actions;
-   salience preventing interesting causal chains from disappearing;
-   at least limited NPC autonomy producing understandable behavior;
-   procedural spatial content carrying semantic meaning;
-   a player-facing journal making complex state navigable.

The standalone game does not need BQ to be complete. It needs BQ to have
**reduced uncertainty around the hardest research questions**.

## New Standalone-Only Findings Promoted After BQ

The following are now standalone design commitments or active hypotheses, not claims proven by Elin/BQ:

- multi-resolution material economy with actor/cohort promotion;
- causal resource geography and import dependencies;
- possibility ecology / meaningful absences;
- technique lineages and causal character crystallization;
- epistemic frontiers;
- succession / retirement ontological handoff;
- historical play topology;
- PlayerProxy and longitudinal simulation validation.

Do not retroactively treat these as BQ evidence. Their canonical owners are listed in `PROJECT_DOCUMENT_MAP.md`.

## Standalone implementation evidence

The local world model uses actor-local acquisitions with an independent diagnostic provenance trace. A nearby actor can acquire firsthand evidence of a real handoff. Retelling delivers a claim and preserves the source chain, while the listener's player-facing knowledge view hides the upstream diagnostic chain. The world snapshot derives knowledge from validated authoritative events.

The transfer and secrecy ideas were reviewed against [Brilliant Questing's knowledge records, proof links, and rumor handling](https://github.com/ImperfectRain/elin-brilliant-questing/tree/d6ec65c/src/BrilliantQuesting.Core/Knowledge). The standalone implementation uses its own world identities and shared actions. No Elin runtime types or Brilliant Questing source are required. Run `EpistemicSpecs` and `WorldKnowledgeSpecs` through the Release specs runner for verification.
