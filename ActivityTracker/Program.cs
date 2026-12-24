using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ActivityTracker;
using ActivityTracker.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<PlanService>();
builder.Services.AddScoped<LogService>();
builder.Services.AddScoped<BackupService>();
builder.Services.AddScoped<TrackerRepository>();
builder.Services.AddScoped<ExpenseService>();
builder.Services.AddScoped<FoodService>();
builder.Services.AddScoped<StudyService>();
builder.Services.AddScoped<WeeklyReportService>();

await builder.Build().RunAsync();
