using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Domain.Exceptions;
using ApplicantTracking.Domain.Repositories;
using AutoMapper;
using MediatR;

namespace ApplicantTracking.Application.Candidates.Queries.ById;

public sealed class GetCandidateByIdQueryHandler : IRequestHandler<GetCandidateByIdQuery, CandidateRequest>
{
    private readonly ICandidateRepository _candidateRepository;
    private readonly IMapper _mapper;

    public GetCandidateByIdQueryHandler(ICandidateRepository candidateRepository, IMapper mapper)
    {
        _candidateRepository = candidateRepository;
        _mapper = mapper;
    }

    public async Task<CandidateRequest> Handle(GetCandidateByIdQuery request, CancellationToken cancellationToken)
    {
        var candidate = await _candidateRepository.GetByIdAsync(request.IdCandidate, cancellationToken);
        if (candidate is null)
            throw new CandidateNotFoundException(request.IdCandidate);

        return candidate is null ? null : _mapper.Map<CandidateRequest>(candidate);
    }
}

