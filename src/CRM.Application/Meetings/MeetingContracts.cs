using System.ComponentModel.DataAnnotations;
using CRM.Application.Common;
using CRM.Domain.Entities;
using CRM.Domain.Enums;

namespace CRM.Application.Meetings;

public sealed class MeetingQuery : PageQuery
{
    public MeetingStatus? Status { get; set; }
    public Guid? ClientId { get; set; }
    public Guid? ProjectId { get; set; }
    
    public bool Upcoming { get; set; }
}

public sealed class MeetingRequest
{
    [Required] public Guid? ClientId { get; init; }
    public Guid? ProjectId { get; init; }
    [Required, StringLength(200)] public string Title { get; init; } = "";
    [StringLength(4000)] public string? Description { get; init; }
    [Required] public DateTimeOffset? StartsAt { get; init; }
    [Range(15, 480)] public int DurationMinutes { get; init; } = 60;
    public MeetingStatus Status { get; init; }
}

public sealed record MeetingDto(
    Guid Id, Guid ClientId, string ClientName, Guid? ProjectId, string? ProjectName, string Title, string? Description,
    DateTime StartsAt, int DurationMinutes, MeetingStatus Status)
{
    public static MeetingDto From(Meeting m) =>
        new(m.Id, m.ClientId, m.Client?.CompanyName ?? "", m.ProjectId, m.Project?.Name, m.Title, m.Description,
            m.StartsAt, m.DurationMinutes, m.Status);
}
