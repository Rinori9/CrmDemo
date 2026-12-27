using System.Text.RegularExpressions;
using CRM.Application.Abstractions;
using CRM.Application.Users;
using CRM.Domain.Entities;
using CRM.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CRM.Infrastructure.Persistence;


public static class DbSeeder
{
    public static async Task SeedAsync(CrmDbContext db, IPasswordHasher hasher, string? password, TimeProvider clock)
    {
        if (await db.Users.AnyAsync()) return;
        if (password is null || !Regex.IsMatch(password, PasswordPolicy.Pattern))
            throw new InvalidOperationException($"Set Seed:DemoPassword in user secrets. {PasswordPolicy.Message}");

        var now = clock.GetUtcNow().UtcDateTime;
        var today = DateOnly.FromDateTime(now);
        var roles = await db.Roles.ToDictionaryAsync(r => r.Name);

        var northwind = new Client
        {
            CompanyName = "Northwind Logistics", ContactPerson = "Laura Becker", Email = "laura.becker@northwind.example",
            Phone = "+49 30 1234567", Address = "Hafenstrasse 12, 20457 Hamburg", BusinessCategory = "Logistics",
            Status = ClientStatus.Active, Notes = "Prefers weekly status calls. Renewal discussion due in Q2."
        };
        var medicore = new Client
        {
            CompanyName = "MediCore Health", ContactPerson = "Jonas Weber", Email = "jonas.weber@medicore.example",
            Phone = "+49 89 7654321", Address = "Leopoldstrasse 40, 80802 Munich", BusinessCategory = "Healthcare",
            Status = ClientStatus.Active, Notes = "Data protection review required before each release."
        };
        db.Clients.AddRange(northwind, medicore);

        User NewUser(string name, string email, string role, Client? client = null)
        {
            var user = new User { FullName = name, Email = email, PasswordHash = hasher.Hash(password) };
            user.AssignRole(roles[role], client?.Id);
            db.Users.Add(user);
            return user;
        }

        var admin = NewUser("Alex Admin", "admin@crm.demo", RoleNames.SuperAdmin);
        var manager = NewUser("Maria Manager", "manager@crm.demo", RoleNames.Manager);
        NewUser("Laura Becker", "client1@crm.demo", RoleNames.Client, northwind);
        NewUser("Jonas Weber", "client2@crm.demo", RoleNames.Client, medicore);

        Project NewProject(Client client, string name, string description, int startOffset, int endOffset,
            ProjectStatus status, int progress)
        {
            var project = new Project { ClientId = client.Id, ManagerId = manager.Id, Name = name, Description = description };
            project.SetSchedule(today.AddDays(startOffset), today.AddDays(endOffset));
            project.SetProgress(status, progress);
            db.Projects.Add(project);
            return project;
        }

        var tracking = NewProject(northwind, "Shipment Tracking Portal",
            "Customer-facing portal with live shipment status.", -60, 30, ProjectStatus.InProgress, 65);
        var warehouse = NewProject(northwind, "Warehouse Mobile App",
            "Barcode scanning app for warehouse staff.", -10, 90, ProjectStatus.Planning, 10);
        var booking = NewProject(medicore, "Patient Booking System",
            "Online appointment booking with reminders.", -45, 45, ProjectStatus.InProgress, 50);
        var audit = NewProject(medicore, "Security Audit",
            "Review of access control and data handling.", -90, -20, ProjectStatus.Completed, 100);

        void NewTask(Project project, string title, User assignee, TaskPriority priority, TaskItemStatus status, int due)
        {
            var task = new TaskItem
            {
                Title = title, ClientId = project.ClientId, ProjectId = project.Id, AssigneeId = assignee.Id,
                Priority = priority, DueDate = today.AddDays(due)
            };
            task.ChangeStatus(status, now.AddDays(-2));
            db.Tasks.Add(task);
        }

        NewTask(tracking, "Design tracking timeline UI", manager, TaskPriority.Medium, TaskItemStatus.Done, -14);
        NewTask(tracking, "Integrate carrier status API", admin, TaskPriority.High, TaskItemStatus.InProgress, 5);
        NewTask(tracking, "Write acceptance tests", manager, TaskPriority.Medium, TaskItemStatus.Todo, 14);
        NewTask(warehouse, "Collect scanner requirements", manager, TaskPriority.High, TaskItemStatus.Review, -1);
        NewTask(booking, "Build reminder service", admin, TaskPriority.Critical, TaskItemStatus.InProgress, 3);
        NewTask(booking, "Prepare privacy impact notes", manager, TaskPriority.High, TaskItemStatus.Todo, 10);
        NewTask(audit, "Deliver audit report", admin, TaskPriority.Medium, TaskItemStatus.Done, -22);

        void NewMeeting(Project project, string title, int dayOffset, int hour, MeetingStatus status) =>
            db.Meetings.Add(new Meeting
            {
                ClientId = project.ClientId, ProjectId = project.Id, Title = title, Status = status,
                StartsAt = now.Date.AddDays(dayOffset).AddHours(hour), DurationMinutes = 60
            });

        NewMeeting(tracking, "Sprint review", 2, 9, MeetingStatus.Scheduled);
        NewMeeting(booking, "Reminder workflow demo", 4, 13, MeetingStatus.Scheduled);
        NewMeeting(warehouse, "Kick-off workshop", 7, 10, MeetingStatus.Scheduled);
        NewMeeting(audit, "Audit findings walkthrough", -18, 14, MeetingStatus.Completed);

        void Log(Client client, ActivityType type, string text, int daysAgo) =>
            db.ClientActivities.Add(new ClientActivity
            {
                ClientId = client.Id, UserId = manager.Id, Type = type, Description = text,
                OccurredAt = now.AddDays(-daysAgo)
            });

        Log(northwind, ActivityType.ClientCreated, "Client \"Northwind Logistics\" was created", 62);
        Log(medicore, ActivityType.ClientCreated, "Client \"MediCore Health\" was created", 95);
        Log(northwind, ActivityType.ProjectCreated, "Project \"Shipment Tracking Portal\" was created", 60);
        Log(medicore, ActivityType.ProjectCreated, "Project \"Patient Booking System\" was created", 45);
        Log(medicore, ActivityType.TaskCompleted, "Task \"Deliver audit report\" was completed", 22);
        Log(northwind, ActivityType.MeetingScheduled, "Meeting \"Sprint review\" was scheduled", 1);

        await db.SaveChangesAsync();
    }
}
