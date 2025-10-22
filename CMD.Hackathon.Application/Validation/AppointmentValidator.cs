using CMD.Hackathon.Application.DTO;
using CMD.Hackathon.Application.Exceptions;
using CMD.Hackathon.Application.Services;
using CMD.Hackathon.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace CMD.Hackathon.Application.Validation
{
    /// <summary>
    /// Handles business-rule validations for appointment scheduling.
    /// </summary>
    public class AppointmentValidator
    {
        public readonly IDoctorRepository _doctorRepo;
        public readonly IClinicRepository _clinicRepo;
        private readonly IAppointmentRepository _appointmentRepo;

        private const int MaxDaysInFuture = 60;

        public AppointmentValidator(
            IDoctorRepository doctorRepo,
            IClinicRepository clinicRepo,
            IAppointmentRepository appointmentRepo)
        {
            _doctorRepo = doctorRepo;
            _clinicRepo = clinicRepo;
            _appointmentRepo = appointmentRepo;
        }

        /// <summary>
        /// Validates an appointment request according to business rules.
        /// </summary>
        public async Task ValidateAsync(AppointmentRequestDTO dto)
        {
            await ValidateDateAsync(dto.DateTime);
            await ValidateDoctorAsync(dto.DoctorId);
            await ValidateClinicAsync(dto.ClinicId);
            await ValidateDoctorAvailabilityAsync(dto.DoctorId, dto.DateTime);
        }

        private Task ValidateDateAsync(DateTime dateTime)
        {
            var now = DateTime.UtcNow;

            if (dateTime <= now)
                throw new InvalidAppointmentDateException("Appointment date/time must be in the future.");

            if (dateTime > now.AddDays(MaxDaysInFuture))
                throw new InvalidAppointmentDateException($"Appointment cannot be scheduled more than {MaxDaysInFuture} days ahead.");

            return Task.CompletedTask;
        }

        private async Task ValidateDoctorAsync(Guid doctorId)
        {
            var doctor = await _doctorRepo.GetByIdAsync(doctorId)
                         ?? throw new ArgumentException("Doctor not found.");

            if (!doctor.IsActive)
                throw new ArgumentException("Doctor is not active.");
        }

        private async Task ValidateClinicAsync(Guid clinicId)
        {
            var clinic = await _clinicRepo.GetByIdAsync(clinicId)
                         ?? throw new ArgumentException("Clinic not found.");

            if (!clinic.IsActive)
                throw new ArgumentException("Clinic is not active.");
        }

        private async Task ValidateDoctorAvailabilityAsync(Guid doctorId, DateTime appointmentTime)
        {
            var hasOverlap = await _appointmentRepo.DoctorHasOverlapAsync(doctorId, appointmentTime);
            if (hasOverlap)
                throw new DoctorUnavailableException("Doctor has another appointment at this time.");
        }
    }
}
