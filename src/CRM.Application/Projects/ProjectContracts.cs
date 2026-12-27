using System.ComponentModel.DataAnnotations;
using CRM.Application.Common;
using CRM.Domain.Entities;
using CRM.Domain.Enums;

namespace CRM.Application.Projects;

public sealed class ProjectQuery : PageQuery
{
    public ProjectStatus? Status { get; set; }
    public Guid? ClientId { get; set; }
}

public sealed class ProjectRequest
{
    [Required] public Guid? ClientId { get; init; }
    [Required] public Guid? ManagerId { get; init; }
    [Required, StringLength(200)] public string Name { get; init; } = "";
    [StringLength(4000)] public string? Description { get; init; }
    [Required] public DateOnly? StartDate { get; init; }
    [Required] public DateOnly? Deadline { get; init; }
    public ProjectStatus Status { get; init; }
    [Range(0, 100)] public int Progress { get; init; }
}

public sealed record ProjectDto(
    Guid Id, Guid ClientId, string ClientName, Guid ManagerId, string ManagerName, string Name, string? Description,
    DateOnly StartDate, DateOnly Deadline, ProjectStatus Status, int Progress)
{
    public static ProjectDto From(Project p) =>
        new(p.Id, p.ClientId, p.Client?.CompanyName ?? "", p.ManagerId, p.Manager?.FullName ?? "", p.Name,
            p.Description, p.StartDate, p.Deadline, p.Status, p.Progress);
}

public sealed record ProjectLookupDto(Guid Id, string Name, Guid ClientId);
