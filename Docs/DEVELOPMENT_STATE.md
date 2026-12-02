# Development state

## First playable fixture

The Missing Seal is an early test of phases A–C and a simplified resolution from [the thesis prototype](THESIS_PROTOTYPE.md). The town can bar Daro while the player investigates, and documentary evidence can change the warden's belief. The fixture starts with an explicit transfer, observation, trace, accusation and initial belief. Three seeded starting configurations swap the witness or carrier. The investigation path itself is fixed and remains a fixture.

The fixture now has versioned snapshots alongside its original input replay. SimLab supports explicit disk slots and last-good recovery. Run with `--slot case.json` and enter `s` to save. The Core also has a separate small regional model for shared actor actions, truthful or false local claims, routes, settlement stock, and extraction. Its automated proofs exercise the simulation directly. The Godot case still opens with the original fixture.

Local verification covers three starting configurations across 12 seeds, deterministic replay continuation, evidence privacy, rejected actions, both terminal outcomes, and the Windows launcher. [GitHub Actions run 46953705564](https://github.com/ImperfectRain/brilliant-world-prototype/actions/runs/46953705564) passed core checks and built and exercised the graphical client under Godot 4.7.2 .NET headless. A visible desktop playtest remains pending.

## Carry work between sessions

Use the [agentic roadmap](roadmap/README.md) for task status, dependencies and acceptance evidence. The [full-game roadmap](roadmap/FULL_GAME.md) defines the proposed release boundary and milestone gates. Use this handoff for the next practical step. Put stable cross-system decisions in `Docs/decisions/` and find detailed ownership through the [project document map](PROJECT_DOCUMENT_MAP.md).

- **BWa-0020** is complete. The fixture uses world-scoped actor, place, item and event IDs. Version-one replay remains readable.
- **BWa-0030** through **BWa-0100** are verified through the Release specs, including deterministic clock/RNG, typed events, snapshots, shared actions, regional routing, and extraction. Actor-specific knowledge (**BWa-0160**), timing, the content catalog and recoverable SimLab slots also passed. See the individual roadmap cards for evidence and limits.
- Next playable proof: **BWb-0040**, use actual NPC action and knowledge differences to generate the investigation opening. The core economic dependency is **BWa-0110**, bounded worker cohorts drawing on real deposits and stock.
- Implementation contracts for generated places, player and NPC actions, UI, saves, and crafting are linked from the roadmap. The associated foundation cards define the first fixtures and their blockers.
- **BWb-0020** can run independently. Ask what the player knew firsthand, who passed on the accusation, and which decision changed the result.
