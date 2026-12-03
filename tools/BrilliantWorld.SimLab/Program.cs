using BrilliantWorld.Core;
using BrilliantWorld.SimLab;

if (args.Length > 0 && args[0] == "--settlement")
    return SettlementConsole.Run(args);

if (args.Length > 0 && args[0] == "--production")
    return ProductionProbe.Run(args);

if (args.Length > 0 && args[0] == "--region")
{
    if (args.Length == 2 && ulong.TryParse(args[1], out ulong regionSeed))
        return RegionalProbe.Run(regionSeed);

    Console.Error.WriteLine("Usage: BrilliantWorld.SimLab --region <seed>");
    return 2;
}

int slotOption = Array.IndexOf(args, "--slot");
int seedArgs = slotOption < 0 ? args.Length : slotOption;
uint seed = 42;
if (seedArgs > 1 || (seedArgs == 1 && !uint.TryParse(args[0], out seed))
    || (slotOption >= 0 && (args.Length != slotOption + 2 || string.IsNullOrWhiteSpace(args[^1])
        || args[^1].StartsWith("--", StringComparison.Ordinal))))
{
    Console.Error.WriteLine("Usage: BrilliantWorld.SimLab [seed] [--slot <path>]");
    return 2;
}

var town = new Accusation(seed);
SnapshotSlotStore<Accusation>? slot = null;
bool recovered = false;
if (slotOption >= 0)
{
    try
    {
        slot = new(args[^1], Accusation.LoadSnapshot);
        if (slot.Exists)
        {
            var loaded = slot.Load();
            town = loaded.Value;
            recovered = loaded.RecoveredFromBackup;
            Console.WriteLine(recovered
                ? "Recovered the last good backup. Use s <new-path> to save this case to a new slot."
                : "Loaded the saved case.");
        }
    }
    catch (Exception error) when (error is IOException or InvalidDataException
        or UnauthorizedAccessException or ArgumentException or NotSupportedException)
    {
        Console.Error.WriteLine($"Cannot open save slot: {error.Message}");
        return 1;
    }
}
Console.WriteLine("THE MISSING SEAL");
Console.WriteLine(town.View().Premise);
while (true)
{
    PlayerView view = town.View();
    Console.WriteLine();
    Console.WriteLine($"Hour {view.Turn}/{Accusation.LastTurn} | {view.Status}");
    foreach (JournalEntry entry in view.Journal)
        Console.WriteLine($"  {entry.Statement} [{entry.Source}; {entry.Strength}]");
    if (town.Finished && slot is null)
        return 0;

    foreach (Choice choice in view.Choices)
        Console.WriteLine($"  {(int)choice.Action}. {choice.Label}");
    string prompt = slot is null ? "q to quit" : recovered ? "s <new-path> to save, q to quit" : "s to save, q to quit";
    Console.Write($"Choose an action ({prompt}): ");
    string? response = Console.ReadLine();
    if (response is null || response.Trim().Equals("q", StringComparison.OrdinalIgnoreCase))
        return 0;

    string command = response.Trim();
    if (slot is not null && (command.Equals("s", StringComparison.OrdinalIgnoreCase)
        || command.StartsWith("s ", StringComparison.OrdinalIgnoreCase)))
    {
        try
        {
            if (command.Length == 1 && recovered)
            {
                Console.WriteLine("The original slot is preserved. Use s <new-path>.");
                continue;
            }
            var target = slot;
            if (command.Length > 1)
            {
                target = new(command[2..].Trim(), Accusation.LoadSnapshot);
                if (target.Exists)
                {
                    Console.WriteLine("That slot already exists. Choose a new path.");
                    continue;
                }
            }
            target.Save(town.SaveSnapshot());
            slot = target;
            recovered = false;
            Console.WriteLine("Case saved.");
        }
        catch (Exception error) when (error is IOException or InvalidDataException
            or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            Console.Error.WriteLine($"Cannot save the case: {error.Message}");
        }
        continue;
    }

    if (!int.TryParse(response, out int number) || !town.TryAct((PlayerAction)number))
        Console.WriteLine("Choose one of the listed actions.");
}
