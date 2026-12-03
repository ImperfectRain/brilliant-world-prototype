using System.Text.Json.Nodes;
using BrilliantWorld.Core;

internal static class SettlementSessionSpecs
{
    public static void Run()
    {
        foreach (ulong seed in new ulong[] { 42, 43 })
        {
            VerifyMatchedPolicy(seed);
            VerifySaveAndResume(seed);
        }

        VerifyRejectedInputAndCorruptedSaves();
        VerifyTurnLimit();
    }

    private static void VerifyMatchedPolicy(ulong seed)
    {
        var clear = SettlementSession.Start(seed);
        var blocked = SettlementSession.Start(seed);
        SettlementView initial = blocked.View();
        Check(initial.Turn == 0 && initial.TinAccessAllowed && initial.BronzeAtSmithy == 0,
            "The management proof did not start with a fresh, open settlement.");

        Apply(blocked, SettlementCommand.DenyTin);
        SettlementView policyOnly = blocked.View();
        Check(!policyOnly.TinAccessAllowed && policyOnly.Tick == initial.Tick && policyOnly.Turn == initial.Turn
            && policyOnly.TinAtSource == initial.TinAtSource && policyOnly.TinAtSmithy == initial.TinAtSmithy
            && policyOnly.BronzeAtSmithy == initial.BronzeAtSmithy,
            "Changing the access rule advanced time or changed stock before work executed.");
        EntityId controller = RegionalGenesis.Generate(seed).Towns
            .Single(town => town.Purpose == RegionalTownPurpose.CopperMining).Settlement.Id;
        Check(policyOnly.LastTinDecision is { Permitted: false, Sequence: 1 } decision
            && decision.Controller == controller && decision.Tick == initial.Tick,
            "The denied permit lost its owning settlement, time or chronology.");

        Apply(clear, SettlementCommand.Advance);
        Apply(blocked, SettlementCommand.Advance);
        SettlementView open = clear.View();
        SettlementView denied = blocked.View();
        Check(open.Settlement == denied.Settlement && open.Turn == 1 && denied.Turn == 1
            && open.Tick > initial.Tick && denied.Tick > initial.Tick,
            "Matched policies failed to exercise the same settlement and advance its world.");
        Check(open.LastTurn is { BronzeProduced: 3, BronzeUsed: 1, TinDispatchDenied: false, Reason: SettlementTurnReason.Produced }
            && open.BronzeAtSmithy == 2 && open.TinAtSmithy > 0 && open.TinAtSource == 0,
            "Open tin access failed to supply real production, repair demand and remaining stock.");
        Check(denied.LastTurn is { BronzeProduced: 0, BronzeUsed: 0, TinDispatchDenied: true, Reason: SettlementTurnReason.TinAccessDenied }
            && denied.BronzeAtSmithy == 0 && denied.TinAtSource > initial.TinAtSource && denied.TinAtSmithy == 0,
            "Closing access failed to hold real mined tin at the source or halt an empty smithy.");

        // The rule gates delivery. The smithy can still use metal already on its premises.
        Apply(clear, SettlementCommand.DenyTin);
        Apply(clear, SettlementCommand.Advance);
        SettlementView stocked = clear.View();
        Check(stocked.LastTurn is { BronzeProduced: 3, BronzeUsed: 1, TinDispatchDenied: true, Reason: SettlementTurnReason.Produced }
            && stocked.TinAtSource > open.TinAtSource && stocked.TinAtSmithy == open.TinAtSmithy - 1
            && stocked.BronzeAtSmithy == open.BronzeAtSmithy + 2,
            "A later closure incorrectly blocked the use of tin already at the smithy.");
    }

    private static void VerifySaveAndResume(ulong seed)
    {
        var active = SettlementSession.Start(seed);
        Apply(active, SettlementCommand.DenyTin);
        Apply(active, SettlementCommand.Advance);

        string checkpoint = active.Save();
        var resumed = SettlementSession.Load(checkpoint);
        Check(resumed.Save() == checkpoint && resumed.View() == active.View(),
            "Reopening a denied day changed the view, stock or command history.");

        long strandedTin = active.View().TinAtSource;
        ApplyBoth(active, resumed, SettlementCommand.AllowTin);
        ApplyBoth(active, resumed, SettlementCommand.Advance);
        Check(resumed.View().LastTurn is { BronzeProduced: 3 }
            && resumed.View().TinAtSource == 0 && resumed.View().TinAtSmithy >= strandedTin,
            "Opening the route after reload failed to move previously stranded tin into the economy.");

        ApplyBoth(active, resumed, SettlementCommand.DenyTin);
        ApplyBoth(active, resumed, SettlementCommand.Advance);
        Check(SettlementSession.Load(resumed.Save()).View() == resumed.View(),
            "Reloading a second policy change lost the resulting settlement state.");
    }

    private static void VerifyRejectedInputAndCorruptedSaves()
    {
        var session = SettlementSession.Start(42);
        Apply(session, SettlementCommand.DenyTin);
        Apply(session, SettlementCommand.Advance);
        string before = session.Save();
        SettlementView viewBefore = session.View();

        Check(!session.TryApply(SettlementCommand.DenyTin) && !session.TryApply((SettlementCommand)999)
            && session.Save() == before && session.View() == viewBefore,
            "Rejected live commands changed time, policy, stock, or persisted history.");

        ExpectInvalidSave("{");
        ExpectInvalidSave("null");
        ExpectInvalidSave(Change(before, document => document["Version"] = 999));
        ExpectInvalidSave(Change(before, document => document["GenesisRevision"] = 999));
        ExpectInvalidSave(Change(before, document => document["Tick"] = viewBefore.Tick + 1));
        ExpectInvalidSave(Change(before, document => document["Turn"] = viewBefore.Turn + 1));
        ExpectInvalidSave(Change(before, document => document["StateHash"] = new string('0', 64)));
        ExpectInvalidSave(Change(before, document => document.Remove("Commands")));
        ExpectInvalidSave(Change(before, document => document["Commands"]![0] = 999));
        ExpectInvalidSave(Change(before, document =>
            document["Commands"]!.AsArray().Insert(0, (int)SettlementCommand.AllowTin)));
        Check(session.Save() == before && session.View() == viewBefore,
            "Corrupted saves affected the active session.");
    }

    private static void VerifyTurnLimit()
    {
        var session = SettlementSession.Start(42);
        for (int turn = 0; turn < 40; ++turn)
            Apply(session, SettlementCommand.Advance);
        string finalSave = session.Save();
        Check(!session.View().CanAdvance && !session.TryApply(SettlementCommand.Advance)
            && session.Save() == finalSave && SettlementSession.Load(finalSave).View() == session.View(),
            "The turn limit did not prevent another advance or survive reload.");
    }

    private static string Change(string snapshot, Action<JsonObject> change)
    {
        var document = JsonNode.Parse(snapshot)!.AsObject();
        change(document);
        return document.ToJsonString();
    }

    private static void ExpectInvalidSave(string snapshot)
    {
        try
        {
            SettlementSession.Load(snapshot);
        }
        catch (InvalidDataException)
        {
            return;
        }

        throw new InvalidOperationException("Invalid settlement save was accepted.");
    }

    private static void ApplyBoth(SettlementSession left, SettlementSession right, SettlementCommand command)
    {
        Apply(left, command);
        Apply(right, command);
        Check(left.Save() == right.Save() && left.View() == right.View(),
            $"Save/reload diverged after {command}.");
    }

    private static void Apply(SettlementSession session, SettlementCommand command) =>
        Check(session.TryApply(command), $"Settlement command {command} was rejected.");

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
