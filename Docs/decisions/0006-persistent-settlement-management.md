# 0006 Persistent settlement management

**Status:** Accepted for the Copper Reach management session.

SimLab presents one settlement authority with the ability to approve or deny departures across the Tinford worksite road. The permit belongs to the named Copper Reach settlement. A change records its controller, order and world tick. It changes dispatch eligibility with no elapsed time. The shared shipment dispatcher checks the permit before moving cargo from source stock to protected transit. Prior bookings use the route booked at departure. The controller policy in this scenario controls one road; the general routing and authority system remains a separate design.

An advance processes work and extraction in the same seeded world, ships real goods over the clock and routes, and applies the common fuel, bronze and repair recipes. Blocked tin stays at the source. Bronze can still come from tin already at the smithy, and repairs can consume bronze already in stock. The view shows both the dispatch decision and the production result. There is a single stock writer.

The version-one settlement save records the seed, genesis revision, accepted command log, turn, tick and a hash of the resulting world, ledger and view. Restore replays within the bounds (40 advances and 128 accepted commands) and verifies the resulting state before use. It uses the existing SimLab slot and last-good recovery. The design settles allowed deliveries inside each turn. A separate active-shipment save format and long-running regional migration remain future work.

## Proof

Run the Release specs and SimLab `--settlement 42 --slot settlement.json`. Deny, advance and save. Restart, allow and advance. The resumed smithy receives real tin and makes bronze. The request and result remain observable after another reload.
