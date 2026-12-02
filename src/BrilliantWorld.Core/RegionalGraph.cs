namespace BrilliantWorld.Core;

public sealed record RegionalNode(EntityId Id, int TerrainCost = 0);

public sealed record RegionalRoute(EntityId From, EntityId To, int RouteCost, bool Open = true);

public sealed record RegionalPath(IReadOnlyList<EntityId> Nodes, long Duration);

/// <summary>Undirected regional routes. Travel pays the route and the terrain at the arrival node.</summary>
public sealed class RegionalGraph
{
    private readonly Dictionary<EntityId, RegionalNode> _nodes;
    private readonly RegionalRoute[] _routes;
    private readonly Dictionary<EntityId, List<(EntityId Destination, int RouteCost)>> _outgoing;

    public RegionalGraph(WorldId world, IEnumerable<RegionalNode> nodes, IEnumerable<RegionalRoute> routes)
    {
        if (world.Value == Guid.Empty)
            throw new ArgumentException("A region needs a world identity.", nameof(world));
        ArgumentNullException.ThrowIfNull(nodes);
        ArgumentNullException.ThrowIfNull(routes);
        World = world;
        _nodes = [];
        foreach (RegionalNode node in nodes)
        {
            if (node is null || node.Id.World != World || node.Id.LocalId <= 0 || node.TerrainCost < 0)
                throw new ArgumentException("Every node needs a local world identity and nonnegative terrain cost.", nameof(nodes));
            if (!_nodes.TryAdd(node.Id, node))
                throw new ArgumentException($"Duplicate regional node {node.Id.LocalId}.", nameof(nodes));
        }
        if (_nodes.Count == 0)
            throw new ArgumentException("A region needs at least one node.", nameof(nodes));

        _outgoing = _nodes.Keys.ToDictionary(id => id, _ => new List<(EntityId Destination, int RouteCost)>());
        var pairs = new HashSet<(EntityId, EntityId)>();
        _routes = routes.ToArray();
        foreach (RegionalRoute route in _routes)
        {
            if (route is null || route.From == route.To || !_nodes.ContainsKey(route.From)
                || !_nodes.ContainsKey(route.To) || route.RouteCost <= 0)
                throw new ArgumentException("Every route must connect different known nodes at a positive cost.", nameof(routes));

            (EntityId, EntityId) pair = route.From.LocalId < route.To.LocalId
                ? (route.From, route.To)
                : (route.To, route.From);
            if (!pairs.Add(pair))
                throw new ArgumentException($"Duplicate route {pair.Item1.LocalId} to {pair.Item2.LocalId}.", nameof(routes));

            if (route.Open)
            {
                _outgoing[route.From].Add((route.To, route.RouteCost));
                _outgoing[route.To].Add((route.From, route.RouteCost));
            }
        }
    }

    public WorldId World { get; }

    /// <summary>Directed movement passages for this graph state, ordered by stable identities.</summary>
    public LocalPassage[] OpenPassages() =>
        [.. _outgoing.OrderBy(entry => entry.Key.LocalId)
            .SelectMany(entry => entry.Value.OrderBy(edge => edge.Destination.LocalId)
                .Select(edge => new LocalPassage(entry.Key, edge.Destination, Cost(edge.Destination, edge.RouteCost))))];

    public RegionalGraph WithRouteOpen(EntityId from, EntityId to, bool open)
    {
        int index = Array.FindIndex(_routes, route =>
            (route.From == from && route.To == to) || (route.From == to && route.To == from));
        if (index < 0)
            throw new ArgumentException("The two nodes do not identify a regional route.", nameof(to));
        if (_routes[index].Open == open)
            return this;

        var routes = (RegionalRoute[])_routes.Clone();
        routes[index] = routes[index] with { Open = open };
        return new RegionalGraph(World, _nodes.Values, routes);
    }

    public RegionalPath? FindPath(EntityId from, EntityId to)
    {
        if (!_nodes.ContainsKey(from))
            throw new ArgumentException("The departure node is outside this region.", nameof(from));
        if (!_nodes.ContainsKey(to))
            throw new ArgumentException("The destination node is outside this region.", nameof(to));

        var distance = new Dictionary<EntityId, long> { [from] = 0 };
        var parent = new Dictionary<EntityId, EntityId>();
        // Positive route costs settle every equal-cost candidate's predecessor first.
        // Frontier ties are ordered by stable ID and strictly better paths replace the first route.
        var frontier = new PriorityQueue<EntityId, (long Duration, int LocalId)>();
        frontier.Enqueue(from, (0, from.LocalId));
        while (frontier.TryDequeue(out EntityId current, out var priority))
        {
            if (distance[current] != priority.Duration)
                continue;
            if (current == to)
            {
                var path = new List<EntityId> { to };
                while (current != from)
                {
                    current = parent[current];
                    path.Add(current);
                }
                path.Reverse();
                return new RegionalPath(path.AsReadOnly(), priority.Duration);
            }

            foreach (var (destination, routeCost) in _outgoing[current])
            {
                long next = checked(priority.Duration + Cost(destination, routeCost));
                if (distance.TryGetValue(destination, out long known) && known <= next)
                    continue;
                distance[destination] = next;
                parent[destination] = current;
                frontier.Enqueue(destination, (next, destination.LocalId));
            }
        }
        return null;
    }

    private long Cost(EntityId destination, int routeCost) => (long)routeCost + _nodes[destination].TerrainCost;
}
