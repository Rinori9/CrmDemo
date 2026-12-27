using CRM.Application.Common;
using CRM.Application.Projects;
using CRM.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers;

[ApiController, Route("api/projects")]
public sealed class ProjectsController(ProjectService projects) : ControllerBase
{
    [HttpGet]
    public Task<PagedResult<ProjectDto>> Search([FromQuery] ProjectQuery query, CancellationToken ct) =>
        projects.SearchAsync(query, ct);

    [HttpGet("lookup"), Authorize(Roles = RoleNames.Staff)]
    public Task<IReadOnlyList<ProjectLookupDto>> Lookup(CancellationToken ct) => projects.LookupAsync(ct);

    [HttpGet("{id:guid}")]
    public Task<ProjectDto> Get(Guid id, CancellationToken ct) => projects.GetAsync(id, ct);

    [HttpPost, Authorize(Roles = RoleNames.Staff)]
    public async Task<ActionResult<ProjectDto>> Create(ProjectRequest request, CancellationToken ct)
    {
        var project = await projects.CreateAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = project.Id }, project);
    }

    [HttpPut("{id:guid}"), Authorize(Roles = RoleNames.Staff)]
    public Task<ProjectDto> Update(Guid id, ProjectRequest request, CancellationToken ct) =>
        projects.UpdateAsync(id, request, ct);

    [HttpDelete("{id:guid}"), Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await projects.DeleteAsync(id, ct);
        return NoContent();
    }
}
