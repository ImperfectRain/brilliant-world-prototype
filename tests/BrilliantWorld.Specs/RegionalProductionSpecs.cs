using System.Text.Json;
using BrilliantWorld.Core;

internal static class RegionalProductionSpecs
{
    public static void Run()
    {
        foreach (ulong seed in new ulong[] { 0, 42, 43, ulong.MaxValue })
        {
            VerifyRun(RegionalProduction.Run(seed, ProductionShortage.None));
            VerifyRun(RegionalProduction.Run(seed, ProductionShortage.MissingTin));
            VerifyRun(RegionalProduction.Run(seed, ProductionShortage.MissingFuel));
        }

        var normal = RegionalProduction.Run(42);
        var missingTin = RegionalProduction.Run(42, ProductionShortage.MissingTin);
        var missingFuel = RegionalProduction.Run(42, ProductionShortage.MissingFuel);
        Check(normal.Region.Stocks.Extractions.SequenceEqual(missingTin.Region.Stocks.Extractions)
            && normal.Region.Stocks.Extractions.SequenceEqual(missingFuel.Region.Stocks.Extractions),
            "Counterfactual altered which materials were extracted.");
        Check(normal.Deliveries.SequenceEqual(missingFuel.Deliveries, RegionalDeliveryComparer.Instance),
            "Fuel demand altered upstream deliveries.");

        var replay = RegionalProduction.Run(42);
        string stockJson = JsonSerializer.Serialize(normal.Region.Stocks.Capture());
        Check(normal.Region.World.SaveSnapshot() == replay.Region.World.SaveSnapshot()
            && stockJson == JsonSerializer.Serialize(replay.Region.Stocks.Capture()),
            "Identical seed and production inputs diverged.");

        var restoredWorld = WorldModel.LoadSnapshot(normal.Region.World.SaveSnapshot());
        var restoredStock = CommodityStocks.Restore(restoredWorld,
            JsonSerializer.Deserialize<CommodityStockState>(stockJson)!);
        Check(JsonSerializer.Serialize(restoredStock.Capture()) == stockJson,
            "Production/sink records changed after world and stock restore.");
        Check(restoredStock.TryProduce(normal.Smithy, "base:repair-tools",
            [new(RegionalProduction.Bronze, 1)], [], out _)
            && restoredStock.Quantity(normal.Smithy, RegionalProduction.Bronze) == 1,
            "Restored ledger could not continue after demand.");
        VerifyShipmentImpact();
    }

    private static void VerifyShipmentImpact()
    {
        foreach (ulong seed in new ulong[] { 42, 43 })
        {
            RegionalProductionResult arrived = RegionalProduction.RunWithTinShipment(seed);
            RegionalProductionResult blocked = RegionalProduction.Run(seed, ProductionShortage.DelayedTinShipment);
            var tin = RegionalProduction.TinOre;
            var arrivedTown = arrived.Region.Towns.Single(town => town.Purpose == RegionalTownPurpose.TinMining);
            var blockedTown = blocked.Region.Towns.Single(town => town.Purpose == RegionalTownPurpose.TinMining);
            Check(arrived.TinShipment is { } onTime && blocked.TinShipment is { } delayed
                && onTime.DepartureTick == delayed.DepartureTick
                && onTime.ArrivalDueTick == delayed.ArrivalDueTick
                && arrived.Region.World.Tick >= onTime.ArrivalDueTick
                && blocked.Region.World.Tick >= delayed.ArrivalDueTick,
                "The route shock altered an upstream action or bypassed the shipment clock.");
            Check(arrived.BronzeProduced == 3 && arrived.BronzeRemaining == 2 && arrived.MissingInput is null
                && arrived.Region.Stocks.Quantity(arrivedTown.TransitStock, tin) == 0
                && arrived.Region.Stocks.Quantity(arrived.Smithy, tin) == 1,
                "An arriving tin shipment failed to supply bronze and repair demand.");
            Check(blocked.BronzeProduced == 0 && blocked.MissingInput == tin
                && blocked.Region.Stocks.Quantity(blockedTown.Stock, tin) == 0
                && blocked.Region.Stocks.Quantity(blockedTown.TransitStock, tin) == 2
                && blocked.Region.Stocks.Quantity(blocked.Smithy, tin) == 0,
                "Closing the booked route failed to strand real tin in transit.");
        }
    }

