namespace ActivityTracker.Models;

public enum PlanType { YesNo, Time, Count, Progress }
public enum RepeatType { Once, Daily, Weekly, Monthly }

public class Plan
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string Category { get; set; } = "Exercise";
    public PlanType Type { get; set; } = PlanType.YesNo;
    public int TargetMinutes { get; set; }
    public int TargetCount { get; set; } = 1;
    public string CountUnit { get; set; } = "items";
    public RepeatType Repeat { get; set; } = RepeatType.Daily;
    public List<DayOfWeek> Days { get; set; } = new();
    public int DayOfMonth { get; set; } = 1;
    public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public DateOnly? EndDate { get; set; }
    public bool Archived { get; set; }
    public DateOnly? ArchivedOn { get; set; }
    public List<PlanRevision> Revisions { get; set; } = new();
}

public class PlanRevision
{
    public DateOnly EffectiveDate { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "Exercise";
    public PlanType Type { get; set; }
    public int TargetMinutes { get; set; }
    public int TargetCount { get; set; } = 1;
    public string CountUnit { get; set; } = "items";
    public RepeatType Repeat { get; set; }
    public List<DayOfWeek> Days { get; set; } = new();
    public int DayOfMonth { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }

    public static PlanRevision From(Plan p, DateOnly effective) => new()
    {
        EffectiveDate=effective, Name=p.Name, Category=p.Category, Type=p.Type,
        TargetMinutes=p.TargetMinutes, TargetCount=p.TargetCount, CountUnit=p.CountUnit, Repeat=p.Repeat,
        Days=new(p.Days), DayOfMonth=p.DayOfMonth, StartDate=p.StartDate, EndDate=p.EndDate
    };
    public Plan ApplyTo(Plan p) => new()
    {
        Id=p.Id, Name=Name, Category=Category, Type=Type, TargetMinutes=TargetMinutes,
        TargetCount=TargetCount, CountUnit=CountUnit, Repeat=Repeat, Days=new(Days), DayOfMonth=DayOfMonth,
        StartDate=StartDate, EndDate=EndDate, Archived=p.Archived, ArchivedOn=p.ArchivedOn
    };
}

public record PlanSaveRequest(Plan Plan, DateOnly EffectiveDate);

// Used in the night-logging step
public class LogEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PlanId { get; set; }
    public DateOnly Date { get; set; }
    public int Percent { get; set; }
    public int ActualMinutes { get; set; }
    public int ActualCount { get; set; }
    public string Note { get; set; } = "";
    public bool Skipped { get; set; }
}
