using System.Text.Json;
using System.Text.Json.Serialization;

namespace BrilliantWorld.Core;

public sealed record WorldActor(EntityId Id, string Name, EntityId Place);
public sealed record WorldPlace(EntityId Id, string Name, EntityId? Settlement = null);
public sealed record WorldSettlement(EntityId Id, string Name);
public sealed record WorldInstitution(EntityId Id, string Name, EntityId Seat);
public sealed record WorldRelationship(EntityId From, EntityId To, int Trust);
// The initial world model holds passages fixed for the life of a snapshot.
public sealed record LocalPassage(EntityId From, EntityId To, long Duration);

public sealed record WorldItem(EntityId Id, string Definition, EntityId Owner, EntityId? Holder,
    EntityId? GroundPlace, EventId? LastTransfer = null);

public sealed record WorldModelState(int Version, WorldId World, [property: JsonRequired] ClockState Clock,
    WorldActor[] Actors, WorldPlace[] Places, WorldItem[] Items, WorldSettlement[] Settlements,
    WorldInstitution[] Institutions, WorldRelationship[] Relationships, LocalPassage[] Passages,
    WorldActionTrace[] Traces);

/// <summary>The initial authoritative entity model. Simulation actions are submitted by a single writer.</summary>
public sealed partial class WorldModel
{
    public const int SnapshotVersion = 1;
    private readonly SimulationClock _clock;
    private readonly Dictionary<EntityId, WorldActor> _actors;
    private readonly Dictionary<EntityId, WorldPlace> _places;
    private readonly Dictionary<EntityId, WorldItem> _items;
    private readonly Dictionary<EntityId, WorldSettlement> _settlements;
    private readonly Dictionary<EntityId, WorldInstitution> _institutions;
    private readonly Dictionary<(EntityId From, EntityId To), WorldRelationship> _relationships;
    private readonly Dictionary<(EntityId From, EntityId To), LocalPassage> _passages;
    private readonly List<WorldActionTrace> _traces;
    private readonly EpistemicState _knowledge;

    private WorldModel(WorldModelState state)
    {
        Require(state.Version == SnapshotVersion, $"Unsupported world-model snapshot version {state.Version}.");
        Require(state.World.Value != Guid.Empty, "Missing world identity.");
        World = state.World;
        _clock = SimulationClock.Restore(state.Clock);

        var identities = new HashSet<EntityId>();
        _actors = Index(state.Actors, actor => actor.Id, identities);
        _places = Index(state.Places, place => place.Id, identities);
        _items = Index(state.Items, item => item.Id, identities);
        _settlements = Index(state.Settlements, settlement => settlement.Id, identities);
        _institutions = Index(state.Institutions, institution => institution.Id, identities);

        foreach (var place in _places.Values)
        {
            Require(!string.IsNullOrWhiteSpace(place.Name), "Unnamed place.");
            Require(place.Settlement is not { } settlement || _settlements.ContainsKey(settlement),
                $"Unknown settlement for place {place.Id.LocalId}.");
        }
        foreach (var actor in _actors.Values)
        {
            Require(!string.IsNullOrWhiteSpace(actor.Name), "Unnamed actor.");
            Require(_places.ContainsKey(actor.Place), $"Unknown place for actor {actor.Id.LocalId}.");
        }
        foreach (var settlement in _settlements.Values)
            Require(!string.IsNullOrWhiteSpace(settlement.Name), "Unnamed settlement.");
        foreach (var institution in _institutions.Values)
        {
            Require(!string.IsNullOrWhiteSpace(institution.Name), "Unnamed institution.");
            Require(_places.ContainsKey(institution.Seat), $"Unknown seat for institution {institution.Id.LocalId}.");
        }
        foreach (var item in _items.Values)
        {
            Require(!string.IsNullOrWhiteSpace(item.Definition), "Missing item definition.");
            Require(_actors.ContainsKey(item.Owner) || _institutions.ContainsKey(item.Owner),
                $"Unknown owner of item {item.Id.LocalId}.");
            if (item.Holder is { } holder)
                Require(_actors.ContainsKey(holder) && item.GroundPlace is null,
                    $"Invalid held placement for item {item.Id.LocalId}.");
            else
                Require(item.GroundPlace is { } ground && _places.ContainsKey(ground),
                    $"Invalid ground placement for item {item.Id.LocalId}.");
        }

        _relationships = [];
        foreach (var relationship in Rows(state.Relationships))
        {
            Require(relationship.From != relationship.To && _actors.ContainsKey(relationship.From)
                && _actors.ContainsKey(relationship.To), "Invalid relationship endpoints.");
            Require(_relationships.TryAdd((relationship.From, relationship.To), relationship),
                "Duplicate directed relationship.");
        }
        _passages = [];
        foreach (var passage in Rows(state.Passages))
        {
            Require(passage.From != passage.To && _places.ContainsKey(passage.From)
                && _places.ContainsKey(passage.To) && passage.Duration > 0, "Invalid local passage.");
            Require(_passages.TryAdd((passage.From, passage.To), passage), "Duplicate directed passage.");
        }
        _traces = [.. Rows(state.Traces)];
        ValidateHistory();
        _knowledge = RestoreKnowledge();
    }

    public WorldId World { get; }
    public long Tick => _clock.Tick;
    public WorldActor Actor(EntityId id) => _actors[id];
    public WorldItem Item(EntityId id) => _items[id];

    // Held objects follow their actor without duplicating the authoritative place.
    public EntityId ItemPlace(EntityId item)
    {
        WorldItem entry = _items[item];
        return entry.Holder is { } holder ? _actors[holder].Place : entry.GroundPlace!.Value;
    }

    public WorldModelState Capture() => new(SnapshotVersion, World, _clock.Capture(),
        [.. _actors.Values.OrderBy(x => x.Id.LocalId)],
        [.. _places.Values.OrderBy(x => x.Id.LocalId)],
        [.. _items.Values.OrderBy(x => x.Id.LocalId)],
        [.. _settlements.Values.OrderBy(x => x.Id.LocalId)],
        [.. _institutions.Values.OrderBy(x => x.Id.LocalId)],
        [.. _relationships.Values.OrderBy(x => x.From.LocalId).ThenBy(x => x.To.LocalId)],
        [.. _passages.Values.OrderBy(x => x.From.LocalId).ThenBy(x => x.To.LocalId)],
        [.. _traces]);

    public static WorldModel Restore(WorldModelState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        return new(state);
    }

    public string SaveSnapshot() => JsonSerializer.Serialize(Capture());

    public static WorldModel LoadSnapshot(string json)
    {
        try
        {
            return Restore(JsonSerializer.Deserialize<WorldModelState>(json)
                ?? throw new InvalidDataException("Missing world-model snapshot."));
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException("Malformed world-model snapshot.", ex);
        }
    }

    private Dictionary<EntityId, T> Index<T>(T[]? rows, Func<T, EntityId> getId, HashSet<EntityId> identities)
        where T : class
    {
        var result = new Dictionary<EntityId, T>();
        foreach (T row in Rows(rows))
        {
            EntityId id = getId(row);
            Require(id.World == World && id.LocalId > 0 && identities.Add(id),
                $"Invalid or duplicate {typeof(T).Name} identity {id.LocalId}.");
            result.Add(id, row);
        }
        return result;
    }

    private static T[] Rows<T>(T[]? rows) where T : class
    {
        if (rows is null || rows.Any(row => row is null))
            throw new InvalidDataException($"Missing {typeof(T).Name} snapshot section or record.");
        return rows;
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidDataException(message);
    }
}
