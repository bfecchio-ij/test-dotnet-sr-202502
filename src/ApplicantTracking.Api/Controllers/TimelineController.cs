using System.Threading.Tasks;
using ApplicantTracking.Application.Handlers;
using MediatR;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class TimelineController : ControllerBase
{
    private readonly IMediator _mediator;

    public TimelineController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllTimelinesQuery());
        return Ok(result);
    }
}
