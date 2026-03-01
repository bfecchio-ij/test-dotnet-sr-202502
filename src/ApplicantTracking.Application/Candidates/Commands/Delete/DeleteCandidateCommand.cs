using MediatR;

namespace ApplicantTracking.Application.Candidates.Commands.Delete;

public sealed record DeleteCandidateCommand(int IdCandidate) : IRequest;

