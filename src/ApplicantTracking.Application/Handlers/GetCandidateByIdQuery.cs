using MediatR;
using ApplicantTracking.Domain.Entities;

namespace ApplicantTracking.Application.Handlers
{
    // Esta classe define o "pedido": envia um int e espera um Candidate
    public class GetCandidateByIdQuery : IRequest<Candidate>
    {
        public int Id { get; set; }
    }
}
