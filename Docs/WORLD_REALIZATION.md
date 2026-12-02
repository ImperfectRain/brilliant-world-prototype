# World, settlements and adventure sites

**Status:** Implementation contract for the first generated region. [Procedural places](PROCEDURAL_PLACES_AND_SETTLEMENTS.md) owns spatial design principles. Its Elin integration sections are research references. Core owns location identity, topology and state. Godot projects it into tiles and collision visuals.

| Pass | Input | Output |
| --- | --- | --- |
| Regional genesis | Seed, generator revision, content catalog, authored region parameters | Region graph with an ordinal for each node, routes, terrain costs, resource deposits, settlement locations and sites. |
| Place plan | Geography, access, institution/owner, purpose, current pressure | Persistent place ID, functional roles, relevant occupants or cohorts, and a graph of entrances, destinations, obstacles and alternatives. |
| Realization | Place graph, authored modular pieces, allowed boundaries and candidate budget | Tile/layer data, affordance markers, paths and links with stable local identities. Core validates before publishing any result. |
| Development | Prior realized place plus explicit simulation events | Local changes to ownership, occupancy, objects and paths. Store meaningful realized state and edits across save/load. |

Use named random streams keyed by subsystem and persistent scope. Generate in a bounded attempt budget, reject invalid candidates, score by playability, and break ties deterministically. If the budget expires, return a clear generation failure or the same validated fallback. Godot can stream and unload scenery. Scene unload has no effect on NPC work, travel or reported events.

## First fixtures

- **Region:** A three-town supply graph with differing deposits and viable trade routes. A blocked road changes reachability and the source of downstream shortages. Reordering generation work does not change semantic IDs. **BWb-0050**.
- **Town:** Found one hamlet around a resource or service. Generate an arrival, a public meeting/notice point, a workplace, a residence and usable routes. Bind occupants and activity to actual roles. Give the player a reason to return. **BWb-0060**.
- **Dungeon/site:** Use an authored ruin grammar with an entrance, two traversable approaches to a goal, one optional room and a viable way out. Make at least two routes meaningfully different, such as getting access from an occupant versus uncovering a bypass. Reachability accounts for reachable prerequisites such as keys and traversable terrain. **BWb-0070**.
- **Persistence:** Materialize the town or ruin once. Change a door, occupant, container or placement through actions. Reload without regenerating or duplicating the room, inventory or occupant. **BWb-0140**.

Canonical geometry and affordance state can be compactly encoded. A baseline seed alone cannot recover a visited place after a generator or content update. Save the canonical realized plan or pin and retain the exact baseline and all authoritative edits. The first implementation saves the realized plan.
