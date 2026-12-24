namespace ActivityTracker.Models;

public static class PlanSchedule
{
    public static Plan Resolve(Plan p, DateOnly date)
    {
        var revision=p.Revisions.Where(r=>r.EffectiveDate<=date).OrderByDescending(r=>r.EffectiveDate).FirstOrDefault();
        return revision?.ApplyTo(p) ?? p;
    }

    public static bool IsScheduledOn(Plan p, DateOnly date)
    {
        p=Resolve(p,date);
        if (date < p.StartDate) return false;
        if (p.EndDate is not null && date > p.EndDate) return false;
        if (p.Archived && (p.ArchivedOn is null || date >= p.ArchivedOn)) return false;

        return p.Repeat switch
        {
            RepeatType.Once => date == p.StartDate,
            RepeatType.Daily => true,
            RepeatType.Weekly => p.Days.Contains(date.DayOfWeek),
            RepeatType.Monthly => date.Day ==
                Math.Min(p.DayOfMonth, DateTime.DaysInMonth(date.Year, date.Month)),
            _ => false
        };
    }
}
