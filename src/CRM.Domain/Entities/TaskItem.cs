using CRM.Domain.Common;
using CRM.Domain.Enums;

namespace CRM.Domain.Entities;

public class TaskItem : BaseEntity
{
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public Guid ClientId { get; set; }
    public Client? Client { get; set; }
    public Guid? ProjectId { get; set; }
    public Project? Project { get; set; }
    public Guid AssigneeId { get; set; }
    public User? Assignee { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateOnly? DueDate { get; set; }
    public TaskItemStatus Status { get; private set; } = TaskItemStatus.Todo;
    public DateTime? CompletedAt { get; private set; }

    /// <returns>True when this call moved the task into the Done state.</returns>
    public bool ChangeStatus(TaskItemStatus status, DateTime utcNow)
    {
        var justCompleted = status == TaskItemStatus.Done && Status != TaskItemStatus.Done;
        if (justCompleted) CompletedAt = utcNow;
        else if (status != TaskItemStatus.Done) CompletedAt = null;
        Status = status;
        return justCompleted;
    }
}
