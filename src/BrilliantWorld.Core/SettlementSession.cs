using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BrilliantWorld.Core;

public enum SettlementCommand { AllowTin = 1, DenyTin, Advance }
public enum SettlementTurnReason { Produced, TinAccessDenied, MissingTin, MissingCopper, MissingFuel }

public sealed record SettlementTurn(
    long BronzeProduced, long BronzeUsed, long TinDelivered, SettlementTurnReason Reason, bool TinDispatchDenied);

public sealed record SettlementView(
    string Settlement, int Turn, long Tick, bool TinAccessAllowed, long TinAtSource, long TinAtSmithy,
    long BronzeAtSmithy, SettlementTurn? LastTurn, InstitutionalAccessDecision? LastTinDecision,
    long TimberAtSmithy, long CopperAtSmithy, long FuelAtSmithy, bool CanAdvance);

/// <summary>A bounded, persistent management scenario over a single live seeded region.</summary>
public sealed class SettlementSession
{
    private const int FormatVersion = 1;
    private const int MaxTurns = 40;
    private const int MaxCommands = 128;
    private const int MaxSaveCharacters = 4096;
    private static readonly JsonSerializerOptions SaveOptions = new()
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        AllowDuplicateProperties = false
    };

    private readonly RegionalGenesisResult _region;
    private readonly EconomicCohorts _cohorts;
    private readonly RegionalShipments _shipments;
    private readonly InstitutionalAccess _access;
    private readonly GeneratedRegionalTown _copper;
    private readonly GeneratedRegionalTown _tin;
    private readonly List<SettlementCommand> _commands = [];
    private int _turn;
    private SettlementTurn? _lastTurn;

    private SettlementSession(ulong seed)
    {
        _region = RegionalGenesis.Generate(seed);
        _tin = _region.Towns.Single(town => town.Purpose == RegionalTownPurpose.TinMining);
        _copper = _region.Towns.Single(town => town.Purpose == RegionalTownPurpose.CopperMining);
        _cohorts = EconomicCohorts.ForRegion(_region);
        _access = new(_region.World, _copper.Settlement.Id, _tin.Worksite.Id, _tin.Town.Id);
        _shipments = new(_region.World, _region.Stocks, _access);
    }

    public static SettlementSession Start(ulong seed) => new(seed);

    public SettlementView View() => new(_copper.Settlement.Name, _turn, _region.World.Tick, _access.Permitted,
        _region.Stocks.Quantity(_tin.Stock, RegionalProduction.TinOre),
        AtSmithy(RegionalProduction.TinOre), AtSmithy(RegionalProduction.Bronze), _lastTurn, _access.LatestDecision,
        AtSmithy(RegionalProduction.Timber), AtSmithy(RegionalProduction.CopperOre),
        AtSmithy(RegionalProduction.Fuel), CanAdvance);

    public bool TryApply(SettlementCommand command)
    {
        if (_commands.Count == MaxCommands)
            return false;

        switch (command)
        {
            case SettlementCommand.AllowTin:
            case SettlementCommand.DenyTin:
                if (!_access.TrySetPermit(_copper.Settlement.Id, command == SettlementCommand.AllowTin))
                    return false;
                break;
            case SettlementCommand.Advance:
                if (!CanAdvance)
                    return false;
                Advance();
                break;
            default:
                return false;
        }

        _commands.Add(command);
        return true;
    }

    private bool CanAdvance => _turn < MaxTurns && _commands.Count < MaxCommands;

    private void Advance()
    {
        Wait(_copper.Worker.Id);
        foreach (GeneratedRegionalTown town in _region.Towns)
            MoveWorkerToWorksite(town);

        foreach (CohortWorkResult work in _cohorts.WorkAll())
            if (work.Status is not (CohortWorkStatus.Produced or CohortWorkStatus.Depleted))
                throw new InvalidOperationException($"The settlement worksite failed: {work.Status}.");

        long tinDelivered = 0;
        bool tinDenied = false;
        foreach (GeneratedRegionalTown town in _region.Towns)
        {
            CommodityId commodity = town.Deposit.Commodity;
            long quantity = _region.Stocks.Quantity(town.Stock, commodity);
            if (quantity == 0)
                continue;

            if (!_shipments.TryDispatch(_region.Graph, town.Stock, town.TransitStock, _copper.TownStock,
                    commodity, quantity, out var shipment) || shipment is null)
            {
                if (town.Purpose != RegionalTownPurpose.TinMining || _access.Permitted)
                    throw new InvalidOperationException($"The {town.Town.Name} shipment could not depart.");
                tinDenied = true;
                continue;
            }

            while (_region.World.Tick < shipment.ArrivalDueTick)
                Wait(town.Worker.Id);
            if (!_shipments.TryArrive(_region.Graph, shipment.Id))
                throw new InvalidOperationException($"The {town.Town.Name} shipment could not settle.");
            if (town.Purpose == RegionalTownPurpose.TinMining)
                tinDelivered = shipment.Quantity;
        }

        CommodityStocks stocks = _region.Stocks;
        StockAccount smithy = _copper.TownStock;
        RegionalRecipes.TryMakeFuel(stocks, smithy, out _);
        RegionalRecipes.TrySmelt(stocks, smithy, out var batch, out var missingInput);
        RegionalRecipes.TryRepair(stocks, smithy, out var demand);
        SettlementTurnReason reason = missingInput?.Value switch
        {
            null => SettlementTurnReason.Produced,
            "base:tin_ore" => tinDenied ? SettlementTurnReason.TinAccessDenied : SettlementTurnReason.MissingTin,
            "base:copper_ore" => SettlementTurnReason.MissingCopper,
            "base:fuel" => SettlementTurnReason.MissingFuel,
            _ => throw new InvalidOperationException("Unexpected smithy input.")
        };
        _lastTurn = new(batch?.Outputs.Single().Quantity ?? 0, demand?.Inputs.Single().Quantity ?? 0,
            tinDelivered, reason, tinDenied);
        ++_turn;
    }

    private void MoveWorkerToWorksite(GeneratedRegionalTown town)
    {
        EntityId actor = town.Worker.Id;
        RegionalPath path = _region.Graph.FindPath(_region.World.Actor(actor).Place, town.Worksite.Id)
            ?? throw new InvalidOperationException("The generated worksite is unreachable.");
        foreach (EntityId next in path.Nodes.Skip(1))
            if (!_region.World.TryApply(actor, new WorldIntent.Move(next)).Accepted)
                throw new InvalidOperationException("The world rejected its worksite route.");
    }

    private void Wait(EntityId actor)
    {
        if (!_region.World.TryApply(actor, new WorldIntent.Wait()).Accepted)
            throw new InvalidOperationException("Could not advance the settlement clock.");
    }

    private long AtSmithy(CommodityId commodity) => _region.Stocks.Quantity(_copper.TownStock, commodity);

    public string Save() => JsonSerializer.Serialize(new SessionSave(
        FormatVersion, _region.Revision, _region.Seed, [.. _commands], _turn, _region.World.Tick, StateHash()),
        SaveOptions);

    public static SettlementSession Load(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        if (json.Length > MaxSaveCharacters)
            throw new InvalidDataException("Settlement save exceeds the command log bound.");

        SessionSave save;
        try
        {
            save = JsonSerializer.Deserialize<SessionSave>(json, SaveOptions)
                ?? throw new InvalidDataException("Missing settlement save.");
        }
        catch (JsonException error)
        {
            throw new InvalidDataException("Malformed settlement save.", error);
        }

        if (save.Version != FormatVersion || save.GenesisRevision != RegionalGenesis.Revision
            || save.Commands is null || save.Commands.Length > MaxCommands || save.Turn < 0 || save.Turn > MaxTurns
            || save.Tick < 0 || save.StateHash is not { Length: 64 })
            throw new InvalidDataException("Unsupported or invalid settlement save.");

        SettlementSession session = Start(save.Seed);
        foreach (SettlementCommand command in save.Commands)
            if (!session.TryApply(command))
                throw new InvalidDataException("Settlement save contains a rejected command.");

        if (session._turn != save.Turn || session._region.World.Tick != save.Tick
            || !string.Equals(session.StateHash(), save.StateHash, StringComparison.Ordinal))
            throw new InvalidDataException("Settlement save did not reproduce its recorded state.");
        return session;
    }

    private string StateHash()
    {
        string state = JsonSerializer.Serialize(new
        {
            World = _region.World.Capture(),
            Stocks = _region.Stocks.Capture(),
            View = View()
        });
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(state)));
    }

    private sealed record SessionSave(
        [property: JsonRequired] int Version,
        [property: JsonRequired] int GenesisRevision,
        [property: JsonRequired] ulong Seed,
        [property: JsonRequired] SettlementCommand[] Commands,
        [property: JsonRequired] int Turn,
        [property: JsonRequired] long Tick,
        [property: JsonRequired] string StateHash);
}
