namespace BrilliantWorld.Core;

public enum EpistemicConfidence { Tentative = 1, Plausible, Strong }
public enum AcquisitionKind { Observation, InspectedEvidence, Claim, Retelling }

public sealed record Proposition(EntityId Subject, string Predicate, EntityId? Object = null);

/// <summary>Evidence or speech as one actor acquired it, without the hidden causal chain.</summary>
public sealed record AcquiredKnowledge(
    EventId At, AcquisitionKind Kind, Proposition Proposition,
    EpistemicConfidence Confidence, EntityId? Speaker = null, EntityId? Evidence = null);

/// <summary>Authoritative provenance. Use in simulation diagnostics, never as a player projection.</summary>
public sealed record EpistemicTraceStep(
    EntityId Knower, AcquiredKnowledge Knowledge, EventId? PreviousAcquisition, EventId? WorldEvent);

public sealed record EpistemicSnapshot(WorldId World, EpistemicTraceStep[] Acquisitions);

/// <summary>
/// Actor-specific acquisition and provenance. The world resolves actors, event existence,
/// opportunity to observe and access to evidence before recording a result here.
/// </summary>
public sealed class EpistemicState
{
    private readonly WorldId _world;
    private readonly Dictionary<EventId, EpistemicTraceStep> _records = [];
    private readonly Dictionary<EntityId, List<AcquiredKnowledge>> _perActor = [];

    public EpistemicState(WorldId world)
    {
        if (world.Value == Guid.Empty)
            throw new ArgumentException("An epistemic state requires a world ID.", nameof(world));
        _world = world;
    }

    public bool TryObserve(EventId at, EntityId observer, EventId observedEvent,
        Proposition proposition, EpistemicConfidence confidence)
    {
        if (!IsEarlier(observedEvent, at))
            return false;
        return TryRecord(observer, new(at, AcquisitionKind.Observation, proposition, confidence),
            worldEvent: observedEvent);
    }

    public bool TryInspectEvidence(EventId at, EntityId examiner, EventId evidenceEvent, EntityId evidence,
        Proposition proposition, EpistemicConfidence confidence)
    {
        if (!IsEarlier(evidenceEvent, at) || !IsLocal(evidence))
            return false;
        return TryRecord(examiner, new(at, AcquisitionKind.InspectedEvidence, proposition, confidence,
            Evidence: evidence), worldEvent: evidenceEvent);
    }

    /// <summary>Records an assertion as testimony, independent of whether it is true.</summary>
    public bool TryAssert(EventId at, EntityId speaker, EntityId listener,
        Proposition proposition, EpistemicConfidence confidence)
    {
        if (!IsLocal(speaker) || speaker == listener)
            return false;
        return TryRecord(listener, new(at, AcquisitionKind.Claim, proposition, confidence, speaker));
    }

    /// <summary>A retelling preserves its private lineage and conveys no proof by itself.</summary>
    public bool TryShare(EventId at, EntityId speaker, EntityId listener, EventId basis)
    {
        if (!IsEarlier(basis, at) || speaker == listener
            || !_records.TryGetValue(basis, out var source) || source.Knower != speaker)
            return false;

        EpistemicConfidence confidence = source.Knowledge.Confidence == EpistemicConfidence.Strong
            ? EpistemicConfidence.Plausible : EpistemicConfidence.Tentative;
        return TryRecord(listener, new(at, AcquisitionKind.Retelling, source.Knowledge.Proposition,
            confidence, speaker), previous: basis);
    }

    public AcquiredKnowledge[] KnowledgeOf(EntityId actor) =>
        _perActor.TryGetValue(actor, out var acquisitions)
            ? acquisitions.OrderBy(knowledge => knowledge.At.Sequence).ToArray() : [];

    internal AcquiredKnowledge? FindAcquisition(EntityId actor, EventId at) =>
        _records.TryGetValue(at, out var record) && record.Knower == actor ? record.Knowledge : null;

    /// <summary>Returns the strongest support the actor has acquired, without deciding world truth.</summary>
    public EpistemicConfidence? ConfidenceOf(EntityId actor, Proposition proposition) =>
        _perActor.TryGetValue(actor, out var acquisitions)
            ? acquisitions.Where(knowledge => knowledge.Proposition == proposition)
                .Select(knowledge => (EpistemicConfidence?)knowledge.Confidence).Max()
            : null;

    public EpistemicTraceStep[] TraceForDiagnostics(EventId acquisition)
    {
        var chain = new List<EpistemicTraceStep>();
        while (_records.TryGetValue(acquisition, out var step))
        {
            chain.Add(step);
            if (step.PreviousAcquisition is not { } previous)
                break;
            acquisition = previous;
        }
        return chain.ToArray();
    }

    public EpistemicSnapshot Capture() =>
        new(_world, _records.Values.OrderBy(step => step.Knowledge.At.Sequence).ToArray());

    public static EpistemicState Restore(EpistemicSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        if (snapshot.World.Value == Guid.Empty || snapshot.Acquisitions is null)
            throw new InvalidDataException("Invalid epistemic snapshot.");

        var restored = new EpistemicState(snapshot.World);
        int lastSequence = 0;
        foreach (var step in snapshot.Acquisitions)
        {
            if (step?.Knowledge is not { } knowledge || knowledge.At.Sequence <= lastSequence)
                throw new InvalidDataException("Epistemic acquisitions are missing or out of order.");

            var (at, kind, proposition, confidence, speaker, evidence) = knowledge;
            bool recorded = kind switch
            {
                AcquisitionKind.Observation when step.WorldEvent is { } origin =>
                    restored.TryObserve(at, step.Knower, origin, proposition, confidence),
                AcquisitionKind.InspectedEvidence when step.WorldEvent is { } origin && evidence is { } item =>
                    restored.TryInspectEvidence(at, step.Knower, origin, item, proposition, confidence),
                AcquisitionKind.Claim when speaker is { } source =>
                    restored.TryAssert(at, source, step.Knower, proposition, confidence),
                AcquisitionKind.Retelling when speaker is { } source && step.PreviousAcquisition is { } previous =>
                    restored.TryShare(at, source, step.Knower, previous),
                _ => false
            };
            if (!recorded || restored._records[at] != step)
                throw new InvalidDataException($"Invalid epistemic acquisition at event {at.Sequence}.");
            lastSequence = at.Sequence;
        }
        return restored;
    }

    private bool TryRecord(EntityId knower, AcquiredKnowledge knowledge,
        EventId? previous = null, EventId? worldEvent = null)
    {
        if (!IsLocal(knower) || !IsLocal(knowledge.At) || knowledge.Proposition is not { } proposition
            || !IsLocal(proposition.Subject) || string.IsNullOrWhiteSpace(proposition.Predicate)
            || (proposition.Object is { } target && !IsLocal(target))
            || !Enum.IsDefined(knowledge.Confidence))
            return false;

        if (!_records.TryAdd(knowledge.At, new(knower, knowledge, previous, worldEvent)))
            return false;

        if (!_perActor.TryGetValue(knower, out var acquired))
        {
            acquired = [];
            _perActor.Add(knower, acquired);
        }
        acquired.Add(knowledge);
        return true;
    }

    private bool IsEarlier(EventId candidate, EventId at) =>
        IsLocal(candidate) && candidate.Sequence < at.Sequence;

    private bool IsLocal(EventId id) => id.World == _world && id.Sequence > 0;

    private bool IsLocal(EntityId id) => id.World == _world && id.LocalId > 0;
}
