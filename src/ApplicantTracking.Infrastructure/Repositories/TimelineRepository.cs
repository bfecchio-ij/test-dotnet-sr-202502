using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Repositories;
using ApplicantTracking.Infrastructure.Persistence;

namespace ApplicantTracking.Infrastructure.Repositories;

public sealed class TimelineRepository : ITimelineRepository
{
    private readonly ApplicantTrackingDbContext _context;

    public TimelineRepository(ApplicantTrackingDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Timeline timeline, CancellationToken cancellationToken = default)
    {
        await _context.Timelines.AddAsync(timeline, cancellationToken);
    }
}

