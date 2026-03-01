using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Repositories;
using MediatR;

namespace ApplicantTracking.Application.Timelines.Events;

public sealed class CandidateChangedEventHandler
    : INotificationHandler<CandidateChangedEvent>
{
    private readonly ITimelineRepository _timelineRepository;

    public CandidateChangedEventHandler(ITimelineRepository timelineRepository)
    {
        _timelineRepository = timelineRepository;
    }

    public async Task Handle(CandidateChangedEvent notification, CancellationToken cancellationToken)
    {
        var timeline = new Timeline(
            notification.TimelineType,
            notification.IdCandidate,
            notification.OldData,
            notification.NewData);

        await _timelineRepository.AddAsync(timeline, cancellationToken);
    }
}

