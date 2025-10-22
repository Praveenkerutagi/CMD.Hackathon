using CMD.Hackathon.Application.Interfaces;
using CMD.Hackathon.Domain.Entities;
using CMD.Hackathon.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Hackathon.Infrastructure.Repositories
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly ApplicationDbContext _db;
        public DoctorRepository(ApplicationDbContext db) => _db = db;

        public async Task<Doctor?> GetByIdAsync(Guid id)
            => await _db.Doctors.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id);

        public async Task<List<Doctor>> GetAllAsync()
            => await _db.Doctors.AsNoTracking().ToListAsync();
    }
}
