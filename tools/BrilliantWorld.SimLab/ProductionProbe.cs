using BrilliantWorld.Core;

namespace BrilliantWorld.SimLab;

internal static class ProductionProbe
{
    public static int Run(string[] args)
    {
        if (args.Length < 2 || args.Length > 3 || !ulong.TryParse(args[1], out ulong seed))
            return Usage();

        var shortage = ProductionShortage.None;
        bool useTinShipment = false;
        if (args.Length == 3)
        {
            switch (args[2])
            {
                case "missing-tin":
                    shortage = ProductionShortage.MissingTin;
                    break;
                case "missing-fuel":
                    shortage = ProductionShortage.MissingFuel;
                    break;
                case "tin-shipment":
                    useTinShipment = true;
                    break;
                case "closed-tin-route":
                    shortage = ProductionShortage.DelayedTinShipment;
                    break;
                default:
                    return Usage();
            }
        }

        RegionalProductionResult result = useTinShipment
            ? RegionalProduction.RunWithTinShipment(seed)
            : RegionalProduction.Run(seed, shortage);
        Console.WriteLine($"Production seed {seed}");
        if (result.TinShipment is { } shipment)
            Console.WriteLine($"Tin shipment: {shipment.Status}, departed at tick {shipment.DepartureTick}, "
                + $"due at tick {shipment.ArrivalDueTick}.");
        if (result.BronzeProduced == 0)
        {
            string reason = result.MissingInput?.Value switch
            {
                "base:tin_ore" => "no tin reached the smithy",
                "base:fuel" => "the smithy ran out of fuel",
                _ => "required inputs unavailable"
            };
            Console.WriteLine($"Bronze stalled: {reason}.");
        }

        Console.WriteLine($"Bronze: {result.BronzeProduced} produced, {result.BronzeConsumed} used for repairs, "
            + $"{result.BronzeRemaining} in stock.");
        return 0;
    }

    private static int Usage()
    {
        Console.Error.WriteLine("Usage: BrilliantWorld.SimLab --production <seed> "
            + "[missing-tin|missing-fuel|tin-shipment|closed-tin-route]");
        return 2;
    }
}
