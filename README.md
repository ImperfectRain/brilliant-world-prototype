# Brilliant World

**The Missing Seal** is the first playable fixture. A ferry worker is accused of stealing a seal. Follow the rumor, check the evidence, and decide whether to intervene. Time passes as you act.

## Play

On Windows, double-click `Play.cmd` with the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) installed. The cross-platform command is:

```sh
dotnet run --project tools/BrilliantWorld.SimLab -- 42
```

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
