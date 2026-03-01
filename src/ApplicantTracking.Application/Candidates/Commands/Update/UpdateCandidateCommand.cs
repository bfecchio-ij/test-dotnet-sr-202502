using System;
using MediatR;

namespace ApplicantTracking.Application.Candidates.Commands.Update;

public sealed record UpdateCandidateRequest(
    string Name,
    string Surname,
    DateTime Birthdate,
    string Email);

public sealed record UpdateCandidateCommand(
    int IdCandidate,
    UpdateCandidateRequest Candidate) : IRequest<bool>;

