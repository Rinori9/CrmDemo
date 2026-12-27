using CRM.Application.Activities;
using CRM.Application.Clients;
using CRM.Application.Common;
using CRM.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers;

[ApiController, Route("api/clients")]
public sealed class ClientsController(ClientService clients) : ControllerBase
{
    [HttpGet]
    public Task<PagedResult<ClientDto>> Search([FromQuery] ClientQuery query, CancellationToken ct) =>
        clients.SearchAsync(query, ct);

    [HttpGet("lookup"), Authorize(Roles = RoleNames.Staff)]
    public Task<IReadOnlyList<LookupDto>> Lookup(CancellationToken ct) => clients.LookupAsync(ct);

    [HttpGet("categories")]
    public Task<IReadOnlyList<string>> Categories(CancellationToken ct) => clients.CategoriesAsync(ct);

    [HttpGet("{id:guid}")]
    public Task<ClientDto> Get(Guid id, CancellationToken ct) => clients.GetAsync(id, ct);

    [HttpGet("{id:guid}/activities"), Authorize(Roles = RoleNames.Staff)]
    public Task<IReadOnlyList<ActivityDto>> Activities(Guid id, CancellationToken ct) => clients.ActivitiesAsync(id, ct);

    [HttpPost, Authorize(Roles = RoleNames.Staff)]
    public async Task<ActionResult<ClientDto>> Create(ClientRequest request, CancellationToken ct)
    {
        var client = await clients.CreateAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = client.Id }, client);
    }

    [HttpPut("{id:guid}"), Authorize(Roles = RoleNames.Staff)]
    public Task<ClientDto> Update(Guid id, ClientRequest request, CancellationToken ct) =>
        clients.UpdateAsync(id, request, ct);

    [HttpDelete("{id:guid}"), Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await clients.DeleteAsync(id, ct);
        return NoContent();
    }
}
