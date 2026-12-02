using BrilliantWorld.Core;
using BrilliantWorld.SimLab;

internal static class SnapshotSlotSpecs
{
    public static void Run()
    {
        var directory = Directory.CreateTempSubdirectory("brilliant-world-slots-");
        string file = Path.Combine(directory.FullName, "case.json");
        string interrupted = Path.Combine(directory.FullName, ".case.json.interrupted.tmp");
        var slot = new SnapshotSlotStore<Accusation>(file, Accusation.LoadSnapshot);
        try
        {
            if (slot.Exists)
                throw new InvalidOperationException("A new slot already exists.");
            var town = new Accusation(42);
            town.TryAct(PlayerAction.AskWarden);
            slot.Save(town.SaveSnapshot());
            town.TryAct(PlayerAction.AskWitness);
            slot.Save(town.SaveSnapshot());
            var loaded = slot.Load();
            if (loaded.RecoveredFromBackup || loaded.Value.FirstDivergence(town) is not null)
                throw new InvalidOperationException("The primary slot changed on reload.");

            File.WriteAllText(interrupted, """{"incomplete":""");
            if (slot.Load().Value.Turn != 2)
                throw new InvalidOperationException("Interrupted staging replaced the active slot.");

            File.WriteAllText(file, "corrupt primary");
            loaded = slot.Load();
            if (!loaded.RecoveredFromBackup || loaded.Value.World != town.World || loaded.Value.Turn != 1)
                throw new InvalidOperationException("The last good snapshot was not recovered.");
            try
            {
                slot.Save(town.SaveSnapshot());
                throw new InvalidOperationException("The damaged original was overwritten.");
            }
            catch (InvalidDataException)
            {
                if (File.ReadAllText(file) != "corrupt primary" || slot.Load().Value.Turn != 1)
                    throw new InvalidOperationException("Failed write damaged the original or backup.");
            }
        }
        finally
        {
            File.Delete(interrupted);
            File.Delete(file);
            File.Delete(slot.BackupPath);
            directory.Delete();
        }
    }
}
