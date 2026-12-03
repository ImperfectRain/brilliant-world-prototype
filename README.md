# Brilliant World

**The Missing Seal** is the first playable fixture. NPC actions and what witnesses tell each other determine whether a ferry worker is accused. Follow the rumor, check the evidence, and decide whether to intervene. Time passes as you act.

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

Seed `44` shows what happens when the witness speaks up before the accusation. To run the independent three-town supply scenario:

```sh
dotnet run --project tools/BrilliantWorld.SimLab -- --region 42
```

For the smithy and shipment proof, compare the baseline and matched shortages:

```sh
dotnet run --project tools/BrilliantWorld.SimLab -- --production 42
dotnet run --project tools/BrilliantWorld.SimLab -- --production 42 missing-fuel
dotnet run --project tools/BrilliantWorld.SimLab -- --production 42 tin-shipment
dotnet run --project tools/BrilliantWorld.SimLab -- --production 42 closed-tin-route
```

Use `missing-tin` to leave tin at its worksite. The closed-route run retains the dispatched tin in transit.

### Manage Copper Reach

```sh
dotnet run --project tools/BrilliantWorld.SimLab -- --settlement 42 --slot settlement.json
```

Enter `deny` then `advance` to hold tin shipments at their source. Enter `allow` then `advance` to reopen shipments. The terminal shows tin and bronze stock and explains what the smithy could make. Enter `s` to save and `q` to quit. Repeat the launch command to resume. Without `--slot`, use `s <new-path>` to start a save.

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
