using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Domain.Exceptions;
using ApplicantTracking.Domain.Repositories;
using AutoMapper;
using MediatR;

namespace ApplicantTracking.Application.Candidates.Queries.List;

public sealed class GetCandidateListQueryHandler : IRequestHandler<GetCandidateListQuery, IReadOnlyList<CandidateRequest>>
{
    private readonly ICandidateRepository _candidateRepository;
    private readonly IMapper _mapper;

    public GetCandidateListQueryHandler(ICandidateRepository candidateRepository, IMapper mapper)
    {
        _candidateRepository = candidateRepository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<CandidateRequest>> Handle(GetCandidateListQuery request, CancellationToken cancellationToken)
    {
        var candidates = await _candidateRepository.ListAsync(cancellationToken);
        if (candidates.Count <= 0)
            throw new ListCandidateNotFoundException();

        return _mapper.Map<IReadOnlyList<CandidateRequest>>(candidates);
    }
}

