using CMD.Hackathon.Application.Services;
using CMD.Hackathon.Domain.Entities;
using CMD.Hackathon.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Hackathon.Infrastructure.Repositories.EFCore
{
    public class AppointmentRepositoryEF : IAppointmentRepository
    {
        private readonly ApplicationDbContext _context;

        public AppointmentRepositoryEF(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Appointment appointment)
        {
            await _context.Appointments.AddAsync(appointment);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Appointment>> GetAllAsync()
        {
            return await _context.Appointments.ToListAsync();
        }

        public async Task<Appointment?> GetByIdAsync(Guid id)
        {
            return await _context.Appointments
                            .AsNoTracking()
                            .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<bool> DoctorHasOverlapAsync(Guid doctorId, DateTime dateTime)
        {
            return await _context.Appointments
                .AnyAsync(a => a.DoctorId == doctorId && a.DateTime == dateTime);
        }
    }
}
