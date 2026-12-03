using BrilliantWorld.Core;

namespace BrilliantWorld.SimLab;

internal static class RegionalProbe
{
    public static int Run(ulong seed)
    {
        RegionalGenesisResult region = RegionalGenesis.Generate(seed);
        EconomicCohorts cohorts = EconomicCohorts.ForRegion(region);
        Console.WriteLine($"Region seed {region.Seed}, generation revision {region.Revision}");
        foreach (GeneratedRegionalTown town in region.Towns)
        {
            RegionalPath path = region.Graph.FindPath(town.Town.Id, town.Worksite.Id)
                ?? throw new InvalidOperationException($"No route to {town.Worksite.Name}.");
            foreach (EntityId next in path.Nodes.Skip(1))
                if (!region.World.TryApply(town.Worker.Id, new WorldIntent.Move(next)).Accepted)
                    throw new InvalidOperationException($"Cannot follow the route to {town.Worksite.Name}.");
        }

        foreach (CohortWorkResult work in cohorts.WorkAll())
        {
            if (work.Extraction is not { } extraction)
            {
                Console.Error.WriteLine($"Cohort {work.Cohort.LocalId}: {work.Status}.");
                return 1;
            }

            GeneratedRegionalTown town = region.Towns.Single(town => town.Deposit.Id == extraction.Deposit);
            long remaining = region.Stocks.Remaining(extraction.Deposit);
            Console.WriteLine($"{town.Settlement.Name} | {extraction.Commodity.Value}: {extraction.Output} stocked, "
                + $"{extraction.Waste} waste, {remaining} reserves left");
        }

        return 0;
    }
}
