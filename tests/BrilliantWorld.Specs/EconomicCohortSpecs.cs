using System.Text.Json;
using BrilliantWorld.Core;

internal static class EconomicCohortSpecs
{
    public static void Run()
    {
        VerifyLaborAndToolCaps();
        VerifyGeneratedRegion();
    }

    private static void VerifyLaborAndToolCaps()
    {
        var worldId = new WorldId(new Guid("a070424a-1730-458b-b7ae-413a895e6122"));
        EntityId Id(int number) => new(worldId, number);
        var town = Id(1);
        var mine = Id(2);
        var owner = Id(3);
        var miner = Id(4);
        var helper = Id(5);
        var firstPick = Id(6);
        var secondPick = Id(7);
        var deposit = Id(8);
        var cohort = Id(9);
        var account = new StockAccount(owner, mine);
        var ore = new CommodityId("base:copper_ore");

        WorldModel NewWorld(bool routeOpen = true) => WorldModel.Restore(new WorldModelState(
            WorldModel.SnapshotVersion, worldId, new ClockState(0), [new(miner, "Miner", town), new(helper, "Helper", mine)],
            [new(town, "Town", owner), new(mine, "Mine")],
            [new(firstPick, "tool:pickaxe", miner, miner, null), new(secondPick, "tool:pickaxe", miner, null, mine)],
            [new(owner, "Aster")], [], [], routeOpen ? [new(town, mine, 2)] : [], []));
        CommodityStocks NewStocks(WorldModel world, long quantity = 0) => CommodityStocks.Create(world,
            [account], quantity == 0 ? [] : [new(account, ore, quantity)],
            [new ResourceDeposit(deposit, mine, owner, ore, 15, 3, 1)]);
        ExtractionCohort Group(int workers = 4, string tool = "tool:pickaxe", int capability = 1) =>
            new(cohort, owner, "copper mining", miner, deposit, account, tool,
                [secondPick, firstPick], workers, capability, LaborPerBatch: 2);

        var world = NewWorld();
        var stocks = NewStocks(world);
        var crew = EconomicCohorts.Create(world, stocks, [Group()]);
        Check(crew.Work(cohort).Status == CohortWorkStatus.NoAccess && stocks.Extractions.Count == 0,
            "A cohort extracted before its lead reached the mine.");
        Check(world.TryApply(miner, new WorldIntent.Move(mine)).Accepted, "The open route did not reach the mine.");
        Check(crew.Work(cohort) is { Status: CohortWorkStatus.Produced, Extraction: { Batches: 2, Output: 4, Waste: 2 } }
            && stocks.Quantity(account, ore) == 4 && stocks.Remaining(deposit) == 9,
            "Two labor batches with available picks did not conserve draw and stock.");

        string checkpoint = JsonSerializer.Serialize(stocks.Capture());
        var restored = WorldModel.LoadSnapshot(world.SaveSnapshot());
        var restoredStocks = CommodityStocks.Restore(restored, JsonSerializer.Deserialize<CommodityStockState>(checkpoint)!);
        var restoredCrew = EconomicCohorts.Create(restored, restoredStocks, crew.Capture());
        Check(crew.Work(cohort).Status == CohortWorkStatus.AlreadyWorked &&
            restoredCrew.Work(cohort).Status == CohortWorkStatus.AlreadyWorked &&
            JsonSerializer.Serialize(restoredStocks.Capture()) == checkpoint,
            "A second shift at the same tick produced stock after restoration.");

        Check(world.TryApply(miner, new WorldIntent.Wait()).Accepted &&
            restored.TryApply(miner, new WorldIntent.Wait()).Accepted, "Could not commit time for the next shift.");
        var next = crew.Work(cohort);
        Check(next.Status == CohortWorkStatus.Produced && next == restoredCrew.Work(cohort) &&
            JsonSerializer.Serialize(restoredStocks.Capture()) == JsonSerializer.Serialize(stocks.Capture()),
            "An independent continuation changed labor output or stock provenance.");

        var fewer = NewWorld();
        var fewerStocks = NewStocks(fewer);
        Check(fewer.TryApply(miner, new WorldIntent.Move(mine)).Accepted, "Could not reach mine in labor comparison.");
        var smaller = EconomicCohorts.Create(fewer, fewerStocks, [Group(workers: 2)]);
        Check(smaller.Work(cohort).Extraction is { Batches: 1, Output: 2 },
            "Smaller labor capacity did not reduce the extracted quantity.");

        var conditions = NewWorld();
        var conditionStocks = NewStocks(conditions);
        Check(conditions.TryApply(miner, new WorldIntent.Move(mine)).Accepted, "Could not set up tool comparison.");
        string before = JsonSerializer.Serialize(conditionStocks.Capture());
        Check(EconomicCohorts.Create(conditions, conditionStocks, [Group(tool: "tool:axe")]).Work(cohort).Status
            == CohortWorkStatus.NoTools &&
            EconomicCohorts.Create(conditions, conditionStocks, [Group(capability: 0)]).Work(cohort).Status
            == CohortWorkStatus.NoLabor && JsonSerializer.Serialize(conditionStocks.Capture()) == before,
            "An unavailable work requirement changed material state.");

        Check(conditions.TryApply(miner, new WorldIntent.HandOver(firstPick, helper)).Accepted,
            "Could not put one pick in another actor's custody.");
        Check(EconomicCohorts.Create(conditions, conditionStocks, [Group()]).Work(cohort).Extraction
            is { Batches: 1, Output: 2 }, "A cohort used a pick held by someone else.");

        var full = NewWorld();
        var fullStocks = NewStocks(full, long.MaxValue);
        Check(full.TryApply(miner, new WorldIntent.Move(mine)).Accepted, "Could not set up capacity comparison.");
        Check(EconomicCohorts.Create(full, fullStocks, [Group()]).Work(cohort).Status
            == CohortWorkStatus.StockRejected && fullStocks.Remaining(deposit) == 15 && fullStocks.Extractions.Count == 0,
            "An overflowing shift used reserves or recorded production.");

        var blocked = NewWorld(routeOpen: false);
        var blockedStocks = NewStocks(blocked);
        Check(!blocked.TryApply(miner, new WorldIntent.Move(mine)).Accepted &&
            EconomicCohorts.Create(blocked, blockedStocks, [Group()]).Work(cohort).Status
            == CohortWorkStatus.NoAccess && blockedStocks.Quantity(account, ore) == 0,
            "A cohort bypassed a closed route.");
        try
        {
            EconomicCohorts.Create(NewWorld(), stocks, [Group()]);
            throw new InvalidOperationException("A same-identity world clone bound to another world's ledger.");
        }
        catch (ArgumentException)
        {
        }
    }

    private static void VerifyGeneratedRegion()
    {
        var region = RegionalGenesis.Generate(317);
        var independent = RegionalGenesis.Generate(317);
        foreach (var map in new[] { region, independent })
            foreach (var town in map.Towns)
                Check(map.World.TryApply(town.Worker.Id, new WorldIntent.Move(town.Worksite.Id)).Accepted,
                    "A genesis-assigned worker could not reach the assigned worksite.");

        var first = EconomicCohorts.ForRegion(region).WorkAll();
        var second = EconomicCohorts.Create(independent.World, independent.Stocks,
            EconomicCohorts.ForRegion(independent).Capture().Reverse()).WorkAll();
        Check(first.Length == 3 && first.All(result => result.Status == CohortWorkStatus.Produced) &&
            first.SequenceEqual(second) && JsonSerializer.Serialize(region.Stocks.Capture())
                == JsonSerializer.Serialize(independent.Stocks.Capture()),
            "The three generated occupations did not produce reproducibly as one regional fixture.");
        foreach (var town in region.Towns)
            Check(region.Stocks.Quantity(town.Stock, town.Deposit.Commodity) > 0,
                "A generated shift failed to supply its assigned local stock account.");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
