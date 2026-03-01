using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Application.Candidates.Dtos;
using ApplicantTracking.Application.Timelines.Events;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Enumerators;
using ApplicantTracking.Domain.Exceptions;
using ApplicantTracking.Domain.Repositories;
using AutoMapper;
using MediatR;

namespace ApplicantTracking.Application.Candidates.Commands.Create;

public sealed class CreateCandidateCommandHandler : IRequestHandler<CreateCandidateCommand, CandidateDto>
{
    private readonly ICandidateRepository _candidateRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;
    private readonly ICandidateSerializer _candidateSerializer;

    public CreateCandidateCommandHandler(
        ICandidateRepository candidateRepository,
        IUnitOfWork unitOfWork,
        IMediator mediator,
        IMapper mapper,
        ICandidateSerializer candidateSerializer)
    {
        _candidateRepository = candidateRepository;
        _unitOfWork = unitOfWork;
        _mediator = mediator;
        _mapper = mapper;
        _candidateSerializer = candidateSerializer;
    }

    public async Task<CandidateDto> Handle(CreateCandidateCommand request, CancellationToken cancellationToken)
    {
        if (await _candidateRepository.EmailExistsAsync(request.Email))
            throw new CandidateAlreadyExistsException(request.Email);

        var candidate = new Candidate(
        request.Name,
        request.Surname,
        request.Birthdate,
        request.Email);

        await _candidateRepository.CreateAsync(candidate, cancellationToken);

        var newData = _candidateSerializer.SerializeCandidate(candidate);

        await _mediator.Publish(
            new CandidateChangedEvent(
                TimelineTypes.Create,
                candidate.IdCandidate,
                null,
                newData),
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<CandidateDto>(candidate);
    }
}

