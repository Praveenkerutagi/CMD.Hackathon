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
            // Validation
            if (dto.DateTime <= DateTime.UtcNow)
                throw new ArgumentException("Appointment date/time must be in the future.");

            var doctor = await _doctorRepo.GetByIdAsync(dto.DoctorId)
                         ?? throw new ArgumentException("Doctor not found.");
            if (!doctor.IsActive) throw new ArgumentException("Doctor is not active.");

            var clinic = await _clinicRepo.GetByIdAsync(dto.ClinicId)
                         ?? throw new ArgumentException("Clinic not found.");
            if (!clinic.IsActive) throw new ArgumentException("Clinic is not active.");

            var overlap = await _appointmentRepo.DoctorHasOverlapAsync(dto.DoctorId, dto.DateTime);
            if (overlap) throw new ArgumentException("Doctor already has an appointment at this time.");

            var appointment = _mapper.Map<Appointment>(dto);
            appointment.Id = Guid.NewGuid();
            appointment.Age = CalculateAge(dto.DateOfBirth);

            await _appointmentRepo.AddAsync(appointment);

            // Compose response DTO including nested doctor/clinic info
            var response = _mapper.Map<AppointmentResponseDTO>(appointment);
            response.Doctor = _mapper.Map<DoctorDTO>(doctor);
            response.Clinic = _mapper.Map<ClinicDTO>(clinic);

            return response;
        }

        public async Task<List<AppointmentResponseDTO>> GetAppointmentsAsync()
        {
            var appts = await _appointmentRepo.GetAllAsync();

            // load doctors and clinics to map nested info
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
            var a = appts.FirstOrDefault(x => x.Id == id);
            if (a == null) return null;

            var doctor = await _doctorRepo.GetByIdAsync(a.DoctorId);
            var clinic = await _clinicRepo.GetByIdAsync(a.ClinicId);

            var dto = _mapper.Map<AppointmentResponseDTO>(a);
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
