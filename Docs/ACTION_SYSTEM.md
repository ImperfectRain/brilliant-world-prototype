# Universal Action System

## Purpose

## Document Role and Connections

**Status:** Canonical unless marked provisional.  
**Role:** Authoritative contract for actions used by player, NPCs, macro simulation, and replay.

**Owns:** action lifecycle; prerequisites; costs; explicit effects; observability; coarse-to-fine action mapping.

**Depends on:** `SIMULATION_ONTOLOGY.md`, `EPISTEMIC_MODEL.md`, `SIMULATION_LOD.md`, `COMBAT_AND_TIME_MODEL.md`.

**Feeds:** `THESIS_PROTOTYPE.md`, `ECONOMY_AND_RESOURCE_CIRCULATION.md`, NPC AI, crafting, combat, crime, travel.

**Navigation rule:** This file owns the subjects above. Other documents may summarize them, but implementation details should link back here rather than fork a second definition. See `PROJECT_DOCUMENT_MAP.md` for the full dependency graph.


Define one authoritative action language usable by the player, NPC AI,
combat, social systems, physical interaction, crafting, and simulation.

The project should implement **actions**, not separate "player
mechanics" and "NPC mechanics."

## Action Contract

``` text
ActionDefinition
  Id
  Tags
  ActorRequirements
  TargetSchema
  Preconditions
  Costs
  Duration
  Interruptibility
  ResolutionRules
  Effects
  ObservationProfile
  EvidenceProfile
  AIConsiderations
```

An `ActionAttempt` binds:

``` text
Actor
Targets
Context
Time
ChosenParameters
KnowledgeBasis
Seed/RollRef
```

## Action Lifecycle

1.  **Discoverability** --- Does the actor know/recognize this action as
    possible?
2.  **Availability** --- Can it be attempted in the current state?
3.  **Forecast** --- What can the acting character infer about likely
    difficulty/outcome?
4.  **Commitment** --- Costs/time/position become reserved.
5.  **Resolution** --- Relative capabilities and circumstances determine
    outcome.
6.  **Effects** --- Authoritative state changes.
7.  **Observation** --- Nearby actors may perceive the attempt/result.
8.  **Evidence** --- Persistent traces may be created.
9.  **Knowledge update** --- Participants/observers learn.
10. **Narrative/salience hooks** --- Interesting consequences may be
    conserved/surfaced.

## Shared Action Families

### Physical

-   Move
-   Climb
-   Carry
-   Push
-   Pull
-   Throw
-   Open
-   Close
-   Lock
-   Unlock
-   Break
-   Repair
-   Take
-   Give
-   Place
-   Hide
-   Search

### Combat

-   Attack
-   Defend
-   Dodge
-   Restrain
-   Tackle
-   Aim
-   UseTechnique
-   Retreat

### Social/Epistemic

-   Introduce
-   Ask
-   Tell
-   Verify
-   Persuade
-   Deceive
-   Accuse
-   Deny
-   Threaten
-   Joke
-   Bargain
-   Request
-   RequestSecrecy
-   Report

### Production

-   Craft
-   Process
-   Cook
-   Forge
-   Harvest
-   Fish
-   Repair

### World

-   Travel
-   Wait
-   Rest
-   Observe
-   Study
-   Investigate

## Relative Capability

Actions should normally evaluate:

``` text
governing attribute(s)
+ relevant skill
+ equipment/tool
+ position/environment
+ knowledge/preparation
+ target opposition/difficulty
```

The result can affect: - probability; - quality; - duration; -
information gained; - available sub-options; - collateral consequences.

## Forecast

Player-facing forecast:

``` text
Harsh
Unfavorable
Even
Favorable
Very Likely
```

Display only reasons the character can know.

Example:

``` text
Tackle — Harsh
They appear considerably stronger than you.
Their footing is stable.
```

NPC AI can use the underlying estimate but should be constrained by its
own knowledge. An NPC cannot perfectly evaluate an opponent whose
capability it has not observed.

## Action Knowledge

Some actions are universally obvious: - Move - Take - Speak

Others require: - technique knowledge; - tool knowledge; - cultural
knowledge; - magical understanding; - deduction.

This supports progression by expanding the action vocabulary without
hardcoding class menus.

## Effects

Effects must be explicit transformations.

Examples:

``` text
TransferItem
DamageActor
ChangePosition
CreateClaim
ModifyRelationship
CreateEvidence
ApplyCondition
ConsumeResource
CreateItem
DestroyObject
UnlockKnowledge
```

Avoid actions whose primary effect is an opaque script callback.

## Observation Profiles

Every action declares what can be observed.

Example `BreakWindow`:

``` text
Visual: high
Sound: very high
Evidence:
  broken glass
  damaged window
```

`PickLock`:

``` text
Visual: low/medium
Sound: low
Evidence:
  possible tool marks
```

This makes immersive-sim approaches naturally feed the epistemic/crime
systems.

## AI Use

NPC AI receives candidate actions filtered by: - known possibilities; -
physical availability; - goal relevance; - risk; - cost; - social
norms; - personality; - predicted outcome.

AI does not get special shortcuts such as "NPCSteal" that bypass
player-facing theft rules unless coarse simulation is explicitly
approximating the same action.

## Coarse Simulation

Coarse actions are macro-resolutions of normal actions.

Example:

``` text
WorkFishingShift(8h)
```

may approximate repeated:

``` text
TravelToFishingSpot
Fish
Fish
ProcessCatch
Return
Sell/Store
```

Macro-actions must specify: - what fine actions they approximate; -
expected state distribution; - invalidating conditions; - how they
materialize if promoted mid-process.

## Interaction With Objects

Affordance tags expose actions.

Examples:

``` text
Openable → Open
Lockable → Lock/Unlock/PickLock
Breakable → Break
Container → Search/Take/Place
SupportsWeight → Place/Climb
Movable → Carry/Push
Flammable → Ignite
```

The player should learn a reusable interaction language.

## Action Invariants

1.  Player and NPC versions share resolution logic.
2.  AI cannot query hidden target capability to choose perfectly.
3.  Every consequential action emits a causal trace.
4.  Action effects cannot silently rewrite beliefs without an
    information event.
5.  Physical actions declare observability/evidence.
6.  Social actions declare claims/intents exchanged.
7.  Coarse actions approximate fine rules and are testable against them.

## Economic Action Families

As the economy becomes first-class, the universal action vocabulary should support concrete or macro equivalents for:

- ExtractResource
- TransferCommodity
- Buy / Sell / Barter
- PlaceOrder / FulfillOrder
- LoadShipment / UnloadShipment
- Transport
- NegotiateTrade
- ReserveStock
- Recycle / Salvage
- MaintainInfrastructure

These are not separate NPC-only economy shortcuts. At coarse resolution they may be bundled into macro-actions, but the macro action must name the fine processes it approximates.

Economic actions should emit explicit effects such as commodity transfer, payment/debt, ownership change, shipment creation, resource depletion, tool wear, and observable records/claims where appropriate.

See `ECONOMY_AND_RESOURCE_CIRCULATION.md`.
