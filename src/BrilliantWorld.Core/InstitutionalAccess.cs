namespace BrilliantWorld.Core;

public sealed record InstitutionalAccessDecision(long Sequence, long Tick, EntityId Controller, bool Permitted);

/// <summary>Controls dispatch across a single booked link in an existing world.</summary>
public sealed class InstitutionalAccess
{
    private readonly WorldModel _world;
    private readonly Dictionary<(EntityId From, EntityId To), long> _passages;
    private readonly List<InstitutionalAccessDecision> _decisions = [];

    public InstitutionalAccess(WorldModel world, EntityId controller, EntityId from, EntityId to,
        bool initiallyAllowed = true)
    {
        ArgumentNullException.ThrowIfNull(world);
        WorldModelState state = world.Capture();
        ControllerName = state.Institutions.FirstOrDefault(entry => entry.Id == controller)?.Name
            ?? state.Settlements.FirstOrDefault(entry => entry.Id == controller)?.Name
            ?? throw new ArgumentException("The controller must be a registered institution or settlement.", nameof(controller));

        _passages = state.Passages.ToDictionary(passage => (passage.From, passage.To), passage => passage.Duration);
        if (!_passages.ContainsKey((from, to)) || !_passages.ContainsKey((to, from)))
            throw new ArgumentException("The controlled route must identify an existing regional link.", nameof(from));

        _world = world;
        Controller = controller;
        From = from;
        To = to;
        Permitted = initiallyAllowed;
    }

    public EntityId Controller { get; }
    public string ControllerName { get; }
    public EntityId From { get; }
    public EntityId To { get; }
    public bool Permitted { get; private set; }
    public IReadOnlyList<InstitutionalAccessDecision> Decisions => _decisions.AsReadOnly();
    public InstitutionalAccessDecision? LatestDecision => _decisions.Count == 0 ? null : _decisions[^1];

    public bool TrySetPermit(EntityId authority, bool permit)
    {
        if (authority != Controller || permit == Permitted)
            return false;

        Permitted = permit;
        _decisions.Add(new(_decisions.Count + 1L, _world.Tick, authority, permit));
        return true;
    }

    internal bool IsBoundTo(WorldModel world) => ReferenceEquals(_world, world);

    internal bool Allows(RegionalPath route)
    {
        long duration = 0;
        for (int index = 1; index < route.Nodes.Count; ++index)
        {
            var edge = (From: route.Nodes[index - 1], To: route.Nodes[index]);
            bool controlled = edge == (From, To) || edge == (To, From);
            if ((controlled && !Permitted)
                || !_passages.TryGetValue(edge, out long stepDuration)
                || stepDuration > long.MaxValue - duration)
                return false;

            duration += stepDuration;
        }

        return duration == route.Duration;
    }
}
