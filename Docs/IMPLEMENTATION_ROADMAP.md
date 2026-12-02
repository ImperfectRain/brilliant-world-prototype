# Core Simulation Implementation Roadmap

## Document Role and Connections

**Status:** Canonical technical scope for the first simulation program.

**Owns:** Headless milestone boundaries, validation gates and explicit non-goals. The [agentic roadmap](roadmap/README.md) owns executable ordering, prerequisites and status. S00-S20 below are technical references mapped to roadmap cards.

**Depends on:** `DESIGN_CONSTITUTION.md`, `PROJECT_DOCUMENT_MAP.md`, subsystem contracts.  
**Feeds:** agent task prompts, SimLab work, `THESIS_PROTOTYPE.md`, later Godot integration.

## Goal

Build a headless, deterministic causal world simulator that can:

- generate a small region with towns, resources, institutions, and actors;
- advance from normal-play timescales to decades/centuries;
- simulate at multiple resolutions;
- allow inspection of actors, towns, resources, trade, beliefs, and history;
- explain why consequential outcomes occurred;
- run deterministic fixtures and Monte Carlo/longitudinal tests;
- later accept player actions from the game client without changing authoritative rules.

The first target is **not a visually complete RPG**.

> **The simulation MVP succeeds when a small world can run for a long period and its resulting towns and important actors remain coherent, causally traceable, and reproducible.**

## Engineering Principles

- `Game.Core` / simulation libraries must not depend on Godot.
- Seed + initial state + action/event inputs must reproduce the same state.
- Build vertical causal capabilities, not broad placeholder frameworks.
- Every milestone gets deterministic behavioral proof.
- SimLab/debuggability is part of the product, not optional tooling.
- Do not implement later milestones opportunistically.

## Suggested Solution Layout

```text
src/
  Game.Core
  Game.Simulation
  Game.Content
  Game.SimLab

tests/
  Game.Core.Tests
  Game.Simulation.Tests
  Fixtures/
  LongRun/

docs/
  ...design corpus...
```

Names may change; dependency direction should not.

# Simulation Foundation Milestones

## S00 — Deterministic Kernel

Split into small commits where useful:

- solution/repository skeleton;
- simulation clock/calendar;
- explicit seeded RNG streams;
- stable EntityId/EventId generation;
- event log/causal trace envelope;
- snapshot serialization;
- save/load identity preservation;
- replay determinism test.

**Proof:** same seed + same inputs produces identical authoritative snapshot and event sequence.

**Non-goals:** AI, economy, procedural cities, gameplay UI.

## S01 — Minimal Authoritative Ontology

Implement only the entities required by the simulation:

- Entity;
- Actor;
- Settlement;
- WorldTile/RegionNode;
- Location;
- ResourceDeposit;
- CommodityStock;
- Institution/controller;
- relationship references;
- Event.

Use `SIMULATION_ONTOLOGY.md` as the contract. Avoid implementing every future ontology type before needed.

**Proof:** construct, serialize, reload, and compare a tiny world without identity drift.

## S02 — Regional Geography and Travel Graph

Start small: roughly tens of regional tiles/nodes, a few towns, several landmarks/resources.

Track:

- coordinates/connectivity;
- terrain/travel cost;
- roads/known routes;
- resource/landmark location;
- settlement location.

**Proof:** geography changes reachability/cost and no system can obtain a remote resource without a valid access path.

## S03 — Resource Deposits and Extraction

Implement authoritative stocks/reserves and extraction actions/macro-actions.

**Proof:** extraction increases destination stock, decreases source reserve, is deterministic, and conserves material according to defined yield/waste.

## S04 — Settlement Commodity Stocks

Towns can hold and query fungible commodity stocks distinct from unique item instances.

**Proof:** transfers conserve quantity and retain owner/location provenance.

## S05 — Economic Cohorts

Represent routine low-resolution groups: households, farmers, miners, loggers, smiths, merchants.

Track only what current fixtures need:

- population/equivalent labor;
- approximate skills;
- production/consumption profile;
- tools/infrastructure/knowledge prerequisites;
- location/ownership.

**Proof:** cohort output responds to resource access and capability rather than fixed free production.

## S06 — Production Chains and Consumption

Implement a deliberately tiny chain such as:

```text
forest → timber → charcoal
copper deposit → copper ore → copper
 tin deposit → tin ore → tin
 copper + tin + fuel → bronze
 bronze → tool/good
```

Add explicit demand/sinks.

**Proof:** missing prerequisites create bottlenecks; output cannot grow forever without inputs/sinks.

## S07 — Economic LOD and Conservation

Implement E1 settlement / E2 cohort / E3 actor transitions before sophisticated trade.

**Proof:** promote/demote a worker without duplicating population, inventory, production, consumption, XP, wages, or unique objects. Higher-resolution state remains consistent with coarse history.

See `SIMULATION_LOD.md` and `ECONOMY_AND_RESOURCE_CIRCULATION.md`.

## S08 — Trade and Shipments

Implement deficit/surplus recognition, route-aware shipment creation, travel time, arrival/loss/delay.

