using System;
using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Application.Candidates.Commands.Delete;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Exceptions;
using ApplicantTracking.Domain.Repositories;
using MediatR;
using Moq;
using Xunit;

namespace ApplicantTracking.Tests.Application.Candidates.Commands
{
    public class DeleteCandidateCommandHandlerTests
    {
        private readonly Mock<ICandidateRepository> _repositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IMediator> _mediatorMock;
        private readonly Mock<ICandidateSerializer> _serializerMock;

        private readonly DeleteCandidateCommandHandler _handler;

        public DeleteCandidateCommandHandlerTests()
        {
            _repositoryMock = new Mock<ICandidateRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mediatorMock = new Mock<IMediator>();
            _serializerMock = new Mock<ICandidateSerializer>();

            _handler = new DeleteCandidateCommandHandler(
                _repositoryMock.Object,
                _unitOfWorkMock.Object,
                _mediatorMock.Object,
                _serializerMock.Object);
        }

        [Fact]
        public async Task Should_Throw_When_Candidate_Not_Found()
        {
            // Arrange
            var command = new DeleteCandidateCommand(1);

            _repositoryMock
                .Setup(r => r.GetByIdAsync(
                    command.IdCandidate,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((Candidate)null);

            // Act & Assert
            await Assert.ThrowsAsync<CandidateNotFoundException>(() =>
                _handler.Handle(command, CancellationToken.None));

            _repositoryMock.Verify(r => r.Remove(It.IsAny<Candidate>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
            _mediatorMock.Verify(m => m.Publish(It.IsAny<INotification>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Should_Remove_Candidate_And_Save_When_Found()
        {
            // Arrange
            var command = new DeleteCandidateCommand(1);

            var candidate = new Candidate(
                "Andrei",
                "Castro",
                DateTime.Now.AddYears(-25),
                "andrei@email.com");

            typeof(Candidate)
                .GetProperty("IdCandidate")
                ?.SetValue(candidate, 1);

            _repositoryMock
                .Setup(r => r.GetByIdAsync(
                    command.IdCandidate,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(candidate);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            _repositoryMock.Verify(r => r.Remove(candidate), Times.Once);

            _mediatorMock.Verify(m => m.Publish(
                It.IsAny<INotification>(),
                It.IsAny<CancellationToken>()),
                Times.Once);

            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
                Times.Once);
        }
    }
}
