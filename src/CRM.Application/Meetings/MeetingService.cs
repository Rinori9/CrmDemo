using CRM.Application.Abstractions;
using CRM.Application.Activities;
using CRM.Application.Common;
using CRM.Domain.Entities;
using CRM.Domain.Enums;

namespace CRM.Application.Meetings;

public sealed class MeetingService(
    IMeetingRepository meetings, IProjectRepository projects, IClientRepository clients, ActivityRecorder recorder,
    ICurrentUser currentUser, IUnitOfWork unitOfWork, TimeProvider clock)
{
    public async Task<PagedResult<MeetingDto>> SearchAsync(MeetingQuery query, CancellationToken ct) =>
        (await meetings.SearchAsync(query, currentUser.ClientScope(), clock.GetUtcNow().UtcDateTime, ct))
        .Map(MeetingDto.From);

    public async Task<MeetingDto> CreateAsync(MeetingRequest request, CancellationToken ct)
    {
        currentUser.EnsureStaff();
        if (request.Status == MeetingStatus.Scheduled && request.StartsAt!.Value < clock.GetUtcNow())
            throw new ValidationException("A scheduled meeting must be in the future.");

        var meeting = new Meeting();
        await ApplyAsync(meeting, request, ct);
        meetings.Add(meeting);
        recorder.Record(meeting.ClientId, ActivityType.MeetingScheduled, $"Meeting \"{meeting.Title}\" was scheduled");
        await unitOfWork.SaveChangesAsync(ct);
        return MeetingDto.From(await FindAsync(meeting.Id, ct));
    }

    public async Task<MeetingDto> UpdateAsync(Guid id, MeetingRequest request, CancellationToken ct)
    {
        currentUser.EnsureStaff();
        var meeting = await FindAsync(id, ct);
        var oldStatus = meeting.Status;
        await ApplyAsync(meeting, request, ct);
        if (oldStatus != meeting.Status)
            recorder.Record(meeting.ClientId, ActivityType.MeetingUpdated,
                $"Meeting \"{meeting.Title}\" marked as {meeting.Status}");
        await unitOfWork.SaveChangesAsync(ct);
        return MeetingDto.From(await FindAsync(id, ct));
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        currentUser.EnsureStaff();
        meetings.Remove(await FindAsync(id, ct));
        await unitOfWork.SaveChangesAsync(ct);
    }

    private async Task ApplyAsync(Meeting meeting, MeetingRequest request, CancellationToken ct)
    {
        var clientId = request.ClientId!.Value;
        if (await clients.GetAsync(clientId, ct) is null)
            throw new ValidationException("The selected client does not exist.");
        if (request.ProjectId is { } projectId && (await projects.GetAsync(projectId, ct))?.ClientId != clientId)
            throw new ValidationException("The project does not belong to the selected client.");

        meeting.ClientId = clientId;
        meeting.ProjectId = request.ProjectId;
        meeting.Title = request.Title.Trim();
        meeting.Description = request.Description.TrimToNull();
        meeting.StartsAt = request.StartsAt!.Value.UtcDateTime;
        meeting.DurationMinutes = request.DurationMinutes;
        meeting.Status = request.Status;
    }

    private async Task<Meeting> FindAsync(Guid id, CancellationToken ct) =>
        await meetings.GetAsync(id, ct) ?? throw new NotFoundException("Meeting");
}
