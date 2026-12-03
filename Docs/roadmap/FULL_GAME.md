# Brilliant World full-game roadmap

This is the milestone view of the [agentic roadmap](README.md). Task cards own execution dependencies and status. The [design constitution](../DESIGN_CONSTITUTION.md) and subsystem contracts own game rules. Each gate gets a reproducible build, its evidence, and a decision to pass, retry, or re-scope. Split coarse cards before handing implementation to an agent.

## Product target

A single-protagonist, isometric systemic RPG. You make a life in a town, follow a lead or opportunity, prepare, venture out, and return to changes you can understand. NPCs act on incomplete knowledge, goods and claims travel through the world, and characters grow into different people because of what they do and where they live. At higher capability, the problems shift from personal survival and opportunity to consequences you can leave on a place, institution, or ecology. Read the [design bible](../Standalone_Systemic_RPG_Draft_Design_Bible.md) for the full vision.

The first complete release target proposed here is one coherent start-to-end arc with ordinary life, adventure, meaningful specialization, and a lasting structural consequence. Exact platforms, region and content counts, campaign length, and supported endgame branches get approved at **BWc-0050**. A full mythic progression system and playable same-world succession remain on the full-vision track; the release brief decides which tested parts belong in the first release.

## Major milestones

| Milestone | Entry and work | Exit evidence |
| --- | --- | --- |
| **1. Deterministic kernel** · BWa-0050 | Stable identities, deterministic action time and RNG, causal events, snapshots and replay. | Fresh and restored runs continue to the same authoritative state and event sequence. An earlier fixture replay still works. |
| **2. Headless living region** · BWa-0260 · Gate S-A | Kernel plus the three-town economy, bounded NPC choices, resolution transitions, ecology, history and diagnostic work. | Disrupt a real import route and reproduce the downstream shortage and recovery or deterioration. Explain the result from SimLab, including long-run checks. |
| **3. Playable thesis** · BWa-0410 · Gate A | Headless foundation and a small embodied town, ruin and wilderness loop. NPC actions generate a case, then the player follows evidence and can leave town before it resolves. | Fresh desktop players can explain what happened, which evidence they had, what their choice changed and what happened while away. Capture multiple valid resolutions and rule out privileged knowledge. |
| **4. Depth and replayability** · BWc-0030 + BWc-0040 · Gates B/C | Add a second meaningful opportunity landscape and let character identity emerge through skills, commitments, relationships and world access. Test long-run economic, ecological and historical stability. | Same-world strategies diverge, different seeds support different possibilities, and multi-generation tests preserve identities, consequences and material accounting. Freeze thresholds and seeds before gate runs. |
| **5. Release scope and production proof** · BWc-0050 + BWc-0060 | Set the release boundary. Prove one whole content batch and an installable Godot build on the candidate target before committing to volume. | A reviewed release brief sets the endpoint, content caps, targets and support policy. A representative batch goes from authored data through validation to player-facing results with recorded cost and rework. |
| **6. Campaign alpha** · BWd-0060 | Integrate character creation, onboarding, home, travel, learning, failure/recovery, and a bounded structural finale. | Fresh players can complete an uninterrupted start-to-finale arc with at least two distinct approaches. Their character continues after an ordinary setback and after restart. |
| **7. Content-complete beta** · BWd-0080 | Complete approved content and interface, final visual/audio treatment for the committed scope, and hardening across real play and headless seeds. | The release inventory is accounted for. There are no open release-blocking progression, save, information privacy or accessibility defects. Balance and performance pass the reviewed targets. |
| **8. Release candidate** · BWd-0100 | Qualify the pinned package on each approved target. Rehearse upgrading and recovery. | The exact build passes clean install, save, restart, completion and supported save upgrade without developer tools. |
| **9. Launch and patch readiness** · BWd-0110 / BWd-0120 | Release the qualified artifact with approval, then operate the save and patch policy. | Artifact hashes, install/support instructions and rollback are verified. A patch rehearsal exercises an existing save under the declared compatibility policy. |

