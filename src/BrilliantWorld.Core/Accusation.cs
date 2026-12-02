using System.Text.Json;

namespace BrilliantWorld.Core;

public enum PlayerAction { AskWarden = 1, AskWitness, InspectLedger, PresentEvidence, Wait }
public enum TownResponse { Investigating, DaroBarred, DaroCleared }
public sealed record Choice(PlayerAction Action, string Label);
public sealed record JournalEntry(string Statement, string Source, string Strength);
public sealed record PlayerView(int Turn, TownResponse Response, Choice[] Choices, JournalEntry[] Journal);
public sealed record ReplayFile(int Version, uint Seed, PlayerAction[] Actions);

/// <summary>A bounded fixture for the action, observation, claim and consequence pipeline.</summary>
public sealed partial class Accusation
{
    public const int LastTurn = 6;
    private const int ReplayVersion = 1;
    private readonly uint _seed;
    private readonly IdentifiedEntity _carrier;
    private readonly IdentifiedEntity _witness;
    private readonly IdentifiedEntity[] _entities;
    private readonly List<PlayerAction> _inputs = [];
    private readonly List<FixtureEvent> _events = [];
    private readonly SimulationClock _clock;
    private readonly List<JournalEntry> _journal = [];
    private readonly EventId _claimId;
    private readonly EventId _observationId;
    private readonly EventId _ledgerId;
    private readonly EventId _wardenBeliefId;
    private EventId? _verifiedId;
    private TownResponse _response;

    public Accusation(uint seed) : this(seed, null)
    {
    }

    private Accusation(uint seed, FixtureSnapshot? snapshot)
    {
        _seed = seed;
        _clock = snapshot is null ? new SimulationClock() : SimulationClock.Restore(snapshot.Clock);
        World = new WorldId(new Guid(unchecked((int)seed), 0x4257, 1, 0x4d, 0x53, 0, 0, 0, 0, 0, 1));
        // The fixture uses fixed slots. Variant selection must never renumber the cast.
        _entities =
        [
            Entity(Slot.Player, EntityKind.Actor, "player"),
            Entity(Slot.Warden, EntityKind.Actor, "warden"),
            Entity(Slot.Orrin, EntityKind.Actor, "Orrin"),
            Entity(Slot.Clerk, EntityKind.Actor, "ferry clerk"),
            Entity(Slot.Nera, EntityKind.Actor, "Nera"),
            Entity(Slot.Iven, EntityKind.Actor, "Iven"),
            Entity(Slot.Toma, EntityKind.Actor, "Toma"),
            Entity(Slot.Sela, EntityKind.Actor, "Sela"),
            Entity(Slot.Mara, EntityKind.Actor, "Mara"),
            Entity(Slot.Daro, EntityKind.Actor, "Daro"),
            Entity(Slot.Storehouse, EntityKind.Place, "storehouse"),
            Entity(Slot.Ferry, EntityKind.Place, "ferry"),
            Entity(Slot.Seal, EntityKind.Item, "Mara's seal")
        ];
        (_carrier, _witness) = (seed % 3) switch
        {
            0 => (Find(Slot.Nera), Find(Slot.Toma)),
            1 => (Find(Slot.Iven), Find(Slot.Toma)),
            _ => (Find(Slot.Nera), Find(Slot.Sela))
        };
        if (snapshot is not null)
        {
            ValidateSnapshot(snapshot);
            _inputs.AddRange(snapshot.Inputs);
            _events.AddRange(snapshot.Events);
            _journal.AddRange(snapshot.Journal);
            _claimId = _events[3].Header.Id;
            _observationId = _events[1].Header.Id;
            _ledgerId = _events[2].Header.Id;
            _wardenBeliefId = _events[4].Header.Id;
            _verifiedId = snapshot.Verified;
            _response = snapshot.Response;
            return;
        }

        EventId transfer = Record(WorldEventKind.Transfer, _carrier, "Mara's seal moved from the storehouse to the ferry chest.",
            subject: Find(Slot.Seal).Id, location: Find(Slot.Storehouse).Id);
        _observationId = Record(WorldEventKind.Observation, _witness, $"Saw {_carrier.Name} carry a wrapped bundle toward the ferry.",
            transfer, location: Find(Slot.Storehouse).Id);
        _ledgerId = Record(WorldEventKind.Trace, Find(Slot.Clerk), $"A seal deposit was signed by {_carrier.Name}.", transfer,
            Find(Slot.Seal).Id, Find(Slot.Ferry).Id);
        _claimId = Record(WorldEventKind.Claim, Find(Slot.Orrin), "Claims that Daro took the seal; Orrin is owed money by Daro.",
            subject: Find(Slot.Daro).Id);
        _wardenBeliefId = Record(WorldEventKind.Belief, Find(Slot.Warden), "Treats Orrin's accusation as credible.", _claimId);
    }

    public WorldId World { get; }

    public int Turn => checked((int)_clock.Tick);
    public bool Finished => Turn == LastTurn || _response == TownResponse.DaroCleared;

    // Debug inspection is for SimLab. Player clients consume View() only.
    public IReadOnlyList<IdentifiedEntity> InspectEntities() => Array.AsReadOnly(_entities);
    public IReadOnlyList<WorldEvent> InspectEvents() => _events.Select(entry => entry.Header).ToArray();

