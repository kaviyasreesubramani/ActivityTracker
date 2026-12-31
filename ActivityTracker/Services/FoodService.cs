using ActivityTracker.Models;

namespace ActivityTracker.Services;

public class FoodService(TrackerRepository store)
{
    public const string CategoriesKey = "food_categories", EntriesKey = "food_logs";
    public Task<List<FoodCategory>> CategoriesAsync() => store.ReadListAsync<FoodCategory>(CategoriesKey);
    public Task<List<FoodEntry>> EntriesAsync() => store.ReadListAsync<FoodEntry>(EntriesKey);
    public async Task EnsureDefaultsAsync()
    {
        if (await store.ReadRawAsync(CategoriesKey) is not null) return;
        await store.WriteAsync(CategoriesKey, new List<FoodCategory>
        {
            new() { Name="Home / PG Food", Health=FoodHealth.Healthy }, new() { Name="Other healthy food", Health=FoodHealth.Healthy },
            new() { Name="Junk / Fast Food", Health=FoodHealth.Unhealthy, IsJunk=true }, new() { Name="Other unhealthy food", Health=FoodHealth.Unhealthy },
            new() { Name="Fruits", Health=FoodHealth.Healthy, IsFruitOrVegetable=true }, new() { Name="Vegetables", Health=FoodHealth.Healthy, IsFruitOrVegetable=true }
        });
    }
    public async Task SaveCategoryAsync(FoodCategory category) { var xs=await CategoriesAsync(); var i=xs.FindIndex(x=>x.Id==category.Id); if(i<0)xs.Add(category);else xs[i]=category; await store.WriteAsync(CategoriesKey,xs); }
    public async Task DeleteCategoryAsync(Guid id) { var xs=await CategoriesAsync(); xs.RemoveAll(x=>x.Id==id); await store.WriteAsync(CategoriesKey,xs); }
    public async Task SaveEntryAsync(FoodEntry entry) { var xs=await EntriesAsync(); var i=xs.FindIndex(x=>x.Id==entry.Id); if(i<0)xs.Add(entry);else xs[i]=entry; await store.WriteAsync(EntriesKey,xs); }
    public async Task ClassifyEntryAsync(Guid id, FoodHealth health)
    {
        if(health==FoodHealth.Okay)return;
        var xs=await EntriesAsync();var entry=xs.FirstOrDefault(x=>x.Id==id);
        if(entry is null)return;
        entry.Health=health;await store.WriteAsync(EntriesKey,xs);
    }
    public static int Score(IEnumerable<FoodEntry> entries) => entries.Any() ? (int)Math.Round(entries.Average(x => (int)x.Health)) : 0;
    public static int HealthyShare(IEnumerable<FoodEntry> entries)
    {
        var rows=entries.Where(x=>x.Health!=FoodHealth.Okay).ToList();
        return rows.Count==0 ? 0 : (int)Math.Round(rows.Count(x=>x.Health==FoodHealth.Healthy)*100.0/rows.Count);
    }
}
