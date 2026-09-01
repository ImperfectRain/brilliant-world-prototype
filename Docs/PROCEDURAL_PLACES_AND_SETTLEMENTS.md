# Brilliant Questing — Procedural Places, Settlements, and Spatial History

## Document Role and Connections

**Status:** Canonical unless marked provisional.  
**Role:** Canonical spatial-generation research and design strategy, including settlement history and gameplay topology.

**Owns:** purpose-first place generation; semantic/functional/play graphs; candidate scoring/repair; additive development; procedural sites.

**Depends on:** `DESIGN_CONSTITUTION.md`, `PROCEDURAL_VARIANCE_CONTRACT.md`, `ECONOMY_AND_RESOURCE_CIRCULATION.md`, world history.

**Feeds:** world generation, settlement morphology, dungeons/sites, pressure/situation realization.

**Navigation rule:** This file owns the subjects above. Other documents may summarize them, but implementation details should link back here rather than fork a second definition. See `PROJECT_DOCUMENT_MAP.md` for the full dependency graph.


**Status:** Long-term design and implementation strategy  
**Purpose:** Preserve the procedural-place research, product goals, roadmap fit, Elin feasibility findings, and recommended implementation sequence for a future agentic documentation/roadmap pass.  
**Repository:** https://github.com/ImperfectRain/elin-brilliant-questing  
**Roadmap baseline reviewed:** `fa2c67dc675ef1f5c510bb866d8ff9f2212730e7` (`BQ-039a Harden world-state situation generation`)  
**Date:** 2026-08-30
**Research addendum:** 2026-08-31 — procedural dungeon/scenario feasibility, Elin runtime primitives, and released-mod precedents

---

## 0. Executive decision

Procedural places **fit the current Brilliant Questing architecture extremely well**, but full procedural towns should **not** be inserted into the near-term S5/S6 implementation route.

The current roadmap already contains the correct first half of this idea:

- `BQ-043` needs a findable failed-caravan site.
- `BQ-050` and `BQ-051` establish local demand and business continuity.
- `BQ-053` and `BQ-054` establish organizations and inter-organization relations.
- `BQ-085` and `BQ-086` establish item provenance and location history.
- `BQ-087` through `BQ-092` establish persistent sites, reuse policy, curated location grammars, spatial affordances, causal contents, and candidate scoring.
- `BQ-093` through `BQ-098` establish NPC autonomy and travel.
- `BQ-099` through `BQ-104` establish director-level pacing, diversity, conservation, and anti-template testing.

That is already the correct dependency spine for memorable procedural places.

What the current roadmap **does not yet codify** is the higher-order spatial system that should eventually sit on top of those primitives:

> **Generate a place's purpose, history, social/economic structure, and spatial relationships first; realize those constraints through authored spatial pieces second; then let later history mutate the place additively rather than regenerate it.**

The long-term spatial track should therefore be treated as an extension of S8 rather than a replacement for it.

Recommended doctrine:

> **Do not procedurally draw maps. Generate purposes, relationships, pressures, and constraints, then realize them through authored spatial pieces.**

Recommended settlement doctrine:

> **A generated settlement should be explainable. Every important district, building, route, landmark, and later alteration should exist because something in the settlement's geography, economy, society, or history made it useful.**

Recommended persistence doctrine:

> **Genesis is one-time generation. Development is additive mutation. Never destructively regenerate a visited settlement.**

The ideal product result is not merely "random towns." It is:

> **Every Elin save develops places with their own spatial history.**

---

# 1. Why this belongs in Brilliant Questing

Brilliant Questing is already moving toward a world-state-driven simulation where:

- situations arise from actual pressure,
- actors possess relationships and knowledge,
- organizations can act,
- businesses can succeed or fail,
- travel can succeed or fail,
- locations can accumulate history,
- NPCs can resolve situations without the player,
- the director can prefer depth over novelty.

Spatial generation is the physical counterpart of that architecture.

The existing narrative model is approximately:

```text
world state
    ↓
affordances / pressures
    ↓
candidate situations
    ↓
semantic actions
    ↓
vanilla embodiment
    ↓
recorded history
```

The eventual spatial model should be:

```text
world state / geography / history
    ↓
place purpose
    ↓
functional + social graph
    ↓
spatial requirements
    ↓
candidate layouts
    ↓
authored spatial realization
    ↓
validation / repair
    ↓
persistent Elin zone
    ↓
later additive development
```

The two systems should eventually meet:

```text
WORLD HISTORY
     ↓
SPATIAL CHANGE
     ↓
NEW AFFORDANCES
     ↓
NEW SITUATIONS
     ↓
NEW HISTORY
```

Example:

```text
merchant robbed repeatedly
        ↓
business fails
        ↓
warehouse abandoned
        ↓
isolated empty structure becomes available
        ↓
smugglers occupy it
        ↓
new local criminal affordance
        ↓
new situation
```

This is not a separate city-building feature bolted onto BQ. It is another way for the world model to acquire and expose consequences.

---

# 2. Fit against the current roadmap

## 2.1 S5 — Situations from world state

Current relevant work:

- `BQ-039` — world-state situation generation.
- `BQ-040` — Request / Situation / Opportunity / Event distinction.
- `BQ-041` through `BQ-047` — architectural-proof archetypes.

### Fit

Do **not** add procedural towns here.

S5 should continue proving that BQ can interpret existing Elin state and generate structurally different situations from it.

However, `LocalAffordanceProfile` should remain capable of eventually receiving spatial affordances such as:

```text
market present
isolated warehouse
guarded entrance
shrine
mine
road junction
residential cluster
industrial site
river crossing
abandoned structure
```

No spatial generator is required for S5. Existing vanilla locations can provide these later.

### Long-term interaction

Once spatial affordances exist, BQ-039-style opportunity scoring can become materially better.

Example:

```text
valuable stock
+ weak local safety
+ isolated warehouse
+ skilled thief
= strong theft opportunity
```

instead of relying only on actors and approximate bystander state.

---

## 2.2 S6 — Home, economy, organizations

Current relevant work:

- `BQ-048` Home as consequence surface.
- `BQ-049` residents as narrative actors.
- `BQ-050` coarse local demand.
- `BQ-051` shop/service continuity.
- `BQ-053` organizations act.
- `BQ-054` inter-organization relations.
- `BQ-055` social obligations/favors.

### Fit

These are prerequisites for **meaningful towns**.

A procedural village generated before BQ understands demand, businesses, organizations, and residents would be visually procedural but semantically hollow.

S6 creates the systems that let a town answer:

- Why does this settlement exist?
- What does it produce?
- What does it lack?
- Who controls important services?
- Who lives here?
- Which organizations operate here?
- What changes if a business fails?
- What pressures attract or repel residents?

Future town generation should consume these systems rather than duplicate them.

### Important rule

Do not build a parallel "settlement economy" for the town generator.

The spatial generator should read the same coarse pressures BQ already uses.

---

## 2.3 S7 — Character expression, provenance, location history

Most relevant:

- `BQ-081` callback hooks.
- `BQ-085` item provenance.
- `BQ-086` location history and legends.

### Fit

`BQ-086` is particularly important.

