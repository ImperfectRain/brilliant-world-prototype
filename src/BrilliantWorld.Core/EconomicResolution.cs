using System.Text.Json.Serialization;

namespace BrilliantWorld.Core;

public enum EconomicResolution { Settlement = 1, Cohort, Actor }

public readonly record struct EconomicLaborAllocation(int SettlementWorkers, int CohortWorkers, int ActorWorkers, int Capability)
{
    public int TotalWorkers => checked(SettlementWorkers + CohortWorkers + ActorWorkers);
    public long TotalCapability => (long)TotalWorkers * Capability;
}

public readonly record struct EconomicBand(EntityId Cohort, EconomicResolution Resolution);

public readonly record struct PendingEconomicShift(
    EntityId Cohort, EntityId Lead, long StartedAt, long ReadyAt);

public sealed record EconomicResolutionState(
    [property: JsonRequired] int Version,
    [property: JsonRequired] WorldId World,
    [property: JsonRequired] long Tick,
    [property: JsonRequired] long LedgerSequence,
    [property: JsonRequired] ExtractionCohort[] Roster,
    [property: JsonRequired] EconomicBand[] Bands,
    [property: JsonRequired] PendingEconomicShift[] PendingShifts);

public sealed partial class EconomicCohorts
{
    private const int ResolutionVersion = 1;
    private readonly Dictionary<EntityId, EconomicResolution> _bands = [];

    public EconomicResolution ResolutionOf(EntityId cohort) =>
        _cohorts.ContainsKey(cohort)
            ? _bands.GetValueOrDefault(cohort, EconomicResolution.Cohort)
            : throw new ArgumentException("Unknown cohort.", nameof(cohort));

    public EconomicLaborAllocation LaborOf(EntityId cohort) => AllocateLabor(_cohorts[cohort]);

    public bool TrySetResolution(EntityId cohort, EconomicResolution resolution)
    {
        if (!_cohorts.TryGetValue(cohort, out ExtractionCohort? group) || !Enum.IsDefined(resolution)
            || (resolution == EconomicResolution.Actor && group.Workers == 0))
            return false;

        _bands[cohort] = resolution;
        return true;
    }

    public bool TryScheduleShift(EntityId cohort, long duration, out PendingEconomicShift? shift)
    {
        shift = null;
        if (!_cohorts.TryGetValue(cohort, out ExtractionCohort? group)
            || duration <= 0 || duration > long.MaxValue - _world.Tick
            || AllocateLabor(group).TotalCapability < group.LaborPerBatch
            || _world.Actor(group.Lead).Place != _deposits[group.Deposit].Location
            || AlreadyWorked(group.Lead))
            return false;

        var scheduled = new PendingEconomicShift(cohort, group.Lead, _world.Tick, _world.Tick + duration);
        if (!_stocks.TryReserveShift(this, scheduled))
            return false;

        shift = scheduled;
        return true;
    }

    public CohortWorkResult CompleteShift(EntityId cohort)
    {
        if (!_cohorts.TryGetValue(cohort, out ExtractionCohort? group)
            || _stocks.OwnedShift(this, group.Lead) is not { } shift || shift.Cohort != cohort)
            return new(cohort, CohortWorkStatus.NoScheduledShift);
        if (_world.Tick < shift.ReadyAt)
            return new(cohort, CohortWorkStatus.ShiftNotReady);

        CohortWorkResult result = WorkCore(cohort, shift);
        _stocks.ReleaseShift(this, shift);
        return result;
    }

    public bool TryCancelShift(EntityId cohort) =>
        _cohorts.TryGetValue(cohort, out ExtractionCohort? group)
        && _stocks.OwnedShift(this, group.Lead) is { } shift && shift.Cohort == cohort
        && _stocks.ReleaseShift(this, shift);

    public EconomicResolutionState CaptureResolution()
    {
        ExtractionCohort[] roster = Capture();
        return new(ResolutionVersion, _world.World, _world.Tick, _stocks.EconomicSequence, roster,
            [.. roster.Select(cohort => new EconomicBand(cohort.Id, ResolutionOf(cohort.Id)))],
            [.. roster.Select(cohort => _stocks.OwnedShift(this, cohort.Lead))
                .Where(shift => shift.HasValue).Select(shift => shift!.Value)]);
    }

