using CRM.Application.Abstractions;
using CRM.Application.Activities;
using CRM.Application.Common;
using CRM.Domain.Entities;
using CRM.Domain.Enums;

namespace CRM.Application.Tasks;

public sealed class TaskService(
    ITaskRepository tasks, IProjectRepository projects, IClientRepository clients, IUserRepository users,
    ActivityRecorder recorder, ICurrentUser currentUser, IUnitOfWork unitOfWork, TimeProvider clock)
{
    public async Task<PagedResult<TaskDto>> SearchAsync(TaskQuery query, CancellationToken ct) =>
        (await tasks.SearchAsync(query, currentUser.ClientScope(), ct)).Map(TaskDto.From);

    public async Task<TaskDto> CreateAsync(TaskRequest request, CancellationToken ct)
    {
        currentUser.EnsureStaff();
        var task = new TaskItem();
        await ApplyAsync(task, request, null, ct);
        var completed = task.ChangeStatus(request.Status, clock.GetUtcNow().UtcDateTime);
        tasks.Add(task);
        recorder.Record(task.ClientId, ActivityType.TaskCreated, $"Task \"{task.Title}\" was created");
        if (completed) RecordCompleted(task);
        await unitOfWork.SaveChangesAsync(ct);
        return await ReloadAsync(task.Id, ct);
    }

    public async Task<TaskDto> UpdateAsync(Guid id, TaskRequest request, CancellationToken ct)
    {
        currentUser.EnsureStaff();
        var task = await FindAsync(id, ct);
        await ApplyAsync(task, request, task.AssigneeId, ct);
        if (task.ChangeStatus(request.Status, clock.GetUtcNow().UtcDateTime)) RecordCompleted(task);
        await unitOfWork.SaveChangesAsync(ct);
        return await ReloadAsync(id, ct);
    }

    public async Task<TaskDto> ChangeStatusAsync(Guid id, TaskStatusRequest request, CancellationToken ct)
    {
        currentUser.EnsureStaff();
        var task = await FindAsync(id, ct);
        if (task.ChangeStatus(request.Status!.Value, clock.GetUtcNow().UtcDateTime)) RecordCompleted(task);
        await unitOfWork.SaveChangesAsync(ct);
        return await ReloadAsync(id, ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        currentUser.EnsureStaff();
        tasks.Remove(await FindAsync(id, ct));
        await unitOfWork.SaveChangesAsync(ct);
    }

    private async Task ApplyAsync(TaskItem task, TaskRequest request, Guid? currentAssignee, CancellationToken ct)
    {
        Guid clientId;
        if (request.ProjectId is { } projectId)
        {
            var project = await projects.GetAsync(projectId, ct)
                          ?? throw new ValidationException("The selected project does not exist.");
            if (request.ClientId is { } requested && requested != project.ClientId)
                throw new ValidationException("The project does not belong to the selected client.");
            clientId = project.ClientId;
        }
        else
        {
            clientId = request.ClientId ?? throw new ValidationException("Select a client or a project.");
            if (await clients.GetAsync(clientId, ct) is null)
                throw new ValidationException("The selected client does not exist.");
        }

        await users.RequireActiveStaffAsync(request.AssigneeId!.Value, currentAssignee, ct);

        task.Title = request.Title.Trim();
        task.Description = request.Description.TrimToNull();
        task.ClientId = clientId;
        task.ProjectId = request.ProjectId;
        task.AssigneeId = request.AssigneeId.Value;
        task.Priority = request.Priority;
        task.DueDate = request.DueDate;
    }

    private void RecordCompleted(TaskItem task) =>
        recorder.Record(task.ClientId, ActivityType.TaskCompleted, $"Task \"{task.Title}\" was completed");

    private async Task<TaskItem> FindAsync(Guid id, CancellationToken ct) =>
        await tasks.GetAsync(id, ct) ?? throw new NotFoundException("Task");

    private async Task<TaskDto> ReloadAsync(Guid id, CancellationToken ct) => TaskDto.From(await FindAsync(id, ct));
}
