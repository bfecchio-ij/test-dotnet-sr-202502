using System;
using System.Collections.Generic;
using MediatR;

namespace ApplicantTracking.Application.Candidates.Queries.List;

public sealed record GetCandidateListQuery() : IRequest<IReadOnlyList<CandidateRequest>>;

public sealed record CandidateRequest(
    int IdCandidate,
    string Name,
    string Surname,
    DateTime Birthdate,
    string Email,
    DateTime CreatedAt,
    DateTime LastUpdatedAt);

