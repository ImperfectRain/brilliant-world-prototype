using System.Text.Json;
using BrilliantWorld.Core;

internal static class CommodityProductionSpecs
{
    public static void Run()
    {
        var id = new WorldId(new Guid("658bdc57-50f9-46b3-b243-4018dbebc5f2"));
        var settlement = new EntityId(id, 1);
        var foundry = new EntityId(id, 2);
        var ferry = new EntityId(id, 3);
        var worker = new EntityId(id, 4);
        var deposit = new EntityId(id, 5);
        var world = WorldModel.Restore(new(WorldModel.SnapshotVersion, id, new ClockState(0),
            [new(worker, "Smith", foundry)], [new(foundry, "Foundry", settlement), new(ferry, "Ferry", settlement)],
            [], [new(settlement, "Hearth")], [], [], [new(foundry, ferry, 4)], []));
        var source = new StockAccount(settlement, foundry);
        var destination = new StockAccount(settlement, ferry);
        var copper = new CommodityId("base:copper_ore");
        var tin = new CommodityId("base:tin_ore");
        var fuel = new CommodityId("base:fuel");
        var waste = new CommodityId("base:slag");
        var bronze = new CommodityId("base:bronze");
        CommodityBalance[] opening =
        [
            new(source, copper, 8), new(source, fuel, 2), new(destination, tin, 2),
            new(source, waste, long.MaxValue)
        ];
        var stock = CommodityStocks.Create(world, [source, destination], opening,
            [new(deposit, foundry, settlement, tin, 4, 3, 1)]);
        CommodityAmount[] inputs = [new(tin, 2), new(copper, 3), new(fuel, 1)];
        CommodityAmount[] outputs = [new(bronze, 3)];
        string untouched = Snapshot(stock);
        Check(!stock.TryProduce(source, "base:bronze", inputs, outputs, out var rejected) && rejected is null,
            "Missing tin did not block production.");
        Check(!stock.TryProduce(source, "base:free", [], outputs, out _)
            && !stock.TryProduce(source, "invalid identifier", [new(copper, 1)], outputs, out _)
            && !stock.TryProduce(source, "base:duplicate", [new(copper, 1), new(copper, 1)], outputs, out _)
            && !stock.TryProduce(source, "base:wrong-output", [new(copper, 1)], [new(waste, 0)], out _)
            && !stock.TryProduce(source, "base:overflow", [new(copper, 1)], [new(bronze, 1), new(waste, 1)], out _)
            && Snapshot(stock) == untouched, "Rejected production changed stock, sequence or provenance.");

        Check(stock.TryTransfer(tin, destination, source, 2, out var transfer) && transfer!.Value.Sequence == 1,
            "Transfer setup failed.");
        Check(world.TryApply(worker, new WorldIntent.Wait()).Accepted
            && stock.TryExtract(worker, deposit, source, 1, out var extraction)
            && extraction!.Value.Sequence == 2 && extraction.Value.Tick == 1,
            "Extraction setup failed.");
        Check(stock.TryProduce(source, "base:bronze", inputs, outputs, out var output)
            && output is { Sequence: 3, Tick: 1, Account: var account } && account == source
            && output.Value.Inputs.Select(amount => amount.Commodity.Value).SequenceEqual(
                new[] { "base:copper_ore", "base:fuel", "base:tin_ore" }),
            "Production did not record its shared sequence, clock and canonical inputs.");
        inputs[0] = new(tin, 99);
        outputs[0] = new(bronze, 99);
        Check(output.GetValueOrDefault().Outputs.Single().Quantity == 3 && stock.Quantity(source, tin) == 2
            && stock.Quantity(source, copper) == 5 && stock.Quantity(source, fuel) == 1
            && stock.Quantity(source, bronze) == 3, "Production failed to consume/add the recorded amounts.");

        Check(world.TryApply(worker, new WorldIntent.Move(ferry)).Accepted
            && stock.TryProduce(source, "base:demand", [new(bronze, 2)], [], out var demand)
            && demand is { Sequence: 4, Tick: 5 } && demand.Value.Outputs.IsEmpty
            && stock.Quantity(source, bronze) == 1, "Demand did not record a sequenced sink.");
        Check(stock.TryProduce(source, "base:overlap", [new(waste, 1)], [new(waste, 1)], out _)
            && stock.Quantity(source, waste) == long.MaxValue, "Consumption should free capacity before output.");
        Check(stock.TryTransfer(bronze, source, destination, 1, out var finalTransfer)
            && finalTransfer!.Value.Sequence == 6, "Production did not share the transfer sequence.");

        string savedJson = Snapshot(stock);
        CommodityStockState state = JsonSerializer.Deserialize<CommodityStockState>(savedJson)!;
        var restored = CommodityStocks.Restore(WorldModel.LoadSnapshot(world.SaveSnapshot()), state);
        Check(Snapshot(restored) == savedJson && restored.Quantity(destination, bronze) == 1
            && restored.Remaining(deposit) == 1, "Production/extraction/transfer order did not survive restore.");
        var productions = state.Productions!;
        Reject(() => CommodityStocks.Restore(world, state with { Version = 2 }));
        Reject(() => CommodityStocks.Restore(world, state with { Productions = null }));
        Reject(() => CommodityStocks.Restore(world,
            state with { Productions = [productions[0] with { Tick = 0 }, .. productions.Skip(1)] }));
        Reject(() => CommodityStocks.Restore(world,
            state with { Productions = [productions[0] with { Tick = 2 }, .. productions.Skip(1)] }));
        Reject(() => CommodityStocks.Restore(world,
            state with { Productions = [productions[0] with { Inputs = [new(tin, 99)] }, .. productions.Skip(1)] }));
        Reject(() => CommodityStocks.Restore(world,
            state with { Productions = [productions[0] with { Sequence = 2 }, .. productions.Skip(1)] }));
        Check(Snapshot(stock) == savedJson, "Failed restore mutated the live stock ledger.");

        CommodityStockState beforeProduction = state with
        {
            Version = 2, Productions = null, Transfers = [state.Transfers[0]]
        };
        var versionTwo = CommodityStocks.Restore(world, beforeProduction);
        Check(versionTwo.Quantity(source, tin) == 4 && versionTwo.Productions.Count == 0
            && versionTwo.Remaining(deposit) == 1, "Version-two stock snapshot did not migrate safely.");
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
        throw new InvalidOperationException("Invalid production snapshot was accepted.");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
