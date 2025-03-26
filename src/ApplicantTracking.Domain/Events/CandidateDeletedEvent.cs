using System;
using MediatR;

namespace ApplicantTracking.Application.Handlers.Events
{
    public class CandidateDeletedEvent : INotification
    {
        public int IdCandidate { get; set; }
        public DateTime DeletedAt { get; set; }

        public CandidateDeletedEvent(int idCandidate)
        {
            IdCandidate = idCandidate;
            DeletedAt = DateTime.UtcNow;
        }
    }
}
