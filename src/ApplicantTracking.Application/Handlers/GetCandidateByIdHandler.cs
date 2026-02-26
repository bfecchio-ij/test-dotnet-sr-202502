using MediatR;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace ApplicantTracking.Application.Handlers
{
    public class GetCandidateByIdHandler : IRequestHandler<GetCandidateByIdQuery, Candidate>
    {
        private readonly ICandidateRepository _repository;

        public GetCandidateByIdHandler(ICandidateRepository repository)
        {
            _repository = repository;
        }

        public async Task<Candidate> Handle(GetCandidateByIdQuery request, CancellationToken ct)
        {
            // O repositório deve buscar pela PK 'IdCandidate' conforme definido no banco
            return await _repository.GetByIdAsync(request.Id);
        }
    }
}
