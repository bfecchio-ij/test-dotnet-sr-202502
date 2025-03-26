using System;
using System.Threading;
using System.Threading.Tasks;

namespace ApplicantTracking.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        ICandidateRepository Candidates { get; }
        Task<int> CommitChangesAsync(CancellationToken cancellationToken = default);
    }
}
