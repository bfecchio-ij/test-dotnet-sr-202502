using System;
using MediatR;

namespace ApplicantTracking.Domain.Events
{
    public class CandidateCreatedEvent : INotification
    {
        public int IdCandidate { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public CandidateCreatedEvent(int idCandidate, string name, string surname, string email)
        {
            IdCandidate = idCandidate;
            Name = name;
            Surname = surname;
            Email = email;
        }
    }
}
