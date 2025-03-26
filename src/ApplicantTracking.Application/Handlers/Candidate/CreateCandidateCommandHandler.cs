using System;
using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Application.Commands;
using ApplicantTracking.Domain.Events;
using ApplicantTracking.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ApplicantTracking.Application.Handlers.Candidate
{
    public class CreateCandidateCommandHandler : IRequestHandler<CreateCandidateCommand, Domain.Entities.Candidate>
    {
        readonly IUnitOfWork _unitOfWork;
        readonly IMediator _mediator;
        private readonly ILogger<CreateCandidateCommandHandler> _logger;

        public CreateCandidateCommandHandler(IUnitOfWork unitOfWork, IMediator mediator,
            ILogger<CreateCandidateCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mediator = mediator;
            _logger = logger;
        }
        public async Task<Domain.Entities.Candidate> Handle(CreateCandidateCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var candidate = new Domain.Entities.Candidate
                {
                    Name = request.Name,
                    Surname = request.Surname,
                    BirthDate = DateTime.Parse(request.BirthDate),
                    Email = request.Email,
                    CreatedAt = DateTime.Now
                };

                await _unitOfWork.Candidates.AddAsync(candidate);
                await _unitOfWork.CommitChangesAsync(cancellationToken);

                await _mediator.Publish(new CandidateCreatedEvent(candidate.IdCandidate, candidate.Name, candidate.Surname, candidate.Email));

                return candidate;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar candidato.");
                throw new ApplicationException("Ocorreu um erro ao criar o candidato.", ex);
            }
        }
    }
}
