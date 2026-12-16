using System.Text.Json;
using Microsoft.JSInterop;

namespace ActivityTracker.Services;

public class TrackerRepository(IJSRuntime js)
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    public async Task<List<T>> ReadListAsync<T>(string key)
    {
        var json = await js.InvokeAsync<string?>("localStorage.getItem", key);
        if (string.IsNullOrWhiteSpace(json)) return new();
        return JsonSerializer.Deserialize<List<T>>(json, Options) ?? new();
    }

    public async Task<T?> ReadAsync<T>(string key)
    {
        var json = await js.InvokeAsync<string?>("localStorage.getItem", key);
        return string.IsNullOrWhiteSpace(json) ? default : JsonSerializer.Deserialize<T>(json, Options);
    }

    public Task WriteAsync<T>(string key, T value) =>
        js.InvokeVoidAsync("localStorage.setItem", key, JsonSerializer.Serialize(value)).AsTask();

    public Task<string?> ReadRawAsync(string key) => js.InvokeAsync<string?>("localStorage.getItem", key).AsTask();
    public Task WriteRawAsync(string key, string value) => js.InvokeVoidAsync("localStorage.setItem", key, value).AsTask();
    public Task RemoveAsync(string key) => js.InvokeVoidAsync("localStorage.removeItem", key).AsTask();
}
