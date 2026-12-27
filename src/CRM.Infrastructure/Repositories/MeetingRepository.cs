using CRM.Application.Abstractions;
using CRM.Application.Common;
using CRM.Application.Meetings;
using CRM.Domain.Entities;
using CRM.Domain.Enums;
using CRM.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Infrastructure.Repositories;

internal sealed class MeetingRepository(CrmDbContext db) : IMeetingRepository
{
    private IQueryable<Meeting> WithDetails => db.Meetings.Include(m => m.Client).Include(m => m.Project);

    public Task<PagedResult<Meeting>> SearchAsync(
        MeetingQuery query, Guid? scope, DateTime utcNow, CancellationToken ct)
    {
        var meetings = WithDetails.AsNoTracking();
        if (scope is not null) meetings = meetings.Where(m => m.ClientId == scope);
        if (query.ClientId is { } clientId) meetings = meetings.Where(m => m.ClientId == clientId);
        if (query.ProjectId is { } projectId) meetings = meetings.Where(m => m.ProjectId == projectId);
        if (query.Status is { } status) meetings = meetings.Where(m => m.Status == status);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            meetings = meetings.Where(m => m.Title.Contains(term) || m.Client!.CompanyName.Contains(term));
        }
        var ordered = query.Upcoming
            ? meetings.Where(m => m.Status == MeetingStatus.Scheduled && m.StartsAt >= utcNow).OrderBy(m => m.StartsAt)
            : meetings.OrderByDescending(m => m.StartsAt);
        return ordered.ThenBy(m => m.Id).ToPagedAsync(query, ct);
    }

    public Task<Meeting?> GetAsync(Guid id, CancellationToken ct) => WithDetails.FirstOrDefaultAsync(m => m.Id == id, ct);
    public void Add(Meeting meeting) => db.Meetings.Add(meeting);
    public void Remove(Meeting meeting) => db.Meetings.Remove(meeting);
}
