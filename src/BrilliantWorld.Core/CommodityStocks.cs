using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace BrilliantWorld.Core;

public readonly record struct CommodityId(string Value);
public readonly record struct StockAccount(EntityId Owner, EntityId Location);
public readonly record struct CommodityBalance(StockAccount Account, CommodityId Commodity, long Quantity);
public readonly record struct CommodityTransfer(
    long Sequence, CommodityId Commodity, StockAccount Source, StockAccount Destination, long Quantity);

public sealed record CommodityStockState(
    [property: JsonRequired] int Version,
    [property: JsonRequired] WorldId World,
    [property: JsonRequired] StockAccount[] Accounts,
    [property: JsonRequired] CommodityBalance[] OpeningBalances,
    [property: JsonRequired] CommodityTransfer[] Transfers,
    ResourceDeposit[]? Deposits = null,
    ResourceExtraction[]? Extractions = null,
    CommodityProduction[]? Productions = null,
    StockAccount[]? TransitAccounts = null);

/// <summary>A world-bound stock ledger for fungible quantities, separate from unique items.</summary>
public sealed partial class CommodityStocks
{
    public const int SnapshotVersion = 3;
    private readonly WorldModel _world;
    private readonly HashSet<StockAccount> _accounts = [];
    private readonly HashSet<StockAccount> _transitAccounts = [];
    private readonly Dictionary<(StockAccount Account, CommodityId Commodity), long> _balances = [];
    private readonly List<CommodityTransfer> _transfers = [];
    private readonly CommodityBalance[] _opening;

    private CommodityStocks(WorldModel world, IEnumerable<StockAccount> accounts, IEnumerable<CommodityBalance> opening,
        IEnumerable<ResourceDeposit> deposits, IEnumerable<StockAccount> transitAccounts)
    {
        _world = world;
        WorldModelState worldState = world.Capture();
        World = worldState.World;
        var owners = worldState.Settlements.Select(row => row.Id)
            .Concat(worldState.Institutions.Select(row => row.Id))
            .Concat(worldState.Actors.Select(row => row.Id))
            .ToHashSet();
        var places = worldState.Places.Select(row => row.Id).ToHashSet();

        foreach (StockAccount account in accounts)
        {
            if (!owners.Contains(account.Owner) || !places.Contains(account.Location) || !_accounts.Add(account))
                throw new InvalidDataException("Invalid or duplicate commodity account.");
        }

        foreach (StockAccount account in transitAccounts)
        {
            if (!_accounts.Contains(account) || !_transitAccounts.Add(account))
                throw new InvalidDataException("Invalid or duplicate transit account.");
        }

        _opening = [.. Ordered(opening)];
        foreach (CommodityBalance balance in _opening)
        {
            if (!_accounts.Contains(balance.Account) || IsTransitAccount(balance.Account)
                || !IsValid(balance.Commodity) || balance.Quantity <= 0
                || !_balances.TryAdd((balance.Account, balance.Commodity), balance.Quantity))
                throw new InvalidDataException("Invalid or duplicate opening commodity balance.");
        }

        RegisterDeposits(worldState, owners, places, deposits);
    }

    public WorldId World { get; }
    internal bool IsBoundTo(WorldModel world) => ReferenceEquals(_world, world);
    public IReadOnlyList<CommodityTransfer> Transfers => _transfers.AsReadOnly();

    public static CommodityStocks Create(
        WorldModel world, IEnumerable<StockAccount> accounts, IEnumerable<CommodityBalance> opening,
        IEnumerable<ResourceDeposit>? deposits = null, IEnumerable<StockAccount>? transitAccounts = null)
    {
        ArgumentNullException.ThrowIfNull(world);
        ArgumentNullException.ThrowIfNull(accounts);
        ArgumentNullException.ThrowIfNull(opening);
        return new(world, accounts, opening, deposits ?? [], transitAccounts ?? []);
    }

    public long Quantity(StockAccount account, CommodityId commodity)
    {
        if (!_accounts.Contains(account) || !IsValid(commodity))
            throw new ArgumentException("Unknown stock account or invalid commodity ID.");
        return _balances.GetValueOrDefault((account, commodity));
    }

    public bool TryTransfer(
        CommodityId commodity, StockAccount source, StockAccount destination, long quantity,
        out CommodityTransfer? transfer)
    {
        transfer = null;
        return !IsTransitAccount(source) && !IsTransitAccount(destination)
            && ApplyTransfer(commodity, source, destination, quantity, out transfer);
    }

    private bool ApplyTransfer(
        CommodityId commodity, StockAccount source, StockAccount destination, long quantity,
        out CommodityTransfer? transfer)
    {
        transfer = null;
        if (quantity <= 0 || source == destination || !IsValid(commodity)
            || !_accounts.Contains(source) || !_accounts.Contains(destination))
            return false;

        var sourceKey = (source, commodity);
        var destinationKey = (destination, commodity);
        long sourceQuantity = _balances.GetValueOrDefault(sourceKey);
        long destinationQuantity = _balances.GetValueOrDefault(destinationKey);
        bool sourceInTransit = IsTransitAccount(source);
        bool destinationInTransit = IsTransitAccount(destination);
        if ((sourceInTransit && (destinationInTransit || sourceQuantity != quantity))
            || (destinationInTransit && (source.Location != destination.Location || source.Owner == destination.Owner
                || _balances.Keys.Any(key => key.Account == destination))))
            return false;
        if (sourceQuantity < quantity || destinationQuantity > long.MaxValue - quantity)
            return false;

        if (sourceQuantity == quantity)
            _balances.Remove(sourceKey);
        else
            _balances[sourceKey] = sourceQuantity - quantity;
        _balances[destinationKey] = destinationQuantity + quantity;
        transfer = new CommodityTransfer(NextSequence, commodity, source, destination, quantity);
        _transfers.Add(transfer.Value);
        return true;
    }

