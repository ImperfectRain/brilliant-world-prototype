using System.Text.Json.Serialization;

namespace BrilliantWorld.Core;

public abstract record WorldIntent
{
    private WorldIntent() { }

    public sealed record Wait : WorldIntent;
    public sealed record Move(EntityId Destination) : WorldIntent;
    public sealed record HandOver(EntityId Item, EntityId Recipient) : WorldIntent;
    public sealed record ObserveTransfer(EventId Transfer) : WorldIntent;
    public sealed record Relay(EntityId Listener, EventId Basis) : WorldIntent;
    public sealed record ClaimHandoff(EntityId Item, EntityId AllegedHolder, EntityId Listener) : WorldIntent;
}

public enum WorldActionRejection
{
    None,
    UnknownActor,
    CannotReach,
    ItemNotHeld,
    InvalidRecipient,
    UnsupportedIntent,
    TimeOverflow,
    UnobservableTransfer,
    UnknownKnowledge,
    InvalidClaim
}

public sealed record WorldActionTrace(WorldEvent Event, long StartedAt, EntityId? FromPlace = null,
    EntityId? Recipient = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] EntityId? AllegedHolder = null);

public sealed record WorldActionResult(WorldActionRejection Rejection, WorldActionTrace? Trace = null)
{
    public bool Accepted => Rejection == WorldActionRejection.None;
}

public sealed partial class WorldModel
{
    // All controllers submit the same intents. Ownership changes such as sale use a later action.
    public WorldActionResult TryApply(EntityId actorId, WorldIntent intent)
    {
        ArgumentNullException.ThrowIfNull(intent);
        if (!_actors.TryGetValue(actorId, out var actor))
            return new(WorldActionRejection.UnknownActor);

        return intent switch
        {
            WorldIntent.Wait => Commit(WorldEventKind.Waited, actor.Id, actor.Place, 1),
            WorldIntent.Move move => Move(actor, move.Destination),
            WorldIntent.HandOver transfer => HandOver(actor, transfer.Item, transfer.Recipient),
            WorldIntent.ObserveTransfer observation => ObserveTransfer(actor, observation.Transfer),
            WorldIntent.Relay relay => Relay(actor, relay.Listener, relay.Basis),
            WorldIntent.ClaimHandoff claim => ClaimHandoff(actor, claim),
            _ => new(WorldActionRejection.UnsupportedIntent)
        };
    }

    private WorldActionResult Move(WorldActor actor, EntityId destination)
    {
        if (!_passages.TryGetValue((actor.Place, destination), out var passage))
            return new(WorldActionRejection.CannotReach);

        var result = Commit(WorldEventKind.Moved, actor.Id, destination, passage.Duration, fromPlace: actor.Place);
        if (result.Accepted)
            _actors[actor.Id] = actor with { Place = destination };
        return result;
    }

    private WorldActionResult HandOver(WorldActor actor, EntityId itemId, EntityId recipientId)
    {
        if (recipientId == actor.Id || !_actors.TryGetValue(recipientId, out var recipient))
            return new(WorldActionRejection.InvalidRecipient);
        if (!_items.TryGetValue(itemId, out var item) || item.Holder != actor.Id)
            return new(WorldActionRejection.ItemNotHeld);
        if (actor.Place != recipient.Place)
            return new(WorldActionRejection.CannotReach);

        var result = Commit(WorldEventKind.ItemTransferred, actor.Id, actor.Place, 1,
            itemId, item.LastTransfer, recipient: recipientId);
        if (result.Trace is { } trace)
            _items[itemId] = item with { Holder = recipientId, LastTransfer = trace.Event.Id };
        return result;
    }

