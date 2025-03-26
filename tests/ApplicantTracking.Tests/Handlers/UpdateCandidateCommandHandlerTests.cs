using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Application.Commands;
using ApplicantTracking.Application.Handlers.Candidate;
using ApplicantTracking.Application.Handlers.Events;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace ApplicantTracking.Tests.Handlers
{
    public class UpdateCandidateCommandHandlerTest
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IMediator> _mediatorMock;
        private readonly Mock<ILogger<UpdateCandidateCommandHandler>> _loggerMock;
        private readonly UpdateCandidateCommandHandler _handler;

        public UpdateCandidateCommandHandlerTest()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mediatorMock = new Mock<IMediator>();
            _loggerMock = new Mock<ILogger<UpdateCandidateCommandHandler>>();
            _handler = new UpdateCandidateCommandHandler(_unitOfWorkMock.Object, _mediatorMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task ShouldUpdateCandidateWhenCandidateExists()
        {
            var candidateId = 1;
            var command = new UpdateCandidateCommand
            {
                IdCandidate = candidateId,
                Name = "Samuel",
                Surname = "Hipolito",
                Email = "samuel@hipolito.com",
            };

            var existingCandidate = new Candidate
            {
                IdCandidate = candidateId,
                Name = "Samuel",
                Surname = "Hipolito Atualizado",
                Email = "samuel@hipolito.com",
                UpdatedAt = DateTime.UtcNow
            };

            _unitOfWorkMock.Setup(u => u.Candidates.GetByIdAsync(candidateId))
                .ReturnsAsync(existingCandidate);

            _unitOfWorkMock.Setup(u => u.Candidates.UpdateAsync(It.IsAny<Candidate>()));
            _unitOfWorkMock.Setup(u => u.CommitChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(command.Name, result.Name);
            Assert.Equal(command.Surname, result.Surname);
            Assert.Equal(command.Email, result.Email);

            _unitOfWorkMock.Verify(u => u.Candidates.UpdateAsync(It.Is<Candidate>(c => c.IdCandidate == candidateId)), Times.Once);
            _unitOfWorkMock.Verify(u => u.CommitChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            _mediatorMock.Verify(m => m.Publish(It.IsAny<CandidateUpdatedEvent>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task ShouldThrowKeyNotFoundExceptionWhenCandidateDoesNotExist()
        {
            var candidateId = 999;
            var command = new UpdateCandidateCommand
            {
                IdCandidate = candidateId,
                Name = "Samuel",
                Surname = "Hipolito",
                Email = "samuel@hipolito.com",
            };

            _unitOfWorkMock.Setup(u => u.Candidates.GetByIdAsync(candidateId))
                .ReturnsAsync((Candidate)null);

            await Assert.ThrowsAsync<KeyNotFoundException>(() => _handler.Handle(command, CancellationToken.None));

            _unitOfWorkMock.Verify(u => u.Candidates.UpdateAsync(It.IsAny<Candidate>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.CommitChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
            _mediatorMock.Verify(m => m.Publish(It.IsAny<CandidateUpdatedEvent>(), It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
