using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicantTracking.Domain.Entities
{
    public class Candidate
    {
        public int IdCandidate { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public DateTime Birthdate { get; set; }
        public string Email { get; set; }
        public DateTime CreatedAt { get; set; }

        public Candidate(string name, string surname, DateTime birthdate, string email)
        {
            Name = name;
            Surname = surname;
            Birthdate = birthdate;
            Email = email;
            CreatedAt = DateTime.Now;
        }
        public void UpdateInfo(string name, string surname, string email)
        {
            Name = name;
            Surname = surname;
            Email = email;
            
        }

        protected Candidate() { }
    }

}
