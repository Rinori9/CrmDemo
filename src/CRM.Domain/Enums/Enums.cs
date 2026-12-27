namespace CRM.Domain.Enums;

public enum ClientStatus { Lead, Active, Inactive }
public enum ProjectStatus { Planning, InProgress, OnHold, Completed, Cancelled }
public enum TaskPriority { Low, Medium, High, Critical }
public enum TaskItemStatus { Todo, InProgress, Review, Done }
public enum MeetingStatus { Scheduled, Completed, Cancelled }

public enum ActivityType
{
    ClientCreated, ClientUpdated, ProjectCreated, ProjectUpdated,
    TaskCreated, TaskCompleted, MeetingScheduled, MeetingUpdated
}
