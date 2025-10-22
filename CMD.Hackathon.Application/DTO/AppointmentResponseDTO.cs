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
        public string DoctorName { get; set; } = null!;
        public string ClinicName { get; set; } = null!;
        public DateTime DateTime { get; set; }
        public string Reason { get; set; } = null!;
    }
}
