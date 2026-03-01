using System;
using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Application.Candidates.Commands.Update;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Exceptions;
using ApplicantTracking.Domain.Repositories;
using MediatR;
using Moq;
using Xunit;

namespace ApplicantTracking.Tests.Application.Candidates.Commands
{
    public class UpdateCandidateCommandHandlerTests
    {
        private readonly Mock<ICandidateRepository> _repositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IMediator> _mediatorMock;
        private readonly Mock<ICandidateSerializer> _serializerMock;

        private readonly UpdateCandidateCommandHandler _handler;

        public UpdateCandidateCommandHandlerTests()
        {
            _repositoryMock = new Mock<ICandidateRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mediatorMock = new Mock<IMediator>();
            _serializerMock = new Mock<ICandidateSerializer>();

            _handler = new UpdateCandidateCommandHandler(
                _repositoryMock.Object,
                _unitOfWorkMock.Object,
                _mediatorMock.Object,
                _serializerMock.Object);
        }

        [Fact]
        public async Task Should_Update_Candidate_Successfully()
        {
            var candidate = new Candidate("Andrei", "Castro", DateTime.Now, "andrei.teste@email.com");

            var command = new UpdateCandidateCommand(
                1,
                new UpdateCandidateRequest(
                    "Andrei",
                    "Castro",
                    DateTime.Now,
                    "andrei_alter.teste@email.com"));

            _repositoryMock
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(candidate);

            _repositoryMock
                .Setup(r => r.EmailExistsAsync(command.Candidate.Email, null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            _serializerMock
                .Setup(s => s.SerializeCandidate(It.IsAny<Candidate>()))
                .Returns("{}");

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.True(result);

            _repositoryMock.Verify(
                r => r.Update(It.IsAny<Candidate>()),
                Times.Once);

            _unitOfWorkMock.Verify(
                u => u.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task Should_Throw_When_Candidate_Not_Found()
        {
            var command = new UpdateCandidateCommand(
                1,
                new UpdateCandidateRequest("A", "B", DateTime.Now, "andrei.teste@email.com"));

            _repositoryMock
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Candidate)null);

            await Assert.ThrowsAsync<CandidateNotFoundException>(() =>
                _handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Should_Throw_When_Email_Already_Exists()
        {
            var candidate = new Candidate("Andrei", "Castro", DateTime.Now, "andrei.teste@email.com");

            var command = new UpdateCandidateCommand(
                1,
                new UpdateCandidateRequest("A", "B", DateTime.Now, "andrei.teste@email.com"));

            _repositoryMock
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(candidate);

            _repositoryMock
                .Setup(r => r.EmailExistsAsync(command.Candidate.Email, command.IdCandidate, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            await Assert.ThrowsAsync<CandidateAlreadyExistsException>(() =>
                _handler.Handle(command, CancellationToken.None));
        }
    }
}
