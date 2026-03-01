using System;

namespace ApplicantTracking.Application.Candidates.Dtos;

public sealed class CandidateDto
{
    public int IdCandidate { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Surname { get; init; } = string.Empty;
    public DateTime Birthdate { get; init; }
    public string Email { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public DateTime? LastUpdatedAt { get; init; }
}

