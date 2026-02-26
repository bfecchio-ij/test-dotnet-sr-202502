using MediatR;
using ApplicantTracking.Domain.Entities;
using System.Collections.Generic;

namespace ApplicantTracking.Application.Handlers
{
    public class GetAllTimelinesQuery : IRequest<IEnumerable<Timeline>>
    {
    }
}
