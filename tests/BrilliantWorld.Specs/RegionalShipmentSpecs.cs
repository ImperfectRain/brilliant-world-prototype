using System.Text.Json;
using BrilliantWorld.Core;

internal static class RegionalShipmentSpecs
{
    public static void Run()
    {
        var id = new WorldId(new Guid("33c58224-a97c-4b64-bfe1-95d772ad2402"));
        EntityId Id(int ordinal) => new(id, ordinal);
        var source = new StockAccount(Id(1), Id(4));
        var destination = new StockAccount(Id(2), Id(6));
        var escrow = new StockAccount(Id(3), source.Location);
        var junction = Id(5);
        var tin = new CommodityId("base:tin_ore");
        var graph = new RegionalGraph(id, [new(source.Location), new(junction, 1), new(destination.Location)],
            [new(source.Location, junction, 2), new(junction, destination.Location, 2)]);
        var closed = graph.WithRouteOpen(junction, destination.Location, false);

        WorldModel NewWorld() => WorldModel.Restore(new(WorldModel.SnapshotVersion, id, new ClockState(0),
            [new(escrow.Owner, "Carrier", source.Location)],
            [new(source.Location, "Mine", source.Owner), new(junction, "Ford"),
                new(destination.Location, "Smithy", destination.Owner)],
            [], [new(source.Owner, "Tin Town"), new(destination.Owner, "Forge Town")], [], [],
            graph.OpenPassages(), []));

        var world = NewWorld();
        var stock = CommodityStocks.Create(world, [source, destination, escrow], [new(source, tin, 9)],
            transitAccounts: [escrow]);
        var shipments = new RegionalShipments(world, stock);
        string InitialStock() => JsonSerializer.Serialize(stock.Capture());
        string before = InitialStock();
        Check(!shipments.TryDispatch(closed, source, escrow, destination, tin, 3, out _)
            && !shipments.TryDispatch(graph, source, escrow, destination, tin, 10, out _)
            && !shipments.TryDispatch(graph, source, source, destination, tin, 3, out _)
            && InitialStock() == before && world.Tick == 0,
            "Invalid or closed dispatch changed the clock or stock.");

        Check(shipments.TryDispatch(graph, source, escrow, destination, tin, 3, out var first)
            && first is { Id: 1, DepartureTick: 0, ArrivalDueTick: 5, Status: RegionalShipmentStatus.InTransit }
            && first.Route.SequenceEqual(new[] { source.Location, junction, destination.Location }),
            "Dispatch failed to record real route and transfer provenance.");
        Check(stock.Quantity(source, tin) == 6 && stock.Quantity(escrow, tin) == 3
            && stock.Quantity(destination, tin) == 0 && world.Tick == 0,
            "Cargo arrived at dispatch or was not debited.");
        Check(!shipments.TryDispatch(graph, source, escrow, destination, tin, 1, out _)
            && !shipments.TryArrive(graph, first!.Id), "Occupied escrow or an early arrival was accepted.");
        before = InitialStock();
        Check(!stock.TryTransfer(tin, escrow, destination, 3, out _)
            && !stock.TryTransfer(tin, source, escrow, 1, out _)
            && !stock.TryProduce(escrow, "base:forged-loss", [new(tin, 3)], [], out _)
            && InitialStock() == before, "An ordinary stock operation bypassed shipment authority.");
        var restoredInTransit = CommodityStocks.Restore(WorldModel.LoadSnapshot(world.SaveSnapshot()), stock.Capture());
        Check(restoredInTransit.Quantity(escrow, tin) == 3
            && !restoredInTransit.TryTransfer(tin, escrow, destination, 3, out _),
            "Stock reload removed escrow protection.");

        while (world.Tick < first!.ArrivalDueTick)
            Check(world.TryApply(escrow.Owner, new WorldIntent.Wait()).Accepted, "Failed to advance fixture clock.");
        before = InitialStock();
        Check(!shipments.TryArrive(closed, first.Id) && InitialStock() == before
            && shipments.Shipment(first.Id).Status == RegionalShipmentStatus.InTransit,
            "An interrupted route delivered or changed stock.");
        Check(shipments.TryArrive(graph, first.Id)
            && shipments.Shipment(first.Id) is { Status: RegionalShipmentStatus.Arrived, CompletionSequence: 2, CompletionTick: 5 }
            && stock.Quantity(destination, tin) == 3 && stock.Quantity(escrow, tin) == 0
            && !shipments.TryArrive(graph, first.Id) && !shipments.TryLose(first.Id),
            "The reopened route did not settle exactly once.");

        Check(shipments.TryDispatch(graph, source, escrow, destination, tin, 2, out var second)
            && shipments.TryLose(second!.Id)
            && shipments.Shipment(second.Id) is { Status: RegionalShipmentStatus.Lost, CompletionSequence: 4 }
            && stock.Productions.Single() is { Recipe: "base:shipment-loss" } loss
            && loss.Inputs.Single() == new CommodityAmount(tin, 2) && loss.Outputs.IsEmpty
            && stock.Quantity(source, tin) == 4 && stock.Quantity(destination, tin) == 3
            && stock.Quantity(escrow, tin) == 0 && !shipments.TryArrive(graph, second.Id),
            "Loss did not account for the missing cargo or allowed duplicate arrival.");

        var restored = CommodityStocks.Restore(WorldModel.LoadSnapshot(world.SaveSnapshot()), stock.Capture());
        Check(JsonSerializer.Serialize(restored.Capture()) == InitialStock()
            && restored.Quantity(destination, tin) == 3 && restored.Productions.Count == 1,
            "Shipment transfers or the loss sink did not survive stock restoration.");

        var fullWorld = NewWorld();
        var full = CommodityStocks.Create(fullWorld, [source, destination, escrow],
            [new(source, tin, 1), new(destination, tin, long.MaxValue)], transitAccounts: [escrow]);
        var pending = new RegionalShipments(fullWorld, full);
        Check(pending.TryDispatch(graph, source, escrow, destination, tin, 1, out var waiting),
            "Full destination fixture was not dispatched.");
        while (fullWorld.Tick < waiting!.ArrivalDueTick)
            Check(fullWorld.TryApply(escrow.Owner, new WorldIntent.Wait()).Accepted, "Failed to advance fixture clock.");
        Check(!pending.TryArrive(graph, waiting!.Id) && full.Quantity(escrow, tin) == 1
            && pending.Shipment(waiting.Id).Status == RegionalShipmentStatus.InTransit,
            "A full destination destroyed or duplicated cargo.");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
