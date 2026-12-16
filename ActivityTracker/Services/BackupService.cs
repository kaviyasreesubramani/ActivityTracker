using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.JSInterop;
using ActivityTracker.Models;

namespace ActivityTracker.Services;

public class BackupData
{
    public int Version { get; set; }
    public DateTime ExportedOn { get; set; }
    public Dictionary<string, string>? Data { get; set; }
    public List<Plan>? Plans { get; set; }      // only in old (version 1) backups
    public List<LogEntry>? Logs { get; set; }   // only in old (version 1) backups
}

public sealed record BackupPreview(int Version, DateTime ExportedOn, Dictionary<string, int> RecordCounts)
{
    public int TotalRecords => RecordCounts.Values.Sum();
}

public class BackupService
{
    // Every browser-storage key the app uses. The new trackers will use these names.
    public static readonly string[] Keys =
    {
        "plans", "logs",                                       // My Day
        "exp_accounts", "exp_categories", "exp_transactions",  // Expense Book
        "food_categories", "food_logs",                        // Food Diary
        "study_plans", "study_sessions", "study_timer",        // Study Log
        "user_profile"                                           // Personal profile
    };

    private static readonly JsonSerializerOptions WriteOptions = new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly IJSRuntime _js;
    private readonly TrackerRepository _store;

    public BackupService(IJSRuntime js, TrackerRepository store) { _js = js; _store = store; }

    public async Task ExportAsync()
    {
        var data = new Dictionary<string, string>();
        foreach (var key in Keys)
        {
            var value = await _store.ReadRawAsync(key);
            if (!string.IsNullOrEmpty(value)) data[key] = value;
        }

        var backup = new BackupData { Version = 2, ExportedOn = DateTime.Now, Data = data };
        var json = JsonSerializer.Serialize(backup, WriteOptions);

        await _js.InvokeVoidAsync("downloadText", $"daily-tracker-backup-{DateTime.Today:yyyy-MM-dd}.json", json);
        await _store.WriteRawAsync("lastBackup", DateTime.Today.ToString("d MMM yyyy"));
    }

    public async Task<string?> GetLastBackupAsync() =>
        await _store.ReadRawAsync("lastBackup");

    public async Task<int> GetSizeKbAsync()
    {
        long chars = 0;
        foreach (var key in Keys)
        {
            var value = await _store.ReadRawAsync(key);
            chars += value?.Length ?? 0;
        }
        return (int)Math.Ceiling(chars / 1024.0);
    }

    public BackupPreview PreviewImport(string json)
    {
        var backup = ParseBackup(json);
        var counts = backup.Data!.ToDictionary(
            pair => pair.Key,
            pair => CountRecords(pair.Value),
            StringComparer.Ordinal);
        return new BackupPreview(backup.Version, backup.ExportedOn, counts);
    }

    public async Task<string> ImportAsync(string json)
    {
        var backup = ParseBackup(json);
        var importedData = backup.Data!;
        var previous = new Dictionary<string, string?>();
        foreach (var key in Keys)
            previous[key] = await _store.ReadRawAsync(key);

        try
        {
            foreach (var key in Keys)
            {
                if (importedData.TryGetValue(key, out var value))
                    await _store.WriteRawAsync(key, value);
                else
                    await _store.RemoveAsync(key);
            }
        }
        catch (Exception restoreError)
        {
            try
            {
                foreach (var key in Keys)
                {
                    if (previous[key] is string value)
                        await _store.WriteRawAsync(key, value);
                    else
                        await _store.RemoveAsync(key);
                }
            }
            catch (Exception rollbackError)
            {
                throw new InvalidOperationException("Restore failed and automatic rollback was incomplete. Use the safety backup downloaded before restore.", new AggregateException(restoreError, rollbackError));
            }
            throw new InvalidOperationException("Restore failed. Your previous data was restored.", restoreError);
        }

        var recordCount = importedData.Sum(pair => CountRecords(pair.Value));
        return $"Restored {recordCount} records from {importedData.Count} data set(s).";
    }

    private static int CountRecords(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.ValueKind == JsonValueKind.Array
            ? document.RootElement.GetArrayLength()
            : 1;
    }

    private static BackupData ParseBackup(string json)
    {
        BackupData backup;
        try
        {
            backup = JsonSerializer.Deserialize<BackupData>(json)
                ?? throw new InvalidOperationException("This is not a valid backup file.");
        }
        catch (JsonException)
        {
            throw new InvalidOperationException("This is not a valid backup file.");
        }

        if (backup.Version is < 1 or > 2)
            throw new InvalidOperationException($"Backup version {backup.Version} is not supported.");

        // Old version 1 backups only had plans and logs
        if (backup.Data is null)
        {
            if (backup.Plans is null || backup.Logs is null)
                throw new InvalidOperationException("This is not a valid backup file.");

            backup.Data = new Dictionary<string, string>
            {
                ["plans"] = JsonSerializer.Serialize(backup.Plans),
                ["logs"] = JsonSerializer.Serialize(backup.Logs)
            };
        }

        // Validate every key and payload before writing anything to browser storage.
        var allowedKeys = Keys.ToHashSet(StringComparer.Ordinal);
        foreach (var (key, value) in backup.Data)
        {
            if (!allowedKeys.Contains(key))
                throw new InvalidOperationException($"The backup contains an unsupported data set: {key}.");
            if (value is null)
                throw new InvalidOperationException($"The backup data for {key} is empty.");

            try
            {
                using var payload = JsonDocument.Parse(value);
                var expectedKind = key == "user_profile" ? JsonValueKind.Object : JsonValueKind.Array;
                if (payload.RootElement.ValueKind != expectedKind)
                    throw new InvalidOperationException($"The backup data for {key} has an invalid format.");
            }
            catch (JsonException)
            {
                throw new InvalidOperationException($"The backup data for {key} is not valid JSON.");
            }
        }
        return backup;
    }
}
