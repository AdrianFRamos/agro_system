using Microsoft.AspNetCore.Mvc;

namespace CoreFiscal.Api.Controllers
{
    [Route("health")]
    [ApiController]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Core-Fiscal is healthy");
        }
    }
}

