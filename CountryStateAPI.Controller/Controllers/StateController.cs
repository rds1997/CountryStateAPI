using CountryStateAPI.Business.Features.State.Commands;
using CountryStateAPI.Business.Features.State.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CountryStateAPI.Controller.Controllers
{
    /// <summary>
    /// State Countroller
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class StateController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StateController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Get all countries
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllStates()
        {
            var result = await _mediator.Send(new GetAllStatesQuery());

            return Ok(result);
        }

        /// <summary>
        /// Add a New state in a Country
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateState(CreateStateCommand command)
        {
            var result = await _mediator.Send(command);

            return Ok(result);
        }
    }

}
