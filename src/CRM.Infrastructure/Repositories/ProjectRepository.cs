using CRM.Application.Abstractions;
using CRM.Application.Common;
using CRM.Application.Projects;
using CRM.Domain.Entities;
using CRM.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Infrastructure.Repositories;

internal sealed class ProjectRepository(CrmDbContext db) : IProjectRepository
{
    private IQueryable<Project> WithDetails => db.Projects.Include(p => p.Client).Include(p => p.Manager);

    public Task<PagedResult<Project>> SearchAsync(ProjectQuery query, Guid? scope, CancellationToken ct)
    {
        var projects = WithDetails.AsNoTracking();
        if (scope is not null) projects = projects.Where(p => p.ClientId == scope);
        if (query.ClientId is { } clientId) projects = projects.Where(p => p.ClientId == clientId);
        if (query.Status is { } status) projects = projects.Where(p => p.Status == status);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            projects = projects.Where(p => p.Name.Contains(term) || p.Client!.CompanyName.Contains(term));
        }
        return projects.OrderBy(p => p.Deadline).ThenBy(p => p.Id).ToPagedAsync(query, ct);
    }

    public Task<Project?> GetAsync(Guid id, CancellationToken ct) =>
        WithDetails.FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IReadOnlyList<ProjectLookupDto>> LookupAsync(CancellationToken ct) =>
        await db.Projects.OrderBy(p => p.Name)
            .Select(p => new ProjectLookupDto(p.Id, p.Name, p.ClientId)).ToListAsync(ct);

    public void Add(Project project) => db.Projects.Add(project);

    public async Task RemoveWithRelatedAsync(Project project, CancellationToken ct)
    {
        db.Tasks.RemoveRange(await db.Tasks.Where(t => t.ProjectId == project.Id).ToListAsync(ct));
        foreach (var meeting in await db.Meetings.Where(m => m.ProjectId == project.Id).ToListAsync(ct))
            meeting.ProjectId = null;
        db.Projects.Remove(project);
    }
}
