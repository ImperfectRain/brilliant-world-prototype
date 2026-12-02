using BrilliantWorld.Core;
using System.Text.Json;

internal static class EpistemicSpecs
{
    internal static void Run()
    {
        var world = new WorldId(new Guid("cb2ac811-cc29-4e46-9e9b-05464c3cbec3"));
        var elsewhere = new WorldId(new Guid("063ca03f-d26e-4b24-b789-12c1bda7135c"));
        var knowledge = new EpistemicState(world);
        EntityId witness = Actor(1);
        EntityId warden = Actor(2);
        EntityId player = Actor(3);
        EntityId carrier = Actor(4);
        EntityId accused = Actor(5);
        EntityId seal = Actor(6);
        EntityId ledger = Actor(7);
        EntityId claimant = Actor(8);
        Proposition actualTransfer = new(carrier, "carried", seal);
        Proposition accusation = new(accused, "carried", seal);
        EventId transfer = At(1);

        Check(knowledge.TryObserve(At(2), witness, transfer, actualTransfer, EpistemicConfidence.Strong),
            "An authorized witness did not acquire an observation.");
        Check(knowledge.KnowledgeOf(warden).Length == 0 && knowledge.ConfidenceOf(warden, actualTransfer) is null,
            "World truth or a private observation reached a bystander.");
        Check(!knowledge.TryShare(At(3), warden, player, At(2)), "A bystander relayed another actor's observation.");
        Check(!knowledge.TryObserve(At(3), player, At(3), actualTransfer, EpistemicConfidence.Strong),
            "An observation used itself as prior world evidence.");
        Check(!knowledge.TryAssert(At(3), new(elsewhere, 4), player, accusation, EpistemicConfidence.Strong),
            "A cross-world speaker created a claim.");
        Check(knowledge.TryAssert(At(3), claimant, warden, accusation, EpistemicConfidence.Plausible),
            "An assertion without corroboration was suppressed.");
        Check(knowledge.ConfidenceOf(warden, accusation) == EpistemicConfidence.Plausible
            && knowledge.ConfidenceOf(witness, accusation) is null, "Actors acquired identical beliefs.");
        Check(!knowledge.TryAssert(At(3), claimant, player, accusation, EpistemicConfidence.Strong)
            && knowledge.KnowledgeOf(player).Length == 0, "A duplicate event created an acquisition.");
        Check(knowledge.TryShare(At(4), warden, player, At(3)), "The warden could not repeat a heard claim.");
        var heard = knowledge.KnowledgeOf(player).Single();
        Check(heard is { Kind: AcquisitionKind.Retelling, Evidence: null }
            && heard.Speaker == warden && heard.Confidence == EpistemicConfidence.Tentative,
            "Hearsay leaked proof, hidden speech source, or original confidence.");
        var lineage = knowledge.TraceForDiagnostics(heard.At);
        Check(lineage.Select(step => step.Knowledge.Speaker).SequenceEqual(new EntityId?[] { warden, claimant }),
            "The authoritative chain omitted a claimant.");

        Check(knowledge.TryInspectEvidence(At(6), witness, At(5), ledger, actualTransfer, EpistemicConfidence.Strong)
            && knowledge.TryShare(At(7), witness, player, At(6)), "Documentary support could not be discussed.");
        var playerKnowledge = knowledge.KnowledgeOf(player);
        Check(playerKnowledge.Length == 2 && playerKnowledge[1].Evidence is null
            && knowledge.TraceForDiagnostics(playerKnowledge[1].At)[1].WorldEvent == At(5),
            "Talking about a ledger copied it into the player's evidence or lost the origin.");
        Check(knowledge.TryInspectEvidence(At(8), player, At(5), ledger, actualTransfer, EpistemicConfidence.Strong),
            "An actor who examined the ledger did not gain evidence.");
        Check(knowledge.ConfidenceOf(player, actualTransfer) == EpistemicConfidence.Strong
            && knowledge.ConfidenceOf(player, accusation) == EpistemicConfidence.Tentative,
            "Independent supporting material overwrote existing conflicting testimony.");
        Check(knowledge.KnowledgeOf(player)[2].Evidence == ledger, "The inspected object was not linked.");

        EpistemicSnapshot snapshot = JsonSerializer.Deserialize<EpistemicSnapshot>(
            JsonSerializer.Serialize(knowledge.Capture()))!;
        var restored = EpistemicState.Restore(snapshot);
        Check(restored.KnowledgeOf(player).SequenceEqual(knowledge.KnowledgeOf(player))
            && restored.TraceForDiagnostics(At(7)).SequenceEqual(knowledge.TraceForDiagnostics(At(7))),
            "Snapshot round-trip changed perspective or provenance.");
        Check(restored.TryShare(At(9), player, warden, At(8))
            && restored.KnowledgeOf(warden)[1].Evidence is null,
            "The restored holder could not relay the evidence without copying proof.");

        int rumor = Array.FindIndex(snapshot.Acquisitions, step => step.Knowledge.At == At(4));
        var original = snapshot.Acquisitions[rumor];
        snapshot.Acquisitions[rumor] = original with { Knowledge = original.Knowledge with { Evidence = ledger } };
        try
        {
            EpistemicState.Restore(snapshot);
            throw new InvalidOperationException("A doctored rumor was restored as proof.");
        }
        catch (InvalidDataException)
        {
            Check(knowledge.KnowledgeOf(player)[0].Evidence is null, "Invalid restoration mutated the live state.");
        }

        EntityId Actor(int id) => new(world, id);
        EventId At(int sequence) => new(world, sequence);
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