A place should not merely receive a generated name and map. It should accumulate notable events and eventually be understood through its own history.

This provides the semantic foundation for:

- historical scars,
- renamed landmarks,
- ruins,
- memorials,
- inherited buildings,
- changed uses,
- local legends,
- "this used to be X" dialogue,
- reused locations with changed meaning.

Town generation should eventually consume **history as input**, while `BQ-086` records **history as output**.

That creates a closed loop.

---

## 2.4 S8 — Places and autonomy

This is the roadmap stage that already contains most of the required foundation.

The existing standing rule is correct:

> Do not build a general-purpose random dungeon generator. Elin supplies spatial substrate; curated grammars supply spatial meaning; scenario state and history supply identity.

That rule should remain.

### `BQ-087 — First site proof`

This should remain the first spatial milestone.

It proves:

- native zone infrastructure,
- persistence,
- actors/cargo/evidence surviving unload/reload,
- no accidental regeneration.

This is the correct prerequisite for everything in this document.

### `BQ-088 — Location reuse policy`

Also correct.

BQ should prefer:

1. existing vanilla location,
2. existing BQ site that can be recontextualized,
3. old site with useful history,
4. only then create something new.

This is compatible with the future "narrative conservation" principle.

### `BQ-089 — Curated location grammars`

This is effectively the first version of the spatial doctrine.

Current examples:

- bandit camp,
- collapsed mine,
- smuggler cellar,
- occupied farmhouse,
- warehouse,
- makeshift prison.

The important phrase is already present:

> specifying requirements, not geometry.

That should be expanded in the future into **deep spatial structure**.

### `BQ-090 — Spatial affordances`

This is a direct prerequisite for Unexplored-like generation.

Existing affordances include:

- LockedBarrier
- BreakableBarrier
- DiggableBypass
- HiddenPassage
- GuardedThreshold
- EvidenceCache
- PrisonCell
- ObservationPoint
- AlternateExit

These should become nodes/edges/constraints in future spatial graphs.

### `BQ-091 — Scenario decoration and causal contents`

This is exactly aligned with Caves of Qud / URR / history-driven place generation.

Contents should come from the actual situation:

- wealth,
- hunger,
- attack,
- prisoners,
- stolen cargo,
- actual group membership.

No generic filler chest.

Future towns should use the same rule at larger scale:

```text
economic/social/history state
→ physical contents
```

### `BQ-092 — Candidate generation and scoring`

This is one of the strongest existing foundations.

The roadmap already intends to:

- generate several candidates,
- score route diversity,
- score objective separation,
- score evidence distribution,
- test reachability,
- expose rejection reasons.

That same architecture should later scale from micro-sites to settlements.

Do not build town generation as an unrelated system. Reuse candidate-generation/scoring concepts.

### `BQ-093` through `BQ-098`

NPC autonomy, schemes, travel, caravans, and situations coming to the player are what allow settlements and sites to feel alive after generation.

A static procedural town generator without these systems would not achieve the project goal.

---

## 2.5 S9 — Director and diversity

Relevant:

- `BQ-099` salience/exposure budget.
- `BQ-100` director scoring.
- `BQ-101` situation fingerprinting.
- `BQ-102` quality-diversity selection.
- `BQ-103` narrative conservation.
- `BQ-104` anti-template harness.

### Fit

These concepts should eventually gain **spatial equivalents**.

Potential future place fingerprint:

```text
size
district count
centralization
cycle count
road topology
dead-end ratio
route diversity
economic specialization
historical age
historical scar count
authority concentration
service distribution
abandonment level
```

The same principle behind `BQ-101` and `BQ-102` applies:

> Do not mistake different nouns for different experiences.

Two towns with different names and roofs but the same market-square + four houses topology are not meaningfully different.

The spatial generator therefore needs an expressive-range / quality-diversity harness.

---

# 3. Research synthesis

## 3.1 Unexplored — cyclic generation

### Source

Joris Dormans / Unexplored:

- Game Developer, **"Unexplored's Secret: Cyclic Dungeon Generation"**  
  https://www.gamedeveloper.com/design/unexplored-s-secret-cyclic-dungeon-generation-

- Dormans' broader procedural mission/space research should be retained as a conceptual source when the future documentation pass builds the bibliography.

### Valuable principle

Unexplored does not begin with arbitrary geometry and then hope that the resulting level contains interesting navigation.

Its generator works with an abstract mission/navigation structure first.

Core idea:

```text
start
 ├──────── path A ────────┐
 │                         │
 └──────── path B ─────── goal
```

Gameplay patterns can then be embedded in the cycle:

- lock / key,
- shortcut,
- risk / reward,
- one-way path,
- alternate route,
- return route,
- nested subcycle.

Cycles can themselves contain cycles through transformation rules.

### BQ adaptation

For adventure sites, use the concept almost literally.

For settlements, reinterpret "cycle" as a **functional or social loop**.

Trade loop:

```text
road
→ market
→ warehouse
→ workshop
→ market
```

Food loop:

```text
farm
→ storage
→ market
→ inn / households
```

Authority loop:

```text
entrance
→ guard post
→ civic center
→ public square
→ entrance
```

Religious/community loop:

```text
homes
→ shrine
→ cemetery / memorial
→ square
```

The graph represents relationships first. Geometry comes later.

---

## 3.2 Unexplored 2 — Theory of the Place

### Source

Joris Dormans, Game Developer:

**"The Theory of The Place: A level design philosophy for Unexplored 2"**  
https://www.gamedeveloper.com/game-platforms/the-theory-of-the-place-a-level-design-philosophy-for-unexplored-2

### Valuable principle

This is perhaps the most directly applicable source for BQ.

Dormans describes levels in terms of a **deep structure** that expresses relationships among the parts of a place. That abstract structural description is separate from its final geometry, much as a sentence's syntax is separate from the exact words used.

One schematic can therefore produce many geometrically different but structurally coherent places.

### BQ adaptation

Define a `PlacePlan` / `SettlementPlan` that captures the deep structure.

Example:

```text
Purpose:
river crossing + lumber trade

Required parts:
entrance road
ferry/dock
market
storage
lumber yard
residences
inn
small shrine

Relations:
dock near river
storage near dock
market connected to storage
inn near road and market
lumber yard near forest edge
shrine near residences
```

Only later solve physical coordinates.

This is likely the single most important spatial design principle to preserve.

---

## 3.3 Caves of Qud — end-to-end village generation

### Source

GDC Vault:

**"Math for Game Developers: End-to-End Procedural Generation in Caves of Qud"**  
Brian Bucklew and Jason Grinblat  
https://www.gdcvault.com/play/1026313/Math-for-Game-Developers-End

### Valuable principle

Qud treats procedural village generation as a **multi-tier generation problem**.

Its villages can include generated:

- histories,
- cultures,
- architectural styles,
- storytelling traditions,
- NPCs,
- quests.

The important lesson is not any one generator. It is that higher-level generated facts constrain lower-level output.

### BQ adaptation

Generate semantic history before final physical realization.

Example:

```text
17 years ago:
logging camp founded

12 years ago:
warehouse destroyed by fire

10 years ago:
merchant family financed rebuilding

4 years ago:
bandit attacks increased

1 year ago:
shrine built after epidemic
```

