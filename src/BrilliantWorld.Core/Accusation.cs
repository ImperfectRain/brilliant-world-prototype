using System.Text.Json;

namespace BrilliantWorld.Core;

public enum PlayerAction { AskWarden = 1, AskWitness, InspectLedger, PresentEvidence, Wait }
public enum TownResponse { Investigating, DaroBarred, DaroCleared }
public sealed record Choice(PlayerAction Action, string Label);
public sealed record JournalEntry(string Statement, string Source, string Strength);
public sealed record PlayerView(int Turn, TownResponse Response, Choice[] Choices, JournalEntry[] Journal);
public sealed record WorldEvent(int Id, int Turn, string Kind, string Actor, string Detail, int? Cause);
public sealed record ReplayFile(int Version, uint Seed, PlayerAction[] Actions);

/// <summary>A bounded fixture for the action, observation, claim and consequence pipeline.</summary>
public sealed class Accusation
{
    public const int LastTurn = 6;
    private const int ReplayVersion = 1;
    private readonly uint _seed;
    private readonly string _carrier;
    private readonly string _witness;
    private readonly List<PlayerAction> _inputs = [];
    private readonly List<WorldEvent> _events = [];
    private readonly List<JournalEntry> _journal = [];
    private readonly int _claimId;
    private readonly int _observationId;
    private readonly int _ledgerId;
    private readonly int _wardenBeliefId;
    private int? _verifiedId;
    private TownResponse _response;

    public Accusation(uint seed)
    {
        _seed = seed;
        // Stable fixture selection. A full simulation RNG is a later S00 deliverable.
        (_carrier, _witness) = (seed % 3) switch
        {
            0 => ("Nera", "Toma"),
            1 => ("Iven", "Toma"),
            _ => ("Nera", "Sela")
        };
        int transfer = Record("transfer", _carrier, "Mara's seal moved from the storehouse to the ferry chest.");
        _observationId = Record("observation", _witness, $"Saw {_carrier} carry a wrapped bundle toward the ferry.", transfer);
        _ledgerId = Record("trace", "ferry clerk", $"A seal deposit was signed by {_carrier}.", transfer);
        _claimId = Record("claim", "Orrin", "Claims that Daro took the seal; Orrin is owed money by Daro.");
        _wardenBeliefId = Record("belief", "warden", "Treats Orrin's accusation as credible.", _claimId);
    }

    public int Turn => _inputs.Count;
    public bool Finished => Turn == LastTurn || _response == TownResponse.DaroCleared;

    // Debug inspection is for SimLab. Player clients consume View() only.
    public IReadOnlyList<WorldEvent> InspectEvents() => _events.AsReadOnly();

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

        _inputs.Add(action);
        Record("action", "player", Label(action));
        switch (action)
        {
            case PlayerAction.AskWarden:
                Learn("Daro took Mara's seal.", "Warden, repeating Orrin", "Unverified allegation", _claimId);
                Learn($"{_witness} was near the storehouse that morning.", "Warden", "Witness lead", _observationId);
                break;
            case PlayerAction.AskWitness:
                Learn($"Saw {_carrier} carry a wrapped bundle toward the ferry.", _witness,
                    "Firsthand, contents unknown", _observationId);
                break;
            case PlayerAction.InspectLedger:
                Learn($"{_carrier} signed a deposit for Mara's seal.", "Ferry ledger",
                    "Documentary evidence", _ledgerId);
                _verifiedId = _events[^1].Id;
                break;
            case PlayerAction.PresentEvidence:
                int submission = Record("submission", "player", "Showed the warden the signed deposit.", _verifiedId);
                Record("belief", "warden", "Withdraws belief in the accusation after seeing the entry.", submission);
                _response = TownResponse.DaroCleared;
                Learn("Daro is cleared and can work at the ferry.", "Warden", "Public decision", _events[^1].Id);
                break;
        }

        if (Turn >= 3 && _response == TownResponse.Investigating)
        {
            _response = TownResponse.DaroBarred;
            int decision = Record("restriction", "warden", "Bars Daro from working at the ferry.", _wardenBeliefId);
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

    private void Learn(string statement, string source, string strength, int cause)
    {
        _journal.Add(new(statement, source, strength));
        Record("learned", "player", statement, cause);
    }

    private int Record(string kind, string actor, string detail, int? cause = null)
    {
        int id = _events.Count + 1;
        _events.Add(new(id, Turn, kind, actor, detail, cause));
        return id;
    }

    private string Label(PlayerAction action) => action switch
    {
        PlayerAction.AskWarden => "Ask the warden why Daro is under suspicion",
        PlayerAction.AskWitness => $"Ask {_witness} what they saw at the storehouse",
        PlayerAction.InspectLedger => "Follow the witness's lead and inspect the ferry ledger",
        PlayerAction.PresentEvidence => "Show the signed entry to the warden",
        PlayerAction.Wait => "Let an hour pass",
        _ => throw new ArgumentOutOfRangeException(nameof(action))
    };
}