**Current position:** The bounded deterministic kernel passed Milestone 1. Milestone 2 now includes seeded regional genesis and worker cohorts consuming finite reserves. The early playable probe now generates its opening through NPC actions. **BWa-0120** adds production and demand. **BWb-0020** is the visible player check. [Development state](../DEVELOPMENT_STATE.md)

## Scope by production area

| Area | Full-game responsibility | First release fence |
| --- | --- | --- |
| World and places | Geography and resource access drive towns, wilderness, dungeons, travel and history. Authored pieces realize function and play topology. Visited places persist. | Regions and site families sized by meaningful choices and authoring cost. Expand only when a new place supports a new play outcome. |
| NPCs, society and consequences | Work, allegiance, claims, authority and choices operate offscreen at appropriate resolution. Consequences reach the player through plausible carriers. | Bounded roles and pressure families. Prove missed events become changed circumstances. Scope richer companion doctrine explicitly. |
| Embodied play and ordinary life | Shared movement, interaction, tactical encounters, noncombat alternatives, rest and preparation. Home and town give room to recover, experiment and build relationships. | One readable control and time model. Content and complexity budgets for combat, home, recovery and companion options follow alpha proof. |
| Character and content | Use-driven growth, identity, material substitutions, teachable techniques, original encounters and authored expression. | Expand validated content patterns. Inventory by what each item, recipe, creature, situation or location does to play. No quotas before the first batch establishes cost. |
| Interface and presentation | Legible action timing, knowledge, inventory, crafting, map, slot recovery and accessible input. Original art, audio and writing communicate state. | A tested onboarding and UI flow. Platform, localization and accessibility support levels set in the release brief. |
| Data and quality | Stable IDs, bounded resolution, save compatibility, validated content, migration, crashes and playable packaging. | Measure representative saves and long-run worlds on approved hardware. Quality, storage and performance gates use approved budgets. |
| Endgame and continuity | A player can reshape structures and leave a causal legacy. Mythic powers and continuing-world handoffs extend the same rules. | An earned structural outcome anchors the proposed first release. Deeper power systems and player succession have independent proofs at **BWc-0080** and **BWc-0090**. |

## Evidence and release decisions

- For scope sign-off, name the supported journey and end state; region, scenario and system caps; platform/hardware and controls; accessibility and localization support; save compatibility, recovery and data budgets; and conditions for carrying or deferring mythic, companion, and succession features. Record the alternatives and decision in Git.
- Before playtest or scale gates, commit the build/seed set, target and pass criteria. Exercise clean runs, player absence, return after time away, failure/recovery, and different approaches. Save output, commands and observed player confusion with the task card. A diagnostic anomaly stays open until understood or assigned an explicit release disposition.
- The first public build needs a documented candidate, full build verification on its supported targets and user authorization for actual publication. Post-release patches use the same signed-off save compatibility and rollback criteria. When scope approval includes either full-vision branch, add its implementation and proof dependencies to feature completion (**BWd-0075**).

## Source contracts

[Thesis prototype](../THESIS_PROTOTYPE.md) and [headless milestones](../IMPLEMENTATION_ROADMAP.md) define the first proofs. [Character trajectory](../CHARACTER_TRAJECTORY_AND_REPLAYABILITY.md) and [longitudinal simulation](../LONGITUDINAL_SIMULATION_TESTS.md) define divergence and long-run gates. [World realization](../WORLD_REALIZATION.md), [gameplay foundation](../GAMEPLAY_FOUNDATION.md), [content and crafting](../CONTENT_AND_CRAFTING.md), and [persistence and data](../PERSISTENCE_AND_DATA.md) define implementation boundaries. [Endgame](../LONG_TERM_PROGRESSION_AND_ENDGAME.md) and [world continuity](../WORLD_CONTINUITY_AND_SUCCESSION.md) define later progression and handoff.