Spatial requirements derived from history:

```text
older logging core
rebuilt warehouse
newer merchant structures
guard infrastructure facing road
memorial or shrine
remaining scar from fire
```

The place now contains spatial archaeology.

---

## 3.4 Ultima Ratio Regum — chains of meaning

### Source

Game Developer:

**"The 10-Year Journey of Ultima Ratio Regum: The Culture-Generating Roguelike"**  
https://www.gamedeveloper.com/design/the-10-year-journey-of-ultima-ratio-regum-the-culture-generating-roguelike

### Valuable principle

URR's most useful concept is **chains of meaning**.

One generator consumes the output of another instead of every subsystem rolling unrelated random facts.

Bad:

```text
religion = sun
roof = blue
industry = fishing
layout = circular
```

Good:

```text
coastal geography
→ fishing economy
→ dock-centered trade
→ merchant wealth
→ merchant political influence
→ guild-funded shrine
→ maritime shrine motifs
→ wealthy district around guild center
```

### BQ adaptation

Use explicit causal chains:

```text
CAUSE
→ PRESSURE
→ INSTITUTION
→ SPATIAL REQUIREMENT
→ PHYSICAL EXPRESSION
```

Example:

```text
frequent raids
→ security pressure
→ permanent guard presence
→ controlled approach
→ gate / guard post / defensive wall fragments
```

Every important town feature should be traceable backward.

---

## 3.5 Dwarf Fortress — history creates present state

### Valuable principle

Dwarf Fortress matters less here as a direct layout generator and more as proof that simulated history makes places personally memorable.

The lesson:

> A place's present condition should be explainable by things that happened there.

### BQ adaptation

Settlement morphology can change through history:

```text
village
→ mineral discovery
→ miners arrive
→ workshops develop
→ merchant wealth rises
→ guards added
→ mine exhausted
→ workers leave
→ industrial quarter declines
```

The player sees the final town but can discover the causal history.

BQ should aim for this relationship between **history and morphology**, without trying to simulate DF's entire world.

---

## 3.6 Shadows of Doubt — space supports inhabitants

### Sources

ColePowered Games:

**Shadows of Doubt DevBlog 13: Creating Procedural Interiors**  
https://colepowered.com/shadows-of-doubt-devblog-13-creating-procedural-interiors/

### Valuable principle

A procedural city becomes believable because spaces serve simulated people.

The hierarchy is roughly:

```text
city
→ building
→ floor
→ address
→ room
→ furnishing
```

Each layer constrains the next.

### BQ adaptation

Use hierarchical settlement generation:

```text
settlement
→ district
→ lot/site
→ building
→ room
→ object
```

A blacksmith's building should not simply be a house with a smith NPC inserted.

Its function should influence:

- location,
- entrances,
- work area,
- storage,
- surrounding activity,
- nearby supporting uses.

BQ does not need Shadows of Doubt's scale. It needs the hierarchy.

---

## 3.7 Minecraft jigsaw structures — authored modular assembly

### Sources

Microsoft Learn:

**Introduction to Jigsaw Structures**  
https://learn.microsoft.com/en-us/minecraft/creator/documents/structures/introductiontojigsawstructures?view=minecraft-bedrock-stable

**Bedrock Editor Jigsaws**  
https://learn.microsoft.com/en-us/minecraft/creator/documents/bedrockeditor/editorjigsaws?view=minecraft-bedrock-stable

### Valuable principle

Minecraft can assemble large structures from authored templates connected through explicit sockets/pools.

Useful concepts:

- authored modules,
- connection points,
- template pools,
- weighted alternatives,
- recursion depth,
- size constraints,
- deterministic seeds,
- validation.

### BQ adaptation

Use authored Elin map pieces rather than generate every building tile-by-tile.

Potential metadata:

```text
piece id
function tags
entrance sockets
road sockets
yard sockets
allowed rotations
district compatibility
minimum clearance
resident capacity
workplace capacity
wealth tier
age/style tags
required adjacent affordances
forbidden adjacent affordances
```

Authored pieces preserve Elin's visual quality while procedural composition produces variety.

---

## 3.8 Bad North / Townscaper — constraint solving is a realization tool

### Source

Game Developer:

**"How Townscaper Works: A Story Four Games in the Making"**  
https://www.gamedeveloper.com/game-platforms/how-townscaper-works-a-story-four-games-in-the-making

### Valuable principle

Bad North uses a Wave Function Collapse-inspired constraint system over authored terrain pieces, but still requires gameplay constraints such as navigation and usable coastlines.

Townscaper further demonstrates:

- topology-driven local realization,
- separate structural and decorative passes,
- special high-priority "recipes",
- local constraint propagation.

### BQ adaptation

Do **not** make WFC the high-level town generator.

Use WFC-like or adjacency constraint techniques late:

```text
meaning
→ district graph
→ roads / lots
→ building pieces
→ local adjacency solver
→ roof / fence / path / clutter / vegetation polish
```

Constraint solving is good at local coherence, not civic meaning.

---

# 4. Core spatial doctrine

## 4.1 Deep structure before surface structure

Every generated place should have at least two representations:

### Semantic / deep representation

```text
why it exists
who uses it
what functions it performs
what pressures shaped it
what history occurred
what must connect
what should remain separate
what routes must exist
```

### Physical / surface representation

```text
tiles
roads
walls
doors
buildings
objects
NPC spawn/materialization points
```

Do not allow physical geometry to become the authoritative meaning of a place.

The semantic plan should survive if realization changes.

---

## 4.2 Meaning before randomness

Randomness selects among valid expressions.

It should not invent disconnected facts.

Prefer:

```text
river
→ ferry
→ trade
→ market
```

over:

```text
river = yes
ferry = random yes
market = random yes
```

---

## 4.3 Authored atoms, procedural composition

Spatial generation should follow the same doctrine as BQ narrative generation.

Narrative:

```text
authored fragments / storylets
+
procedural casting / pressures / state
```

Spatial:

```text
authored map pieces / transformations
+
procedural purpose / topology / history
```

Avoid attempting to procedurally synthesize all aesthetics.

---

## 4.4 Generate several candidates, then choose

Never trust a single generated layout.

Pipeline:

```text
semantic plan
→ candidate A
→ candidate B
→ candidate C
→ candidate D
→ validation/scoring
→ best valid candidate
```

Score:

- reachability,
- route diversity,
- objective separation,
- functional relationships,
- district accessibility,
- path length,
- dead-end quality,
- landmark legibility,
- site-specific requirements.

Expose rejection reasons in debug tooling.

This directly extends `BQ-092`.

---

## 4.5 Repair rather than blindly restart

Where feasible:

```text
generate
→ validate
→ identify violated constraints
→ repair local region
→ validate again
```

Do not accept broken geometry because the seed was unlucky.

For early prototypes, full regeneration is acceptable. Long term, local repair will preserve expressive range and reduce generation failures.

---

# 5. Settlement generation model

## 5.1 Pass 1 — Purpose

Ask:

> Why does this settlement exist?

Examples:

- river crossing,
- mining,
- lumber,
- farming,
- pilgrimage,
- trade junction,
- defensive outpost,
- fishing,
- ranching,
- research/excavation,
- refugee settlement,
- organization stronghold.