    public static EconomicCohorts RestoreResolution(WorldModel world, CommodityStocks stocks,
        EconomicResolutionState state)
    {
        ArgumentNullException.ThrowIfNull(world);
        ArgumentNullException.ThrowIfNull(stocks);
        ArgumentNullException.ThrowIfNull(state);
        if (state.Version != ResolutionVersion || state.World != world.World || state.Tick != world.Tick
            || state.LedgerSequence != stocks.EconomicSequence || state.Roster is null
            || state.Bands is null || state.PendingShifts is null)
            throw new InvalidDataException("Economic resolution snapshot does not match its world and ledger.");

        EconomicCohorts restored = Create(world, stocks, state.Roster);
        var seenBands = new HashSet<EntityId>();
        foreach (EconomicBand band in state.Bands)
            if (!seenBands.Add(band.Cohort) || !restored.TrySetResolution(band.Cohort, band.Resolution))
                throw new InvalidDataException("Invalid economic resolution band.");
        if (seenBands.Count != restored._cohorts.Count)
            throw new InvalidDataException("Economic resolution bands are incomplete.");

        var seenLeads = new HashSet<EntityId>();
        WorldModelState history = world.Capture();
        long initialTick = history.Traces.Length == 0 ? world.Tick : history.Traces[0].StartedAt;
        var actionTicks = history.Traces.Select(trace => trace.Event.Tick).ToHashSet();
        actionTicks.Add(initialTick);
        foreach (PendingEconomicShift shift in state.PendingShifts)
        {
            if (!restored._cohorts.TryGetValue(shift.Cohort, out ExtractionCohort? group)
                || shift.Lead != group.Lead || shift.StartedAt > world.Tick
                || !actionTicks.Contains(shift.StartedAt) || shift.ReadyAt <= shift.StartedAt
                || !seenLeads.Add(shift.Lead) || stocks.HasPendingShift(shift.Lead)
                || restored.AllocateLabor(group).TotalCapability < group.LaborPerBatch
                || stocks.Extractions.Any(entry => entry.Actor == shift.Lead && entry.Tick >= shift.StartedAt)
                || stocks.PlaceAt(history, shift.Lead, shift.StartedAt) != restored._deposits[group.Deposit].Location)
                throw new InvalidDataException("Invalid or duplicate pending economic shift.");
        }

        foreach (PendingEconomicShift shift in state.PendingShifts)
            stocks.TryReserveShift(restored, shift);

        return restored;
    }

    private EconomicLaborAllocation AllocateLabor(ExtractionCohort group) => ResolutionOf(group.Id) switch
    {
        EconomicResolution.Settlement => new(group.Workers, 0, 0, group.Capability),
        EconomicResolution.Cohort => new(0, group.Workers, 0, group.Capability),
        EconomicResolution.Actor => new(0, group.Workers - 1, 1, group.Capability),
        _ => throw new InvalidOperationException("Unsupported economic resolution.")
    };
}

public sealed partial class CommodityStocks
{
    // The ledger owns the lead reservation so another roster cannot run the same embodied labor.
    private readonly Dictionary<EntityId, (EconomicCohorts Owner, PendingEconomicShift Shift)> _economicShifts = [];

    internal long EconomicSequence => NextSequence - 1;

    internal bool HasPendingShift(EntityId lead) => _economicShifts.ContainsKey(lead);

    internal PendingEconomicShift? OwnedShift(EconomicCohorts owner, EntityId lead) =>
        _economicShifts.TryGetValue(lead, out var reservation) && ReferenceEquals(reservation.Owner, owner)
            ? reservation.Shift : null;

    internal bool TryReserveShift(EconomicCohorts owner, PendingEconomicShift shift) =>
        _economicShifts.TryAdd(shift.Lead, (owner, shift));

    internal bool ReleaseShift(EconomicCohorts owner, PendingEconomicShift shift) =>
        OwnedShift(owner, shift.Lead) == shift && _economicShifts.Remove(shift.Lead);
}
