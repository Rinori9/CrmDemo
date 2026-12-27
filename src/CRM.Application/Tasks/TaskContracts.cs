using System.ComponentModel.DataAnnotations;
using CRM.Application.Common;
using CRM.Domain.Entities;
using CRM.Domain.Enums;

namespace CRM.Application.Tasks;

public sealed class TaskQuery : PageQuery
{
    public TaskItemStatus? Status { get; set; }
    public TaskPriority? Priority { get; set; }
    public Guid? ProjectId { get; set; }
    public Guid? ClientId { get; set; }
    public Guid? AssigneeId { get; set; }
}

public sealed class TaskRequest
{
    [Required, StringLength(200)] public string Title { get; init; } = "";
    [StringLength(4000)] public string? Description { get; init; }
    public Guid? ClientId { get; init; }
    public Guid? ProjectId { get; init; }
    [Required] public Guid? AssigneeId { get; init; }
    public TaskPriority Priority { get; init; }
    public DateOnly? DueDate { get; init; }
    public TaskItemStatus Status { get; init; }
}

public sealed class TaskStatusRequest
{
    [Required] public TaskItemStatus? Status { get; init; }
}

public sealed record TaskDto(
    Guid Id, string Title, string? Description, Guid ClientId, string ClientName, Guid? ProjectId, string? ProjectName,
    Guid AssigneeId, string AssigneeName, TaskPriority Priority, DateOnly? DueDate, TaskItemStatus Status,
    DateTime? CompletedAt)
{
    public static TaskDto From(TaskItem t) =>
        new(t.Id, t.Title, t.Description, t.ClientId, t.Client?.CompanyName ?? "", t.ProjectId, t.Project?.Name,
            t.AssigneeId, t.Assignee?.FullName ?? "", t.Priority, t.DueDate, t.Status, t.CompletedAt);
}
