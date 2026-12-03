using BrilliantWorld.Core;
using System.Text.Json.Nodes;

Check(typeof(Accusation).Assembly.GetReferencedAssemblies().All(a => !a.Name!.StartsWith("Godot", StringComparison.Ordinal)),
    "The simulation must build without Godot.");
ClockSpecs.Run();
EpistemicSpecs.Run();
SnapshotSlotSpecs.Run();
WorldSpecs.Run();
RegionalSpecs.Run();
CommoditySpecs.Run();
LocalTimingSpecs.Run();
WorldKnowledgeSpecs.Run();
CatalogSpecs.Run();
ResourceExtractionSpecs.Run();
MissingSealOpeningSpecs.Run();
RegionalGenesisSpecs.Run();
EconomicCohortSpecs.Run();
CommodityProductionSpecs.Run();
RegionalProductionSpecs.Run();
RegionalShipmentSpecs.Run();
EconomicResolutionSpecs.Run();
InstitutionalAccessSpecs.Run();
SettlementSessionSpecs.Run();
var signatures = new HashSet<string>();
var worlds = new HashSet<WorldId>();
for (uint seed = 0; seed < 12; ++seed)
{
    var town = LegacyFixture(seed);
    var independent = LegacyFixture(seed);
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
    Check(town.SaveReplay() == before && town.Turn == 0 && town.InspectEvents().Count == 5,
        "Rejected action mutated time, inputs or events.");
    Act(town, PlayerAction.AskWarden);
    Check(town.View().Journal[0].Strength == "Unverified allegation", "Accusation became fact.");
    Check(town.View().Journal.All(entry => !entry.Statement.Contains("wrapped bundle")), "The warden leaked the witness observation.");
    Act(town, PlayerAction.AskWitness);
    Check(!town.TryAct(PlayerAction.PresentEvidence), "Player submitted an ambiguous observation as verification.");
    Act(town, PlayerAction.InspectLedger);
    Check(town.View().Response == TownResponse.DaroBarred, "The warden did not act as time advanced.");
    signatures.Add(town.View().Journal[2].Source + town.View().Journal[3].Statement);
    string checkpoint = town.SaveSnapshot();
    var snapshot = Accusation.LoadSnapshot(checkpoint);
    var restored = Accusation.LoadReplay(town.SaveReplay());
    Check(snapshot.SaveSnapshot() == checkpoint && snapshot.FirstDivergence(restored) is null,
        "Snapshot and independent replay diverged at the checkpoint.");
    Check(restored.World == town.World && restored.InspectEntities().SequenceEqual(town.InspectEntities()),
        "Replay changed the world or entity namespace.");
    Check(restored.InspectEvents().SequenceEqual(town.InspectEvents()), "Replay changed identities or events.");
    Check(restored.View().Journal.SequenceEqual(town.View().Journal), "Replay changed what the player knows.");
    Act(restored, PlayerAction.PresentEvidence);
    Act(snapshot, PlayerAction.PresentEvidence);
    Act(town, PlayerAction.PresentEvidence);
    Check(restored.InspectEvents().SequenceEqual(town.InspectEvents()), "Continuing a replay diverged.");
    Check(snapshot.FirstDivergence(town) is null, "Continuing a snapshot diverged.");
    Check(town.Finished && town.View().Response == TownResponse.DaroCleared, "Evidence failed to clear Daro.");
    Check(town.View().Choices.Length == 0 && !town.TryAct(PlayerAction.Wait), "Terminal state accepted an action.");
    var prior = new HashSet<EventId>();
    foreach (var entry in town.InspectEvents())
    {
        Check(entry.Id.World == town.World && entities[entry.Actor].Kind == EntityKind.Actor,
            "Event has an unresolved actor.");
        Check(Enum.IsDefined(entry.Kind) && entry.Tick >= 0 && entry.Tick <= town.Turn,
            "Event has an invalid kind or tick.");
        Check(entry.Subject is null || entities.ContainsKey(entry.Subject.Value), "Event has an unresolved subject.");
        Check(entry.Location is null || entities[entry.Location.Value].Kind == EntityKind.Place,
            "Event has an unresolved location.");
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
Check(Accusation.LoadSnapshot(unattended.SaveSnapshot()).FirstDivergence(unattended) is null,
    "A finished no-intervention case changed on reload.");
var wrongEvent = JsonNode.Parse(unattended.SaveSnapshot())!.AsObject();
wrongEvent["Events"]![0]!["Header"]!["Tick"] = 2;
RejectSnapshot(wrongEvent.ToJsonString(), "event 1 differs");
var wrongClock = JsonNode.Parse(unattended.SaveSnapshot())!.AsObject();
wrongClock["Clock"]!["Tick"] = 3;
RejectSnapshot(wrongClock.ToJsonString(), "clock differs");
RejectSnapshot("""{"Version":1}""", "invalid");
Check(unattended.Finished && unattended.Turn == 6, "A rejected snapshot mutated the active instance.");
Check(unattended.FirstDivergence(new Accusation(42))?.Contains("input 1") == true,
    "Divergence did not identify the first differing input.");
foreach (uint seed in Enumerable.Range(0, 15).Select(seed => (uint)seed))
{
    var testCase = new Accusation(seed);
    var opening = testCase.InspectEvents();
    Check(opening.Any(evt => evt.Kind == WorldEventKind.ItemTransferred)
        && opening.Any(evt => evt.Kind == WorldEventKind.Observation)
        && opening.Any(evt => evt.Kind == WorldEventKind.Claim), "Generated opening lacks authoritative action traces.");
    Check(testCase.FirstDivergence(Accusation.LoadReplay(testCase.SaveReplay())) is null,
        "Independent replay disagrees on the no-player opening.");
    if (seed % 5 == 4)
    {
        Check(testCase.View().Response == TownResponse.HandoffConfirmed && testCase.Finished,
            "Supported information failed to prevent the allegation.");
    }
    else
    {
        Check(testCase.View().Journal.Length == 0, "Opening exposed the actual handoff before an inquiry.");
        Act(testCase, PlayerAction.AskWarden);
        Check(testCase.View().Journal.Length == 2
            && testCase.View().Journal.All(entry => !entry.Statement.Contains("hand the seal")),
            "The warden exposed firsthand information before the player asked the witness.");
        Act(testCase, PlayerAction.AskWitness);
        Check(testCase.View().Journal.Last().Strength == "Firsthand", "Missing witnessed handoff.");
        Act(testCase, PlayerAction.InspectLedger);
        var fromSlot = Accusation.LoadSnapshot(testCase.SaveSnapshot());
        var fromReplay = Accusation.LoadReplay(testCase.SaveReplay());
        Act(testCase, PlayerAction.PresentEvidence);
        Act(fromSlot, PlayerAction.PresentEvidence);
        Act(fromReplay, PlayerAction.PresentEvidence);
        Check(testCase.View().Response == TownResponse.DaroCleared, "Evidence failed to resolve a generated case.");
        Check(testCase.FirstDivergence(fromSlot) is null && testCase.FirstDivergence(fromReplay) is null,
            "Generated case diverged after snapshot/replay continuation.");
    }

    var earlierEvents = new HashSet<EventId>();
    long tick = 0;
    foreach (WorldEvent evt in testCase.InspectEvents())
    {
        Check(evt.Tick >= tick && (evt.Cause is null || earlierEvents.Contains(evt.Cause.Value)) && earlierEvents.Add(evt.Id),
            "NPC prelude and investigation have inconsistent clocks or causes.");
        tick = evt.Tick;
    }
}
var legacySaved = LegacyFixture(42);
Act(legacySaved, PlayerAction.AskWarden);
Check(legacySaved.FirstDivergence(Accusation.LoadSnapshot(legacySaved.SaveSnapshot())) is null,
    "Version-one snapshot stopped loading.");
Console.WriteLine("Specifications passed, including 12 legacy seeds and 15 generated seeds.");

static Accusation LegacyFixture(uint seed) =>
    Accusation.LoadReplay(System.Text.Json.JsonSerializer.Serialize(new ReplayFile(1, seed, [])));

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

static void RejectSnapshot(string json, string diagnostic)
{
    try
    {
        Accusation.LoadSnapshot(json);
    }
    catch (InvalidDataException error)
    {
        Check(error.Message.Contains(diagnostic, StringComparison.Ordinal), $"Wrong snapshot diagnostic: {error.Message}");
        return;
    }
    throw new InvalidOperationException("Invalid snapshot was accepted.");
}

static void Act(Accusation town, PlayerAction action) => Check(town.TryAct(action), $"Action failed: {action}");
static void Check(bool condition, string message)
{
    if (!condition)
        throw new InvalidOperationException(message);
}
