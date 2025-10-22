using CMD.Hackathon.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Hackathon.Infrastructure.Database
{
    public interface IDbContext
    {
        DbSet<Appointment> Appointments { get; }
        DbSet<Doctor> Doctors { get; }
        DbSet<Clinic> Clinics { get; }

        Task<int> SaveChangesAsync();
    }
    
}
