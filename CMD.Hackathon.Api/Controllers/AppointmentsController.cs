using CMD.Hackathon.Application.DTO;
using CMD.Hackathon.Application.Exceptions;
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

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AppointmentRequestDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var result = await _service.ScheduleAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = result.AppointmentId }, result);
            }
            catch (InvalidAppointmentDateException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (DoctorUnavailableException ex)
            {
                return Conflict(new { error = ex.Message }); // 409 Conflict
            }
            catch (Exception ex)
            {
                // log exception in real app
                return StatusCode(500, new { error = "An unexpected error occurred." });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _service.GetAppointmentsAsync();
            return Ok(list);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var dto = await _service.GetByIdAsync(id);
            if (dto == null) return NotFound();
            return Ok(dto);
        }

    }
}
