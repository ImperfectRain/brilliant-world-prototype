using System.Text;
using System.Text.Json;

namespace BrilliantWorld.SimLab;

public sealed record SlotLoad<T>(T Value, bool RecoveredFromBackup) where T : class;

/// <summary>File storage for a single local slot. Callers serialize writes for each path.</summary>
public sealed class SnapshotSlotStore<T> where T : class
{
    private static readonly UTF8Encoding Utf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);
    private readonly Func<string, T> _deserialize;

    public SnapshotSlotStore(string path, Func<string, T> deserialize)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(deserialize);
        Path = System.IO.Path.GetFullPath(path);
        if (string.IsNullOrWhiteSpace(System.IO.Path.GetFileName(Path)))
            throw new ArgumentException("A slot path must name a file.", nameof(path));
        _deserialize = deserialize;
    }

    public string Path { get; }
    public string BackupPath => Path + ".bak";
    public bool Exists => File.Exists(Path) || File.Exists(BackupPath);

    public void Save(string snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        string directory = System.IO.Path.GetDirectoryName(Path)!;
        string staged = System.IO.Path.Combine(directory, $".{System.IO.Path.GetFileName(Path)}.{Guid.NewGuid():N}.tmp");
        bool ownsStagingFile = false;
        try
        {
            using (var stream = new FileStream(staged, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                ownsStagingFile = true;
                stream.Write(Utf8.GetBytes(snapshot));
                stream.Flush(flushToDisk: true);
            }
            ReadValidated(staged);

            if (File.Exists(Path))
            {
                // Leave a damaged or incompatible primary in place so opening its backup cannot erase it.
                ReadValidated(Path);
                File.Replace(staged, Path, BackupPath);
            }
            else
            {
                File.Move(staged, Path);
            }
        }
        finally
        {
            // After a process interruption, uniquely named temporary files are never read as slots.
            if (ownsStagingFile)
                TryDeleteStagingFile(staged);
        }
    }

    public SlotLoad<T> Load()
    {
        try
        {
            return new(ReadValidated(Path), RecoveredFromBackup: false);
        }
        catch (Exception primary) when (CanRecover(primary))
        {
            try
            {
                return new(ReadValidated(BackupPath), RecoveredFromBackup: true);
            }
            catch (Exception backup) when (CanRecover(backup))
            {
                throw new InvalidDataException(
                    $"Could not load slot '{Path}' or its backup. Primary: {primary.Message} Backup: {backup.Message}",
                    new AggregateException(primary, backup));
            }
        }
    }

    private T ReadValidated(string path) =>
        _deserialize(File.ReadAllText(path, Utf8)) ?? throw new InvalidDataException("Slot has no world state.");

    private static bool CanRecover(Exception error) => error is
        FileNotFoundException or DirectoryNotFoundException or InvalidDataException or JsonException or DecoderFallbackException;

    private static void TryDeleteStagingFile(string path)
    {
        try
        {
            File.Delete(path);
        }
        catch (IOException)
        {
            // Preserve the original operation result if a scanner or reused handle delays cleanup.
        }
        catch (UnauthorizedAccessException)
        {
            // Staging never participates in slot reads, even when it cannot be removed.
        }
    }
}
