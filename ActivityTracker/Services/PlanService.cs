using System.Text.Json;
using Microsoft.JSInterop;
using ActivityTracker.Models;

namespace ActivityTracker.Services;

public class PlanService
{
    private const string PlansKey = "plans";
    private readonly IJSRuntime _js;

    public PlanService(IJSRuntime js) => _js = js;

    public async Task<List<Plan>> GetAllPlansAsync()
    {
        var json = await _js.InvokeAsync<string?>("localStorage.getItem", PlansKey);
        if (string.IsNullOrEmpty(json)) return new List<Plan>();
        return JsonSerializer.Deserialize<List<Plan>>(json) ?? new List<Plan>();
    }

    public async Task<List<Plan>> GetPlansAsync() =>
        (await GetAllPlansAsync()).Where(p => !p.Archived).ToList();

    private async Task SaveAsync(List<Plan> plans) =>
        await _js.InvokeVoidAsync("localStorage.setItem", PlansKey, JsonSerializer.Serialize(plans));

    public async Task AddPlanAsync(Plan plan)
    {
        var plans = await GetAllPlansAsync();
        plans.Add(plan);
        await SaveAsync(plans);
    }

    public async Task UpdatePlanAsync(Plan updated)
    {
        var plans = await GetAllPlansAsync();
        var i = plans.FindIndex(p => p.Id == updated.Id);
        if (i < 0) return;
        plans[i] = updated;
        await SaveAsync(plans);
    }

    public async Task ArchivePlanAsync(Guid id)
    {
        var plans = await GetAllPlansAsync();
        var plan = plans.FirstOrDefault(p => p.Id == id);
        if (plan is null) return;

        plan.Archived = true;
        plan.ArchivedOn = DateOnly.FromDateTime(DateTime.Today);
        await SaveAsync(plans);
    }

    public async Task ReplaceAllAsync(List<Plan> plans) => await SaveAsync(plans);
}