using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Application.Queries;
using ApplicantTracking.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ApplicantTracking.Application.Handlers.Candidate
{
    public class GetCandidateByIdHandler : IRequestHandler<GetCandidateByIdQuery, Domain.Entities.Candidate>
    {
        readonly IUnitOfWork _unitOfWork;
        readonly ILogger<GetCandidateByIdHandler> _logger;

        public GetCandidateByIdHandler(IUnitOfWork unitOfWork, ILogger<GetCandidateByIdHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<Domain.Entities.Candidate> Handle(GetCandidateByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var candidate = await _unitOfWork.Candidates.GetByIdAsync(request.IdCandidate);
                if (candidate == null)
                {
                    _logger.LogWarning("Candidato com ID {Id} não encontrado.", request.IdCandidate);
                    throw new KeyNotFoundException("Candidato não encontrado.");
                }

                return candidate;
            }
            catch (KeyNotFoundException keyNotFoundEx)
            {
                _logger.LogWarning(keyNotFoundEx, "Erro ao tentar deletar candidato com ID {Id}.", request.IdCandidate);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar candidato com ID {Id}.", request.IdCandidate);
                throw new ApplicationException("Ocorreu um erro ao buscar o candidato.", ex);
            }
        }
    }
}