Purpose establishes initial constraints.

---

## 5.2 Pass 2 — Geography

Read available environmental state:

- coast/river,
- road,
- mountain/hill,
- forest,
- nearby resource site,
- surrounding vanilla world-map context.

Do not create features the physical region cannot support.

---

## 5.3 Pass 3 — Founding/history

Generate a bounded history consisting of meaningful transformations, not thousands of simulated days.

Examples:

- founded,
- expanded,
- burned,
- raided,
- rebuilt,
- industry discovered,
- industry declined,
- leader changed,
- migration wave,
- epidemic,
- shrine constructed,
- business collapse,
- organization arrived,
- disaster.

History should be sparse enough that each event can leave a readable trace.

---

## 5.4 Pass 4 — Population and institutions

Establish:

- approximate population,
- households,
- workplaces,
- services,
- authority,
- religious presence,
- organizations,
- major relationships,
- economic specialization.

Use existing BQ systems wherever possible.

No duplicate organization/economy model.

---

## 5.5 Pass 5 — Functional graph

Create nodes such as:

```text
Entrance
Market
Residential
Industry
Worship
Authority
Agriculture
Storage
Inn
Dock
Mine
Landmark
Abandoned
```

Edges/constraints:

```text
MustConnect
PreferNear
PreferFar
Supplies
Serves
ControlledBy
Overlooks
RequiresAccess
Avoids
```

This graph is the settlement's Unexplored-style deep structure.

---

## 5.6 Pass 6 — District graph

For larger settlements, group functions into districts.

Small hamlet:

```text
civic/core
productive edge
residential cluster
roadside services
```

Town:

```text
market
artisan
residential
temple
administrative
poor outskirts
agricultural fringe
```

Districts should emerge from functional requirements, not arbitrary flavor.

---

## 5.7 Pass 7 — Roads, lots, and physical realization

Solve physical space against:

- geography,
- required connections,
- separation constraints,
- size constraints,
- entrances,
- major landmarks.

Then assign authored building/map pieces.

---

## 5.8 Pass 8 — Interiors

Use hierarchy and function.

```text
building role
→ required rooms
→ spatial template / module selection
→ furniture/content
```

Examples:

Blacksmith:

- work area,
- heat/forge affordance,
- storage,
- owner/private area if applicable.

Inn:

- public room,
- sleeping capacity,
- service/access relationship.

Do not create generic interiors and add labels afterward.

---

## 5.9 Pass 9 — Historical transformations

After constructing the "base" settlement, apply history.

Examples:

### Fire scar

```text
requires:
building cluster

effects:
damaged/rebuilt subset
material variation
rubble/empty foundation
memorial chance
changed spacing/firebreak
```

### Prosperity expansion

```text
requires:
available edge

effects:
new shop
improved road
wealthier decoration
newer structure style
```

### Defensive growth

```text
requires:
threat history

effects:
guard post
controlled entrance
wall/fence fragments
watch point
```

### Decline

```text
effects:
vacant homes
closed workshop
overgrowth
reduced maintenance
repurposed structure
```

These should be authored transformations composed procedurally.

---

## 5.10 Pass 10 — Decoration

Only after structure and history are valid:

- paths,
- fencing,
- gardens,
- clutter,
- signs,
- vegetation,
- roof/detail variants,
- local texture/material variation.

Decoration should reinforce semantic state.

A struggling settlement should not receive the same polish pass as a prosperous one.

---

## 5.11 Pass 11 — Validation

Validate at least:

- reachable entrances,
- valid building access,
- route requirements,
- no critical isolation,
- no inaccessible NPC/service spawn,
- no overlapping incompatible pieces,
- required spatial affordances present,
- required alternate routes actually work.

---

# 6. Procedural adventure-site generation

Adventure sites should come before towns. **Procedural scenario dungeons should be treated as a major BQ vertical system, not merely a stepping stone to procedural towns.** Elin appears substantially better suited to bounded, generated adventure experiences than to dynamically evolving settlements in the near term.

Recommended early grammars:

- bandit camp,
- ruined shrine,
- abandoned farm,
- logging camp,
- mine,
- smuggler cache,
- caravan wreck/camp,
- refugee camp,
- hermit's house,
- excavation,
- temporary festival site,
- small prison/holding site.

These are safer because BQ owns them from genesis.

## Unexplored-style site graph

Example missing-person mine:

```text
ENTRY
  │
  ├──────────────┐
  │              │
FOREMAN CLUE   COLLAPSED TUNNEL
  │              │
  │          alternate tool
  │              │
  └────────→ INNER MINE
                 │
              SURVIVOR
```

The abstract graph preserves:

- alternate route,
- clue route,
- obstacle,
- return structure,
- objective separation.

Different physical maps can realize the same deep graph.

This should grow naturally from `BQ-089` + `BQ-090` + `BQ-092`.

---

---

# 6A. Procedural scenario dungeons — revised high-value direction

## 6A.1 Product decision

The procedural-place research should no longer treat adventure sites only as technical preparation for towns. **Procedural scenario dungeons are independently valuable and may be one of BQ's strongest player-facing systems.**

Vanilla Nefias demonstrate that Elin already supplies dungeon substrate, combat, digging, locks, traps, destructible terrain, detection, stairs, zone transitions, and procedural terrain. BQ's opportunity is to add the layer vanilla Nefias largely lack:

```text
why this place exists / what happened here
→ scenario graph
→ navigation graph
→ spatial problems and alternate approaches
→ authored spatial realization
→ causal inhabitants / hazards / evidence / loot
→ persistent narrative consequences
```

The target is not primarily "more complicated random geometry." It is a dungeon whose structure and contents express a generated situation.

## 6A.2 Procedural problems, not assumed puzzle infrastructure

A vanilla-play and decompile review did **not** establish a generalized Zelda-like environmental puzzle framework in Elin. BQ should therefore distinguish:

- **spatial/systemic problems**, which can be built from verified Elin verbs;
- **BQ-authored puzzle mechanics**, which require custom state/interactables and separate verification.

Near-term doctrine:

> **Do not generate puzzles unless BQ deliberately owns and verifies the puzzle mechanic. Generate spatial problems with multiple systemic solutions.**

Examples:

```text
locked / guarded threshold
├─ obtain or steal access
├─ lockpick where vanilla permits
├─ dig/break a bypass where terrain permits
├─ discover alternate route
└─ use a character/build-specific systemic option if verified
```

```text
collapsed mine route
├─ spend mining/tool resources to force passage
└─ take longer hostile/trapped detour
```

The interesting decision is resource, risk, information, build capability, and route choice rather than solving an arbitrary riddle.

## 6A.3 Verified/promising Elin primitive vocabulary

The later research pass found or reinforced the following engine concepts as promising building blocks. Each still needs exact-build evidence classification before BQ depends on it:

