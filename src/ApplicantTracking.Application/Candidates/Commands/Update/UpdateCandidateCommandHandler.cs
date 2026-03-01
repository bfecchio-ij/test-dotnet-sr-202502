using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Application.Timelines.Events;
using ApplicantTracking.Domain.Enumerators;
using ApplicantTracking.Domain.Exceptions;
using ApplicantTracking.Domain.Repositories;
using MediatR;

namespace ApplicantTracking.Application.Candidates.Commands.Update;

public sealed class UpdateCandidateCommandHandler : IRequestHandler<UpdateCandidateCommand, bool>
{
    private readonly ICandidateRepository _candidateRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMediator _mediator;
    private readonly ICandidateSerializer _candidateSerializer;

    public UpdateCandidateCommandHandler(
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

    public async Task<bool> Handle(UpdateCandidateCommand request, CancellationToken cancellationToken)
    {
        var candidate = await _candidateRepository.GetByIdAsync(request.IdCandidate, cancellationToken);
        if (candidate is null)
            throw new CandidateNotFoundException(request.IdCandidate);

        if (await _candidateRepository.EmailExistsAsync(request.Candidate.Email, request.IdCandidate))
            throw new CandidateAlreadyExistsException(request.Candidate.Email);

        var oldData = _candidateSerializer.SerializeCandidate(candidate);

        candidate.Update(
            request.Candidate.Name,
            request.Candidate.Surname,
            request.Candidate.Birthdate,
            request.Candidate.Email);

        _candidateRepository.Update(candidate);

        var newData = _candidateSerializer.SerializeCandidate(candidate);

        await _mediator.Publish(
            new CandidateChangedEvent(
                TimelineTypes.Update,
                candidate.IdCandidate,
                oldData,
                newData),
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}

