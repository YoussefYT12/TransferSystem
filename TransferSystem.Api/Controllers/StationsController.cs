using MediatR;
using Microsoft.AspNetCore.Mvc;
using TransferSystem.Application.Queries;

namespace TransferSystem.Api.Controllers
{

    [ApiController]
    [Route("stations")]
    public class StationsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StationsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{stationId}/summary")]
        public async Task<IActionResult> Get(string stationId)
        {
            return Ok(await _mediator.Send(new GetStationSummaryQuery
            {
                StationId = stationId
            }));

        }
    }
}
