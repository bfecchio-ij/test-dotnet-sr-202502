using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Application.Commands;
using ApplicantTracking.Application.Handlers.Events;
using ApplicantTracking.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ApplicantTracking.Application.Handlers.Candidate
{

    public class UpdateCandidateCommandHandler : IRequestHandler<UpdateCandidateCommand, Domain.Entities.Candidate>
    {
        readonly IUnitOfWork _unitOfWork;
        readonly IMediator _mediator;
        readonly ILogger<UpdateCandidateCommandHandler> _logger;

        public UpdateCandidateCommandHandler(IUnitOfWork unitOfWork, IMediator mediator,
            ILogger<UpdateCandidateCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mediator = mediator;
            _logger = logger;
        }

        public async Task<Domain.Entities.Candidate> Handle(UpdateCandidateCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var candidate = await _unitOfWork.Candidates.GetByIdAsync(request.IdCandidate);
                if (candidate == null)
                {
                    _logger.LogWarning("Tentativa de atualizar candidato com ID {Id}, mas ele não foi encontrado.", request.IdCandidate);
                    throw new KeyNotFoundException("Candidato não encontrado.");
                }

                candidate.Name = request.Name;
                candidate.Surname = request.Surname;
                candidate.Email = request.Email;
                candidate.UpdatedAt = DateTime.Now;

                await _unitOfWork.Candidates.UpdateAsync(candidate);
                await _unitOfWork.CommitChangesAsync(cancellationToken);

                await _mediator.Publish(new CandidateUpdatedEvent(candidate.IdCandidate, candidate.Name, candidate.Surname, candidate.Email));

                return candidate;
            }
            catch (KeyNotFoundException keyNotFoundEx)
            {
                _logger.LogWarning(keyNotFoundEx, "Erro ao tentar deletar candidato com ID {Id}.", request.IdCandidate);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar candidato com ID {Id}.", request.IdCandidate);
                throw new ApplicationException("Ocorreu um erro ao atualizar o candidato.", ex);
            }
        }
    }
}
