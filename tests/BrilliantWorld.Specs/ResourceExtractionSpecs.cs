using System.Text.Json;
using BrilliantWorld.Core;

internal static class ResourceExtractionSpecs
{
    public static void Run()
    {
        var worldId = new WorldId(new Guid("825b267e-de9c-4c24-a975-44d83eea9ffa"));
        EntityId Id(int local) => new(worldId, local);
        var town = Id(1);
        var forest = Id(2);
        var copperMine = Id(3);
        var tinMine = Id(4);
        var settlement = Id(5);
        var worker = Id(6);
        var guild = Id(7);
        var timber = new CommodityId("base:timber");
        var copper = new CommodityId("base:copper_ore");
        var tin = new CommodityId("base:tin_ore");
        var forestStock = new StockAccount(settlement, forest);
        var copperStock = new StockAccount(settlement, copperMine);
        var copperWorker = new StockAccount(worker, copperMine);
        var copperOverflow = new StockAccount(guild, copperMine);
        var tinStock = new StockAccount(settlement, tinMine);
        StockAccount[] accounts = [forestStock, copperStock, copperWorker, copperOverflow, tinStock];
        CommodityBalance[] opening = [new(copperOverflow, copper, long.MaxValue)];
        ResourceDeposit[] deposits =
        [
            new(Id(8), forest, settlement, timber, 20, 4, 1),
            new(Id(9), copperMine, guild, copper, 9, 3, 1),
            new(Id(10), tinMine, settlement, tin, 8, 4, 2)
        ];
        var region = new RegionalGraph(worldId, [new(town), new(forest), new(copperMine), new(tinMine)],
            [new(town, forest, 2), new(town, copperMine, 3), new(copperMine, tinMine, 2)]);
        var initial = new WorldModelState(WorldModel.SnapshotVersion, worldId, new ClockState(0),
            [new(worker, "Neri", town)],
            [new(town, "town", settlement), new(forest, "forest"), new(copperMine, "copper mine"), new(tinMine, "tin mine")],
            [], [new(settlement, "Rill")], [new(guild, "Mine Guild", town)], [], region.OpenPassages(), []);

        var closedRegion = region.WithRouteOpen(town, copperMine, false);
        var isolated = WorldModel.Restore(initial with { Passages = closedRegion.OpenPassages() });
        var isolatedStocks = CommodityStocks.Create(isolated, accounts, opening, deposits);
        string before = Snapshot(isolatedStocks);
        Check(closedRegion.FindPath(town, tinMine) is null
            && !isolated.TryApply(worker, new WorldIntent.Move(copperMine)).Accepted
            && !isolatedStocks.TryExtract(worker, Id(9), copperStock, 1, out var remote) && remote is null
            && Snapshot(isolatedStocks) == before && isolated.Tick == 0, "A closed route allowed extraction.");

        var world = WorldModel.Restore(initial);
        var stocks = CommodityStocks.Create(world, accounts, opening, deposits);
        Move(world, worker, forest);
        Check(stocks.TryExtract(worker, Id(8), forestStock, 1, out var wood) && wood is { Output: 3, Waste: 1 }
            && stocks.Remaining(Id(8)) == 16, "Timber yield did not conserve draw and waste.");
        Move(world, worker, town);
        Move(world, worker, copperMine);
        before = Snapshot(stocks);
        Check(!stocks.TryExtract(worker, Id(9), copperOverflow, 1, out _)
            && !stocks.TryExtract(worker, Id(9), forestStock, 1, out _)
            && !stocks.TryExtract(worker, Id(9), copperStock, 4, out _)
            && !stocks.TryExtract(Id(17), Id(9), copperStock, 1, out _)
            && Snapshot(stocks) == before, "A rejected extraction partially changed balances or reserves.");
        Check(stocks.TryExtract(worker, Id(9), copperStock, 3, out var ore)
            && ore is { Sequence: 2, Draw: 9, Waste: 3, Output: 6 }
            && stocks.Remaining(Id(9)) == 0 && stocks.Quantity(copperStock, copper) == 6,
            "Copper reserve or stock did not reconcile.");
        Check(stocks.TryTransfer(copper, copperStock, copperWorker, 4, out var transfer)
            && transfer is { Sequence: 3 }, "A transfer did not preserve order with extraction.");
        Move(world, worker, tinMine);

        string checkpoint = Snapshot(stocks);
        var restoredWorld = WorldModel.LoadSnapshot(world.SaveSnapshot());
        var state = JsonSerializer.Deserialize<CommodityStockState>(checkpoint)!;
        var restored = CommodityStocks.Restore(restoredWorld, state);
        Check(Snapshot(restored) == checkpoint && restored.Quantity(copperWorker, copper) == 4,
            "Restoring after leaving a deposit lost valid historical extraction.");
        Check(stocks.TryExtract(worker, Id(10), tinStock, 1, out var originalTin)
            && restored.TryExtract(worker, Id(10), tinStock, 1, out var restoredTin)
            && originalTin == restoredTin && restoredTin is { Sequence: 4, Waste: 2, Output: 2 }
            && restored.Quantity(tinStock, tin) == 2 && Snapshot(restored) == Snapshot(stocks),
            "Restored extraction did not continue deterministically.");

        var first = state.Extractions![0];
        Reject(() => CommodityStocks.Restore(restoredWorld, state with
        {
            Extractions = [first with { Tick = 0 }, state.Extractions[1]]
        }));
        Reject(() => CommodityStocks.Restore(restoredWorld, state with
        {
            Extractions = [first with { Output = 4 }, state.Extractions[1]]
        }));
        Reject(() => CommodityStocks.Restore(restoredWorld, state with
        {
            Transfers = [state.Transfers[0] with { Sequence = 4 }]
        }));
        Reject(() => CommodityStocks.Create(world, accounts, opening, [deposits[0] with { Id = forest }]));
    }

    private static void Move(WorldModel world, EntityId worker, EntityId destination) =>
        Check(world.TryApply(worker, new WorldIntent.Move(destination)).Accepted, "Worker could not reach the deposit.");

    private static string Snapshot(CommodityStocks stock) => JsonSerializer.Serialize(stock.Capture());

    private static void Reject(Action operation)
    {
        try
        {
            operation();
        }
        catch (InvalidDataException)
        {
            return;
        }
        throw new InvalidOperationException("Invalid extraction state was accepted.");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
