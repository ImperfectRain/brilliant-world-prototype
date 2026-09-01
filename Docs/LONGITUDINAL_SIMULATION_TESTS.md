# Longitudinal Simulation Tests

## Document Role and Connections

**Status:** Canonical validation strategy; thresholds evolve from empirical baselines.  
**Owns:** deterministic fixtures, coarse/fine equivalence tests, Monte Carlo/long-run invariants, PlayerProxy comparisons, causal observability requirements.  
**Depends on:** `IMPLEMENTATION_ROADMAP.md`, `SIMULATION_LOD.md`, economy, continuity, replayability contracts.  
**Feeds:** CI, SimLab, balance/design revisions, Gate B/C decisions.

## Testing Philosophy

The simulation is too interconnected to validate by compilation or isolated unit tests alone.

Use five evidence layers:

1. unit invariants;
2. deterministic causal fixtures;
3. resolution equivalence tests;
4. Monte Carlo / long-run distributions;
5. recorded or scripted gameplay replay.

## Deterministic Fixture Requirements

Every subsystem should have at least one tiny authored world where the expected causal direction is obvious.

Examples:

### Economy A — Self-Sufficient Bronze

Local copper + tin + fuel. Expect stable local bronze without imports.

### Economy B — Import Dependency

Local copper/fuel, no tin, friendly tin supplier. Expect imports and higher delivered cost.

### Economy C — Relationship Shock

Degrade supplier relationship. Expect reduced/worse terms through explicit access/trade causes, not a direct price rewrite.

### Economy D — Route Failure

Destroy a bridge/route. Expect shipments to delay/reroute/fail and downstream stocks/production to react.

### Economy E — Depletion

Run long enough for a mine to decline. Expect adaptation, substitution, migration, decline, or other causal response rather than silent infinite supply.

## Conservation Invariants

Track where relevant:

- population;
- commodity quantity/material yield;
- money/wealth sources and sinks;
- unique item identity;
- ownership;
- cohort membership;
- actor economic contribution;
- shipment cargo;
- knowledge provenance;
- historical causal ancestry.

Not every process must conserve physical mass exactly, but creation/destruction must have an explicit source/sink.

## LOD Equivalence

For every coarse macro-process, document the fine process it approximates.

Compare fine vs coarse distributions for:

- production/consumption;
- skill growth;
- travel time/risk;
- income/wealth;
- injuries/losses;
- relationship opportunities;
- ecology/resource change.

They need not match event-for-event. They must remain statistically and causally plausible.

## Promotion/Demotion Tests

Specifically assert no duplication/loss of:

- actor identity;
- population;
- inventory;
- commodity contribution;
- production;
- consumption;
- progression;
- unique possessions;
- salient knowledge/relationships/goals.

Concretization must not invent detail inconsistent with coarse history.

## Longitudinal World Program — Prototype C

Run small worlds for decades/centuries and inspect:

- economy stability and transformation;
- inflation/deflation;
- resource regeneration/depletion;
- ecology recovery/collapse/transition;
- population continuity;
- succession;
- knowledge loss/diffusion;
- rumor saturation;
- relationship saturation;
- settlement homogenization;
- archetype/build convergence;
- dominant material/strategy;
- historical traceability.

Candidate invariants/alarms:

- no single material dominates most high-tier solutions across most worlds;
- mature characters do not converge to universal competence;
- extreme wealth does not erase all local scarcity;
- settlements do not homogenize without a causal reason;
- rumor/knowledge does not instantly saturate the world;
- important history remains traceable;
- succession preserves institutions without perfectly preserving every individual skill;
- renewable ecologies can recover/stabilize/transform rather than only collapse;
- long-run stocks do not monotonically grow because sinks are missing.

Thresholds should start as diagnostic warnings until enough baselines exist.

## Character Divergence Program — Prototype B

Same world, multiple character starts/strategies.

Measure:

- skills/attributes;
- gear/materials;
- relationships;
- discovered opportunities;
- archetypes;
- economic behavior;
- solution paths;
- power profiles.

Flag suspicious convergence rather than enforcing arbitrary diversity quotas.

## PlayerProxy Program

Script policies approximating common play:

- explorer;
- crafter;
- merchant;
- mercenary;
- social/investigator;
- opportunist;
- optimizer.

Run identical seeds with and without PlayerProxy intervention.

Useful questions:

- Does normal gameplay meaningfully perturb the world?
- Does the world absorb every action with no consequence?
- Does a single wealthy player destabilize all economies?
- Can player-created knowledge/techniques diffuse?
- Does player absence allow situations/history to progress?

## Determinism Tests

Require reproducibility of:

- final authoritative snapshot;
- event ordering when order is semantically relevant;
- stable IDs;
- causal traces;
- failure seed reproduction.

Avoid nondeterminism from global RNG, wall-clock time, unstable hash iteration, or thread scheduling affecting authoritative outcomes.

## SimLab Required Reports

At minimum:

- per-system CPU/time budget;
- entities by resolution band;
- promotions/demotions and reasons;
- commodity stocks/flows;
- bottlenecks;
- trade network;
- population/institution history;
- resource depletion/recovery;
- causal trace for selected state;
- invariant failures with seed/snapshot.

## Failure Triage

When a long-run anomaly appears, classify it before changing code:

1. implementation bug;
2. missing sink/source/constraint;
3. bad model assumption;
4. bad tuning;
5. expected emergent rare event;
6. measurement artifact.

Do not weaken a valid invariant merely to make a simulation pass.
