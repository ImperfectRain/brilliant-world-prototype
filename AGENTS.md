# Brilliant World

Standalone systemic RPG. Build toward a player being able to explain what happened, what their character knows, and how their choice changed it. Brilliant Questing for Elin is a research lab. Bring over documented lessons and proof cases with attribution. The standalone contracts own implementation decisions.

## Start a task

1. Check Git status and recent commits. Read [current state](Docs/DEVELOPMENT_STATE.md) and the [agentic roadmap](Docs/roadmap/README.md). Run `python tools/roadmap.py ready` and `python tools/roadmap.py show <ID>` to choose a task and check its prerequisites and acceptance.
2. Locate the affected subsystem in [the document map](Docs/PROJECT_DOCUMENT_MAP.md). Read its owning contract and relevant [constitutional laws](Docs/DESIGN_CONSTITUTION.md). Read the sections of [agent workflow](Docs/AGENT_WORKFLOW.md) relevant to the change. Use the design bible and archived transcript for rationale when needed.
3. Identify the owner of each state change, the smallest player-visible result or simulation invariant, and the command/seed that will prove it. Start at the repository root and read any nearer AGENTS.md before editing its directory. Preserve other contributors' work. Use an isolated branch or worktree for parallel tasks and avoid concurrent edits to the same contract.

## Code boundaries

- `src/BrilliantWorld.Core` owns simulation, clock, identities, action effects, causal events and character knowledge. Keep it independent of Godot, UI, and platform services. Player and NPC rules converge through shared action resolution as each action family matures.
- `src/BrilliantWorld.Godot` and `tools/BrilliantWorld.SimLab` consume Core. Player surfaces read the player projection. SimLab and tests may inspect authoritative events for diagnostics.
- Separate truth, observation, claims, and belief. Knowledge must have an actor-specific acquisition path. Causal references point to existing events. Rejected inputs leave time and state unchanged.
- Keep seeded execution reproducible. Keep engine frames and wall clock outside authoritative decisions. Version persisted data and keep compatible readers or migrations when a released format changes.
- Change shared contracts through their owner. A change in causal truth, time, identity, save format, simulation resolution, or project dependencies needs a decision record and a proving regression check. Keep machine-enforceable rules in tests and CI.

## Run and finish

- Headless checks: `dotnet run --project tests/BrilliantWorld.Specs --configuration Release`.
- Terminal playtest: `dotnet run --project tools/BrilliantWorld.SimLab -- 42`.
- Godot verification: follow [README](README.md) for the pinned .NET editor and runtime smoke test.
- Run affected checks and record acceptance evidence in the roadmap card before marking it done. Run `python tools/roadmap.py check` for roadmap edits. Keep the next practical step in the current-state document and accepted architectural decisions in version control.
- Keep reports to Elijah short: what is playable, what was verified, and the next meaningful milestone. Keep implementation depth and reproducible evidence in the repo.