- doors and explicit open/closed state;
- locks and lock interaction;
- diggable/destructible terrain through ordinary Elin systems;
- floor traps / stepped-on behavior and disarming/detection interactions;
- toggle/lever-style Trait behavior;
- card/object state such as `isOn`;
- detectors/search behavior;
- stairs and zone transitions;
- locked exits and zone-defined exit-unlock conditions (`TraitStairsLocked` / `Zone.CanUnlockExit` family);
- custom `Trait`, `Act`, and `Zone` subclasses;
- Drama flags/counters/conditional branches and custom C# invocation for authored scenario logic;
- Harmony hooks where a stable vanilla extension point is absent;
- runtime map-piece application through the vanilla `GenBounds.TryAddMapPiece` → `PartialMap.Apply(...)` path.

This is enough to justify a bounded scenario framework even without a native generalized puzzle system.

## 6A.4 Confidence tiers for scenario mechanics

### Tier 1 — compose existing/vanilla-like mechanics

Prioritize:

- lock/key or access + alternate-entry cycles;
- blocked route versus costly/dangerous detour;
- trapped route versus safe long route;
- guarded thresholds;
- diggable/breakable shortcuts;
- hidden routes and evidence caches;
- detection/search objectives;
- locked descent whose unlock condition is scenario-defined;
- multiple enemy populations occupying different layers/regions;
- causal loot/cargo/evidence placement.

These are the closest fit to existing BQ-090 affordances and should be the first procedural-dungeon vocabulary.

### Tier 2 — small BQ-owned scenario state machine

Promising after a bounded spike:

- multiple switches controlling a gate;
- simple switch sequences;
- timed gates;
- occupancy/pressure mechanisms where the relevant occupancy semantics are verified;
- scenario-state-driven encounter activation;
- state-dependent room/map-piece selection;
- interactions that unlock an exit, reveal evidence, change hostility, or enable a route.

These should use generic reusable primitives rather than bespoke C# per dungeon.

### Tier 3 — new gameplay mechanics, not assumed Elin capability

Treat as optional future work:

- water-level simulation;
- movable-block puzzles;
- beam/light routing;
- rotating bridges;
- electrical/power networks;
- complex weight simulation;
- physics puzzles.

Do not put these on the critical dungeon path merely because custom Traits could theoretically implement them.

## 6A.5 Generic Trigger → Condition → Effect scenario language

A high-leverage future primitive is a small declarative BQ scenario state machine:

```text
Trigger
- Interact
- StepOn
- EnterArea
- Kill
- Destroy
- PossessItem
- Read
- Talk
- CounterReached

Condition
- scenario flag/counter
- actor alive/dead
- item present
- switch/object state
- prior trigger
- faction/relationship state
- spatial occupancy (only where verified)

Effect
- toggle/open/close object
- unlock exit
- reveal object/evidence
- activate encounter
- alter scenario state
- change hostility where safe
- show dialogue/message
- invoke a bounded semantic action
```

Authored `.mp` pieces can expose semantic sockets/anchors such as:

```text
Switch_A
Gate_Main
Evidence_03
Spawn_Reinforcement
Objective_Prisoner
Exit_LowerLevel
```

The procedural planner connects these sockets according to the scenario graph. This creates a compact reusable scenario language without embedding unique implementation logic into every generated dungeon.

## 6A.6 Dungeon ecology and causal occupancy

Dungeon populations should not be a flat depth-scaled monster table when BQ has enough context to explain them.

Example:

```text
upper mine = recent bandit occupation
middle mine = abandoned original infrastructure
lower mine = subterranean native creatures
sealed region = source of original abandonment
```

Spatial state should reflect interactions:

```text
bandits fear lower creatures
→ barricade shaft
→ player can leave barricade intact or breach it
→ breaching can allow populations to collide
```

Where vanilla AI/hostility actually supports faction-on-faction behavior, this becomes a systemic solution. Where it does not, do not fake the promise.

## 6A.7 Generated investigations as dungeon scenarios

Not every adventure site needs a conventional boss objective. BQ can generate truth first and physical evidence second.

Example failed caravan:

```text
TRUE HISTORY
caravan attacked
→ guard killed near road
→ driver fled east
→ survivors sheltered in cave
→ attackers carried cargo northwest

PHYSICAL EXPRESSION
road camp
→ ambush evidence
├─ survivor trail → cave shelter
└─ cargo trail → hideout/storage
```

The player may discover these in any order and may never reconstruct the complete truth. This uses BQ's narrative architecture to create exploration that vanilla Nefias cannot provide through geometry alone.

## 6A.8 First recommended dungeon proof

Do **not** begin with a generalized replacement Nefia generator.

Build one bounded authored BQ dungeon/site whose **scenario graph is generated**. A good first proof is an abandoned/occupied mine using roughly 8–12 authored spatial pieces. Require:

- at least one meaningful loop;
- one locked/guarded threshold;
- one diggable or breakable bypass;
- one trapped or hazardous route;
- one optional hidden route;
- one scenario-state objective;
- one controlled/locked descent or exit condition;
- two causally distinct occupant regions if vanilla hostility semantics support it;
- evidence explaining the site's state;
- causal rather than filler rewards.

Generate many abstract variants before rendering. The proof succeeds only if the same authored atoms produce meaningfully different navigation/problem structures.

## 6A.9 Dungeon candidate scoring

Extend BQ-092-style candidate generation specifically for adventure sites. Reject candidates with:

- unreachable objectives;
- keys/access appearing only after mandatory locks;
- alternate routes that collapse into the same experience;
- useless loops;
- trivial shortcuts;
- excessive linearity;
- pathological backtracking;
- huge low-information corridors;
- inaccessible evidence;
- route promises unsupported by actual Elin mechanics.

Score survivors on:

- route diversity;
- loop quality;
- risk/reward separation;
- mechanical/verb diversity;
- exploration density;
- secret quality;
- landmark distribution;
- objective separation;
- history readability;
- encounter/ecology variety.

The player sees the selected valid candidate, not raw generator output.

## 6A.10 Released-mod precedent and what it proves

A research pass over released Elin mods found useful precedent for changing Nefia-level behavior and hooking dungeon/floor transitions. In particular, mods such as `SpecialNefia` demonstrate that community mods can attach substantial special rules to Nefia experiences (enemy/rule/hazard/composition changes), while action-hook examples demonstrate interception around Nefia entry/floor/stair activity.

Treat these as **precedent that dungeon-scoped rule layers are viable**, not as proof of every BQ mechanism. Future documentation agents should inspect current source/version of any referenced mod before promoting a specific technique into the API evidence registry.

## 6A.11 Product north star for procedural dungeons

Weak:

> "This Nefia has a different layout."

Better:

> "This mine has several routes and I chose to dig around the guarded shaft."

Strong:

> "The mine was abandoned after an accident, bandits moved into the upper galleries and barricaded the lower shaft because of what was living below. I found the old maintenance route, opened the sealed section, and the situation changed because those groups could now reach each other."

The desired player-facing promise is:

> **You find an adventure site because something happened there. Its layout reflects what the place was for, its contents reflect what happened afterward, and its obstacles can be approached through Elin's systemic verbs.**

---

# 7. Elin feasibility — what is currently supported

The spatial plan is plausible because Elin already exposes several useful primitives.

Important distinction:

> **Source/decompile capability is not runtime-semantic proof.**

Every write path must pass BQ's existing evidence standards.

---

## 7.1 Generated/random zone maps

