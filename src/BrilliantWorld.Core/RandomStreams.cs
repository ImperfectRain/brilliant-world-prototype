using System.Text.Json.Serialization;

namespace BrilliantWorld.Core;

public readonly record struct RandomStreamPosition(
    [property: JsonRequired] string Name,
    [property: JsonRequired] ulong Draws);

public sealed record RandomStreamsState(
    [property: JsonRequired] int Version,
    [property: JsonRequired] ulong Seed,
    [property: JsonRequired] RandomStreamPosition[] Streams);

/// <summary>Seeded simulation randomness with a separate draw position for each ordinal stream name.</summary>
public sealed class RandomStreams(ulong seed)
{
    public const int StateVersion = 1;
    private const ulong Increment = 0x9e3779b97f4a7c15UL;
    private readonly Dictionary<string, Stream> _streams = new(StringComparer.Ordinal);

    public ulong NextUInt64(string stream)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(stream);
        if (!_streams.TryGetValue(stream, out Stream? state))
        {
            state = new Stream(KeyFor(stream), 0);
            _streams.Add(stream, state);
        }

        state.Draws = checked(state.Draws + 1);
        return Mix(unchecked(state.Key + state.Draws * Increment));
    }

    public int NextInt(string stream, int exclusiveMaximum)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(exclusiveMaximum);
        ulong bound = (ulong)exclusiveMaximum;
        // Reject the short initial residue before applying modulo to avoid bias.
        ulong threshold = unchecked(0UL - bound) % bound;
        ulong value;
        do
        {
            value = NextUInt64(stream);
        }
        while (value < threshold);

        return (int)(value % bound);
    }

    public RandomStreamsState Capture() => new(
        StateVersion,
        seed,
        _streams.OrderBy(entry => entry.Key, StringComparer.Ordinal)
            .Select(entry => new RandomStreamPosition(entry.Key, entry.Value.Draws))
            .ToArray());

    public static RandomStreams Restore(RandomStreamsState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        if (state.Version != StateVersion || state.Streams is null)
            throw new InvalidDataException("Unsupported or incomplete random stream state.");

        var restored = new RandomStreams(state.Seed);
        foreach (RandomStreamPosition position in state.Streams)
        {
            if (string.IsNullOrWhiteSpace(position.Name) || position.Draws == 0)
                throw new InvalidDataException("A saved stream needs a name and a positive draw position.");
            if (!restored._streams.TryAdd(position.Name, new Stream(restored.KeyFor(position.Name), position.Draws)))
                throw new InvalidDataException($"Duplicate random stream '{position.Name}'.");
        }

        return restored;
    }

    private ulong KeyFor(string name)
    {
        // FNV-1a over ordinal UTF-16 code units, low byte first, followed by SplitMix64.
        // The byte order, constants, and mixing are part of the versioned save contract.
        const ulong basis = 14695981039346656037UL;
        const ulong prime = 1099511628211UL;
        ulong hash = basis;
        foreach (char unit in name)
        {
            hash = unchecked((hash ^ (byte)unit) * prime);
            hash = unchecked((hash ^ ((ulong)unit >> 8)) * prime);
        }

        return Mix(seed ^ hash);
    }

    private static ulong Mix(ulong value)
    {
        value = unchecked((value ^ (value >> 30)) * 0xbf58476d1ce4e5b9UL);
        value = unchecked((value ^ (value >> 27)) * 0x94d049bb133111ebUL);
        return value ^ (value >> 31);
    }

    private sealed class Stream(ulong key, ulong draws)
    {
        public ulong Key { get; } = key;
        public ulong Draws { get; set; } = draws;
    }
}
