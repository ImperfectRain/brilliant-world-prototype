# 0005 Stock production, workforce resolution and shipments

**Status:** Accepted for the bounded headless region.

## Stock and production

The same stock ledger records extraction, transfer, conversion and demand in one sequence. A conversion validates every input and projected output before committing any balance. It requires at least one consumed commodity. A conversion with empty outputs is an explicit sink. Version three adds conversions and designated transit accounts, with validated readers for versions one and two.

The supply fixture routes extracted timber, copper ore and tin ore to the copper settlement. Timber feeds one fuel batch. The foundry debits two copper ore, one tin ore and one fuel for three bronze, then repairs consume one bronze. These are prototype accounting units. The matched experiments leave tin at its origin or let heating consume fuel. Both stall the smelt and leave the other smelting inputs untouched.

## Workforce

The settlement, cohort and actor bands partition a fixed worker budget. The detailed actor is an existing lead with the same tool custody. His share moves out of the aggregate when he is represented individually. The existing stock ledger owns the shift reservation; its completion uses the same extraction writes as ordinary cohort work. The bounded shift carries its due tick through the transition and has a companion snapshot token bound to the world clock and ledger sequence.

## Timed shipments

Regional genesis revision two adds dedicated worker-owned transit accounts. Dispatch moves actual source stock into a transit account, and arrival uses the committed world clock and the booked route. Closing the route blocks credit at the destination. A reopened route can settle once. Loss debits the cargo through an explicit ledger sink. Ordinary transfers, production and extraction cannot write to transit accounts.

The ledger snapshot preserves protected escrow and settled movements. Active shipment bookings and their routes live in the running fixture. Resume of booked travel across saves belongs with the shipment and history integration. The paired production runs dispatch identical tin cargo and close the route after dispatch in only one run.

## Proof

Run the Release specs and compare SimLab `--production 42`, `--production 42 missing-fuel`, `--production 42 tin-shipment`, and `--production 42 closed-tin-route`.
