namespace BrilliantWorld.Core;

/// <summary>A submitted intent in the autonomous opening. Player inputs begin after this sequence.</summary>
public sealed record MissingSealOpeningInput(EntityId Actor, WorldIntent Intent);

/// <summary>The traced result of one bounded NPC opening, for the fixture adapter and diagnostics.</summary>
public sealed class MissingSealOpening
{
    private MissingSealOpening(WorldModelState initialState, WorldModelState state,
        List<MissingSealOpeningInput> inputs, WorldEvent transfer, WorldEvent observation,
        WorldEvent claim, AcquiredKnowledge wardenStatement)
    {
        InitialState = initialState;
        State = state;
        Inputs = inputs.AsReadOnly();
        Transfer = transfer;
        Observation = observation;
        Claim = claim;
        WardenStatement = wardenStatement;
        AllegedHolder = wardenStatement.Proposition.Object
            ?? throw new InvalidOperationException("A handoff claim must name a holder.");
    }

    public WorldModelState InitialState { get; }
    public WorldModelState State { get; }
    public IReadOnlyList<MissingSealOpeningInput> Inputs { get; }
    public WorldEvent Transfer { get; }
    public WorldEvent Observation { get; }
    public WorldEvent Claim { get; }
    public AcquiredKnowledge WardenStatement { get; }
    public EntityId Carrier => Transfer.Actor;
    public EntityId Witness => Observation.Actor;
    public EntityId AllegedHolder { get; }

    public static MissingSealOpening Generate(uint seed, WorldId world, bool witnessBriefsOrrin = false)
    {
        EntityId Id(int slot) => new(world, slot);

        // These slots match the scenario's durable fixture identities.
        EntityId warden = Id(2), orrin = Id(3), clerk = Id(4), nera = Id(5), iven = Id(6);
        EntityId toma = Id(7), sela = Id(8), mara = Id(9), daro = Id(10);
        EntityId storehouse = Id(11), ferry = Id(12), seal = Id(13);
        var grievance = new WorldRelationship(orrin, daro, -40);
        var (carrier, witness) = (seed % 3) switch
        {
            0 => (nera, toma),
            1 => (iven, toma),
            _ => (nera, sela)
        };

        var initial = new WorldModelState(WorldModel.SnapshotVersion, world, new ClockState(0),
            [
                new(Id(1), "player", storehouse), new(warden, "warden", ferry),
                new(orrin, "Orrin", ferry), new(clerk, "ferry clerk", ferry),
                new(nera, "Nera", storehouse), new(iven, "Iven", storehouse),
                new(toma, "Toma", witness == toma ? ferry : storehouse),
                new(sela, "Sela", witness == sela ? ferry : storehouse),
                new(mara, "Mara", storehouse), new(daro, "Daro", storehouse)
            ],
            [new(storehouse, "storehouse"), new(ferry, "ferry")],
            [new(seal, "mara-seal", mara, carrier, null)],
            [], [], [grievance], [new(storehouse, ferry, 1)], []);

        var scene = WorldModel.Restore(initial);
        var inputs = new List<MissingSealOpeningInput>();
        WorldEvent Apply(EntityId actor, WorldIntent intent)
        {
            WorldActionResult result = scene.TryApply(actor, intent);
            if (result.Trace is not { Event: var evt })
                throw new InvalidOperationException($"The opening could not apply {intent.GetType().Name}: {result.Rejection}.");
            inputs.Add(new(actor, intent));
            return evt;
        }

        Apply(carrier, new WorldIntent.Move(ferry));
        WorldEvent handoff = Apply(carrier, new WorldIntent.HandOver(seal, clerk));
        WorldEvent observation = Apply(witness, new WorldIntent.ObserveTransfer(handoff.Id));

        if (witnessBriefsOrrin)
            Apply(witness, new WorldIntent.Relay(orrin, observation.Id));

        // Orrin's report depends on testimony he received, or on his prior grievance with Daro.
        // Neither the authoritative custody record nor the private observation enters his decision.
        AcquiredKnowledge? basis = scene.KnowledgeOf(orrin).LastOrDefault(entry =>
            entry.Proposition.Subject == seal && entry.Proposition.Object is not null
            && entry.Confidence >= EpistemicConfidence.Plausible);
        WorldIntent report = basis is null
            ? new WorldIntent.ClaimHandoff(seal, grievance.To, warden)
            : new WorldIntent.Relay(warden, basis.At);
        WorldEvent allegation = Apply(orrin, report);

        AcquiredKnowledge statement = scene.KnowledgeOf(warden).Single(entry => entry.At == allegation.Id);
        return new(initial, scene.Capture(), inputs, handoff, observation, allegation, statement);
    }
}
