using System.Collections.Generic;
using System.Threading.Tasks;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Interfaces;
using ApplicantTracking.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

public class CandidateRepository : ICandidateRepository
{
    private readonly AppDbContext _context;
    public IUnitOfWork UnitOfWork { get; }

    public CandidateRepository(AppDbContext context)
    {
        _context = context;
        UnitOfWork = new UnitOfWork(context);
    }

    public async Task<Candidate> GetByIdAsync(int id) =>
        await _context.Candidates.FindAsync(id);

    public async Task AddAsync(Candidate candidate) =>
        await _context.Candidates.AddAsync(candidate);

    public async Task UpdateAsync(Candidate candidate) =>
        await Task.Run(() => _context.Candidates.Update(candidate));

    public async Task DeleteAsync(Candidate candidate) =>
        await Task.Run(() => _context.Candidates.Remove(candidate));

    public async Task<IEnumerable<Candidate>> GetAllAsync() =>
        await _context.Candidates.ToListAsync();
}
