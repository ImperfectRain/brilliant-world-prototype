namespace BrilliantWorld.Core;

public enum WorldEventKind
{
    Action = 1,
    Transfer,
    Observation,
    Trace,
    Claim,
    Belief,
    Submission,
    Restriction,
    Learned,
    Waited,
    Moved,
    ItemTransferred
}

/// <summary>The stable causal record. UI and diagnostics render their own descriptions.</summary>
public sealed record WorldEvent(
    EventId Id, long Tick, WorldEventKind Kind, EntityId Actor, EventId? Cause = null,
    EntityId? Subject = null, EntityId? Location = null);
