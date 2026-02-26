using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Application.Events;
using ApplicantTracking.Application.Handlers;
using ApplicantTracking.Domain.Interfaces;
using MediatR;

public class DeleteCandidateHandler : IRequestHandler<DeleteCandidateCommand, bool>
{
    private readonly ICandidateRepository _repository;
    private readonly IMediator _mediator;

    public DeleteCandidateHandler(ICandidateRepository repository, IMediator mediator)
    {
        _repository = repository;
        _mediator = mediator;
    }

    public async Task<bool> Handle(DeleteCandidateCommand request, CancellationToken ct)
    {
        // 1. Buscar o candidato antes de excluir para capturar os dados
        var candidate = await _repository.GetByIdAsync(request.IdCandidate);
        if (candidate == null) return false;

        // 2. Snapshot dos dados para a auditoria (OldData)
        var oldData = JsonSerializer.Serialize(candidate);

        // 3. Remover o candidato
        await _repository.DeleteAsync(candidate);
        await _repository.UnitOfWork.CommitAsync();

        // 4. Disparar evento de Timeline
        // No delete: OldData tem o JSON, NewData é null, Tipo = 3
        await _mediator.Publish(new CandidateActionOccurredEvent(
            request.IdCandidate,
            oldData,
            null,
            3), ct);

        return true;
    }
}
