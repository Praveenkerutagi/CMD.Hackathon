using CMD.Hackathon.Application.Services;
using CMD.Hackathon.Domain.Entities;
using CMD.Hackathon.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Hackathon.Infrastructure.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly ApplicationDbContext _db;
        public AppointmentRepository(ApplicationDbContext db) => _db = db;

        public async Task AddAsync(Appointment appointment)
        {
            _db.Appointments.Add(appointment);
            await _db.SaveChangesAsync();
        }

        public async Task<List<Appointment>> GetAllAsync()
        {
            return await _db.Appointments.AsNoTracking().ToListAsync();
        }

       
        public async Task<bool> DoctorHasOverlapAsync(Guid doctorId, DateTime dateTime)
        {
            var slotStart = dateTime;
            var slotEnd = dateTime.AddMinutes(30); // example slot length

            return await _db.Appointments.AnyAsync(a => a.DoctorId == doctorId &&
                a.DateTime < slotEnd && a.DateTime.AddMinutes(30) > slotStart);
        }

        public async Task<Appointment?> GetByIdAsync(Guid id)
        {
            return await _db.Appointments
                            .AsNoTracking()
                            .FirstOrDefaultAsync(a => a.Id == id);
        }
    }
}