    public CommodityStockState Capture() => new(
        SnapshotVersion,
        World,
        [.. _accounts.OrderBy(row => row.Owner.LocalId).ThenBy(row => row.Location.LocalId)],
        [.. _opening],
        [.. _transfers],
        [.. _deposits.Values.OrderBy(deposit => deposit.Id.LocalId)],
        [.. _extractions],
        [.. _productions],
        [.. _transitAccounts.OrderBy(row => row.Owner.LocalId).ThenBy(row => row.Location.LocalId)]);

    public static CommodityStocks Restore(WorldModel world, CommodityStockState state)
    {
        ArgumentNullException.ThrowIfNull(world);
        ArgumentNullException.ThrowIfNull(state);
        if (state.Version is not (1 or 2 or SnapshotVersion) || state.World != world.World
            || state.Accounts is null || state.OpeningBalances is null || state.Transfers is null
            || (state.Version >= 2 && (state.Deposits is null || state.Extractions is null))
            || (state.Version == SnapshotVersion && (state.Productions is null || state.TransitAccounts is null))
            || (state.Version < SnapshotVersion && (state.Productions is { Length: > 0 }
                || state.TransitAccounts is { Length: > 0 }))
            || (state.Version == 1 && (state.Deposits is not null || state.Extractions is not null)))
            throw new InvalidDataException("Unsupported, incomplete, or cross-world commodity snapshot.");

        var staged = new CommodityStocks(world, state.Accounts, state.OpeningBalances, state.Deposits ?? [],
            state.TransitAccounts ?? []);
        ResourceExtraction[] extractions = state.Extractions ?? [];
        CommodityProduction[] productions = state.Productions ?? [];
        WorldModelState worldState = world.Capture();
        var committedTicks = worldState.Traces.Select(trace => trace.Event.Tick).ToHashSet();
        committedTicks.Add(worldState.Traces.Length == 0 ? worldState.Clock.Tick : worldState.Traces[0].StartedAt);
        int transferIndex = 0;
        int extractionIndex = 0;
        int productionIndex = 0;
        long lastTimedTick = -1;
        while (transferIndex < state.Transfers.Length || extractionIndex < extractions.Length
            || productionIndex < productions.Length)
        {
            long sequence = staged.NextSequence;
            if (transferIndex < state.Transfers.Length && state.Transfers[transferIndex].Sequence == sequence)
            {
                CommodityTransfer recorded = state.Transfers[transferIndex++];
                if (!staged.ApplyTransfer(recorded.Commodity, recorded.Source, recorded.Destination, recorded.Quantity, out _))
                    throw new InvalidDataException($"Invalid commodity transfer at sequence {sequence}.");
            }
            else if (extractionIndex < extractions.Length && extractions[extractionIndex].Sequence == sequence)
            {
                ResourceExtraction recorded = extractions[extractionIndex++];
                if (recorded.Tick < lastTimedTick)
                    throw new InvalidDataException($"Out-of-order commodity operation at sequence {sequence}.");
                staged.RestoreExtraction(worldState, recorded);
                lastTimedTick = recorded.Tick;
            }
            else if (productionIndex < productions.Length && productions[productionIndex].Sequence == sequence)
            {
                CommodityProduction recorded = productions[productionIndex++];
                if (recorded.Tick < lastTimedTick || !committedTicks.Contains(recorded.Tick))
                    throw new InvalidDataException($"Invalid production tick at sequence {sequence}.");
                staged.RestoreProduction(recorded);
                lastTimedTick = recorded.Tick;
            }
            else
            {
                throw new InvalidDataException($"Missing or out-of-order commodity operation at sequence {sequence}.");
            }
        }

        return staged;
    }

    private long NextSequence => (long)_transfers.Count + _extractions.Count + _productions.Count + 1;

    private bool IsTransitAccount(StockAccount account) => _transitAccounts.Contains(account);

    private static IOrderedEnumerable<CommodityBalance> Ordered(IEnumerable<CommodityBalance> balances) =>
        balances.OrderBy(row => row.Account.Owner.LocalId).ThenBy(row => row.Account.Location.LocalId)
            .ThenBy(row => row.Commodity.Value, StringComparer.Ordinal);

    private static bool IsValid(CommodityId commodity) =>
        commodity.Value is not null && StableCommodityName().IsMatch(commodity.Value);

    [GeneratedRegex(@"\A[a-z][a-z0-9._-]*:[a-z][a-z0-9._-]*\z")]
    private static partial Regex StableCommodityName();
}
