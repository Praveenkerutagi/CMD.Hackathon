using CMD.Hackathon.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Hackathon.Infrastructure.Database
{
    public class HackathonDbContext : DbContext, IDbContext
    {
        public HackathonDbContext(DbContextOptions<HackathonDbContext> options) : base(options) { }

        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<Doctor> Doctors => Set<Doctor>();
        public DbSet<Clinic> Clinics => Set<Clinic>();

        public Task<int> SaveChangesAsync()
        {
            throw new NotImplementedException();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed data
            modelBuilder.Entity<Doctor>().HasData(
                new Doctor { Id = Guid.NewGuid(), Name = "Dr. Meena", IsActive = true },
                new Doctor { Id = Guid.NewGuid(), Name = "Dr. Ravi", IsActive = true }
            );

            modelBuilder.Entity<Clinic>().HasData(
                new Clinic { Id = Guid.NewGuid(), Name = "City Health Clinic", IsActive = true },
                new Clinic { Id = Guid.NewGuid(), Name = "Care Plus Clinic", IsActive = true }
            );
        }
    }
}
