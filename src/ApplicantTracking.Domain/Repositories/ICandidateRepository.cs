using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Domain.Entities;

namespace ApplicantTracking.Domain.Repositories
{
    public interface ICandidateRepository
    {
        #region GET
        Task<IReadOnlyList<Candidate>> ListAsync(CancellationToken cancellationToken = default);

        Task<Candidate> GetByIdAsync(int idCandidate, CancellationToken cancellationToken = default);

        Task<bool> EmailExistsAsync(string email, int? idCandidate = null, CancellationToken cancellationToken = default);
        #endregion GET

        #region CREATE
        Task CreateAsync(Candidate candidate, CancellationToken cancellationToken = default);
        #endregion CREATE

        #region Update
        void Update(Candidate candidate);
        #endregion UPDATE

        #region DELETE
        void Remove(Candidate candidate);
        #endregion DELETE
    }
}

