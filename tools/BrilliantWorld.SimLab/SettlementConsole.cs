using BrilliantWorld.Core;

namespace BrilliantWorld.SimLab;

internal static class SettlementConsole
{
    public static int Run(string[] args)
    {
        ulong seed = 42;
        int index = 1;
        if (index < args.Length && args[index] != "--slot" && !ulong.TryParse(args[index++], out seed))
            return Usage();
        if (index < args.Length && (args.Length != index + 2 || args[index] != "--slot"
            || string.IsNullOrWhiteSpace(args[index + 1]) || args[index + 1].StartsWith("--", StringComparison.Ordinal)))
            return Usage();

        var session = SettlementSession.Start(seed);
        SnapshotSlotStore<SettlementSession>? slot = null;
        bool recovered = false;
        if (index < args.Length)
        {
            try
            {
                slot = new(args[index + 1], SettlementSession.Load);
                if (slot.Exists)
                {
                    var loaded = slot.Load();
                    session = loaded.Value;
                    recovered = loaded.RecoveredFromBackup;
                    Console.WriteLine(recovered ? "Recovered the backup. Use s <new-path> to save a new slot."
                        : "Loaded the settlement.");
                }
            }
            catch (Exception error) when (IsSlotError(error))
            {
                Console.Error.WriteLine($"Cannot open settlement slot: {error.Message}");
                return 1;
            }
        }

        Console.WriteLine("Manage the tin permit and advance a turn to see deliveries and smithy output.");
        while (true)
        {
            Print(session.View());
            Console.Write("allow | deny | advance | s [new-path] | q > ");
            string? input = Console.ReadLine()?.Trim();
            if (input is null || input.Equals("q", StringComparison.OrdinalIgnoreCase))
                return 0;

            SettlementCommand? command = input.ToLowerInvariant() switch
            {
                "allow" => SettlementCommand.AllowTin,
                "deny" => SettlementCommand.DenyTin,
                "advance" => SettlementCommand.Advance,
                _ => null
            };
            if (command is { } submitted)
            {
                if (!session.TryApply(submitted))
                    Console.WriteLine("No change. The decision is already in effect or the session is at its limit.");
                continue;
            }

            if (input.Equals("s", StringComparison.OrdinalIgnoreCase)
                || input.StartsWith("s ", StringComparison.OrdinalIgnoreCase))
            {
                string? newPath = input.Length > 1 ? input[2..].Trim() : null;
                if (newPath is null && (slot is null || recovered))
                {
                    Console.WriteLine("Use s <new-path> to save this settlement.");
                    continue;
                }

                try
                {
                    var target = newPath is null ? slot! : new SnapshotSlotStore<SettlementSession>(newPath, SettlementSession.Load);
                    if (newPath is not null && target.Exists)
                    {
                        Console.WriteLine("That slot already exists. Choose a new path.");
                        continue;
                    }
                    target.Save(session.Save());
                    slot = target;
                    recovered = false;
                    Console.WriteLine("Settlement saved.");
                }
                catch (Exception error) when (IsSlotError(error))
                {
                    Console.Error.WriteLine($"Cannot save settlement: {error.Message}");
                }
                continue;
            }

            Console.WriteLine("Choose allow, deny, advance, s, or q.");
        }
    }

    private static void Print(SettlementView view)
    {
        Console.WriteLine($"{view.Settlement} | Turn {view.Turn} | Tick {view.Tick}");
        Console.WriteLine($"Tin permit: {(view.TinAccessAllowed ? "allowed" : "denied")}. "
            + $"Tin at source: {view.TinAtSource}. Tin at smithy: {view.TinAtSmithy}.");
        Console.WriteLine($"Smithy stock | Timber: {view.TimberAtSmithy} | Copper: {view.CopperAtSmithy} "
            + $"| Fuel: {view.FuelAtSmithy} | Bronze: {view.BronzeAtSmithy}");
        if (view.LastTinDecision is { } decision)
            Console.WriteLine($"Last permit decision: {(decision.Permitted ? "allowed" : "denied")} at tick {decision.Tick}.");
        if (!view.CanAdvance)
            Console.WriteLine("The management session has reached its turn limit.");
        if (view.LastTurn is { } turn)
        {
            string outcome = turn.Reason switch
            {
                SettlementTurnReason.Produced => "The smithy produced bronze.",
                SettlementTurnReason.TinAccessDenied or SettlementTurnReason.MissingTin => "The smithy ran out of tin.",
                SettlementTurnReason.MissingCopper => "The smithy ran out of copper.",
                SettlementTurnReason.MissingFuel => "The smithy ran out of fuel.",
                _ => "The turn was processed."
            };
            if (turn.TinDispatchDenied)
                Console.WriteLine("The tin permit blocked dispatch. The ore stayed at the source.");
            Console.WriteLine($"{outcome} Tin delivered: {turn.TinDelivered}. "
                + $"Bronze made: {turn.BronzeProduced}. Bronze used: {turn.BronzeUsed}.");
        }
    }

    private static bool IsSlotError(Exception error) =>
        error is IOException or InvalidDataException or UnauthorizedAccessException or ArgumentException or NotSupportedException;

    private static int Usage()
    {
        Console.Error.WriteLine("Usage: BrilliantWorld.SimLab --settlement [seed] [--slot <path>]");
        return 2;
    }
}
