# Standalone Systemic RPG --- Draft Design Bible

## Working Design Constitution, Research Synthesis, and Prototype Plan

## Document Role and Connections

**Status:** Canonical unless marked provisional.  
**Role:** Broad product synthesis and rationale. It is the overview, not the preferred source for subsystem implementation details.

**Owns:** whole-game vision, major systems, research synthesis, product positioning, high-level architecture.

**Depends on:** all accepted design decisions and research to date.

**Feeds:** subsystem documents; when details disagree, the dedicated subsystem document supersedes this overview.

**Navigation rule:** This file owns the subjects above. Other documents may summarize them, but implementation details should link back here rather than fork a second definition. See `PROJECT_DOCUMENT_MAP.md` for the full dependency graph.


**Status:** Pre-production draft\
**Purpose:** Preserve the current design intent, convert it into
implementable principles, identify unresolved questions, and incorporate
external research relevant to feasibility and differentiation.\
**Relationship to Brilliant Questing (BQ):** BQ is an experimental
laboratory for narrative simulation, epistemic state, situation
generation, salience, NPC autonomy, and procedural places. The
standalone RPG should learn from BQ, not inherit Elin-specific
architecture or become a fork of the BQ codebase.

------------------------------------------------------------------------

# 1. Executive Vision

The game is a **systemic isometric role-playing game in which the player
and every other character inhabit the same underlying simulation, while
an authored expressive layer turns simulation state into legible,
characterful, handcrafted-feeling adventures**.

The desired experiential synthesis is:

-   the absurd possibility density and long-form progression of **Elona
    / Elin**;
-   the causal depth and historical persistence of **Dwarf Fortress**;
-   the systemic world interaction of an **immersive sim**;
-   the character readability, atmosphere, visual intentionality, and
    moment-to-moment charm of a **handcrafted JRPG**;
-   the ecological grounding, preparation, equipment niches, and
    distinct play styles of **Monster Hunter**;
-   the discovery and alien cultural specificity of **Morrowind** and
    **Caves of Qud**;
-   the nearly excessive optimization space of **Disgaea**;
-   the interconnected progression of **Xenoblade**;
-   the build combinatorics of **Grim Dawn** without committing the
    player to a fixed class box;
-   the unnerving metaphysical and transhuman possibilities associated
    with **NieR / Drakengard**;
-   the feeling in **Crimson Desert** that another strange system,
    activity, puzzle, or discovery may be around the next corner.

The game should feel as though it contains **more game than the player
currently understands**.

That property is called **possibility density** throughout this
document.

The central simulation loop is:

> **World state → perception/knowledge → motivation → action →
> consequence → observation → belief → new world state**

The central narrative rule is:

> **The simulation establishes what is true. Characters possess
> incomplete models of that truth. Narrative presentation expresses
> those models without inventing authoritative state.**

The central progression rule is:

> **Power comes from accumulation, specialization, discovery,
> interaction, and understanding. Levels make the character stronger;
> knowledge lets the player become unfair.**

The intended end-state is not perfect balance. Deep mastery should
eventually allow the player to find interactions that feel almost
illicit:

> **Breaking the game should be an intended end-state of understanding
> it.**

------------------------------------------------------------------------

# 2. Non-Negotiable Design Pillars

## 2.1 Shared Rules

NPCs are, conceptually, **players the human does not control**.

Player characters, NPCs, companions, and enemies should draw from the
same families of:

-   attributes;
-   skills;
-   actions;
-   items;
-   equipment;
-   materials;
-   traits;
-   knowledge;
-   beliefs;
-   relationships;
-   goals;
-   progression;
-   checks;
-   environmental affordances.

The player is privileged by **control, attention, and accumulated human
knowledge**, not by an invisible protagonist ruleset.

A fisherman should fish through the same conceptual action system the
player uses. An NPC who becomes good with a sword should do so through
compatible progression logic. An enemy should not need a separate
physics ontology simply because it is hostile.

## 2.2 Simulation Fidelity Changes; Rules Do Not

The world cannot afford to simulate every actor at full resolution.

Importance controls **simulation budget and opportunity resolution**,
not raw statistical power.

A distant low-importance fisherman may resolve two weeks of work as a
coarse transition. A locally embodied fisherman performs concrete
actions. Both transitions should approximate the same underlying rules.

This permits a world containing many persistent people without
attempting to simulate every footstep, meal, conversation, and fishing
cast.

## 2.3 Epistemic Reality

The game distinguishes at minimum:

-   what actually happened;
-   what was observable;
-   what a character observed;
-   what a character remembers;
-   what a character believes;
-   what a character claims;
-   what evidence exists;
-   what another character believes about that claim;
-   what an institution decides.

Therefore:

> **What happened ≠ what was seen ≠ what was remembered ≠ what is
> believed ≠ what is claimed ≠ what society accepts.**

This is not merely a detective mechanic. It is infrastructure for crime,
politics, relationships, reputation, trade, exploration, religion,
ecology, quests, and NPC AI.

## 2.4 Consequences Are Causal, Not Punitive

There should be no omniscient crime system.

If nobody can causally connect the player to a theft, the player can get
away with it.

If someone witnesses the event, information can spread. Its propagation
depends on relationships, credibility, incentives, distance,
institutions, communication channels, and distortion.

Failure should generally **change the simulation**, not simply return
`FAIL`.

A failed social check may:

-   anger someone;
-   amuse their enemy;
-   create pity;
-   generate a rumor;
-   reveal adjacent information;
-   cause the target to lie;
-   make another NPC curious;
-   close one route while creating another.

Success usually controls **immediacy and reliability**. Failure usually
controls **complication**.

## 2.5 Authored Semantics, Procedural Composition

The project should not attempt to procedurally invent complete stories
from nothing.

Instead it generates and simulates:

-   people;
-   pressures;
-   goals;
-   relationships;
-   facts;
-   beliefs;
-   complications;
-   locations;
-   opportunities;
-   evidence;
-   consequences;

and uses authored reusable structures to recognize and express
meaningful configurations.

The world produces causal material. Authored microstructures teach the
game how that material can become play.

## 2.6 Player Legibility Is Infrastructure

A simulation that cannot be understood by the player effectively does
not exist.

Therefore:

-   important personal statistics are visible;
-   hidden values are reserved for information the character should not
    know or that is intentionally discoverable;
-   checks expose qualitative judgment and causal reasons, not
    equations;
-   journal/situation UI exposes relationships among known people,
    objects, places, claims, and possibilities;
-   NPC actions must be explainable in developer tools;
-   generated places must communicate purpose and history spatially;
-   consequences should leave readable traces.

------------------------------------------------------------------------

# 3. Player Fantasy and Starting Identity

Character creation provides **trajectory, not mandatory biography**.

A new player can begin as a relatively faceless stranger and discover
the setting alongside the character.

A knowledgeable player should be able to create a character that already
points toward a fantasy such as:

-   respected mage;
-   itinerant smith;
-   hunter;
-   scholar;
-   social manipulator;
-   martial specialist;
-   farmer;
-   occult investigator.

The game should not require account-level unlocks to make experienced
players faster. **Player knowledge itself is intentional
meta-progression.**

Character creation can provide:

-   starting aptitudes;
-   background;
-   initial relationships;
-   cultural familiarity;
-   starting techniques;
-   possessions;
-   starting reputation;
-   initial skill biases.

These should suggest possibilities rather than prescribe a campaign.

------------------------------------------------------------------------

# 4. Core Play Loop

The broad loop is:

> **Town → notice possibilities → choose a reason to leave → prepare →
> venture outward → become distracted → discover → act → return with
> materials/knowledge/relationships/problems → world reacts → new
> possibilities appear**

Towns are not quest dispensers. They are dense islands of:

-   people;
-   institutions;
-   trade;
-   rumors;
-   workshops;
-   homes;
-   social conflict;
-   knowledge;
-   services;
-   history.

Wilderness is not filler between towns. It should contain:

-   ecosystems;
-   rare materials;
-   ruins;
-   travelers;
-   emergent situations;
-   hazards;
-   strange phenomena;
-   procedural sites;
-   routes;
-   evidence of distant events;
-   unexpected systems.

A location should usually have **multiple overlapping reasons to exist
and to visit**.

A player may travel to a forest for a crafting material, discover a
creature migration, meet an NPC pursuing a separate goal, encounter
evidence from an unresolved disappearance, find a ruin connected to a
divine concept, and return for reasons completely different from the
original trip.

