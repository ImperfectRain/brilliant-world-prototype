using BrilliantWorld.Core;

internal static class MissingSealOpeningSpecs
{
    public static void Run()
    {
        var casts = new HashSet<(int Carrier, int Witness)>();

        for (uint seed = 0; seed < 12; ++seed)
        {
            WorldId world = new(new Guid(unchecked((int)seed), 0x4257, 1, 0x4d, 0x53, 0, 0, 0, 0, 0, 1));
            var baseline = MissingSealOpening.Generate(seed, world);
            var informed = MissingSealOpening.Generate(seed, world, witnessBriefsOrrin: true);
            var sameSeed = MissingSealOpening.Generate(seed, world);
            casts.Add((baseline.Carrier.LocalId, baseline.Witness.LocalId));

            Check(baseline.Inputs.SequenceEqual(sameSeed.Inputs)
                && baseline.State.Traces.SequenceEqual(sameSeed.State.Traces), "The opening did not reproduce.");
            Check(baseline.Inputs.All(input => input.Actor.LocalId != 1)
                && informed.Inputs.All(input => input.Actor.LocalId != 1), "The opening depended on the player.");
            Check(baseline.Inputs.Take(3).SequenceEqual(informed.Inputs.Take(3))
                && baseline.Transfer == informed.Transfer && baseline.Observation == informed.Observation,
                "The information intervention changed the physical handoff.");
            Check(baseline.AllegedHolder == new EntityId(world, 10) && baseline.Claim.Cause is null
                && baseline.WardenStatement.Confidence == EpistemicConfidence.Tentative,
                "The unwitnessed report should remain a tentative accusation against Daro.");
            Check(informed.AllegedHolder == new EntityId(world, 4) && informed.Claim.Cause is not null,
                "Orrin should relay the witnessed custody claim once it reaches him.");
            Check(baseline.WardenStatement.Speaker == new EntityId(world, 3)
                && informed.WardenStatement.Speaker == baseline.WardenStatement.Speaker,
                "The warden should know his direct source is Orrin in both branches.");

            VerifyReplay(baseline);
            VerifyReplay(informed);
        }

        Check(casts.Count == 3, "The seed sweep did not exercise all three cast configurations.");
    }

    private static void VerifyReplay(MissingSealOpening opening)
    {
        var scene = WorldModel.Restore(opening.InitialState);
        foreach (var input in opening.Inputs)
            Check(scene.TryApply(input.Actor, input.Intent).Accepted, "The opening rejected a recorded input.");
        Check(scene.SaveSnapshot() == WorldModel.Restore(opening.State).SaveSnapshot(), "The replay diverged from the original world.");
        Check(opening.Transfer.Kind == WorldEventKind.ItemTransferred
            && opening.Observation.Cause == opening.Transfer.Id
            && opening.Transfer.Location == opening.Observation.Location, "The witness has no real nearby event.");
        Check(scene.Item(opening.Transfer.Subject!.Value).Holder == new EntityId(scene.World, 4),
            "A disputed statement changed actual custody.");
        Check(scene.KnowledgeOf(new EntityId(scene.World, 1)).Length == 0,
            "The player acquired private opening facts.");
        var lineage = scene.TraceKnowledgeForDiagnostics(opening.Claim.Id);
        Check(opening.Claim.Cause is null
            ? lineage.Length == 1 && lineage[0].WorldEvent is null
            : lineage.Length == 3 && lineage[^1].WorldEvent == opening.Transfer.Id,
            "The provenance did not distinguish a bare accusation from witnessed testimony.");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
