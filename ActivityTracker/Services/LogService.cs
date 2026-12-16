using ActivityTracker.Models;

namespace ActivityTracker.Services;

public class LogService
{
    private const string LogsKey = "logs";
    private readonly TrackerRepository _store;

    public LogService(TrackerRepository store) => _store = store;

    public async Task<List<LogEntry>> GetAllAsync()
    {
        return await _store.ReadListAsync<LogEntry>(LogsKey);
    }

    public async Task<List<LogEntry>> GetForDateAsync(DateOnly date) =>
        (await GetAllAsync()).Where(l => l.Date == date).ToList();

    // One log per plan per day: saving again replaces the old one
    public async Task SaveAsync(LogEntry entry)
    {
        var logs = await GetAllAsync();
        logs.RemoveAll(l => l.PlanId == entry.PlanId && l.Date == entry.Date);
        logs.Add(entry);
        await _store.WriteAsync(LogsKey, logs);
    }
    public Task ReplaceAllAsync(List<LogEntry> logs) => _store.WriteAsync(LogsKey, logs);
}
