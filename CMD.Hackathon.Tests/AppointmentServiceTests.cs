using AutoMapper;
using CMD.Hackathon.Application.DTO;
using CMD.Hackathon.Application.Exceptions;
using CMD.Hackathon.Application.Interfaces;
using CMD.Hackathon.Application.Mapping;
using CMD.Hackathon.Application.Services;
using CMD.Hackathon.Domain.Entities;
using Moq;
using System.Numerics;
using System.Reflection;

namespace CMD.Hackathon.Tests
{
    public class AppointmentServiceTests
    {
        private readonly IMapper _mapper;

        public AppointmentServiceTests()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
            _mapper = config.CreateMapper();
        }

        [Fact]
        public async Task ScheduleAsync_Throws_When_Date_In_Past()
        {
            var appRepo = new Mock<IAppointmentRepository>();
            var docRepo = new Mock<IDoctorRepository>();
            var clinicRepo = new Mock<IClinicRepository>();

            // doctor exists and active
            var doctorId = Guid.NewGuid();
            docRepo.Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
                   .ReturnsAsync(new Doctor { Id = doctorId, Name = "Doc", IsActive = true, ClinicId = Guid.NewGuid() });

            clinicRepo.Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
                   .ReturnsAsync(new Clinic { Id = Guid.NewGuid(), Name = "C", IsActive = true });

            var service = new AppointmentService(appRepo.Object, docRepo.Object, clinicRepo.Object, _mapper);

            var dto = new AppointmentRequestDTO
            {
                PatientName = "Test",
                Gender = Gender.Male,
                DateOfBirth = DateTime.UtcNow.AddYears(-30),
                DoctorId = doctorId,
                ClinicId = Guid.NewGuid(),
                DateTime = DateTime.UtcNow.AddMinutes(-10), // in past
                Reason = "Test"
            };

            await Assert.ThrowsAsync<InvalidAppointmentDateException>(() => service.ScheduleAsync(dto));
        }
    }
}