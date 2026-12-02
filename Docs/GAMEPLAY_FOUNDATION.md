# Gameplay, NPC relevance and interface

**Status:** First playable integration contract. [Actions](ACTION_SYSTEM.md), [time](COMBAT_AND_TIME_MODEL.md), [knowledge](EPISTEMIC_MODEL.md), [resolution](SIMULATION_LOD.md) and [UI](KNOWLEDGE_UI.md) own their detailed rules.

## Player actions

The first embodied loop is: enter a town, notice an opportunity, choose a lead or destination, prepare equipment, travel, resolve a problem, and return to a changed town. Use the same actions while in an encounter. Player intent flows from Godot into Core as an actor ID, verb, target IDs and parameters. Core returns an accepted action or a player-safe rejection, resolved effects and a refreshed view. An invalid intent consumes no time. A valid failed attempt can consume time and has a legible consequence.

| Player move | First playable proof |
| --- | --- |
| Move, observe, wait, open, take and give | Reach, ownership and affordances constrain intents. The scene and inventory reflect only committed changes. |
| Ask, disclose, verify, persuade | One source offers a claim; one is firsthand; independent evidence can revise a belief. The journal records the difference. |
| Equip, gather, craft | A gathered or traded component fits a recipe and changes an item property you can observe in use. |
| Threaten, retreat, fight | One contested space supports leaving, one social solution, or one weapon discipline. All share the movement and action-time model. |

Exact buffering, input pacing, simultaneous ordering and interruption are decided by **BWb-0010**. Show when time will pass and what the player can reasonably foresee.

## NPC decisions and relevance

Prototype NPCs have a role, location, relationships, goal candidates, actor-local knowledge, and a due time. At a due decision, find feasible shared actions and choose one by suitability and a stable tie rule. Trace the goal, knowledge basis, candidate actions, choice and result. Start with a worker, a claimant and an authority figure. Aggregate ordinary stock/work where appropriate. Promote actors when their immediate interactions, unresolved commitments or plausible player contact need more detail. Preserve assets, identity, elapsed time and recorded history across resolution changes. Importance changes attention and simulation detail.

Make NPC outcomes playable through a plausible contact point: someone arrives late, changes an offer, talks about an event, loses access or posts a notice. Attach visible consequences to a real place, resource, obligation or relationship. Test the same seed with the player absent and with the player intervening. An NPC uses their knowledge and action rules in both runs.

## Screen contract

- **World and context:** isometric scene, focus/cursor, reachable actions, qualitative forecast and legible feedback on the last action. Mouse and keyboard both reach actionable choices. Godot provides presentation and input mapping.
- **Character and items:** gear, inventory, condition and crafting input slots that show compatible ingredients and expected properties. Revalidate when the player submits.
- **Journal and notices:** people, claims, sources, evidence and known leads. Contradictions remain visible. Separate private knowledge from debug trails.
- **World slots:** create, load and recover a world by metadata. Report a failed load and keep the running world active.

Core publishes actor-filtered views and redacted diagnostics for those surfaces. Avoid binding Godot nodes to mutable simulation objects. **BWb-0080**, **BWb-0090** and **BWb-0110** cover the first proofs.
