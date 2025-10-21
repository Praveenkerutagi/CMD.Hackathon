using Microsoft.AspNetCore.Mvc;

namespace CMD.Hackathon.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentController : Controller
    {

        [HttpGet("ping")]
        public IActionResult Ping() => Ok("CMD Hackathon Level 1 is running ");

    }
}
