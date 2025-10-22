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
    public class ClinicRepository : IClinicRepository
    {
        private readonly ApplicationDbContext _db;
        public ClinicRepository(ApplicationDbContext db) => _db = db;

        public async Task<Clinic?> GetByIdAsync(Guid id)
            => await _db.Clinics.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);

        public async Task<List<Clinic>> GetAllAsync()
            => await _db.Clinics.AsNoTracking().ToListAsync();
    }
}
