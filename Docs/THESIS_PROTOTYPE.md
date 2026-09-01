# Thesis Prototype

## Objective

## Document Role and Connections

**Status:** Canonical unless marked provisional.  
**Role:** Smallest playable integrated proof of the game thesis after the headless simulation foundation exists.

**Owns:** prototype scope; required false-accusation scenario; acceptance/kill criteria.

**Depends on:** `ACTION_SYSTEM.md`, `EPISTEMIC_MODEL.md`, `SIMULATION_LOD.md`, `KNOWLEDGE_UI.md`, `COMBAT_AND_TIME_MODEL.md`, `IMPLEMENTATION_ROADMAP.md`.

**Feeds:** Gate A validation and later content multiplication.

**Navigation rule:** This file owns the subjects above. Other documents may summarize them, but implementation details should link back here rather than fork a second definition. See `PROJECT_DOCUMENT_MAP.md` for the full dependency graph.


Build the smallest playable slice capable of answering one question:

> **Can a tiny world produce a memorable, understandable situation that
> feels handcrafted even though nobody authored that exact sequence of
> events?**

This prototype is not an MVP for the final game. It is an architectural
proof.

## World Scope

-   One small town.
-   One connected wilderness region.
-   One small dungeon/site.
-   Approximately 20--30 persistent named actors.
-   A small pool of coarse background actors if needed to test
    simulation LOD.
-   3--5 creature types.
-   One persistent player home or room.
-   One notice board / public information surface.
-   One localized calamity or unusual ecological pressure.

## Mechanical Scope

### Character

-   5--6 core attributes.
-   5--8 skills.
-   Use-driven skill/attribute growth.
-   One simple Focus mechanism.
-   Calculated Level.
-   Fame.
-   Basic traits/preferences.

### Actions

At minimum: - Move - Observe - Talk - Ask - Tell - Verify - Persuade -
Deceive - Threaten - Attack - Defend - Take - Give - Open - Break -
Carry - Use - Craft - Travel - Wait

NPCs and player use the same authoritative action contracts wherever
practical.

### Items and Crafting

-   Roughly 12--20 semantically meaningful item/material definitions.
-   Tags and properties.
-   One crafting discipline.
-   One component-built weapon recipe.
-   At least three valid BladeMaterial substitutions with visibly
    inherited properties.

### Combat

-   One deep weapon discipline.
-   One ranged or alternate threat source.
-   Continuous local-world timing.
-   No battle transition.
-   Environmental object interaction.
-   Perception or another attribute reveals additional combat
    information.

### Epistemics

-   Events.
-   Observations.
-   Memories.
-   Claims.
-   Beliefs.
-   Evidence.
-   Provenance.
-   Confidence.
-   Information transfer.
-   At least one deliberate lie or distorted retelling.

### Relationships / Agents

-   Affinity or relationship dimensions sufficient to support
    friendship, dislike, trust, and rivalry.
-   Preferences.
-   Simple goals.
-   Goal selection from known facts.
-   Mutable Importance.
-   At least two simulation resolutions.

### Narrative

-   Situation recognizer.
-   Small storylet library.
-   Salience.
-   Situation/knowledge cluster UI.
-   Contextual dialogue.
-   Topic dialogue.
-   Five-tier check forecast.
-   Natural information surfacing through dialogue/barks/board.

## Required Demonstration Scenario

The prototype must be capable of producing the following causal shape
without scripting the exact final sequence.

### Phase A --- Ground Truth

1.  An NPC owns a valuable object.
2.  The object genuinely changes possession or disappears through an
    action.
3.  The event creates only observations justified by
    location/perception.

### Phase B --- Social Distortion

4.  Different actors hold different partial knowledge.
5.  An actor with motive creates or propagates a false accusation.
6.  The false claim travels through real relationships/information
    channels.
7.  At least one actor changes belief without learning the hidden ground
    truth.

### Phase C --- Player Contact

8.  The player learns about the matter through a valid carrier: bark,
    conversation, notice, traveler, etc.
9.  The journal creates a situation cluster linking known people,
    object, place, claims, and evidence.
10. Player capabilities expose at least two different leads/approaches.

### Phase D --- Generative Failure

11. The player attempts a social/investigative check.
12. The forecast is qualitative and causally explained.
13. Failure changes state rather than returning "nothing."
14. That changed state creates a later indirect information opportunity
    or relationship consequence.

### Phase E --- Independent Adventure

15. The player leaves town for an unrelated material or goal.
16. Wilderness ecology produces a coherent encounter.
17. Perception/knowledge changes available information or options.
18. The player acquires a semantically tagged material.
19. Component crafting accepts it as a valid substitute and carries at
    least one material property into the result.

### Phase F --- Persistence

20. The original social situation continues while the player is away.
21. Returning reveals changed beliefs, positions, relationships, or
    institutional response.
22. The player can pursue multiple possible resolutions; no single
    canonical quest ending is required.

## Acceptance Criteria

### Causality

-   No actor reacts to information they could not possess.
-   Every belief has an inspectable provenance chain.
-   Every major state change identifies the action/event that caused it.

### Shared Rules

-   NPC acquisition, conversation, movement, and item interaction use
    the same conceptual action model as the player.
-   NPC progression is not granted by Importance directly.

### Legibility

A tester can answer: - What does my character know? - Who told me? -
What appears uncertain? - Why is this check Harsh/Favorable/etc.? - What
changed after my action? - What could I plausibly investigate next?

### Emergence

Run the prototype from multiple seeds or starting relationship
configurations. The accusation scenario must vary meaningfully in: -
accuser; - accused; - information path; - witness availability; - player
leads; - social consequences; - eventual resolution.

### Simulation LOD

A low-resolution actor promoted to higher Importance must retain a
coherent history and state rather than being regenerated as a different
person.

### Performance

The headless simulation must be able to run substantially faster than
real time and execute repeated scenario batches for testing.

## Explicitly Out of Scope

-   Full conceptual pantheon.
-   Large procedural cities.
-   Realistic global economy.
-   Many weapon families.
-   Hundreds of recipes.
-   Large party management.
-   Complete endgame transcendence.
-   Arbitrary text-generation dialogue.
-   Full weather/climate simulation.
-   Complex politics.
-   Production-quality art pipeline.

## Prototype Kill Conditions

Stop and redesign if: - epistemic state cannot be made legible; - NPC
decisions repeatedly require hidden exceptions to appear sane; - coarse
simulation cannot preserve causal equivalence; - storylet matching
creates mostly noise; - the same scenario becomes obviously templated
after a handful of runs; - shared player/NPC actions make basic
interaction unmanageably complex; - generated outcomes cannot be
causally reproduced.

## Success Condition

The thesis is proven when a tester can recount a causal story about
specific simulated people, explain at least some of why it happened,
describe a choice they made that changed it, and report a discovery or
solution the designers did not explicitly script.

## Precondition: Headless Simulation Foundation

The playable thesis prototype should not be the first executable milestone. Before integrating the false-accusation vertical slice, build enough of `IMPLEMENTATION_ROADMAP.md` to prove deterministic world state, stable identity, actions/events, LOD, causal inspection, and the minimum actor/world simulation required by the scenario.

The headless simulation MVP is a **technical evidence gate**, not a replacement for this prototype. This prototype remains the first integrated test of whether simulation + authored interpretation feels like a handcrafted RPG situation.
