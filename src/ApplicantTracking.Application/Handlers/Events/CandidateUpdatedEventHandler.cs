using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Interfaces;
using MediatR;

namespace ApplicantTracking.Application.Handlers.Events
{
    public class CandidateUpdatedEventHandler : INotificationHandler<CandidateUpdatedEvent>
    {
        private readonly ITimelineRepository _repository;

        public CandidateUpdatedEventHandler(ITimelineRepository repository)
        {
            _repository = repository;
        }

        public async Task Handle(CandidateUpdatedEvent notification, CancellationToken cancellationToken)
        {
            var timelineEvent = new Timeline(
                notification.IdCandidate,
                "Updated",
                $"Candidato {notification.Name} foi atualizado");

            await _repository.AddAsync(timelineEvent);
        }
    }
}
