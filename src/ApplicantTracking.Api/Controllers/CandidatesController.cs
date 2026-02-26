using System.Threading.Tasks;
using ApplicantTracking.Application;
using ApplicantTracking.Application.Handlers;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ApplicantTracking.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CandidatesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CandidatesController(IMediator mediator) => _mediator = mediator;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllCandidatesQuery());

            
            return Ok(result);
        }

        [HttpGet("{idCandidate}")]
        public async Task<IActionResult> GetById(int idCandidate)
        {
            
            var query = new GetCandidateByIdQuery { Id = idCandidate };

            var result = await _mediator.Send(query);

            if (result == null) return NotFound();

          
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCandidateCommand command)
        {
            command.IdCandidate = id;
            var result = await _mediator.Send(command);
            return result ? Ok() : NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCandidateCommand command)
        {
            if (command == null) return BadRequest();

            var id = await _mediator.Send(command);

            return CreatedAtAction(nameof(GetById), new { idCandidate = id }, command);
        }
        [HttpDelete("{idCandidate}")]
        public async Task<IActionResult> Delete(int idCandidate)
        {
            var command = new DeleteCandidateCommand { IdCandidate = idCandidate };
            var result = await _mediator.Send(command);

            if (!result) return NotFound();

            return NoContent();
        }

        
    }

}
