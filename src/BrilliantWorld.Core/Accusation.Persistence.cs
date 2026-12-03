using System.Text.Json;
using System.Text.Json.Serialization;

namespace BrilliantWorld.Core;

public sealed partial class Accusation
{
    public string SaveSnapshot() => JsonSerializer.Serialize(CaptureSnapshot());

    public static Accusation LoadSnapshot(string json)
    {
        FixtureSnapshot snapshot;
        try
        {
            snapshot = JsonSerializer.Deserialize<FixtureSnapshot>(json)
                ?? throw new InvalidDataException("Snapshot is empty.");
        }
        catch (JsonException error)
        {
            throw new InvalidDataException("Snapshot JSON is invalid.", error);
        }

        if (!IsKnownVersion(snapshot.Version) || snapshot.Inputs is null
            || snapshot.Events is null || snapshot.Journal is null
            || snapshot.Inputs.Length > LastTurn)
            throw new InvalidDataException("Unsupported or invalid snapshot header.");

        return new Accusation(snapshot.Seed, snapshot.Version, snapshot);
    }

    public string? FirstDivergence(Accusation other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return FirstDivergence(CaptureSnapshot(), other.CaptureSnapshot());
    }

    private FixtureSnapshot CaptureSnapshot() => new(
        _version, _seed, World, _clock.Capture(), _response, _verifiedId,
        _inputs.ToArray(), _events.ToArray(), _journal.ToArray());

    private void ValidateSnapshot(FixtureSnapshot snapshot)
    {
        // The bounded fixture has an inexpensive replay oracle. The restored instance takes its state
        // from the snapshot after validation. Unbounded world snapshots validate their own invariants.
        var expected = new Accusation(_seed, _version, null);
        foreach (PlayerAction action in snapshot.Inputs)
            if (!expected.TryAct(action))
                throw new InvalidDataException($"Snapshot has an invalid input at action {expected.Turn + 1}.");
        string? divergence = FirstDivergence(expected.CaptureSnapshot(), snapshot);
        if (divergence is not null)
            throw new InvalidDataException($"Snapshot diverges from valid fixture state: {divergence}");
    }

    private static string? FirstDivergence(FixtureSnapshot expected, FixtureSnapshot actual)
    {
        if (expected.Version != actual.Version || expected.World != actual.World || expected.Seed != actual.Seed)
            return "world identity or seed differs.";
        return FirstDifference(expected.Inputs, actual.Inputs, "input")
            ?? FirstDifference(expected.Events, actual.Events, "event")
            ?? FirstDifference(expected.Journal, actual.Journal, "journal entry")
            ?? (expected.Clock != actual.Clock ? "clock differs." : null)
            ?? (expected.Response != actual.Response ? "town response differs." : null)
            ?? (expected.Verified != actual.Verified ? "verified evidence differs." : null);
    }

    private static string? FirstDifference<T>(T[] expected, T[] actual, string label)
    {
        int count = Math.Min(expected.Length, actual.Length);
        for (int index = 0; index < count; ++index)
            if (!EqualityComparer<T>.Default.Equals(expected[index], actual[index]))
                return $"{label} {index + 1} differs.";
        return expected.Length == actual.Length ? null : $"{label} {count + 1} is absent from one run.";
    }

    private sealed record FixtureEvent(WorldEvent Header, string Detail);

    private sealed record FixtureSnapshot(
        [property: JsonRequired] int Version,
        [property: JsonRequired] uint Seed,
        [property: JsonRequired] WorldId World,
        [property: JsonRequired] ClockState Clock,
        [property: JsonRequired] TownResponse Response,
        EventId? Verified,
        [property: JsonRequired] PlayerAction[] Inputs,
        [property: JsonRequired] FixtureEvent[] Events,
        [property: JsonRequired] JournalEntry[] Journal);
}
