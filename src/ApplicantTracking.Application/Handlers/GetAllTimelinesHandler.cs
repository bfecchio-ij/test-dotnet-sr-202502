using MediatR;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Interfaces;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace ApplicantTracking.Application.Handlers
{
    public class GetAllTimelinesHandler : IRequestHandler<GetAllTimelinesQuery, IEnumerable<Timeline>>
    {
        private readonly ITimelineRepository _repository;

        public GetAllTimelinesHandler(ITimelineRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Timeline>> Handle(GetAllTimelinesQuery request, CancellationToken ct)
        {
            // O repositório precisa implementar um método para listar tudo
            return await _repository.GetAllAsync();
        }
    }
}
