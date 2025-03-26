using System.Threading.Tasks;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Interfaces;
using ApplicantTracking.Infrastructure.Data;

namespace ApplicantTracking.Infrastructure.Repositories
{
    public class TimelineRepository : ITimelineRepository
    {
        readonly AppDbContext _context;

        public TimelineRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Timeline timeline)
        {
            await _context.Timelines.AddAsync(timeline);
            await _context.SaveChangesAsync();
        }
    }
}
