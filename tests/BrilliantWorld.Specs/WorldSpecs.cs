using BrilliantWorld.Core;

internal static class WorldSpecs
{
    private static readonly WorldId World = new(new Guid("4a744b02-837d-4ab8-8c88-5a7ff0a5540a"));
    private static readonly EntityId Player = Id(1);
    private static readonly EntityId Neighbor = Id(2);
    private static readonly EntityId Market = Id(3);
    private static readonly EntityId Home = Id(4);
    private static readonly EntityId Storehouse = Id(5);
    private static readonly EntityId FirstSword = Id(6);
    private static readonly EntityId SecondSword = Id(7);
    private static readonly EntityId Village = Id(8);
    private static readonly EntityId Guild = Id(9);

    public static void Run()
    {
        WorldModelState initial = InitialState();
        var world = WorldModel.Restore(initial);
        var initialCopy = WorldModel.LoadSnapshot(world.SaveSnapshot());
        var saved = initialCopy.Capture();
        Check(saved.World == World && world.Actor(Player).Id != world.Actor(Neighbor).Id, "Actor identity lost.");
        Check(saved.Places.Single(place => place.Id == Market).Settlement == Village
            && saved.Settlements.Single().Id == Village && saved.Institutions.Single().Seat == Market,
            "Settlement or institution binding changed.");
        Check(saved.Relationships.SequenceEqual(initial.Relationships), "Directed relationship changed.");
        Check(world.Item(FirstSword).Definition == world.Item(SecondSword).Definition
            && world.Item(FirstSword).Id != world.Item(SecondSword).Id, "Unique items collapsed into their definition.");
        Check(world.Item(FirstSword).Owner == Guild && world.Item(FirstSword).Holder == Player
            && world.Item(SecondSword).GroundPlace == Home && world.Item(SecondSword).Holder is null,
            "Owner, holder and ground placement did not round-trip.");

        Reject(world, Player, new WorldIntent.Move(Storehouse), WorldActionRejection.CannotReach);
        Reject(world, Neighbor, new WorldIntent.Move(Storehouse), WorldActionRejection.CannotReach);
        Reject(world, Player, new WorldIntent.HandOver(SecondSword, Neighbor), WorldActionRejection.ItemNotHeld);
        Reject(world, Neighbor, new WorldIntent.HandOver(SecondSword, Player), WorldActionRejection.ItemNotHeld);
        Reject(world, Player, new WorldIntent.HandOver(FirstSword, Player), WorldActionRejection.InvalidRecipient);
        Reject(world, new EntityId(new WorldId(Guid.Empty), 1), new WorldIntent.Wait(),
            WorldActionRejection.UnknownActor);

        var playerWait = Apply(world, Player, new WorldIntent.Wait(), WorldEventKind.Waited, 1);
        var npcWait = Apply(world, Neighbor, new WorldIntent.Wait(), WorldEventKind.Waited, 1);
        Check(playerWait.Event.Location == npcWait.Event.Location, "Wait observed different positions.");
        Apply(world, Player, new WorldIntent.Move(Home), WorldEventKind.Moved, 2);
        Check(world.Actor(Player).Place == Home && world.ItemPlace(FirstSword) == Home, "Custody did not follow movement.");
        Reject(world, Player, new WorldIntent.HandOver(FirstSword, Neighbor), WorldActionRejection.CannotReach);
        Apply(world, Neighbor, new WorldIntent.Move(Home), WorldEventKind.Moved, 2);
        var first = Apply(world, Player, new WorldIntent.HandOver(FirstSword, Neighbor),
            WorldEventKind.ItemTransferred, 1);
        Check(world.Item(FirstSword).Owner == Guild && world.Item(FirstSword).Holder == Neighbor
            && world.Item(FirstSword).LastTransfer == first.Event.Id
            && first.Event.Subject == FirstSword && first.Recipient == Neighbor,
            "Item custody or transfer provenance changed incorrectly.");
        Reject(world, Player, new WorldIntent.HandOver(FirstSword, Neighbor), WorldActionRejection.ItemNotHeld);

        var restored = WorldModel.LoadSnapshot(world.SaveSnapshot());
        var second = Apply(world, Neighbor, new WorldIntent.HandOver(FirstSword, Player),
            WorldEventKind.ItemTransferred, 1);
        Apply(restored, Neighbor, new WorldIntent.HandOver(FirstSword, Player), WorldEventKind.ItemTransferred, 1);
        Check(second.Event.Cause == first.Event.Id && world.SaveSnapshot() == restored.SaveSnapshot()
            && world.Item(FirstSword).Holder == Player && world.Item(SecondSword).GroundPlace == Home,
            "Post-load shared actions diverged or rewrote custody.");

        WorldModelState reached = world.Capture();
        RejectSnapshot(reached with { Items = [reached.Items[0] with { Holder = Neighbor }, reached.Items[1]] });
        RejectSnapshot(reached with { Passages = [reached.Passages[0] with { Duration = 3 }, reached.Passages[1]] });
        var forgedTrace = reached.Traces[^1];
        reached.Traces[^1] = forgedTrace with { Event = forgedTrace.Event with { Cause = null } };
        RejectSnapshot(reached);
        RejectSnapshot(initial with { Items = [initial.Items[0], initial.Items[1] with { Id = Player }] });
        RejectSnapshot(initial with { Actors = [initial.Actors[0] with { Place = Village }, initial.Actors[1]] });
        RejectSnapshot(initial with { Items = [initial.Items[0] with { Owner = Market }, initial.Items[1]] });
        RejectSnapshot(initial with { Items = [initial.Items[0] with { GroundPlace = Market }, initial.Items[1]] });

        var saturated = WorldModel.Restore(initial with { Clock = new ClockState(long.MaxValue) });
        Reject(saturated, Player, new WorldIntent.Move(Home), WorldActionRejection.TimeOverflow);
        Check(world.SaveSnapshot() == restored.SaveSnapshot(), "Invalid snapshot validation changed a running world.");
    }

