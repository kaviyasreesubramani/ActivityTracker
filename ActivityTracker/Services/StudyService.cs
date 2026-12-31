using ActivityTracker.Models;

namespace ActivityTracker.Services;

public class StudyService(TrackerRepository store)
{
    public const string PlansKey="study_plans", SessionsKey="study_sessions", TimerKey="study_timer";
    public Task<List<StudyPlan>> PlansAsync()=>store.ReadListAsync<StudyPlan>(PlansKey);
    public Task<List<StudySession>> SessionsAsync()=>store.ReadListAsync<StudySession>(SessionsKey);
    public Task<StudyTimerState?> TimerAsync()=>store.ReadAsync<StudyTimerState>(TimerKey);
    public Task SaveTimerAsync(StudyTimerState state)=>store.WriteAsync(TimerKey,state);
    public async Task SavePlanAsync(StudyPlan plan){var xs=await PlansAsync();var i=xs.FindIndex(x=>x.Id==plan.Id);if(i<0)xs.Add(plan);else xs[i]=plan;await store.WriteAsync(PlansKey,xs);}
    public async Task DeletePlanAsync(Guid id){var xs=await PlansAsync();xs.RemoveAll(x=>x.Id==id);await store.WriteAsync(PlansKey,xs);}
    public async Task SaveSessionAsync(StudySession session){var xs=await SessionsAsync();var i=xs.FindIndex(x=>x.Id==session.Id);if(i<0)xs.Add(session);else xs[i]=session;await store.WriteAsync(SessionsKey,xs);}
    public static (DateOnly Start, DateOnly End) Period(DateOnly anchor, string view) => view switch {
        "Day" => (anchor,anchor), "Week" => (anchor.AddDays(-(((int)anchor.DayOfWeek+6)%7)), anchor.AddDays(6-(((int)anchor.DayOfWeek+6)%7))),
        "Month" => (new(anchor.Year,anchor.Month,1),new DateOnly(anchor.Year,anchor.Month,1).AddMonths(1).AddDays(-1)), _ => (new(anchor.Year,1,1),new(anchor.Year,12,31))
    };
}
