using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Hackathon.Domain.Entities
{
    public class Doctor
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string Category { get; set; } = null!; // General Physician / Specialist / Surgeon
        public bool IsActive { get; set; }
        public Guid ClinicId { get; set; }
    }

}
