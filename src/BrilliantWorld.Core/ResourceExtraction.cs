namespace BrilliantWorld.Core;

public readonly record struct ResourceDeposit(
    EntityId Id, EntityId Location, EntityId Controller, CommodityId Commodity,
    long OpeningReserve, long DrawPerBatch, long WastePerBatch);

public readonly record struct ResourceExtraction(
    long Sequence, long Tick, EntityId Actor, EntityId Deposit, StockAccount Destination,
    CommodityId Commodity, long Batches, long Draw, long Output, long Waste);

public sealed partial class CommodityStocks
{
    private readonly Dictionary<EntityId, ResourceDeposit> _deposits = [];
    private readonly Dictionary<EntityId, long> _reserves = [];
    private readonly HashSet<EntityId> _actors = [];
    private readonly List<ResourceExtraction> _extractions = [];

    public IReadOnlyList<ResourceExtraction> Extractions => _extractions.AsReadOnly();

    public long Remaining(EntityId deposit) => _reserves[deposit];

    /// <summary>Extract at an already-committed world position into registered stock at the same place.</summary>
    public bool TryExtract(EntityId actor, EntityId depositId, StockAccount destination,
        long batches, out ResourceExtraction? extraction)
    {
        extraction = null;
        return !HasPendingShift(actor) && TryExtractAtCommit(actor, depositId, destination, batches, out extraction);
    }

    internal bool TryExtractScheduled(EconomicCohorts owner, PendingEconomicShift shift, EntityId depositId,
        StockAccount destination, long batches, out ResourceExtraction? extraction)
    {
        extraction = null;
        return _world.Tick >= shift.ReadyAt && OwnedShift(owner, shift.Lead) == shift
            && TryExtractAtCommit(shift.Lead, depositId, destination, batches, out extraction);
    }

    private bool TryExtractAtCommit(EntityId actor, EntityId depositId, StockAccount destination,
        long batches, out ResourceExtraction? extraction)
    {
        extraction = null;
        return _actors.Contains(actor) && _deposits.TryGetValue(depositId, out ResourceDeposit deposit)
            && _world.Actor(actor).Place == deposit.Location
            && ApplyExtraction(actor, _world.Tick, deposit, destination, batches, out extraction);
    }

    private void RegisterDeposits(WorldModelState state, HashSet<EntityId> owners, HashSet<EntityId> places,
        IEnumerable<ResourceDeposit> entries)
    {
        _actors.UnionWith(state.Actors.Select(actor => actor.Id));
        var occupied = owners.Concat(places).Concat(state.Items.Select(item => item.Id)).ToHashSet();
        foreach (ResourceDeposit deposit in entries)
        {
            if (deposit.Id.World != World || deposit.Id.LocalId <= 0 || occupied.Contains(deposit.Id)
                || !places.Contains(deposit.Location) || !owners.Contains(deposit.Controller)
                || !IsValid(deposit.Commodity) || deposit.OpeningReserve <= 0 || deposit.DrawPerBatch <= 0
                || deposit.WastePerBatch < 0 || deposit.WastePerBatch >= deposit.DrawPerBatch
                || !_deposits.TryAdd(deposit.Id, deposit))
                throw new InvalidDataException("Invalid or duplicate resource deposit.");

            _reserves.Add(deposit.Id, deposit.OpeningReserve);
        }
    }

    private bool ApplyExtraction(EntityId actor, long tick, ResourceDeposit deposit, StockAccount destination,
        long batches, out ResourceExtraction? extraction)
    {
        extraction = null;
        long remaining = _reserves[deposit.Id];
        if (batches <= 0 || batches > remaining / deposit.DrawPerBatch
            || destination.Location != deposit.Location || !_accounts.Contains(destination)
            || IsTransitAccount(destination)
            || (_extractions.Count > 0 && tick < _extractions[^1].Tick))
            return false;

        long draw = batches * deposit.DrawPerBatch;
        long waste = batches * deposit.WastePerBatch;
        long output = draw - waste;
        var stockKey = (destination, deposit.Commodity);
        long balance = _balances.GetValueOrDefault(stockKey);
        if (balance > long.MaxValue - output)
            return false;

        extraction = new ResourceExtraction(
            NextSequence, tick, actor, deposit.Id, destination, deposit.Commodity, batches, draw, output, waste);
        _reserves[deposit.Id] = remaining - draw;
        _balances[stockKey] = balance + output;
        _extractions.Add(extraction.Value);
        return true;
    }

    private void RestoreExtraction(WorldModelState state, ResourceExtraction recorded)
    {
        long initialTick = state.Traces.Length == 0 ? state.Clock.Tick : state.Traces[0].StartedAt;
        if (!_actors.Contains(recorded.Actor) || !_deposits.TryGetValue(recorded.Deposit, out ResourceDeposit deposit)
            || recorded.Tick < initialTick || recorded.Tick > state.Clock.Tick
            || (recorded.Tick != initialTick && !Array.Exists(state.Traces, trace => trace.Event.Tick == recorded.Tick))
            || PlaceAt(state, recorded.Actor, recorded.Tick) != deposit.Location
            || !ApplyExtraction(recorded.Actor, recorded.Tick, deposit, recorded.Destination, recorded.Batches, out var applied)
            || applied != recorded)
            throw new InvalidDataException($"Invalid extraction at sequence {recorded.Sequence}.");
    }

    internal EntityId PlaceAt(WorldModelState state, EntityId actor, long tick)
    {
        EntityId place = _world.Actor(actor).Place;
        for (int index = state.Traces.Length - 1; index >= 0 && state.Traces[index].Event.Tick > tick; index--)
        {
            WorldActionTrace trace = state.Traces[index];
            if (trace.Event.Actor == actor && trace.Event.Kind == WorldEventKind.Moved)
                place = trace.FromPlace!.Value;
        }
        return place;
    }
}
