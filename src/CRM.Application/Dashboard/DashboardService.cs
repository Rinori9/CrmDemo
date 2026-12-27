using CRM.Application.Abstractions;
using CRM.Application.Activities;
using CRM.Application.Meetings;
using CRM.Domain.Enums;

namespace CRM.Application.Dashboard;

public sealed record DashboardCounts(
    int TotalClients,
    IReadOnlyDictionary<ProjectStatus, int> ProjectsByStatus,
    IReadOnlyDictionary<TaskItemStatus, int> TasksByStatus,
    IReadOnlyDictionary<TaskPriority, int> OpenTasksByPriority,
    int OverdueTasks,
    int UpcomingMeetings);

public sealed record ChartPoint(string Name, int Value);

public sealed record DashboardDto(
    int TotalClients, int ActiveProjects, int PendingTasks, int CompletedTasks, int OverdueTasks, int UpcomingMeetings,
    IReadOnlyList<ChartPoint> ProjectStatus, IReadOnlyList<ChartPoint> TaskStatus,
    IReadOnlyList<ChartPoint> TaskPriority,
    IReadOnlyList<MeetingDto> NextMeetings, IReadOnlyList<ActivityDto> RecentActivities);

public sealed class DashboardService(
    IDashboardRepository dashboard, IMeetingRepository meetings, IActivityRepository activities,
    ICurrentUser currentUser, TimeProvider clock)
{
    public async Task<DashboardDto> GetAsync(CancellationToken ct)
    {
        var scope = currentUser.ClientScope();
        var now = clock.GetUtcNow().UtcDateTime;
        var counts = await dashboard.GetCountsAsync(scope, now, ct);
        var next = await meetings.SearchAsync(new MeetingQuery { Upcoming = true, PageSize = 5 }, scope, now, ct);
        // The activity history is an internal audit trail and is not shown to clients.
        var recent = scope is null ? await activities.ListAsync(null, 8, ct) : [];

        var completed = counts.TasksByStatus.GetValueOrDefault(TaskItemStatus.Done);
        return new DashboardDto(
            counts.TotalClients,
            counts.ProjectsByStatus.GetValueOrDefault(Domain.Enums.ProjectStatus.InProgress),
            counts.TasksByStatus.Values.Sum() - completed,
            completed,
            counts.OverdueTasks,
            counts.UpcomingMeetings,
            Series(counts.ProjectsByStatus),
            Series(counts.TasksByStatus),
            Series(counts.OpenTasksByPriority),
            next.Items.Select(MeetingDto.From).ToList(),
            recent.Select(ActivityDto.From).ToList());
    }

    
    private static List<ChartPoint> Series<T>(IReadOnlyDictionary<T, int> values) where T : struct, Enum =>
        Enum.GetValues<T>().Select(k => new ChartPoint(k.ToString(), values.GetValueOrDefault(k))).ToList();
}
