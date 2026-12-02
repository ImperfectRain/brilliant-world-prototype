# AGENT_WORKFLOW.md

## Purpose

## Document Role and Connections

**Status:** Canonical unless marked provisional.  
**Role:** Implementation operating procedure for coding agents.

**Owns:** agent workflow, navigation, validation discipline, failure modes, stop/ask rules.

**Depends on:** `DESIGN_CONSTITUTION.md`, `PROJECT_DOCUMENT_MAP.md`, `IMPLEMENTATION_ROADMAP.md`.

**Feeds:** every coding-agent task and handoff.

**Navigation rule:** This file owns the subjects above. Other documents may summarize them, but implementation details should link back here rather than fork a second definition. See `PROJECT_DOCUMENT_MAP.md` for the full dependency graph.


This file defines how coding agents should work on the standalone systemic RPG.

The project is unusually sensitive to architectural drift. Small shortcuts can invalidate later simulation, replayability, debugging, LOD, and narrative systems. Agents should therefore optimize for **small proven capabilities**, not feature volume.

The governing rule is:

> **Implement the smallest causal capability that satisfies the current milestone, prove it with deterministic evidence, and do not opportunistically build future systems.**

---

# 1. Required Reading Order

Before changing code, read only the material required for the current task.

Always read:

1. `DESIGN_CONSTITUTION.md`
2. [Agentic roadmap](roadmap/README.md) and the selected task card
3. The design document for the subsystem being changed

Read when relevant:

- `SIMULATION_ONTOLOGY.md`
- `ACTION_SYSTEM.md`
- `EPISTEMIC_MODEL.md`
- `SIMULATION_LOD.md`
- `KNOWLEDGE_UI.md`
- `ECONOMY_AND_RESOURCE_CIRCULATION.md`
- `CHARACTER_TRAJECTORY_AND_REPLAYABILITY.md`
- `WORLD_CONTINUITY_AND_SUCCESSION.md`
- `PROCEDURAL_VARIANCE_CONTRACT.md`
- `BQ_TO_STANDALONE_LESSONS.md`

Do not load the entire design corpus unless the task genuinely spans it.

---


# 1A. File Navigation — Use the Smallest Authoritative Context

Start every implementation task with this path:

```text
AGENT_WORKFLOW.md
→ DESIGN_CONSTITUTION.md
→ roadmap/README.md and selected task card
→ PROJECT_DOCUMENT_MAP.md (find canonical subject owner)
→ owning subsystem document
→ only directly connected dependency documents needed by the change
→ nearby code + tests
```

Do **not** automatically load:

- the full Design Bible;
- the design transcript;
- the replayability audit;
- every subsystem document.

Those are useful for design/audit work but create unnecessary context and increase the chance of following superseded summary text during implementation.

## Canonical ownership

`PROJECT_DOCUMENT_MAP.md` defines which file owns each subject. If another document repeats the idea, use the owning file for implementation detail.

Authority order:

1. `DESIGN_CONSTITUTION.md`;
2. canonical subsystem owner;
3. `IMPLEMENTATION_ROADMAP.md` milestone contract;
4. `THESIS_PROTOTYPE.md` integrated acceptance criteria;
5. Design Bible overview;
6. audits/research;
7. transcript/archive.

## When docs conflict

Do not silently choose convenient wording.

1. Confirm whether the conflict is a refinement (overview vs dedicated contract) or a true contradiction.
2. Prefer the higher-authority/current owner when it is clearly a refinement.
3. If two canonical rules materially conflict, stop and report the exact contradiction and implementation consequence.
4. Do not rewrite design contracts unless the task explicitly authorizes a design change.

## Updating documentation during code work

Code changes should update docs only when they establish or invalidate a durable contract.

Do not create stale progress prose. Current implementation state belongs in Git, tests, and [agentic roadmap](roadmap/README.md) evidence records.

When a subsystem rule changes, update:

- its canonical owner;
- `PROJECT_DOCUMENT_MAP.md` if ownership/dependencies changed;
- affected cross-references;
- tests/fixtures that encode the rule.


# 2. Architecture Contract

These constraints are not optional.

## Simulation Core

- Core simulation must not depend on Godot, rendering, UI, or scene state.
- Authoritative simulation state must be serializable.
- Randomness must come from explicit deterministic RNG sources.
- Stable entities must retain stable identity.
- Consequential state changes must be causally traceable.
- Content data and simulation logic should remain separable.
- Prefer small composable semantic primitives over bespoke subsystem types.

## Shared Rules