Elin's Zone source data supports random generation through `idProfile` when no map file is found.

Current documented profiles include various surface/dungeon/mine/random profiles.

Implication:

- BQ does not need to create every terrain substrate itself.
- Vanilla generation can provide low-level spatial substrate where appropriate.
- BQ can focus on semantic placement/overlay where technically safe.

Source:

https://elin-modding-resources.github.io/Elin.Docs/articles/10_Source%20Sheets/zone

---

## 7.2 Existing-save zone insertion with `addMap`

Elin's modding docs state that `addMap` checks on game load and can create/place a mod zone into existing saves if it does not already exist.

Implication:

- Persistent new locations are not inherently restricted to new-game worldgen.
- Static/predeclared mod zones can be introduced safely through supported infrastructure.

Caveat:

- `addMap` is not automatically equivalent to arbitrary runtime procedural site creation.
- Dynamic BQ sites still require exact-build proof.

---

## 7.3 `Region.CreateRandomSite`

Current decompiled Elin exposes `Region.CreateRandomSite(...)`.

The implementation uses `SpatialGen.Create(... register: true ...)`.

Source:

https://elin-modding-resources.github.io/Elin-Decompiled/classRegion.html

Implication:

Dynamic registered world-map sites are a vanilla concept.

This is highly promising for BQ generated micro-sites.

Still verify:

- persistence,
- identity,
- save/load,
- world-map placement,
- removal/expiry behavior,
- compatibility after mod disable,
- behavior across Elin updates.

---

## 7.4 `.mp` map pieces and vanilla runtime application

Elin's docs explicitly describe `.mp` files as rectangular map pieces that can be exported/imported in build mode.

A later decompile/released-mod research pass materially strengthened this evidence: current decompiled vanilla code exposes `GenBounds.TryAddMapPiece()`, which obtains a `PartialMap`, finds suitable bounds, and applies it through `PartialMap.Apply(...)`. Vanilla generation/event code calls this path, including zone-generation use.

This changes the evidence status from **"runtime map-piece placement unknown"** to **"a vanilla runtime map-piece application path exists; BQ-specific authored-piece loading, lifecycle, persistence, and exact-build behavior still require verification."**

Source:

https://elin-modding-resources.github.io/Elin.Docs/articles/10_Source%20Sheets/zone

This is potentially the strongest primitive for authored spatial modules.

However:

> Editor support alone is still insufficient evidence, but decompile evidence now establishes that vanilla itself has a programmatic map-piece application path.

The future technical spike should verify the exact installed-build call chain around `GenBounds.TryAddMapPiece`, `MapPiece.Instance.GetMap`, bounds selection, and `PartialMap.Apply`, then prove that BQ-authored pieces can be selected/applied safely and survive the intended zone lifecycle.

Do not promote this to runtime-semantic verified until tested in a real save.

---

## 7.5 Visited-zone persistence

Elin docs state that once a player enters a zone, that zone keeps its own map copy in the save; later source `.z` updates are no longer consulted unless the map is regenerated.

Source:

https://elin-modding-resources.github.io/Elin.Docs/articles/10_Source%20Sheets/zone

This is a critical constraint.

It strongly implies:

### Never do

```text
existing town
→ regenerate from new source layout
```

### Prefer

```text
existing town
→ preserve save-owned map
→ apply bounded additive mutation
```

That is also the superior narrative design.

---

# 8. Genesis versus Development

This distinction should become explicit in future design documentation.

## Genesis

Runs once.

Responsible for:

- initial purpose,
- initial history,
- settlement/site graph,
- initial layout,
- initial physical realization,
- initial residents/institutions,
- initial verification.

After successful materialization, the physical map becomes save-owned.

## Development

Runs over time.

Responsible for:

- occupancy changes,
- business opening/closing,
- construction projects,
- abandonment,
- ownership changes,
- small additions,
- repairs,
- memorials,
- repurposing,
- satellite sites.

Development must not reconstruct the original map from scratch.

---

# 9. Additive settlement evolution

Recommended long-term progression:

## Phase A — Semantic development only

No map writes.

Examples:

- business owner changes,
- resident arrives,
- service changes,
- organization influence changes,
- business state changes.

This is largely S6/S8 work.

## Phase B — Interior reuse

Existing buildings acquire new functions/occupants where vanilla permits.

Still minimal physical mutation.

## Phase C — Small additive objects

Examples:

- market stall,
- shrine object,
- furniture,
- field,
- fence,
- sign,
- memorial.

## Phase D — New small structures

Examples:

- workshop,
- shed,
- guard post,
- farm building.

Only after runtime map mutation is proven.

## Phase E — District expansion

Add new building clusters without altering player-modified core areas.

## Phase F — Satellite sites

Prefer separate nearby sites:

- farmstead,
- mine,
- lumber camp,
- shrine,
- merchant outpost,
- refugee camp.

This may be technically safer than mutating vanilla towns.

## Phase G — New settlements

Only after all earlier persistence primitives are reliable.

---

# 10. Satellite settlements may be the safest high-value path

Instead of immediately expanding Mysilia itself:

```text
Mysilia
 ├─ nearby lumber camp
 ├─ farmstead
 ├─ shrine
 └─ merchant outpost
```

These can be:

- spawned through native site infrastructure,
- owned by BQ from genesis,
- independently persisted,
- promoted semantically over time.

A satellite can evolve:

```text
mine camp
→ workers arrive
→ trader follows
→ food demand
→ permanent homes
→ service appears
→ recognized hamlet
```

This achieves settlement growth while reducing risk to vanilla maps.

---

# 11. Settlement lifecycle

Long-term states should be emergent, not fixed templates:

```text
Founding
→ Growth
→ Stable
→ Prosperous
→ Stagnating
→ Declining
→ Abandoned
→ Reoccupied
```

Not every settlement passes through all states.

Example:

```text
iron discovered
→ mining camp
→ population growth
→ workshops
→ merchant presence
→ mine exhausted
→ workers leave
→ shop fails
→ remaining residents depart
→ abandoned mining settlement
```

Later:

```text
bandits occupy ruins
```

or:

```text
new mineral seam discovered
→ reoccupation
```

The physical place becomes a long-lived narrative object.

---

# 12. Spatial affordances should feed narrative generation

Eventually add structured spatial affordances to the world-state layer.

Potential vocabulary:

```text
Market
Workshop
Warehouse
Mine
Farm
Inn
Shrine
AuthoritySite
GuardPost
RoadJunction
RiverCrossing
Dock
IsolatedBuilding
AbandonedBuilding
PublicSquare
PoorDistrict
WealthyDistrict
HiddenRoute
ControlledEntrance
ObservationPoint
Storage
```

Potential relations:

```text
Near
FarFrom
ConnectedTo
ControlledBy
Supplies
VisibleFrom
IsolatedFrom
InsideDistrict
```

Then narrative generation can consume geography.

Examples:

### Theft

```text
valuable stock
+ isolated warehouse
+ weak security
+ thief means
→ strong theft opportunity
```

### Smuggling

```text
dock
+ warehouse
+ hidden route
+ authority pressure
→ smuggling opportunity
```

### Protest

```text
public square
+ grievance
+ organization presence
→ public confrontation opportunity
```

