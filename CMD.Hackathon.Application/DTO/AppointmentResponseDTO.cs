using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Hackathon.Application.DTO
{
    public class AppointmentResponseDTO
    {
        public Guid AppointmentId { get; set; }
        public string PatientName { get; set; } = null!;
        public int Age { get; set; }
        public DoctorDTO? Doctor { get; set; }    // nested
        public ClinicDTO? Clinic { get; set; }    // nested
        public DateTime DateTime { get; set; }
        public string Reason { get; set; } = null!;
    }
}
