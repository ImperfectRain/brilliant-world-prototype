# Knowledge and Situation UI

## Purpose

## Document Role and Connections

**Status:** Canonical unless marked provisional.  
**Role:** Player-facing projection of what the controlled character knows and can infer.

**Owns:** situation clusters; facts/claims; leads; approaches; contradiction presentation; character-sheet estimates; boards.

**Depends on:** `EPISTEMIC_MODEL.md`, `SIMULATION_ONTOLOGY.md`, `ACTION_SYSTEM.md`.

**Feeds:** `THESIS_PROTOTYPE.md`, dialogue, investigation, player legibility.

**Navigation rule:** This file owns the subjects above. Other documents may summarize them, but implementation details should link back here rather than fork a second definition. See `PROJECT_DOCUMENT_MAP.md` for the full dependency graph.


Replace the conventional quest log with a readable interface for what
the character knows, what appears connected, and what they can plausibly
pursue.

The UI is a **knowledge graph presented through situation clustering**,
not a raw graph database.

## Player Mental Model

The player should think:

> "What do I know about this?"

not:

> "Which objective box do I tick next?"

## Situation Cluster

Example:

``` text
MISSING NORTHERN SHIPMENT

People
  Mara
  Mara's brother
  caravan merchant

Places
  Northern road
  Eastern bridge

Things
  grain shipment

Claims
  Mara: brother left Monday
  traveler: saw caravan near bridge Monday evening

Known developments
  bridge damaged Tuesday
  western gate has no remembered arrival

Possible leads
  inspect eastern bridge
  ask caravan merchant
  compare departure records
```

## Node Types

Selectable nodes may include: - Actor - Location - Item - Event -
Claim - Evidence - Institution - Concept - Creature - Material -
Situation

Every node opens the character's current model, not omniscient truth.

## Facts and Claims

UI should visually distinguish: - direct observation; - reported
claim; - institutional record; - deduction; - uncertain inference; -
contradiction.

Do not label truth/falsity unless established by character knowledge.

Every claim should expose provenance naturally:

``` text
Heard from Mara
Tuesday morning
Mara sounded certain
```

## Leads

A Lead is a possible next source of information.

Example:

``` text
Inspect the eastern bridge
Favorable
You know the caravan was seen approaching it before the storm.
```

Leads can arise from: - explicit information; - character deduction; -
known capability; - discovered relationship; - physical evidence.

They are not objectives and need no completion checkbox.

## Approaches

Approaches represent ways to alter the situation.

Examples: - confront; - investigate; - bribe; - steal evidence; -
protect someone; - report; - suppress rumor; - leave town; - exploit
market change.

Approaches are filtered by what the character knows and can conceive.

## Character Reasoning vs Player Reasoning

Recommended hybrid:

-   always show known raw information;
-   never prevent the human from acting on a deduction they personally
    made if the action is otherwise available;
-   relevant attributes/skills can automatically surface deductions and
    contradictions;
-   surfaced deductions show their supporting known facts;
-   low capability means less automatic synthesis, not an artificial
    prohibition on human intelligence.

This makes Intelligence/Investigation meaningful without turning the
game into "your character solved the puzzle for you."

## Character Sheet as Epistemic UI

Clicking an NPC displays what the character knows.

Example early:

``` text
Mara — Fisher
Strength: ?
Perception: Seems high
Disposition: Friendly
Affiliation: Fishing guild
```

Later:

``` text
Perception: 41–48
Known preference: appreciates directness
Known relationship: distrusts Nera
```

Eventually superior knowledge may expose exact values.

## Dialogue Integration

From any node, allow context-sensitive actions.

Actor: - Talk - Ask about... - Tell about... - Accuse - Request -
Inspect known relationship

Item: - Inspect - Ask someone about it - Trace provenance - Use -
Compare material

Claim: - Verify - Ask source - Ask another actor - Compare
contradictions - Report

Location: - Travel - Ask about - Inspect known events - Pin

## Cluster Formation

