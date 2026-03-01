using System.Threading;
using System.Threading.Tasks;

namespace ApplicantTracking.Domain.Repositories
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}

