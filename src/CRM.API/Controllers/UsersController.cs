using CRM.Application.Common;
using CRM.Application.Users;
using CRM.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers;

[ApiController, Route("api/users")]
public sealed class UsersController(UserService users) : ControllerBase
{
    [HttpGet, Authorize(Roles = RoleNames.SuperAdmin)]
    public Task<PagedResult<UserDto>> Search([FromQuery] PageQuery query, CancellationToken ct) =>
        users.SearchAsync(query, ct);

    [HttpGet("assignable"), Authorize(Roles = RoleNames.Staff)]
    public Task<IReadOnlyList<StaffDto>> Assignable(CancellationToken ct) => users.ListStaffAsync(ct);

    [HttpPost, Authorize(Roles = RoleNames.SuperAdmin)]
    public Task<UserDto> Create(CreateUserRequest request, CancellationToken ct) => users.CreateAsync(request, ct);

    [HttpPut("{id:guid}"), Authorize(Roles = RoleNames.SuperAdmin)]
    public Task<UserDto> Update(Guid id, UpdateUserRequest request, CancellationToken ct) =>
        users.UpdateAsync(id, request, ct);

    [HttpPut("{id:guid}/password"), Authorize(Roles = RoleNames.SuperAdmin)]
    public async Task<IActionResult> ResetPassword(Guid id, ResetPasswordRequest request, CancellationToken ct)
    {
        await users.ResetPasswordAsync(id, request, ct);
        return NoContent();
    }
}
