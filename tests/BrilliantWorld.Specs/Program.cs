using BrilliantWorld.Core;

Check(typeof(Accusation).Assembly.GetReferencedAssemblies().All(a => !a.Name!.StartsWith("Godot", StringComparison.Ordinal)),
    "The simulation must build without Godot.");
var signatures = new HashSet<string>();
var worlds = new HashSet<WorldId>();
for (uint seed = 0; seed < 12; ++seed)
{
    var town = new Accusation(seed);
    var independent = new Accusation(seed);
    Check(worlds.Add(town.World), "Different fixture seeds share a world namespace.");
    var entities = town.InspectEntities().ToDictionary(entity => entity.Id);
    Check(entities.Values.SequenceEqual(independent.InspectEntities()), "Fresh runs changed entity IDs.");
    Check(entities.Keys.All(id => id.World == town.World), "An entity crossed world namespaces.");
    var transfer = town.InspectEvents()[0];
    Check(transfer.Subject is { } subject && entities[subject].Kind == EntityKind.Item
        && transfer.Location is { } place && entities[place].Kind == EntityKind.Place,
        "Transfer has no resolvable item or place identity.");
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
    Check(restored.World == town.World && restored.InspectEntities().SequenceEqual(town.InspectEntities()),
        "Replay changed the world or entity namespace.");
    Check(restored.InspectEvents().SequenceEqual(town.InspectEvents()), "Replay changed identities or events.");
    Check(restored.View().Journal.SequenceEqual(town.View().Journal), "Replay changed what the player knows.");
    Act(restored, PlayerAction.PresentEvidence);
    Act(town, PlayerAction.PresentEvidence);
    Check(restored.InspectEvents().SequenceEqual(town.InspectEvents()), "Continuing a replay diverged.");
    Check(town.Finished && town.View().Response == TownResponse.DaroCleared, "Evidence failed to clear Daro.");
    Check(town.View().Choices.Length == 0 && !town.TryAct(PlayerAction.Wait), "Terminal state accepted an action.");
    var prior = new HashSet<EventId>();
    foreach (var entry in town.InspectEvents())
    {
        Check(entry.Id.World == town.World && entities[entry.Actor.Id] == entry.Actor, "Event has an unresolved actor.");
        Check(entry.Cause is null || prior.Contains(entry.Cause.Value), "Broken causal reference.");
        Check(prior.Add(entry.Id), "Event ID was reused.");
    }
}
Check(signatures.Count == 3, "The verified lead did not vary across seeds.");
var unattended = new Accusation(42);
for (int turn = 0; turn < Accusation.LastTurn; ++turn)
    Act(unattended, PlayerAction.Wait);
Check(unattended.Finished && unattended.View().Response == TownResponse.DaroBarred, "Inaction had no consequence.");
Check(Accusation.LoadReplay("""{"Version":1,"Seed":42,"Actions":[1,2,3,4]}""").Finished,
    "Version-one fixture replay no longer loads.");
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
