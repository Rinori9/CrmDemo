using CRM.Application.Abstractions;
using CRM.Application.Clients;
using CRM.Application.Common;
using CRM.Domain.Entities;
using CRM.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Infrastructure.Repositories;

internal sealed class ClientRepository(CrmDbContext db) : IClientRepository
{
    public Task<PagedResult<Client>> SearchAsync(ClientQuery query, Guid? scope, CancellationToken ct)
    {
        var clients = db.Clients.AsNoTracking();
        if (scope is not null) clients = clients.Where(c => c.Id == scope);
        if (query.Status is { } status) clients = clients.Where(c => c.Status == status);
        if (!string.IsNullOrWhiteSpace(query.Category)) clients = clients.Where(c => c.BusinessCategory == query.Category);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            clients = clients.Where(c =>
                c.CompanyName.Contains(term) || c.ContactPerson.Contains(term) || c.Email.Contains(term));
        }
        return clients.OrderBy(c => c.CompanyName).ThenBy(c => c.Id).ToPagedAsync(query, ct);
    }

    public Task<Client?> GetAsync(Guid id, CancellationToken ct) => db.Clients.FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<IReadOnlyList<LookupDto>> LookupAsync(CancellationToken ct) =>
        await db.Clients.OrderBy(c => c.CompanyName).Select(c => new LookupDto(c.Id, c.CompanyName)).ToListAsync(ct);

    public async Task<IReadOnlyList<string>> CategoriesAsync(Guid? scope, CancellationToken ct) =>
        await db.Clients
            .Where(c => c.BusinessCategory != null && (scope == null || c.Id == scope))
            .Select(c => c.BusinessCategory!).Distinct().OrderBy(c => c).ToListAsync(ct);

    public void Add(Client client) => db.Clients.Add(client);

    public async Task RemoveWithRelatedAsync(Client client, CancellationToken ct)
    {
       
        db.Tasks.RemoveRange(await db.Tasks.Where(x => x.ClientId == client.Id).ToListAsync(ct));
        db.Meetings.RemoveRange(await db.Meetings.Where(x => x.ClientId == client.Id).ToListAsync(ct));
        db.Projects.RemoveRange(await db.Projects.Where(x => x.ClientId == client.Id).ToListAsync(ct));
        db.ClientActivities.RemoveRange(await db.ClientActivities.Where(x => x.ClientId == client.Id).ToListAsync(ct));
        db.Users.RemoveRange(await db.Users.Where(x => x.ClientId == client.Id).ToListAsync(ct));
        db.Clients.Remove(client);
    }
}
