using System;

namespace ApplicantTracking.Domain.Exceptions;

public sealed class CandidateAlreadyExistsException : Exception
{
    public string Email { get; }

    public CandidateAlreadyExistsException(string email) : base($"Candidate with email '{email}' already exists.")
    {
        Email = email;
    }
}
