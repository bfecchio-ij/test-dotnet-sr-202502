using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Application.Commands;
using ApplicantTracking.Application.Handlers.Candidate;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Events;
using ApplicantTracking.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;


namespace ApplicantTracking.Tests.Handlers
{
    public class CreateCandidateCommandHandlerTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IMediator> _mediatorMock;
        private readonly Mock<ILogger<CreateCandidateCommandHandler>> _loggerMock;
        private readonly CreateCandidateCommandHandler _handler;

        public CreateCandidateCommandHandlerTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mediatorMock = new Mock<IMediator>();
            _loggerMock = new Mock<ILogger<CreateCandidateCommandHandler>>();
            _handler = new CreateCandidateCommandHandler(_unitOfWorkMock.Object, _mediatorMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task ShouldCreateNewCandidate()
        {
            //Arrange
            var command = new CreateCandidateCommand
            {
                Name = "Samuel",
                Surname = "Hipolito",
                BirthDate = "06/01/1999",
                Email = "samuel@hipolito.com",
            };

            _unitOfWorkMock.Setup(u => u.Candidates.AddAsync(It.IsAny<Candidate>())).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.CommitChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            //Act
            var result = await _handler.Handle(command, CancellationToken.None);

            //Assert
            Assert.NotNull(result);
            Assert.Equal(command.Name, result.Name);
            Assert.Equal(command.Surname, result.Surname);
            Assert.Equal(command.Email, result.Email);

            _unitOfWorkMock.Verify(u => u.Candidates.AddAsync(It.IsAny<Candidate>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.CommitChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            _mediatorMock.Verify(m => m.Publish(It.IsAny<CandidateCreatedEvent>(), It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
