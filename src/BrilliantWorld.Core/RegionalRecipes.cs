namespace BrilliantWorld.Core;

/// <summary>The bounded regional supply recipes used by both the production proof and management.</summary>
internal static class RegionalRecipes
{
    private static readonly CommodityAmount[] FuelInputs = [new(RegionalProduction.Timber, 2)];
    private static readonly CommodityAmount[] FuelOutputs = [new(RegionalProduction.Fuel, 1)];
    private static readonly CommodityAmount[] BronzeInputs =
        [new(RegionalProduction.CopperOre, 2), new(RegionalProduction.TinOre, 1), new(RegionalProduction.Fuel, 1)];
    private static readonly CommodityAmount[] BronzeOutputs = [new(RegionalProduction.Bronze, 3)];
    private static readonly CommodityAmount[] RepairInputs = [new(RegionalProduction.Bronze, 1)];

    internal static bool TryMakeFuel(CommodityStocks stocks, StockAccount smithy, out CommodityProduction? batch) =>
        stocks.TryProduce(smithy, "base:make-fuel", FuelInputs, FuelOutputs, out batch);

    internal static bool TrySmelt(CommodityStocks stocks, StockAccount smithy, out CommodityProduction? batch,
        out CommodityId? missingInput)
    {
        missingInput = null;
        foreach (CommodityAmount input in BronzeInputs)
        {
            if (stocks.Quantity(smithy, input.Commodity) >= input.Quantity)
                continue;

            missingInput = input.Commodity;
            break;
        }

        bool produced = stocks.TryProduce(smithy, "base:smelt-bronze", BronzeInputs, BronzeOutputs, out batch);
        if (produced != (missingInput is null))
            throw new InvalidOperationException("The foundry result disagreed with the committed input stock.");
        return produced;
    }

    internal static bool TryRepair(CommodityStocks stocks, StockAccount smithy, out CommodityProduction? batch) =>
        stocks.TryProduce(smithy, "base:repair-tools", RepairInputs, [], out batch);
}
