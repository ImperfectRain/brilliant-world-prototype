namespace BrilliantWorld.Core;

public enum ProductionShortage { None, MissingTin, MissingFuel, DelayedTinShipment }

/// <summary>Manual shipment proof. Movement has to succeed before its stock delivery is posted.</summary>
public sealed record RegionalDelivery(EntityId Carrier, long DepartedAt, long ArrivedAt,
    IReadOnlyList<EventId> Movement, CommodityTransfer Transfer);

public sealed record RegionalProductionResult(RegionalGenesisResult Region, ProductionShortage Shortage,
    StockAccount Smithy, IReadOnlyList<RegionalDelivery> Deliveries, CommodityProduction FuelBatch,
    CommodityProduction? FuelDiversion, CommodityProduction? BronzeBatch, CommodityProduction? BronzeDemand,
    CommodityId? MissingInput, RegionalShipment? TinShipment)
{
    public long BronzeProduced => BronzeBatch?.Outputs.Single().Quantity ?? 0;
    public long BronzeConsumed => BronzeDemand?.Inputs.Single().Quantity ?? 0;
    public long BronzeRemaining => Region.Stocks.Quantity(Smithy, RegionalProduction.Bronze);
}

/// <summary>The first supply chain, executed against a seeded region using authoritative Core actions.</summary>
public static class RegionalProduction
{
    public static readonly CommodityId Timber = new("base:timber");
    public static readonly CommodityId CopperOre = new("base:copper_ore");
    public static readonly CommodityId TinOre = new("base:tin_ore");
    public static readonly CommodityId Fuel = new("base:fuel");
    public static readonly CommodityId Bronze = new("base:bronze");

    public static RegionalProductionResult Run(ulong seed, ProductionShortage shortage = ProductionShortage.None)
    {
        if (!Enum.IsDefined(shortage))
            throw new ArgumentOutOfRangeException(nameof(shortage));

        return Run(seed, shortage, tinShipment: shortage == ProductionShortage.DelayedTinShipment);
    }

    public static RegionalProductionResult RunWithTinShipment(ulong seed) =>
        Run(seed, ProductionShortage.None, tinShipment: true);

    private static RegionalProductionResult Run(ulong seed, ProductionShortage shortage, bool tinShipment)
    {
        RegionalGenesisResult region = RegionalGenesis.Generate(seed);
        StockAccount smithy = region.Towns.Single(town => town.Purpose == RegionalTownPurpose.CopperMining).TownStock;
        EconomicCohorts cohorts = EconomicCohorts.ForRegion(region);

        // First do an ordinary shift. Output hits worksite stock, never the destination by fiat.
        foreach (GeneratedRegionalTown town in region.Towns)
            MoveAlongRoute(region, town.Worker.Id, town.Worksite.Id);
        if (cohorts.WorkAll().Any(work => work.Status != CohortWorkStatus.Produced))
            throw new InvalidOperationException("Every supply worksite must complete its first extraction shift.");

        var deliveries = new List<RegionalDelivery>(region.Towns.Count);
        RegionalShipment? shipment = null;
        foreach (GeneratedRegionalTown town in region.Towns)
        {
            if (shortage == ProductionShortage.MissingTin && town.Purpose == RegionalTownPurpose.TinMining)
                continue; // Its extracted ore stays at the worksite.

            long amount = region.Stocks.Quantity(town.Stock, town.Deposit.Commodity);
            if (tinShipment && town.Purpose == RegionalTownPurpose.TinMining)
            {
                shipment = DispatchTin(region, town, smithy, amount,
                    closeRoute: shortage == ProductionShortage.DelayedTinShipment);
                continue;
            }

            long departure = region.World.Tick;
            IReadOnlyList<EventId> movement = MoveAlongRoute(region, town.Worker.Id, smithy.Location);
            if (!region.Stocks.TryTransfer(town.Deposit.Commodity, town.Stock, smithy, amount, out var transfer)
                || transfer is not { } delivered)
                throw new InvalidOperationException($"Failed stock delivery from {town.Worksite.Name}.");
            deliveries.Add(new(town.Worker.Id, departure, region.World.Tick, movement, delivered));
        }

        CommodityProduction fuelBatch = ProduceRequired(region.Stocks, smithy, "base:make-fuel",
            [new(Timber, 2)], [new(Fuel, 1)]);
        CommodityProduction? diversion = shortage == ProductionShortage.MissingFuel
            ? ProduceRequired(region.Stocks, smithy, "base:heat-workshop", [new(Fuel, 1)], [])
            : null;

        CommodityAmount[] required = [new(CopperOre, 2), new(TinOre, 1), new(Fuel, 1)];
        CommodityId? missingInput = null;
        foreach (CommodityAmount input in required)
        {
            if (region.Stocks.Quantity(smithy, input.Commodity) >= input.Quantity)
                continue;
            missingInput = input.Commodity;
            break;
        }

        bool smelted = region.Stocks.TryProduce(smithy, "base:smelt-bronze", required,
            [new(Bronze, 3)], out var bronzeBatch);
        if (smelted != (missingInput is null))
            throw new InvalidOperationException("The foundry result disagreed with the committed input stock.");

        CommodityProduction? repairDemand = smelted
            ? ProduceRequired(region.Stocks, smithy, "base:repair-tools", [new(Bronze, 1)], [])
            : null;
        return new(region, shortage, smithy, deliveries.AsReadOnly(), fuelBatch, diversion,
            bronzeBatch, repairDemand, missingInput, shipment);
    }

