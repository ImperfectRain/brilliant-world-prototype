using System.Text.Json.Serialization;

namespace BrilliantWorld.Core;

public readonly record struct ClockState([property: JsonRequired] long Tick);

/// <summary>Integer simulation time advanced by authoritative actions, independent of wall-clock time.</summary>
public sealed class SimulationClock
{
    public long Tick { get; private set; }

    public void Advance(long ticks)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(ticks);
        Tick = checked(Tick + ticks);
    }

    public ClockState Capture() => new(Tick);

    public static SimulationClock Restore(ClockState state)
    {
        if (state.Tick < 0)
            throw new InvalidDataException("Simulation time cannot be negative.");

        return new() { Tick = state.Tick };
    }
}
