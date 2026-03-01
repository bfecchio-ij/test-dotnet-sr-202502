using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Repositories;
using ApplicantTracking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ApplicantTracking.Infrastructure.Repositories;

public sealed class CandidateRepository : ICandidateRepository
{
    private readonly ApplicantTrackingDbContext _context;

    public CandidateRepository(ApplicantTrackingDbContext context)
    {
        _context = context;
    }

    #region GET
    public async Task<IReadOnlyList<Candidate>> ListAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Candidates
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ThenBy(c => c.Surname)
            .ToListAsync(cancellationToken);
    }

    public async Task<Candidate> GetByIdAsync(int idCandidate, CancellationToken cancellationToken = default)
    {
        return await _context.Candidates.FirstOrDefaultAsync(c => c.IdCandidate == idCandidate, cancellationToken);
    }

    public async Task<bool> EmailExistsAsync(string emailCandidate, int? idCandidate, CancellationToken cancellationToken = default)
    {
        return await _context.Candidates.AnyAsync(c =>
            c.Email == emailCandidate &&
            (!idCandidate.HasValue || c.IdCandidate != idCandidate.Value),
            cancellationToken);
    }
    #endregion GET

    #region CREATE
    public async Task CreateAsync(Candidate candidate, CancellationToken cancellationToken = default)
    {
        await _context.Candidates.AddAsync(candidate, cancellationToken);
    }
    #endregion CREATE

    #region UPDATE
    public void Update(Candidate candidate)
    {
        _context.Candidates.Update(candidate);
    }
    #endregion UPDATE

    #region DELETE
    public void Remove(Candidate candidate)
    {
        _context.Candidates.Remove(candidate);
    }    
    #endregion DELETE
}

