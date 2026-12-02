# 0003 Deterministic kernel, local world, and snapshot boundaries

**Status:** Accepted for the bounded prototype.

## Clock and random streams

Core advances a nonnegative integer clock on committed actions. A checked overflow or rejected action changes neither time nor state. The current game fixture assigns one tick per accepted player action and retains the legacy seed-to-cast mapping so earlier replay inputs still work. Final pacing and calendar presentation remain separate decisions.

Random streams use a versioned SplitMix64 sequence and an ordinal name key derived by FNV-1a over little-endian UTF-16. A stream stores its position. A clock and stream capture can round-trip on their own and continue at identical values. New random consumers must pick an explicit subsystem/scope name, so adding a cosmetic or other unrelated draw cannot change an existing sequence.

## Event and snapshot ownership

The common event header identifies world/event, tick, kind, actor, subject, location, and causal predecessor. Human descriptions live outside the header. The `Accusation` snapshot stores materialized fixture state, clock, accepted inputs, and causal records in a versioned JSON payload. Its small replay oracle rejects inconsistent payloads and points to the first differing input, event, or state field. Restore publishes an independent instance after validation. The earlier version-one replay format remains readable.

The local world model uses a compact versioned snapshot with explicit places, inhabitants, institutions, relationships, ownership, custody, and action history. Player and NPC controllers use the same authoritative intents. Travel in this model uses an adjacent open passage, and handing over an item changes custody while ownership remains stable. It verifies local history against the immutable initial passage topology and tracked item links. Future mutable travel networks must preserve the passage facts under which earlier movement was resolved.

## Regional connectivity and stock

Regional pathfinding prices a step as the route cost plus the destination terrain cost. Stable node order resolves equal-cost candidates. A graph can produce an updated route set; the current world takes its open-passage state at construction and treats it as fixed. Test models traverse the planned route using authoritative move intents before delivering cargo.

Fungible stock is separate from unique item instances. An account pairs an owner and a physical world location. A stock transfer validates both accounts, available quantities and destination capacity before publishing changes. The bounded ledger reconstructs balances through ordered transfer records during restore, keeping origin and destination provenance. It has its own token. Extraction checks the actor's committed location and the destination stock before drawing finite reserves. The reserve drop equals local output plus recorded waste. The second ledger schema reads version-one transfer-only captures and checks extraction against historical movement. Worker scheduling and access policy are separate.

## Local knowledge

An actor in the right place can observe a recent transfer. An actor can relay an acquired proposition or make an unsupported claim to a co-located listener. A claim changes the listener's knowledge, while item custody remains the established world fact. The world reconstructs both spatial validity and the acquisition chain from the action history on load. See [Brilliant Questing transfer evidence](../BQ_TO_STANDALONE_LESSONS.md) for the design lineage. Documentary verification and the NPC-generated investigation are future fixture work.

## Prototype slots

SimLab uses same-directory staging, flush, validation and replacement. The previous valid primary becomes the backup. On recovery, the original remains available for inspection and `s <new-path>` continues from the recovered state in a new slot. Stale staging files are outside slot discovery. The current storage uses a single writer per explicit filesystem path. It provides a prototype JSON slot and recovery behavior; scale, portable packaging, and broader migration policies remain governed by [the persistence contract](../PERSISTENCE_AND_DATA.md).

## Evidence

`dotnet run --project tests/BrilliantWorld.Specs --configuration Release` exercises clock/RNG continuity, world state, events, old and new fixture restoration, and fallback from a corrupt slot. The earlier fixed-opening investigation remains the current playable scenario.
