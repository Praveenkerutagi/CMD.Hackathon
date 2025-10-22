using CMD.Hackathon.Application.Validation;
using CMD.Hackathon.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Hackathon.Application.DTO
{
    public class AppointmentRequestDTO
    {
        [Required]
        public string PatientName { get; set; } = null!;

        [Required]
        public Gender Gender { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public Guid DoctorId { get; set; }

        [Required]
        public Guid ClinicId { get; set; }

        [Required]
        [FutureDate(60)]   // optional attribute — still validate in service
        public DateTime DateTime { get; set; }

        [Required]
        [StringLength(500)]
        public string Reason { get; set; } = null!;
    }
}
