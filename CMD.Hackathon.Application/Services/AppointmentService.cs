using AutoMapper;
using CMD.Hackathon.Application.DTO;
using CMD.Hackathon.Application.Exceptions;
using CMD.Hackathon.Application.Interfaces;
using CMD.Hackathon.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Hackathon.Application.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _appointmentRepo;
        private readonly IDoctorRepository _doctorRepo;
        private readonly IClinicRepository _clinicRepo;
        private readonly IMapper _mapper;

        // business constants
        private const int MaxDaysInFuture = 60;

        public AppointmentService(
            IAppointmentRepository appointmentRepo,
            IDoctorRepository doctorRepo,
            IClinicRepository clinicRepo,
            IMapper mapper)
        {
            _appointmentRepo = appointmentRepo;
            _doctorRepo = doctorRepo;
            _clinicRepo = clinicRepo;
            _mapper = mapper;
        }

        public async Task<AppointmentResponseDTO> ScheduleAsync(AppointmentRequestDTO dto)
        {
            // 1) Validate basic date/time: cannot be in past and not more than MaxDaysInFuture
            var now = DateTime.UtcNow;
            if (dto.DateTime <= now)
                throw new InvalidAppointmentDateException("Appointment date/time must be in the future.");

            if (dto.DateTime > now.AddDays(MaxDaysInFuture))
                throw new InvalidAppointmentDateException($"Appointment cannot be scheduled more than {MaxDaysInFuture} days in the future.");

            // 2) Validate doctor exists & active
            var doctor = await _doctorRepo.GetByIdAsync(dto.DoctorId)
                         ?? throw new ArgumentException("Doctor not found.");
            if (!doctor.IsActive) throw new ArgumentException("Doctor is not active.");

            // 3) Validate clinic exists & active
            var clinic = await _clinicRepo.GetByIdAsync(dto.ClinicId)
                         ?? throw new ArgumentException("Clinic not found.");
            if (!clinic.IsActive) throw new ArgumentException("Clinic is not active.");

            // 4) Check doctor availability — avoid overlapping
            //    This check is simplistic: no exact same slot allowed. You may expand to check time ranges.
            var hasOverlap = await _appointmentRepo.DoctorHasOverlapAsync(dto.DoctorId, dto.DateTime);
            if (hasOverlap)
                throw new DoctorUnavailableException("Doctor has another appointment at this time.");

            // 5) Create appointment entity
            var appointment = _mapper.Map<Appointment>(dto);
            appointment.Id = Guid.NewGuid();
            appointment.Age = CalculateAge(dto.DateOfBirth);

            await _appointmentRepo.AddAsync(appointment);

            // 6) Build response DTO including nested doctor & clinic info
            var response = _mapper.Map<AppointmentResponseDTO>(appointment);
            response.Doctor = _mapper.Map<DoctorDTO>(doctor);
            response.Clinic = _mapper.Map<ClinicDTO>(clinic);

            return response;
        }

        public async Task<List<AppointmentResponseDTO>> GetAppointmentsAsync()
        {
            var appts = await _appointmentRepo.GetAllAsync();
            var doctors = (await _doctorRepo.GetAllAsync()).ToDictionary(d => d.Id, d => d);
            var clinics = (await _clinicRepo.GetAllAsync()).ToDictionary(c => c.Id, c => c);

            var results = appts.Select(a =>
            {
                var dto = _mapper.Map<AppointmentResponseDTO>(a);
                if (doctors.TryGetValue(a.DoctorId, out var dr)) dto.Doctor = _mapper.Map<DoctorDTO>(dr);
                if (clinics.TryGetValue(a.ClinicId, out var cl)) dto.Clinic = _mapper.Map<ClinicDTO>(cl);
                return dto;
            }).ToList();

            return results;
        }

        public async Task<AppointmentResponseDTO?> GetByIdAsync(Guid id)
        {
            var appts = await _appointmentRepo.GetAllAsync();
            var appt = appts.FirstOrDefault(a => a.Id == id);
            if (appt == null) return null;

            var doctor = await _doctorRepo.GetByIdAsync(appt.DoctorId);
            var clinic = await _clinicRepo.GetByIdAsync(appt.ClinicId);

            var dto = _mapper.Map<AppointmentResponseDTO>(appt);
            if (doctor != null) dto.Doctor = _mapper.Map<DoctorDTO>(doctor);
            if (clinic != null) dto.Clinic = _mapper.Map<ClinicDTO>(clinic);
            return dto;
        }

        private int CalculateAge(DateTime dob)
        {
            var today = DateTime.UtcNow.Date;
            var age = today.Year - dob.Year;
            if (dob.Date > today.AddYears(-age)) age--;
            return age;
        }
    }
}
