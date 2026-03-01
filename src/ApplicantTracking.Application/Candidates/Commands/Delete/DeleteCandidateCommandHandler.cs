using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Application.Timelines.Events;
using ApplicantTracking.Domain.Enumerators;
using ApplicantTracking.Domain.Exceptions;
using ApplicantTracking.Domain.Repositories;
using MediatR;

namespace ApplicantTracking.Application.Candidates.Commands.Delete;

public sealed class DeleteCandidateCommandHandler : IRequestHandler<DeleteCandidateCommand>
{
    private readonly ICandidateRepository _candidateRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMediator _mediator;
    private readonly ICandidateSerializer _candidateSerializer;

    public DeleteCandidateCommandHandler(
        ICandidateRepository candidateRepository,
        IUnitOfWork unitOfWork,
        IMediator mediator,
        ICandidateSerializer candidateSerializer)
    {
        _candidateRepository = candidateRepository;
        _unitOfWork = unitOfWork;
        _mediator = mediator;
        _candidateSerializer = candidateSerializer;
    }

    public async Task Handle(DeleteCandidateCommand request, CancellationToken cancellationToken)
    {
        var candidate = await _candidateRepository.GetByIdAsync(request.IdCandidate, cancellationToken);

        if (candidate is null)
            throw new CandidateNotFoundException(request.IdCandidate);

        var oldData = _candidateSerializer.SerializeCandidate(candidate);

        _candidateRepository.Remove(candidate);

        await _mediator.Publish(
            new CandidateChangedEvent(
                TimelineTypes.Delete,
                candidate.IdCandidate,
                oldData,
                null),
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

