using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Application.Candidates.Queries.List;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Exceptions;
using ApplicantTracking.Domain.Repositories;
using AutoMapper;
using Moq;
using Xunit;

namespace ApplicantTracking.Tests.Application.Candidates.Queries
{
    public class GetCandidateListQueryHandlerTests
    {
        private readonly Mock<ICandidateRepository> _repositoryMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly GetCandidateListQueryHandler _handler;

        public GetCandidateListQueryHandlerTests()
        {
            _repositoryMock = new Mock<ICandidateRepository>();
            _mapperMock = new Mock<IMapper>();

            _handler = new GetCandidateListQueryHandler(
                _repositoryMock.Object,
                _mapperMock.Object);
        }

        [Fact]
        public async Task Should_Return_List_Of_Candidates()
        {
            // Arrange
            var candidates = new List<Candidate>
            {
                new Candidate("Andrei", "Castro", default, "andrei.teste@email.com"),
                new Candidate("Maria", "Santos", default, "maria@email.com")
            };

            var response = new List<CandidateRequest>
            {
                new CandidateRequest(1, "Andrei", "Castro", default, "andrei.teste@email.com", default, default),
                new CandidateRequest(2, "Maria", "Santos", default, "maria@email.com", default, default)
            };

            _repositoryMock
                .Setup(r => r.ListAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(candidates);

            _mapperMock
                .Setup(m => m.Map<IReadOnlyList<CandidateRequest>>(candidates))
                .Returns(response);

            // Act
            var result = await _handler.Handle(
                new GetCandidateListQuery(),
                CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.Equal("Andrei", result[0].Name);

            _repositoryMock.Verify(
                r => r.ListAsync(It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task Should_Throw_When_No_Candidates()
        {
            // Arrange
            var candidates = new List<Candidate>();

            _repositoryMock
                .Setup(r => r.ListAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(candidates);

            // Act & Assert
            await Assert.ThrowsAsync<ListCandidateNotFoundException>(() =>
                _handler.Handle(
                    new GetCandidateListQuery(),
                    CancellationToken.None));
        }
    }
}
