using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Application.Queries;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Interfaces;
using MediatR;

namespace ApplicantTracking.Application.Handlers
{
    public class GetCandidateByIdHandler : IRequestHandler<GetCandidateByIdQuery, Candidate>
    {
        readonly IUnitOfWork _unitOfWork;

        public GetCandidateByIdHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Candidate> Handle(GetCandidateByIdQuery request, CancellationToken cancellationToken)
        {
            var candidate = await _unitOfWork.Candidates.GetByIdAsync(request.IdCandidate);
            return candidate;
        }
    }
}
