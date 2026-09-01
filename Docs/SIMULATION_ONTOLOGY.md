# Simulation Ontology

## Purpose

## Document Role and Connections

**Status:** Canonical unless marked provisional.  
**Role:** Canonical vocabulary and identity model shared by all engine-independent simulation systems.

**Owns:** entities, actors, items, materials, locations, actions, events, epistemic entities, relationships, goals, institutions, situations, importance, fame, level.

**Depends on:** `DESIGN_CONSTITUTION.md`.

**Feeds:** every simulation subsystem and serialization contract.

**Navigation rule:** This file owns the subjects above. Other documents may summarize them, but implementation details should link back here rather than fork a second definition. See `PROJECT_DOCUMENT_MAP.md` for the full dependency graph.


Define the minimum shared vocabulary through which the simulation
understands the world. This ontology should remain engine-independent
and serializable.

The design favors **small, composable semantic primitives** over large
bespoke object types.

## Core Principles

-   Identity is stable.
-   Authoritative state is distinct from perceived state.
-   Entities expose capabilities through components/tags rather than
    inheritance-heavy type trees.
-   Events are immutable historical records where practical.
-   Actions are attempted transformations.
-   Knowledge references world entities/events without becoming
    authoritative truth.
-   Provenance is preserved.
-   Content data and simulation logic remain separable.

## Entity

An `Entity` is anything requiring stable identity.

Examples: - Actor - ItemInstance - Location - Institution - Relationship
record - Event - Evidence object - Situation - Deity/concept
manifestation later

Minimum:

``` text
EntityId
EntityKind
CreatedAt
DestroyedAt?
Tags
```

## Actor

A sapient or sufficiently agentic entity capable of actions.

``` text
Actor
  Identity
  Biology
  Attributes
  Skills
  Traits
  Inventory
  Equipment
  KnowledgeStore
  Relationships
  Preferences
  Goals
  Location
  Fame
  Importance
  HistoryRefs
  Capabilities
```

Player is an Actor with a human controller.

## Item Definition vs Item Instance

`ItemDefinition` describes authored/general semantics.

``` text
IronIngot
  tags: [Metal, Iron, Forgeable]
  materialProperties: [...]
```

`ItemInstance` stores persistent particulars.

``` text
InstanceId
DefinitionId
MaterialComposition
Condition
Owner/Custodian
Location
Provenance
Imprints/History
CustomTraits
```

This distinction is necessary for theft, evidence, legendary provenance,
inherited crafting properties, and unique history.

## Material

Materials are semantic property bundles rather than flavor labels.

Candidate fields:

``` text
Tags
Hardness
Toughness
Elasticity
Density
HeatBehavior
Conductivity
EdgeHolding
Resonance
Organic?
MagicalAffinities
ConceptualAssociations
SpecialTraits
```

Do not simulate physical science beyond what creates useful decisions.

## Location

A location has both spatial and semantic identity.

``` text
Location
  ParentLocation?
  SpatialRef
  PurposeTags
  Geography
  Ownership/Control
  Institutions
  HistoryRefs
  Affordances
  LocalCulture
  KnownRoutes
```

Hierarchy may include:

``` text
World
Region
Settlement
District
Building
Room
LocalMap
Tile/Subtile
```

## Action

An `ActionDefinition` is a reusable rule for attempting a world
transformation.

``` text
ActionDefinition
  Id
  SemanticTags
  RequiredCapabilities
  Preconditions
  Targets
  Costs
  Duration
  Resolution
  Effects
  ObservationProfile
  EvidenceProfile
```

An `ActionAttempt` records:

``` text
Actor
Action
Targets
Context
StartTime
Inputs
RandomSeed/roll refs
Outcome
GeneratedEvents
```

## Event

An immutable or append-only record of something that actually occurred.

``` text
Event
  EventId
  Type
  Time
  Location
  Participants
  Objects
  CauseRefs
  ActionAttemptRef?
  GroundTruthPayload
  ObservableFeatures
```

Examples: - ItemTransferred - ActorAttacked - ClaimSpoken - DoorBroken -
FishCaught - ActorArrived - CraftCompleted

Events are the spine of provenance and history.

## Observation

An actor-specific perception derived from an event or current state.

``` text
Observation
  Observer
  SourceEvent/Entity
  Time
  PerceivedPayload
  Precision
  Confidence
  Sensory/InferenceChannel
```

Observation is not necessarily correct or complete.

## Memory

Persistent retained representation of an observation, claim, deduction,
or experience.

``` text
Memory
  Owner
  ContentRef
  CreatedAt
  LastRecalled
  Strength
  DistortionState
  EmotionalWeight
```

Memory fidelity mechanics should be introduced only where they create
useful gameplay.

## Fact

Use carefully.

A `Fact` is a structured proposition used by systems. It may represent
ground truth or a proposition in an epistemic store depending on
namespace.

Prefer explicit types:

``` text
WorldFact
BelievedProposition
Claim
```

rather than a single ambiguous `Fact`.

## Claim

A proposition communicated by an actor/source.

``` text
Claim
  ClaimId
  Speaker/Source
  Subject
  Predicate
  Object/Value
  TimeClaimed
  ClaimedEventTime?
  ConfidenceExpressed
  IntentTags
  DerivedFromRefs
```

The claim can be true, false, mistaken, incomplete, or manipulative.

## Belief

An actor's current epistemic stance toward a proposition.

