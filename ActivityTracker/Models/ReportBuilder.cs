namespace ActivityTracker.Models;

public record PlanResult(Plan Plan, int Percent, bool Logged, int Minutes, bool Skipped);

public record DayResult(DateOnly Date, List<PlanResult> Items, bool Counted)
{
    public int? Score
    {
        get
        {
            if (!Counted) return null;
            var active = Items.Where(i => !i.Skipped).ToList();
            return active.Count == 0 ? null : (int)Math.Round(active.Average(i => i.Percent));
        }
    }
}

public static class ReportBuilder
{
    public static List<DayResult> BuildDays(
        List<Plan> plans, List<LogEntry> logs, DateOnly from, DateOnly to, DateOnly today)
    {
        var byDate = logs.ToLookup(l => l.Date);
        var result = new List<DayResult>();

        for (var d = from; d <= to && d <= today; d = d.AddDays(1))
        {
            var dayLogs = byDate[d].ToList();
            var items = new List<PlanResult>();

            foreach (var storedPlan in plans)
            {
                var p=PlanSchedule.Resolve(storedPlan,d);
                var log = dayLogs.FirstOrDefault(l => l.PlanId == p.Id);
                if (!PlanSchedule.IsScheduledOn(p, d) && log is null) continue;

                items.Add(new PlanResult(
                    p, log?.Percent ?? 0, log is not null, log?.ActualMinutes ?? 0, log?.Skipped ?? false));
            }

            var counted = d < today || items.All(i => i.Logged);
            result.Add(new DayResult(d, items, counted));
        }
        return result;
    }
}
