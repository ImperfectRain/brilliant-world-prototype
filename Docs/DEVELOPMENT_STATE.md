# Development state

## Playable and headless proofs

New Missing Seal games start from a deterministic sequence of NPC movement, transfer, observation and speech. Usually the warden hears Orrin blame Daro, and the player can investigate or let the town act. On seeds such as 44, testimony reaches Orrin and the warden early enough to avoid a case. Seed 42 exercises the investigation. The terminal and Godot use the same Core projection. Version-one snapshots and replays still load. SimLab keeps last-good backup recovery.

The seeded regional fixture now contains forestry, copper and tin settlements. Each cohort moves via real routes and works through the same stock ledger as the regional world. Use `dotnet run --project tools/BrilliantWorld.SimLab -- --region 42` to inspect output, reserves and waste. The regional fixture and the investigation are separate scenarios built on shared Core types.

See the [agentic roadmap](roadmap/README.md) for completed work and evidence and the [full-game roadmap](roadmap/FULL_GAME.md) for gates and release scope. [Decision 0004](decisions/0004-generated-opening-and-regional-supply.md) records the shared interfaces.

The regional economy now includes atomic fuel and bronze batches, repair and heating demand, conserved mid-shift labor representation and timed tin shipments. SimLab can show a successful delivery and a shipment delayed by a closed route. See [decision 0005](decisions/0005-stock-production-and-shipments.md) and the [README](../README.md).

The terminal now supports a persistent Copper Reach management session. Use `--settlement 42 --slot settlement.json` in SimLab. Set the tin permit, advance a turn, and see dispatch, stock and smithy output. The session uses the same live world and stock ledger as the regional simulation. [Decision 0006](decisions/0006-persistent-settlement-management.md) records its replay save boundaries.

## Next integration agenda

1. **BWb-0160, Godot settlement management.** Put the current settlement commands and save/resume behind a graphical view. Keep a single simulation writer and show the difference between a blocked delivery and a smithy using existing stock.
2. **BWa-0180, shipment embodiment.** Materialize pending cargo and its identified carriers in the existing world, then return to coarse travel. Persist the active booking and protect cargo identity across restoration.
3. **BWa-0190, renewable resource feedback.** Accrue one deterministic recovery process against a real depleted deposit, and show its effect on an extraction shift. Keep the accounting explicit before tying it to larger history.
4. **BWb-0020, visible playtest.** Compare Missing Seal seeds 42 and 44 with a fresh desktop player. Record whether they distinguish firsthand information, accusation and evidence.

For parallel work, agree on the owning world/ledger interfaces before changing writers. Cross-lane proof belongs in the main specs runner and should drive the same public calls as the client or SimLab.