- Player, NPCs, companions, and enemies use the same authoritative rule families.
- Do not create `PlayerX` and `NpcX` versions of the same mechanic unless the task explicitly requires different presentation/control layers.
- AI may use the same action model as the player but must act only on information available to that actor.

## Knowledge

- World truth, observation, memory, claim, belief, evidence, public belief, and institutional decision are different state.
- AI must not query hidden world truth to make ordinary decisions.
- Claims do not become true because they are believed.
- UI or narrative systems must not invent authoritative state because they need something to display.

## LOD

- **Simulation fidelity changes. Conceptual rules do not.**
- Coarse simulation must approximate fine simulation, not replace it with unrelated rules.
- Promotion to higher detail must be constrained by recorded coarse history.
- Demotion may compress detail but must preserve causally important state.
- Importance changes simulation attention/opportunity, never raw capability.

## Procedural Systems

- Generate meaning before surface realization.
- Randomness chooses among valid possibilities; it should not invent unrelated facts.
- Prefer several candidates + scoring/repair over accepting the first generated result.
- Procedural content must expose rejection/failure reasons in developer tooling.

---

# 3. Standard Agent Workflow

For every task, use this sequence.

## Step 1 — Re-anchor

Before editing:

- inspect current Git status;
- identify current milestone;
- locate the relevant design contract;
- inspect existing tests and nearby implementations;
- identify invariants that must remain true.

Do not assume prior conversation context is current repo state.

## Step 2 — Restate the bounded outcome internally

The task should reduce to:

> **After this change, what new observable capability exists?**

If the answer contains several independent capabilities, split the work.

## Step 3 — Identify authoritative state

Before writing code, determine:

- what state is read;
- what state may change;
- what event/trace records the change;
- which entities own the state;
- whether the change must survive save/load;
- whether LOD affects its representation.

Do not begin implementation while these are ambiguous.

## Step 4 — Define proof before implementation

Add or identify the smallest deterministic test that proves the capability.

Prefer:

1. unit invariant;
2. deterministic scenario fixture;
3. save/load or replay test where relevant;
4. long-run/Monte Carlo check only when the subsystem requires it.

## Step 5 — Implement the smallest vertical change

- modify the fewest authoritative abstractions possible;
- reuse existing primitives;
- avoid future-facing framework construction unless required by the current task;
- do not add speculative APIs for unimplemented systems.

## Step 6 — Run validation

At minimum:

- targeted tests;
- affected test suite;
- deterministic replay where simulation state changed;
- formatter/build/static checks required by the repository.

For simulation changes, inspect actual output rather than treating compilation as evidence.

## Step 7 — Inspect causality

For any new consequential behavior, confirm the project can answer:

- What caused this?
- Which actor/system decided it?
- What information was available?
- What state changed?
- Which event or trace records it?

If these cannot be answered, the implementation is incomplete.

## Step 8 — Stop at the milestone boundary

Do not "while here" implement adjacent roadmap work.

Report:

- capability added;
- files/contracts changed;
- tests/evidence;
- remaining known limitations;
- no unrelated roadmap speculation unless a blocker was discovered.

---

# 4. Definition of Done

A simulation milestone is complete only when:

```text
new capability exists
+
design invariants still hold
+
deterministic fixture passes
+
save/replay behavior is valid where relevant
+
causal/debug output can explain the result
+
no future milestone was silently pulled forward
```

Compilation alone is never sufficient.

A test that only mirrors implementation details is not sufficient.

---

# 5. Common Agent Failure Modes

These are high-risk failure patterns for this project.

## 5.1 Building Parallel Player and NPC Systems

### Failure

Agent implements:

```text
PlayerTrade()
NpcTrade()
```

or:

```text
PlayerCraftingService
NpcCraftingSimulator
```

with different authoritative rules.

### Why It Fails

The project requires shared conceptual mechanics and later relies on NPCs, player actions, LOD, replay, and world simulation composing correctly.

### Correct Response

Implement one authoritative action/process and separate only:

- controller;
- AI selection;
- presentation;
- simulation resolution.

---

## 5.2 Omniscient AI Shortcuts

### Failure

NPC logic directly asks:

```text
Who actually stole the item?
Where is the cheapest tin in the world?
What is this actor's exact hidden combat power?
```

### Why It Fails

The epistemic model depends on actors acting from incomplete knowledge.

### Correct Response

Query the actor's:

- observations;
- beliefs;
- known routes;
- known suppliers;
- estimates;
- institutional records.

If the actor does not know enough, uncertainty is part of the behavior.

---

## 5.3 Hidden State Mutation

### Failure

A system changes inventory, reputation, belief, ownership, economy, or history through an opaque callback.

### Why It Fails

