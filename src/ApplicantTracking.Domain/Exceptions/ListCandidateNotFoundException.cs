using System;

namespace ApplicantTracking.Domain.Exceptions;

public sealed class ListCandidateNotFoundException : Exception
{
    public ListCandidateNotFoundException() : base($"Candidates was not found.")
    {
        
    }
}