### Religious dispute

```text
shared square
+ competing worship sites
+ recent insult
→ social tension
```

This is where procedural spatial structure becomes gameplay rather than scenery.

---

# 13. Town memorability rules

A town should not be considered successful merely because its seed is unique.

A memorable generated settlement should satisfy several of these:

1. **Readable purpose**  
   The player can infer what supports the town.

2. **Distinct spatial topology**  
   Routes and districts differ experientially, not just cosmetically.

3. **Named recurring people**  
   Important NPCs are connected to place functions.

4. **Visible history**  
   At least one meaningful event has a physical or social trace.

5. **Local tensions**  
   The settlement's current state supports distinctive situations.

6. **Functional landmarks**  
   Landmarks matter to activity/history, rather than being decoration only.

7. **Change over time**  
   Returning later reveals continuity.

8. **Explainability**  
   Debug tooling can say why important features exist.

---

# 14. Expressive-range and anti-template testing

Procedural variety must be measured.

Potential headless metrics:

```text
settlement size
district count
graph degree distribution
cycle count
road/path topology
average shortest path
dead-end ratio
centralization
building density
service distribution
economic specialization
authority concentration
historical scar count
abandonment ratio
landmark count
route diversity
```

Generate thousands of abstract settlement graphs before rendering them.

Questions:

- Are 80% functionally the same?
- Are certain loops always generated?
- Are all markets central?
- Do every mine towns look identical?
- Does one district structure dominate?
- Do "different" towns only differ by nouns?

This is the spatial analogue of `BQ-104 Anti-template test harness`.

Eventually use quality-diversity selection similar to `BQ-102`.

---

# 15. Suggested long-term spatial track

Do not necessarily insert these exact IDs into the current canonical roadmap yet. They are proposed planning units for a future agentic roadmap pass.

## P01 — Spatial plan representation

Build an abstract `PlacePlan` / graph representation only.

No Elin writes.

Done when:

- several grammars produce valid abstract structures,
- graph is deterministic,
- inspector can explain every node/edge.

## P02 — First generated micro-site

Build on `BQ-087`.

Use native Elin zone/site infrastructure.

Done when persistence survives full save/unload/reload/return.

## P03 — Authored modular piece library

Prove programmatic placement of a small authored spatial piece.

Do not generalize until runtime verified.

## P04 — Cyclic adventure-site grammar

Build an Unexplored-inspired site with multiple meaningful routes.

Done when one objective can be reached through at least three distinct spatial approaches.

## P05 — Candidate scoring / expressive-range harness

Extend `BQ-092`.

Generate many candidates and expose selection/rejection reason.

## P06 — History-conditioned site

Generate same semantic site under different histories and produce materially different physical state.

## P07 — Tiny generated hamlet

Target:

- 5–12 residents,
- 4–8 important structures,
- 1–3 industries/services,
- one civic/community node.

Small enough for players to remember everyone.

## P08 — Functional districts

Scale from hamlet to village/town through district graphs.

## P09 — Additive development spike

On a disposable BQ-owned site:

- add one structure/object,
- save,
- reload,
- leave/re-enter,
- advance time,
- reload again,
- verify exact persistence.

## P10 — Satellite settlement lifecycle

Allow camp/outpost to develop semantically and physically.

## P11 — Existing vanilla-town additive change

Only after BQ-owned site mutation is hardened.

Strictly bounded and reversible/fail-closed.

## P12 — Full settlement lifecycle

Founding → growth → decline → abandonment → reuse.

---

# 16. Recommended roadmap placement

## Before launch / current 1.0 route

Keep current S8:

```text
BQ-087
→ BQ-088
→ BQ-089
→ BQ-090
→ BQ-091
→ BQ-092
```

These are enough for 1.0 meaningful sites.

Do not make large procedural towns a 1.0 dependency unless development unexpectedly proves extremely cheap and safe.

## 1.x / post-1.0 expansion

Recommended:

```text
location history
+ economy/business
+ organizations
+ autonomy/travel
+ site grammars
+ spatial affordances
+ candidate scoring
        ↓
procedural-place expansion track
```

The first post-launch spatial goal should be **better generated sites**, not cities.

Then tiny hamlets.

Then settlement evolution.

Then vanilla-town integration.

---

# 17. Major technical risks

## Risk 1 — BQ use of vanilla runtime map-piece placement is not yet semantically verified

Decompile evidence establishes a vanilla runtime `TryAddMapPiece` / `PartialMap.Apply` path. What remains unproven is BQ-authored piece loading/application and lifecycle behavior in the exact supported Elin build.

Mitigation:

- exact-build API inspection,
- bounded spike,
- disposable save,
- persistence test.

## Risk 2 — Destructive regeneration corrupts player history

Mitigation:

- genesis/development split,
- never regenerate visited settlements,
- additive writes only.

## Risk 3 — Player construction collisions

A town may contain player-built objects.

Mitigation:

- never assume empty tiles,
- maintain protected/occupied masks,
- only add into verified free regions,
- prefer satellite zones.

## Risk 4 — NPC duplication

Generated/resident NPCs may be materialized twice across reload/zone lifecycle.

Mitigation:

- stable BQ identity,
- vanilla binding verification,
- save/load tests,
- BQ owns semantic identity, vanilla owns physical Chara.

## Risk 5 — Procedural geometry looks technically varied but experientially same

Mitigation:

- deep structure,
- expressive-range metrics,
- candidate scoring,
- authored grammar variety,
- quality-diversity selection.

## Risk 6 — Scope turns BQ into a city-builder

Mitigation:

- spatial changes arise from BQ consequences,
- no player zoning/min-max management layer,
- use coarse economy,
- retain Elin as the substrate.

## Risk 7 — New systems duplicate vanilla

Mitigation:

- vanilla owns terrain/pathfinding/routine activity,
- BQ owns semantic reasons/history,
- use native site/zone infrastructure wherever verified.

---

# 18. Runtime evidence gate before physical settlement development

Before making physical town evolution a committed product feature, run this exact class of experiment.

On a disposable save:

1. Create or enter a BQ-owned persistent site through verified native infrastructure.
2. Materialize one authored addition through the intended runtime primitive.
3. Save.
4. Quit fully.
5. Reload.
6. Verify physical addition.
7. Leave zone.
8. Re-enter.
9. Verify again.
10. Advance several in-game days.
11. Save/quit/reload.
12. Verify again.
13. Verify NPC/path/service behavior around the addition.
14. Where feasible, disable BQ and confirm the save remains healthy.
15. Record exact Elin build and evidence level.

Do not accept "it compiled" or "the editor can do it" as proof.

---

# 19. Source register

These are the high-value external sources identified during the procedural-place research pass.

## Unexplored

Joris Dormans / Game Developer  
**Unexplored's Secret: Cyclic Dungeon Generation**  
https://www.gamedeveloper.com/design/unexplored-s-secret-cyclic-dungeon-generation-

Key use:

- mission graph before geometry,
- cyclic navigation,
- nested transformations,
- alternate routes,
- gameplay topology.

## Unexplored 2

