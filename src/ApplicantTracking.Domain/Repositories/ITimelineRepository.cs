using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Domain.Entities;

namespace ApplicantTracking.Domain.Repositories
{
    public interface ITimelineRepository
    {
        Task AddAsync(Timeline timeline, CancellationToken cancellationToken = default);
    }
}

