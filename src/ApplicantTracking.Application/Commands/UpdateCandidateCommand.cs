using ApplicantTracking.Domain.Entities;
using MediatR;

namespace ApplicantTracking.Application.Commands
{
    public class UpdateCandidateCommand : IRequest<Candidate>
    {
        public int IdCandidate { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
    }
}
