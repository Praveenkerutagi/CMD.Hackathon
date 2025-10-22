using CMD.Hackathon.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Hackathon.Application.Interfaces
{
    public interface IClinicRepository
    {
        Task<Clinic?> GetByIdAsync(Guid id);
        Task<List<Clinic>> GetAllAsync();
    }
}
