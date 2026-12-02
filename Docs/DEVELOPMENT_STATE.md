# Development state

## First playable fixture

The Missing Seal is an early test of phases A–C and a simplified resolution from [the thesis prototype](THESIS_PROTOTYPE.md). The town can bar Daro while the player investigates, and documentary evidence can change the warden's belief. The fixture starts with an explicit transfer, observation, trace, accusation and initial belief. Three seeded starting configurations swap the witness or carrier. The investigation path itself is fixed and remains a fixture.

The initial implementation provides a narrow action API, integer action time, sequential event IDs, cause links, a player projection, and a versioned replay envelope. The replay reconstructs state rather than storing a production snapshot. The schema is a prototype, and the game currently plays in memory. Review regression checks in `tests/BrilliantWorld.Specs`.

Local verification covers three starting configurations across 12 seeds, deterministic replay continuation, evidence privacy, rejected actions, both terminal outcomes, and the Windows launcher. [GitHub Actions run 46953705564](https://github.com/ImperfectRain/brilliant-world-prototype/actions/runs/46953705564) passed core checks and built and exercised the graphical client under Godot 4.7.2 .NET headless. A visible desktop playtest remains pending.

## Bottom-up delivery

| Order | Deliverable | Exit evidence |
| --- | --- | --- |
| Fixture | Player can learn the rumor, verify a lead, change a consequence, or let time run out. | Headless action/replay tests and the playable clients. |
| S00 | Stable world/entity identities, explicit random streams, clock, event envelope, production snapshot and replay. | Restore and continue equal independent runs; save fixture migration and first-divergence diagnostics. |
| S01–S03 | Minimal actor/place/item/stock state, movement and reachable actions. | Same action contracts for player and NPC examples; no remote observation, invalid transfer or resource creation. |
| Epistemic increment | Turn the starting transfer and accusation into actor actions; propagate a claim through relationships and add an independent path to evidence. Follow the dependency gates in the roadmap. | Seed and input traces show two genuine evidence paths and multiple information routes; action failure and inaction create understandable consequences. |
| Thesis gate | Integrate the remaining world, LOD, time, and player-facing requirements from the canonical roadmap and thesis. | A playtester can reconstruct the situation and describe how a choice mattered. Required scale, save, and causality checks pass. |

The fixture is a probe alongside S00. It earns no credits against the later roadmap or playtesting gates. Extend the authoritative core in roadmap order and replace fixture shortcuts only when the upstream contracts can support the change.

## Carry work between sessions

Use this file for current status. Put stable cross-system decisions in `Docs/decisions/` and find detailed ownership through the [project document map](PROJECT_DOCUMENT_MAP.md). A milestone update gives the commit or checked tree, the checks actually run, any open failure, and the next bounded dependency. Keep regression fixtures alongside the code that owns the invariant.

- Next implementation task: complete S00, starting with stable entity identities and an explicit event envelope and proving snapshot plus replay continuation. Keep the playable fixture usable while extracting those primitives.
- Planned playtest prompt: after one run, ask what the player knew firsthand, who passed on the accusation, and which decision changed the result.
