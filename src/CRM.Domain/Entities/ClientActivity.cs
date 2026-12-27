using CRM.Domain.Common;
using CRM.Domain.Enums;

namespace CRM.Domain.Entities;

public class ClientActivity : BaseEntity
{
    public Guid ClientId { get; set; }
    public Client? Client { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public ActivityType Type { get; set; }
    public string Description { get; set; } = "";
    public DateTime OccurredAt { get; set; }
}
