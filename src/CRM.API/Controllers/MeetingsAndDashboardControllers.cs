using CRM.Application.Common;
using CRM.Application.Dashboard;
using CRM.Application.Meetings;
using CRM.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers;

[ApiController, Route("api/meetings")]
public sealed class MeetingsController(MeetingService meetings) : ControllerBase
{
    [HttpGet]
    public Task<PagedResult<MeetingDto>> Search([FromQuery] MeetingQuery query, CancellationToken ct) =>
        meetings.SearchAsync(query, ct);

    [HttpPost, Authorize(Roles = RoleNames.Staff)]
    public Task<MeetingDto> Create(MeetingRequest request, CancellationToken ct) => meetings.CreateAsync(request, ct);

    [HttpPut("{id:guid}"), Authorize(Roles = RoleNames.Staff)]
    public Task<MeetingDto> Update(Guid id, MeetingRequest request, CancellationToken ct) =>
        meetings.UpdateAsync(id, request, ct);

    [HttpDelete("{id:guid}"), Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await meetings.DeleteAsync(id, ct);
        return NoContent();
    }
}

[ApiController, Route("api/dashboard")]
public sealed class DashboardController(DashboardService dashboard) : ControllerBase
{
    [HttpGet]
    public Task<DashboardDto> Get(CancellationToken ct) => dashboard.GetAsync(ct);
}
