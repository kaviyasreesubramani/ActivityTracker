namespace ActivityTracker.Models;

public class MoneyAccount
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public decimal OpeningBalance { get; set; }
    public bool Archived { get; set; }
    public DateOnly? DeletedOn { get; set; }
}

public enum MoneyEntryType { Expense, Income, Transfer }

public class MoneyCategory
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string Icon { get; set; } = "•";
    public string Color { get; set; } = "#6366f1";
    public MoneyEntryType Type { get; set; }
    public bool Archived { get; set; }
}

public class MoneyEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public MoneyEntryType Type { get; set; }
    public decimal Amount { get; set; }
    public Guid? CategoryId { get; set; }
    public string CategoryName { get; set; } = "";
    public Guid AccountId { get; set; }
    public Guid? ToAccountId { get; set; }
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public string Note { get; set; } = "";
}

public enum FoodHealth { Unhealthy = 0, Okay = 50, Healthy = 100 }

public class FoodCategory
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public FoodHealth Health { get; set; }
    public bool IsJunk { get; set; }
    public bool IsFruitOrVegetable { get; set; }
    public bool Archived { get; set; }
}

public class FoodEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = "";
    public FoodHealth Health { get; set; }
    public bool IsJunk { get; set; }
    public bool IsFruitOrVegetable { get; set; }
    public string Meal { get; set; } = "Breakfast";
    public string FoodName { get; set; } = "";
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);
}

public enum StudyTargetFrequency { Daily, Weekly, Monthly }

public class StudyPlan
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public int TargetMinutes { get; set; }
    public StudyTargetFrequency Frequency { get; set; }
    public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public DateOnly? EndDate { get; set; }
    public bool Archived { get; set; }
}

public class StudySession
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PlanId { get; set; }
    public string PlanName { get; set; } = "";
    public int DurationMinutes { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime EndedAt { get; set; }
    public string Note { get; set; } = "";
}

public class StudyTimerState
{
    public Guid PlanId { get; set; }
    public string Mode { get; set; } = "Stopwatch";
    public int DurationSeconds { get; set; }
    public DateTime? StartedAt { get; set; }
    public int ElapsedBeforeStartSeconds { get; set; }
    public bool Running { get; set; }
}

public class DailyReminderSettings
{
    public bool Enabled { get; set; }
    public string Time { get; set; } = "20:00";
    public string LastSentDate { get; set; } = "";
}

public class UserProfileSettings
{
    public string Name { get; set; } = "Kaviyasree";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
}

public record TrackerChartPoint(string Label, decimal? Value, string Display, string Color = "#6366f1");
public record AccountFlowPoint(string Label, decimal Income, decimal Expense);
