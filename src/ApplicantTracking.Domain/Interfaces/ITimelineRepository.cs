using System.Collections.Generic;
using System.Threading.Tasks;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Interfaces;

public interface ITimelineRepository
{
    IUnitOfWork UnitOfWork { get; }
    Task AddAsync(Timeline timeline);
    Task<IEnumerable<Timeline>> GetAllAsync();
}
