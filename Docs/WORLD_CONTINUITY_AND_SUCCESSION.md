# World Continuity and Succession

## Document Role and Connections

**Status:** Canonical direction for long-lived worlds; detailed demographic formulas remain provisional.  
**Owns:** aging, death, inheritance, apprenticeship, succession, institutional continuity, knowledge loss, retirement into simulation, missed-event transformation.  
**Depends on:** `SIMULATION_LOD.md`, `EPISTEMIC_MODEL.md`, `ECONOMY_AND_RESOURCE_CIRCULATION.md`, actor/institution ontology.  
**Feeds:** long-run simulation, continuing worlds, settlement history, long-term progression.

## Core Principle

> **The world continues to become history when the player is absent.**

Continuity means preserving causal identity, not freezing every important entity forever.

## Succession

When a person leaves a role through death, retirement, migration, dismissal, or transformation, the system should consider:

- role vacancy;
- candidates/heirs;
- property/debt transfer;
- unfinished work;
- dependent actors;
- technique/knowledge transfer;
- institutional rules;
- relationship effects;
- unique objects;
- public/private beliefs about the transition.

## Knowledge Is Not Automatically Preserved

A blacksmith's death may lead to:

- apprentice inheritance;
- partial technique survival;
- lost secrets;
- misremembered instructions;
- unfinished commissions;
- heirloom/provenance changes;
- economic effects from missing skilled labor.

Institutions may preserve knowledge better than individuals, but not perfectly.

## Missed Events Transform

Avoid freezing interesting events until the player arrives.

Examples:

```text
miss murder → aftermath / investigation / rumor / cold case
miss funeral → altered relationships / inheritance / memorial
miss election → winner governs
miss attack → damage / rebuilding / displacement
miss childhood → adult shaped by unseen history
```

> **Missed content should often transform into different content.**

This creates historical strata rather than FOMO timers.

## Negative Salience

High-salience events are not guaranteed to intersect the player.

Salience may increase the probability that an already-valid carrier brings information near the player, but it must not:

- teleport the player;
- freeze the event;
- guarantee player participation;
- make every major event secretly about the protagonist.

Some events conclude unseen and are learned later through testimony, evidence, ruins, records, economic effects, or descendants.

## Settlement Structural History

Major settlements should accumulate change in:

- ownership;
- buildings/infrastructure;
- institutions;
- population;
- faction influence;
- economy;
- relationships;
- knowledge/techniques;
- ecology;
- culture;
- reputation.

Physical change follows `PROCEDURAL_PLACES_AND_SETTLEMENTS.md` and should generally be additive/persistent rather than destructive regeneration.

## Retirement Into the Simulation

A player may eventually retire a character while continuing the same world.

### Ontological Handoff

Retirement should be a control handoff, not entity replacement.

```text
player-controlled Actor
→ snapshot/control transition
→ autonomous Actor with same identity/history/state
```

The former player character may become:

- teacher;
- patron;
- politician;
- hermit;
- rival/villain;
- transformed being;
- artifact creator;
- dead legend;
- culturally distorted memory.

They remain subject to world rules.

## Continuing-World Character Starts

A new character in an existing world should inherit **world history, not account-level stat progression**.

They can encounter:

- former player characters;
- their descendants/students;
- institutions they changed;
- artifacts they created;
- consequences they caused;
- inaccurate stories about them.

This is an optional continuity mode alongside generating a new world.

## Historical Debt

Delayed consequences should remain traceable through causal chains. A solved short-term pressure can create later dependencies or ecological/institutional costs without arbitrary punishment.

## Causal Fingerprint Support

Store enough durable provenance/history to ask:

> Which current world states differ because Actor X existed?

Exact counterfactual simulation is not required; provenance/causal ancestry can provide an explainable approximation.

## Long-Run Risks

Watch for:

- immortal institutions with no member turnover;
- total knowledge preservation;
- every profession instantly replacing experts;
- population collapse/explosion;
- inheritance duplicating/destroying unique items;
- history logs growing without bound;
- demotion erasing succession-critical state;
- important unresolved obligations disappearing at death.

`LONGITUDINAL_SIMULATION_TESTS.md` owns validation.
