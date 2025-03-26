using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using ApplicantTracking.Application.Commands;
using ApplicantTracking.Application.Queries;
using MediatR;
using System.Linq;
using ApplicantTracking.Api.Response;
using System.Collections;
using ApplicantTracking.Domain.Entities;
using System.Collections.Generic;

namespace ApplicantTracking.Api.Controllers
{
    [ApiController]
    [Route("candidates")]
    public sealed class CandidateController : ControllerBase
    {
        readonly IMediator _mediator;

        public CandidateController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet()]
        public async Task<IActionResult> List()
        {
            var candidates = await _mediator.Send(new GetAllCandidatesQuery());
            
            if(candidates is null || !candidates.Any())
                return NotFound(new ApiResponse<string>{
                    Code = "404",
                    Message = "Candidatos não encontrados",
                    Data = null
                });

            return Ok(new ApiResponse<IEnumerable<Candidate>>{
                Code = "200",
                Message = "Ok",
                Data = candidates
            });
        }

        [HttpGet("{idCandidate:int}")]
        public async Task<IActionResult> Get([FromRoute] int idCandidate)
        {
            
            var candidate = await _mediator.Send(new GetCandidateByIdQuery(idCandidate));

            if(candidate is null)
                return NotFound(new ApiResponse<string>{
                    Code = "404",
                    Message = "Candidato não encontrado",
                    Data = null
                });

            return Ok(new ApiResponse<Candidate> {
                Code = "200",
                Message = "Ok",
                Data = candidate
            });
        }

        [HttpPost()]
        public async Task<IActionResult> Create([FromBody] CreateCandidateCommand command)
        {
            var candidate = await _mediator.Send(command);

            if(candidate.IdCandidate <= 0)
                return BadRequest(new ApiResponse<string>{
                    Code = "400",
                    Message = "Erro ao criar candidato",
                    Data = null
                });

            return Ok(new ApiResponse<Candidate> {
                Code = "200",
                Message = "Ok",
                Data = candidate
            });
        }

        [HttpPut("{idCandidate:int}")]
        public async Task<IActionResult> Edit([FromRoute] int idCandidate, [FromBody] UpdateCandidateCommand candidate)
        {
            var updatedCandidate = await _mediator.Send(candidate);

            if (updatedCandidate == null)
                return NotFound(new ApiResponse<string>
                {
                    Code = "404",
                    Message = "Candidate not found",
                    Data = null
                });

            return Ok(new ApiResponse<Candidate>
            {
                Code = "200",
                Message = "Candidate updated successfully",
                Data = updatedCandidate
            });
        }

        [HttpDelete("{idCandidate:int}")]
        public async Task<IActionResult> Delete([FromRoute] int idCandidate)
        {
            var result = await _mediator.Send(new DeleteCandidateCommand(idCandidate));

            if (result)
                return NoContent();

            return NotFound(new ApiResponse<string>
            {
                Code = "404",
                Message = "Candidate not found",
                Data = null
            });
        }
    }
}
