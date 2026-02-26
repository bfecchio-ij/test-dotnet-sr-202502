using MediatR;

namespace ApplicantTracking.Application.Handlers
{
    public class DeleteCandidateCommand : IRequest<bool>
    {
        public int IdCandidate { get; set; }
    }
}
