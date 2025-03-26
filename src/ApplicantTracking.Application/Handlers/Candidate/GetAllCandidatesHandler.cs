using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Application.Queries;
using ApplicantTracking.Domain.Interfaces;
using MediatR;
using ApplicantTracking.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace ApplicantTracking.Application.Handlers.Candidate
{
    public class GetAllCandidatesHandler : IRequestHandler<GetAllCandidatesQuery, IEnumerable<Domain.Entities.Candidate>>
    {
        readonly IUnitOfWork _unitOfWork;
        readonly ILogger<GetAllCandidatesHandler> _logger;

        public GetAllCandidatesHandler(IUnitOfWork unitOfWork, ILogger<GetAllCandidatesHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<IEnumerable<Domain.Entities.Candidate>> Handle(GetAllCandidatesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                return await _unitOfWork.Candidates.GetAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter lista de candidatos.");
                throw new ApplicationException("Ocorreu um erro ao buscar os candidatos.", ex);
            }
        }
    }
}
