using CRM.Application.Abstractions;
using CRM.Domain.Entities;

namespace CRM.Application.Common;

internal static class Guards
{
    
    public static void EnsureStaff(this ICurrentUser user)
    {
        if (user.ClientScope() is not null) throw new ForbiddenException();
    }

    public static async Task<User> RequireActiveStaffAsync(
        this IUserRepository users, Guid id, Guid? alreadyAssigned, CancellationToken ct)
    {
        var user = await users.GetAsync(id, ct);
        var isStaff = user?.Role?.Name is RoleNames.SuperAdmin or RoleNames.Manager;
        // An existing assignment may be kept even if that person was deactivated later.
        if (!isStaff || (!user!.IsActive && alreadyAssigned != id))
            throw new ValidationException("The selected user must be an active Manager or SuperAdmin.");
        return user;
    }

    public static string? TrimToNull(this string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
