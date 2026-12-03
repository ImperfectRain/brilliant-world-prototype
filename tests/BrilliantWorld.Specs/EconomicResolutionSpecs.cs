using System.Text.Json;
using BrilliantWorld.Core;

internal static class EconomicResolutionSpecs
{
    public static void Run()
    {
        PreservesOneShiftAcrossRepresentations();
        RejectedCompletionClearsTheReservation();
    }

    private static void PreservesOneShiftAcrossRepresentations()
    {
        var (region, crew, group, town) = StartCrew();
        var (control, controlCrew, controlGroup, _) = StartCrew();
        WorldItem tool = region.World.Item(town.Tool.Id);
        long reserve = region.Stocks.Remaining(town.Deposit.Id);
        Check(crew.TrySetResolution(group.Id, EconomicResolution.Settlement)
            && crew.LaborOf(group.Id) == new EconomicLaborAllocation(2, 0, 0, 1),
            "Settlement resolution duplicated or dropped labor.");
        Check(crew.TryScheduleShift(group.Id, 3, out var scheduled) && scheduled is not null
            && controlCrew.TryScheduleShift(controlGroup.Id, 3, out _),
            "Could not start matched shifts.");
        Check(crew.TrySetResolution(group.Id, EconomicResolution.Cohort)
            && crew.LaborOf(group.Id) == new EconomicLaborAllocation(0, 2, 0, 1)
            && region.World.TryApply(group.Lead, new WorldIntent.Wait()).Accepted
            && control.World.TryApply(controlGroup.Lead, new WorldIntent.Wait()).Accepted
            && crew.TrySetResolution(group.Id, EconomicResolution.Actor)
            && crew.LaborOf(group.Id) == new EconomicLaborAllocation(0, 1, 1, 1),
            "Mid-shift promotion changed the represented share or clock.");
        Check(crew.CaptureResolution().PendingShifts.Single() == scheduled
            && crew.CompleteShift(group.Id).Status == CohortWorkStatus.ShiftNotReady,
            "Promotion changed the work deadline.");

        var alternate = EconomicCohorts.ForRegion(region);
        Check(crew.Work(group.Id).Status == CohortWorkStatus.ShiftPending
            && alternate.Work(group.Id).Status == CohortWorkStatus.ShiftPending
            && alternate.CompleteShift(group.Id).Status == CohortWorkStatus.NoScheduledShift
            && !alternate.TryCancelShift(group.Id)
            && !region.Stocks.TryExtract(group.Lead, group.Deposit, group.Destination, 1, out _)
            && region.Stocks.Remaining(town.Deposit.Id) == reserve
            && region.World.Item(town.Tool.Id) == tool && region.Stocks.Extractions.Count == 0,
            "A reserved worker or its tool was duplicated, or extracted before completion.");

        EconomicResolutionState state = JsonSerializer.Deserialize<EconomicResolutionState>(
            JsonSerializer.Serialize(crew.CaptureResolution()))!;
        WorldModel restoredWorld = WorldModel.LoadSnapshot(region.World.SaveSnapshot());
        CommodityStocks restoredStocks = CommodityStocks.Restore(restoredWorld, region.Stocks.Capture());
        Reject(() => EconomicCohorts.RestoreResolution(restoredWorld, restoredStocks,
            state with { LedgerSequence = state.LedgerSequence + 1 }));
        Reject(() => EconomicCohorts.RestoreResolution(restoredWorld, restoredStocks,
            state with { PendingShifts = [.. state.PendingShifts, state.PendingShifts[0]] }));
        EconomicCohorts restored = EconomicCohorts.RestoreResolution(restoredWorld, restoredStocks, state);
        Check(restored.CaptureResolution().PendingShifts.Single() == scheduled
            && restored.LaborOf(group.Id) == crew.LaborOf(group.Id)
            && !restoredStocks.TryExtract(group.Lead, group.Deposit, group.Destination, 1, out _),
            "Restore dropped the pending reservation or represented labor.");

        Check(crew.TrySetResolution(group.Id, EconomicResolution.Cohort)
            && restored.TrySetResolution(group.Id, EconomicResolution.Settlement),
            "Could not demote an in-flight actor.");
        for (int i = 0; i < 2; ++i)
            foreach (WorldModel world in new[] { region.World, control.World, restoredWorld })
                Check(world.TryApply(group.Lead, new WorldIntent.Wait()).Accepted, "Could not advance the shift.");

        CohortWorkResult produced = crew.CompleteShift(group.Id);
        Check(produced is { Status: CohortWorkStatus.Produced, Extraction: { } extraction }
            && extraction.Draw == extraction.Output + extraction.Waste
            && extraction.Output == region.Stocks.Quantity(town.Stock, town.Deposit.Commodity)
            && reserve - region.Stocks.Remaining(town.Deposit.Id) == extraction.Draw
            && produced == controlCrew.CompleteShift(controlGroup.Id)
            && produced == restored.CompleteShift(group.Id)
            && JsonSerializer.Serialize(region.Stocks.Capture()) == JsonSerializer.Serialize(control.Stocks.Capture())
            && JsonSerializer.Serialize(region.Stocks.Capture()) == JsonSerializer.Serialize(restoredStocks.Capture())
            && region.World.Item(town.Tool.Id) == tool && restoredWorld.Item(town.Tool.Id) == tool
            && crew.Work(group.Id).Status == CohortWorkStatus.AlreadyWorked
            && crew.CompleteShift(group.Id).Status == CohortWorkStatus.NoScheduledShift,
            "Promotion, demotion, or restore changed realized output, custody, or its one-write guarantee.");
    }

    private static void RejectedCompletionClearsTheReservation()
    {
        var (region, crew, group, town) = StartCrew();
        Check(crew.TryScheduleShift(group.Id, 1, out _)
            && region.World.TryApply(group.Lead, new WorldIntent.Move(town.Town.Id)).Accepted,
            "Could not set up a departed worker.");
        Check(crew.CompleteShift(group.Id).Status == CohortWorkStatus.NoAccess
            && crew.CaptureResolution().PendingShifts.Length == 0 && region.Stocks.Extractions.Count == 0,
            "A rejected due shift held its reservation or mutated stock.");
        Check(region.World.TryApply(group.Lead, new WorldIntent.Move(town.Worksite.Id)).Accepted
            && crew.TryScheduleShift(group.Id, 1, out _)
            && crew.TryCancelShift(group.Id)
            && crew.Work(group.Id).Status == CohortWorkStatus.Produced,
            "Cancellation did not make the worker available to the normal cohort path.");
    }

    private static (RegionalGenesisResult Region, EconomicCohorts Crew, ExtractionCohort Group, GeneratedRegionalTown Town) StartCrew()
    {
        RegionalGenesisResult region = RegionalGenesis.Generate(42);
        GeneratedRegionalTown town = region.Towns.First();
        EconomicCohorts crew = EconomicCohorts.ForRegion(region);
        ExtractionCohort group = crew.Capture().Single(cohort => cohort.Lead == town.Worker.Id);
        Check(region.World.TryApply(group.Lead, new WorldIntent.Move(town.Worksite.Id)).Accepted,
            "Worker could not reach the seeded site.");
        return (region, crew, group, town);
    }

    private static void Reject(Action action)
    {
        try
        {
            action();
        }
        catch (InvalidDataException)
        {
            return;
        }
        throw new InvalidOperationException("Invalid resolution snapshot was accepted.");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
