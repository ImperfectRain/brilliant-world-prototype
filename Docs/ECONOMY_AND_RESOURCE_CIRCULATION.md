# Economy and Resource Circulation

## Document Role and Connections

**Status:** Canonical architecture; formulas/tuning remain provisional.  
**Owns:** resource access, extraction, commodity stocks, production/consumption, trade, transport, economic LOD, causal pricing, substitution, economic history.  
**Depends on:** `SIMULATION_ONTOLOGY.md`, `ACTION_SYSTEM.md`, `SIMULATION_LOD.md`, `EPISTEMIC_MODEL.md`, institutions/relationships, world geography.  
**Feeds:** crafting, settlements, procedural places, NPC goals, situations/pressure arcs, world variance, long-run simulation.

## Core Thesis

The economy is a **material-flow simulation at variable resolution**.

> **Value should emerge from access, production, scarcity, logistics, relationships, risk, knowledge, and demand rather than from arbitrary regional price multipliers.**

A town near copper and timber should use them frequently and cheaply while those sources remain accessible. If it needs tin for bronze and no local tin exists, tin must arrive through an actual supply relationship and route. Bronze made there inherits those constraints and can therefore be powerful but expensive relative to bronze in a self-sufficient region.

## Resource Geography Is the Root

Economic specialization begins with authoritative world state:

```text
geography / landmarks
→ accessible resources
→ extraction cost and capacity
→ local stocks
→ viable production
→ comparative advantage
→ institutions / expertise / infrastructure
→ trade and settlement identity
```

Resource access is not equivalent to current stock or current production.

```text
Resource existence
≠ accessible resource
≠ current stock
≠ production capacity
≠ import capacity
```

A nearby mine can be flooded, occupied, politically closed, exhausted, under-equipped, or short of labor.

## Core Economic Entities

The ontology should support at least:

### ResourceDeposit

```text
Id
Location
Material/Commodity potential
Remaining quantity or renewable stock
Quality
Extraction difficulty
Regeneration model, if any
Owner/controller
Access constraints
Known/unknown status by observer
```

### CommodityStock

Aggregated fungible quantity at a location/owner. Used when individual item identity has no gameplay value.

### ItemInstance

Used for unique, player-facing, high-value, provenance-bearing, or otherwise salient objects.

### EconomicSector / Cohort

Represents low-resolution groups such as miners, smiths, farmers, households, or merchants.

### Shipment

```text
source
destination
owner/carrier
commodity
quantity
route
departure
ETA
risk/status
```

Shipments prevent trade from becoming teleportation.

### TradeRelationship / Agreement

Represents repeated or negotiated access between owners/institutions. It may encode volume, price expectations, tariffs, exclusivity, obligations, hostility, or trust without replacing the underlying relationship system.

## Multi-Resolution Economy

Economic resolution is related to actor/world resolution but is not identical to it.

Suggested bands:

### E0 — Regional

Aggregate pressures only:

```text
base metals surplus
food deficit
fuel surplus
construction demand
```

### E1 — Settlement

Tracks town-level stocks, sectors, local resources, imports/exports, bottlenecks, and infrastructure.

### E2 — Cohort

Tracks profession/workshop/household groups with approximate production, consumption, skill, labor, tools, and knowledge.

### E3 — Actor

Tracks specific inventories, jobs, purchases, sales, orders, relationships, and production actions.

### E4 — Embodied

When loaded and relevant, the actor physically acquires inputs, uses tools/workstations, performs actions, and creates specific item instances.

Economic resolution is selected from factors such as:

```text
actor Importance
+ player proximity
+ economic significance
+ narrative relevance
+ uniqueness of transaction/object
+ local simulation resolution
```

## Promotion and Demotion Invariant

Promotion must **extract** an actor from aggregate accounting rather than duplicate them.

```text
8 smith-equivalents produce 40 units/day
→ promote one smith
7.x equivalents remain aggregated
+ one concrete smith produces via actual actions
```

Demotion compresses routine activity back into the cohort while preserving:

- stable identity;
- unique items;
- relationships;
- knowledge and claims;
- unresolved goals/obligations;
- significant wealth/debt;
- provenance/history;
- unusual injuries/conditions;
- institution roles.

### Economic concretization rule

> **Higher-resolution detail may refine unknowns but may never contradict recorded aggregate history.**

A town that had no tin access cannot materialize a warehouse full of tin when loaded unless some valid prior flow can account for it.

## Production

Production is a transformation with explicit prerequisites:

```text
inputs
+ labor
+ knowledge/technique
+ tools
+ infrastructure
+ time
+ energy/fuel where relevant
→ outputs + waste/byproducts + wear
```

Example:

```text
Copper-bearing metal
+ Tin-bearing metal
+ Fuel
+ Furnace
+ Bronze-smelting knowledge
→ Bronze
```

This should align with semantic crafting rules: recipes/specifications constrain structure; materials contribute properties.

## Consumption and Sinks

Every production loop needs sinks. Early simulation may aggregate them, but they must be explicit approximations.

Potential sinks:

- biological consumption;
- industrial inputs;
- maintenance/repair;
- tool wear;
- construction;
- loss/destruction;
- spoilage/decay;
- export;
- luxury/status consumption;
- stockpiling/hoarding;
- transformation into durable goods.

The project should avoid survival micromanagement for the player while still allowing aggregate biological/economic demand to exist in the simulation.

## Trade

