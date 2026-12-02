using BrilliantWorld.Core;

if (args.Length > 1 || (args.Length == 1 && !uint.TryParse(args[0], out _)))
{
    Console.Error.WriteLine("Usage: BrilliantWorld.SimLab [seed]");
    return 2;
}

uint seed = args.Length == 0 ? 42 : uint.Parse(args[0]);
var town = new Accusation(seed);
Console.WriteLine("THE MISSING SEAL");
Console.WriteLine("A seal is missing from Mara's storehouse. You have six hours to investigate.");
while (true)
{
    PlayerView view = town.View();
    Console.WriteLine();
    Console.WriteLine($"Hour {view.Turn}/{Accusation.LastTurn} | {Status(view.Response)}");
    foreach (JournalEntry entry in view.Journal)
        Console.WriteLine($"  {entry.Statement} [{entry.Source}; {entry.Strength}]");
    if (town.Finished)
        return 0;

    foreach (Choice choice in view.Choices)
        Console.WriteLine($"  {(int)choice.Action}. {choice.Label}");
    Console.Write("Choose an action (or q to quit): ");
    string? response = Console.ReadLine();
    if (response is null || response.Trim().Equals("q", StringComparison.OrdinalIgnoreCase))
        return 0;

    if (!int.TryParse(response, out int number) || !town.TryAct((PlayerAction)number))
        Console.WriteLine("Choose one of the listed actions.");
}

static string Status(TownResponse response) => response switch
{
    TownResponse.Investigating => "The warden is considering the accusation.",
    TownResponse.DaroBarred => "Daro is barred from the ferry.",
    TownResponse.DaroCleared => "Daro is cleared.",
    _ => throw new ArgumentOutOfRangeException(nameof(response))
};
