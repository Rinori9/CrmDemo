using CRM.Application.Abstractions;
using CRM.Application.Activities;
using CRM.Application.Common;
using CRM.Domain.Entities;
using CRM.Domain.Enums;

namespace CRM.Application.Clients;

public sealed class ClientService(
    IClientRepository clients, IActivityRepository activities, ActivityRecorder recorder,
    ICurrentUser currentUser, IUnitOfWork unitOfWork)
{
    public async Task<PagedResult<ClientDto>> SearchAsync(ClientQuery query, CancellationToken ct) =>
        (await clients.SearchAsync(query, currentUser.ClientScope(), ct)).Map(ToDto);

    public async Task<ClientDto> GetAsync(Guid id, CancellationToken ct) => ToDto(await FindVisibleAsync(id, ct));

    public async Task<IReadOnlyList<LookupDto>> LookupAsync(CancellationToken ct)
    {
        currentUser.EnsureStaff();
        return await clients.LookupAsync(ct);
    }

    public Task<IReadOnlyList<string>> CategoriesAsync(CancellationToken ct) =>
        clients.CategoriesAsync(currentUser.ClientScope(), ct);

    public async Task<IReadOnlyList<ActivityDto>> ActivitiesAsync(Guid id, CancellationToken ct)
    {
        currentUser.EnsureStaff();
        await FindVisibleAsync(id, ct);
        return (await activities.ListAsync(id, 100, ct)).Select(ActivityDto.From).ToList();
    }

    public async Task<ClientDto> CreateAsync(ClientRequest request, CancellationToken ct)
    {
        currentUser.EnsureStaff();
        var client = new Client();
        Apply(client, request);
        clients.Add(client);
        recorder.Record(client.Id, ActivityType.ClientCreated, $"Client \"{client.CompanyName}\" was created");
        await unitOfWork.SaveChangesAsync(ct);
        return ToDto(client);
    }

    public async Task<ClientDto> UpdateAsync(Guid id, ClientRequest request, CancellationToken ct)
    {
        currentUser.EnsureStaff();
        var client = await FindVisibleAsync(id, ct);
        var oldStatus = client.Status;
        Apply(client, request);
        recorder.Record(client.Id, ActivityType.ClientUpdated, oldStatus == client.Status
            ? "Client information was updated"
            : $"Client status changed from {oldStatus} to {client.Status}");
        await unitOfWork.SaveChangesAsync(ct);
        return ToDto(client);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        currentUser.EnsureStaff();
        await clients.RemoveWithRelatedAsync(await FindVisibleAsync(id, ct), ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    
    private async Task<Client> FindVisibleAsync(Guid id, CancellationToken ct)
    {
        var scope = currentUser.ClientScope();
        var client = scope is null || scope == id ? await clients.GetAsync(id, ct) : null;
        return client ?? throw new NotFoundException("Client");
    }

    private ClientDto ToDto(Client client) => ClientDto.From(client, includeNotes: !currentUser.IsClient());

    private static void Apply(Client client, ClientRequest request)
    {
        client.CompanyName = request.CompanyName.Trim();
        client.ContactPerson = request.ContactPerson.Trim();
        client.Email = request.Email.Trim();
        client.Phone = request.Phone.TrimToNull();
        client.Address = request.Address.TrimToNull();
        client.BusinessCategory = request.BusinessCategory.TrimToNull();
        client.Status = request.Status;
        client.Notes = request.Notes.TrimToNull();
    }
}
