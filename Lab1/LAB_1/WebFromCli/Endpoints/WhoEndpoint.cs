using Microsoft.AspNetCore.Mvc;

namespace WebFromCli.Endpoints
{
    [ApiController]
    [Route("who")]
    public class WhoEndpoint: ControllerBase
    {

        [HttpGet]
        public IActionResult Get()
        {
            var name = " Кузнєцов Роман";
            return Ok(new { Name = name });
        }

    }
}
