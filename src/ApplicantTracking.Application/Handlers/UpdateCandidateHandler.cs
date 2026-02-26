using MediatR;
using System.Text.Json;
using ApplicantTracking.Domain.Interfaces;
using ApplicantTracking.Application.Events;
using ApplicantTracking.Application.Handlers;
using System.Threading;
using System.Threading.Tasks;

public class UpdateCandidateHandler : IRequestHandler<UpdateCandidateCommand, bool>
{
    private readonly ICandidateRepository _repository;
    private readonly IMediator _mediator;

    public UpdateCandidateHandler(ICandidateRepository repository, IMediator mediator)
    {
        _repository = repository;
        _mediator = mediator;
    }

    public async Task<bool> Handle(UpdateCandidateCommand request, CancellationToken ct)
    {
        var candidate = await _repository.GetByIdAsync(request.IdCandidate);
        if (candidate == null) return false;

        
        var oldData = JsonSerializer.Serialize(candidate);

        // 2. Atualiza os dados
        candidate.UpdateInfo(request.Name, request.Surname, request.Email);

        await _repository.UpdateAsync(candidate);
        await _repository.UnitOfWork.CommitAsync();

        
        var newData = JsonSerializer.Serialize(candidate);
        await _mediator.Publish(new CandidateActionOccurredEvent(
            candidate.IdCandidate, oldData, newData, 2), ct); // 2 = Update

        return true;
    }
}
