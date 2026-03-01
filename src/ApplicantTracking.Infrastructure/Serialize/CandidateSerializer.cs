using System;
using System.Text.Json;
using ApplicantTracking.Application.Candidates.Dtos;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Repositories;
using AutoMapper;

namespace ApplicantTracking.Infrastructure.Serialize;

public sealed class CandidateSerializer : ICandidateSerializer
{
    private readonly IMapper _mapper;

    public CandidateSerializer(IMapper mapper)
    {
        _mapper = mapper;
    }

    public string SerializeCandidate(Candidate candidate)
    {
        var dto = _mapper.Map<CandidateDto>(candidate);
        return JsonSerializer.Serialize(dto);
    }
}
