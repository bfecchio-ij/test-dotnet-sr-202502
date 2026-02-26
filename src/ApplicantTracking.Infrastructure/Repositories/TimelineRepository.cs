using System.Collections.Generic;
using System.Threading.Tasks;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Interfaces;
using ApplicantTracking.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

public class TimelineRepository : ITimelineRepository
{
    private readonly AppDbContext _context;
    public IUnitOfWork UnitOfWork { get; }

    public TimelineRepository(AppDbContext context)
    {
        _context = context;
        UnitOfWork = new UnitOfWork(context);
    }
    public async Task<IEnumerable<Timeline>> GetAllAsync()
    {
        
        return await _context.Timelines.ToListAsync();
    }

    public async Task AddAsync(Timeline timeline) =>
        await _context.Timelines.AddAsync(timeline);
}
