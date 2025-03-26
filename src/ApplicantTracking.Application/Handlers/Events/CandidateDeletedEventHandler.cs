using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Interfaces;
using MediatR;

namespace ApplicantTracking.Application.Handlers.Events
{
    public class CandidateDeletedEventHandler : INotificationHandler<CandidateDeletedEvent>
    {
        readonly ITimelineRepository _repository;

        public CandidateDeletedEventHandler(ITimelineRepository repository)
        {
            _repository = repository;
        }

        public async Task Handle(CandidateDeletedEvent notification, CancellationToken cancellationToken)
        {
            var timelineEvent = new Timeline(
                notification.IdCandidate,
                "Deleted",
                $"Candidato {notification.IdCandidate} removido");

            await _repository.AddAsync(timelineEvent);
        }
    }
}
