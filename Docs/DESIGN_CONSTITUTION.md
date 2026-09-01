# Design Constitution

## Purpose

## Document Role and Connections

**Status:** Canonical unless marked provisional.  
**Role:** Highest-level product and architecture law. This outranks subsystem convenience.

**Owns:** non-negotiable design laws; anti-goals; feature admission tests.

**Depends on:** accepted product thesis and validated lessons.

**Feeds:** every design and implementation document.

**Navigation rule:** This file owns the subjects above. Other documents may summarize them, but implementation details should link back here rather than fork a second definition. See `PROJECT_DOCUMENT_MAP.md` for the full dependency graph.


This document defines the provisional laws of the standalone systemic
RPG. These are stronger than feature ideas: they are constraints against
which future mechanics, content, architecture, and production decisions
should be tested.

## Product Thesis

Create a character-focused systemic RPG where the player and NPCs
inhabit the same causal world, characters act on incomplete knowledge,
and simulation output is translated into the clarity and intentionality
of a handcrafted JRPG.

The game should feel as though it contains more game than the player
currently understands. That **possibility density** should arise
primarily from recombination of shared systems rather than isolated
minigames.

## Constitutional Laws

1.  **Shared conceptual rules.** Player, companions, NPCs, and enemies
    use the same families of attributes, skills, actions, items,
    knowledge, relationships, and environmental affordances.
2.  **The player is intentionally privileged, not mechanically exempt.**
    Human planning, attention, experimentation, and accumulated
    knowledge are the primary player advantages.
3.  **Simulation fidelity may change; causal rules may not silently
    change.** Coarse simulation approximates the same world modeled by
    fine simulation.
4.  **Importance allocates attention and opportunity, not power.**
    Raising an actor's Importance must never directly grant combat
    statistics or arbitrary levels.
5.  **Truth is separate from belief.** Event truth, observations,
    memories, claims, beliefs, evidence, public belief, and
    institutional decisions are distinct state.
6.  **Characters act on what they know or believe.** Omniscient AI is
    prohibited except for explicit non-diegetic systems such as
    developer diagnostics.
7.  **Consequences require causal transmission.** Crime, reputation,
    rumor, political reaction, and social consequences do not teleport.
8.  **Failure changes the state.** A failed check should normally create
    consequences, information, complications, or changed future
    affordances rather than merely deny content.
9.  **Repeated attempts require changed circumstances.** Identical
    rerolls should not be the normal route through social,
    investigative, or systemic checks.
10. **Expose judgments, not equations.** Player-facing check forecasts
    use qualitative tiers and intelligible reasons. Internal arithmetic
    remains inspectable in developer tooling.
11. **Hide only information worth hiding.** The player's own actionable
    build information should normally be numerical and clear. Hidden
    state is reserved for uncertainty, discovery, other minds, and world
    processes.
12. **Attributes alter affordances.** Raising an attribute should
    progressively change what can be noticed, attempted, resisted,
    understood, or overpowered relative to the target.
13. **Skills express trained competence.** One or two governing
    attributes support a skill, but do not replace the skill itself.
14. **Progression comes from meaningful use.** Characters improve
    primarily by exercising relevant capabilities against worthwhile
    challenge.
15. **Optimization is leverage, not upkeep.** Training focus,
    preparation, food, equipment, mentors, and environmental advantages
    improve efficiency or possibilities without becoming mandatory
    chores.
16. **Archetypes describe what a character became.** Do not present
    hidden classes as checklists the player is expected to fill.
17. **Recipes specify constraints; materials supply properties.**
    Component crafting should allow semantically compatible
    substitutions and inheritance.
18. **Tags form a shared semantic language.** Crafting, AI, ecology,
    magic, narrative, trade, and world interaction should reuse
    compatible semantic descriptors.
19. **Encounter does not mean combat.** Talk, observe, flee, manipulate,
    deceive, lure, trap, attack, and environmental actions belong to the
    same world.
20. **No arbitrary encounter incoherence.** Creature presence should
    normally follow ecology, movement, history, or a legible exceptional
    cause.
21. **Preparation expands capability rather than preventing misery.**
    Universal survival chores are not the baseline game loop.
22. **Generated places begin with why.** Purpose, geography, history,
    institutions, pressures, and functional relationships precede
    geometry.
23. **Procedural spatial content presents problems, not arbitrary
    puzzles.** Multiple systemic approaches are preferred over single
    authored solutions.
