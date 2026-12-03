using System.Collections.Immutable;

namespace BrilliantWorld.Core;

/// <summary>Aggregate labor. The lead alone is embodied in the regional simulation.</summary>
public sealed record ExtractionCohort(EntityId Id, EntityId Settlement, string Occupation, EntityId Lead,
    EntityId Deposit, StockAccount Destination, string ToolDefinition, ImmutableArray<EntityId> Tools,
    int Workers, int Capability, int LaborPerBatch);

public enum CohortWorkStatus
{
    Produced, UnknownCohort, NoLabor, NoAccess, NoTools, Depleted, AlreadyWorked, StockRejected,
    ShiftPending, ShiftNotReady, NoScheduledShift
}

public sealed record CohortWorkResult(EntityId Cohort, CohortWorkStatus Status, ResourceExtraction? Extraction = null);

/// <summary>
/// A bounded economic shift at the current committed world tick. Only the stock ledger writes reserves or output.
/// </summary>
public sealed partial class EconomicCohorts
{
    private readonly WorldModel _world;
    private readonly CommodityStocks _stocks;
    private readonly Dictionary<EntityId, ResourceDeposit> _deposits;
    private readonly Dictionary<EntityId, ExtractionCohort> _cohorts = [];

    private EconomicCohorts(WorldModel world, CommodityStocks stocks, IEnumerable<ExtractionCohort> cohorts)
    {
        if (!stocks.IsBoundTo(world))
            throw new ArgumentException("Cohorts and stock must share one live world.", nameof(stocks));

        _world = world;
        _stocks = stocks;
        WorldModelState worldState = world.Capture();
        CommodityStockState stockState = stocks.Capture();
        _deposits = stockState.Deposits!.ToDictionary(deposit => deposit.Id);
        var settlements = worldState.Settlements.Select(settlement => settlement.Id).ToHashSet();
        var actors = worldState.Actors.Select(actor => actor.Id).ToHashSet();
        var items = worldState.Items.Select(item => item.Id).ToHashSet();
        var accounts = stockState.Accounts.ToHashSet();
        var occupied = settlements.Concat(actors).Concat(items).Concat(_deposits.Keys)
            .Concat(worldState.Places.Select(place => place.Id))
            .Concat(worldState.Institutions.Select(institution => institution.Id)).ToHashSet();
        var assignedLeads = new HashSet<EntityId>();
        var assignedTools = new HashSet<EntityId>();

        foreach (ExtractionCohort cohort in cohorts)
        {
            if (cohort is null || cohort.Id.World != world.World || cohort.Id.LocalId <= 0 || !occupied.Add(cohort.Id)
                || !settlements.Contains(cohort.Settlement) || !actors.Contains(cohort.Lead) || !assignedLeads.Add(cohort.Lead)
                || !_deposits.TryGetValue(cohort.Deposit, out ResourceDeposit deposit)
                || !accounts.Contains(cohort.Destination) || cohort.Destination.Owner != cohort.Settlement
                || cohort.Destination.Location != deposit.Location || string.IsNullOrWhiteSpace(cohort.Occupation)
                || string.IsNullOrWhiteSpace(cohort.ToolDefinition) || cohort.Workers < 0 || cohort.Capability < 0
                || cohort.LaborPerBatch <= 0 || cohort.Tools.IsDefault)
                throw new InvalidDataException("Invalid, duplicate, or cross-world extraction cohort.");
            if (cohort.Tools.Any(tool => !items.Contains(tool) || !assignedTools.Add(tool)))
                throw new InvalidDataException("Invalid or multiply assigned cohort tool.");

            _cohorts.Add(cohort.Id, cohort with { Tools = [.. cohort.Tools.OrderBy(tool => tool.LocalId)] });
        }
    }

