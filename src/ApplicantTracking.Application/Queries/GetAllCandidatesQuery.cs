using System.Collections.Generic;
using ApplicantTracking.Domain.Entities;
using MediatR;

namespace ApplicantTracking.Application.Queries
{
    public class GetAllCandidatesQuery : IRequest<IEnumerable<Candidate>>
    {

    }
}
