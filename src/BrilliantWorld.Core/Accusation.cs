using System.Text.Json;

namespace BrilliantWorld.Core;

public enum PlayerAction { AskWarden = 1, AskWitness, InspectLedger, PresentEvidence, Wait }
public enum TownResponse { Investigating, DaroBarred, DaroCleared, HandoffConfirmed }
public sealed record Choice(PlayerAction Action, string Label);
public sealed record JournalEntry(string Statement, string Source, string Strength);
public sealed record PlayerView(int Turn, TownResponse Response, Choice[] Choices, JournalEntry[] Journal,
    string Premise, string Status);
public sealed record ReplayFile(int Version, uint Seed, PlayerAction[] Actions);

/// <summary>A bounded fixture for the action, observation, claim and consequence pipeline.</summary>
public sealed partial class Accusation
{
    public const int LastTurn = 6;
    private const int LegacyVersion = 1;
    private const int GeneratedVersion = 2;
    private readonly uint _seed;
    private readonly int _version;
    private readonly long _openingTicks;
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
    private readonly EventId _witnessLeadId;
    private readonly EventId _wardenBeliefId;
    private EventId? _verifiedId;
    private TownResponse _response;

    public Accusation(uint seed) : this(seed, GeneratedVersion, null)
    {
    }

    private Accusation(uint seed, int version, FixtureSnapshot? snapshot)
    {
        _seed = seed;
        _version = version;
        _clock = new SimulationClock();
        World = new WorldId(new Guid(unchecked((int)seed), 0x4257, 1, 0x4d, 0x53, 0, 0, 0, 0, 0, (byte)version));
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
        if (version == LegacyVersion)
        {
            EventId transfer = Record(WorldEventKind.Transfer, _carrier, "Mara's seal moved from the storehouse to the ferry chest.",
                subject: Find(Slot.Seal).Id, location: Find(Slot.Storehouse).Id);
            _observationId = Record(WorldEventKind.Observation, _witness, $"Saw {_carrier.Name} carry a wrapped bundle toward the ferry.",
                transfer, location: Find(Slot.Storehouse).Id);
            _witnessLeadId = _observationId;
            _ledgerId = Record(WorldEventKind.Trace, Find(Slot.Clerk), $"A seal deposit was signed by {_carrier.Name}.", transfer,
                Find(Slot.Seal).Id, Find(Slot.Ferry).Id);
            _claimId = Record(WorldEventKind.Claim, Find(Slot.Orrin), "Claims that Daro took the seal; Orrin is owed money by Daro.",
                subject: Find(Slot.Daro).Id);
            _wardenBeliefId = Record(WorldEventKind.Belief, Find(Slot.Warden), "Treats Orrin's accusation as credible.", _claimId);
        }
        else
        {
            MissingSealOpening opening = MissingSealOpening.Generate(seed, World, witnessBriefsOrrin: seed % 5 == 4);
            _carrier = Resolve(opening.Carrier);
            _witness = Resolve(opening.Witness);
            _openingTicks = opening.State.Clock.Tick;
            foreach (WorldActionTrace trace in opening.State.Traces)
                _events.Add(new(trace.Event, $"Opening: {trace.Event.Kind}."));
            _observationId = opening.Observation.Id;
            _claimId = opening.Claim.Id;
            _ledgerId = Record(WorldEventKind.Trace, Find(Slot.Clerk), $"Ferry check-in records delivery by {_carrier.Name}.",
                opening.Transfer.Id, Find(Slot.Seal).Id, Find(Slot.Ferry).Id);
            _witnessLeadId = Record(WorldEventKind.Trace, Find(Slot.Clerk), $"Ferry roster lists {_witness.Name} on duty.",
                subject: _witness.Id, location: Find(Slot.Ferry).Id);
            bool accusation = opening.AllegedHolder == Find(Slot.Daro).Id;
            _wardenBeliefId = Record(WorldEventKind.Belief, Find(Slot.Warden),
                accusation ? "Treats Orrin's accusation as credible." : "Recognizes a routine handoff.", _claimId);
            if (!accusation)
            {
                _response = TownResponse.HandoffConfirmed;
                Learn("The ferry clerk received Mara's seal. There is no case to pursue.", "Public notice",
                    "Public decision", _wardenBeliefId);
            }
        }

        if (snapshot is not null)
        {
            ValidateSnapshot(snapshot);
            _clock = SimulationClock.Restore(snapshot.Clock);
            _inputs.AddRange(snapshot.Inputs);
            _events.Clear();
            _events.AddRange(snapshot.Events);
            _journal.Clear();
            _journal.AddRange(snapshot.Journal);
            _verifiedId = snapshot.Verified;
            _response = snapshot.Response;
        }
    }

    public WorldId World { get; }

    public int Turn => checked((int)_clock.Tick);
    public bool Finished => Turn == LastTurn || _response is TownResponse.DaroCleared or TownResponse.HandoffConfirmed;

