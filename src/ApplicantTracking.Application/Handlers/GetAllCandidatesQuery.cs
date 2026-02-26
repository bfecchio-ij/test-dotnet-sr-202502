using MediatR;
using ApplicantTracking.Domain.Entities;
using System.Collections.Generic;

namespace ApplicantTracking.Application.Handlers
{
    
    public class GetAllCandidatesQuery : IRequest<IEnumerable<Candidate>>
    {
    }
}
