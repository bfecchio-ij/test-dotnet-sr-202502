using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Application.Commands;
using ApplicantTracking.Application.Handlers;
using ApplicantTracking.Application.Handlers.Events;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace ApplicantTracking.Tests.Handlers
{
    public class DeleteCandidateCommandHandlerTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IMediator> _mediatorMock;
        private readonly Mock<ILogger<DeleteCandidateCommandHandler>> _loggerMock;
        private readonly DeleteCandidateCommandHandler _handler;

        public DeleteCandidateCommandHandlerTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mediatorMock = new Mock<IMediator>();
            _loggerMock = new Mock<ILogger<DeleteCandidateCommandHandler>>();
            _handler = new DeleteCandidateCommandHandler(_unitOfWorkMock.Object, _mediatorMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task ShouldThrownKeyNotFoundExceptionWhenCandidateDoesNotExist()
        {
            int nonExistentCandidateId = 999;
            _unitOfWorkMock.Setup(u => u.Candidates.GetByIdAsync(nonExistentCandidateId))
                .ReturnsAsync((Candidate)null);

            var command = new DeleteCandidateCommand(nonExistentCandidateId);

            await Assert.ThrowsAsync<KeyNotFoundException>(() => _handler.Handle(command, CancellationToken.None));

            _unitOfWorkMock.Verify(u => u.Candidates.DeleteAsync(It.IsAny<int>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.CommitChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task ShouldDeleteCandidateWhenCandidateExists()
        {
            int existingCandidateId = 1;
            var candidate = new Candidate { IdCandidate = existingCandidateId, Name = "Samuel Hipolito" };
            _unitOfWorkMock.Setup(u => u.Candidates.GetByIdAsync(existingCandidateId))
                .ReturnsAsync(candidate);
            _unitOfWorkMock.Setup(u => u.Candidates.DeleteAsync(existingCandidateId))
                .Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.CommitChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            var command = new DeleteCandidateCommand(existingCandidateId);

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.True(result);

            _unitOfWorkMock.Verify(u => u.Candidates.DeleteAsync(existingCandidateId), Times.Once);
            _unitOfWorkMock.Verify(u => u.CommitChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

            _mediatorMock.Verify(m => m.Publish(It.IsAny<CandidateDeletedEvent>(), It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
