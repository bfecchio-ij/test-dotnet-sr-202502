using MediatR;

namespace ApplicantTracking.Application.Handlers
{
    public class UpdateCandidateCommand : IRequest<bool>
    {
        public int IdCandidate { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
    }
}
