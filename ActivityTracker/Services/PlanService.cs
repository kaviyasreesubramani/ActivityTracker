using ActivityTracker.Models;

namespace ActivityTracker.Services;

public class PlanService
{
    private const string PlansKey = "plans";
    private readonly TrackerRepository _store;

    public PlanService(TrackerRepository store) => _store = store;

    public async Task<List<Plan>> GetAllPlansAsync()
    {
        return await _store.ReadListAsync<Plan>(PlansKey);
    }

    public async Task<List<Plan>> GetPlansAsync() =>
        (await GetAllPlansAsync()).Where(p => !p.Archived).ToList();

    private Task SaveAsync(List<Plan> plans) => _store.WriteAsync(PlansKey, plans);

    public async Task AddPlanAsync(Plan plan)
    {
        var plans = await GetAllPlansAsync();
        plans.Add(plan);
        await SaveAsync(plans);
    }

    public async Task UpdatePlanAsync(Plan updated, DateOnly effectiveDate)
    {
        var plans = await GetAllPlansAsync();
        var i = plans.FindIndex(p => p.Id == updated.Id);
        if (i < 0) return;
        var original=plans[i];
        var revisions=original.Revisions.ToList();
        if(revisions.Count==0)revisions.Add(PlanRevision.From(original,DateOnly.MinValue));
        revisions.RemoveAll(r=>r.EffectiveDate>=effectiveDate);
        revisions.Add(PlanRevision.From(updated,effectiveDate));
        updated.Revisions=revisions.OrderBy(r=>r.EffectiveDate).ToList();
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
