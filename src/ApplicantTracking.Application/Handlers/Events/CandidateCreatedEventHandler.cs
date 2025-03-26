using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Events;
using ApplicantTracking.Domain.Interfaces;
using MediatR;

namespace ApplicantTracking.Application.Handlers.Events
{
    public class CandidateCreatedEventHandler : INotificationHandler<CandidateCreatedEvent>
    {
        readonly ITimelineRepository _repository;

        public CandidateCreatedEventHandler(ITimelineRepository repository)
        {
            _repository = repository;
        }

        public async Task Handle(CandidateCreatedEvent notification, CancellationToken cancellationToken)
        {
            var timelineEvent = new Timeline(
                notification.IdCandidate,
                "Created",
                $"Candidate {notification.Name} {notification.Surname} foi criado"
                );
            await _repository.AddAsync(timelineEvent);
        }
    }
}