Causal debugging and replay become unreliable.

### Correct Response

Use explicit transformations and record the responsible action/event/trace.

Prefer:

```text
ActionAttempt
→ Resolution
→ Explicit Effects
→ Event
```

over arbitrary mutation.

---

## 5.4 Nondeterministic Simulation

### Failure

Code uses:

- global random sources;
- wall-clock time;
- unordered iteration that affects outcomes;
- implicit hash ordering;
- runtime-generated IDs with unstable order.

### Why It Fails

Bugs cannot be reproduced and Monte Carlo comparisons become unreliable.

### Correct Response

Use:

- explicit seeded RNG streams;
- deterministic ordering where outcomes depend on order;
- simulation time rather than real time;
- stable IDs;
- replay tests.

---

## 5.5 LOD Becoming Two Different Games

### Failure

Fine simulation uses actual production rules while coarse simulation simply grants arbitrary output.

### Why It Fails

Actors/worlds change behavior when promoted or demoted.

### Correct Response

Every macro-action must identify:

- which fine actions/process it approximates;
- expected outcome distribution;
- invalidating conditions;
- materialization constraints.

Add equivalence tests.

---

## 5.6 Promotion/Demotion Duplication

### Failure

A smith exists in a cohort producing 10 units/day, becomes individually simulated, and continues contributing to the cohort while also producing personally.

### Symptoms

- duplicated goods;
- duplicated consumption;
- duplicated XP;
- duplicated wages;
- population accounting drift.

### Correct Response

Economic/actor extraction must conserve totals.

Promotion:

```text
aggregate contribution
→ remove represented share
→ instantiate constrained individual state
```

Demotion performs the inverse while preserving unique causal state.

---

## 5.7 Materializing Impossible Detail

### Failure

A low-resolution town with no tin is promoted and the agent invents a warehouse full of tin because the detailed simulation needs inventory.

### Why It Fails

Higher detail contradicts prior history.

### Correct Response

Materialization must be constraint-based.

Generated detail may refine unknown quantities but may not contradict:

- recorded resources;
- location;
- ownership;
- trade history;
- unique items;
- known events;
- relationships.

---

## 5.8 Time-Step Dependence

### Failure

Running:

```text
100 × 1-day ticks
```

produces materially different results from:

```text
1 × 100-day macro resolution
```

without a design reason.

### Correct Response

Define which processes are:

- event-driven;
- rate-based;
- scheduled;
- resolution-dependent.

Test coarse vs fine distributions where LOD is supported.

---

## 5.9 Economy as Price Multipliers Instead of Causality

### Failure

Agent implements:

```text
Town.BronzePrice *= 1.5
```

because tin is far away.

### Why It Fails

The project needs explainable material flow.

### Correct Response

Model:

```text
resource source
→ ownership/access
→ production
→ stock
→ transport
→ risk/relationship/tariff
→ delivered input cost
→ local production cost
→ availability/price
```

Price should be an output of relevant causes, not the primary state.

---

## 5.10 Infinite Stock Accumulation

### Failure

Production exists before meaningful consumption, loss, maintenance, or sinks.

### Symptoms

- warehouses grow forever;
- prices collapse;
- trade becomes irrelevant.

### Correct Response

Every production system must eventually answer:

- who consumes this;
- what processes consume it;
- how it leaves circulation;
- whether it decays, breaks, transforms, or is exported.

During early milestones, explicit simplified sinks are acceptable if they are documented approximations.

---

## 5.11 Premature General-Purpose AI

### Failure

Agent builds a planner intended to solve arbitrary goals.

### Why It Fails

It becomes difficult to debug, slow to tune, and likely to produce nonsensical behavior.

### Correct Response

Use bounded authored goal/action patterns.

Add new planning capability only when a concrete scenario requires it.

The system must be able to answer:

> Why did this actor do this?

---

## 5.12 Procedural Randomness Without Causal Inputs

### Failure

Town gets:

```text
Industry = Mining
Religion = Sea
Architecture = Wood
```

from independent random rolls.

### Correct Response

Use causal dependency chains.

Example:

```text
copper deposit
→ mining economy
→ smithing specialization
→ guild wealth
→ industrial district
```

Randomness selects among compatible expressions.

---

## 5.13 First-Valid Procedural Output

### Failure

Generator accepts the first layout/world candidate satisfying minimal constraints.

### Correct Response

When experiential quality matters:

```text
generate candidates
→ validate
→ score
→ repair/reject
→ select best valid candidate
```

Record rejection reasons.

---

## 5.14 UI Becoming Authoritative

### Failure

Creating a quest/journal entry changes the actual situation because UI code owns progression.

