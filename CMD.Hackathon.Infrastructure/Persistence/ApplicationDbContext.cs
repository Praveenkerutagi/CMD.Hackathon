using CMD.Hackathon.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Hackathon.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<Doctor> Doctors => Set<Doctor>();
        public DbSet<Clinic> Clinics => Set<Clinic>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // --- Minimal seeded data (expand later) ---
            var clinic1 = Guid.NewGuid();
            var clinic2 = Guid.NewGuid();

            modelBuilder.Entity<Clinic>().HasData(
                new Clinic
                {
                    Id = clinic1,
                    Name = "Central Clinic",
                    Address = "123 MG Road",
                    City = "Bengaluru",
                    State = "Karnataka",
                    Country = "India",
                    ZipCode = "560001",
                    IsActive = true
                },
                new Clinic
                {
                    Id = clinic2,
                    Name = "Eastside Clinic",
                    Address = "45 Brigade Road",
                    City = "Bengaluru",
                    State = "Karnataka",
                    Country = "India",
                    ZipCode = "560002",
                    IsActive = true
                }
            );

            var doctor1 = Guid.NewGuid();
            var doctor2 = Guid.NewGuid();

            modelBuilder.Entity<Doctor>().HasData(
                new Doctor
                {
                    Id = doctor1,
                    Name = "Dr. A. Sharma",
                    Category = "General Physician",
                    IsActive = true,
                    ClinicId = clinic1
                },
                new Doctor
                {
                    Id = doctor2,
                    Name = "Dr. B. Kumar",
                    Category = "Specialist",
                    IsActive = true,
                    ClinicId = clinic2
                }
            );

            // seed a couple of appointments in the future
            modelBuilder.Entity<Appointment>().HasData(
                new Appointment
                {
                    Id = Guid.NewGuid(),
                    PatientName = "Ravi Kumar",
                    Gender = Gender.Male,
                    DateOfBirth = new DateTime(1990, 5, 20),
                    Age = CalculateAgeStatic(new DateTime(1990, 5, 20)),
                    DoctorId = doctor1,
                    ClinicId = clinic1,
                    DateTime = DateTime.UtcNow.AddDays(1).AddHours(10),
                    Reason = "General Checkup"
                },
                new Appointment
                {
                    Id = Guid.NewGuid(),
                    PatientName = "Anita Reddy",
                    Gender = Gender.Female,
                    DateOfBirth = new DateTime(1985, 8, 15),
                    Age = CalculateAgeStatic(new DateTime(1985, 8, 15)),
                    DoctorId = doctor2,
                    ClinicId = clinic2,
                    DateTime = DateTime.UtcNow.AddDays(2).AddHours(14),
                    Reason = "Consultation"
                }
            );
        }

        // helper to seed Age consistently during model creation
        private static int CalculateAgeStatic(DateTime dob)
        {
            var today = DateTime.UtcNow.Date;
            var age = today.Year - dob.Year;
            if (dob.Date > today.AddYears(-age)) age--;
            return age;
        }
    }
}
