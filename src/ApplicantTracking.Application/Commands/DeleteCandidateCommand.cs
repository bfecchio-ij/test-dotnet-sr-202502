using ApplicantTracking.Domain.Entities;
using MediatR;

namespace ApplicantTracking.Application.Commands
{
    public class DeleteCandidateCommand : IRequest<bool>
    {
        public int IdCandidate { get; set; }

        public DeleteCandidateCommand(int idCandidate)
        {
            IdCandidate = idCandidate;
        }
    }
}
