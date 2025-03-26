using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Application.Handlers.Candidate;
using ApplicantTracking.Application.Queries;
using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace ApplicantTracking.Tests.Handlers
{
    public class GetCandidatesByIdHandlerTest
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<ILogger<GetCandidateByIdHandler>> _loggerMock;
        private readonly GetCandidateByIdHandler _handler;

        public GetCandidatesByIdHandlerTest()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _loggerMock = new Mock<ILogger<GetCandidateByIdHandler>>();
            _handler = new GetCandidateByIdHandler(_unitOfWorkMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task ShouldReturnCandidateWhenCandidateExists()
        {
            var candidateId = 1;
            var candidate = new Candidate { IdCandidate = candidateId };
            _unitOfWorkMock.Setup(u => u.Candidates.GetByIdAsync(candidateId))
                .ReturnsAsync(candidate);

            var query = new GetCandidateByIdQuery(candidateId);

            var result = await _handler.Handle(query, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(candidateId, result.IdCandidate);
            _unitOfWorkMock.Verify(u => u.Candidates.GetByIdAsync(candidateId), Times.Once);
        }

        [Fact]
        public async Task ShouldThrowKeyNotFoundExceptionWhenCandidateDoesNotExist()
        {
            var candidateId = 999;
            _unitOfWorkMock.Setup(u => u.Candidates.GetByIdAsync(candidateId))
                .ReturnsAsync((Candidate)null);

            var query = new GetCandidateByIdQuery(candidateId);

            var exception = await Assert.ThrowsAsync<KeyNotFoundException>(() => _handler.Handle(query, CancellationToken.None));
            Assert.Equal("Candidato não encontrado.", exception.Message);

            _unitOfWorkMock.Verify(u => u.Candidates.GetByIdAsync(candidateId), Times.Once);
        }
    }
}
