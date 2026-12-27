using CRM.Application.Abstractions;
using CRM.Application.Dashboard;
using CRM.Domain.Entities;
using CRM.Domain.Enums;
using CRM.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Infrastructure.Repositories;

internal sealed class ActivityRepository(CrmDbContext db) : IActivityRepository
{
    public void Add(ClientActivity activity) => db.ClientActivities.Add(activity);

    public async Task<IReadOnlyList<ClientActivity>> ListAsync(Guid? clientId, int take, CancellationToken ct) =>
        await db.ClientActivities.AsNoTracking()
            .Include(a => a.Client).Include(a => a.User)
            .Where(a => clientId == null || a.ClientId == clientId)
            .OrderByDescending(a => a.OccurredAt).ThenByDescending(a => a.Id)
            .Take(take).ToListAsync(ct);
}

internal sealed class DashboardRepository(CrmDbContext db) : IDashboardRepository
{
    public async Task<DashboardCounts> GetCountsAsync(Guid? scope, DateTime utcNow, CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(utcNow);
        var clients = db.Clients.Where(c => scope == null || c.Id == scope);
        var projects = db.Projects.Where(p => scope == null || p.ClientId == scope);
        var tasks = db.Tasks.Where(t => scope == null || (t.ClientId == scope && t.ProjectId != null));
        var meetings = db.Meetings.Where(m => scope == null || m.ClientId == scope);

      
        return new DashboardCounts(
            await clients.CountAsync(ct),
            await projects.GroupBy(p => p.Status).Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count, ct),
            await tasks.GroupBy(t => t.Status).Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count, ct),
            await tasks.Where(t => t.Status != TaskItemStatus.Done)
                .GroupBy(t => t.Priority).Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count, ct),
            await tasks.CountAsync(t => t.Status != TaskItemStatus.Done && t.DueDate < today, ct),
            await meetings.CountAsync(m => m.Status == MeetingStatus.Scheduled && m.StartsAt >= utcNow, ct));
    }
}
