using System.Threading;
using System.Threading.Tasks;
using ApplicantTracking.Application.Candidates.Commands.Create;
using ApplicantTracking.Application.Candidates.Commands.Delete;
using ApplicantTracking.Application.Candidates.Commands.Update;
using ApplicantTracking.Application.Candidates.Queries.ById;
using ApplicantTracking.Application.Candidates.Queries.List;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ApplicantTracking.Api.Controllers
{
    [ApiController]
    [Route("candidates")]
    public sealed class CandidateController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CandidateController(IMediator mediator) => _mediator = mediator;

        #region GET
        [HttpGet()]
        public async Task<IActionResult> List(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetCandidateListQuery(), cancellationToken);
            return result is null ? NotFound() : Ok(result);
        }

        [HttpGet("{idCandidate:int}")]
        public async Task<IActionResult> Get([FromRoute] int idCandidate, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetCandidateByIdQuery(idCandidate), cancellationToken);
            return result is null ? NotFound() : Ok(result);
        }
        #endregion GET      

        #region POST
        [HttpPost()]
        public async Task<IActionResult> Create([FromBody] CreateCandidateCommand command, CancellationToken cancellationToken)
        {
            var created = await _mediator.Send(command, cancellationToken);
            return CreatedAtAction(nameof(Get), new { idCandidate = created.IdCandidate }, created);
        }
        #endregion POST


        #region PUT
        [HttpPut("{idCandidate:int}")]
        public async Task<IActionResult> Edit([FromRoute] int idCandidate, [FromBody] UpdateCandidateRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateCandidateCommand(idCandidate, request);
            var updated = await _mediator.Send(command, cancellationToken);
            return updated ? NoContent() : Ok(updated);
        }
        #endregion PUT

        #region DELETE
        [HttpDelete("{idCandidate:int}")]
        public async Task<IActionResult> Delete([FromRoute] int idCandidate, CancellationToken cancellationToken)
        {
            await _mediator.Send(new DeleteCandidateCommand(idCandidate), cancellationToken);
            return NoContent();
        }
        #endregion DELETE
    }
}
