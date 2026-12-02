# Brilliant World

**The Missing Seal** is the first playable fixture. A ferry worker is accused of stealing a seal. Follow the rumor, check the evidence, and decide whether to intervene. Time passes as you act.

## Play

On Windows, double-click `Play.cmd` with the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) installed. The cross-platform command is:

```sh
dotnet run --project tools/BrilliantWorld.SimLab -- 42
```

To save and resume a terminal investigation, pass a slot path in an existing directory:

```sh
dotnet run --project tools/BrilliantWorld.SimLab -- 42 --slot case.json
```

Enter `s` to save. Relaunch with the same slot to continue. If the backup was recovered, enter `s <new-path>` to save the recovered case separately.

## Godot client

Use [Godot 4.7.2 .NET](https://godotengine.org/download/archive/4.7.2-stable/) and the .NET 10 SDK. Open `src/BrilliantWorld.Godot/project.godot` and press F5. The engine-independent simulation is shared with the terminal.

From repo root, with the **.NET** Godot binary on PATH as `godot`:

```sh
dotnet build src/BrilliantWorld.Godot
godot --headless --path src/BrilliantWorld.Godot -- --smoke
```

The smoke check must print `Godot playtest passed.` and exit successfully.

## Develop

Run `dotnet run --project tests/BrilliantWorld.Specs --configuration Release` before committing. Start at [AGENTS.md](AGENTS.md) and the [current milestone](Docs/DEVELOPMENT_STATE.md). [Design map](Docs/PROJECT_DOCUMENT_MAP.md).
