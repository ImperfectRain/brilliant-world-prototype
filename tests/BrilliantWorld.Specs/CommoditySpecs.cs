using System.Text.Json;
using BrilliantWorld.Core;

internal static class CommoditySpecs
{
    public static void Run()
    {
        var worldId = new WorldId(new Guid("9d07bdeb-7bce-49b6-93c7-d1e9cf0aa789"));
        var mill = new EntityId(worldId, 1);
        var ferry = new EntityId(worldId, 2);
        var town = new EntityId(worldId, 3);
        var guild = new EntityId(worldId, 4);
        var worldState = new WorldModelState(WorldModel.SnapshotVersion, worldId, new ClockState(0),
            [], [new(mill, "mill", town), new(ferry, "ferry", town)], [],
            [new(town, "Rill")], [new(guild, "Ferry Guild", ferry)], [], [], []);
        var world = WorldModel.Restore(worldState);
        var source = new StockAccount(town, mill);
        var destination = new StockAccount(guild, ferry);
        var municipalFerry = new StockAccount(town, ferry);
        var ore = new CommodityId("base:copper_ore");
        var wood = new CommodityId("base:timber");
        CommodityBalance[] opening =
        [
            new(source, ore, 13), new(destination, ore, 2),
            new(source, wood, 1), new(destination, wood, long.MaxValue)
        ];
        var stocks = CommodityStocks.Create(world, [destination, source], opening);
        var reordered = CommodityStocks.Create(world, [source, destination], opening.Reverse());
        Check(Snapshot(stocks) == Snapshot(reordered), "Opening balances or accounts were order-dependent.");

        string beforeTransfer = Snapshot(stocks);
        Check(!stocks.TryTransfer(ore, source, destination, 14, out var insufficient) && insufficient is null,
            "Insufficient stock was transferred.");
        Check(!stocks.TryTransfer(wood, source, destination, 1, out var overflow) && overflow is null,
            "An overflowing destination was accepted.");
        Check(!stocks.TryTransfer(ore, source, municipalFerry, 1, out _)
            && !stocks.TryTransfer(ore, source, source, 1, out _)
            && !stocks.TryTransfer(ore, source, destination, 0, out _)
            && !stocks.TryTransfer(new CommodityId("copper ore"), source, destination, 1, out _)
            && Snapshot(stocks) == beforeTransfer, "A rejected transfer changed the ledger.");

        Check(stocks.TryTransfer(ore, source, destination, 5, out var first)
            && first == new CommodityTransfer(1, ore, source, destination, 5)
            && stocks.Transfers.Single() == first, "Transfer provenance lost the source, destination or quantity.");
        Check(stocks.Quantity(source, ore) == 8 && stocks.Quantity(destination, ore) == 7
            && stocks.Quantity(source, wood) == 1
            && stocks.Quantity(destination, wood) == long.MaxValue, "Transfer did not conserve the expected stock.");

        string checkpoint = Snapshot(stocks);
        var restoredWorld = WorldModel.LoadSnapshot(world.SaveSnapshot());
        var restored = CommodityStocks.Restore(restoredWorld, JsonSerializer.Deserialize<CommodityStockState>(checkpoint)!);
        Check(Snapshot(restored) == checkpoint && restored.Quantity(destination, ore) == 7,
            "Restore changed balances or provenance.");
        Check(stocks.TryTransfer(ore, source, destination, 8, out var second)
            && restored.TryTransfer(ore, source, destination, 8, out var restoredSecond)
            && second == restoredSecond && second!.Value.Sequence == 2 && Snapshot(restored) == Snapshot(stocks),
            "A restored ledger did not continue with the same sequence and balances.");
        Check(stocks.Quantity(source, ore) == 0 && stocks.Quantity(destination, ore) == 15,
            "Depleting a source lost or created units.");

        var saved = stocks.Capture();
        Reject(() => CommodityStocks.Restore(world, saved with { Version = CommodityStocks.SnapshotVersion + 1 }));
        var legacy = saved with { Version = 1, Deposits = null, Extractions = null };
        Check(Snapshot(CommodityStocks.Restore(world, legacy)) == Snapshot(stocks), "Version-one transfer save changed.");
        Reject(() => CommodityStocks.Restore(world, saved with { World = new WorldId(Guid.Empty) }));
        Reject(() => CommodityStocks.Restore(world, saved with { Accounts = [source, destination, source] }));
        Reject(() => CommodityStocks.Restore(world, saved with { OpeningBalances = [opening[0], opening[0]] }));
        Reject(() => CommodityStocks.Restore(world, saved with { Transfers = [saved.Transfers[1], saved.Transfers[0]] }));
        Reject(() => CommodityStocks.Restore(world,
            saved with { Transfers = [saved.Transfers[0] with { Quantity = 14 }] }));
        Reject(() => CommodityStocks.Create(world, [new StockAccount(ferry, mill)], []));
        Reject(() => CommodityStocks.Create(world, [new StockAccount(town, guild)], []));
        Check(Snapshot(restored) == Snapshot(stocks), "Invalid restoration mutated an active ledger.");
    }

    private static string Snapshot(CommodityStocks stocks) => JsonSerializer.Serialize(stocks.Capture());

    private static void Reject(Action restore)
    {
        try
        {
            restore();
        }
        catch (InvalidDataException)
        {
            return;
        }
        throw new InvalidOperationException("Invalid stock state was accepted.");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
