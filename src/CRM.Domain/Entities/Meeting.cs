using CRM.Domain.Common;
using CRM.Domain.Enums;

namespace CRM.Domain.Entities;

public class Meeting : BaseEntity
{
    public Guid ClientId { get; set; }
    public Client? Client { get; set; }
    public Guid? ProjectId { get; set; }
    public Project? Project { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public DateTime StartsAt { get; set; }
    public int DurationMinutes { get; set; } = 60;
    public MeetingStatus Status { get; set; } = MeetingStatus.Scheduled;
}
