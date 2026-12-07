namespace ActivityTracker.Models;

public static class CategoryInfo
{
    public static string Icon(string category) => category switch
    {
        "Exercise" => "🏃",
        "Self care" => "🧘",
        "Study" => "📚",
        "Work" => "💼",
        _ => "⭐"
    };
}