------------------------------------------------------------------------

# 5. World Scale and Civilization

The desired density resembles a world with a **handful of substantial
towns separated by meaningful wilderness**, rather than continuous
urbanization.

Civilization should feel like:

> **Dense islands of detail inside large, captivating wilderness.**

The world is comfortably established. The player does not arrive at the
beginning of history or necessarily at its climax.

> **The player is born into the middle of history.**

World generation may create:

-   extinct families;
-   abandoned institutions;
-   old roads;
-   ruined settlements;
-   political scars;
-   old calamity zones;
-   provenance chains;
-   forgotten technologies;
-   transformed religious concepts;
-   displaced peoples.

These histories should constrain the present rather than exist solely as
lore text.

------------------------------------------------------------------------

# 6. Material and Technological Baseline

The mundane substrate is broadly **preindustrial and materially
grounded**, with Vintage Story as a useful tonal reference for physical
craft.

Expected technologies include:

-   hand tools;
-   smithing;
-   pottery;
-   agriculture;
-   preservation;
-   mills;
-   simple mechanical power;
-   wagons;
-   sailing;
-   fireplaces;
-   lanterns;
-   workshops;
-   masonry;
-   carpentry;
-   textiles.

The lesson to borrow is **material grounding**, not survival grind.

Basic biological maintenance should largely be assumed.

Food and drink should mostly grant **positive preparation benefits**
rather than impose universal hunger/thirst chores.

> **Preparation expands capability rather than prevents misery.**

Extreme environments may justify special expedition mechanics, but they
should be contextual rather than omnipresent maintenance taxes.

------------------------------------------------------------------------

# 7. Physical World and Immersive Interaction

The visual goal is a beautiful isometric RPG world with much more
physical affordance than its presentation initially suggests.

Most objects that are not plausibly fixed in place should be
interactable.

Candidate spatial representation:

-   a visible world tile contains a 2×2 set of subslots/quadrants;
-   objects can occupy one or more subslots;
-   objects have footprints;
-   objects may expose supporting surfaces;
-   objects may stack vertically when support, volume, and weight
    permit;
-   larger objects can span tiles or multiple subslots.

The more general abstraction is:

> **Objects occupy volume and may expose surfaces capable of supporting
> other objects or actors.**

Objects should use composable affordance tags such as:

-   Movable
-   Carryable
-   Openable
-   Lockable
-   Breakable
-   Flammable
-   Container
-   Solid
-   Stackable
-   SupportsWeight
-   ProducesSound
-   Climbable
-   Tool
-   WorkSurface

Example:

A locked elevated window is not a single scripted puzzle.

The player might:

-   pick the lock;
-   break it and create noise;
-   obtain a key;
-   climb from another structure;
-   stack boxes to reach it;
-   use magic;
-   persuade someone to open it;
-   enter somewhere else.

The game should prefer **systemic spatial problems** over bespoke
one-solution puzzles.

------------------------------------------------------------------------

# 8. Time, Movement, and Encounter Model

The game should not switch into a separate combat world.

Current direction:

> **Continuous isometric tile/grid world with an ATB/tick-like action
> economy.**

The player directly controls one protagonist.

Companions are:

-   recruited;
-   equipped;
-   trained;
-   influenced;
-   configured;

but remain autonomous people rather than additional chess pieces.

Movement, attacks, speech, opening a door, drinking, throwing an object,
restraining someone, or manipulating the environment should all
participate in compatible time/action rules.

An encounter is **not synonymous with combat**.

The player may:

-   talk to hostile creatures;
-   threaten;
-   retreat;
-   observe;
-   hide;
-   manipulate terrain;
-   negotiate;
-   attack;
-   lure;
-   distract;
-   feed;
-   trap.

Social interaction can become violence and violence can return to social
interaction without a mode transition.

------------------------------------------------------------------------

# 9. Combat Philosophy

Combat has not yet been fully specified, but established requirements
are:

-   one directly controlled protagonist;
-   autonomous companions;
-   no battle transition;
-   tile-aware spatial positioning;
-   environmental affordances;
-   readable timing;
-   enemies using compatible actions and statistics;
-   Perception and other attributes changing the information/options
    available during battle;
-   different weapon families supporting genuinely different play
    styles;
-   preparation and equipment niches mattering without becoming
    mandatory chores.

Monster Hunter is an important reference because weapon choice changes
**how the player understands and approaches an encounter**, rather than
merely changing damage coefficients.

The long-term target should be a smaller set of mechanically meaningful
weapon disciplines rather than a huge list of statistically redundant
weapons.

------------------------------------------------------------------------

# 10. Attributes, Skills, and Relative Capability

Core attributes should be clearly numerical and understandable.

Exact final attribute list is unresolved.

The governing rule is more important:

> **Attributes determine breadth and resolution of possible interaction.
> Skills determine trained competence within those possibilities.**

Checks compare:

> **Attribute + Skill + circumstances ↔ opposing capability/difficulty**

The result determines not only probability but **what options and
information are available**.

Example: Perception

Against an easy target, high Perception might reveal:

-   concealed equipment;
-   injuries;
-   probable moves;
-   behavioral tells;
-   environmental opportunities;
-   hidden intentions;
-   material details.

Against an equal target, only standard information may be available.

Against a superior deceiver, the player may receive little or
misleadingly uncertain information.

Every primary attribute should have equivalent systemic relevance.

Skills are governed by one or two attributes. Examples could include:

-   Perception + Intelligence → Investigation
-   Perception + Dexterity → Marksmanship
-   Strength + Dexterity → weapon discipline
-   Intelligence + Willpower → magical discipline
-   Charisma + Perception → social reading/deception
-   Strength + Constitution → Athletics

Hard absolute gates should be used sparingly. Relative capability should
usually produce **gradations of access and understanding**.

------------------------------------------------------------------------

# 11. Progression

## 11.1 Use-Driven Growth

The character gets stronger by **doing the thing**.

Strength improves through meaningful use of Strength-governed skills.
Smithing improves by smithing. Perceptual development follows meaningful
perceptual work.

Growth should be proportional to factors such as:

-   challenge;
-   quality of execution;
-   preparation;
-   novelty;
-   commitment;
-   difficulty relative to current capability.

Repeated trivial spam should rapidly diminish in value.

A conceptual model:

> `growth ≈ relevant use × challenge × commitment × preparation quality × novelty`

## 11.2 Focus

The player can deliberately focus development, but the focus system
should be distinctive and low-maintenance.

It should not be:

-   mandatory food buffs;
-   constant potion upkeep;
-   repetitive XP chores.

The player establishes a developmental intention and then plays
normally.

Possible future implementations include:

-   training vows;
-   chosen disciplines;
-   mentors;
-   structured practice;
-   temporary commitments;
-   projects;
-   challenges;
-   environmental training contexts.

Balancing every possible training enhancer should provide a **bonus**,
never define the baseline required to progress correctly.

> **Optimization should feel like getting away with something, not
> paying your chores.**

## 11.3 Slow Attributes, Meaningful Thresholds

Attributes grow slowly.

Every handful of points should materially change what can be attempted,
understood, overpowered, or bypassed.

Old content can therefore become newly legible or trivial without level
scaling.

## 11.4 Mortal and Post-Mortal Progression

Normal level/capability defines a broad mortal envelope.

Eventually exceptional methods can push statistics beyond normal
constraints:

-   magic;
-   biology;
-   divine interaction;
-   calamity exposure;
-   artifacts;
-   impossible training;
-   conceptual transformation.

The progression fantasy becomes:

> **person → specialist → master → impossible person → mythic being →
> near-godhood**

The world should eventually recognize the character as **ontologically
abnormal**, not merely numerically stronger.

------------------------------------------------------------------------

# 12. Level and Fame

Level is a **calculated summary**, not a source of statistics.

It communicates average/overall capability while allowing severe
specialization.

A Level 80 diplomat may be physically unimpressive but socially
overwhelming.

A Level 20 swordsman may possess unexpectedly exceptional Swordsmanship
while being narrow everywhere else.

Conceptually:

> **Level ≈ peak capability + practiced skill profile + supporting
> attributes + Fame**

Weights should diminish so one extreme statistic does not completely
define level.

Fame is intentionally manipulable.

A powerful character who loses reputation, disappears, fakes death, or
becomes publicly discredited may reduce their socially legible level
without forgetting their actual skills.

This creates a distinction between:

-   actual capability;
-   calculated level;
-   socially estimated level.