Joris Dormans / Game Developer  
**The Theory of The Place: A level design philosophy for Unexplored 2**  
https://www.gamedeveloper.com/game-platforms/the-theory-of-the-place-a-level-design-philosophy-for-unexplored-2

Key use:

- deep structure vs surface geometry,
- structural anatomy of believable places,
- one abstract schema supporting many realizations.

## Caves of Qud

GDC Vault  
Brian Bucklew / Jason Grinblat  
**Math for Game Developers: End-to-End Procedural Generation in Caves of Qud**  
https://www.gdcvault.com/play/1026313/Math-for-Game-Developers-End

Key use:

- multi-tier generation,
- history/culture/architecture/NPC/quest integration,
- generator outputs feeding other generators.

## Ultima Ratio Regum

Game Developer  
**The 10-Year Journey of Ultima Ratio Regum: The Culture-Generating Roguelike**  
https://www.gamedeveloper.com/design/the-10-year-journey-of-ultima-ratio-regum-the-culture-generating-roguelike

Key use:

- chains of meaning,
- connected generators,
- local environment/history influencing later generated content.

## Shadows of Doubt

ColePowered Games  
**DevBlog 13: Creating Procedural Interiors**  
https://colepowered.com/shadows-of-doubt-devblog-13-creating-procedural-interiors/

Key use:

- hierarchical spatial generation,
- spaces serving actual inhabitants/functions,
- authored + procedural hybrid.

## Minecraft jigsaw structures

Microsoft Learn  
**Introduction to Jigsaw Structures**  
https://learn.microsoft.com/en-us/minecraft/creator/documents/structures/introductiontojigsawstructures?view=minecraft-bedrock-stable

**Editor Jigsaws**  
https://learn.microsoft.com/en-us/minecraft/creator/documents/bedrockeditor/editorjigsaws?view=minecraft-bedrock-stable

Key use:

- authored modular pieces,
- connection sockets,
- weighted template pools,
- recursion/size constraints,
- deterministic assembly.

## Bad North / Townscaper

Game Developer  
**How Townscaper Works: A Story Four Games in the Making**  
https://www.gamedeveloper.com/game-platforms/how-townscaper-works-a-story-four-games-in-the-making

Key use:

- local constraint solving,
- authored modules,
- navigation validation,
- structural generation separated from decoration,
- WFC as low-level realization rather than high-level meaning.

## Elin

Elin Modding Wiki  
**Zone**  
https://elin-modding-resources.github.io/Elin.Docs/articles/10_Source%20Sheets/zone

Key use:

- `addMap`,
- random `idProfile` fallback,
- `.z` persistence,
- `.mp` map pieces,
- existing-save behavior.

Elin Decompiled Documentation  
**Region Class Reference**  
https://elin-modding-resources.github.io/Elin-Decompiled/classRegion.html

Key use:

- `Region.CreateRandomSite`,
- registered native world-site creation path.

Future agent should also inspect exact-build:

- `ZoneBlueprint.GenerateMap`
- `MapGen`
- `GenBounds.TryAddMapPiece` and map-piece placement call sites
- `MapPiece.Instance.GetMap` / `PartialMap.Apply`
- `SpatialGen.Create`
- site registration/save behavior

against the repository's API evidence pipeline before making runtime assumptions.

---

# 20. Instructions for the future agentic documentation pass

When this document is integrated into the canonical design corpus:

1. Read `AGENT_WORKFLOW.md`.
2. Establish current state from Git, not this document's date.
3. Read only the current canonical roadmap sections for:
   - BQ-039/040,
   - BQ-043,
   - BQ-050/051,
   - BQ-053/054,
   - BQ-085/086,
   - BQ-087 through BQ-104.
4. Check whether any later commits have already implemented parts of this document.
5. Do not duplicate existing steps under new IDs.
6. Prefer extending:
   - site/location grammar,
   - spatial affordance,
   - location history,
   - candidate scoring,
   - anti-template/quality-diversity,
   - economy/organization/autonomy
   rather than creating parallel systems.
7. Keep full town generation out of the critical 1.0 path unless runtime evidence has radically changed the cost/risk.
8. Preserve the Genesis vs Development distinction.
9. Preserve additive-only mutation of save-owned visited places.
10. Record every Elin write primitive by evidence level.
11. Update source citations in the canonical design docs instead of copying uncited claims.
12. If exact Elin behavior differs from the assumptions recorded here, update the design to match evidence rather than forcing the planned architecture.
13. Do not reduce this concept to "procedural city generation." The product goal is **historical places whose form, inhabitants, and later changes are causally connected**.
14. Treat procedural scenario dungeons as an independently valuable vertical, not only a prerequisite for towns.
15. Preserve the distinction **procedural problems, not assumed procedural puzzles** unless a BQ-owned puzzle primitive has passed runtime verification.
16. Re-audit the exact-build runtime path around `GenBounds.TryAddMapPiece` / `PartialMap.Apply` before planning authored modular placement.
17. Consider a generic Trigger → Condition → Effect scenario vocabulary before adding bespoke dungeon scripting.
18. For released-mod precedents, verify the current mod source/version before copying implementation techniques; precedent is not API proof.

---

# 21. Product north star

A weak procedural town system produces:

> "This town has a different layout."

A better one produces:

> "This is a lumber town, so the storage and market grew around the river route."

A strong BQ system produces:

> "This used to be a lumber settlement. The old warehouse burned before I arrived; the merchant family rebuilt it and became powerful. I helped fund the bridge after the ferry dispute. Years later the logging industry collapsed, half the workers left, smugglers occupied the abandoned yard, and the shrine by the old ferry is still named after the founder who drowned there."

That is the target.

The geometry matters because it makes the history visible.

The history matters because it gives the geometry meaning.

The narrative system matters because people interpret and react to those changes.

The persistence matters because the player can return later and find the same place carrying the consequences.

The long-term feature is therefore not simply procedural town generation.

> **Brilliant Questing should eventually be capable of generating and evolving persistent places whose physical form is a readable product of geography, function, society, and history.**

# Standalone Integration — Economy, Variance, and Historical Play Topology

The spatial doctrine transfers cleanly to the standalone game, where the simulation can supply richer causal inputs than BQ/Elin allowed.

## Economy as a morphology input

`ECONOMY_AND_RESOURCE_CIRCULATION.md` supplies resource access, production, trade, infrastructure, ownership, and depletion pressures. These feed the existing chain:

```text
CAUSE
→ PRESSURE
→ INSTITUTION
→ SPATIAL REQUIREMENT
→ PHYSICAL EXPRESSION
```

A settlement's mines, yards, roads, warehouses, worker districts, abandoned facilities, defensive works, and expansions should therefore reflect material history.

## Historical play topology

History should alter not only decoration but playable topology:

```text
siege → wall / breach / later repair
smuggling → tunnel / hidden dock
authority response → sealed route
flood → abandoned lower level
trade boom → new road / warehouse district
mine collapse → blocked route / bypass / ruin
```

The pipeline becomes:

> **semantic causality → gameplay topology → spatial realization → persistent historical mutation**

## Possibility ecology

World generation inputs come from `PROCEDURAL_VARIANCE_CONTRACT.md`. Spatial generation must not independently invent resources, institutions, cultures, or histories that contradict those systems. It realizes them.
