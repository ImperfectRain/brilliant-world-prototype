using System.Buffers.Binary;

namespace BrilliantWorld.Core;

public enum RegionalTownPurpose { Forestry = 1, CopperMining, TinMining }

public sealed record GeneratedRegionalTown(
    RegionalTownPurpose Purpose, WorldSettlement Settlement, WorldPlace Town, WorldPlace Worksite,
    WorldActor Worker, WorldItem Tool, StockAccount TownStock, StockAccount Stock, ResourceDeposit Deposit)
{
    public StockAccount TransitStock => new(Worker.Id, Worksite.Id);
}

public sealed record RegionalGenesisResult(
    ulong Seed, int Revision, WorldModel World, RegionalGraph Graph, CommodityStocks Stocks,
    IReadOnlyList<GeneratedRegionalTown> Towns);

/// <summary>A small seeded supply region. Purpose slots own identities; named streams own variation.</summary>
public static class RegionalGenesis
{
    public const int Revision = 2;

    private static readonly TownDefinition[] Definitions =
    [
        new(RegionalTownPurpose.Forestry, "forestry", "Rillwood", "Timber grove", "Sawyer", "tool:axe",
            new("base:timber"), 4, 1),
        new(RegionalTownPurpose.CopperMining, "copper", "Copper Reach", "Copper mine", "Copper miner", "tool:pickaxe",
            new("base:copper_ore"), 3, 1),
        new(RegionalTownPurpose.TinMining, "tin", "Tinford", "Tin mine", "Tin miner", "tool:pickaxe",
            new("base:tin_ore"), 4, 2)
    ];

    public static RegionalGenesisResult Generate(ulong seed, IEnumerable<RegionalTownPurpose>? processingOrder = null)
    {
        var definitions = Definitions.ToDictionary(definition => definition.Purpose);
        var order = processingOrder?.ToArray() ?? Definitions.Select(definition => definition.Purpose).ToArray();
        if (order.Length != definitions.Count || order.Distinct().Count() != definitions.Count
            || order.Any(purpose => !definitions.ContainsKey(purpose)))
            throw new ArgumentException("Processing order must contain each of the three town purposes once.",
                nameof(processingOrder));

        WorldId worldId = FixtureWorldId(seed);
        var random = new RandomStreams(seed);
        var towns = new List<GeneratedRegionalTown>();
        var nodes = new List<RegionalNode>();
        var routes = new List<RegionalRoute>();

        foreach (RegionalTownPurpose purpose in order)
        {
            TownDefinition definition = definitions[purpose];
            int slot = (int)purpose * 10;
            EntityId Id(int ordinal) => new(worldId, slot + ordinal);
            string stream = $"regional-genesis/v{Revision}/{definition.Stream}";
            var settlement = new WorldSettlement(Id(1), definition.Name);
            var town = new WorldPlace(Id(2), definition.Name, settlement.Id);
            var worksite = new WorldPlace(Id(3), definition.Worksite, settlement.Id);
            var worker = new WorldActor(Id(4), definition.Worker, town.Id);
            var tool = new WorldItem(Id(6), definition.Tool, worker.Id, worker.Id, null);
            var deposit = new ResourceDeposit(Id(5), worksite.Id, settlement.Id, definition.Commodity,
                (8 + random.NextInt(stream + "/reserve", 13)) * definition.DrawPerBatch,
                definition.DrawPerBatch, definition.WastePerBatch);
            towns.Add(new(purpose, settlement, town, worksite, worker, tool, new(settlement.Id, town.Id),
                new(settlement.Id, worksite.Id), deposit));

            nodes.Add(new(town.Id, random.NextInt(stream + "/town-terrain", 3)));
            nodes.Add(new(worksite.Id, 1 + random.NextInt(stream + "/worksite-terrain", 3)));
            routes.Add(new(town.Id, worksite.Id, 1 + random.NextInt(stream + "/local-route", 3)));
        }

        GeneratedRegionalTown[] orderedTowns = [.. towns.OrderBy(town => town.Purpose)];
        int hubIndex = random.NextInt($"regional-genesis/v{Revision}/road-hub", orderedTowns.Length);
        GeneratedRegionalTown hub = orderedTowns[hubIndex];
        foreach (GeneratedRegionalTown town in orderedTowns)
        {
            if (town.Purpose == hub.Purpose)
                continue;

            string stream = $"regional-genesis/v{Revision}/{definitions[town.Purpose].Stream}/regional-road";
            routes.Add(new(hub.Town.Id, town.Town.Id, 3 + random.NextInt(stream, 6)));
        }

        var graph = new RegionalGraph(worldId, nodes, routes);
        if (orderedTowns.Any(town => graph.FindPath(hub.Town.Id, town.Worksite.Id) is null))
            throw new InvalidOperationException($"Regional genesis seed {seed} did not connect every worksite.");

        WorldModel world = WorldModel.Restore(new(
            WorldModel.SnapshotVersion, worldId, new ClockState(0), [.. orderedTowns.Select(town => town.Worker)],
            [.. orderedTowns.SelectMany(town => new[] { town.Town, town.Worksite })],
            [.. orderedTowns.Select(town => town.Tool)], [.. orderedTowns.Select(town => town.Settlement)],
            [], [], graph.OpenPassages(), []));
        CommodityStocks stocks = CommodityStocks.Create(world,
            orderedTowns.SelectMany(town => new[] { town.TownStock, town.Stock, town.TransitStock }), [],
            orderedTowns.Select(town => town.Deposit), orderedTowns.Select(town => town.TransitStock));
        return new(seed, Revision, world, graph, stocks, Array.AsReadOnly(orderedTowns));
    }

    private static WorldId FixtureWorldId(ulong seed)
    {
        // The seed occupies its own eight bytes. The namespace and revision distinguish this fixture from other worlds.
        Span<byte> bytes = stackalloc byte[16];
        "BWRG"u8.CopyTo(bytes);
        BinaryPrimitives.WriteInt32BigEndian(bytes[4..], Revision);
        BinaryPrimitives.WriteUInt64BigEndian(bytes[8..], seed);
        return new(new Guid(bytes));
    }

    private sealed record TownDefinition(
        RegionalTownPurpose Purpose, string Stream, string Name, string Worksite, string Worker, string Tool,
        CommodityId Commodity, int DrawPerBatch, int WastePerBatch);
}
