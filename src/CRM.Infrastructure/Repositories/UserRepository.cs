using CRM.Application.Abstractions;
using CRM.Application.Common;
using CRM.Domain.Entities;
using CRM.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Infrastructure.Repositories;

internal sealed class UserRepository(CrmDbContext db) : IUserRepository
{
    private IQueryable<User> WithDetails => db.Users.Include(u => u.Role).Include(u => u.Client);

    public Task<User?> FindByEmailAsync(string email, CancellationToken ct) =>
        WithDetails.FirstOrDefaultAsync(u => u.Email == email, ct);

    public Task<User?> GetAsync(Guid id, CancellationToken ct) => WithDetails.FirstOrDefaultAsync(u => u.Id == id, ct);

    public Task<PagedResult<User>> SearchAsync(PageQuery query, CancellationToken ct)
    {
        var users = WithDetails.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            users = users.Where(u => u.FullName.Contains(term) || u.Email.Contains(term));
        }
        return users.OrderBy(u => u.FullName).ThenBy(u => u.Id).ToPagedAsync(query, ct);
    }

    public async Task<IReadOnlyList<User>> ListActiveStaffAsync(CancellationToken ct) =>
        await db.Users.AsNoTracking().Include(u => u.Role)
            .Where(u => u.IsActive && u.Role!.Name != RoleNames.Client)
            .OrderBy(u => u.FullName).ToListAsync(ct);

    public Task<Role> GetRoleAsync(string name, CancellationToken ct) => db.Roles.SingleAsync(r => r.Name == name, ct);

    public Task<bool> EmailExistsAsync(string email, Guid? exceptId, CancellationToken ct) =>
        db.Users.AnyAsync(u => u.Email == email && u.Id != exceptId, ct);

    public Task<int> CountActiveSuperAdminsAsync(CancellationToken ct) =>
        db.Users.CountAsync(u => u.IsActive && u.Role!.Name == RoleNames.SuperAdmin, ct);

    public void Add(User user) => db.Users.Add(user);
}
