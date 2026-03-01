using System;
using ApplicantTracking.Application.Candidates.Dtos;
using MediatR;

namespace ApplicantTracking.Application.Candidates.Commands.Create;

public sealed record CreateCandidateCommand(
    string Name,
    string Surname,
    DateTime Birthdate,
    string Email) : IRequest<CandidateDto>;

