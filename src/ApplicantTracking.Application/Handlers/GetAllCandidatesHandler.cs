using MediatR;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Interfaces;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace ApplicantTracking.Application.Handlers
{
    public class GetAllCandidatesHandler : IRequestHandler<GetAllCandidatesQuery, IEnumerable<Candidate>>
    {
        private readonly ICandidateRepository _repository;

        public GetAllCandidatesHandler(ICandidateRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Candidate>> Handle(GetAllCandidatesQuery request, CancellationToken ct)
        {
            // Certifique-se de que sua Interface ICandidateRepository tem o método GetAllAsync
            return await _repository.GetAllAsync();
        }
    }
}
