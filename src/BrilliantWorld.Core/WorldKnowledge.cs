using System.Diagnostics.CodeAnalysis;

namespace BrilliantWorld.Core;

public sealed partial class WorldModel
{
    private const long TransferObservationWindow = 2;
    private const string HandoffPredicate = "was-handed-to";

    public AcquiredKnowledge[] KnowledgeOf(EntityId actor) => _knowledge.KnowledgeOf(actor);

    public EpistemicTraceStep[] TraceKnowledgeForDiagnostics(EventId acquisition) =>
        _knowledge.TraceForDiagnostics(acquisition);

    private WorldActionResult ObserveTransfer(WorldActor observer, EventId transfer)
    {
        if (!IsObservableTransfer(observer.Id, observer.Place, Tick, transfer, _traces.Count, out var source))
            return new(WorldActionRejection.UnobservableTransfer);

        return CommitAcquisition(WorldEventKind.Observation, observer, source.Subject!.Value, transfer);
    }

    private WorldActionResult Relay(WorldActor speaker, EntityId listenerId, EventId basis)
    {
        if (listenerId == speaker.Id || !_actors.TryGetValue(listenerId, out var listener))
            return new(WorldActionRejection.InvalidRecipient);
        if (speaker.Place != listener.Place)
            return new(WorldActionRejection.CannotReach);
        var known = _knowledge.FindAcquisition(speaker.Id, basis);
        if (known is null)
            return new(WorldActionRejection.UnknownKnowledge);

        return CommitAcquisition(WorldEventKind.Claim, speaker, known.Proposition.Subject, basis, listenerId);
    }

    private WorldActionResult ClaimHandoff(WorldActor speaker, WorldIntent.ClaimHandoff claim)
    {
        if (claim.Listener == speaker.Id || !_actors.TryGetValue(claim.Listener, out var listener))
            return new(WorldActionRejection.InvalidRecipient);
        if (speaker.Place != listener.Place)
            return new(WorldActionRejection.CannotReach);
        if (!_items.ContainsKey(claim.Item) || !_actors.ContainsKey(claim.AllegedHolder))
            return new(WorldActionRejection.InvalidClaim);

        return CommitAcquisition(WorldEventKind.Claim, speaker, claim.Item, null, listener.Id, claim.AllegedHolder);
    }

    private WorldActionResult CommitAcquisition(WorldEventKind kind, WorldActor actor, EntityId subject,
        EventId? basis, EntityId? recipient = null, EntityId? allegedHolder = null)
    {
        var result = Commit(kind, actor.Id, actor.Place, 1, subject, basis, recipient: recipient,
            allegedHolder: allegedHolder);
        if (result.Trace is { } trace && !RecordAcquisition(_knowledge, trace))
            throw new InvalidOperationException("Validated knowledge acquisition could not be recorded.");
        return result;
    }

    private bool IsObservableTransfer(EntityId observer, EntityId place, long start, EventId transfer,
        int beforeIndex, [NotNullWhen(true)] out WorldEvent? source)
    {
        source = null;
        if (transfer.World != World || transfer.Sequence < 1 || transfer.Sequence > beforeIndex)
            return false;
        var candidate = _traces[transfer.Sequence - 1].Event;
        if (candidate is null || candidate.Id != transfer || candidate.Kind != WorldEventKind.ItemTransferred
            || candidate.Subject is null || candidate.Location != place || candidate.Tick < 0
            || candidate.Tick > start || start - candidate.Tick > TransferObservationWindow)
            return false;

        // An actor that arrived after the handoff or already recorded it cannot inspect it again.
        for (int index = transfer.Sequence; index < beforeIndex; index++)
        {
            var intervening = _traces[index].Event;
            if (intervening is null || (intervening.Actor == observer
                && (intervening.Kind == WorldEventKind.Moved
                    || (intervening.Kind == WorldEventKind.Observation && intervening.Cause == transfer))))
                return false;
        }

        source = candidate;
        return true;
    }

    private bool IsValidClaimBacking(WorldActionTrace trace)
    {
        WorldEvent evt = trace.Event;
        if (evt.Cause is { } basis)
            return trace.AllegedHolder is null && basis.World == World
                && basis.Sequence > 0 && basis.Sequence < evt.Id.Sequence;
        return trace.AllegedHolder is { } alleged && _actors.ContainsKey(alleged);
    }

    // Knowledge is a projection of the same persisted, spatially verified action log, not a second authority.
    private EpistemicState RestoreKnowledge()
    {
        var knowledge = new EpistemicState(World);
        foreach (var trace in _traces)
        {
            if (trace.Event.Kind is WorldEventKind.Observation or WorldEventKind.Claim)
                Require(RecordAcquisition(knowledge, trace), "Knowledge acquisition has invalid backing.");
        }
        return knowledge;
    }

    private bool RecordAcquisition(EpistemicState knowledge, WorldActionTrace trace)
    {
        WorldEvent evt = trace.Event;
        if (evt.Kind == WorldEventKind.Observation)
        {
            EventId basis = evt.Cause!.Value;
            EntityId holder = _traces[basis.Sequence - 1].Recipient!.Value;
            return knowledge.TryObserve(evt.Id, evt.Actor, basis, new(evt.Subject!.Value, HandoffPredicate, holder),
                EpistemicConfidence.Strong);
        }

        if (evt.Cause is not { } previous)
            return knowledge.TryAssert(evt.Id, evt.Actor, trace.Recipient!.Value,
                new(evt.Subject!.Value, HandoffPredicate, trace.AllegedHolder!.Value), EpistemicConfidence.Tentative);

        return knowledge.FindAcquisition(evt.Actor, previous) is { } known && known.Proposition.Subject == evt.Subject
            && knowledge.TryShare(evt.Id, evt.Actor, trace.Recipient!.Value, previous);
    }
}
