# Persistence and simulation data

**Status:** Implementation contract for the prototype. Core owns authoritative schema and migration semantics. Client/platform code owns the storage path and file operations. [Ontology](SIMULATION_ONTOLOGY.md) owns entity meaning and [resolution](SIMULATION_LOD.md) owns simulation fidelity.

| Data | Source of authority | Persistence |
| --- | --- | --- |
| Definitions | Versioned content catalog keyed by stable definition IDs | Referenced by stable ID and catalog revision. Saves carry mutable particulars and meaningful derived state. |
| World state | C# Core aggregates with world-scoped references | Snapshot of entities, locations, owner/holder, ledgers, actor knowledge, institutions, clock, random positions, allocator counters and scheduled work. |
| Generated space | Core place realization | Realized topology and authoritative edits. Materials, textures and scene objects are presentation cache. |
| Evidence, history and inputs | Typed Core records | Preserve referenced events and causal anchors. Record authoritative inputs for replay and keep replay data separate from the slot needed to continue play. |
| Queries, projections and caches | Derived from loaded authoritative state | Rebuild spatial/owner indexes, UI views and caches on load. Keep UI preferences separate from simulation. |

## Slot format and loading

Start with a bounded, readable JSON slot so agents can inspect it and produce deterministic fixtures. Envelope fields are schema version, world ID, seed, generator and content revisions, simulation time and the snapshot payload. A schema migration reads a prior version into current state and preserves identities. Preserve the existing version-one *Missing Seal* replay as a compatibility fixture. A new campaign explicitly allocates its world namespace at creation. The fixture derives its namespace from its seed for reproducibility.

Take a consistent snapshot at a committed action boundary. Serialize to a temporary file beside the last good slot and flush the file. Once validated, replace the active file using platform-appropriate same-filesystem replacement and preserve a known-good backup. The prototype permits one writer per slot. Reject damaged, newer unsupported or incompatible data before swapping it into the live game. Keep temporary files out of slot enumeration and test restart with a failed/interrupted write. Back up before migrating player slots.

On load, read into staging, check schema, compatibility and reference/conservation invariants, rebuild indexes, then make the staged world active. Missing critical definitions fail with a specific error. Keep current state if loading fails. Log missing optional cosmetic assets and use a fallback.

## Bounded work and growth

- **Active locations:** Use spatial and actor/owner indexes. Only areas required for direct play get full spatial simulation. Represent distant work and travel as scheduled jobs or aggregate stock and cohorts. Apply deterministic tie ordering.
- **Data changes:** Maintain a due-job queue and dirty records/regions. Publish views on relevant changes or requested queries. Background rendering and I/O cannot mutate authority. Bound queue processing per presentation frame without changing deterministic simulation order.
- **History:** Retain active evidence, references and historical anchors. Summarize eligible closed history according to the history policy and measure log growth. Never evict a referenced event to meet a file size target.
- **Scaling:** SimLab measures action latency, advance time, resident entities/memory, snapshot size and load time at the three-town and thesis-scale fixtures. Record hardware, seed and operation counts before making a performance promise. Start with indexed in-memory state and snapshots. Revisit binary/chunked payloads or an embedded database when a reproducible workload exceeds the accepted budget.

**BWa-0050** proves snapshot and replay. **BWb-0120** proves slot failure recovery. **BWb-0130** establishes scale baselines. **BWb-0140** proves generated-place continuity.
