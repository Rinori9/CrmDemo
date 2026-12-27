using CRM.Application.Abstractions;
using CRM.Application.Common;
using CRM.Application.Tasks;
using CRM.Domain.Entities;
using CRM.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Infrastructure.Repositories;

internal sealed class TaskRepository(CrmDbContext db) : ITaskRepository
{
    private IQueryable<TaskItem> WithDetails =>
        db.Tasks.Include(t => t.Client).Include(t => t.Project).Include(t => t.Assignee);

    public Task<PagedResult<TaskItem>> SearchAsync(TaskQuery query, Guid? scope, CancellationToken ct)
    {
        var tasks = WithDetails.AsNoTracking();
       
        if (scope is not null) tasks = tasks.Where(t => t.ClientId == scope && t.ProjectId != null);
        if (query.ClientId is { } clientId) tasks = tasks.Where(t => t.ClientId == clientId);
        if (query.ProjectId is { } projectId) tasks = tasks.Where(t => t.ProjectId == projectId);
        if (query.AssigneeId is { } assigneeId) tasks = tasks.Where(t => t.AssigneeId == assigneeId);
        if (query.Status is { } status) tasks = tasks.Where(t => t.Status == status);
        if (query.Priority is { } priority) tasks = tasks.Where(t => t.Priority == priority);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            tasks = tasks.Where(t => t.Title.Contains(term));
        }
        return tasks.OrderBy(t => t.DueDate == null).ThenBy(t => t.DueDate).ThenBy(t => t.Id).ToPagedAsync(query, ct);
    }

    public Task<TaskItem?> GetAsync(Guid id, CancellationToken ct) => WithDetails.FirstOrDefaultAsync(t => t.Id == id, ct);
    public void Add(TaskItem task) => db.Tasks.Add(task);
    public void Remove(TaskItem task) => db.Tasks.Remove(task);
}