Clusters should be generated from semantic connectivity and salience.

Candidate signals: - shared event; - shared actors; - shared item; -
causal relation; - conflicting claims; - same unresolved pressure; -
same location/time window.

Avoid clustering everything connected through distant graph edges.

## Cluster Mutation

Situations may: - merge when a causal link is discovered; - split when
apparently connected matters prove independent; - go dormant; -
partially resolve; - reopen; - become historical.

Do not require a binary QuestComplete state.

## Naming

Cluster names should use the character's current understanding.

Early: `Mara's Missing Brother`

Later: `Missing Northern Shipment`

Later: `Eastern Bridge Ambush`

Names may update as understanding changes.

## Information Surfacing

Gameplay channels: - NPC barks; - dialogue; - tavern talk; -
travelers; - notice boards; - guild/institution records; - letters.

The UI records what reached the character; it does not substitute for
information travel.

## Notice Boards

Boards present local, institutionally filtered claims/developments.

Examples:

``` text
CARAVAN OVERDUE
Three days late from northern road.

BUYING RIVER TROUT
Prices unusually high this week.
```

Selecting a notice can create/update a cluster because the character has
now learned it.

## Fuzzy Check Presentation

Use: - Harsh - Unfavorable - Even - Favorable - Very Likely

Reasons should be concise and epistemically valid.

Avoid:

``` text
Persuasion 42 + Affinity 18 - Resolve 31 = 72%
```

Prefer:

``` text
Ask directly — Favorable
You have a good relationship and know she appreciates directness.
```

## Contradictions

Contradiction UI is important.

Example:

``` text
CONFLICTING INFORMATION

Mara:
  Caravan departed Monday.

Shipping ledger:
  Departure recorded Tuesday.
```

The game should not automatically choose a winner.

## Search and Scale

As knowledge grows, provide: - search; - filters; - recent; - pinned; -
people; - places; - materials; - situations; - contradictions; -
unresolved.

Avoid forcing the player to navigate a giant literal node graph.

## Optional Chronicle

Separate from character knowledge, an optional/post-hoc Chronicle can
expose more world history.

It should be clearly distinct from the diegetic knowledge interface.

Possible uses: - after-action review; - retired character/playthrough
history; - "what really happened" reveal; - simulation debugging in
developer mode.

## Research Notes

Neighboring designs validate parts of this approach: - **Shadows of
Doubt** demonstrates the appeal of connecting people and evidence in a
systemic investigation. - **Wildermyth** selects authored events using
targeting criteria such as personality, hooks, relationships, sites, and
other current state, and reduces repetition through recency weighting.
Our interface/system should go beyond discrete events by clustering
continuously changing simulation state. - Social-simulation research
such as **Prom Week / Comme il Faut** supports reusable social rules
rather than exhaustive bespoke branches.

## UI Acceptance Tests

A new player should be able to answer: 1. What is this situation broadly
about? 2. Which parts did I observe vs hear from someone? 3. What
information conflicts? 4. Who/what can I inspect next? 5. Why is a
suggested lead plausible? 6. Which options are suggestions rather than
mandatory objectives? 7. What changed since I last looked?

A knowledgeable player should be able to: - ignore suggested leads; -
form their own theory; - navigate directly to relevant
people/items/places; - exploit knowledge the character UI did not
explicitly synthesize.

## Economic and Historical Knowledge

The same knowledge graph can surface economic/historical reasoning without becoming a separate quest UI.

Examples of nodes/links:

- `Tin is scarce in Redbank` — belief/observation-derived state;
- `Stonevale controls the nearest known tin mine` — known institutional fact/claim;
- `Eastern bridge collapsed Tuesday` — event/evidence;
- `Bronze prices rose after the collapse` — observed correlation;
- `Possible lead: alternate western route` — approach/deduction if known.

The UI should distinguish authoritative records the character has good reason to trust from rumor, estimates, hypotheses, and deductions.

Character capability may surface plausible deductions, but the player remains free to reason beyond what the character automatically suggests.
