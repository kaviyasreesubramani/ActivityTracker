namespace ActivityTracker.Models;

public enum PlanType { YesNo, Time }
public enum RepeatType { Once, Daily, Weekly, Monthly }

public class Plan
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string Category { get; set; } = "Exercise";
    public PlanType Type { get; set; } = PlanType.YesNo;
    public int TargetMinutes { get; set; }
    public RepeatType Repeat { get; set; } = RepeatType.Daily;
    public List<DayOfWeek> Days { get; set; } = new();
    public int DayOfMonth { get; set; } = 1;
    public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public DateOnly? EndDate { get; set; }
    public bool Archived { get; set; }
    public DateOnly? ArchivedOn { get; set; }
}

// Used in the night-logging step
public class LogEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PlanId { get; set; }
    public DateOnly Date { get; set; }
    public int Percent { get; set; }
    public int ActualMinutes { get; set; }
    public string Note { get; set; } = "";
    public bool Skipped { get; set; }
}