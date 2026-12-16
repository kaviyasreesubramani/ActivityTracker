using ActivityTracker.Models;

namespace ActivityTracker.Services;

public class FoodService(TrackerRepository store)
{
    public const string CategoriesKey = "food_categories", EntriesKey = "food_logs";
    public Task<List<FoodCategory>> CategoriesAsync() => store.ReadListAsync<FoodCategory>(CategoriesKey);
    public Task<List<FoodEntry>> EntriesAsync() => store.ReadListAsync<FoodEntry>(EntriesKey);
    public async Task EnsureDefaultsAsync()
    {
        if ((await CategoriesAsync()).Any()) return;
        await store.WriteAsync(CategoriesKey, new List<FoodCategory>
        {
            new() { Name="Home / PG Food", Health=FoodHealth.Healthy }, new() { Name="Outside Food", Health=FoodHealth.Okay },
            new() { Name="Junk / Fast Food", Health=FoodHealth.Unhealthy, IsJunk=true }, new() { Name="Juice / Drinks", Health=FoodHealth.Okay },
            new() { Name="Fruits", Health=FoodHealth.Healthy, IsFruitOrVegetable=true }, new() { Name="Vegetables", Health=FoodHealth.Healthy, IsFruitOrVegetable=true }
        });
    }
    public async Task SaveCategoryAsync(FoodCategory category) { var xs=await CategoriesAsync(); var i=xs.FindIndex(x=>x.Id==category.Id); if(i<0)xs.Add(category);else xs[i]=category; await store.WriteAsync(CategoriesKey,xs); }
    public async Task SaveEntryAsync(FoodEntry entry) { var xs=await EntriesAsync(); xs.Add(entry); await store.WriteAsync(EntriesKey,xs); }
    public static int Score(IEnumerable<FoodEntry> entries) => entries.Any() ? (int)Math.Round(entries.Average(x => (int)x.Health)) : 0;
}