    private static WorldModelState InitialState() => new(WorldModel.SnapshotVersion, World, new ClockState(0),
        [new(Player, "Mara", Market), new(Neighbor, "Toma", Market)],
        [new(Market, "market", Village), new(Home, "home", Village), new(Storehouse, "storehouse", Village)],
        [new(FirstSword, "sword.training", Guild, Player, null),
            new(SecondSword, "sword.training", Neighbor, null, Home)],
        [new(Village, "Rill")], [new(Guild, "Ferry Guild", Market)],
        [new(Player, Neighbor, 1), new(Neighbor, Player, 0)],
        [new(Market, Home, 2), new(Home, Storehouse, 3)], []);

    private static EntityId Id(int localId) => new(World, localId);

    private static WorldActionTrace Apply(WorldModel world, EntityId actor, WorldIntent intent,
        WorldEventKind kind, long duration)
    {
        long startedAt = world.Tick;
        var result = world.TryApply(actor, intent);
        var trace = result.Trace ?? throw new InvalidOperationException($"Rejected {intent}: {result.Rejection}.");
        Check(result.Accepted && trace.Event.Kind == kind && trace.Event.Actor == actor
            && trace.StartedAt == startedAt && trace.Event.Tick == startedAt + duration
            && world.Tick == trace.Event.Tick, "Action clock, actor or trace did not match.");
        return trace;
    }

    private static void Reject(WorldModel world, EntityId actor, WorldIntent intent, WorldActionRejection rejection)
    {
        string before = world.SaveSnapshot();
        var result = world.TryApply(actor, intent);
        Check(!result.Accepted && result.Rejection == rejection && result.Trace is null
            && world.SaveSnapshot() == before, $"Rejected {intent} mutated state or gave the wrong rejection.");
    }

    private static void RejectSnapshot(WorldModelState state)
    {
        try
        {
            WorldModel.Restore(state);
        }
        catch (InvalidDataException)
        {
            return;
        }
        throw new InvalidOperationException("Restored an invalid world-model snapshot.");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
