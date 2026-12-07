using System.Text.Json;
using Microsoft.JSInterop;
using ActivityTracker.Models;

namespace ActivityTracker.Services;

public class LogService
{
    private const string LogsKey = "logs";
    private readonly IJSRuntime _js;

    public LogService(IJSRuntime js) => _js = js;

    public async Task<List<LogEntry>> GetAllAsync()
    {
        var json = await _js.InvokeAsync<string?>("localStorage.getItem", LogsKey);
        if (string.IsNullOrEmpty(json)) return new List<LogEntry>();
        return JsonSerializer.Deserialize<List<LogEntry>>(json) ?? new List<LogEntry>();
    }

    public async Task<List<LogEntry>> GetForDateAsync(DateOnly date) =>
        (await GetAllAsync()).Where(l => l.Date == date).ToList();

    // One log per plan per day: saving again replaces the old one
    public async Task SaveAsync(LogEntry entry)
    {
        var logs = await GetAllAsync();
        logs.RemoveAll(l => l.PlanId == entry.PlanId && l.Date == entry.Date);
        logs.Add(entry);
        await _js.InvokeVoidAsync("localStorage.setItem", LogsKey, JsonSerializer.Serialize(logs));
    }
    public async Task ReplaceAllAsync(List<LogEntry> logs) =>
    await _js.InvokeVoidAsync("localStorage.setItem", LogsKey, JsonSerializer.Serialize(logs));
}