------------------------------------------------------------------------

# 13. Archetypes Instead of Fixed Classes

The game is nearly classless.

The player does not need to choose "Black Mage" from a menu and fill a
predetermined tree.

Instead:

> **character → behavior/investment → affinities → emerging archetypes →
> specialization/hybridization**

Repeated behavior, training, knowledge, traits, equipment, and
investments gradually cause the character to embody recognizable
archetypes.

Archetypes may carry benefits and drawbacks.

They should be:

-   fuzzy;
-   overlapping;
-   culturally interpreted;
-   mostly invisible as numerical meters.

The world may recognize the character:

> "You've got the habits of a black mage."

Different cultures may apply different names to the same configuration.

The player builds a person. **The world supplies names for what that
person has become.**

Grim Dawn is useful as a contrast: its dual Masteries create strong
combinatorial identity, but this project should capture the pleasure of
hybridization without asking the player to select two permanent boxes.

------------------------------------------------------------------------

# 14. Crafting and Materials

Crafting is **component assembly constrained by semantic tags**.

A recipe is a construction specification, not a fixed ingredient list.

Example:

``` text
Longsword
  1 × BladeMaterial
  1 × GripMaterial
  1 × Binding
  requires Forgeable
```

Requirements can range from broad:

-   AnyWood
-   Metal
-   Fiber

to specialized:

-   HardWood + Resonant
-   CreaturePart + Hollow + OnceLiving
-   material associated with a deity of Separation

Any item satisfying the required tags can substitute.

Its material and special properties can propagate into the result.

Therefore the player chooses both:

-   **what to make**;
-   **what to make it from**.

This creates a procedural optimization landscape. A strange creature
part may unexpectedly satisfy the requirements for a weapon component.
An obscure material interaction can become the foundation of a build.

Tags should form a shared semantic language across:

-   crafting;
-   ecology;
-   AI;
-   quests;
-   magic;
-   trade;
-   environmental interaction.

------------------------------------------------------------------------

# 15. Magic

Magic is a combination of:

-   mathematics;
-   manipulation of natural forces;
-   physical alchemy;
-   learned technique.

The current core formulation is:

> **Magic is a natural science whose equations can be performed.**

It is not fundamentally a bloodline gift.

Magic should involve:

-   matter;
-   energy;
-   geometry;
-   symbols;
-   materials;
-   environmental conditions;
-   conceptual relationships;
-   learned procedures.

Progression should move from:

> **recipe → understanding → manipulation → exploitation**

Experienced players should be capable of sequence-breaking through
knowledge.

Physical alchemy should remain important and connected to the
material/tag system.

------------------------------------------------------------------------

# 16. Gods, Concepts, and Metaphysics

The cosmological foundation currently contains four core divine
dimensions:

-   **Light**
-   **Dark**
-   **Space**
-   **Time**

Around them is an effectively unbounded field of deities embodying
**concepts**, not specific objects.

Potential conceptual domains include:

-   Expectation;
-   Separation;
-   Recognition;
-   Longing;
-   Recurrence;
-   Thresholds.

Only a finite subset is discovered in a given playthrough.

Concepts make gods real. A deity can cease to exist **in its current
form** if the underlying concept changes.

Conceptual cycle:

> **experience → concept → cultural interpretation → deity → influence
> on reality → new experience → changed concept**

Gods can potentially:

-   evolve;
-   merge;
-   split;
-   be culturally reinterpreted;
-   become locally dominant;
-   weaken when conceptual reinforcement changes.

The four core gods may be fundamentally different from emergent outer
deities.

This system should remain a later-stage feature until the mundane
simulation is strong enough for divine distortion to mean something.

------------------------------------------------------------------------

# 17. Ecology, Monsters, and Calamities

Ordinary fantastical ecology should be coherent.

Encounter composition should be **ecologically and narratively
plausible**, not arbitrary random tables.

Creatures have:

-   habitats;
-   movement;
-   pressures;
-   diets;
-   relationships;
-   reproduction/migration where useful;
-   interactions with people;
-   exceptional reasons for appearing outside normal ranges.

The desired early experience may involve leaving a town into a sunflower
plain or shoulder-high grass and discovering something made of wood and
meat: strange, uncomfortable, but apparently part of the world's ecology
rather than a random monster spawn.

Out-of-place creatures should have an engaging causal explanation.

## Calamities

Calamities are localized naturalistic disasters linked at deeper levels
to divine imbalance.

They should not simply be generic "corruption zones."

A calamity has reproducible rules.

It may be:

-   ancient and stabilized;
-   new and catastrophic;
-   small and routine;
-   ecologically transformative;
-   economically valuable;
-   culturally normalized.

Science and religion may describe different depths of the same
phenomenon.

------------------------------------------------------------------------

# 18. Peoples and Culture

The game should use a small-to-moderate set of highly legible sapient
peoples rather than procedurally generating endless species.

Peoples should have:

-   strong silhouettes;
-   meaningful biology;
-   historical relationships;
-   ordinary presence in civilization.

Biology matters but is not destiny.

Culture is tied primarily to **place, history, geography, institutions,
and economy**, not species.

Two distant populations of the same species may be culturally very
different.

Mixed-species neighbors may share a strong local culture.

Heritage can leave smaller fingerprints without dictating personality or
society.

This makes procedural settlements more coherent: culture can be
generated from the history and function of a place.

------------------------------------------------------------------------

# 19. Home

The player owns/manages a **house**, not a colony.

The home provides:

-   decoration;
-   storage;
-   workstations;
-   passive life-skill-adjacent benefits;
-   invited residents;
-   narrative calm;
-   memory/trophy display;
-   player expression.

People invited to live there should be people, not service-bonus tokens.

Benefits should usually emerge through:

-   relationships;
-   possessions;
-   character-associated effects;
-   work;
-   narrative variables.

The house becomes a **physical record of the playthrough**.

------------------------------------------------------------------------

# 20. NPC Model

Each sufficiently instantiated NPC may possess:

-   identity;
-   age/biology;
-   attributes;
-   skills;
-   traits;
-   possessions;
-   equipment;
-   relationships;
-   memories;
-   knowledge;
-   beliefs;
-   claims;
-   preferences;
-   needs;
-   goals;
-   location;
-   history;
-   occupation;
-   Fame;
-   calculated Level;
-   mutable Importance.

NPC generation should determine a plausible person first and calculate
level afterward.

Example:

The world requires a fisherman. Generation produces the skills,
attributes, age, knowledge, relationships, and equipment appropriate to
that life. The resulting person happens to calculate to Level 45.3.

A former swordsman who became a fisherman should retain that history in
their capability profile.

------------------------------------------------------------------------

# 21. Importance and Simulation Resolution

Importance is one of the project's most important architectural
concepts.

It determines:

-   simulation resolution;
-   frequency of consequential opportunities;
-   planning budget;
-   memory detail;
-   relationship detail;
-   whether coarse events instantiate into concrete events;
-   narrative attention.

It should **not directly increase combat power**.

A low-importance NPC may experience a month as a handful of coarse
transitions.

If that NPC becomes implicated in something meaningful:

-   their importance rises;
-   more concrete state is instantiated;
-   their decisions receive greater resolution;
-   they encounter more consequential opportunities;
-   they progress through the same rules as everyone else.

Existing coarse history should constrain newly instantiated detail
rather than being overwritten.

Importance must be able to fall again.

The game should therefore allow a playthrough's cast to emerge
naturally:

> **The simulation selects its own recurring characters by discovering
> whose lives became relevant.**

------------------------------------------------------------------------

# 22. NPC AI

Do not build general-purpose artificial intelligence.

NPCs reason over structured facts and authored goal/action patterns.

Example knowledge:

``` text
FishMigration(Salmon, EasternRiver, Tuesday)
Likes(Friend, SalmonDish)
Owns(Self, FishingRod)
Skill(Self, Fishing, 61)
Affinity(Self, Friend, 72)
```

A reusable goal pattern can recognize:

``` text
Goal: ObtainDesiredThingForPerson

conditions:
  relationship sufficiently valued
  knows target preference
  knows acquisition method

utility:
  relationship value
  generosity
  cost
  risk
  competing goals
```

The surprising behavior comes from recombination.

An NPC can hear a theft rumor, dislike the accused or another person,
recognize a social opportunity, alter the claim, and spread a false
accusation.

An NPC can know fish migration patterns and deliberately seek a fish
because a friend enjoys that dish.

The key is:

> **NPCs act on their model of reality, not omniscient game state.**

Developer tooling must be able to answer:

> **WHY DID THIS NPC DO THIS?**

with a causal trace.

------------------------------------------------------------------------

# 23. Epistemic System

Core information entities should likely include:

-   Fact
-   Event
-   Observation
-   Memory
-   Claim
-   Belief
-   Evidence
-   Source
-   Confidence
-   Provenance
-   Topic
-   Relationship-to-information
-   Institutional record

Information transfer should preserve provenance when possible.

A claim might contain:

``` text
Subject: Bob
Predicate: stole
Object: Martha's necklace
Source: Ellen
Confidence: 0.61
AcquiredBy: conversation
Timestamp: Tuesday
```

A later retelling can:

-   preserve;
-   omit;
-   distort;
-   substitute;
-   exaggerate;
-   weaponize;
-   deny;

parts of that claim.

Rumor is therefore not a magical global reputation update.

------------------------------------------------------------------------

# 24. Crime and Authority

Crime follows causal epistemology.

A theft can produce:

-   witnesses;
-   physical evidence;
-   missing-property knowledge;
-   suspicion;
-   claims;
-   reports;
-   institutional action.

Authorities act on **what they believe they can establish**, not on the
simulation's hidden truth.

Wealth protects itself diegetically:

-   poor homes contain less valuable property and less security;
-   rich homes contain better property but guards, locks, witnesses,
    institutions, and social consequences.

A clever low-level player can still sequence-break a rich target.

A powerful player can overpower security.

The game should not invent invisible anti-theft scaling simply because
an item is valuable.

------------------------------------------------------------------------

# 25. Dialogue

Dialogue is a clean nested interface with a visible portrait and
epistemically gated character information.

A target sheet may evolve from:

``` text
Mara — Fisher
Strength: ?
Perception: Seems high
Disposition: Friendly
Known: Mentioned the eastern river
```

to:

``` text
Perception: 41–48
```

and eventually:

``` text
Perception: 44
```

as the player's knowledge becomes sufficiently precise.

Dialogue has three conceptual layers.

## Contextual dialogue

Fast, immediately relevant options derived from:

-   situation;
-   relationship;
-   location;
-   current goals;
-   known facts.

## Topic dialogue

The player can select any known:

-   person;
-   place;
-   item;
-   event;
-   claim;
-   concept.

The game compares this topic against the NPC's epistemic state.

## Intent

The player chooses what they are trying to do:

-   ask;
-   tell;
-   verify;
-   accuse;
-   persuade;
-   deceive;
-   threaten;
-   joke;
-   trade information;
-   request secrecy;
-   request action.

Outcomes are not binary.

The NPC may:

-   reveal everything they believe;
-   reveal part;
-   refuse;
-   lie;
-   redirect;
-   demand something;
-   become suspicious;
-   expose adjacent information;
-   update beliefs;
-   realize the player knows something sensitive.

> **Dialogue expresses state. Dialogue does not invent authoritative
> state.**

------------------------------------------------------------------------

# 26. Checks and Uncertainty

The player should not stare at exact social/combat percentages.

Use a fuzzy five-tier verbal system such as:

1.  **Harsh**
2.  **Unfavorable**
3.  **Even**
4.  **Favorable**
5.  **Very Likely**

"Very Likely" is not guaranteed.

The UI should explain the most relevant reasons the character can
perceive:

> **Ask directly --- Favorable**\
> You have a good relationship and know they appreciate directness.

> **Tackle --- Harsh**\
> They appear considerably stronger than you and their footing is
> stable.

Higher relevant attributes improve not only odds but the **quality of
pre-action understanding**.

Principle:

> **Expose the judgment, not the equation.**

------------------------------------------------------------------------

# 27. Failure

Failure has semi-persistent effects.

Repeated identical attempts should not function as slot-machine rerolls.
The player changes circumstances before meaningfully trying again.

Failure can:

-   create enemies;
-   close routes;
-   generate new witnesses;
-   produce pity;
-   create rumors;
-   reveal information indirectly;
-   interest a rival;
-   alter institutional attention;
-   expose hidden knowledge;
-   change later conversations.

The player should not know exactly what success or failure guarantees.

The simulation is allowed to breathe.

------------------------------------------------------------------------

# 28. Information Distribution and News

During ordinary play, the player should know only what can reasonably
reach them.

Interesting developments surface through:

-   NPC barks;
-   conversation;
-   travelers;
-   taverns;
-   merchants;
-   letters;
-   guild networks;
-   notice boards;
-   institutions;
-   newspapers or equivalents where appropriate.

Channels have different reliability, speed, and bias.

The narrative salience/director system may increase the probability that
an already-valid carrier brings an interesting event toward the player's
vicinity.

It must **not teleport knowledge**.

A notice board is a local dashboard into the simulation, not necessarily
a quest board.

Examples:

``` text
CARAVAN OVERDUE
Three days late from the northern road.

BUYING RIVER TROUT
Prices unusually high this week.

WARNING
Livestock missing near the eastern farms.
```

An optional external/post-hoc chronicle may reveal more of the hidden
causal history, particularly for players who enjoy seeing what happened
beyond their character's awareness.

------------------------------------------------------------------------

# 29. Situations, "Quests," and the Knowledge Journal

The conventional quest log is the wrong abstraction.

The UI should be a **player-readable knowledge graph with situation
clustering**.

A developing matter may naturally cluster:

-   people;
-   objects;
-   locations;
-   claims;
-   evidence;
-   events;
-   unresolved questions;
-   possible approaches.

Example cluster:

**Missing Northern Shipment**

Nodes might include:

-   Mara;
-   Mara's brother;
-   grain;
-   northern road;
-   purchaser;
-   caravan;
-   storm;
-   bridge;
-   conflicting claims.

Selecting any node opens what the character knows about it and navigates
laterally to related knowledge.

Three important categories:

### Facts / claims

What the character knows or has been told, including provenance and
contradictions.

### Leads

Things the character can currently reason might reveal useful
information.

### Approaches

Ways the character currently knows they might alter, pursue, exploit, or
resolve part of the situation.

Clusters can:

-   split;
-   merge;
-   mutate;
-   partially resolve;
-   go dormant;
-   become irrelevant;
-   reappear later.

There is no requirement for one canonical ending.

A missing-person situation may become a theft, political scandal,
voluntary disappearance, monster encounter, trade dispute, or several
things simultaneously.

------------------------------------------------------------------------

# 30. Procedural Narrative

The game does not generate complete stories.

It generates **casts, pressures, facts, relationships, complications,
opportunities, places, and consequences**, then uses reusable authored
expressive structures.

Candidate storylet recognizers:

``` text
A dislikes B
A possesses damaging claim concerning B
A believes audience may accept claim
→ SpreadClaim
```

``` text
Person missing
Expected arrival passed
Someone cares about person
→ ExpressConcern / Investigate / Report
```

``` text
False claim exists
Contradictory evidence discovered
→ Confront / Verify / Suppress / Exploit
```

Storylets should be:

-   small;
-   reusable;
-   semantically precise;
-   composable;
-   sensitive to personality/culture/relationship;
-   capable of producing new simulation state.

The goal is not infinite prose. It is **infinite recombination of
meaningful state changes**.

------------------------------------------------------------------------

# 31. Narrative Salience and Conservation

A deep simulation will generate enormous amounts of uninteresting
activity.

Therefore a director/salience layer is mandatory.

It should evaluate:

-   novelty;
-   consequence;
-   proximity;
-   player connection;
-   unresolved tension;
-   relationship importance;
-   unusual causal chains;
-   reversals;
-   stakes;
-   recurrence;
-   thematic relevance.

It may:

-   increase simulation resolution;
-   preserve a situation;
-   encourage valid information carriers;
-   prioritize dialogue/barks;
-   promote actors' Importance;
-   retain evidence;
-   create opportunities for continuation.

It must not fabricate causal facts merely to force drama.

The goal is **narrative conservation**: prevent the most interesting
consequences from silently disappearing before the player has a
plausible opportunity to encounter them.

------------------------------------------------------------------------

# 32. Procedural Places

Spatial generation follows:

> **Do not procedurally draw maps first. Generate purposes,
> relationships, pressures, and constraints, then realize them through
> authored spatial pieces.**

A memorable place is memorable because its geometry expresses:

-   function;
-   structure;
-   history;
-   pressure;
-   a perceivable problem.

Settlement generation should broadly move through:

