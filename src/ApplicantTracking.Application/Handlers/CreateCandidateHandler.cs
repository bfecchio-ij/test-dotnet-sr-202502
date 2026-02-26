using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Application.Events;
using ApplicantTracking.Application.Handlers;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Interfaces;
using MediatR;

public class CreateCandidateHandler : IRequestHandler<CreateCandidateCommand, int>
{
    private readonly ICandidateRepository _repository;
    private readonly IMediator _mediator;

    public CreateCandidateHandler(ICandidateRepository repository, IMediator mediator)
    {
        _repository = repository;
        _mediator = mediator;
    }

    public async Task<int> Handle(CreateCandidateCommand request, CancellationToken ct)
    {
        
        var candidate = new Candidate(
            request.Name,
            request.Surname,
            request.Birthdate,
            request.Email
        );

       
        await _repository.AddAsync(candidate);

        
        await _repository.UnitOfWork.CommitAsync();

        
        var newData = JsonSerializer.Serialize(candidate);

        await _mediator.Publish(new CandidateActionOccurredEvent(
            candidate.IdCandidate,
            null,
            newData,
            1), ct); 

        return candidate.IdCandidate;
    }
}
