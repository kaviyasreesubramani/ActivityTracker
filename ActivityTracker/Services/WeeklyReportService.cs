using System.Globalization;
using System.Net;
using System.Text;
using ActivityTracker.Models;
using Microsoft.JSInterop;

namespace ActivityTracker.Services;

public class WeeklyReportService(PlanService plans, LogService logs, ExpenseService expenses,
    FoodService food, StudyService study, IJSRuntime js)
{
    public async Task DownloadAsync(UserProfileSettings profile)
    {
        var end=DateOnly.FromDateTime(DateTime.Today);
        var start=end.AddDays(-6);
        var days=ReportBuilder.BuildDays(await plans.GetAllPlansAsync(),await logs.GetAllAsync(),start,end,end);
        var entries=await expenses.EntriesAsync();
        var period=entries.Where(e=>e.Date>=start&&e.Date<=end).ToList();
        var accounts=await expenses.AccountsAsync();
        var meals=(await food.EntriesAsync()).Where(e=>e.Date>=start&&e.Date<=end).ToList();
        var sessions=(await study.SessionsAsync()).Where(s=>DateOnly.FromDateTime(s.StartedAt)>=start&&DateOnly.FromDateTime(s.StartedAt)<=end).ToList();
        static string H(string? value)=>WebUtility.HtmlEncode(value??"");
        static string Money(decimal value)=>value.ToString("C",CultureInfo.GetCultureInfo("en-IN"));
        var html=new StringBuilder("""
            <!doctype html><html lang="en"><head><meta charset="utf-8">
            <meta name="viewport" content="width=device-width,initial-scale=1">
            <title>ActivityTracker weekly report</title>
            <style>
            body{font:16px/1.5 system-ui,sans-serif;background:#f1f5f9;color:#182230;margin:0;padding:20px}
            main{max-width:850px;margin:auto}section{background:white;border:1px solid #cbd5e1;border-radius:14px;padding:18px;margin:16px 0}
            h1,h2{color:#263d68}h2{font-size:1.25rem;margin:0 0 10px}table{border-collapse:collapse;width:100%;font-size:.9rem}
            th,td{text-align:left;padding:8px;border-bottom:1px solid #e2e8f0;overflow-wrap:anywhere}th{background:#f1f5f9}
            .wrap{overflow-x:auto}.muted{color:#526174}button{padding:8px 14px;border:1px solid #94a3b8;border-radius:8px;background:white}
            @media print{body{background:white;padding:0}button{display:none}section{break-inside:avoid}}
            </style></head><body><main>
            """);
        html.Append($"<h1>Weekly activity report</h1><p>{H(profile.Name)} · {start:dd MMM yyyy} – {end:dd MMM yyyy}</p>");
        html.Append("<button onclick=\"window.print()\">Print / save as PDF</button>");
        html.Append("<section><h2>My Day</h2><div class=\"wrap\"><table><tr><th>Date</th><th>Logged</th><th>Skipped</th><th>Score</th></tr>");
        foreach(var d in days)
            html.Append($"<tr><td>{d.Date:dd MMM}</td><td>{d.Items.Count(i=>i.Logged&&!i.Skipped)} / {d.Items.Count}</td><td>{d.Items.Count(i=>i.Skipped)}</td><td>{(d.Score is int score?score+"%":"—")}</td></tr>");
        html.Append("</table></div><p class=\"muted\">Today's score appears after all scheduled plans are logged.</p></section>");
        html.Append("<section><h2>Expense Book</h2><h3>Expenses by category</h3><table><tr><th>Category</th><th>Spent</th></tr>");
        foreach(var g in period.Where(e=>e.Type==MoneyEntryType.Expense).GroupBy(e=>e.CategoryName).OrderByDescending(g=>g.Sum(e=>e.Amount)))
            html.Append($"<tr><td>{H(g.Key)}</td><td>{Money(g.Sum(e=>e.Amount))}</td></tr>");
        html.Append($"</table><p>Total expenses <b>{Money(period.Where(e=>e.Type==MoneyEntryType.Expense).Sum(e=>e.Amount))}</b></p>");
        html.Append("<h3>Account balance at period end</h3><table><tr><th>Account</th><th>Balance</th></tr>");
        foreach(var a in accounts.Where(a=>a.DeletedOn is null||a.DeletedOn>=start))
            html.Append($"<tr><td>{H(a.Name)}</td><td>{Money(ExpenseService.Balance(a,entries.Where(e=>e.Date<=end)))}</td></tr>");
        html.Append("</table></section><section><h2>Food Diary</h2><table><tr><th>Classification</th><th>Entries</th></tr>");
        foreach(var health in new[]{FoodHealth.Healthy,FoodHealth.Unhealthy,FoodHealth.Okay})
            html.Append($"<tr><td>{(health==FoodHealth.Okay?"Unclassified (older entries)":health.ToString())}</td><td>{meals.Count(m=>m.Health==health)}</td></tr>");
        html.Append($"</table><p>Healthy share of classified entries: <b>{FoodService.HealthyShare(meals)}%</b></p></section>");
        html.Append($"<section><h2>Study Hub</h2><p>Total study time <b>{sessions.Sum(s=>s.DurationMinutes)} minutes</b></p><table><tr><th>Subject</th><th>Minutes</th></tr>");
        foreach(var g in sessions.GroupBy(s=>s.PlanName).OrderByDescending(g=>g.Sum(s=>s.DurationMinutes)))
            html.Append($"<tr><td>{H(g.Key)}</td><td>{g.Sum(s=>s.DurationMinutes)}</td></tr>");
        html.Append("</table></section></main></body></html>");
        await js.InvokeVoidAsync("downloadHtmlReport",$"ActivityTracker-Weekly-{end:yyyy-MM-dd}.html",html.ToString());
    }
}
