using Accenture_Developer_Test.Application.Services;
using Accenture_Developer_Test.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Accenture_Developer_Test.Controllers
{
    public class CoffeeController : ControllerBase
    {
        private readonly IBrewService _brewService;

        public CoffeeController(IBrewService brewService)
        {
            _brewService = brewService;
        }

        [HttpGet("/brew-coffee")]
        public IActionResult BrewCoffee()
        {
            var result = _brewService.Brew();

            return result.Status switch
            {
                BrewStatus.IsTeapot => StatusCode(418),
                BrewStatus.OutOfCoffee => StatusCode(503),
                BrewStatus.Ready => Ok(
                    new
                    {
                        message = result.Message,
                        prepared = result.Prepared,
                    }
                    ),
                _ => StatusCode(500)
            };
        }
    }
}
