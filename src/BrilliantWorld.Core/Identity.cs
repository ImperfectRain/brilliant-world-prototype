namespace BrilliantWorld.Core;

public readonly record struct WorldId(Guid Value);
public readonly record struct EntityId(WorldId World, int LocalId);
public readonly record struct EventId(WorldId World, int Sequence);

public enum EntityKind { Actor, Place, Item }
public sealed record IdentifiedEntity(EntityId Id, EntityKind Kind, string Name);
