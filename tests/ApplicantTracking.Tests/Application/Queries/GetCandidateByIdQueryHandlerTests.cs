using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Application.Candidates.Queries.ById;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Exceptions;
using ApplicantTracking.Domain.Repositories;
using AutoMapper;
using Moq;
using Xunit;

namespace ApplicantTracking.Tests.Application.Candidates.Queries
{
    public class GetCandidateByIdQueryHandlerTests
    {
        private readonly Mock<ICandidateRepository> _repositoryMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly GetCandidateByIdQueryHandler _handler;

        public GetCandidateByIdQueryHandlerTests()
        {
            _repositoryMock = new Mock<ICandidateRepository>();
            _mapperMock = new Mock<IMapper>();

            _handler = new GetCandidateByIdQueryHandler(
                _repositoryMock.Object,
                _mapperMock.Object);
        }

        [Fact]
        public async Task Should_Return_Candidate_When_Exists()
        {
            var candidate = new Candidate("Andrei", "Castro", default, "andrei.teste@email.com");

            var response = new CandidateRequest(
                1, "Andrei", "Castro", default, "andrei.teste@email.com", default, default);

            _repositoryMock
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(candidate);

            _mapperMock
                .Setup(m => m.Map<CandidateRequest>(candidate))
                .Returns(response);

            var result = await _handler.Handle(
                new GetCandidateByIdQuery(1),
                CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal("Andrei", result.Name);

            _repositoryMock.Verify(
                r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task Should_Throw_When_Not_Found()
        {
            _repositoryMock
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Candidate)null);

            await Assert.ThrowsAsync<CandidateNotFoundException>(() =>
                _handler.Handle(
                    new GetCandidateByIdQuery(1),
                    CancellationToken.None));
        }
    }
}