    // Debug inspection is for SimLab. Player clients consume View() only.
    public IReadOnlyList<IdentifiedEntity> InspectEntities() => Array.AsReadOnly(_entities);
    public IReadOnlyList<WorldEvent> InspectEvents() => _events.Select(entry => entry.Header).ToArray();

    public PlayerView View()
    {
        Choice[] choices = Finished ? [] : Enum.GetValues<PlayerAction>()
            .Where(CanPerform)
            .Select(action => new Choice(action, Label(action)))
            .ToArray();
        string premise = _response == TownResponse.HandoffConfirmed
            ? "Word reached the warden before an accusation took hold."
            : "A seal is missing from Mara's storehouse. You have six hours to investigate.";
        string status = _response switch
        {
            TownResponse.DaroCleared => "Daro is cleared.",
            TownResponse.DaroBarred => "Daro is barred from the ferry.",
            TownResponse.HandoffConfirmed => "The handoff is confirmed. No accusation was filed.",
            _ => "The warden is considering the accusation."
        };
        return new(Turn, _response, choices, _journal.ToArray(), premise, status);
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
                string allegation = _version == LegacyVersion
                    ? "Daro took Mara's seal."
                    : "Orrin says Mara's seal ended up with Daro.";
                Learn(allegation, "Warden, repeating Orrin", "Unverified allegation", _claimId);
                string lead = _version == LegacyVersion
                    ? $"{_witness.Name} was near the storehouse that morning."
                    : $"{_witness.Name} was on duty at the ferry.";
                Learn(lead, "Warden", "Witness lead", _witnessLeadId);
                break;
            case PlayerAction.AskWitness:
                string sighting = _version == LegacyVersion
                    ? $"Saw {_carrier.Name} carry a wrapped bundle toward the ferry."
                    : $"Saw {_carrier.Name} hand the seal to the ferry clerk.";
                Learn(sighting, _witness.Name,
                    _version == LegacyVersion ? "Firsthand, contents unknown" : "Firsthand", _observationId);
                break;
            case PlayerAction.InspectLedger:
                string entry = _version == LegacyVersion
                    ? $"{_carrier.Name} signed a deposit for Mara's seal."
                    : $"The clerk checked in Mara's seal after {_carrier.Name} delivered it.";
                Learn(entry, "Ferry ledger",
                    "Documentary evidence", _ledgerId);
                _verifiedId = _events[^1].Header.Id;
                break;
            case PlayerAction.PresentEvidence:
                string submissionText = _version == LegacyVersion
                    ? "Showed the warden the signed deposit."
                    : "Showed the warden the ferry check-in.";
                EventId submission = Record(WorldEventKind.Submission, Find(Slot.Player), submissionText, _verifiedId);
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

    public string SaveReplay() => JsonSerializer.Serialize(new ReplayFile(_version, _seed, _inputs.ToArray()));

    public static Accusation LoadReplay(string json)
    {
        ReplayFile replay = JsonSerializer.Deserialize<ReplayFile>(json)
            ?? throw new InvalidDataException("Replay is empty.");
        if (!IsKnownVersion(replay.Version) || replay.Actions is null || replay.Actions.Length > LastTurn)
            throw new InvalidDataException("Unsupported or invalid replay.");
        var scenario = new Accusation(replay.Seed, replay.Version, null);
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
        _events.Add(new(new(id, _openingTicks + _clock.Tick, kind, actor.Id, cause, subject, location), detail));
        return id;
    }

    private IdentifiedEntity Entity(Slot slot, EntityKind kind, string name) =>
        new(new EntityId(World, (int)slot), kind, name);

    private static bool IsKnownVersion(int version) => version is LegacyVersion or GeneratedVersion;

    private IdentifiedEntity Find(Slot slot) => Resolve(new EntityId(World, (int)slot));

    private IdentifiedEntity Resolve(EntityId id) =>
        Array.Find(_entities, entity => entity.Id == id)
        ?? throw new InvalidOperationException($"Missing fixture entity {id}.");

    private enum Slot
    {
        Player = 1, Warden = 2, Orrin = 3, Clerk = 4, Nera = 5, Iven = 6,
        Toma = 7, Sela = 8, Mara = 9, Daro = 10, Storehouse = 11, Ferry = 12, Seal = 13
    }

    private string Label(PlayerAction action) => action switch
    {
        PlayerAction.AskWarden => "Ask the warden why Daro is under suspicion",
        PlayerAction.AskWitness => $"Ask {_witness.Name} what they saw at the {(_version == LegacyVersion ? "storehouse" : "ferry")}",
        PlayerAction.InspectLedger => "Follow the witness's lead and inspect the ferry ledger",
        PlayerAction.PresentEvidence => _version == LegacyVersion
            ? "Show the signed entry to the warden" : "Show the ferry entry to the warden",
        PlayerAction.Wait => "Let an hour pass",
        _ => throw new ArgumentOutOfRangeException(nameof(action))
    };
}
