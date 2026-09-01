# Simulation LOD and Importance

## Purpose

## Document Role and Connections

**Status:** Canonical unless marked provisional.  
**Role:** Canonical rules for Importance and multi-resolution simulation across actors, economy, ecology, travel, and world history.

**Owns:** resolution bands; promotion/demotion; concretization constraints; equivalence testing; performance budgets.

**Depends on:** `SIMULATION_ONTOLOGY.md`, `ACTION_SYSTEM.md`, `DESIGN_CONSTITUTION.md`.

**Feeds:** `ECONOMY_AND_RESOURCE_CIRCULATION.md`, `WORLD_CONTINUITY_AND_SUCCESSION.md`, NPC autonomy, ecology, SimLab.

**Navigation rule:** This file owns the subjects above. Other documents may summarize them, but implementation details should link back here rather than fork a second definition. See `PROJECT_DOCUMENT_MAP.md` for the full dependency graph.


Make a large persistent world feasible without creating two incompatible
simulations.

Core law:

> **Simulation fidelity changes. Rules do not.**

## Why LOD Exists

Full-resolution simulation of every: - movement; - conversation; -
craft; - meal; - fishing attempt; - trade; - relationship interaction;

is computationally wasteful and narratively noisy.

The solution is not to make distant NPCs fake. It is to represent the
same processes at cheaper resolutions.

## Importance

Importance is a mutable estimate of how much simulation/narrative budget
an entity currently deserves.

It is **not**: - level; - plot armor; - XP bonus; - protagonist
status; - direct combat power.

Importance may rise from: - player interaction; - involvement in salient
events; - relationships to important actors; - possession of important
objects/evidence; - unusual autonomous outcomes; - institutional
significance; - unresolved situations.

It may fall through: - long irrelevance; - resolved situations; -
distance from active causal networks; - loss of relationships/roles.

## Suggested Resolution Bands

Names are provisional.

### R0 --- Latent

Stores minimal persistent identity/state. Resolves long periods
statistically.

### R1 --- Coarse

Occupation, travel, relationship drift, resource changes, and broad
goals resolve as macro-actions.

### R2 --- Active

Concrete goals, knowledge transfer, travel, possessions, and
consequential actions are resolved regularly.

### R3 --- Salient

High narrative monitoring. Detailed beliefs, evidence, relationships,
and storylet opportunities are retained/evaluated.

### R4 --- Embodied

Loaded local map. Full action timing, pathing, object interaction,
combat, observation, and dialogue.

Importance can be continuous while resolution bands are implementation
thresholds.

## Promotion

When an actor moves to higher fidelity: - identity remains stable; -
existing possessions remain consistent; - coarse history constrains
generated detail; - beliefs/relationships cannot be arbitrarily
replaced; - macro-actions may instantiate plausible fine details only
within recorded constraints.

Example: R1 fisherman record:

``` text
Worked eastern river 6 days.
Caught moderate trout.
Sold to market.
Spoke frequently with Mara.
Witnessed storm aftermath.
```

Promotion may instantiate: - specific catch quantities within recorded
bounds; - a remembered conversation topic compatible with existing
knowledge; - exact schedule details;

but may not invent: - having been in another town; - ownership of a
contradictory unique item; - witnessing an event outside the recorded
location.

## Demotion

Demotion compresses state without erasing important causality.

Always preserve: - stable identity; - unique possessions; - significant
relationships; - unresolved obligations; - salient memories/claims; -
criminal/evidence relevance; - historical events; - active long-term
goals when meaningful.

Disposable microstate may be summarized.

## Opportunity vs XP

Importance should not multiply XP directly.

Preferred relationship:

``` text
higher Importance
→ more consequential opportunities resolved
→ more meaningful actions performed
→ normal progression rules produce more growth
```

This preserves shared rules.

## Background Progression

A nobody can still improve, age, work, and change.

Growth is simply slower because: - routine actions are often low
novelty/challenge; - fewer unusual opportunities are resolved; -
simulation compresses repetitive behavior.

A low-importance actor can become important autonomously if coarse
simulation produces an unusual state.

## Narrative Salience Interaction

Importance and salience are related but not identical.

-   **Importance:** budget attached to entities.
-   **Salience:** interestingness of events/situations relative to
    current play.

A low-importance NPC can create a highly salient event, causing rapid
promotion.

A famous NPC can remain important while a particular mundane action has
low salience.

## World LOD

The same principle can apply to: - ecology; - economy; - travel; -
historical generation; - settlements.

Example ecology: - distant region: population pressure/migration
aggregate; - nearby region: groups/routes; - loaded map: individual
creatures.

## Equivalence Testing

The Simulation Lab should repeatedly compare fine and coarse simulation.

Example: Run 1,000 fishermen for 30 simulated days: - half at fine
resolution; - half via macro-actions.

Compare distributions: - skill growth; - income; - catch; - travel; -
injuries; - relationship interactions.

They need not match exactly, but coarse simulation must remain
statistically and causally plausible.

## Performance Budget

Every resolution system should expose: - entities processed; -
simulation milliseconds; - actions resolved; - memory allocations; -
promotion/demotion counts.

Importance feedback loops must be monitored.

## Failure Modes

### Importance Inflation

Everything becomes important.

Mitigate with: - decay; - bounded attention budgets; - relative
scoring; - situation resolution.

### Importance Starvation

Only player-adjacent actors ever matter.

Mitigate with: - coarse autonomous event sampling; - institutional/world
pressures; - occasional salience scans.

### Promotion Contradictions

New detail conflicts with old coarse history.

Mitigate with: - constraint-based concretization; - append-only
historical anchors; - invariant tests.

### Two Different Games

Coarse simulation produces outcomes impossible under fine rules.

Mitigate with: - explicit macro-to-micro mappings; - distribution
tests; - shared formulas/data.

## Required Developer Views

-   world heatmap of Importance;
-   actor Importance history;
-   promotion/demotion reasons;
-   current resolution;
-   coarse macro-action trace;
-   preserved historical anchors;
-   cost per simulation band.

## Economic Resolution

Economic fidelity follows the same LOD doctrine but may use its own representation bands:

```text
E0 Regional pressures
E1 Settlement stocks/sectors/trade links
E2 Cohorts/workshops/households
E3 Specific actors and inventories
E4 Embodied transactions and production
```

Economic resolution is influenced by actor Importance, player proximity, economic significance, narrative relevance, uniqueness of transactions/items, and local world resolution.

### Conservation on promotion

Promoting an actor out of a cohort must remove their represented share from aggregate production, consumption, population, wages/progression, and inventory accounting. Demotion reintegrates routine contribution while preserving unique causal state.

### Concretization constraint

Higher-resolution state may refine an unknown range but cannot invent resources, locations, relationships, ownership, or events incompatible with coarse history.

See `ECONOMY_AND_RESOURCE_CIRCULATION.md` and `LONGITUDINAL_SIMULATION_TESTS.md`.

## Multi-Domain Resolution

Importance is not a demand that every domain resolve at the same fidelity. A politically important ruler may require high institutional/epistemic resolution while their mundane household consumption stays aggregated. A salient hermit may be embodied socially/combat-wise while having almost no macroeconomic footprint.

Resolution should therefore be chosen by **domain relevance under one shared causal history**, not by duplicating entities into separate simulations.
