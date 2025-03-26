using System;
using ApplicantTracking.Domain.Entities;
using MediatR;

namespace ApplicantTracking.Application.Commands
{
    public class CreateCandidateCommand : IRequest<Candidate>
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string BirthDate { get; set; }
        public string Email { get; set; }
        public string CreatedAt { get; set; }
    }
}
