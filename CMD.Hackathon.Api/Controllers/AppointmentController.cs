using CMD.Hackathon.Application.DTO;
using CMD.Hackathon.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CMD.Hackathon.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentController : Controller
    {

        private readonly IAppointmentService _service;
        public AppointmentController(IAppointmentService service) => _service = service;

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AppointmentRequestDTO dto)
        {
            try
            {
                var result = await _service.ScheduleAsync(dto);
                return CreatedAtAction(nameof(GetAll), new { id = result.AppointmentId }, result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _service.GetAppointmentsAsync();
            return Ok(list);
        }
    }
}