24. **The simulation produces material; authored structures make it
    meaningful.** Do not ask procedural generation to invent complete
    stories.
25. **Dialogue expresses state.** Generated/assembled prose must not
    silently invent authoritative facts.
26. **Storylets are semantic transformations.** They match existing
    state, cast appropriate roles, expose meaningful actions, and
    produce explicit state changes.
27. **Narrative salience conserves interesting causality without
    fabricating it.**
28. **Interesting remote information reaches the player through valid
    carriers.** The director may improve delivery probability but may
    not teleport knowledge.
29. **The journal represents knowledge, not designer objectives.**
    Situations cluster known people, objects, places, claims, evidence,
    leads, and approaches.
30. **The world may surprise the designers.** Systems should permit
    unplanned but causally valid combinations.
31. **The game must explain itself to developers.** Important decisions
    require causal traces such as "why did this NPC act?" and "why does
    this NPC believe this?"
32. **Possibility density comes from multiplication.** Prefer a new
    primitive that interacts with ten existing systems over ten isolated
    activities.
33. **Deep player knowledge is legitimate power.** Experienced players
    may sequence-break, exploit unusual substitutions, and discover
    unfair interactions.
34. **Balance protects possibility, not symmetry.** The game need not
    keep all builds equally powerful at every moment; it must preserve
    meaningful counterplay, costs, and discovery.
35. **Mortal limits can eventually be broken diegetically.** Endgame
    transcendence should extend existing systems rather than replace
    them with a disconnected prestige layer.
36. **Permanent stakes are exceptional and signaled.** Ordinary defeat
    costs momentum; irreversible transformations require unusual,
    understandable risk.
37. **The home records the playthrough.** It is a place of expression,
    relationships, storage, work, memory, and calm, not a
    colony-management obligation.
38. **Culture belongs primarily to places and histories, not biological
    determinism.**
39. **Weirdness must belong.** Even absurd content needs ecological,
    historical, cultural, magical, or metaphysical context.
40. **A feature that cannot be tested and debugged causally is not ready
    to scale.**

## Anti-Goals

Do not make the initial game depend on: - fully simulated global
economics; - continuous full-resolution simulation of every NPC; -
arbitrary natural-language AI controlling authoritative game state; -
infinite procedural civilizations; - hundreds of shallow skills; - every
building being procedural; - universal hunger/thirst maintenance; -
omniscient crime or reputation; - conventional objective-chain quests as
the primary narrative model; - fixed mandatory classes; - enemy level
scaling that erases world hierarchy; - disconnected "content island"
minigames added solely for breadth.

## Feature Admission Test

Before a major feature enters production, answer:

1.  Which existing primitives does it reuse?
2.  Which existing systems does it multiply?
3.  Can NPCs use or reason about it where appropriate?
4.  What authoritative state does it read and write?
5.  How will the player understand its consequences?
6.  How will developers explain/debug it?
7.  Is it necessary for the thesis prototype, a later multiplicative
    system, or merely attractive scope?
8.  Does it violate any constitutional law?

If the feature cannot answer these cleanly, redesign or defer it.

## Promoted Laws 26–38

These laws were promoted from the replayability audit and subsequent simulation/economy design pass.

26. **Different worlds must produce different optimization landscapes, not merely different content arrangements.**
27. **Long-lived characters must accumulate identity faster than universality.**
28. **Player dominance transforms the kinds of problems that matter rather than eliminating meaningful problems.**
29. **Missed events should become history or transformed situations rather than simply disappear.**
30. **Salience preserves plausible opportunities for contact without making the player causally central.**
31. **Generated locations must satisfy both semantic causality and gameplay topology.**
32. **World generation should create meaningful absences as readily as presences.**
33. **No generally available strategy should remain universally optimal across ecological, social, economic, spatial, and historical contexts.**
34. **Economic value should emerge from causal resource access, production, logistics, relationships, scarcity, and demand rather than arbitrary regional multipliers.**
35. **Higher-resolution simulation may refine unknown detail but may not contradict recorded lower-resolution history.**
36. **Promotion and demotion must conserve the represented actor/resource contribution unless an explicit causal event changes it.**
37. **The world generator creates an initial possibility ecology; play continuously regenerates that possibility ecology through history.**
38. **Powerful discoveries and counters may diffuse through valid knowledge channels; the simulation must not grant invisible adaptive knowledge merely to preserve balance.**
