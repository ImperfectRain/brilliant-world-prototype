# Combat and Time Model

## Document Role and Connections

**Status:** Partially specified / provisional. This file records established decisions and unresolved architecture questions so agents do not invent them silently.  
**Owns:** embodied action-time model, continuous exploration/combat relationship, scheduling requirements.  
**Depends on:** `ACTION_SYSTEM.md`, `SIMULATION_ONTOLOGY.md`.  
**Feeds:** movement, combat, interaction, companion AI, embodied R4 simulation, thesis prototype.

## Established Decisions

- Isometric tile/grid world.
- Player directly controls one protagonist.
- Companions are persistent autonomous people; the player builds/equips/trains them but does not directly command every action.
- There is no separate battle map or combat-mode transition.
- Encounter is not synonymous with combat; actors can talk, flee, interact with objects, negotiate, threaten, or fight.
- Direction is an **ATB/tick-like continuous-world simulation** with free tile movement.
- Movement, attack, talk, open, throw, drink, use object, and similar verbs participate in the same action-time economy.
- Physical objects/terrain are part of combat and noncombat interaction through shared affordances.
- NPCs and player use the same authoritative action resolution.

## Architectural Requirement

The core scheduler must support multiple timescales without requiring the whole world to execute embodied combat ticks.

```text
R4 embodied actions: seconds / action-time units
R2-R3 actor tasks: minutes / hours as appropriate
R1 macro work/travel: hours / days
settlement/economy/world processes: daily or event-driven
long-term continuity: months / years
```

Exact units may change; authoritative simulation time must remain deterministic.

## Required Compatibility With LOD

A coarse action such as `WorkShift`, `Travel`, or `Hunt` approximates a set of possible embodied actions. Promotion mid-process must materialize a state compatible with elapsed time and coarse history.

Combat itself generally requires higher resolution when outcomes are salient, but distant low-importance violence may be resolved through bounded macro models that use the same capabilities/equipment/injuries conceptually.

## Companion Doctrine Direction

Companions should eventually support learned/agreed doctrine such as:

- stay near;
- protect unless suicidal;
- avoid killing;
- retreat at injury threshold;
- prioritize vulnerable allies;
- conserve consumables;
- do not chase;
- avoid dangerous terrain.

Personality may create bounded deviations. This is not yet a finalized control UI.

## Unresolved Decisions — Do Not Invent Silently

- exact ATB/tick formula;
- whether actions fill gauges, consume initiative, schedule completion times, or use another equivalent model;
- queueing and cancellation;
- interruption rules;
- reactions/opportunity actions;
- facing/flanking;
- stamina/resource model;
- movement cost granularity;
- simultaneous resolution/tie ordering;
- ranged projectile timing;
- exact companion doctrine interface.

A coding agent may build scheduler primitives that do not force one of these answers prematurely, but should stop if a milestone requires choosing among architecturally incompatible models.
