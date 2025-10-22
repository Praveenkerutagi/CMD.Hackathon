using CMD.Hackathon.Application.DTO;
using CMD.Hackathon.Application.Exceptions;
using CMD.Hackathon.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CMD.Hackathon.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController : Controller
    {
        private readonly IAppointmentService _service;
        private readonly ILogger<AppointmentsController> _logger;

        public AppointmentsController(IAppointmentService service, ILogger<AppointmentsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AppointmentRequestDTO dto)
        {
            _logger.LogInformation("Received request to create appointment for {Name}", dto.PatientName);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for {Name}", dto.PatientName);
                return BadRequest(ModelState);
            }

            try
            {
                var result = await _service.ScheduleAsync(dto);
                _logger.LogInformation("Appointment created successfully: {AppointmentId}", result.AppointmentId);

                return CreatedAtAction(nameof(GetById), new { id = result.AppointmentId }, result);
            }
            catch (DoctorUnavailableException ex)
            {
                _logger.LogWarning("Doctor unavailable: {Message}", ex.Message);
                return Conflict(new { Message = ex.Message, Type = "Error", Priority = "High", DateTime = DateTime.UtcNow });
            }
            catch (InvalidAppointmentDateException ex)
            {
                _logger.LogWarning("Invalid appointment date: {Message}", ex.Message);
                return BadRequest(new { Message = ex.Message, Type = "Error", Priority = "High", DateTime = DateTime.UtcNow });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred.");
                return StatusCode(500, new { Message = "An unexpected error occurred.", Type = "Error", Priority = "High", DateTime = DateTime.UtcNow });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation("Fetching all appointments.");
            var list = await _service.GetAppointmentsAsync();
            return Ok(list);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            _logger.LogInformation("Fetching appointment by ID: {AppointmentId}", id);
            var dto = await _service.GetByIdAsync(id);
            if (dto == null)
            {
                _logger.LogWarning("Appointment not found for ID: {AppointmentId}", id);
                return NotFound(new { Message = "Appointment not found.", Type = "Error", Priority = "Medium", DateTime = DateTime.UtcNow });
            }
            return Ok(dto);
        }
    }
}