### Correct Response

The world owns state.

UI is a projection of what the character currently knows.

---

## 5.15 Future-System Overengineering

### Failure

While implementing resource deposits, agent adds generic support for divine economies, inheritance, politics, multiplayer, or theoretical future modifiers.

### Why It Fails

Complexity arrives before evidence.

### Correct Response

Build only the abstraction required by the current milestone plus clearly demonstrated near-term reuse.

Prefer code that can be extended over code that pre-implements hypothetical extension points.

---

## 5.16 Broad Refactoring During Feature Work

### Failure

A narrow simulation task turns into repository-wide cleanup.

### Correct Response

Do not combine architectural cleanup with feature implementation unless the current architecture makes the milestone impossible.

If a prerequisite refactor is required:

1. isolate it;
2. prove behavior unchanged;
3. commit it separately;
4. then implement the milestone.

---

## 5.17 Treating Compilation as Validation

### Failure

Agent reports success because the project builds.

### Correct Response

Simulation tasks require behavioral evidence.

Examples:

- exact deterministic fixture;
- before/after state;
- trace output;
- 1,000-seed distribution;
- fine/coarse equivalence report.

---

## 5.18 Fixing Tests Instead of Fixing Behavior

### Failure

A valid invariant fails and the agent weakens the assertion until CI passes.

### Correct Response

Determine whether:

1. the design contract changed intentionally;
2. the implementation is wrong;
3. the test is truly invalid.

Do not weaken causal or conservation invariants without explicit justification.

---

## 5.19 Silent Design Decisions

### Failure

Task requires an undefined policy, and the agent chooses one inside code.

Examples:

- exact hunger rates;
- trade negotiation formula;
- memory decay;
- archetype thresholds;
- actor importance weights.

### Correct Response

If a policy choice materially affects game design:

- expose it as data/config where reasonable;
- document the provisional assumption;
- stop and request a decision if incompatible options would materially alter architecture.

Do not bury unresolved design policy in implementation constants.

---

# 6. Testing Hierarchy

Use the cheapest proof capable of detecting the likely failure.

## Level 1 — Unit Invariants

Examples:

- item transfer updates provenance;
- claim always has a source;
- Importance never modifies combat stats;
- resource extraction cannot create more material than removed from deposit.

## Level 2 — Deterministic Fixtures

Small authored worlds proving causal behavior.

Example:

```text
Town A:
copper + wood
no tin

Town B:
tin surplus

Friendly route exists
```

Expected:

- Town A imports tin;
- delivered tin costs more than Town B local tin;
- bronze production in Town A is constrained by import volume/cost.

## Level 3 — Resolution Equivalence

Run comparable fine/coarse simulations and compare distributions.

Use for:

- occupations;
- economy;
- travel;
- ecology;
- background progression.

## Level 4 — Long-Run Simulation

Run many seeds and long periods.

Look for:

- inflation;
- collapse;
- homogenization;
- knowledge saturation;
- dominant strategies;
- conservation failures;
- runaway Importance;
- impossible population/resource states.

## Level 5 — Gameplay Replay

Later, feed recorded player actions back through the headless simulation to reproduce and extend actual sessions.

---

# 7. Conservation Rules

Treat conservation errors as high priority.

Track explicitly where relevant:

```text
population
material mass / commodity quantity
money / wealth creation
unique item identity
ownership
production capacity
economic cohort membership
actor contribution
knowledge provenance
historical causality
```

Not every quantity must be physically realistic, but unexplained creation/destruction is a bug unless the design explicitly defines the source/sink.

---

# 8. Debugging Requirements

Developer tooling is part of the feature.

Important systems should expose explanations such as:

```text
Why did this actor choose this action?
Why does this actor believe this?
Where did this claim originate?
Why is this commodity scarce?
Why did this town import this resource?
Why did this price rise?
Why was this actor promoted in simulation resolution?
What fine process does this macro-action approximate?
Why was this procedural candidate rejected?
What caused this settlement state?
```

If a complex state cannot be explained, add traceability before adding more complexity.

---

# 9. Performance Rules

Do not optimize speculative bottlenecks.

When performance work is required:

1. measure;
2. identify dominant cost;
3. preserve deterministic behavior;
4. preserve causal equivalence;
5. add a benchmark/regression test.

LOD is the preferred scaling strategy.

Do not solve performance by silently deleting simulation rules for distant entities.

---

# 10. Git / Change Discipline

Prefer one conceptual milestone per commit.

A good commit should be:

- independently understandable;
- behaviorally validated;
- narrow enough to revert;
- free of unrelated formatting/refactors;
- accompanied by tests.