**Proof:** an import-dependent town can acquire tin from a real supplier; destroying the route interrupts future delivered supply.

## S09 — Ownership, Institutions, and Access

Resource/infrastructure controllers and relationships constrain trade/access.

**Proof:** changing a relationship or policy can alter trade without directly rewriting stock or price.

## S10 — Persistent Actors and Epistemic State

Promote selected actors to persistent detailed identity and add the minimum knowledge representation required for economic behavior.

Actors know beliefs/claims/records, not omniscient global facts.

**Proof:** two actors with different information choose differently from the same world truth.

## S11 — Bounded Goals and Shared Actions

Begin with a narrow repertoire:

- PerformOccupation;
- AcquireNeededCommodity;
- SellSurplus;
- RestockWorkshop;
- Help/Request from known relation;
- RespondToThreat/disruption where needed.

Do not build a universal planner.

**Proof:** `WHY DID ACTOR DO THIS?` trace identifies goal, known information, candidate actions, decision, and result.

## S12 — Transportation Concretization

Allow important shipments/caravans to materialize into specific actors/cargo while remaining consistent with aggregate shipment history.

**Proof:** loss of a shipment reduces actual downstream stock; promoting it does not duplicate cargo.

## S13 — Minimal Ecology / Renewable Resource Feedback

Add only the resource/ecology feedback needed to test world change: forest biomass, fish/game population, farm productivity, etc.

**Proof:** extraction pressure can alter future availability and does not require every creature to be individually simulated.

## S14 — Historical Anchors

Convert selected consequential event chains into durable history:

- mine founded/depleted;
- route failed/restored;
- trade agreement signed/broken;
- major shortage;
- institution founded/dissolved;
- settlement transformation.

**Proof:** demotion/save/load/long-run compression retains historically significant causal anchors.

## S15 — Situation / Pressure Recognition

Recognize world states without inventing them:

- shortage;
- dependency;
- failed shipment;
- depletion;
- distressed business;
- labor pressure;
- conflict over access.

**Proof:** recognizer points to authoritative causes and disappears/mutates when the state genuinely changes.

## S16 — SimLab Inspection Surface

Must support, at minimum:

```text
run --seed N --days N
inspect world
inspect settlement <id>
inspect actor <id>
trace event/state <id>
trace commodity <type> --settlement <id>
show importance/resolution
show bottlenecks
assert invariants
```

A GUI can follow; CLI/reporting comes first.

**Proof:** developers can answer causal questions without attaching a debugger to arbitrary object graphs.

## S17 — Monte Carlo Harness

Run many seeds and collect distributions for:

- population;
- prices/stocks;
- trade dependencies;
- shortages;
- resource depletion;
- settlement survival;
- promotion/demotion;
- wealth/skill distributions as implemented.

**Proof:** statistical reports and invariant failures are reproducible by seed.

## S18 — Succession and Long-Period Continuity

Add only after shorter-run economy/actors are stable:

- aging/death;
- inheritance;
- apprenticeship/knowledge transfer;
- institutional succession;
- replacement;
- migration where required.

See `WORLD_CONTINUITY_AND_SUCCESSION.md`.

**Proof:** multi-generation runs preserve institutional/historical continuity without immortal frozen cohorts or total information retention.

## S19 — PlayerProxy

Introduce scripted policies to approximate normal play:

```text
Explorer
Crafter
Merchant
Mercenary
Social
Opportunist
PowerOptimizer
```

Also support exact scripted interventions.

**Proof:** compare otherwise-identical worlds with/without player-like interventions and trace downstream effects.

## S20 — Recorded Gameplay Replay

Once a Godot client exists, record real player actions in the same authoritative action/event schema and replay them headlessly.

**Proof:** a gameplay session can be reproduced from initial snapshot + action log, then simulated forward.

# Gate S-A — Headless World Simulation MVP

Minimum acceptable result:

- several settlements with different resource geography;
- production/consumption/trade and at least one import dependency;
- actor/cohort LOD;
- persistent important actors with bounded goals and partial knowledge;
- long-run resource/economic change;
- historical anchors;
- causal inspection;
- deterministic replay;
- Monte Carlo/long-run tests.

A useful benchmark scenario is three towns where one has copper/wood but no tin, one controls tin, and their relationship/route can change. The simulation should show how bronze availability, production, prices, actor behavior, and settlement history respond.

# After Simulation MVP

The existing playable development generations remain valid:

1. Systemic Character Sandbox.
2. Epistemic Sandbox.
3. Agent Sandbox.
4. Narrative Sandbox.
5. Thesis Vertical Slice / Gate A.
6. World Sandbox expansion.
7. Replayability/Longevity Gates B and C.
8. Content Multiplication.
9. Mythic/Continuing-World systems.

The headless roadmap above is the **technical substrate** for those phases, not a replacement for them.

# Agent Rule

Each agent task should implement **one proven simulation capability**, normally one sub-milestone or smaller. Use `AGENT_WORKFLOW.md` for the execution contract.
