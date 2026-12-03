using System.Collections.Immutable;

namespace BrilliantWorld.Core;

public enum RegionalShipmentStatus
{
    InTransit,
    Arrived,
    Lost
}

public sealed record RegionalShipment(
    long Id, CommodityId Commodity, long Quantity, StockAccount Source, StockAccount Escrow,
    StockAccount Destination, ImmutableArray<EntityId> Route, long DepartureTick, long ArrivalDueTick,
    RegionalShipmentStatus Status, long? CompletionTick = null, long? CompletionSequence = null);

/// <summary>
/// Coarse transport through a dedicated registered stock account. The stock ledger owns every debit and credit.
/// </summary>
public sealed class RegionalShipments
{
    private readonly WorldModel _world;
    private readonly CommodityStocks _stocks;
    private readonly InstitutionalAccess? _access;
    private readonly Dictionary<long, RegionalShipment> _shipments = [];
    private readonly HashSet<StockAccount> _activeEscrows = [];

    public RegionalShipments(WorldModel world, CommodityStocks stocks, InstitutionalAccess? access = null)
    {
        ArgumentNullException.ThrowIfNull(world);
        ArgumentNullException.ThrowIfNull(stocks);
        if (!stocks.IsBoundTo(world))
            throw new ArgumentException("Shipments and stock must share one live world.", nameof(stocks));
        if (access is not null && !access.IsBoundTo(world))
            throw new ArgumentException("Shipments and route access must share one live world.", nameof(access));
        _world = world;
        _stocks = stocks;
        _access = access;
    }

    public RegionalShipment Shipment(long id) => _shipments[id];

    public bool TryDispatch(RegionalGraph graph, StockAccount source, StockAccount escrow, StockAccount destination,
        CommodityId commodity, long quantity, out RegionalShipment? shipment)
    {
        ArgumentNullException.ThrowIfNull(graph);
        shipment = null;
        if (graph.World != _world.World || source.Location == destination.Location
            || escrow.Location != source.Location || escrow.Owner == source.Owner
            || !_stocks.HasOrdinaryShipmentAccount(source) || !_stocks.HasOrdinaryShipmentAccount(destination)
            || _activeEscrows.Contains(escrow) || !_stocks.IsEmptyShipmentAccount(escrow))
            return false;

        RegionalPath? route;
        try
        {
            route = graph.FindPath(source.Location, destination.Location);
        }
        catch (ArgumentException)
        {
            return false;
        }

        if (route is null || route.Duration > long.MaxValue - _world.Tick
            || (_access is not null && !_access.Allows(route))
            || !_stocks.TryMoveShipmentCargo(commodity, source, escrow, quantity, out var transfer))
            return false;

        shipment = new(transfer!.Value.Sequence, commodity, quantity, source, escrow, destination,
            [.. route.Nodes], _world.Tick, _world.Tick + route.Duration, RegionalShipmentStatus.InTransit);
        _shipments.Add(shipment.Id, shipment);
        _activeEscrows.Add(escrow);
        return true;
    }

    public bool TryArrive(RegionalGraph currentGraph, long shipmentId)
    {
        ArgumentNullException.ThrowIfNull(currentGraph);
        if (currentGraph.World != _world.World || !TryGetPending(shipmentId, out var shipment)
            || _world.Tick < shipment.ArrivalDueTick || !IsBookedRouteOpen(currentGraph, shipment.Route)
            || !_stocks.TryMoveShipmentCargo(shipment.Commodity, shipment.Escrow, shipment.Destination,
                shipment.Quantity, out var transfer))
            return false;

        Complete(shipment, RegionalShipmentStatus.Arrived, transfer!.Value.Sequence);
        return true;
    }

    public bool TryLose(long shipmentId)
    {
        if (!TryGetPending(shipmentId, out var shipment)
            || !_stocks.TryLoseShipmentCargo(shipment.Escrow, shipment.Commodity, shipment.Quantity, out var loss))
            return false;

        Complete(shipment, RegionalShipmentStatus.Lost, loss!.Value.Sequence);
        return true;
    }

    private bool TryGetPending(long id, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out RegionalShipment? shipment) =>
        _shipments.TryGetValue(id, out shipment) && shipment.Status == RegionalShipmentStatus.InTransit
        && _stocks.Quantity(shipment.Escrow, shipment.Commodity) == shipment.Quantity;

    private void Complete(RegionalShipment shipment, RegionalShipmentStatus status, long sequence)
    {
        _shipments[shipment.Id] = shipment with
        {
            Status = status,
            CompletionTick = _world.Tick,
            CompletionSequence = sequence
        };
        _activeEscrows.Remove(shipment.Escrow);
    }

    private static bool IsBookedRouteOpen(RegionalGraph graph, ImmutableArray<EntityId> route)
    {
        var passages = graph.OpenPassages().Select(passage => (passage.From, passage.To)).ToHashSet();
        for (int i = 1; i < route.Length; ++i)
            if (!passages.Contains((route[i - 1], route[i])))
                return false;
        return true;
    }
}

public sealed partial class CommodityStocks
{
    internal bool HasOrdinaryShipmentAccount(StockAccount account) =>
        _accounts.Contains(account) && !IsTransitAccount(account);

    internal bool IsEmptyShipmentAccount(StockAccount account) =>
        IsTransitAccount(account) && !_balances.Keys.Any(key => key.Account == account);

    internal bool TryMoveShipmentCargo(CommodityId commodity, StockAccount source, StockAccount destination,
        long quantity, out CommodityTransfer? transfer)
    {
        transfer = null;
        return IsTransitAccount(source) != IsTransitAccount(destination)
            && ApplyTransfer(commodity, source, destination, quantity, out transfer);
    }

    internal bool TryLoseShipmentCargo(StockAccount escrow, CommodityId commodity, long quantity,
        out CommodityProduction? loss)
    {
        loss = null;
        return IsTransitAccount(escrow) && Quantity(escrow, commodity) == quantity
            && ApplyProduction(escrow, "base:shipment-loss", [new(commodity, quantity)], [], _world.Tick, out loss);
    }
}
