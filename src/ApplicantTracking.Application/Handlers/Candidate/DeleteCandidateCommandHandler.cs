using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Application.Commands;
using ApplicantTracking.Domain.Interfaces;
using MediatR;

namespace ApplicantTracking.Application.Handlers
{
    public class DeleteCandidateCommandHandler : IRequestHandler<DeleteCandidateCommand, bool>
    {
        readonly IUnitOfWork _unitOfWork;

        public DeleteCandidateCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteCandidateCommand request, CancellationToken cancellationToken)
        {
            var candidate = await _unitOfWork.Candidates.GetByIdAsync(request.IdCandidate);

            if (candidate == null)
                throw new KeyNotFoundException("Candidate not found");

            await _unitOfWork.Candidates.DeleteAsync(candidate.IdCandidate);
            await _unitOfWork.CommitChangesAsync(cancellationToken);

            return true;
        }
    }
}
