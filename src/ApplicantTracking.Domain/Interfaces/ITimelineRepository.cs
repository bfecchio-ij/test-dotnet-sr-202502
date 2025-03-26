using System.Threading.Tasks;
using ApplicantTracking.Domain.Entities;

namespace ApplicantTracking.Domain.Interfaces
{
    public interface ITimelineRepository
    {
        Task AddAsync(Timeline timeline);
    }
}