1.  purpose;
2.  geography;
3.  founding/history;
4.  population/institutions;
5.  functional graph;
6.  district graph;
7.  roads/lots;
8.  interiors;
9.  scars/alterations;
10. decoration;
11. validation;
12. repair.

Causal chain:

> **CAUSE → PRESSURE → INSTITUTION → SPATIAL REQUIREMENT → PHYSICAL
> EXPRESSION**

World generation should answer **why** a place exists before deciding
exactly what it looks like.

------------------------------------------------------------------------

# 33. Procedural Dungeons

Dungeons are a more achievable early target than fully generated towns.

Desired structure:

> **purpose/history → navigation structure → obstacles/opportunities →
> inhabitants → loot/evidence → multiple approaches**

Useful spatial grammar elements:

-   LockKey
-   AlternateRoute
-   SecretShortcut
-   HazardBypass
-   GuardedThreshold
-   DestructibleBarrier
-   DiggableBypass
-   OneWayDrop
-   ObservationBeforeEncounter
-   TreasureDetour
-   FactionRoute
-   ReturnShortcut

The target is:

> **procedural problems, not procedural puzzles**

unless the game later implements a verified general puzzle substrate.

Candidate maps should be generated, scored, rejected, and repaired
rather than accepting the first valid output.

------------------------------------------------------------------------

# 34. Death and Defeat

Ordinary defeat costs **momentum, not permanent progress**.

Potential ordinary consequences:

-   temporary weakness;
-   recovery time;
-   relocation/rescue;
-   missed events;
-   relationship consequences;
-   world advancement during incapacity.

Companions should not become permanent-loss liabilities by default.

Rare exceptional spaces may communicate opt-in transformative stakes:

> "Dying here may resurrect you as something else."

Permanent or severe transformations should generally be:

-   interesting;
-   clearly signaled;
-   unusual;
-   consented to through risk-taking.

------------------------------------------------------------------------

# 35. Aesthetic and Tonal Direction

The desired setting is weird but grounded.

Important tonal references include:

-   Final Fantasy IX: warmth, atmosphere, creature design, recognizable
    fantasy tropes made specific;
-   Morrowind: cultural alienness and place-specific identity;
-   NieR/Drakengard: unnerving metaphysical implications;
-   Caves of Qud: strange specificity;
-   Elona/Elin: absurdity that still belongs to the world.

The game should be capable of humor, domesticity, horror, wonder, and
ridiculous systemic outcomes without feeling like a random-content
generator.

The weirdest things need **contextual belonging**.

------------------------------------------------------------------------

# 36. Research Findings and Competitive Comparison

This section incorporates external research performed for this draft.
These findings are evidence and comparison, not requirements copied
wholesale.

## 36.1 Dwarf Fortress --- Causal Elements Before Plot

Tarn Adams described an early design method of breaking stories into
core elements and implementing the rules governing those elements rather
than trying to author a fixed plot. This closely supports the project's
simulation-first narrative doctrine.

**Lesson:** build event primitives and causal rules that can produce
story material. Do not expect procedural generation to reproduce
sophisticated authored symbolism automatically.

**Competitive distinction:** Dwarf Fortress maximizes simulation depth
and historical causality. This project should compete on **legibility,
direct character interaction, RPG build expression, and authored-feeling
presentation** rather than attempting to out-simulate DF in every
domain.

Source: Game Developer, "Interview: The Making Of Dwarf Fortress"\
https://www.gamedeveloper.com/design/interview-the-making-of-dwarf-fortress

## 36.2 Caves of Qud --- Multi-Level Generation and "Bones"

Caves of Qud generates history before using that history to influence
government, characters, architecture, and map generation. Its developers
describe giving players important "bones" on which interesting stories
can hang.

Its generated villages combine history, culture, architecture,
resources, NPCs, and quests.

**Lesson:** higher-level facts should constrain lower-level realization.
Generated history is most valuable when it affects present material
reality.

**Refinement:** our settlement generator should explicitly preserve a
dependency graph from history/cause to physical expression so that a
player can often infer why something exists.

**Competitive distinction:** Qud combines handcrafted trunk content with
procedural texture. Our project can push further into **persistent
social epistemology, autonomous NPC goals, and player-readable situation
clustering**.

Sources:\
https://www.gamedeveloper.com/design/tapping-into-the-potential-of-procedural-generation-in-caves-of-qud\
https://gw-prd.hexagon.unity.com/resources/systems-driven-design-in-caves-of-qud\
https://www.gdcvault.com/play/1025914/Math-for-Game-Developers-End\
https://gdcvault.com/play/1024990/Procedurally-Generating-History-in-Caves

## 36.3 Qud History Generation --- Simulate Selectively

Jason Grinblat's history-generation work explicitly demonstrates that
convincing history does not require a complete historical simulation;
events can be generated and rationalized within a constrained system.

**Lesson:** this validates our LOD philosophy beyond NPCs. The world
does not need maximum simulation fidelity in every historical era. It
needs enough persistent causal structure to constrain the present.

## 36.4 Wildermyth --- Authored Events Matching Procedural State

Wildermyth selects authored events based on current procedural
circumstances, personality hooks, relationships, and other targeting
criteria.

**Lesson:** authored expression can be selected by simulated state
without writing a unique story for every combination.

**Refinement:** our storylet library should have explicit applicability
predicates, novelty/repetition controls, semantic effects, and
cooldown/history weighting.

**Competitive distinction:** Wildermyth's events often resolve as
discrete authored scenes. Our project should allow storylets to operate
as **small state transitions inside a continuously simulated world**, so
consequences need not begin or end with a scene.

Sources:\
https://wildermyth.com/wiki/Event_Types\
https://wildermyth.com/wiki/Event

## 36.5 Shadows of Doubt --- Investigation Board and Simulated Citizens

Shadows of Doubt demonstrates the player appeal of connecting evidence
on an investigation board inside a procedurally simulated city. Citizens
have identities, jobs, apartments, and routines; cases permit
lockpicking, breaking doors, sabotaging systems, bribery, and other
approaches.

**Lesson:** the knowledge-cluster UI has proven neighboring design
territory. Players can enjoy navigating a graph of evidence and people.

**Refinement:** differentiate our journal by making the graph
**epistemic and universal**, not primarily case evidence. The same
interface should support ecology, relationships, trade, rumors, magic,
provenance, politics, and quests.

Source:\
https://store.steampowered.com/app/986130/Shadows_of_Doubt/

## 36.6 Prom Week / Comme il Faut --- Social Physics

Prom Week explicitly pursued "social physics": reusable social
considerations and actions that allow emergent solutions while
preserving concrete characters, histories, likes/dislikes, and authored
dialogue variants. The Comme il Faut research frames
reusable/recombinable social norms and interactions as a way to reduce
the authoring explosion caused by broad social possibility spaces.

This is extremely relevant.

**Lesson:** do not represent social AI as one generic disposition score.
Build reusable social predicates, norms, intents, histories, statuses,
and consequences.

**Refinement:** the epistemic system should integrate with a **social
rule layer** that can reason about: - loyalty; - reciprocity; -
jealousy; - status; - obligation; - taboo; - trust; - embarrassment; -
rivalry; - cultural norms.

These rules should influence both action selection and interpretation of
information.

Sources:\
https://promweek.soe.ucsc.edu/2011/11/12/gameplay-and-social-physics/\
https://ojs.aaai.org/index.php/AIIDE/article/view/12454\
https://promweek.soe.ucsc.edu/about/

## 36.7 Versu --- Autonomous Character Interaction

Versu focused on character interaction as primary play, with autonomous
characters operating under a social model and forming relationships not
explicitly authored in advance.

**Lesson:** the distinction between simulation state and expressive
dialogue is well-founded. Social state can produce authored-feeling
interaction without every relationship being predefined.

**Refinement:** author dialogue in semantic acts and realization
fragments rather than allowing text generation to define game truth.

Sources:\
https://versu.com/about/\
https://versu.com/

## 36.8 Monster Hunter --- Ecology, Preparation, and Play-Style Identity

Modern Monster Hunter continues to foreground ecological interaction and
uses distinct weapon styles to create deep differences in approach.

**Lesson:** creature ecology should affect actual encounter behavior and
local culture, not exist solely in bestiary text. Preparation should
create tactical opportunity.

**Refinement:** each major weapon discipline should change: - preferred
range; - movement rhythm; - action timing; - environmental use; -
defensive options; - information priorities; - companion synergy.

