# Development state

## Playable and headless proofs

New Missing Seal games start from a deterministic sequence of NPC movement, transfer, observation and speech. Usually the warden hears Orrin blame Daro, and the player can investigate or let the town act. On seeds such as 44, testimony reaches Orrin and the warden early enough to avoid a case. Seed 42 exercises the investigation. The terminal and Godot use the same Core projection. Version-one snapshots and replays still load. SimLab keeps last-good backup recovery.

The seeded regional fixture now contains forestry, copper and tin settlements. Each cohort moves via real routes and works through the same stock ledger as the regional world. Use `dotnet run --project tools/BrilliantWorld.SimLab -- --region 42` to inspect output, reserves and waste. The regional fixture and the investigation are separate scenarios built on shared Core types.

See the [agentic roadmap](roadmap/README.md) for completed work and evidence and the [full-game roadmap](roadmap/FULL_GAME.md) for gates and release scope. [Decision 0004](decisions/0004-generated-opening-and-regional-supply.md) records the shared interfaces.

## Next integration agenda

1. **BWa-0120, production and demand.** Convert timber, copper and tin into fuel and bronze in the existing ledger. Define an atomic input/output/waste operation with a replay record. Add a paired missing-tin or missing-fuel run before building the trade layer.
2. **BWb-0020, visible playtest.** Compare seeds 42 and 44 with a fresh desktop player. Ask what was firsthand, what was a claim, and where evidence came from. Record the observed comprehension and any UI blockers.
3. **BWa-0130 then BWa-0140, economic fidelity and trade.** Use the production ledger directly. Once stocks and labor conserve across resolution changes, move a real shortage along a route and trace its effects.
4. **BWa-0340 and BWa-0350, shared evidence and NPC choices.** The playable probe clears one prerequisite for the larger case. The embodied action-time and NPC decision gates come first. The next case integration should bind investigators to real settlement IDs and make documentary evidence a world interaction.
5. **BWb-0060 and BWb-0070, realized hamlet and ruin.** Regional genesis supplies stable place anchors. The hamlet still awaits institutional access and embodied actions; the ruin awaits embodied actions. Use the generated region instead of introducing another terrain or identity model.

For parallel work, agree on the owning world/ledger interfaces before changing writers. Cross-lane proof belongs in the main specs runner and should drive the same public calls as the client or SimLab.
