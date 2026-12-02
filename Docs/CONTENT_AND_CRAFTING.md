# Items, materials and recipes

**Status:** Implementation contract for the first catalog and recipe. [Ontology](SIMULATION_ONTOLOGY.md) owns item identity. [Economy](ECONOMY_AND_RESOURCE_CIRCULATION.md) owns material flow and quantities. [Actions](ACTION_SYSTEM.md) owns commitment, timing and execution.

| Record | Owns |
| --- | --- |
| Material definition | Stable namespaced ID, allowed semantic tags and typed properties such as hardness and weight. Units and deterministic property rules are part of the catalog schema. |
| Item definition | Stable ID, affordances, accepted materials and component roles, default properties and presentation keys. |
| Item instance | World-scoped identity, definition ID, material/component composition, condition, custody, location and provenance. Distinct swords or pieces of evidence keep their identities. |
| Commodity stock | Fungible quantity at a place or holder with stock provenance, such as ore or charcoal. Creation of a unique object from stock consumes declared quantities. |
| Recipe definition | Stable recipe ID, required tool/workstation, skill/capability threshold, named input slots, quantity/tag/property requirements, time/cost and output specification. |

Start with versioned authored JSON. Validate IDs, references, finite/ranged properties and impossible input quantities at catalog load. An exported Godot resource can refer to a definition; it cannot define authoritative compatibility. Maintain legacy IDs or explicit migrations when released content changes.

## First recipe

A blade and grip assemble into a basic blade weapon. The blade slot accepts compatible edged components under a shared tag/property rule. Exact thresholds are a tuning decision. Use three candidate blade materials with distinguishable durability or handling. Show why an ingredient fits, which properties carry forward, and any tool requirements.

Crafting is a shared action. Resolve a workstation and concrete inputs, verify access and skill, reserve the selected units/components for timed work, and revalidate at commitment. Successful resolution consumes or embeds the exact inputs, creates the output once and records lineage. Failure, interruption and cancellation apply only declared costs or released reservations. Retrying after completion cannot spend the same inputs twice. Preview derives from the same eligibility rules and may reveal uncertainty the acting character can infer. NPC crafting uses the same authoritative definitions and rules at equivalent resolution.

**BWb-0100** establishes the catalog and validation. **BWa-0330** demonstrates three substitutions, conservation and a consequential property in play. Prove an interrupted/rejected action leaves quantities consistent and a crafted item retains identity, materials and provenance after reload.
