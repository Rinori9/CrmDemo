using CRM.Application.Common;
using CRM.Application.Tasks;
using CRM.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers;

[ApiController, Route("api/tasks")]
public sealed class TasksController(TaskService tasks) : ControllerBase
{
    [HttpGet]
    public Task<PagedResult<TaskDto>> Search([FromQuery] TaskQuery query, CancellationToken ct) =>
        tasks.SearchAsync(query, ct);

    [HttpPost, Authorize(Roles = RoleNames.Staff)]
    public Task<TaskDto> Create(TaskRequest request, CancellationToken ct) => tasks.CreateAsync(request, ct);

    [HttpPut("{id:guid}"), Authorize(Roles = RoleNames.Staff)]
    public Task<TaskDto> Update(Guid id, TaskRequest request, CancellationToken ct) =>
        tasks.UpdateAsync(id, request, ct);

    [HttpPatch("{id:guid}/status"), Authorize(Roles = RoleNames.Staff)]
    public Task<TaskDto> ChangeStatus(Guid id, TaskStatusRequest request, CancellationToken ct) =>
        tasks.ChangeStatusAsync(id, request, ct);

    [HttpDelete("{id:guid}"), Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await tasks.DeleteAsync(id, ct);
        return NoContent();
    }
}