Source:\
https://www.polygon.com/impressions/521156/monster-hunter-wilds-interview-preview

## 36.9 Grim Dawn --- Hybrid Build Identity

Grim Dawn allows two Masteries to combine into a dual class, producing
clear archetypal synergy.

**Lesson:** players enjoy discovering interactions between recognizable
mechanical identities.

**Refinement:** because our game avoids explicit class selection,
archetype recognition must still provide enough **mechanical texture**
that becoming a hybrid is more than receiving a label. Emergent
archetypes should affect affordances, technique learning, drawbacks,
cultural recognition, or resource behavior.

Source:\
https://www.grimdawn.com/guide/character/masteries/

## 36.10 Crimson Desert --- Possibility Density and Its Failure Mode

Contemporary reviews praise Crimson Desert's enormous breadth,
exploration, hidden activities, and system variety, while also
criticizing overwhelming complexity, clunky controls, unclear puzzles,
inventory friction, and inconsistent narrative cohesion.

This is a particularly useful warning because it targets the same
experiential ambition.

**Lesson:** "there is always another system" is exciting only when: -
controls remain coherent; - UI hierarchy is excellent; - systems reuse
common interaction language; - new mechanics are introduced through
play; - content retains causal/narrative context.

**Refinement:** possibility density must come from **recombination of
shared primitives**, not a collection of isolated minigames.

Sources:\
https://www.techradar.com/gaming/crimson-desert-review\
https://www.creativebloq.com/entertainment/gaming/crimson-desert-ps5-review-a-massive-beautiful-fantasy-simulation-where-stuff-happens

## 36.11 Immersive Sims --- Multiple Systemic Solutions

Modern discussion of the immersive-sim tradition emphasizes player
choice, dynamic environments, and multiple approaches to problems.

**Lesson:** our physical and social systems should expose reusable verbs
that cross content boundaries. A lock, witness, rumor, creature, or
environmental hazard should not require bespoke interaction code
whenever a shared action can plausibly apply.

Source:\
https://www.polygon.com/gaming/460227/indie-immersive-simulation-games-genre-trend

## 36.12 Godot + Engine-Independent Simulation

Godot remains a credible presentation/runtime choice. A useful
contemporary Godot .NET simulation framework demonstrates the
architectural pattern of keeping a pure C# deterministic simulation core
separate from a Godot adapter.

This is not a requirement to use that framework. It is evidence that the
proposed separation is practical.

**Lesson:** the simulation should not depend on scene-tree state for
authoritative rules.

Source:\
https://store.godotengine.org/asset/xpturn/xpturn-klotho/

------------------------------------------------------------------------

# 37. Refined Competitive Position

The game should not market itself internally as "better Dwarf Fortress"
or "procedural JRPG."

Its more defensible niche is:

> **A character-focused systemic RPG where the world has deep causal
> continuity, NPCs act on incomplete knowledge, and the player can
> interact with that simulation with the clarity and intentionality of a
> handcrafted RPG.**

Relative strengths to pursue:

  ------------------------------------------------------------------------------
  Reference               What it excels at            Our target
                                                       differentiation
  ----------------------- ---------------------------- -------------------------
  Dwarf Fortress          historical/simulation depth  direct RPG agency,
                                                       legibility, character
                                                       presentation

  Caves of Qud            systemic weirdness +         deeper persistent social
                          generated history            epistemology and NPC
                                                       agency

  Shadows of Doubt        procedural investigation     universal knowledge
                                                       graph, broader
                                                       RPG/ecology/progression

  Wildermyth              authored procedural          continuous causal
                          narrative                    simulation rather than
                                                       scene-centric events

  Elin/Elona              absurd                       stronger causal narrative
                          possibility/progression      and world legibility

  Monster Hunter          ecology/preparation/weapon   apply ecological
                          identity                     reasoning across an RPG
                                                       world

  Morrowind               cultural                     procedural systems that
                          specificity/exploration      preserve place-specific
                                                       identity

  Disgaea                 extreme                      make optimization
                          progression/optimization     interact with simulated
                                                       world state

  Grim Dawn               build combinatorics          emergent archetypes
                                                       rather than selected
                                                       classes

  NieR/Drakengard         metaphysical narrative       systemic metaphysics
                          identity                     capable of becoming
                                                       gameplay

  Crimson Desert          constant discovery/system    coherent shared
                          breadth                      primitives and less
                                                       system/UI fragmentation
  ------------------------------------------------------------------------------

------------------------------------------------------------------------

# 38. Architecture Recommendation

Use **Godot + C#** for the client/presentation layer unless prototyping
exposes a concrete blocker.

Keep authoritative simulation engine-independent.

Suggested solution structure:

``` text
Game.Core
  entities
  attributes
  skills
  actions
  items
  tags
  effects
  checks
  time
  events

Game.Knowledge
  facts
  observations
  claims
  beliefs
  memories
  evidence
  provenance
  information-transfer

Game.Agents
  preferences
  needs
  goals
  planning
  decisions
  relationships
  importance
  simulation-LOD

Game.World
  locations
  settlements
  ecology
  economy
  travel
  weather
  calamities
  history

Game.Narrative
  situations
  storylets
  salience
  clustering
  dialogue-semantics
  consequences
  chronicle

Game.Content
  creatures
  peoples
  cultures
  items
  recipes
  techniques
  dialogue-fragments
  situation-patterns
  spatial-pieces

Game.Godot
  rendering
  input
  UI
  audio
  animation
  local-map presentation

Game.Tests
Game.SimLab
```

The Core should be runnable without Godot.

------------------------------------------------------------------------

# 39. Simulation Lab

A Simulation Lab should be treated as a first-class development product.

Required capabilities eventually include:

-   generate populations;
-   advance time quickly;
-   inspect actor state;
-   inspect epistemic graphs;
-   ask why an actor acted;
-   trace provenance;
-   inspect situation clusters;
-   compare coarse and fine simulation;
-   seed/replay simulations;
-   visualize importance;
-   detect runaway economies/progression;
-   detect deadlocks;
-   run property/invariant tests;
-   generate spatial candidates;
-   score/reject maps;
-   inspect narrative salience.

Example command-level goals:

``` text
Generate 5,000 actors.
Advance 20 years.
Report:
  skill distributions
  relationship distributions
  importance distribution
  rumor mutation
  unresolved goals
  economic instability
  generated situations
  simulation time
```

Without this tooling, emergent bugs will become nearly impossible to
diagnose.

------------------------------------------------------------------------

# 40. Determinism and Debuggability

Even if the final game does not require lockstep multiplayer,
deterministic or highly reproducible simulation is strategically
valuable.

Every consequential decision should be traceable through:

-   seed;
-   inputs;
-   facts considered;
-   utility terms;
-   selected goal;
-   selected action;
-   state changes.

Avoid authoritative dependence on:

-   frame rate;
-   visual scene state;
-   nondeterministic iteration;
-   uncontrolled random calls.

The game should be able to reproduce a bizarre emergent event from a
save/seed/log whenever practical.

------------------------------------------------------------------------

# 41. Thesis Prototype

Do **not** begin with the full world.

Build:

-   one small town;
-   one wilderness region;
-   one small dungeon/site;
-   roughly 20--30 persistent NPCs;
-   a handful of creatures;
-   5--6 core attributes;
-   5--8 skills;
-   several social intents;
-   one weapon discipline with real depth;
-   one crafting discipline;
-   a small material/tag set;
-   one calamity phenomenon;
-   one notice board;
-   one situation/knowledge UI;
-   one house or persistent player space.

The prototype should demonstrate a causal sequence similar to:

1.  An NPC possesses a valuable object.
2.  The object genuinely disappears.
3.  Different characters observe different parts of the event.
4.  A character with motive spreads a false accusation.
5.  Rumor propagates through actual relationships.
6.  The player hears about it naturally.
7.  The journal clusters people, claims, item, and location.
8.  Player capability exposes different leads.
9.  A social check fails and changes relationships.
10. That failure indirectly produces another information route.
11. The player leaves town for an unrelated material.
12. Ecology produces a strange but coherent encounter.
13. The player obtains a material with semantic traits.
14. Component crafting turns it into useful equipment.
15. The original situation progresses while the player is away.
16. Returning to town reveals changed beliefs and consequences.

Success criterion:

> **Can this tiny world produce a situation that feels authored even
> though nobody authored that exact sequence?**

If yes, the central thesis is proven.

