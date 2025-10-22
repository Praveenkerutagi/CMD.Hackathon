using AutoMapper;
using CMD.Hackathon.Application.DTO;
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
            if (dto.DateTime <= DateTime.UtcNow)
                throw new ArgumentException("Cannot schedule appointment in the past or now.");

            // optional: check doctor exists and is active
            var doctor = await _doctorRepo.GetByIdAsync(dto.DoctorId)
                         ?? throw new ArgumentException("Doctor not found.");
            if (!doctor.IsActive) throw new ArgumentException("Doctor not active.");

            // optional: check clinic exists
            var clinic = await _clinicRepo.GetByIdAsync(dto.ClinicId)
                        ?? throw new ArgumentException("Clinic not found.");
            if (!clinic.IsActive) throw new ArgumentException("Clinic not active.");

            // check overlap
            var overlap = await _appointmentRepo.DoctorHasOverlapAsync(dto.DoctorId, dto.DateTime);
            if (overlap) throw new ArgumentException("Doctor has an appointment at this time.");

            var appointment = _mapper.Map<Appointment>(dto);
            appointment.Id = Guid.NewGuid();
            appointment.Age = CalculateAge(dto.DateOfBirth);

            await _appointmentRepo.AddAsync(appointment);

            // construct response with doctor & clinic names
            var response = _mapper.Map<AppointmentResponseDTO>(appointment);
            response.DoctorName = doctor.Name;
            response.ClinicName = clinic.Name;

            return response;
        }

        public async Task<List<AppointmentResponseDTO>> GetAppointmentsAsync()
        {
            var appts = await _appointmentRepo.GetAllAsync();

            // fetch doctors & clinics to map names
            var doctors = (await _doctorRepo.GetAllAsync()).ToDictionary(d => d.Id, d => d.Name);
            var clinics = (await _clinicRepo.GetAllAsync()).ToDictionary(c => c.Id, c => c.Name);

            var list = appts.Select(a =>
            {
                var dto = _mapper.Map<AppointmentResponseDTO>(a);
                dto.DoctorName = doctors.TryGetValue(a.DoctorId, out var dn) ? dn : string.Empty;
                dto.ClinicName = clinics.TryGetValue(a.ClinicId, out var cn) ? cn : string.Empty;
                return dto;
            }).ToList();

            return list;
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