    public PlayerView View()
    {
        Choice[] choices = Finished ? [] : Enum.GetValues<PlayerAction>()
            .Where(CanPerform)
            .Select(action => new Choice(action, Label(action)))
            .ToArray();
        return new(Turn, _response, choices, _journal.ToArray());
    }

    public bool TryAct(PlayerAction action)
    {
        if (Finished || !CanPerform(action))
            return false;

        _clock.Advance(1);
        _inputs.Add(action);
        Record(WorldEventKind.Action, Find(Slot.Player), Label(action));
        switch (action)
        {
            case PlayerAction.AskWarden:
                Learn("Daro took Mara's seal.", "Warden, repeating Orrin", "Unverified allegation", _claimId);
                Learn($"{_witness.Name} was near the storehouse that morning.", "Warden", "Witness lead", _observationId);
                break;
            case PlayerAction.AskWitness:
                Learn($"Saw {_carrier.Name} carry a wrapped bundle toward the ferry.", _witness.Name,
                    "Firsthand, contents unknown", _observationId);
                break;
            case PlayerAction.InspectLedger:
                Learn($"{_carrier.Name} signed a deposit for Mara's seal.", "Ferry ledger",
                    "Documentary evidence", _ledgerId);
                _verifiedId = _events[^1].Header.Id;
                break;
            case PlayerAction.PresentEvidence:
                EventId submission = Record(WorldEventKind.Submission, Find(Slot.Player), "Showed the warden the signed deposit.", _verifiedId);
                Record(WorldEventKind.Belief, Find(Slot.Warden), "Withdraws belief in the accusation after seeing the entry.", submission);
                _response = TownResponse.DaroCleared;
                Learn("Daro is cleared and can work at the ferry.", "Warden", "Public decision", _events[^1].Header.Id);
                break;
        }

        if (Turn >= 3 && _response == TownResponse.Investigating)
        {
            _response = TownResponse.DaroBarred;
            EventId decision = Record(WorldEventKind.Restriction, Find(Slot.Warden), "Bars Daro from working at the ferry.", _wardenBeliefId);
            Learn("Daro has been barred from working at the ferry.", "Public notice", "Public decision", decision);
        }

        return true;
    }

    public string SaveReplay() => JsonSerializer.Serialize(new ReplayFile(ReplayVersion, _seed, _inputs.ToArray()));

    public static Accusation LoadReplay(string json)
    {
        ReplayFile replay = JsonSerializer.Deserialize<ReplayFile>(json)
            ?? throw new InvalidDataException("Replay is empty.");
        if (replay.Version != ReplayVersion || replay.Actions is null || replay.Actions.Length > LastTurn)
            throw new InvalidDataException("Unsupported or invalid replay.");
        var scenario = new Accusation(replay.Seed);
        foreach (PlayerAction action in replay.Actions)
            if (!scenario.TryAct(action))
                throw new InvalidDataException($"Invalid replay action at turn {scenario.Turn + 1}.");
        return scenario;
    }

    private bool CanPerform(PlayerAction action) => action switch
    {
        PlayerAction.AskWarden => !_inputs.Contains(action),
        PlayerAction.AskWitness => _inputs.Contains(PlayerAction.AskWarden) && !_inputs.Contains(action),
        PlayerAction.InspectLedger => _inputs.Contains(PlayerAction.AskWitness) && !_inputs.Contains(action),
        PlayerAction.PresentEvidence => _verifiedId.HasValue,
        PlayerAction.Wait => true,
        _ => false
    };

    private void Learn(string statement, string source, string strength, EventId cause)
    {
        _journal.Add(new(statement, source, strength));
        Record(WorldEventKind.Learned, Find(Slot.Player), statement, cause);
    }

    private EventId Record(WorldEventKind kind, IdentifiedEntity actor, string detail, EventId? cause = null,
        EntityId? subject = null, EntityId? location = null)
    {
        var id = new EventId(World, _events.Count + 1);
        _events.Add(new(new(id, _clock.Tick, kind, actor.Id, cause, subject, location), detail));
        return id;
    }

    private IdentifiedEntity Entity(Slot slot, EntityKind kind, string name) =>
        new(new EntityId(World, (int)slot), kind, name);

    private IdentifiedEntity Find(Slot slot) =>
        Array.Find(_entities, entity => entity.Id.LocalId == (int)slot)
        ?? throw new InvalidOperationException($"Missing fixture entity {slot}.");

    private enum Slot
    {
        Player = 1, Warden = 2, Orrin = 3, Clerk = 4, Nera = 5, Iven = 6,
        Toma = 7, Sela = 8, Mara = 9, Daro = 10, Storehouse = 11, Ferry = 12, Seal = 13
    }

    private string Label(PlayerAction action) => action switch
    {
        PlayerAction.AskWarden => "Ask the warden why Daro is under suspicion",
        PlayerAction.AskWitness => $"Ask {_witness.Name} what they saw at the storehouse",
        PlayerAction.InspectLedger => "Follow the witness's lead and inspect the ferry ledger",
        PlayerAction.PresentEvidence => "Show the signed entry to the warden",
        PlayerAction.Wait => "Let an hour pass",
        _ => throw new ArgumentOutOfRangeException(nameof(action))
    };
}
