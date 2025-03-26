using System;
using MediatR;

namespace ApplicantTracking.Application.Handlers.Events
{
    public class CandidateUpdatedEvent : INotification
    {
        public int IdCandidate { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public DateTime UpdatedAt { get; set; }

        public CandidateUpdatedEvent(int idCandidate, string name, string surname, string email)
        {
            IdCandidate = idCandidate;
            Name = name;
            Surname = surname;
            Email = email;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
