using BrilliantWorld.Core;

Check(typeof(Accusation).Assembly.GetReferencedAssemblies().All(a => !a.Name!.StartsWith("Godot", StringComparison.Ordinal)),
    "The simulation must build without Godot.");
var signatures = new HashSet<string>();
for (uint seed = 0; seed < 12; ++seed)
{
    var town = new Accusation(seed);
    Check(town.View().Journal.Length == 0, "World truth entered the player journal.");
    string before = town.SaveReplay();
    Check(!town.TryAct(PlayerAction.PresentEvidence) && !town.TryAct((PlayerAction)99), "Rejected action succeeded.");
    Check(town.SaveReplay() == before && town.InspectEvents().Count == 5, "Rejected action mutated state.");
    Act(town, PlayerAction.AskWarden);
    Check(town.View().Journal[0].Strength == "Unverified allegation", "Accusation became fact.");
    Check(town.View().Journal.All(entry => !entry.Statement.Contains("wrapped bundle")), "The warden leaked the witness observation.");
    Act(town, PlayerAction.AskWitness);
    Check(!town.TryAct(PlayerAction.PresentEvidence), "Player submitted an ambiguous observation as verification.");
    Act(town, PlayerAction.InspectLedger);
    Check(town.View().Response == TownResponse.DaroBarred, "The warden did not act as time advanced.");
    signatures.Add(town.View().Journal[2].Source + town.View().Journal[3].Statement);
    var restored = Accusation.LoadReplay(town.SaveReplay());
    Check(restored.InspectEvents().SequenceEqual(town.InspectEvents()), "Replay changed identities or events.");
    Check(restored.View().Journal.SequenceEqual(town.View().Journal), "Replay changed what the player knows.");
    Act(restored, PlayerAction.PresentEvidence);
    Act(town, PlayerAction.PresentEvidence);
    Check(restored.InspectEvents().SequenceEqual(town.InspectEvents()), "Continuing a replay diverged.");
    Check(town.Finished && town.View().Response == TownResponse.DaroCleared, "Evidence failed to clear Daro.");
    Check(town.View().Choices.Length == 0 && !town.TryAct(PlayerAction.Wait), "Terminal state accepted an action.");
    foreach (var entry in town.InspectEvents())
        Check(entry.Cause is null || (entry.Cause > 0 && entry.Cause < entry.Id), "Broken causal reference.");
}
Check(signatures.Count == 3, "The verified lead did not vary across seeds.");
var unattended = new Accusation(42);
for (int turn = 0; turn < Accusation.LastTurn; ++turn)
    Act(unattended, PlayerAction.Wait);
Check(unattended.Finished && unattended.View().Response == TownResponse.DaroBarred, "Inaction had no consequence.");
RejectReplay("""{"Version":999,"Seed":42,"Actions":[]}""");
RejectReplay("""{"Version":1,"Seed":42,"Actions":[4]}""");
Console.WriteLine("Specification checks passed across 12 seeds.");

static void RejectReplay(string json)
{
    try
    {
        Accusation.LoadReplay(json);
    }
    catch (InvalidDataException)
    {
        return;
    }
    throw new InvalidOperationException("Invalid replay was accepted.");
}

static void Act(Accusation town, PlayerAction action) => Check(town.TryAct(action), $"Action failed: {action}");
static void Check(bool condition, string message)
{
    if (!condition)
        throw new InvalidOperationException(message);
}
