using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Hackathon.Application.DTO
{
    public class ErrorResponse
    {
        public string Message { get; set; } = null!;
        public string Type { get; set; } = "Error";   // e.g. "Error", "Warning"
        public string Priority { get; set; } = "High"; // e.g. Low/Medium/High
        public DateTime DateTime { get; set; } = DateTime.UtcNow;
        // optional: include CorrelationId, TraceId
        public string? CorrelationId { get; set; }
    }
}
