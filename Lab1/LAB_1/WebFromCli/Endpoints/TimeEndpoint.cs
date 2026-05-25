using Microsoft.AspNetCore.Mvc;

namespace WebFromCli.Endpoints
{
    [ApiController]
    [Route("time")]
    public class TimeEndpoint : ControllerBase
    {

        [HttpGet]
        public IActionResult Get()
        {
            var currentTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            return Ok(new { Time = currentTime });
        }

    }
}