Do not rewrite foundational design documents as part of implementation unless the task explicitly requests a design change.

If code reveals a contradiction in the design:

- document the contradiction;
- explain its implementation impact;
- request/record the decision separately.

---

# 11. Context Efficiency for Agents

To minimize token/context waste:

- inspect targeted files before broad repository searches;
- use symbols/tests to locate implementation;
- do not repeatedly reread unchanged design documents;
- keep task state in the [agentic roadmap](roadmap/README.md), not chat history;
- record architecture decisions in repository docs;
- rely on tests and causal fixtures as executable memory;
- summarize completed work in commit messages and short handoffs;
- do not create large status documents that immediately become stale.

A new agent session should be able to recover current state from:

```text
Git
+ roadmap
+ subsystem design contract
+ tests
```

not from previous agent transcripts.

---

# 12. When to Stop and Ask

Stop rather than inventing policy when:

- two constitutional rules conflict;
- current task requires changing a public simulation contract;
- a required design decision has multiple architecturally different answers;
- a milestone cannot be completed without pulling forward a major future subsystem;
- observed simulation behavior contradicts the intended design but tests do not define the correct outcome;
- preserving deterministic replay would require a significant architecture change;
- the requested implementation would create separate player/NPC authoritative rules;
- LOD cannot preserve causal equivalence under the proposed design.

Do **not** stop for minor implementation choices that can be safely made locally and tested.

---

# 13. Preferred Agent Task Format

Agents work best when each task provides:

```text
Milestone
What capability must exist?

Relevant contracts
Which design docs / interfaces govern it?

Current state
What already works?

Required behavior
What observable state transition must occur?

Hard invariants
What must never break?

Explicit non-goals
What nearby features must not be implemented?

Tests
Which deterministic fixtures / invariants prove completion?

Validation
Which commands must be run?

Output
Short implementation + evidence report.
```

---

# 14. Example Task

```text
Milestone: Economic LOD — Smith Promotion

Goal:
Allow one smith represented inside a settlement smithing cohort to become
an individually simulated Actor without changing aggregate economic totals.

Required behavior:
- select one cohort member;
- remove their represented production/consumption share from the cohort;
- instantiate actor identity, skills, routine inventory, workplace relation;
- preserve settlement commodity totals;
- individual actions now generate their economic events;
- demotion returns routine contribution to the cohort;
- unique items, relationships, knowledge, goals, and provenance survive.

Hard invariants:
- no duplicate production;
- no duplicate consumption;
- no commodity creation;
- stable ActorId;
- deterministic under identical seed;
- promotion cannot invent inventory inconsistent with settlement/cohort history.

Non-goals:
- no advanced personality;
- no full scheduling;
- no detailed shop UI;
- no succession;
- no generalized arbitrary occupation framework beyond what is required.

Evidence:
- deterministic 30-day fixture before/after promotion;
- commodity conservation assertion;
- promotion/demotion replay test;
- causal trace showing which production came from cohort vs individual.
```

This is the preferred scale of agent work.

---

# 15. Final Rule

When choosing between:

> more code

and:

> a smaller implementation with stronger invariants, deterministic fixtures, causal traces, and a clean extension path

choose the second.

The project succeeds only if increasingly complex behavior remains **causal, inspectable, reproducible, and composed from shared rules**.

# 15. Simulation-Milestone Operating Loop

For tasks in the [agentic roadmap](roadmap/README.md), prefer this loop:

```text
1. Re-anchor to Git + current milestone.
2. Read the canonical owner(s).
3. Inspect existing fixture/invariant coverage.
4. Define the smallest new observable state transition.
5. Write/adjust deterministic proof first when practical.
6. Implement through shared primitives.
7. Run targeted tests.
8. Run replay/save-load check if authoritative state changed.
9. Run the smallest relevant long-run/equivalence test.
10. Inspect causal trace, not only assertions.
11. Commit one conceptual capability.
12. Report evidence + known limits and stop.
```

## Handoffs

A new agent session should recover state from:

```text
Git history/status
+ Docs/roadmap/README.md and selected task card
+ Docs/DEVELOPMENT_STATE.md
+ PROJECT_DOCUMENT_MAP.md
+ canonical subsystem contract
+ tests/fixtures
```

Do not require previous-agent chat transcripts or large handoff essays. If a non-obvious temporary blocker cannot live in an issue/roadmap/test, leave a short scoped handoff note and remove it once resolved.

## Evidence before scale

Do not increase actor counts, world size, content variety, or AI generality merely because the current code can technically support it. Scale only after the current resolution/model passes its causal fixtures and relevant long-run diagnostics.
