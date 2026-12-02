using System.Text.Json;
using BrilliantWorld.Core;

internal static class ClockSpecs
{
    public static void Run()
    {
        RoundTripClockAndStreams();
        VerifyIndependentStreams();
        RejectInvalidState();
    }

    private static void RoundTripClockAndStreams()
    {
        var clock = new SimulationClock();
        clock.Advance(15);
        clock.Advance(0);
        var streams = new RandomStreams(42);
        Check(streams.NextUInt64("fixture") == 0xee56344a8c11135aUL, "Named stream algorithm changed.");
        Check(streams.NextUInt64("fixture") == 0x27d347000f33dddbUL, "Named stream position did not advance.");
        streams.NextInt("actor", 3);
        streams.NextUInt64("harbor/水");
        var token = new KernelToken(clock.Capture(), streams.Capture());
        string json = JsonSerializer.Serialize(token);
        KernelToken reloaded = JsonSerializer.Deserialize<KernelToken>(json)
            ?? throw new InvalidOperationException("Clock and RNG token did not reload.");
        var restoredClock = SimulationClock.Restore(reloaded.Clock);
        var restoredStreams = RandomStreams.Restore(reloaded.Random);
        clock.Advance(30);
        restoredClock.Advance(30);
        Check(clock.Tick == 45 && clock.Capture() == restoredClock.Capture(), "Restored clock diverged.");
        Check(restoredStreams.NextUInt64("fixture") == 0x9b487a4edd0975dfUL, "Restored stream position changed.");
        Check(restoredStreams.Capture().Streams.Single(entry => entry.Name == "fixture").Draws == 3,
            "Restored stream recorded the wrong position.");
        Check(restoredStreams.NextInt("actor", 19) == streams.NextInt("actor", 19)
            && restoredStreams.NextUInt64("harbor/水") == streams.NextUInt64("harbor/水")
            && restoredStreams.NextUInt64("new stream") == streams.NextUInt64("new stream"),
            "Restoring changed an existing or unopened stream.");
        Check(token.Random.Streams.Single(entry => entry.Name == "fixture").Draws == 2,
            "A captured token changed while its stream advanced.");
    }

    private static void VerifyIndependentStreams()
    {
        var forward = new RandomStreams(654);
        var reverse = new RandomStreams(654);
        ulong reverseTrade = reverse.NextUInt64("trade");
        ulong first = forward.NextUInt64("actor");
        Check(first == reverse.NextUInt64("actor"), "Same seed and stream did not reproduce.");
        ulong forwardTrade = forward.NextUInt64("trade");
        Check(reverseTrade == forwardTrade, "Creating streams in a different order changed a draw.");
        for (int draw = 0; draw < 20; draw++)
            forward.NextUInt64("actor");
        Check(forward.NextUInt64("trade") == reverse.NextUInt64("trade"), "An independent stream influenced trade.");
        for (int draw = 0; draw < 20; draw++)
            reverse.NextUInt64("actor");
        Check(JsonSerializer.Serialize(forward.Capture()) == JsonSerializer.Serialize(reverse.Capture()),
            "Stream draw order changed canonical serialized state.");
        Check(new RandomStreams(654).NextUInt64("trade") != first, "Two named streams did not separate.");
        Check(new RandomStreams(653).NextUInt64("actor") != first, "Different seeds did not separate.");

        var rng = new RandomStreams(1);
        for (int draw = 0; draw < 128; draw++)
            Check(rng.NextInt("bounded", 19) is >= 0 and < 19, "Bounded draw returned an invalid value.");
        Check(rng.NextInt("bounded", 1) == 0, "A single-value bound returned a nonzero result.");
    }

    private static void RejectInvalidState()
    {
        var clock = SimulationClock.Restore(new ClockState(long.MaxValue));
        Reject<OverflowException>(() => clock.Advance(1));
        Reject<ArgumentOutOfRangeException>(() => clock.Advance(-1));
        Reject<InvalidDataException>(() => SimulationClock.Restore(new ClockState(-1)));
        Check(clock.Tick == long.MaxValue, "Rejected time advancement changed time.");
        Reject<JsonException>(() => JsonSerializer.Deserialize<ClockState>("{}"));

        var streams = new RandomStreams(1);
        Reject<ArgumentOutOfRangeException>(() => streams.NextInt("test", 0));
        Reject<ArgumentException>(() => streams.NextUInt64(""));
        Check(streams.Capture().Streams.Length == 0, "Rejected draw allocated a stream.");
        Reject<InvalidDataException>(() => RandomStreams.Restore(new RandomStreamsState(999, 1, [])));
        Reject<InvalidDataException>(() => RandomStreams.Restore(new RandomStreamsState(1, 1,
            [new("actor", 1), new("actor", 2)])));
        Reject<InvalidDataException>(() => RandomStreams.Restore(new RandomStreamsState(1, 1, [new("actor", 0)])));
        var exhausted = RandomStreams.Restore(new RandomStreamsState(1, 1, [new("actor", ulong.MaxValue)]));
        Reject<OverflowException>(() => exhausted.NextUInt64("actor"));
        Check(exhausted.Capture().Streams.Single().Draws == ulong.MaxValue, "Exhausted stream wrapped its position.");
    }

    private static void Check(bool condition, string failure)
    {
        if (!condition)
            throw new InvalidOperationException(failure);
    }

    private static void Reject<T>(Action action) where T : Exception
    {
        try
        {
            action();
        }
        catch (T)
        {
            return;
        }

        throw new InvalidOperationException($"Expected {typeof(T).Name}.");
    }

    private sealed record KernelToken(ClockState Clock, RandomStreamsState Random);
}
