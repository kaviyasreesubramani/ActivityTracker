using ActivityTracker.Models;

namespace ActivityTracker.Services;

public class ExpenseService(TrackerRepository store)
{
    public const string AccountsKey = "exp_accounts", CategoriesKey = "exp_categories", EntriesKey = "exp_transactions";
    public async Task<List<MoneyAccount>> AccountsAsync() => await store.ReadListAsync<MoneyAccount>(AccountsKey);
    public async Task<List<MoneyCategory>> CategoriesAsync() => await store.ReadListAsync<MoneyCategory>(CategoriesKey);
    public async Task<List<MoneyEntry>> EntriesAsync() => await store.ReadListAsync<MoneyEntry>(EntriesKey);
    public async Task EnsureDefaultsAsync()
    {
        if (!(await AccountsAsync()).Any()) await store.WriteAsync(AccountsKey, new List<MoneyAccount> { new() { Name = "Cash" } });
        if (!(await CategoriesAsync()).Any())
        {
            var cats = new List<MoneyCategory>();
            foreach (var n in new[] { "Food", "Self care", "Shopping", "Friends", "Medicine", "Grocery", "Others", "Travel / Transport", "Bills & Recharge", "Entertainment", "Education", "Gifts", "Subscriptions" }) cats.Add(new() { Name = n, Icon = "◦", Type = MoneyEntryType.Expense });
            foreach (var n in new[] { "Salary", "Pocket Money", "Gift", "Other" }) cats.Add(new() { Name = n, Icon = "＋", Type = MoneyEntryType.Income });
            await store.WriteAsync(CategoriesKey, cats);
        }
    }
    public async Task SaveAccountAsync(MoneyAccount account) { var xs = await AccountsAsync(); var i = xs.FindIndex(x => x.Id == account.Id); if (i < 0) xs.Add(account); else xs[i] = account; await store.WriteAsync(AccountsKey, xs); }
    public async Task SaveCategoryAsync(MoneyCategory category) { var xs = await CategoriesAsync(); var i = xs.FindIndex(x => x.Id == category.Id); if (i < 0) xs.Add(category); else xs[i] = category; await store.WriteAsync(CategoriesKey, xs); }
    public async Task SaveEntryAsync(MoneyEntry entry) { var xs = await EntriesAsync(); xs.Add(entry); await store.WriteAsync(EntriesKey, xs); }
    public static decimal Balance(MoneyAccount a, IEnumerable<MoneyEntry> entries) => a.OpeningBalance + entries.Where(x => x.AccountId == a.Id && x.Type == MoneyEntryType.Income).Sum(x => x.Amount) - entries.Where(x => x.AccountId == a.Id && x.Type is MoneyEntryType.Expense or MoneyEntryType.Transfer).Sum(x => x.Amount) + entries.Where(x => x.ToAccountId == a.Id && x.Type == MoneyEntryType.Transfer).Sum(x => x.Amount);
}
