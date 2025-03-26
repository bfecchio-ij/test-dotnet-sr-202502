using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Application.Commands;
using ApplicantTracking.Application.Handlers.Events;
using ApplicantTracking.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ApplicantTracking.Application.Handlers
{
    public class DeleteCandidateCommandHandler : IRequestHandler<DeleteCandidateCommand, bool>
    {
        readonly IUnitOfWork _unitOfWork;
        readonly IMediator _mediator;
        readonly ILogger<DeleteCandidateCommandHandler> _logger;

        public DeleteCandidateCommandHandler(IUnitOfWork unitOfWork, IMediator mediator,
            ILogger<DeleteCandidateCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mediator = mediator;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteCandidateCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var candidate = await _unitOfWork.Candidates.GetByIdAsync(request.IdCandidate);

                if (candidate == null)
                {
                    _logger.LogWarning("Tentativa de deletar candidato com ID {Id}, mas ele não foi encontrado.", request.IdCandidate);
                    throw new KeyNotFoundException("Candidato não encontrado.");
                }

                await _unitOfWork.Candidates.DeleteAsync(candidate.IdCandidate);
                await _unitOfWork.CommitChangesAsync(cancellationToken);

                await _mediator.Publish(new CandidateDeletedEvent(candidate.IdCandidate));

                return true;
            }
            catch (KeyNotFoundException keyNotFoundEx)
            {
                _logger.LogWarning(keyNotFoundEx, "Erro ao tentar deletar candidato com ID {Id}.", request.IdCandidate);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao deletar candidato com ID {Id}.", request.IdCandidate);
                throw new ApplicationException("Ocorreu um erro ao deletar o candidato.", ex);
            }
        }
    }
}
