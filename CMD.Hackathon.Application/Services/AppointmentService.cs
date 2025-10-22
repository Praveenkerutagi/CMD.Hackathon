using AutoMapper;
using CMD.Hackathon.Application.DTO;
using CMD.Hackathon.Application.Exceptions;
using CMD.Hackathon.Application.Validation;
using CMD.Hackathon.Domain.Entities;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Hackathon.Application.Services
{
    public class AppointmentService : IAppointmentService
    {
        #region Properties
        private readonly IAppointmentRepository _appointmentRepo;
        private readonly IMapper _mapper;
        private readonly AppointmentValidator _validator;
        private readonly ILogger<AppointmentService> _logger;
        #endregion

        #region Constructor
        public AppointmentService(
            IAppointmentRepository appointmentRepo,
            IDoctorRepository doctorRepo,
            IClinicRepository clinicRepo,
            IMapper mapper,
            ILogger<AppointmentService> logger)
        {
            _appointmentRepo = appointmentRepo;
            _mapper = mapper;
            _logger = logger;
            _validator = new AppointmentValidator(doctorRepo, clinicRepo, appointmentRepo);
        }
        #endregion

        #region Public Methods
        public async Task<AppointmentResponseDTO> ScheduleAsync(AppointmentRequestDTO dto)
        {
            _logger.LogInformation("Starting appointment scheduling for patient: {Name}", dto.PatientName);

            try
            {
                await _validator.ValidateAsync(dto);
                _logger.LogInformation("Validation passed for DoctorId: {DoctorId}", dto.DoctorId);

                var appointment = CreateAppointmentEntity(dto);
                await _appointmentRepo.AddAsync(appointment);

                _logger.LogInformation("Appointment created successfully: {AppointmentId}", appointment.Id);
                return await BuildAppointmentResponseAsync(appointment);
            }
            catch (DoctorUnavailableException ex)
            {
                _logger.LogWarning("Doctor unavailable: {Message}", ex.Message);
                throw;
            }
            catch (InvalidAppointmentDateException ex)
            {
                _logger.LogWarning("Invalid appointment date: {Message}", ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while scheduling appointment for {Name}", dto.PatientName);
                throw;
            }
        }

        public async Task<List<AppointmentResponseDTO>> GetAppointmentsAsync()
        {
            _logger.LogInformation("Fetching all appointments.");
            var appointments = await _appointmentRepo.GetAllAsync();

            var results = new List<AppointmentResponseDTO>();
            foreach (var appointment in appointments)
            {
                results.Add(await BuildAppointmentResponseAsync(appointment));
            }

            _logger.LogInformation("Total appointments fetched: {Count}", results.Count);
            return results;
        }

        public async Task<AppointmentResponseDTO?> GetByIdAsync(Guid id)
        {
            _logger.LogInformation("Fetching appointment by ID: {AppointmentId}", id);

            var appointment = await _appointmentRepo.GetByIdAsync(id);
            if (appointment == null)
            {
                _logger.LogWarning("Appointment not found for ID: {AppointmentId}", id);
                return null;
            }

            return await BuildAppointmentResponseAsync(appointment);
        }
        #endregion

        #region Private Helpers
        private Appointment CreateAppointmentEntity(AppointmentRequestDTO dto)
        {
            var appointment = _mapper.Map<Appointment>(dto);
            appointment.Id = Guid.NewGuid();
            appointment.Age = CalculateAge(dto.DateOfBirth);
            return appointment;
        }

        private async Task<AppointmentResponseDTO> BuildAppointmentResponseAsync(Appointment appointment)
        {
            var doctor = await _validator._doctorRepo.GetByIdAsync(appointment.DoctorId);
            var clinic = await _validator._clinicRepo.GetByIdAsync(appointment.ClinicId);

            var response = _mapper.Map<AppointmentResponseDTO>(appointment);
            response.Doctor = _mapper.Map<DoctorDTO>(doctor);
            response.Clinic = _mapper.Map<ClinicDTO>(clinic);
            return response;
        }

        private int CalculateAge(DateTime dob)
        {
            var today = DateTime.UtcNow.Date;
            var age = today.Year - dob.Year;
            if (dob.Date > today.AddYears(-age)) age--;
            return age;
        }
        #endregion
    }
}