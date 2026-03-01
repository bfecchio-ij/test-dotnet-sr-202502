using System;
using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Application.Candidates.Commands.Create;
using ApplicantTracking.Application.Candidates.Dtos;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Exceptions;
using ApplicantTracking.Domain.Repositories;
using AutoMapper;
using MediatR;
using Moq;
using Xunit;

namespace ApplicantTracking.Tests.Application.Candidates.Commands
{
    public class CreateCandidateCommandHandlerTests
    {
        private readonly Mock<ICandidateRepository> _repositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IMediator> _mediatorMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<ICandidateSerializer> _serializerMock;

        private readonly CreateCandidateCommandHandler _handler;

        public CreateCandidateCommandHandlerTests()
        {
            _repositoryMock = new Mock<ICandidateRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mediatorMock = new Mock<IMediator>();
            _mapperMock = new Mock<IMapper>();
            _serializerMock = new Mock<ICandidateSerializer>();

            _handler = new CreateCandidateCommandHandler(
                _repositoryMock.Object,
                _unitOfWorkMock.Object,
                _mediatorMock.Object,
                _mapperMock.Object,
                _serializerMock.Object);
        }

        [Fact]
        public async Task Should_Create_Candidate_Successfully()
        {
            var command = new CreateCandidateCommand(
                "Andrei", "Castro", DateTime.Now, "andrei.teste@email.com");

            _repositoryMock
                .Setup(r => r.EmailExistsAsync(command.Email, null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            _serializerMock
                .Setup(s => s.SerializeCandidate(It.IsAny<Candidate>()))
                .Returns("{}");

            var dto = new CandidateDto();

            _mapperMock
                .Setup(m => m.Map<CandidateDto>(It.IsAny<Candidate>()))
                .Returns(dto);

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.NotNull(result);

            _repositoryMock.Verify(
                r => r.CreateAsync(It.IsAny<Candidate>(), It.IsAny<CancellationToken>()),
                Times.Once);

            _unitOfWorkMock.Verify(
                u => u.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once);

            _mediatorMock.Verify(
                m => m.Publish(It.IsAny<INotification>(), It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task Should_Throw_Exception_When_Email_Already_Exists()
        {
            var command = new CreateCandidateCommand(
                "Andrei", "Castro", DateTime.Now, "andrei.teste@email.com");

            _repositoryMock
                .Setup(r => r.EmailExistsAsync(command.Email, null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);                

            await Assert.ThrowsAsync<CandidateAlreadyExistsException>(() =>
                _handler.Handle(command, CancellationToken.None));
        }
    }
}
