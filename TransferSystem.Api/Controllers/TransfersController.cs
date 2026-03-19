using MediatR;
using Microsoft.AspNetCore.Mvc;
using TransferSystem.Application.Command;

namespace TransferSystem.Api.Controllers
{

    [ApiController]
    [Route("transfers")]
    public class TransfersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TransfersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Post(CreateTransferCommand command)
        {
            return Ok(await _mediator.Send(command));
        }
    }
}