Trade is possible when a buyer has demand and a seller has accessible surplus or strategic willingness.

```text
seller availability
+ buyer demand
+ mutual knowledge/access
+ relationship/policy
+ route
+ transport capacity
+ risk
+ acceptable delivered cost
→ shipment / agreement
```

Do not use an invisible frictionless global market as the authoritative model.

## Delivered Cost and Price

Price is an output, not the primary cause.

A delivered input cost may include:

```text
source production cost
+ scarcity/opportunity cost
+ transport distance/time
+ terrain
+ route danger
+ loss expectation
+ tariff/toll
+ relationship premium/discount
+ monopoly/control
+ merchant margin
```

Local sale price then interacts with demand, stock, substitution, expectations, and local institutions.

The exact pricing formula is provisional. The causal dependency chain is canonical.

## Relationships and Ownership

Resources and infrastructure have controllers. A deposit should not behave like a public vending machine merely because it exists.

Possible controllers:

- households;
- guilds;
- companies;
- governments;
- temples;
- factions;
- individuals;
- commons under local norms.

Relationship and institutional state affect access and trade. This makes diplomacy, theft, war, favors, corruption, law, and social status materially relevant without inventing separate economy-specific morality systems.

## Substitution and Local Adaptation

When an input becomes unavailable, actors/institutions should search known alternatives that satisfy the relevant semantic constraints.

Example bronze shortage responses:

- use copper where adequate;
- import iron;
- recycle old bronze;
- reduce production;
- substitute bone/shell/wood for some functions;
- discover/adopt another alloy if knowledge and materials permit.

This is one of the mechanisms by which worlds develop different optimization landscapes.

## Depletion and Historical Transformation

Resource depletion should create history rather than merely increase a number.

```text
resource reserve declines
→ extraction cost/capacity changes
→ local prices change
→ occupation profitability changes
→ labor/institution response
→ migration/import/substitution
→ infrastructure changes
→ settlement identity changes
```

A former copper boomtown may later become an import-dependent manufacturing town, a recycling center, a declining settlement, or something else depending on alternatives and institutions.

## Material-Causal Economy

Important commodities should be traceable through dependency chains:

```text
What is it made from?
Who knows how to make it?
What infrastructure is required?
Where do inputs come from?
Who controls those inputs?
How are they transported?
Who consumes it?
What substitutes exist?
```

Shortages can therefore generate situations causally rather than from arbitrary quest tables.

## Economic Epistemics

The authoritative economy knows the actual flow network. Characters know only portions.

A merchant may believe tin is scarce because orders failed. A mayor may believe merchants are gouging. The actual cause may be a distant pump-parts shortage after a bridge collapse.

Economic information follows `EPISTEMIC_MODEL.md`:

```text
production/trade event
→ observation/record
→ claim
→ rumor/report
→ belief
→ economic/political decision
```

Ledgers, contracts, price histories, cargo, receipts, damaged infrastructure, and empty stockpiles can become evidence.

## NPCs Can Discover and Diffuse Economic Exploits

If a character discovers an unusually profitable method, substitute material, route, or technique, that knowledge can spread through valid channels:

```text
discovery
→ use/observation
→ claim/teaching/espionage
→ adoption
→ institutionalization
→ market/ecological consequences
```

The player may conceal, publish, monopolize, distort, or destroy knowledge. Economic "metas" should die historically only when actors actually learn enough to react, not because of invisible adaptive difficulty.

## Settlement Morphology Connection

Economic causality feeds `PROCEDURAL_PLACES_AND_SETTLEMENTS.md`:

```text
cause/resource advantage
→ pressure
→ institution
→ spatial requirement
→ physical expression
```

Mines, smelters, charcoal yards, warehouses, worker housing, roads, docks, guild halls, abandoned districts, and defensive infrastructure should exist for reasons.

## Pressure and Situation Hooks

Recognizable economic states include:

- commodity shortage;
- supplier failure;
- trade dependency;
- route disruption;
- monopoly abuse;
- labor shortage;
- debt/business distress;
- resource depletion;
- infrastructure bottleneck;
- substitution opportunity;
- smuggling pressure;
- hoarding/panic;
- industrial/ecological conflict.

Narrative systems recognize these states; they do not create the underlying shortage merely to supply a quest.

## First Simulation Fixtures

1. **Self-sufficient bronze town:** local copper + tin + fuel.
2. **Import-dependent bronze town:** local copper/fuel, imported tin.
3. **Hostile supplier:** same geography, degraded relationship.
4. **Route disruption:** bridge/road failure interrupts shipment.
5. **Depletion:** long run exhausts local copper and tests adaptation.
6. **Promotion conservation:** cohort smith promoted/demoted without duplicated production/consumption.

## Required Debug Questions

The SimLab must eventually answer:

- Why is this commodity expensive here?
- Why is it unavailable?
- Which source supplied it?
- Who controls that source?
- Which route carried it?
- What bottleneck limits production?
- What changed after this relationship/infrastructure event?
- Which goods are being substituted and why?
- What was aggregated versus individually simulated?

## Provisional Questions

Still unresolved:

- exact price formation formula;
- degree of monetary simulation and banking/credit;
- household consumption detail;
- labor-market sophistication;
- how inventories aggregate across settlement sectors;
- exact renewable-resource models;
- how often trade agreements renegotiate;
- how much economic forecasting actors can perform.

These should be tuned from SimLab evidence rather than settled abstractly.
