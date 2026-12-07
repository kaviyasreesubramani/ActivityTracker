using System.Text.Json;
using Microsoft.JSInterop;
using ActivityTracker.Models;

namespace ActivityTracker.Services;

public record BackupData(int Version, DateTime ExportedOn, List<Plan> Plans, List<LogEntry> Logs);

public class BackupService
{
    private readonly IJSRuntime _js;
    private readonly PlanService _plans;
    private readonly LogService _logs;

    public BackupService(IJSRuntime js, PlanService plans, LogService logs)
    {
        _js = js;
        _plans = plans;
        _logs = logs;
    }

    public async Task ExportAsync()
    {
        var data = new BackupData(1, DateTime.Now, await _plans.GetAllPlansAsync(), await _logs.GetAllAsync());
        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });

        await _js.InvokeVoidAsync("downloadText", $"daily-tracker-backup-{DateTime.Today:yyyy-MM-dd}.json", json);
        await _js.InvokeVoidAsync("localStorage.setItem", "lastBackup", DateTime.Today.ToString("d MMM yyyy"));
    }

    public async Task<string?> GetLastBackupAsync() =>
        await _js.InvokeAsync<string?>("localStorage.getItem", "lastBackup");

    public async Task<(int Plans, int Logs)> ImportAsync(string json)
    {
        var data = JsonSerializer.Deserialize<BackupData>(json);
        if (data?.Plans is null || data.Logs is null)
            throw new InvalidOperationException("This is not a valid backup file.");

        await _plans.ReplaceAllAsync(data.Plans);
        await _logs.ReplaceAllAsync(data.Logs);
        return (data.Plans.Count, data.Logs.Count);
    }
}