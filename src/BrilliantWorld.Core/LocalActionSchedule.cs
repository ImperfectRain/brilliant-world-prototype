namespace BrilliantWorld.Core;

public sealed record ScheduledLocalAction(EntityId Actor, WorldIntent Intent, long StartedAt, long CompletesAt);

/// <summary>Embodied timing probe. A caller resolves the effects of a completion batch in its returned order.</summary>
public sealed class LocalActionSchedule
{
    private readonly EntityId _player;
    private readonly SimulationClock _clock = new();
    private readonly Dictionary<EntityId, ScheduledLocalAction> _pending = [];

    public LocalActionSchedule(EntityId player)
    {
        if (player.World.Value == Guid.Empty || player.LocalId <= 0)
            throw new ArgumentException("The player needs a world-scoped actor ID.", nameof(player));

        _player = player;
    }

    public long Tick => _clock.Tick;
    public bool IsAwaitingPlayerInput => !_pending.ContainsKey(_player);

    public bool TrySubmit(EntityId actor, WorldIntent intent, long duration)
    {
        ArgumentNullException.ThrowIfNull(intent);
        if (actor.World != _player.World || actor.LocalId <= 0 || duration <= 0 || duration > long.MaxValue - Tick)
            return false;

        return _pending.TryAdd(actor, new(actor, intent, Tick, Tick + duration));
    }

    public bool TryInterrupt(EntityId actor)
    {
        // Completion batches are resolved before more input at their tick.
        return _pending.Remove(actor);
    }

    /// <summary>Advance on committed player input and drain all completions due at the next event tick.</summary>
    public ScheduledLocalAction[] AdvanceToNextCompletion()
    {
        if (IsAwaitingPlayerInput)
            return [];

        long nextTick = _pending.Values.Min(action => action.CompletesAt);
        ScheduledLocalAction[] completed = _pending.Values
            .Where(action => action.CompletesAt == nextTick)
            .OrderBy(action => action.Actor.LocalId)
            .ToArray();

        _clock.Advance(nextTick - Tick);
        foreach (var action in completed)
            _pending.Remove(action.Actor);

        return completed;
    }
}
