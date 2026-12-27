using CRM.Application.Abstractions;
using CRM.Domain.Entities;
using CRM.Domain.Enums;

namespace CRM.Application.Activities;

public sealed record ActivityDto(
    Guid Id, Guid ClientId, string ClientName, ActivityType Type, string Description, string UserName, DateTime OccurredAt)
{
    public static ActivityDto From(ClientActivity a) =>
        new(a.Id, a.ClientId, a.Client?.CompanyName ?? "", a.Type, a.Description, a.User?.FullName ?? "", a.OccurredAt);
}


public sealed class ActivityRecorder(IActivityRepository activities, ICurrentUser currentUser, TimeProvider clock)
{
    public void Record(Guid clientId, ActivityType type, string description) => activities.Add(new ClientActivity
    {
        ClientId = clientId,
        UserId = currentUser.UserId,
        Type = type,
        Description = description.Length <= 500 ? description : description[..500],
        OccurredAt = clock.GetUtcNow().UtcDateTime
    });
}