    private static RegionalShipment DispatchTin(RegionalGenesisResult region, GeneratedRegionalTown town,
        StockAccount smithy, long amount, bool closeRoute)
    {
        var shipments = new RegionalShipments(region.World, region.Stocks);
        if (!shipments.TryDispatch(region.Graph, town.Stock, town.TransitStock, smithy, TinOre, amount,
                out var departed) || departed is null)
            throw new InvalidOperationException("Expected tin to depart along the open route.");

        if (shipments.TryArrive(region.Graph, departed.Id))
            throw new InvalidOperationException("The tin reached its destination before the scheduled arrival.");

        while (region.World.Tick < departed.ArrivalDueTick)
            if (!region.World.TryApply(town.Worker.Id, new WorldIntent.Wait()).Accepted)
                throw new InvalidOperationException("Could not advance the committed shipment clock.");

        RegionalGraph graph = closeRoute
            ? region.Graph.WithRouteOpen(town.Town.Id, town.Worksite.Id, false)
            : region.Graph;
        if (shipments.TryArrive(graph, departed.Id) == closeRoute)
            throw new InvalidOperationException("The arrival disagreed with regional route availability.");
        return shipments.Shipment(departed.Id);
    }

    private static IReadOnlyList<EventId> MoveAlongRoute(RegionalGenesisResult region, EntityId actor, EntityId to)
    {
        EntityId from = region.World.Actor(actor).Place;
        RegionalPath path = region.Graph.FindPath(from, to)
            ?? throw new InvalidOperationException($"No route from {from.LocalId} to {to.LocalId}.");
        var moves = new List<EventId>(path.Nodes.Count - 1);
        foreach (EntityId next in path.Nodes.Skip(1))
        {
            WorldActionResult action = region.World.TryApply(actor, new WorldIntent.Move(next));
            if (!action.Accepted || action.Trace is not { } trace)
                throw new InvalidOperationException($"The world rejected an open regional path to {next.LocalId}.");
            moves.Add(trace.Event.Id);
        }
        return moves.AsReadOnly();
    }

    private static CommodityProduction ProduceRequired(CommodityStocks stocks, StockAccount account, string recipe,
        IReadOnlyList<CommodityAmount> inputs, IReadOnlyList<CommodityAmount> outputs)
    {
        if (!stocks.TryProduce(account, recipe, inputs, outputs, out var batch) || batch is not { } production)
            throw new InvalidOperationException($"The expected production step failed: {recipe}.");
        return production;
    }
}