    private static void VerifyRun(RegionalProductionResult result)
    {
        RegionalGenesisResult region = result.Region;
        CommodityStocks stocks = region.Stocks;
        StockAccount smithy = result.Smithy;
        CommodityId timber = RegionalProduction.Timber;
        CommodityId copper = RegionalProduction.CopperOre;
        CommodityId tin = RegionalProduction.TinOre;
        CommodityId fuel = RegionalProduction.Fuel;
        CommodityId bronze = RegionalProduction.Bronze;

        Check(stocks.Extractions.Count == 3 && region.Towns.Count == 3
            && stocks.Quantity(smithy, timber) == 1 && result.FuelBatch.Inputs.Single().Quantity == 2,
            "Production did not use three real shifts and actual timber.");
        Check(result.Deliveries.Count == (result.Shortage == ProductionShortage.MissingTin ? 2 : 3),
            "Unexpected number of actual deliveries.");
        foreach (RegionalDelivery delivery in result.Deliveries)
        {
            RegionalPath path = region.Graph.FindPath(delivery.Transfer.Source.Location, smithy.Location)
                ?? throw new InvalidOperationException("Delivery has no route.");
            WorldActionTrace[] moves = region.World.Capture().Traces
                .Where(trace => delivery.Movement.Contains(trace.Event.Id)).ToArray();
            Check(delivery.Transfer.Destination == smithy && moves.Length == path.Nodes.Count - 1
                && moves.All(trace => trace.Event.Actor == delivery.Carrier && trace.Event.Kind == WorldEventKind.Moved)
                && moves.Select(trace => trace.Event.Location!.Value).SequenceEqual(path.Nodes.Skip(1))
                && moves[0].StartedAt == delivery.DepartedAt && moves[^1].Event.Tick == delivery.ArrivedAt
                && delivery.ArrivedAt - delivery.DepartedAt == path.Duration,
                "Delivery stock lacked physical movement to its destination.");
        }

        if (result.Shortage == ProductionShortage.None)
        {
            Check(result.MissingInput is null && result.BronzeProduced == 3 && result.BronzeConsumed == 1
                && result.BronzeRemaining == 2 && result.BronzeDemand is { Recipe: "base:repair-tools" },
                "Baseline did not produce and consume actual bronze.");
            Check(stocks.Quantity(smithy, copper) == 0 && stocks.Quantity(smithy, tin) == 1
                && stocks.Quantity(smithy, fuel) == 0, "Baseline metallurgy did not debit every reagent.");
        }
        else
        {
            Check(result.BronzeProduced == 0 && result.BronzeConsumed == 0 && result.BronzeRemaining == 0
                && result.BronzeDemand is null && stocks.Quantity(smithy, copper) == 2,
                "Failed smelt mutated unrelated inputs or supplied demand.");
            if (result.Shortage == ProductionShortage.MissingTin)
            {
                GeneratedRegionalTown tinTown = region.Towns.Single(town => town.Purpose == RegionalTownPurpose.TinMining);
                Check(result.MissingInput == tin && stocks.Quantity(tinTown.Stock, tin) == 2
                    && stocks.Quantity(smithy, tin) == 0 && stocks.Quantity(smithy, fuel) == 1,
                    "Tin blockade removed ore from its source or burned unrelated fuel.");
            }
            else
            {
                Check(result.MissingInput == fuel && result.FuelDiversion is { Recipe: "base:heat-workshop" }
                    && stocks.Quantity(smithy, tin) == 2 && stocks.Quantity(smithy, fuel) == 0,
                    "Competing demand did not consume the fuel independently of ore.");
            }
        }

        CommodityStockState state = stocks.Capture();
        foreach (CommodityId commodity in new[] { timber, copper, tin, fuel, bronze })
        {
            long accounting = state.OpeningBalances.Where(balance => balance.Commodity == commodity).Sum(balance => balance.Quantity)
                + stocks.Extractions.Where(extraction => extraction.Commodity == commodity).Sum(extraction => extraction.Output)
                + stocks.Productions.SelectMany(production => production.Outputs)
                    .Where(output => output.Commodity == commodity).Sum(output => output.Quantity)
                - stocks.Productions.SelectMany(production => production.Inputs)
                    .Where(input => input.Commodity == commodity).Sum(input => input.Quantity);
            Check(accounting == state.Accounts.Sum(account => stocks.Quantity(account, commodity)),
                $"Unreconciled stock for {commodity.Value}.");
        }
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private sealed class RegionalDeliveryComparer : IEqualityComparer<RegionalDelivery>
    {
        internal static readonly RegionalDeliveryComparer Instance = new();

        public bool Equals(RegionalDelivery? x, RegionalDelivery? y) =>
            ReferenceEquals(x, y) || x is not null && y is not null
            && x.Carrier == y.Carrier && x.DepartedAt == y.DepartedAt && x.ArrivedAt == y.ArrivedAt
            && x.Transfer == y.Transfer && x.Movement.SequenceEqual(y.Movement);

        public int GetHashCode(RegionalDelivery obj) => HashCode.Combine(obj.Carrier, obj.DepartedAt, obj.ArrivedAt, obj.Transfer);
    }
}
