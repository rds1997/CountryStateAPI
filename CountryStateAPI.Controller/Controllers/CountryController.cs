using CountryStateAPI.Business.Features.Country.Commands;
using CountryStateAPI.Business.Features.Country.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CountryStateAPI.Controller.Controllers
{

    /// <summary>
    /// Country Countroller
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CountryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CountryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Get all countries
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllCountries()
        {
            var result = await _mediator.Send(new GetAllCountriesQuery());

            return Ok(result);
        }

        /// <summary>
        /// Create a New Country
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateCountry(CreateCountryCommand command)
        {
            var result = await _mediator.Send(command);

            return Ok(result);
        }
    }
}