------------------------------------------------------------------------

# 42. Development Generations

## Generation 1 --- Systemic Character Sandbox

Implement:

-   time/action model;
-   movement;
-   object interaction;
-   attributes;
-   skills;
-   checks;
-   inventory;
-   equipment;
-   materials/tags;
-   basic combat;
-   component crafting.

No sophisticated procedural narrative yet.

## Generation 2 --- Epistemic Sandbox

Implement:

-   facts;
-   events;
-   observations;
-   memories;
-   claims;
-   beliefs;
-   evidence;
-   provenance;
-   information transfer;
-   lying/distortion;
-   epistemic debugger.

## Generation 3 --- Agent Sandbox

Implement:

-   goals;
-   utility;
-   planning/action selection;
-   relationships;
-   needs/preferences;
-   Importance;
-   coarse/fine simulation;
-   WHY DID THIS NPC DO THIS tooling.

## Generation 4 --- Narrative Sandbox

Implement:

-   storylets;
-   situation recognition;
-   salience;
-   rumor surfacing;
-   dialogue semantics;
-   topic system;
-   knowledge clusters;
-   leads/approaches;
-   notice boards;
-   consequences.

## Generation 5 --- World Sandbox

Implement:

-   settlement semantics;
-   wilderness;
-   ecology;
-   migration;
-   trade/economy;
-   travel;
-   procedural sites;
-   world history;
-   calamity.

## Generation 6 --- Content Multiplication

Only after the systems prove themselves, expand:

-   skills;
-   weapons;
-   creatures;
-   crafting;
-   cultures;
-   peoples;
-   gods;
-   biomes;
-   archetypes;
-   settlements;
-   dungeons;
-   narrative microstructures.

------------------------------------------------------------------------

# 43. BQ as Research Program

Do not wait for Brilliant Questing to be "finished" before designing
this game.

Do not fork BQ into the game.

Maintain a separate standalone design repository now.

Create a living document such as:

`research/BQ_TO_STANDALONE_LESSONS.md`

For every meaningful BQ result, record:

``` text
Observation
What was attempted?
What actually happened?

Classification
[ ] Fundamental principle
[ ] Elin-specific workaround
[ ] Missing host capability
[ ] Failed hypothesis
[ ] Player-legibility issue

Standalone implication
What should a native engine expose?

Evidence
Test / save / log / player observation / implementation reference
```

BQ should validate high-risk hypotheses:

-   epistemic state creates enjoyable play;
-   situations can arise from world state;
-   autonomous actors remain understandable;
-   salience can surface interesting developments;
-   procedural places can carry meaning;
-   players can understand the resulting information architecture.

Once these work together, the standalone project can enter
implementation with much less research risk.

------------------------------------------------------------------------

# 44. Major Risks

## Combinatorial Bugs

Every new semantic primitive multiplies interactions.

Mitigation:

-   invariants;
-   property tests;
-   deterministic seeds;
-   simulation lab;
-   causal tracing;
-   staged content expansion.

## Narrative Noise

If everybody produces drama constantly, nothing matters.

Mitigation:

-   Importance;
-   salience;
-   situation conservation;
-   cooldowns;
-   novelty weighting;
-   social plausibility;
-   finite attention budgets.

## NPC Stupidity

A theoretically autonomous NPC who behaves nonsensically destroys trust.

Mitigation:

-   bounded authored goal patterns;
-   explicit knowledge prerequisites;
-   personality/culture constraints;
-   explainable utility;
-   action feasibility checks;
-   WHY tracing.

## Player Opacity

The player may fail to understand why anything happens.

Mitigation:

-   causal UI;
-   fuzzy check explanations;
-   knowledge provenance;
-   readable barks;
-   journal clustering;
-   inspectable personal stats;
-   visible environmental consequences.

## Content Explosion

Fully authoring every combination is impossible.

Mitigation:

-   semantic acts;
-   reusable storylets;
-   composable dialogue fragments;
-   tagged content;
-   authored spatial atoms;
-   generated composition;
-   fallback expressions.

## Scope Explosion

The vision can absorb almost any feature.

Mitigation:

Every feature must answer:

1.  Which existing primitives does it reuse?
2.  What new interactions does it multiply?
3.  Can NPCs use it?
4.  Can the player understand it?
5.  Does it create new decisions?
6.  Is it required for the thesis prototype?

If it is mostly an isolated minigame, defer it.

------------------------------------------------------------------------

# 45. Design Laws

These should be treated as provisional constitutional rules.

1.  **Player and NPCs share the same conceptual rules.**
2.  **Simulation fidelity may vary; causality may not be silently
    replaced.**
3.  **Characters act on knowledge, not omniscient truth.**
4.  **World truth and social truth are separate.**
5.  **Consequences require causal transmission.**
6.  **Failure changes state instead of merely denying content.**
7.  **Generated content begins with purpose/pressure, not geometry.**
8.  **Dialogue expresses authoritative state; it does not create truth
    accidentally.**
9.  **Important player statistics are legible.**
10. **Hidden information must justify being hidden.**
11. **Preparation grants opportunity rather than imposing chores.**
12. **Progression comes primarily from meaningful use.**
13. **Optimization is optional leverage, not mandatory upkeep.**
14. **Archetypes describe what a character became; they do not prescribe
    what to become.**
15. **Recipes specify constraints; materials supply properties.**
16. **Encounters are not synonymous with combat.**
17. **Weirdness must belong causally to the world.**
18. **Interesting remote events reach the player through valid
    information channels.**
19. **The journal represents knowledge and situations, not designer
    objectives.**
20. **The simulation generates material; authored systems make that
    material meaningful.**
21. **Importance changes attention and opportunity, not raw power.**
22. **Possibility density should come from recombination, not
    disconnected minigames.**
23. **Deep system knowledge is a legitimate source of player power.**
24. **The world should remain capable of surprising its designers.**
25. **A feature that cannot be debugged causally is not ready to
    scale.**

------------------------------------------------------------------------

# 46. Open Design Questions

These are intentionally unresolved.

## Combat

-   exact action/tick timing;
-   queueing vs interruption;
-   facing;
-   reactions;
-   stamina/resource model;
-   weapon roster;
-   ranged combat;
-   companion behavior configuration.

## Attributes

-   final core attribute list;
-   exact check curve;
-   growth formula;
-   mortal limits;
-   focus mechanic.

## Magic

-   formal semantic primitives;
-   spell construction;
-   discovery UI;
-   how equations become player interaction;
-   boundaries between magic and alchemy.

## Ecology

-   simulation granularity;
-   migration abstraction;
-   reproduction;
-   predator/prey modeling;
-   resource regeneration.

## Economy

-   how much price simulation is useful;
-   how trade propagates;
-   whether goods physically move at all scales.

## Dialogue

-   fragment realization format;
-   how much prose variation is required;
-   localization implications;
-   topic navigation at large knowledge scale.

## Journal

-   automatic cluster naming;
-   manual pinning;
-   contradiction visualization;
-   player-authored notes;
-   character deduction vs human deduction.

## Importance

-   exact rise/fall rules;
-   safeguards against feedback loops;
-   whether importance is global or domain-specific.

## Death

-   exact recovery mechanics;
-   time advancement;
-   rescue logic;
-   opt-in transformation signaling.

## World Generation

-   initial map scale;
-   fixed vs generated major towns;
-   history depth;
-   persistence/update strategy.

------------------------------------------------------------------------

# 47. Immediate Next Work

The project is now mature enough that further design should become
**more concrete rather than broader**.

Recommended next artifacts:

1.  `DESIGN_CONSTITUTION.md`\
    Condense Section 45 into hard rules and anti-goals.

2.  `THESIS_PROTOTYPE.md`\
    Turn Section 41 into an exact playable specification with acceptance
    tests.

3.  `SIMULATION_ONTOLOGY.md`\
    Define Actor, Item, Material, Action, Fact, Claim, Belief, Event,
    Relationship, Goal, Location, Situation, Evidence, and Importance.

4.  `EPISTEMIC_MODEL.md`\
    Formal state transitions for observation, memory, belief, claim,
    rumor, evidence, and institutional decisions.

5.  `ACTION_SYSTEM.md`\
    Define the universal action contract used by player and NPCs.

6.  `SIMULATION_LOD.md`\
    Define coarse/fine simulation equivalence and Importance.

7.  `KNOWLEDGE_UI.md`\
    Specify situation clustering, leads, approaches, character sheets,
    and topic navigation.

