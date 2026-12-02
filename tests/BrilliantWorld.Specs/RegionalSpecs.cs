using BrilliantWorld.Core;

internal static class RegionalSpecs
{
    public static void Run()
    {
        var world = new WorldId(new Guid("00000000-0000-0000-0000-000000000042"));
        var home = new EntityId(world, 1);
        var ford = new EntityId(world, 2);
        var ridge = new EntityId(world, 3);
        var town = new EntityId(world, 4);
        var quarry = new EntityId(world, 5);
        RegionalNode[] nodes = [new(home), new(ford, 1), new(ridge), new(town, 2), new(quarry)];
        RegionalRoute[] routes = [new(home, ridge, 2), new(ridge, town, 3), new(home, ford, 1),
            new(ford, town, 3), new(town, quarry, 1)];
        var graph = new RegionalGraph(world, nodes, routes);

        CheckPath(graph.FindPath(home, town), 7, home, ford, town);
        var reordered = new RegionalGraph(world, nodes.Reverse(), routes.Reverse().Select(
            route => route with { From = route.To, To = route.From }));
        CheckPath(reordered.FindPath(home, town), 7, home, ford, town);
        CheckPath(graph.FindPath(town, home), 5, town, ridge, home);
        CheckPath(graph.FindPath(town, town), 0, town);

        var fordClosed = graph.WithRouteOpen(ford, home, false);
        CheckPath(fordClosed.FindPath(home, quarry), 8, home, ridge, town, quarry);
        CheckPath(graph.FindPath(home, town), 7, home, ford, town);
        CheckPath(fordClosed.WithRouteOpen(ford, home, true).FindPath(home, town), 7, home, ford, town);
        Check(fordClosed.WithRouteOpen(home, ridge, false).FindPath(home, quarry) is null,
            "Closing the last viable route allowed remote travel.");

        var costly = new RegionalGraph(world, nodes,
            [new(home, ford, 1), new(ford, town, 3), new(home, ridge, 2), new(ridge, town, 4)]);
        CheckPath(costly.FindPath(home, town), 7, home, ford, town);
        CheckPath(costly.WithRouteOpen(home, ford, false).FindPath(home, town), 8, home, ridge, town);
        Check(graph.OpenPassages().SequenceEqual(reordered.OpenPassages()),
            "Authoring order changed authoritative passages.");
        VerifyMovement(costly, nodes, home, ford, ridge, town);

        var outsider = new EntityId(new WorldId(new Guid("00000000-0000-0000-0000-000000000043")), 1);
        Reject(() => new RegionalGraph(world, [new(home), new(outsider)], []));
        Reject(() => new RegionalGraph(world, nodes, [new(home, outsider, 1)]));
        Reject(() => new RegionalGraph(world, nodes, [new(home, ford, 1), new(ford, home, 1)]));
        Reject(() => new RegionalGraph(world, [new(home, -1)], []));
        Reject(() => new RegionalGraph(world, nodes, [new(home, ford, 0)]));
        Reject(() => graph.FindPath(home, outsider));
    }

    private static void VerifyMovement(RegionalGraph graph, RegionalNode[] nodes, EntityId home,
        EntityId ford, EntityId ridge, EntityId town)
    {
        var traveler = new EntityId(graph.World, 10);
        var merchant = new EntityId(graph.World, 11);
        var cargo = new EntityId(graph.World, 12);
        var settlement = new EntityId(graph.World, 13);
        WorldModel NewWorld(RegionalGraph region) => WorldModel.Restore(new WorldModelState(
            WorldModel.SnapshotVersion, graph.World, new ClockState(0),
            [new(traveler, "Traveler", home), new(merchant, "Merchant", town)],
            [.. nodes.Select(node => new WorldPlace(node.Id, $"Place {node.Id.LocalId}",
                node.Id == town ? settlement : null))],
            [new(cargo, "cargo", traveler, traveler, null)],
            [new(settlement, "Market town")], [], [], region.OpenPassages(), []));

        RegionalGraph detour = graph.WithRouteOpen(home, ford, false);
        WorldModel moving = NewWorld(detour);
        RegionalPath path = detour.FindPath(home, town)
            ?? throw new InvalidOperationException("The detour has no route.");
        Check(!moving.TryApply(traveler, new WorldIntent.Move(town)).Accepted,
            "Move skipped the intermediate regional node.");
        foreach (EntityId next in path.Nodes.Skip(1))
            Check(moving.TryApply(traveler, new WorldIntent.Move(next)).Accepted, "The chosen route could not be traversed.");
        Check(moving.Tick == path.Duration && moving.Actor(traveler).Place == town, "World time diverged from the route estimate.");
        Check(moving.TryApply(traveler, new WorldIntent.HandOver(cargo, merchant)).Accepted,
            "A traveler arriving at the destination could not hand over cargo.");

        WorldModel stranded = NewWorld(detour.WithRouteOpen(home, ridge, false));
        string before = stranded.SaveSnapshot();
        Check(!stranded.TryApply(traveler, new WorldIntent.Move(ford)).Accepted
            && !stranded.TryApply(traveler, new WorldIntent.Move(ridge)).Accepted
            && !stranded.TryApply(traveler, new WorldIntent.HandOver(cargo, merchant)).Accepted,
            "A closed route allowed movement or remote exchange.");
        Check(stranded.SaveSnapshot() == before, "Blocked travel or remote exchange mutated the world.");
    }

    private static void CheckPath(RegionalPath? path, long duration, params EntityId[] nodes) =>
        Check(path is not null && path.Duration == duration && path.Nodes.SequenceEqual(nodes),
            $"Expected a path of duration {duration} through {string.Join(", ", nodes.Select(node => node.LocalId))}.");

    private static void Reject(Action action)
    {
        try
        {
            action();
        }
        catch (ArgumentException)
        {
            return;
        }
        throw new InvalidOperationException("An invalid regional graph or target was accepted.");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
