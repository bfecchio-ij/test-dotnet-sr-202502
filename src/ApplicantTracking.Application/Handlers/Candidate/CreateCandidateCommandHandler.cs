using System;
using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Application.Commands;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Interfaces;
using MediatR;

namespace ApplicantTracking.Application.Handlers
{
    public class CreateCandidateCommandHandler : IRequestHandler<CreateCandidateCommand, Candidate>
    {
        readonly IUnitOfWork _unitOfWork;

        public CreateCandidateCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Candidate> Handle(CreateCandidateCommand request, CancellationToken cancellationToken)
        {
            var candidate = new Candidate
            {
                Name = request.Name,
                Surname = request.Surname,
                BirthDate = DateTime.Parse(request.BirthDate),
                Email = request.Email,
                CreatedAt = DateTime.Now
            };

            await _unitOfWork.Candidates.AddAsync(candidate);
            await _unitOfWork.CommitChangesAsync(cancellationToken);

            return candidate;
        }
    }
}
