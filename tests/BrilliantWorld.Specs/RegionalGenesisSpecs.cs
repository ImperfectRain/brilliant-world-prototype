using System.Text.Json;
using BrilliantWorld.Core;

internal static class RegionalGenesisSpecs
{
    public static void Run()
    {
        var first = RegionalGenesis.Generate(42);
        var reordered = RegionalGenesis.Generate(42,
            [RegionalTownPurpose.TinMining, RegionalTownPurpose.Forestry, RegionalTownPurpose.CopperMining]);
        Check(first.Revision == 2 && first.Seed == 42 && first.Towns.Count == 3,
            "Genesis returned the wrong revision, seed or town count.");
        Check(first.Towns.SequenceEqual(reordered.Towns)
            && first.World.SaveSnapshot() == reordered.World.SaveSnapshot()
            && JsonSerializer.Serialize(first.Stocks.Capture()) == JsonSerializer.Serialize(reordered.Stocks.Capture()),
            "Reordering generation changed identities, topology or stock.");
        Check(first.Towns.Select(town => town.Deposit.Commodity.Value)
            .SequenceEqual(["base:timber", "base:copper_ore", "base:tin_ore"]),
            "The three towns do not provide distinct supply roles.");
        Check(first.Towns.All(town => first.World.Item(town.Tool.Id).Holder == town.Worker.Id
            && first.Stocks.Quantity(town.Stock, town.Deposit.Commodity) == 0
            && first.Stocks.Quantity(town.TownStock, town.Deposit.Commodity) == 0),
            "The fixture omitted required tool custody or generated free extracted stock.");

        var second = RegionalGenesis.Generate(43);
        Check(first.World.World != second.World.World
            && first.Towns.Select(town => town.Settlement.Id.LocalId)
                .SequenceEqual(second.Towns.Select(town => town.Settlement.Id.LocalId))
            && (!first.Graph.OpenPassages().Select(LocalRoute).SequenceEqual(second.Graph.OpenPassages().Select(LocalRoute))
                || !first.Towns.Select(town => town.Deposit.OpeningReserve)
                    .SequenceEqual(second.Towns.Select(town => town.Deposit.OpeningReserve))),
            "Changing the seed must vary geography or supply without shifting purpose-slot ordinals.");

        GeneratedRegionalTown lumber = first.Towns[0];
        GeneratedRegionalTown copper = first.Towns[1];
        RegionalPath supplyRoute = first.Graph.FindPath(lumber.Town.Id, copper.Worksite.Id)
            ?? throw new InvalidOperationException("A neighboring supply settlement is unreachable.");
        EntityId blockedHop = supplyRoute.Nodes[1];
        RegionalGraph blocked = reordered.Graph.WithRouteOpen(lumber.Town.Id, blockedHop, false);
        WorldModel blockedWorld = WorldModel.Restore(reordered.World.Capture() with { Passages = blocked.OpenPassages() });
        CommodityStocks blockedStocks = CommodityStocks.Restore(blockedWorld, reordered.Stocks.Capture());
        Check(blocked.FindPath(lumber.Town.Id, copper.Worksite.Id) is null
            && !blockedWorld.TryApply(lumber.Worker.Id, new WorldIntent.Move(blockedHop)).Accepted
            && !blockedStocks.TryExtract(lumber.Worker.Id, copper.Deposit.Id, copper.Stock, 1, out _)
            && blockedWorld.Tick == 0 && blockedStocks.Remaining(copper.Deposit.Id) == copper.Deposit.OpeningReserve,
            "A blocked supply route allowed a remote extraction or changed authoritative state.");

        foreach (EntityId destination in supplyRoute.Nodes.Skip(1))
            Check(first.World.TryApply(lumber.Worker.Id, new WorldIntent.Move(destination)).Accepted,
                "The generated route was rejected by authoritative movement.");
        Check(first.World.Tick == supplyRoute.Duration, "Generated travel did not match route cost.");
        Check(first.World.TryApply(copper.Worker.Id, new WorldIntent.Move(copper.Worksite.Id)).Accepted
            && first.Stocks.TryExtract(copper.Worker.Id, copper.Deposit.Id, copper.Stock, 1, out var extraction)
            && extraction is { Draw: 3, Output: 2, Waste: 1 }
            && first.Stocks.Quantity(copper.Stock, copper.Deposit.Commodity) == 2,
            "Generated travel, real extraction and stock failed to agree.");

        RejectInvalidOrder();
    }

    private static (int From, int To, long Duration) LocalRoute(LocalPassage passage) =>
        (passage.From.LocalId, passage.To.LocalId, passage.Duration);

    private static void RejectInvalidOrder()
    {
        try
        {
            RegionalGenesis.Generate(42,
                [RegionalTownPurpose.Forestry, RegionalTownPurpose.Forestry, RegionalTownPurpose.TinMining]);
        }
        catch (ArgumentException)
        {
            return;
        }
        throw new InvalidOperationException("Genesis accepted duplicate town purposes.");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