    private WorldActionResult Commit(WorldEventKind kind, EntityId actor, EntityId location, long duration,
        EntityId? subject = null, EventId? cause = null, EntityId? fromPlace = null, EntityId? recipient = null,
        EntityId? allegedHolder = null)
    {
        long startedAt = Tick;
        if (duration > long.MaxValue - startedAt)
            return new(WorldActionRejection.TimeOverflow);

        var id = new EventId(World, checked(_traces.Count + 1));
        _clock.Advance(duration);
        var trace = new WorldActionTrace(new(id, Tick, kind, actor, cause, subject, location), startedAt,
            fromPlace, recipient, allegedHolder);
        _traces.Add(trace);
        return new(WorldActionRejection.None, trace);
    }

    // Walk back location and custody to check that the supplied events could end at this state.
    // If passages can change, history must record the accepted traversal cost rather than consult today's graph.
    private void ValidateHistory()
    {
        var positions = _actors.ToDictionary(entry => entry.Key, entry => entry.Value.Place);
        var custody = _items.ToDictionary(entry => entry.Key, entry => entry.Value);
        long expectedEnd = Tick;
        for (int index = _traces.Count - 1; index >= 0; index--)
        {
            var trace = _traces[index];
            WorldEvent evt = trace.Event ?? throw new InvalidDataException("Missing world action event.");
            Require(evt.Id == new EventId(World, index + 1) && evt.Tick == expectedEnd
                && trace.StartedAt >= 0 && trace.StartedAt < evt.Tick, "Invalid world action clock or ID.");
            if (!positions.TryGetValue(evt.Actor, out EntityId actorPlace) || evt.Location != actorPlace)
                throw new InvalidDataException("Action location and actor position disagree.");

            long duration = evt.Tick - trace.StartedAt;
            if (evt.Kind != WorldEventKind.Claim)
                Require(trace.AllegedHolder is null, "Unexpected claim payload.");
            switch (evt.Kind)
            {
                case WorldEventKind.Waited:
                    Require(duration == 1 && evt.Subject is null && evt.Cause is null
                        && trace.FromPlace is null && trace.Recipient is null, "Invalid wait trace.");
                    break;
                case WorldEventKind.Moved:
                    if (trace.FromPlace is not { } from || !_passages.TryGetValue((from, actorPlace), out var path)
                        || path.Duration != duration || evt.Subject is not null || evt.Cause is not null
                        || trace.Recipient is not null)
                        throw new InvalidDataException("Invalid move trace.");
                    positions[evt.Actor] = from;
                    break;
                case WorldEventKind.ItemTransferred:
                    if (trace.Recipient is not { } recipient || recipient == evt.Actor
                        || !positions.TryGetValue(recipient, out var recipientPlace) || recipientPlace != actorPlace
                        || evt.Subject is not { } itemId || !custody.TryGetValue(itemId, out var item)
                        || item.Holder != recipient || item.LastTransfer != evt.Id || duration != 1
                        || trace.FromPlace is not null || (evt.Cause is { } cause
                            && (cause.World != World || cause.Sequence <= 0 || cause.Sequence >= evt.Id.Sequence)))
                        throw new InvalidDataException("Invalid item transfer trace.");
                    custody[itemId] = item with { Holder = evt.Actor, LastTransfer = evt.Cause };
                    break;
                case WorldEventKind.Observation:
                    Require(duration == 1 && trace.FromPlace is null && trace.Recipient is null
                        && evt.Cause is { } observed
                        && IsObservableTransfer(evt.Actor, actorPlace, trace.StartedAt, observed, index, out var source)
                        && evt.Subject == source.Subject, "Invalid transfer observation trace.");
                    break;
                case WorldEventKind.Claim:
                    Require(duration == 1 && trace.FromPlace is null && evt.Subject is { } claimedItem
                        && _items.ContainsKey(claimedItem) && IsValidClaimBacking(trace)
                        && trace.Recipient is { } listener && listener != evt.Actor
                        && positions.TryGetValue(listener, out var listenerPlace) && listenerPlace == actorPlace,
                        "Invalid claim trace.");
                    break;
                default:
                    throw new InvalidDataException("Unsupported world action event.");
            }
            expectedEnd = trace.StartedAt;
        }
        Require(custody.Values.All(item => item.LastTransfer is null), "Unresolved item transfer provenance.");
    }
}
