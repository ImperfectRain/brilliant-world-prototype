# 0001 — C# simulation and Godot presentation

**Status** Accepted for the prototype.

The engine decision and the simulation ownership decision are independent. Use C# for authoritative state and Godot .NET 4.7.2 for the first graphical client. Godot handles windowing, rendering, input, audio, scenes and UI as needed. Core owns game time, actions, evidence, NPC decisions, replay, persistence and simulation resolution. The terminal client shares the same API and can verify a slice before graphics dependencies are installed.

A custom engine would add platform, rendering and tooling costs without proving the current risk: whether players can make sense of emergent causality. Start with a project reference and ordinary C# types. Reopen the presentation choice if representative profiling finds an engine-side bottleneck after common mitigations or a confirmed target platform fails the Godot .NET support check. Capture the hardware, workload, repeatable benchmark and target budget before proposing replacement. Godot 4 .NET web export is currently unsupported, so a browser requirement would trigger that review.

## Agent operation

Codex resolves root-to-working-directory instructions with a default combined project budget of 32 KiB. Claude Code can discover AGENTS.md in some configurations and supports explicit imports. Keep root AGENTS.md focused on workflow and architecture, with a one-line CLAUDE.md import for compatibility. As the repo grows, add scoped instructions only for genuine differences and link their parent context. When a scope needs automatic loading in both clients, use a nearby AGENTS.md and matching one-line CLAUDE.md import. Keep team state in committed files and avoid reliance on per-user auto memory. Instructions guide work. Tests and CI carry the requirements they can enforce. Required status checks can be enabled on the hosting side when the workflow is accepted.

Do not import the Elin mod runtime. Bring a Brilliant Questing mechanic forward by naming the original source, the behavior it proved, its host assumptions, and a standalone scenario that will demonstrate the same behavior under this game's contracts.

## References

- [OpenAI — Custom instructions with AGENTS.md](https://developers.openai.com/codex/guides/agents-md)
- [Anthropic — How Claude remembers your project](https://code.claude.com/docs/en/memory)
- [Godot — C# basics](https://docs.godotengine.org/en/4.7/tutorials/scripting/c_sharp/c_sharp_basics.html)
- [Godot — Command line tutorial](https://docs.godotengine.org/en/stable/tutorials/editor/command_line_tutorial.html)
- [Godot 4.7.2 release](https://github.com/godotengine/godot-builds/releases/tag/4.7.2-stable)
- [Brilliant Questing transfer lessons](../BQ_TO_STANDALONE_LESSONS.md)
