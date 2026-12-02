using BrilliantWorld.Core;

internal static class LocalTimingSpecs
{
    private static readonly WorldId World = new(new Guid("80AB68A7-7034-4935-85C0-50AB02F39226"));
    private static readonly EntityId Player = new(World, 2);
    private static readonly EntityId FirstNpc = new(World, 1);
    private static readonly EntityId LastNpc = new(World, 3);

    public static void Run()
    {
        OverlappingActionsAdvanceOnlyOnPlayerIntent();
        SameTickCompletionsUseActorOrder();
        InterruptionPreservesElapsedTime();
        InvalidSubmissionsDoNotAdvance();
    }

    private static void OverlappingActionsAdvanceOnlyOnPlayerIntent()
    {
        var schedule = new LocalActionSchedule(Player);
        Submit(schedule, FirstNpc, 2);
        Submit(schedule, LastNpc, 7);
        Check(schedule.AdvanceToNextCompletion().Length == 0 && schedule.Tick == 0,
            "Idle player input incorrectly advanced NPC actions.");

        Submit(schedule, Player, 4);
        Check(schedule.Tick == 0, "Submission advanced the clock.");
        Check(schedule.AdvanceToNextCompletion().Single().Actor == FirstNpc && schedule.Tick == 2,
            "The first NPC should complete during the player's action.");
        Check(schedule.AdvanceToNextCompletion().Single().Actor == Player && schedule.Tick == 4,
            "The player should regain input at the end of their pending action.");
        Check(schedule.IsAwaitingPlayerInput && schedule.AdvanceToNextCompletion().Length == 0 && schedule.Tick == 4,
            "Later NPC work should stay pending while the player chooses.");

        Submit(schedule, Player, 4);
        var later = schedule.AdvanceToNextCompletion().Single();
        Check(later.Actor == LastNpc && later.StartedAt == 0 && later.CompletesAt == 7 && schedule.Tick == 7,
            "Pausing for input must preserve previously elapsed NPC work.");
        Check(schedule.AdvanceToNextCompletion().Single().Actor == Player && schedule.Tick == 8,
            "The next explicit player wait did not finish at its own deadline.");
    }

    private static void SameTickCompletionsUseActorOrder()
    {
        var schedule = new LocalActionSchedule(Player);
        Submit(schedule, LastNpc, 2);
        Submit(schedule, Player, 2);
        Submit(schedule, FirstNpc, 2);

        var completed = schedule.AdvanceToNextCompletion();
        Check(completed.Select(action => action.Actor).SequenceEqual([FirstNpc, Player, LastNpc]),
            "Same-tick completion order depended on submission order or cut off after the player.");
        Check(schedule.Tick == 2 && schedule.IsAwaitingPlayerInput && !schedule.TryInterrupt(LastNpc),
            "A completed same-tick action remained interruptible.");
    }

    private static void InterruptionPreservesElapsedTime()
    {
        var schedule = new LocalActionSchedule(Player);
        Submit(schedule, Player, 8);
        Submit(schedule, FirstNpc, 2);
        Submit(schedule, LastNpc, 9);
        schedule.AdvanceToNextCompletion();

        Check(schedule.TryInterrupt(Player) && schedule.IsAwaitingPlayerInput && schedule.Tick == 2,
            "Interrupting the player should await new input without refunding time.");
        Check(schedule.TryInterrupt(LastNpc) && !schedule.TryInterrupt(LastNpc),
            "A pending NPC action should be interruptible once.");
        Check(schedule.AdvanceToNextCompletion().Length == 0 && schedule.Tick == 2,
            "Time advanced before the replacement player action was submitted.");

        Submit(schedule, Player, 8);
        var replacement = schedule.AdvanceToNextCompletion().Single();
        Check(replacement.Actor == Player && replacement.StartedAt == 2 && replacement.CompletesAt == 10,
            "Interrupted actions completed or replacement scheduling lost elapsed time.");
    }

    private static void InvalidSubmissionsDoNotAdvance()
    {
        var schedule = new LocalActionSchedule(Player);
        var otherWorldActor = new EntityId(new WorldId(Guid.Empty), 1);
        Check(!schedule.TrySubmit(otherWorldActor, new WorldIntent.Wait(), 1)
            && !schedule.TrySubmit(Player, new WorldIntent.Wait(), 0)
            && !schedule.TrySubmit(Player, new WorldIntent.Wait(), -1) && schedule.Tick == 0,
            "Invalid requests changed the clock or were accepted.");

        Submit(schedule, Player, long.MaxValue);
        Check(!schedule.TrySubmit(Player, new WorldIntent.Wait(), 1) && schedule.Tick == 0,
            "A second pending action replaced the player's first action.");
        Check(schedule.AdvanceToNextCompletion().Single().CompletesAt == long.MaxValue
            && !schedule.TrySubmit(Player, new WorldIntent.Wait(), 1) && schedule.Tick == long.MaxValue,
            "The schedule allowed a deadline overflow.");
    }

    private static void Submit(LocalActionSchedule schedule, EntityId actor, long duration) =>
        Check(schedule.TrySubmit(actor, new WorldIntent.Wait(), duration), "Expected action rejection was incorrect.");

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
