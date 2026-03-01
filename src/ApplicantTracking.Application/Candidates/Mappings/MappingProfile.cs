using ApplicantTracking.Application.Candidates.Dtos;
using ApplicantTracking.Domain.Entities;
using AutoMapper;

namespace ApplicantTracking.Application.Candidates.Mappings;

public sealed class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Candidate, CandidateDto>();
        CreateMap<Candidate, Queries.ById.CandidateRequest>();
        CreateMap<Candidate, Queries.List.CandidateRequest>();
    }
}
