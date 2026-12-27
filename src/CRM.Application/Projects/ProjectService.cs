using CRM.Application.Abstractions;
using CRM.Application.Activities;
using CRM.Application.Common;
using CRM.Domain.Entities;
using CRM.Domain.Enums;

namespace CRM.Application.Projects;

public sealed class ProjectService(
    IProjectRepository projects, IClientRepository clients, IUserRepository users, ActivityRecorder recorder,
    ICurrentUser currentUser, IUnitOfWork unitOfWork)
{
    public async Task<PagedResult<ProjectDto>> SearchAsync(ProjectQuery query, CancellationToken ct) =>
        (await projects.SearchAsync(query, currentUser.ClientScope(), ct)).Map(ProjectDto.From);

    public async Task<ProjectDto> GetAsync(Guid id, CancellationToken ct) =>
        ProjectDto.From(await FindVisibleAsync(id, ct));

    public async Task<IReadOnlyList<ProjectLookupDto>> LookupAsync(CancellationToken ct)
    {
        currentUser.EnsureStaff();
        return await projects.LookupAsync(ct);
    }

    public async Task<ProjectDto> CreateAsync(ProjectRequest request, CancellationToken ct)
    {
        currentUser.EnsureStaff();
        if (await clients.GetAsync(request.ClientId!.Value, ct) is null)
            throw new ValidationException("The selected client does not exist.");
        await users.RequireActiveStaffAsync(request.ManagerId!.Value, null, ct);

        var project = new Project { ClientId = request.ClientId.Value };
        Apply(project, request);
        projects.Add(project);
        recorder.Record(project.ClientId, ActivityType.ProjectCreated, $"Project \"{project.Name}\" was created");
        await unitOfWork.SaveChangesAsync(ct);
        return ProjectDto.From((await projects.GetAsync(project.Id, ct))!);
    }

    public async Task<ProjectDto> UpdateAsync(Guid id, ProjectRequest request, CancellationToken ct)
    {
        currentUser.EnsureStaff();
        var project = await FindVisibleAsync(id, ct);
        if (project.ClientId != request.ClientId)
            throw new ValidationException("A project cannot be moved to another client.");
        await users.RequireActiveStaffAsync(request.ManagerId!.Value, project.ManagerId, ct);

        var oldStatus = project.Status;
        Apply(project, request);
        if (oldStatus != project.Status)
            recorder.Record(project.ClientId, ActivityType.ProjectUpdated,
                $"Project \"{project.Name}\" moved from {oldStatus} to {project.Status}");
        await unitOfWork.SaveChangesAsync(ct);
        return ProjectDto.From((await projects.GetAsync(id, ct))!);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        currentUser.EnsureStaff();
        await projects.RemoveWithRelatedAsync(await FindVisibleAsync(id, ct), ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    private async Task<Project> FindVisibleAsync(Guid id, CancellationToken ct)
    {
        var project = await projects.GetAsync(id, ct);
        var scope = currentUser.ClientScope();
        if (project is null || (scope is not null && project.ClientId != scope))
            throw new NotFoundException("Project");
        return project;
    }

    private static void Apply(Project project, ProjectRequest request)
    {
        project.ManagerId = request.ManagerId!.Value;
        project.Name = request.Name.Trim();
        project.Description = request.Description.TrimToNull();
        project.SetSchedule(request.StartDate!.Value, request.Deadline!.Value);
        project.SetProgress(request.Status, request.Progress);
    }
}
