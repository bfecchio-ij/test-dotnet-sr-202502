using System;

namespace ApplicantTracking.Domain.Entities
{
    public sealed class Candidate
    {
        public int IdCandidate { get; private set; }
        public string Name { get; private set; }
        public string Surname { get; private set; }
        public DateTime Birthdate { get; private set; }
        public string Email { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? LastUpdatedAt { get; private set; }

        private Candidate()
        {
        }

        public Candidate(string name, string surname, DateTime birthdate, string email)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Surname = surname ?? throw new ArgumentNullException(nameof(surname));
            Birthdate = birthdate;
            Email = email ?? throw new ArgumentNullException(nameof(email));
            CreatedAt = DateTime.UtcNow;
        }

        public void Update(string name, string surname, DateTime birthdate, string email)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Surname = surname ?? throw new ArgumentNullException(nameof(surname));
            Birthdate = birthdate;
            Email = email ?? throw new ArgumentNullException(nameof(email));
            LastUpdatedAt = DateTime.UtcNow;
        }
    }
}