``` text
Belief
  Owner
  Proposition
  Confidence
  SupportingRefs
  ContradictingRefs
  UpdatedAt
  Salience
```

Beliefs should update from evidence, claims, direct observations,
relationships, personality, culture, and prior beliefs.

## Evidence

Anything that can causally influence belief because it supports or
contradicts propositions.

Evidence may be: - physical item; - condition of an object; - record; -
testimony; - observation; - provenance chain; - absence/presence; -
spatial trace.

``` text
Evidence
  SourceEntity/Event
  Supports[]
  Contradicts[]
  Strength
  InterpretabilityRequirements
```

Evidence does not need to carry an omniscient "correct answer" visible
to actors.

## Relationship

Avoid a single affinity scalar as the complete model.

Potential dimensions:

``` text
Familiarity
Affinity
Trust
Fear
Respect
Obligation
Rivalry
Attraction? (if included)
Grievance
Dependency
```

Relationship state may include specific remembered reasons/events.

## Preference

A stable or semi-stable evaluation tendency.

Examples: - likes fish dishes; - values directness; - hates debt; -
enjoys risk; - dislikes a person; - values institutional loyalty.

Preferences inform goals, dialogue reactions, and utility.

## Goal

A desired state evaluated by an agent.

``` text
GoalInstance
  GoalPattern
  Owner
  DesiredState
  MotivationRefs
  Utility
  Urgency
  KnowledgeBasis
  Status
```

Goals must be grounded in what the actor knows/believes.

## Plan

A temporary proposed sequence or policy for pursuing a goal.

Plans should be bounded. Prefer reusable action/goal structures over
unrestricted search.

## Institution

A persistent social actor/structure capable of records, rules,
resources, membership, and decisions.

Examples: - guild; - town authority; - temple; - merchant house.

Institutional knowledge should be distinct from every member
automatically knowing it.

## Culture

A location/history-weighted set of norms, interpretations, techniques,
expectations, and vocabulary.

Culture can influence: - archetype names; - social norms; - taboo; -
credibility; - aesthetics; - institutions; - dialogue realization; -
religious interpretation.

## Situation

A player/narrative-facing cluster of related simulation state.

A Situation is **not a quest objective chain**.

``` text
Situation
  SituationId
  AnchorRefs
  RecognizedPatterns
  RelevantEvents
  RelevantClaims
  RelevantActors
  RelevantLocations
  Status
  Salience
```

Player-facing views are filtered through character knowledge.

## Lead

A character-available inference that an action/topic/location may reveal
useful information.

A Lead must specify:

``` text
KnowledgePrerequisites
CapabilityPrerequisites?
Target
SuggestedIntent/Action
Reason
ConfidenceBand
```

## Approach

A known method of changing or resolving some portion of a Situation.

Approaches are not guaranteed solutions.

## Storylet

An authored semantic pattern and state transition.

``` text
Storylet
  Applicability
  RoleConstraints
  Score
  Novelty/Cooldown
  ExposedActions/Expression
  StateEffects
  FollowupHooks
```

Wildermyth's procedural event targeting provides a useful neighboring
model: events are selected when current entities satisfy targeting
criteria, with recency affecting selection. Our storylets should be
smaller and more continuous-world oriented.

## Importance

A mutable simulation-budget value.

Importance can affect: - resolution; - planning frequency; - event
concretization; - retained detail; - narrative monitoring.

It must not directly modify: - Strength; - damage; - skill; - health; -
arbitrary XP.

## Fame

World-facing social significance/reputation input used partly in
calculated Level and social recognition.

Fame is not identical to moral reputation.

## Level

Derived summary of capability/social weight.

It is never the authoritative source of an actor's skills or attributes.

## Ontology Invariants

1.  Stable entities never silently change identity during LOD promotion.
2.  Beliefs cannot be treated as world truth by authoritative physical
    systems.
3.  NPC decisions cannot query hidden world truth unless explicitly
    permitted.
4.  Every item transfer changes provenance.
5.  Every communicated claim has a source.
6.  Every action that matters produces an event record or trace.
7.  Situation state cannot create world facts merely because the UI
    needs a quest.
8.  Importance never grants direct capability.

## Economy Extensions

The economy introduces additional first-class or aggregate representations. Exact class boundaries may evolve, but their semantics should remain explicit.

### ResourceDeposit

A geographically anchored source with material/commodity potential, remaining/renewable stock, quality, extraction difficulty, ownership/control, and access constraints.

### CommodityStock

A fungible quantity held by a location/owner when individual item identity is not useful. It must not replace `ItemInstance` for unique/provenance-bearing objects.

### EconomicCohort

A low-resolution representation of actors performing similar routine economic behavior. Cohorts are compression structures, not a second species of actor with unrelated rules.

### Shipment

A quantity in transit with source, destination, route, carrier/owner, departure/ETA, and status. Its cargo cannot simultaneously remain available at the source/destination.

### HistoricalAnchor

A durable summary/provenance node for causally significant past change that must survive LOD compression, such as a mine depletion, institutional succession, route collapse, major shortage, or settlement transformation.

### AbsenceRecord

Optional explicit representation for a materially important expected capability/resource that is absent or inaccessible, including cause, consequences, and known explanations. Used only when the absence itself matters to simulation/history.

See `ECONOMY_AND_RESOURCE_CIRCULATION.md`, `WORLD_CONTINUITY_AND_SUCCESSION.md`, and `PROCEDURAL_VARIANCE_CONTRACT.md`.
