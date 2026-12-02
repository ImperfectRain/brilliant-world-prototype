using BrilliantWorld.Core;

internal static class WorldKnowledgeSpecs
{
    private static readonly WorldId World = new(new Guid("095b27ec-4ab2-41c1-b14b-e905be24d686"));
    private static readonly EntityId Giver = Id(1);
    private static readonly EntityId Holder = Id(2);
    private static readonly EntityId Witness = Id(3);
    private static readonly EntityId Listener = Id(4);
    private static readonly EntityId Remote = Id(5);
    private static readonly EntityId Market = Id(6);
    private static readonly EntityId Road = Id(7);
    private static readonly EntityId Item = Id(8);

    public static void Run()
    {
        var world = Start();
        WorldActionTrace transfer = Apply(world, Giver, new WorldIntent.HandOver(Item, Holder));
        Check(world.KnowledgeOf(Witness).Length == 0 && world.KnowledgeOf(Listener).Length == 0,
            "Transfer truth entered an actor's knowledge without acquisition.");
        Reject(world, Remote, new WorldIntent.ObserveTransfer(transfer.Event.Id), WorldActionRejection.UnobservableTransfer);
        Reject(world, Witness, new WorldIntent.ObserveTransfer(new EventId(World, 99)), WorldActionRejection.UnobservableTransfer);
        WorldActionTrace observation = Apply(world, Witness, new WorldIntent.ObserveTransfer(transfer.Event.Id));
        Reject(world, Witness, new WorldIntent.ObserveTransfer(transfer.Event.Id), WorldActionRejection.UnobservableTransfer);
        Reject(world, Listener, new WorldIntent.Relay(Holder, observation.Event.Id), WorldActionRejection.UnknownKnowledge);
        Reject(world, Witness, new WorldIntent.Relay(Remote, observation.Event.Id), WorldActionRejection.CannotReach);
        WorldActionTrace relay = Apply(world, Witness, new WorldIntent.Relay(Listener, observation.Event.Id));

        var firsthand = world.KnowledgeOf(Witness).Single();
        var hearsay = world.KnowledgeOf(Listener).Single();
        Check(firsthand.Kind == AcquisitionKind.Observation && firsthand.Confidence == EpistemicConfidence.Strong
            && firsthand.Proposition.Subject == Item && firsthand.Proposition.Object == Holder,
            "Observation has no meaningful, authoritative transfer proposition.");
        Check(hearsay.Kind == AcquisitionKind.Retelling && hearsay.Proposition == firsthand.Proposition
            && hearsay.Confidence < firsthand.Confidence && hearsay.Speaker == Witness && hearsay.Evidence is null
            && world.KnowledgeOf(Remote).Length == 0, "A relay leaked evidence or private knowledge.");
        Check(relay.Event.Cause == observation.Event.Id && observation.Event.Cause == transfer.Event.Id
            && world.TraceKnowledgeForDiagnostics(hearsay.At).Select(step => step.WorldEvent)
                .SequenceEqual(new EventId?[] { null, transfer.Event.Id }),
            "Acquisition lineage does not resolve to the transfer.");

        var restored = WorldModel.LoadSnapshot(world.SaveSnapshot());
        Check(restored.KnowledgeOf(Listener).SequenceEqual(world.KnowledgeOf(Listener))
            && restored.KnowledgeOf(Witness).SequenceEqual(world.KnowledgeOf(Witness)),
            "Snapshot restoration changed actor-local knowledge.");
        Apply(world, Listener, new WorldIntent.Relay(Holder, hearsay.At));
        Apply(restored, Listener, new WorldIntent.Relay(Holder, hearsay.At));
        Check(restored.SaveSnapshot() == world.SaveSnapshot()
            && restored.KnowledgeOf(Holder).SequenceEqual(world.KnowledgeOf(Holder)),
            "Continued relay diverged after restoration.");

        var forgedRelay = world.Capture();
        forgedRelay.Traces[^1] = forgedRelay.Traces[^1] with
        {
            Event = forgedRelay.Traces[^1].Event with { Cause = observation.Event.Id }
        };
        RejectSnapshot(forgedRelay);
        var forgedObservation = world.Capture();
        forgedObservation.Traces[1] = forgedObservation.Traces[1] with
        {
            Event = forgedObservation.Traces[1].Event with { Actor = Remote }
        };
        RejectSnapshot(forgedObservation);
        Check(world.SaveSnapshot() == restored.SaveSnapshot(), "Invalid history mutated the running world.");

        var lateArrival = Start();
        WorldActionTrace recent = Apply(lateArrival, Giver, new WorldIntent.HandOver(Item, Holder));
        Apply(lateArrival, Remote, new WorldIntent.Move(Market));
        Reject(lateArrival, Remote, new WorldIntent.ObserveTransfer(recent.Event.Id), WorldActionRejection.UnobservableTransfer);
        Apply(lateArrival, Giver, new WorldIntent.Wait());
        Apply(lateArrival, Giver, new WorldIntent.Wait());
        Reject(lateArrival, Witness, new WorldIntent.ObserveTransfer(recent.Event.Id), WorldActionRejection.UnobservableTransfer);

        TestUnsupportedClaim();
    }

