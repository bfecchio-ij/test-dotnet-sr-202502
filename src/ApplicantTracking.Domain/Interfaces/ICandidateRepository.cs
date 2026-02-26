using System.Collections.Generic;
using System.Threading.Tasks;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Interfaces;

public interface ICandidateRepository
{
    IUnitOfWork UnitOfWork { get; }
    Task<Candidate> GetByIdAsync(int id);
    Task AddAsync(Candidate candidate);
    Task UpdateAsync(Candidate candidate);
    Task DeleteAsync(Candidate candidate);
    Task<IEnumerable<Candidate>> GetAllAsync();
}
