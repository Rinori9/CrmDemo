using CRM.Application.Abstractions;
using CRM.Application.Common;
using CRM.Domain.Entities;

namespace CRM.Application.Users;

public sealed class UserService(
    IUserRepository users, IClientRepository clients, IPasswordHasher hasher, ICurrentUser currentUser, IUnitOfWork unitOfWork)
{
    public async Task<PagedResult<UserDto>> SearchAsync(PageQuery query, CancellationToken ct)
    {
        EnsureSuperAdmin();
        return (await users.SearchAsync(query, ct)).Map(UserDto.From);
    }

    public async Task<IReadOnlyList<StaffDto>> ListStaffAsync(CancellationToken ct)
    {
        if (currentUser.IsClient()) throw new ForbiddenException();
        return (await users.ListActiveStaffAsync(ct))
            .Select(u => new StaffDto(u.Id, u.FullName, u.Role?.Name ?? "")).ToList();
    }

    public async Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken ct)
    {
        EnsureSuperAdmin();
        var email = request.Email.Trim();
        if (await users.EmailExistsAsync(email, null, ct))
            throw new ConflictException("A user with this email already exists.");

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = email,
            PasswordHash = hasher.Hash(request.Password)
        };
        await AssignRoleAsync(user, request.Role, request.ClientId, ct);
        users.Add(user);
        await unitOfWork.SaveChangesAsync(ct);
        return await ReloadAsync(user.Id, ct);
    }

    public async Task<UserDto> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken ct)
    {
        EnsureSuperAdmin();
        var user = await users.GetAsync(id, ct) ?? throw new NotFoundException("User");
        var email = request.Email.Trim();
        if (await users.EmailExistsAsync(email, id, ct))
            throw new ConflictException("A user with this email already exists.");

        var oldRole = user.Role!.Name;
        var roleChanged = oldRole != request.Role;
        var accessChanged = roleChanged || user.ClientId != request.ClientId || user.IsActive != request.IsActive;

        if (id == currentUser.UserId && (roleChanged || !request.IsActive))
            throw new ConflictException("You cannot change your own role or deactivate yourself.");

        // Staff own projects, tasks and history entries, so they can never turn into portal users (or back).
        if ((oldRole == RoleNames.Client) != (request.Role == RoleNames.Client))
            throw new ConflictException("Staff and client accounts cannot be converted. Create a new account instead.");

        var removesAdmin = oldRole == RoleNames.SuperAdmin && user.IsActive
                           && (request.Role != RoleNames.SuperAdmin || !request.IsActive);
        if (removesAdmin && await users.CountActiveSuperAdminsAsync(ct) <= 1)
            throw new ConflictException("At least one active SuperAdmin is required.");

        user.FullName = request.FullName.Trim();
        user.Email = email;
        user.IsActive = request.IsActive;
        await AssignRoleAsync(user, request.Role, request.ClientId, ct);
        if (accessChanged) user.RevokeSessions();

        await unitOfWork.SaveChangesAsync(ct);
        return await ReloadAsync(id, ct);
    }

    public async Task ResetPasswordAsync(Guid id, ResetPasswordRequest request, CancellationToken ct)
    {
        EnsureSuperAdmin();
        var user = await users.GetAsync(id, ct) ?? throw new NotFoundException("User");
        user.PasswordHash = hasher.Hash(request.Password);
        user.RevokeSessions();
        await unitOfWork.SaveChangesAsync(ct);
    }

    private async Task AssignRoleAsync(User user, string roleName, Guid? clientId, CancellationToken ct)
    {
        if (RoleNames.All.All(r => r.Name != roleName)) throw new ValidationException("Unknown role.");
        if (clientId is { } id && await clients.GetAsync(id, ct) is null)
            throw new ValidationException("The selected client does not exist.");
        user.AssignRole(await users.GetRoleAsync(roleName, ct), clientId);
    }

    private async Task<UserDto> ReloadAsync(Guid id, CancellationToken ct) =>
        UserDto.From((await users.GetAsync(id, ct))!);

    // Defence in depth: the controller is also restricted to SuperAdmin.
    private void EnsureSuperAdmin()
    {
        if (currentUser.Role != RoleNames.SuperAdmin) throw new ForbiddenException();
    }
}
