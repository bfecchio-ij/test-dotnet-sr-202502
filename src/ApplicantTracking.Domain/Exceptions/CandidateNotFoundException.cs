using System;

namespace ApplicantTracking.Domain.Exceptions;

public sealed class CandidateNotFoundException : Exception
{
    public int IdCandidate { get; }

    public CandidateNotFoundException(int idCandidate) : base($"Candidate with id '{idCandidate}' was not found.")
    {
        IdCandidate = idCandidate;
    }
}
