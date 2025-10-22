using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Hackathon.Domain.Entities
{
    public class Appointment
    {
        public Guid Id { get; set; }
        public string PatientName { get; set; } = null!;
        public Gender Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
        public int Age { get; set; }               // populated at service time
        public Guid DoctorId { get; set; }
        public Guid ClinicId { get; set; }
        public DateTime DateTime { get; set; }
        public string Reason { get; set; } = null!;
    }
}
