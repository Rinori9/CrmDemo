using System.ComponentModel.DataAnnotations;
using CRM.Application.Common;
using CRM.Domain.Entities;
using CRM.Domain.Enums;

namespace CRM.Application.Clients;

public sealed class ClientQuery : PageQuery
{
    public ClientStatus? Status { get; set; }
    public string? Category { get; set; }
}

public sealed class ClientRequest
{
    [Required, StringLength(200)] public string CompanyName { get; init; } = "";
    [Required, StringLength(150)] public string ContactPerson { get; init; } = "";
    [Required, EmailAddress, StringLength(256)] public string Email { get; init; } = "";
    [StringLength(50)] public string? Phone { get; init; }
    [StringLength(300)] public string? Address { get; init; }
    [StringLength(100)] public string? BusinessCategory { get; init; }
    public ClientStatus Status { get; init; }
    [StringLength(4000)] public string? Notes { get; init; }
}

public sealed record ClientDto(
    Guid Id, string CompanyName, string ContactPerson, string Email, string? Phone, string? Address,
    string? BusinessCategory, ClientStatus Status, string? Notes, DateTime CreatedAt)
{
    public static ClientDto From(Client c, bool includeNotes) =>
        new(c.Id, c.CompanyName, c.ContactPerson, c.Email, c.Phone, c.Address, c.BusinessCategory, c.Status,
            includeNotes ? c.Notes : null, c.CreatedAt);
}
