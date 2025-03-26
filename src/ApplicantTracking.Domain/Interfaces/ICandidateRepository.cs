using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using ApplicantTracking.Domain.Entities;

namespace ApplicantTracking.Domain.Interfaces
{
    public interface ICandidateRepository
    {
        Task AddAsync(Candidate candidate);
        Task<Candidate> GetByIdAsync(int candidateId);
        Task<IEnumerable<Candidate>> GetAsync();
        Task UpdateAsync(Candidate candidate);
        Task DeleteAsync(int idCandidate);
    }
}