8.  `BQ_TO_STANDALONE_LESSONS.md`\
    Begin collecting empirical evidence from Brilliant Questing.

Do **not** start by implementing gods, procedural civilizations,
hundreds of skills, or a giant world.

First prove:

> **A small number of reusable systems can generate one memorable causal
> story that remains understandable to the player.**

Everything else can grow from that.

------------------------------------------------------------------------

# 48. Research Bibliography

External sources consulted for this draft:

-   Game Developer --- *Interview: The Making Of Dwarf Fortress*\
    https://www.gamedeveloper.com/design/interview-the-making-of-dwarf-fortress

-   Game Developer --- *Tapping into the potential of procedural
    generation in Caves of Qud*\
    https://www.gamedeveloper.com/design/tapping-into-the-potential-of-procedural-generation-in-caves-of-qud

-   Unity --- *Systems-driven design in Caves of Qud*\
    https://gw-prd.hexagon.unity.com/resources/systems-driven-design-in-caves-of-qud

-   Caves of Qud --- Press Kit / talks index\
    https://cavesofqud.com/press-kit/

-   GDC Vault --- *End-to-End Procedural Generation in Caves of Qud*\
    https://www.gdcvault.com/play/1025914/Math-for-Game-Developers-End

-   GDC Vault --- *Procedurally Generating History in Caves of Qud*\
    https://gdcvault.com/play/1024990/Procedurally-Generating-History-in-Caves

-   Wildermyth Wiki --- Event Types\
    https://wildermyth.com/wiki/Event_Types

-   Wildermyth Wiki --- Event\
    https://wildermyth.com/wiki/Event

-   Shadows of Doubt --- Steam\
    https://store.steampowered.com/app/986130/Shadows_of_Doubt/

-   Prom Week --- *Gameplay and Social Physics*\
    https://promweek.soe.ucsc.edu/2011/11/12/gameplay-and-social-physics/

-   McCoy et al. --- *Comme il Faut: A System for Authoring Playable
    Social Models*\
    https://ojs.aaai.org/index.php/AIIDE/article/view/12454

-   Versu --- About\
    https://versu.com/about/

-   Grim Dawn --- Masteries\
    https://www.grimdawn.com/guide/character/masteries/

-   Polygon --- *Monster Hunter Wilds* interview/preview\
    https://www.polygon.com/impressions/521156/monster-hunter-wilds-interview-preview

-   Polygon --- Indie immersive sim overview\
    https://www.polygon.com/gaming/460227/indie-immersive-simulation-games-genre-trend

-   TechRadar --- *Crimson Desert* review\
    https://www.techradar.com/gaming/crimson-desert-review

-   Creative Bloq --- *Crimson Desert* review\
    https://www.creativebloq.com/entertainment/gaming/crimson-desert-ps5-review-a-massive-beautiful-fantasy-simulation-where-stuff-happens

-   Godot Asset Library --- Klotho deterministic .NET simulation
    framework\
    https://store.godotengine.org/asset/xpturn/xpturn-klotho/

------------------------------------------------------------------------

# 49. Closing Thesis

The project is feasible if it refuses to equate ambition with
simultaneous implementation.

Its strongest opportunity is not that it contains more systems than
every competitor. It is that **the same systems can participate in many
kinds of play**.

A relationship affects a rumor.\
A rumor affects a goal.\
A goal moves a person.\
A person's movement changes an encounter.\
An encounter leaves evidence.\
Evidence changes a belief.\
A belief changes an institution.\
An institution changes a settlement.\
A settlement changes trade.\
Trade changes what somebody crafts.\
A crafted object acquires history.\
That history becomes evidence in another situation.

That is the desired multiplication.

If the project can make those chains **causal, inspectable, expressive,
and fun**, the resulting RPG occupies a design space that none of its
individual inspirations fully covers.

# 50. 2026-09-01 Integration Addendum

This addendum records design promoted after the original draft. Dedicated subsystem files own implementation details; this section preserves whole-game synthesis.

## 50.1 Causal Possibility Ecology

Replayability depends on worlds generating different **possibility ecologies**, not simply different arrangements of content.

```text
fundamental parameters
→ ecology / materials / metaphysics
→ history and lost/discovered knowledge
→ culture / institutions / techniques
→ infrastructure / trade
→ current resources, teachers, constraints, absences
→ available player strategies
```

The initial generator creates the starting possibility space. History continuously regenerates it.

See `PROCEDURAL_VARIANCE_CONTRACT.md`.

## 50.2 Character Crystallization

Long-lived characters should accumulate identity faster than universality. Specialization creates causal path dependence through body adaptations, teachers, equipment, habits, social identity, conceptual alignment, relationships, and opportunity cost rather than arbitrary off-class XP penalties.

Technique lineages can preserve and mutate interpretations across teachers and generations.

See `CHARACTER_TRAJECTORY_AND_REPLAYABILITY.md`.

## 50.3 Multi-Resolution Material Economy

The economy should use the same LOD doctrine as actors.

```text
E0 regional pressures
E1 settlement stocks/sectors
E2 cohorts/workshops/households
E3 specific actors/inventories
E4 embodied production/trade
```

Towns derive comparative advantage from actual surrounding resources and infrastructure. Imports require controllers, relationships, routes, transport capacity, risk, and knowledge. Delivered material cost therefore propagates into local goods.

Example: a copper/wood town without tin may make bronze only through imported tin. If the supplier is distant/hostile or the route is dangerous, bronze remains strong but locally expensive. If the local copper deposit later depletes, settlement identity and production can transform historically.

Promotion/demotion must conserve represented production/consumption and may never materialize detail that contradicts prior aggregate history.

See `ECONOMY_AND_RESOURCE_CIRCULATION.md` and `SIMULATION_LOD.md`.

## 50.4 Economic Epistemics and Discovery Diffusion

Actors know economic conditions through observations, records, claims, relationships, and inference rather than global truth. Some technical/natural truths may be unknown to civilization, creating epistemic frontiers. Discoveries can propagate into institutions, technology, and economy through valid channels.

NPCs may therefore learn player-discovered techniques/exploits. Counters arise only when actors possess the knowledge/incentive to adapt; there is no invisible global anti-meta system.

## 50.5 Historical Continuity

Missed events should transform into aftermath/history. Succession, knowledge loss, inheritance, apprenticeship, institutional continuity, and optional player retirement make the world outlive individual actors.

A retired player character remains the same simulated entity under autonomous control rather than becoming a special legacy record.

Late-game power can make the player a world constraint; later systems may become counterfactually dependent on their presence.

See `WORLD_CONTINUITY_AND_SUCCESSION.md` and `LONG_TERM_PROGRESSION_AND_ENDGAME.md`.

## 50.6 Historical Play Topology

Procedural places require both semantic causality and gameplay topology. History can create walls, tunnels, blocked routes, abandoned districts, warehouses, new roads, and other spatial changes. Physical space should become a persistent expression of economic/social/ecological history.

See `PROCEDURAL_PLACES_AND_SETTLEMENTS.md`.

# 51. Core Simulation Before Full Playable Integration

The first engineering program should be a headless deterministic world simulator, not the final Godot presentation.

Its target is to simulate and inspect towns, actors, resources, trade, knowledge, history, and LOD across normal-play and long-period timescales.

The dependency sequence is owned by `IMPLEMENTATION_ROADMAP.md`, beginning with determinism/serialization and progressing through resource geography, cohorts, production/consumption, economic LOD, trade, actors/knowledge/goals, history, SimLab, Monte Carlo, succession, PlayerProxy, and eventual recorded gameplay replay.

This reduces risk before the thesis prototype asks the simulation to produce handcrafted-feeling situations.

# 52. Validation as a First-Class Design System

The project should use deterministic fixtures, coarse/fine equivalence tests, Monte Carlo runs, and longitudinal programs as executable design memory.

Complex state must remain causally inspectable. The SimLab should answer questions such as:

- why did this actor act?
- why do they believe this?
- why is bronze expensive here?
- why did this settlement decline?
- what coarse process produced this fine state?
- what changed because this historical event occurred?

See `LONGITUDINAL_SIMULATION_TESTS.md`.

# 53. Canonical Document Navigation

The original Design Bible is now the broad synthesis. Agents should not use it as the only implementation source.

Use `PROJECT_DOCUMENT_MAP.md` to locate the canonical subsystem owner, then read only the relevant connected contracts. `AGENT_WORKFLOW.md` defines the coding-agent process.
