using ApplicantTracking.Domain.Entities;

namespace ApplicantTracking.Domain.Repositories;

public interface ICandidateSerializer
{
    string SerializeCandidate(Candidate candidate);
}
