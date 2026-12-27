using CRM.Application.Clients;
using CRM.Application.Common;
using CRM.Application.Dashboard;
using CRM.Application.Meetings;
using CRM.Application.Projects;
using CRM.Application.Tasks;
using CRM.Domain.Entities;

namespace CRM.Application.Abstractions;


public interface IUnitOfWork
{
    Task SaveChangesAsync(CancellationToken ct);
}

public interface IUserRepository
{
    Task<User?> FindByEmailAsync(string email, CancellationToken ct);
    Task<User?> GetAsync(Guid id, CancellationToken ct);
    Task<PagedResult<User>> SearchAsync(PageQuery query, CancellationToken ct);
    Task<IReadOnlyList<User>> ListActiveStaffAsync(CancellationToken ct);
    Task<Role> GetRoleAsync(string name, CancellationToken ct);
    Task<bool> EmailExistsAsync(string email, Guid? exceptId, CancellationToken ct);
    Task<int> CountActiveSuperAdminsAsync(CancellationToken ct);
    void Add(User user);
}

public interface IClientRepository
{
    Task<PagedResult<Client>> SearchAsync(ClientQuery query, Guid? scope, CancellationToken ct);
    Task<Client?> GetAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<LookupDto>> LookupAsync(CancellationToken ct);
    Task<IReadOnlyList<string>> CategoriesAsync(Guid? scope, CancellationToken ct);
    void Add(Client client);
    /// <summary>Marks the client and everything that belongs to it for deletion.</summary>
    Task RemoveWithRelatedAsync(Client client, CancellationToken ct);
}

public interface IProjectRepository
{
    Task<PagedResult<Project>> SearchAsync(ProjectQuery query, Guid? scope, CancellationToken ct);
    Task<Project?> GetAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<ProjectLookupDto>> LookupAsync(CancellationToken ct);
    void Add(Project project);
    /// <summary>Removes the project and its tasks; meetings are kept and unlinked.</summary>
    Task RemoveWithRelatedAsync(Project project, CancellationToken ct);
}

public interface ITaskRepository
{
    Task<PagedResult<TaskItem>> SearchAsync(TaskQuery query, Guid? scope, CancellationToken ct);
    Task<TaskItem?> GetAsync(Guid id, CancellationToken ct);
    void Add(TaskItem task);
    void Remove(TaskItem task);
}

public interface IMeetingRepository
{
    Task<PagedResult<Meeting>> SearchAsync(MeetingQuery query, Guid? scope, DateTime utcNow, CancellationToken ct);
    Task<Meeting?> GetAsync(Guid id, CancellationToken ct);
    void Add(Meeting meeting);
    void Remove(Meeting meeting);
}

public interface IActivityRepository
{
    void Add(ClientActivity activity);
    Task<IReadOnlyList<ClientActivity>> ListAsync(Guid? clientId, int take, CancellationToken ct);
}

public interface IDashboardRepository
{
    Task<DashboardCounts> GetCountsAsync(Guid? scope, DateTime utcNow, CancellationToken ct);
}
