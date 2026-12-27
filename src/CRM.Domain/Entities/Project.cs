using CRM.Domain.Common;
using CRM.Domain.Enums;

namespace CRM.Domain.Entities;

public class Project : BaseEntity
{
    public Guid ClientId { get; set; }
    public Client? Client { get; set; }
    public Guid ManagerId { get; set; }
    public User? Manager { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly Deadline { get; private set; }
    public ProjectStatus Status { get; private set; }
    public int Progress { get; private set; }

    public void SetSchedule(DateOnly startDate, DateOnly deadline)
    {
        if (deadline < startDate)
            throw new DomainException("The deadline cannot be before the start date.");
        StartDate = startDate;
        Deadline = deadline;
    }

    public void SetProgress(ProjectStatus status, int progress)
    {
        if (progress is < 0 or > 100)
            throw new DomainException("Progress must be between 0 and 100.");
        Status = status;
        Progress = status == ProjectStatus.Completed ? 100 : progress;
    }
}
