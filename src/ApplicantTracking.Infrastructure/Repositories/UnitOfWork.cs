using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Domain.Interfaces;
using ApplicantTracking.Infrastructure.Data;

namespace ApplicantTracking.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        readonly AppDbContext _context;
        public ICandidateRepository Candidates { get; }

        public UnitOfWork(AppDbContext context, ICandidateRepository candidates)
        {
            _context = context;
            Candidates = candidates;
        }

        public Task<int> CommitChangesAsync(CancellationToken cancellationToken = default) => _context.SaveChangesAsync(cancellationToken);
        public void Dispose() => _context.Dispose();
    }
}
