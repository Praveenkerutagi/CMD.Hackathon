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
            CreateMap<AppointmentRequestDTO, Appointment>()
                // Age, Id and DateTime are handled in service
                .ForMember(d => d.Id, opt => opt.Ignore())
                .ForMember(d => d.Age, opt => opt.Ignore());

            CreateMap<Appointment, AppointmentResponseDTO>()
                .ForMember(dest => dest.AppointmentId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.DoctorName, opt => opt.Ignore()) // fill in service/repo layer
                .ForMember(dest => dest.ClinicName, opt => opt.Ignore());
        }
    }
}
