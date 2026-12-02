# 0002 World-scoped identities

**Status:** Accepted for the simulation kernel and applied in the Missing Seal fixture.

Every persistent campaign has a world namespace assigned at creation. Entity IDs pair that namespace with a positive local ordinal. Event IDs pair it with a positive sequence in a separate typed domain. Distinct kinds of entity share the entity namespace. Display names, coordinates, array positions and content IDs can change independently of instance identity.

The Missing Seal version-one replay stores seed and inputs. It derives a deterministic fixture world namespace from the full seed, uses fixed entity slots independent of the cast variant and allocates event sequences in action order. Reopening that fixture under the same seed reconstructs the same logical world. Two newly created campaigns can use the same generation seed and still receive separate namespaces. The production save implementation must persist its assigned namespace and allocator counters, including the next event sequence after eligible history is compacted.

Fixture events now carry actor identity and explicit item/place references where relevant. The player-facing view stays filtered and the existing replay envelope stays readable. An object identifier does not by itself grant knowledge of that object. The general event envelope, authored catalog and world entity store belong to their own upcoming milestones.

## Proof

`dotnet run --project tests/BrilliantWorld.Specs --configuration Release` reruns the same inputs across independent construction and replay. It also checks distinct namespaces for different fixture seeds, resolvable actor/item/place references, valid causal ordering and old replay compatibility.
