using System.Text.Json;
using BrilliantWorld.Core;

internal static class InstitutionalAccessSpecs
{
    public static void Run()
    {
        RegionalGenesisResult region = RegionalGenesis.Generate(42);
        GeneratedRegionalTown tin = region.Towns.Single(town => town.Purpose == RegionalTownPurpose.TinMining);
        GeneratedRegionalTown copper = region.Towns.Single(town => town.Purpose == RegionalTownPurpose.CopperMining);
        CommodityId ore = tin.Deposit.Commodity;
        EntityId controller = copper.Settlement.Id;
        var policy = new InstitutionalAccess(region.World, controller, tin.Worksite.Id, tin.Town.Id);
        var shipments = new RegionalShipments(region.World, region.Stocks, policy);
        Check(policy.Permitted && policy.ControllerName == copper.Settlement.Name && policy.LatestDecision is null,
            "A registered controller did not start with the configured rule.");

        Check(region.World.TryApply(tin.Worker.Id, new WorldIntent.Move(tin.Worksite.Id)).Accepted
            && region.Stocks.TryExtract(tin.Worker.Id, tin.Deposit.Id, tin.Stock, 1, out _),
            "The worksite could not prepare a real shipment.");
        long quantity = region.Stocks.Quantity(tin.Stock, ore);
        Check(quantity > 0 && !policy.TrySetPermit(tin.Worker.Id, false)
            && !policy.TrySetPermit(tin.Settlement.Id, false) && !policy.TrySetPermit(controller, true)
            && policy.Decisions.Count == 0, "An unauthorized or unchanged permit wrote a decision.");

        string stockBefore = JsonSerializer.Serialize(region.Stocks.Capture());
        string worldBefore = region.World.SaveSnapshot();
        Check(policy.TrySetPermit(controller, false)
            && policy.LatestDecision == new InstitutionalAccessDecision(1, region.World.Tick, controller, false)
            && !policy.Permitted, "The denial did not preserve its author and tick.");
        Check(!shipments.TryDispatch(region.Graph, tin.Stock, tin.TransitStock, copper.TownStock, ore, quantity, out var denied)
            && denied is null
            && JsonSerializer.Serialize(region.Stocks.Capture()) == stockBefore
            && region.World.SaveSnapshot() == worldBefore, "Denied outbound access changed stock, escrow or time.");

        var inventedRoute = new RegionalGraph(region.World.World,
            [new(tin.Worksite.Id), new(copper.Town.Id)], [new(tin.Worksite.Id, copper.Town.Id, 1)]);
        Check(!shipments.TryDispatch(inventedRoute, tin.Stock, tin.TransitStock, copper.TownStock, ore, quantity, out _)
            && JsonSerializer.Serialize(region.Stocks.Capture()) == stockBefore,
            "A route outside the existing topology bypassed the controlled link.");

        Check(region.World.TryApply(tin.Worker.Id, new WorldIntent.Wait()).Accepted
            && policy.TrySetPermit(controller, true) && policy.Permitted
            && policy.Decisions.SequenceEqual(new[]
            {
                new InstitutionalAccessDecision(1, region.World.Tick - 1, controller, false),
                new InstitutionalAccessDecision(2, region.World.Tick, controller, true)
            }), "The grant did not preserve the earlier denial or advance the decision tick.");

        Check(shipments.TryDispatch(region.Graph, tin.Stock, tin.TransitStock, copper.TownStock, ore, quantity,
                  out var departed) && departed is not null && region.Stocks.Quantity(tin.Stock, ore) == 0
            && region.Stocks.Quantity(tin.TransitStock, ore) == quantity,
            "Granted access did not depart with actual worksite stock.");
        while (region.World.Tick < departed!.ArrivalDueTick)
            Check(region.World.TryApply(tin.Worker.Id, new WorldIntent.Wait()).Accepted, "Could not reach arrival time.");

        Check(shipments.TryArrive(region.Graph, departed.Id)
            && region.Stocks.Quantity(tin.TransitStock, ore) == 0
            && region.Stocks.Quantity(copper.TownStock, ore) == quantity,
            "Grant did not lead to real delivered supply.");

        WorldModel clone = WorldModel.LoadSnapshot(region.World.SaveSnapshot());
        CommodityStocks clonedStock = CommodityStocks.Restore(clone, region.Stocks.Capture());
        ExpectArgument(() => new RegionalShipments(clone, clonedStock, policy));
        ExpectArgument(() => new InstitutionalAccess(region.World, tin.Worker.Id, tin.Worksite.Id, tin.Town.Id));
        ExpectArgument(() => new InstitutionalAccess(region.World, controller, tin.Worksite.Id, copper.Town.Id));
    }

    private static void ExpectArgument(Action apply)
    {
        try
        {
            apply();
        }
        catch (ArgumentException)
        {
            return;
        }
        throw new InvalidOperationException("Invalid route authority was accepted.");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
