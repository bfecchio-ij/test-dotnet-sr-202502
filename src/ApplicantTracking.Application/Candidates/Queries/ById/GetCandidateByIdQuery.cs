using System;
using MediatR;

namespace ApplicantTracking.Application.Candidates.Queries.ById;

public sealed record GetCandidateByIdQuery(int IdCandidate) : IRequest<CandidateRequest>;

public sealed record CandidateRequest(
    int IdCandidate,
    string Name,
    string Surname,
    DateTime Birthdate,
    string Email,
    DateTime CreatedAt,
    DateTime LastUpdatedAt);

