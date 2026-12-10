using Microsoft.AspNetCore.Mvc;

namespace studentapiredo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public ActionResult ApiCheck()
        {
            return Ok("Api is running");
        }
    }
}