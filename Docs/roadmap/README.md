# Brilliant World agentic roadmap

This directory owns executable work scope, dependencies and task status. [Implementation roadmap](../IMPLEMENTATION_ROADMAP.md) explains the headless milestones and their original proof cases. [Thesis prototype](../THESIS_PROTOTYPE.md) and the [design constitution](../DESIGN_CONSTITUTION.md) own game requirements. The task graph must preserve those requirements. [Development state](../DEVELOPMENT_STATE.md) records the current handoff.

Read the [full-game milestones](FULL_GAME.md) for release gates, boundaries and the proposed 1.0 goal.

## Start here

```sh
python tools/roadmap.py ready
python tools/roadmap.py show BWa-0120
python tools/roadmap.py check
```

Run from the repository root with Python 3.9 or later. Pick a ready task that serves the current milestone and read its source contracts. `show` lists every direct prerequisite, open blockers, downstream consumers and testable acceptance. The [development handoff](../DEVELOPMENT_STATE.md) names the next practical build. **BWb-0020** is an independent desktop playtest of the current fixture.

## Workstreams

| Family | Assignment | Boundaries |
| --- | --- | --- |
| [BWa](BWa.json) | Core spine | Deterministic kernel, headless world MVP, and formal playable thesis. |
| [BWb](BWb.json) | Supporting proofs | Focused dependencies that strengthen or unblock a core step, and independent playable probes. |
| [BWc](BWc.json) | Game depth | World and character divergence, long-run proof, release definition, first content batch, and independent full-vision proofs. |
| [BWd](BWd.json) | Production and release | Package feasibility, campaign alpha, content and feature completion, beta, release candidate, launch and patch readiness. |

Gate S-A is **BWa-0260**. Gate A is **BWa-0410**. Gates B and C are **BWc-0030** and **BWc-0040**. The formal thesis follows the headless gate. **BWb-0040** exercises the first NPC-generated opening without waiting for the regional economy or succession. The release footprint is an explicit decision at **BWc-0050**. If it approves a full-vision feature for 1.0, add the scoped implementation and acceptance dependencies to **BWd-0075**. Until that decision, **BWc-0080** and **BWc-0090** are separate full-vision proofs.

## Foundation contracts

- [World realization](../WORLD_REALIZATION.md) covers region, town, ruin and saved place changes.
- [Gameplay foundation](../GAMEPLAY_FOUNDATION.md) covers player intents, NPC consequences and the interface.
- [Persistence and data](../PERSISTENCE_AND_DATA.md) covers snapshots, storage and performance evidence.
- [Content and crafting](../CONTENT_AND_CRAFTING.md) covers definitions, item instances and recipes.

The corresponding dependency cards are **BWb-0050** through **BWb-0140**.

## Change the roadmap

- ID format is `BW<lowercase workstream>-<four digits>`. Leave number gaps when convenient. IDs are permanent reference handles. An earlier number never grants execution priority or implies a dependency.
- To insert support ahead of an existing task, allocate an unused ID in the relevant family, state its prerequisites, and add its ID to the dependent task's `depends_on`. For example, **BWa-0300** already depends on **BWb-0010** for the timing decision.
- Use `planned`, `in_progress`, `done`, `superseded`, or `cancelled`. Ready and blocked are computed. A task's direct prerequisites must all be done and any `external_blockers` cleared before work starts. Use `external_blockers` for an actual missing input, access or approval that has no roadmap task.
- Add a successor ID when the original scope is materially split or replaced. Keep the old record, mark it `superseded`, add `replaced_by` and a decision reference in `evidence`, and update active dependencies. Preserve completed cards as history. Fix routine elaborations in place.
- Each card names one observable result, exclusions, direct prerequisite IDs, acceptance, and canonical sources. `legacy` maps to earlier milestone labels for orientation. When a coarse checkpoint becomes executable, split it into bounded task cards and let the checkpoint depend on those results.
- Use Git for progress history and `Docs/decisions/` for cross-system decisions. Mark work done only with acceptance evidence such as a command plus seed and result, a CI run, a saved trace, or recorded playtest outcome. Keep the task and its evidence together. Update the handoff when the next practical step or a known blocker changes.
- Run `python tools/roadmap.py check` after editing tasks. CI catches unknown/retired prerequisites, cycles, duplicate IDs, missing design sources and completion without evidence. Behavioral acceptance still comes from tests and play.

### Task shape

```json
{
  "id": "BWb-0090",
  "title": "One observable result",
  "status": "planned",
  "depends_on": ["BWa-0020"],
  "scope": "What changes and who owns it.",
  "out_of_scope": "Where agents should stop.",
  "acceptance": "The observable result and how to reproduce it.",
  "sources": ["../SIMULATION_ONTOLOGY.md"]
}
```

## Research behind the format

- OpenAI's harness engineering case study uses a short repository map with durable knowledge stored in versioned files. This roadmap uses a compact entry point in AGENTS.md and links to owning specs. [Harness engineering](https://openai.com/index/harness-engineering/)
- OpenAI's ExecPlan guidance emphasizes resumable plans, observable milestones, and acceptance a fresh contributor can reproduce. Cards carry scope and acceptance. Longer task-specific plans can be added only where they help execute the change. [Codex ExecPlans](https://developers.openai.com/cookbook/articles/codex_exec_plans)
- Anthropic's long-running-agent experiments used structured feature records, incremental changes, Git history, and end-to-end play verification to reduce handoff and premature-completion failures. This roadmap keeps machine-readable dependencies and status alongside evidence. [Effective harnesses for long-running agents](https://www.anthropic.com/research/effective-harnesses-for-long-running-agents)

The ID scheme, graph validation and workstream split are project design choices.
