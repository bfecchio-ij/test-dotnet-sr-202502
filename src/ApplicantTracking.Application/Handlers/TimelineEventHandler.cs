using System;
using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Application.Events;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Interfaces;
using MediatR;

public class TimelineEventHandler : INotificationHandler<CandidateActionOccurredEvent>
{
    private readonly ITimelineRepository _timelineRepo;

    public TimelineEventHandler(ITimelineRepository timelineRepo)
    {
        _timelineRepo = timelineRepo;
    }

    public async Task Handle(CandidateActionOccurredEvent notification, CancellationToken ct)
    {
        var timeline = new Timeline
        {
            IdTimelineType = (byte)notification.TimelineType,
            IdAggregateRoot = notification.CandidateId,
            OldData = notification.OldData?.ToString(),
            NewData = notification.NewData?.ToString(),
            CreatedAt = DateTime.Now
        };

        await _timelineRepo.AddAsync(timeline);
        await _timelineRepo.UnitOfWork.CommitAsync();
    }
}
