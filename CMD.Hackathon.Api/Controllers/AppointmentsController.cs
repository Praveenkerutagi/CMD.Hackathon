using CMD.Hackathon.Application.DTO;
using CMD.Hackathon.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CMD.Hackathon.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController : Controller
    {

        private readonly IAppointmentService _service;
        public AppointmentsController(IAppointmentService service) => _service = service;

        // POST /api/appointments
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AppointmentRequestDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _service.ScheduleAsync(dto);
                // Return 201 Created with Location header pointing to GET /api/appointments/{id}
                return CreatedAtAction(nameof(GetById), new { id = result.AppointmentId }, result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                // for Level 3 basic error handling
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // GET /api/appointments
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _service.GetAppointmentsAsync();
            return Ok(list);
        }

        // GET /api/appointments/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var dto = await _service.GetByIdAsync(id);
            if (dto == null) return NotFound();
            return Ok(dto);
        }

    }
}