    public static EconomicCohorts Create(WorldModel world, CommodityStocks stocks, IEnumerable<ExtractionCohort> cohorts)
    {
        ArgumentNullException.ThrowIfNull(world);
        ArgumentNullException.ThrowIfNull(stocks);
        ArgumentNullException.ThrowIfNull(cohorts);
        return new(world, stocks, cohorts);
    }

    /// <summary>Starter workforce for the three regional fixture towns.</summary>
    public static EconomicCohorts ForRegion(RegionalGenesisResult region)
    {
        ArgumentNullException.ThrowIfNull(region);
        return Create(region.World, region.Stocks, region.Towns.Select(town => new ExtractionCohort(
            new(region.World.World, checked(10_000 + town.Settlement.Id.LocalId)), town.Settlement.Id,
            town.Purpose.ToString(), town.Worker.Id, town.Deposit.Id, town.Stock,
            town.Purpose == RegionalTownPurpose.Forestry ? "tool:axe" : "tool:pickaxe",
            [town.Tool.Id], Workers: 2, Capability: 1, LaborPerBatch: 1)));
    }

    public ExtractionCohort[] Capture() => [.. _cohorts.Values.OrderBy(cohort => cohort.Id.LocalId)];

    public CohortWorkResult[] WorkAll() =>
        [.. _cohorts.Keys.OrderBy(id => id.LocalId).Select(Work)];

    public CohortWorkResult Work(EntityId id) =>
        _cohorts.TryGetValue(id, out ExtractionCohort? cohort) && _stocks.HasPendingShift(cohort.Lead)
            ? new(id, CohortWorkStatus.ShiftPending)
            : WorkCore(id);

    private CohortWorkResult WorkCore(EntityId id, PendingEconomicShift? shift = null)
    {
        if (!_cohorts.TryGetValue(id, out ExtractionCohort? cohort))
            return new(id, CohortWorkStatus.UnknownCohort);

        long laborBatches = AllocateLabor(cohort).TotalCapability / cohort.LaborPerBatch;
        if (laborBatches == 0)
            return new(id, CohortWorkStatus.NoLabor);

        ResourceDeposit deposit = _deposits[cohort.Deposit];
        if (_world.Actor(cohort.Lead).Place != deposit.Location)
            return new(id, CohortWorkStatus.NoAccess);

        if (AlreadyWorked(cohort.Lead))
            return new(id, CohortWorkStatus.AlreadyWorked);

        long reserveBatches = _stocks.Remaining(cohort.Deposit) / deposit.DrawPerBatch;
        if (reserveBatches == 0)
            return new(id, CohortWorkStatus.Depleted);

        int toolBatches = cohort.Tools.Count(id => CanUseTool(_world.Item(id), cohort, deposit.Location));
        if (toolBatches == 0)
            return new(id, CohortWorkStatus.NoTools);

        long batches = Math.Min(reserveBatches, Math.Min(laborBatches, toolBatches));
        bool produced = shift is { } reserved
            ? _stocks.TryExtractScheduled(this, reserved, cohort.Deposit, cohort.Destination, batches, out var extraction)
            : _stocks.TryExtract(cohort.Lead, cohort.Deposit, cohort.Destination, batches, out extraction);
        return produced ? new(id, CohortWorkStatus.Produced, extraction) : new(id, CohortWorkStatus.StockRejected);
    }

    private bool AlreadyWorked(EntityId lead)
    {
        // Extraction history is clock ordered. Using it also prevents a restored roster from working twice.
        IReadOnlyList<ResourceExtraction> events = _stocks.Extractions;
        for (int index = events.Count - 1; index >= 0 && events[index].Tick == _world.Tick; index--)
            if (events[index].Actor == lead)
                return true;
        return false;
    }

    private static bool CanUseTool(WorldItem tool, ExtractionCohort cohort, EntityId location) =>
        string.Equals(tool.Definition, cohort.ToolDefinition, StringComparison.Ordinal) &&
        (tool.Holder == cohort.Lead || (tool.Holder is null && tool.GroundPlace == location && tool.Owner == cohort.Lead));
}
