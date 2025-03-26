using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Application.Commands;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Interfaces;
using MediatR;

namespace ApplicantTracking.Application.Handlers
{
    public class UpdateCandidateCommandHandler : IRequestHandler<UpdateCandidateCommand, Candidate>
    {
        readonly IUnitOfWork _unitOfWork;

        public UpdateCandidateCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Candidate> Handle(UpdateCandidateCommand request, CancellationToken cancellationToken)
        {
            var candidate = await _unitOfWork.Candidates.GetByIdAsync(request.IdCandidate);
            if(candidate == null)
                throw new KeyNotFoundException("Candidate not found");

            candidate.Name = request.Name;
            candidate.Surname = request.Surname;
            candidate.Email = request.Email;
            candidate.UpdatedAt = DateTime.Now;

            await _unitOfWork.Candidates.UpdateAsync(candidate);
            await _unitOfWork.CommitChangesAsync(cancellationToken);

            return candidate;
        }
    }
}
