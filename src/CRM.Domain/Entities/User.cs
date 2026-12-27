using CRM.Domain.Common;

namespace CRM.Domain.Entities;

public class User : BaseEntity
{
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public int RoleId { get; private set; }
    public Role? Role { get; private set; }
    /// <summary>Set only for Client-role (portal) users.</summary>
    public Guid? ClientId { get; private set; }
    public Client? Client { get; private set; }
    public bool IsActive { get; set; } = true;
    /// <summary>Embedded in each token; rotating it revokes all existing sessions.</summary>
    public Guid SecurityStamp { get; private set; } = Guid.NewGuid();

    public void AssignRole(Role role, Guid? clientId)
    {
        var isClient = role.Name == RoleNames.Client;
        if (isClient && clientId is null)
            throw new DomainException("A client user must be linked to a client company.");
        if (!isClient && clientId is not null)
            throw new DomainException("Only client users can be linked to a client company.");

        Role = role;
        RoleId = role.Id;
        ClientId = clientId;
    }

    public void RevokeSessions() => SecurityStamp = Guid.NewGuid();
}