    private static void TestUnsupportedClaim()
    {
        var world = Start();
        var transfer = Apply(world, Giver, new WorldIntent.HandOver(Item, Holder));
        Apply(world, Witness, new WorldIntent.ObserveTransfer(transfer.Event.Id));
        Reject(world, Giver, new WorldIntent.ClaimHandoff(Item, Witness, Remote), WorldActionRejection.CannotReach);
        Reject(world, Giver, new WorldIntent.ClaimHandoff(Item, Id(99), Listener), WorldActionRejection.InvalidClaim);
        Reject(world, Giver, new WorldIntent.ClaimHandoff(Id(99), Witness, Listener), WorldActionRejection.InvalidClaim);
        var falseClaim = Apply(world, Giver, new WorldIntent.ClaimHandoff(Item, Witness, Listener));
        var claim = world.KnowledgeOf(Listener).Single();
        Check(world.KnowledgeOf(Giver).Length == 0 && falseClaim.Event.Cause is null
            && world.Item(Item).Holder == Holder && claim.Proposition.Object == Witness
            && claim is { Kind: AcquisitionKind.Claim, Confidence: EpistemicConfidence.Tentative, Evidence: null }
            && claim.Speaker == Giver
            && world.KnowledgeOf(Witness).Single().Proposition.Object == Holder,
            "Unsupported claim changed world truth or granted proof.");

        var restored = WorldModel.LoadSnapshot(world.SaveSnapshot());
        Check(restored.KnowledgeOf(Listener).Single() == claim, "An unsupported claim changed on reload.");
        var secondhand = Apply(restored, Listener, new WorldIntent.Relay(Holder, claim.At));
        var lineage = restored.TraceKnowledgeForDiagnostics(secondhand.Event.Id);
        Check(lineage.Length == 2 && lineage[1].Knowledge == claim && lineage.All(step => step.WorldEvent is null),
            "A retold unsupported claim lost its origin or gained authoritative evidence.");
        var forgedClaim = world.Capture();
        forgedClaim.Traces[^1] = forgedClaim.Traces[^1] with { AllegedHolder = Id(99) };
        RejectSnapshot(forgedClaim);
    }

    private static WorldModel Start() => WorldModel.Restore(new(WorldModel.SnapshotVersion, World, new ClockState(0),
        [new(Giver, "Mara", Market), new(Holder, "Toma", Market), new(Witness, "Nera", Market),
            new(Listener, "Sela", Market), new(Remote, "Orrin", Road)],
        [new(Market, "market"), new(Road, "road")],
        [new(Item, "seal", Giver, Giver, null)],
        [], [], [], [new(Road, Market, 1)], []));

    private static EntityId Id(int id) => new(World, id);

    private static WorldActionTrace Apply(WorldModel world, EntityId actor, WorldIntent intent)
    {
        var result = world.TryApply(actor, intent);
        return result.Trace ?? throw new InvalidOperationException($"Rejected {intent}: {result.Rejection}.");
    }

    private static void Reject(WorldModel world, EntityId actor, WorldIntent intent, WorldActionRejection expected)
    {
        string before = world.SaveSnapshot();
        var result = world.TryApply(actor, intent);
        Check(result.Rejection == expected && result.Trace is null && before == world.SaveSnapshot(),
            $"Rejection of {intent} was {result.Rejection} or altered state.");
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
        throw new InvalidOperationException("Restored forged knowledge backing.");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
