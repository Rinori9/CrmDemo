using CRM.Domain.Common;
using CRM.Domain.Enums;

namespace CRM.Domain.Entities;

public class Client : BaseEntity
{
    public string CompanyName { get; set; } = "";
    public string ContactPerson { get; set; } = "";
    public string Email { get; set; } = "";
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? BusinessCategory { get; set; }
    public ClientStatus Status { get; set; } = ClientStatus.Lead;
    /// <summary>Internal notes. Never exposed to Client-role users.</summary>
    public string? Notes { get; set; }
}
