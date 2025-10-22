using AutoMapper;
using CMD.Hackathon.Application.DTO;
using CMD.Hackathon.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Hackathon.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Request -> Entity
            CreateMap<AppointmentRequestDTO, Appointment>()
                .ForMember(d => d.Id, opt => opt.Ignore())
                .ForMember(d => d.Age, opt => opt.Ignore());

            // Entity -> Response (Doctor/Clinic nested handled in service or map)
            CreateMap<Appointment, AppointmentResponseDTO>()
                .ForMember(dest => dest.AppointmentId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Doctor, opt => opt.Ignore()) // fill in service
                .ForMember(dest => dest.Clinic, opt => opt.Ignore());

            // Doctor & Clinic maps
            CreateMap<Doctor, DoctorDTO>();
            CreateMap<Clinic, ClinicDTO>();
        }
    }
}
